using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Zkyc.Client.Implementations.Helper;
using Zkyc.Client.Application.Dtos;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Contracts.V1.DTOs.Account;
using Zkyc.Client.Contracts.V1.DTOs.Shared;
using Zkyc.Domain.Enums;
using Zkyc.Domain.Kyc.Clients;
using Zkyc.Domain.Kyc.Payments;
using Zkyc.Domain.Kyc.Plans;
using Zkyc.Domain.Kyc.Subscriptions;
using Zkyc.Domain.Kyc.Users;
using Zkyc.Domain.Kyc.Workflows;
using Zkyc.Infrastructure.Persistence;
using Zkyc.Notifications.EmailService.Interfaces;
using static System.Net.Mime.MediaTypeNames;

namespace Zkyc.Client.Implementations.Services
{
    public class AccountService : IAccountService
    {
        private readonly ZkycDbContext _db;
        private readonly UserManager<KycUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUserOtpService _userOtpService;
        private readonly IConfiguration _config;
        private readonly SignInManager<KycUser> _signInManager;

        public AccountService(ZkycDbContext db, UserManager<KycUser> userManager,
            IEmailSender emailSender, RoleManager<IdentityRole> roleManager,
            IUserOtpService userOtpService, IConfiguration config, SignInManager<KycUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _emailSender = emailSender;
            _roleManager = roleManager;
            _userOtpService = userOtpService;
            _config = config;
            _signInManager = signInManager;
        }

        public async Task<ResponseRegisterDto> ClientOnboardingAsync(RequestRegisterDto input)
        {
            var strategy = _db.Database.CreateExecutionStrategy();
            var errors = new Dictionary<string, string[]>();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _db.Database.BeginTransactionAsync();

                try
                {
                    // =========================
                    //  VALIDATION
                    // =========================

                    if (await _db.Clients.AnyAsync(c => c.OrganizationName == input.Organization.Name))
                    {
                        errors.Add("Client.OrganizationName", new[] { "Organization name taken." });
                        throw new ValidationException(errors, (int)StatusCodeEnum.ORG_NAME_TAKEN, "Organization name taken\r\n");

                    }

                    if (await _userManager.FindByEmailAsync(input.User.Email) != null)
                    {
                        errors.Add("User.Email", new[] { "Email already exists." });
                        throw new ValidationException(errors, (int)StatusCodeEnum.EMAIL_ALREADY_EXISTS, "Email already exists");
                    }

                    var plan = await _db.Plans.Include(x => x.Features).FirstOrDefaultAsync(p => p.Name == "Free")
                               ?? throw new Exception("Free plan not found.");

                    var step = await _db.Steps.FirstOrDefaultAsync(s => s.Name == "ID Verification")
                               ?? throw new Exception("Default step not found.");

                    // =========================
                    //  CREATE CLIENT
                    // =========================

                    var client = MapToClient(input, plan, step.Id);

                    _db.Clients.Add(client);
                    await _db.SaveChangesAsync();

                    // =========================
                    //  CREATE USER
                    // =========================

                    var user = new Domain.Kyc.Users.KycUser
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserName = input.User.Email,
                        Email = input.User.Email,
                        FullName = input.User.Name,
                        IsActive = false,
                        ClientId = client.Id
                    };

                    var result = await _userManager.CreateAsync(user, input.User.Password);

                    if (!result.Succeeded)
                        throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

                    if (!await _roleManager.RoleExistsAsync("Admin"))
                        throw new Exception("Admin role does not exist.");

                    await _userManager.AddToRoleAsync(user, "Admin");

                    // =========================
                    //  CREATE APPLICATIONS
                    // =========================

                    var applications = CreateApplications(client.Id, new List<KycUser>() { user });

                    _db.Applications.AddRange(applications);
                    await _db.SaveChangesAsync();


                    // =========================
                    //  CREATE Workflow
                    // =========================

                    var workflows = BuildDefaultWorkflowAsync(applications);

                    _db.Workflows.AddRange(workflows);
                    await _db.SaveChangesAsync();




                    // =========================
                    //  EMAIL
                    // =========================


                    //var link =
                    //    $"https://yourdomain.com/api/auth/confirm-email?userId={user.Id}&token={encodedToken}";

                    var otp = await _userOtpService.GenerateOtpCode(user.Email, user);

                    if (otp.IsReached)
                    {
                        errors.Add("User.Email", new[] { "OTP resend limit reached. Please try again later." });
                        throw new ValidationException(errors, (int)StatusCodeEnum.COOLDOWN_ACTIVE, otp.Code);
                    }


                    _emailSender.SendEmailAsync(
                       user.Email,
                       "Confirm your email",
                       $"Your Otp is: {otp.Code}");

                    // =========================
                    // COMMIT
                    // =========================

                    await transaction.CommitAsync();

                    return new ResponseRegisterDto
                    {
                        Organization = new OrganizationInfoResponse
                        {
                            Id = client.Id,
                            Name = client.OrganizationName,
                            Country = await _db.Countries
                                        .Where(c => c.Id == client.CountryId)
                                        .Select(c => c.Name)
                                        .FirstOrDefaultAsync() ?? string.Empty,
                            CreatedAt = client.CreatedAt
                        },
                        User = new UserInfoResponse
                        {
                            Id = user.Id,
                            Name = user.FullName,
                            Email = user.Email,
                            Role = "Admin",
                            EmailVerified = false
                        }
                    };
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var errors = new Dictionary<string, string[]>();
            var user = await _db.Users.Include(x => x.Client).Include(x => x.Applications)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
            {
                errors.Add("Email", new[] { "Invalid credentials." });
                throw new ValidationException(errors, (int)StatusCodeEnum.INVALID_CREDENTIALS, "Invalid credentials");
            }

            if (!user.EmailConfirmed)
            {
                errors.Add("Email", new[] { "Email not verified." });
                throw new ValidationException(errors, (int)StatusCodeEnum.EMAIL_NOT_VERIFIED, "Email not verified");
            }

            if (!user.IsActive)
            {
                errors.Add("Account", new[] { "Account is disabled." });
                throw new ValidationException(errors, (int)StatusCodeEnum.FORBIDDEN, "Account is disabled");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);

            if (result.IsLockedOut)
            {
                errors.Add("Account", new[] { "Too many failed login attempts. Please try again later." });
                throw new ValidationException(errors, (int)StatusCodeEnum.RATE_LIMITED, "Too many failed login attempts. Please try again later.");
            }

            if (!result.Succeeded)
            {
                errors.Add("Email", new[] { "Invalid credentials." });
                throw new ValidationException(errors, (int)StatusCodeEnum.INVALID_CREDENTIALS, "Invalid credentials");
            }

            var accessToken = await GenerateJwtToken(user);
            var refreshToken = await GenerateRefreshTokenAsync(user);
            var mapUser = await MapUser(user);

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                TokenType = "Bearer",
                ExpiresIn = 3600,
                User = mapUser,
                Applications = user?.Applications?.Select(a => new ApplicationDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    IsSandbox = a.IsSandbox,
                    Environment = a.IsSandbox ? "Sandbox" : "Production",
                    Status = a.Status.ToString(),
                }).ToList() ?? new List<ApplicationDto>(),
                DefaultApplicationId = ""
            };
        }
        public async Task<RefreshTokenResponse> RefreshTokenAsync(RefreshTokenRequest input)
        {
            var errors = new Dictionary<string, string[]>();

            var token = await _db.RefreshTokens
           .FirstOrDefaultAsync(x => x.Token == input.RefreshToken);

            if (token == null || token.ExpiryDate < DateTime.UtcNow)
            {
                errors.Add("RefreshToken", new[] { "Invalid or expired refresh token." });
                throw new ValidationException(errors, (int)StatusCodeEnum.INVALID_REFRESH_TOKEN, "Invalid or expired refresh token");
            }

            if (token.IsRevoked)
            {
                errors.Add("RefreshToken", new[] { "Refresh token has been revoked." });
                throw new ValidationException(errors, (int)StatusCodeEnum.TOKEN_REVOKED, "Refresh token has been revoked");
            }

            var user = await _userManager.FindByIdAsync(token.UserId);

            // Rotation (Recommended)
            token.IsRevoked = true;

            var newRefreshToken = await GenerateRefreshTokenAsync(user!);
            var newAccessToken = await GenerateJwtToken(user!);

            await _db.SaveChangesAsync();

            return new RefreshTokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token,
                TokenType = "Bearer",
                ExpiresIn = token.ExpiryDate
            };
        }
        public async Task LogoutAsync(string userId, string refreshToken)
        {
            var errors = new Dictionary<string, string[]>();

            var token = await _db.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken);

            if (token == null)
                return; // do not reveal info

            // Security check: token must belong to current user
            if (token.UserId != userId)
            {
                errors.Add("RefreshToken", new[] { "Invalid refresh token for user." });
                throw new ValidationException(errors, (int)StatusCodeEnum.INVALID_REFRESH_TOKEN, "Invalid refresh token for user");
            }

            if (token.IsRevoked)
                return;

            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
        }

        private Domain.Kyc.Clients.Client MapToClient(RequestRegisterDto input, Plan plan, string stepId)

        {

            //  Get JSON from AppConfig table
            var appConfig = _db.AppConfigs
                .AsNoTracking()
                .FirstOrDefault(x => x.Key == "free_subscription_duration");

            int defaultDurationDays = Convert.ToInt32(appConfig?.Value1);

            return new Domain.Kyc.Clients.Client
            {
                EmailAddress = input.User.Email,
                OrganizationName = input.Organization.Name,
                CountryId = input.Organization.CountryId,
                CreatedAt = DateTime.UtcNow,
                Subscriptions = new List<Domain.Kyc.Subscriptions.Subscription>
        {
            new Domain.Kyc.Subscriptions.Subscription
            {
                Name = "Default Plan",
                Description = "Free trial subscription",
                PlanId = plan.Id,
                StartsAt = DateTimeOffset.UtcNow,
                ExpiresAt = DateTimeOffset.UtcNow.AddDays(defaultDurationDays),
                SubscriptionStepPrices = new List<SubscriptionStepPrice>()
                {
                    new Domain.Kyc.Subscriptions.SubscriptionStepPrice
                    {
                        StepId = stepId,
                        ExpiresAt = DateTimeOffset.UtcNow.AddDays(defaultDurationDays)
                    }
                },
                BillingPeriods = new List<BillingPeriod>()
                {
                    new Domain.Kyc.Subscriptions.BillingPeriod
                    {
                        StartsAt = DateTimeOffset.UtcNow,
                        ExpiresAt = DateTimeOffset.UtcNow.AddDays(defaultDurationDays),
                        StepUsages = new List<StepUsage>()
                        {
                            new Domain.Kyc.Subscriptions.StepUsage
                            {
                                StepId = stepId,
                                UsageCount = 0
                            }
                        }
                    }
                },
                SubscriptionFeatures = plan.Features.Select(f => new SubscriptionFeature
                {
                    Name =f.Name,
                    Description = f.Description,
                    Key = f.Key,
                    Value = f.Value,
                }).ToList()
            }
        },

                Wallets = new List<Domain.Kyc.Payments.Wallet>
        {
            new Domain.Kyc.Payments.Wallet
            {
                AvailableBalance = 0,
                ReservedBalance = 0,
                Currency = "USD",
                Transactions = new List<WalletTransaction>()
                {
                    new Domain.Kyc.Payments.WalletTransaction
                    {
                        TransactionType = Domain.Kyc.Payments.WalletTransactionType.Debit,
                        Description = "Initial onboarding transaction",
                        DueAt = DateTimeOffset.UtcNow.AddDays(defaultDurationDays),
                        ReferenceType = Domain.Kyc.Payments.TransactionReferenceType.Other,
                        Status = Domain.Kyc.Payments.WalletTransactionStatus.Pending
                    }
                }
            }
        }
            };
        }

        private List<Domain.Kyc.Clients.Application> CreateApplications(string clientId, List<KycUser> users)
        {
            return new List<Domain.Kyc.Clients.Application>
    {
        new Domain.Kyc.Clients.Application
        {
            ClientId = clientId,
            Name = "Default Application",
            Description = "Production application",
            IsSandbox = false,
            Status = Domain.Kyc.Clients.ApplicationStatus.Active,
            ApiKeys = new List<ApiKey> ()
            {
                new Domain.Kyc.Clients.ApiKey
                {
                    KeyPrefix = "def",
                    KeyHash = "defaultapikeyhash",
                    PlainKey = "defaultapikey",
                    KeyEnvId = "default-env",
                    IsActive = true,
                    ExpiresAt = DateTimeOffset.UtcNow.AddYears(1)
                }
            },
            Webhooks = new List<Webhook>()
            {
                new Domain.Kyc.Clients.Webhook
                {
                    Url = "https://webhook.site/your-production-webhook-url",
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow
                }
            },
            Users = users

        },
        new Domain.Kyc.Clients.Application
        {
            ClientId = clientId,
            Name = "Sandbox Application",
            Description = "Sandbox testing environment",
            IsSandbox = true,
            Status = Domain.Kyc.Clients.ApplicationStatus.Active,
            ApiKeys = new List<ApiKey> ()
            {
                new Domain.Kyc.Clients.ApiKey
                {
                    KeyPrefix = "sbx",
                    KeyHash = "sandboxapikeyhash",
                    PlainKey = "sandboxapikey",
                    KeyEnvId = "sandbox-env",
                    IsActive = true,
                    ExpiresAt = DateTimeOffset.UtcNow.AddYears(1)
                }
            },
            Webhooks = new List<Webhook>()
            {
                new Domain.Kyc.Clients.Webhook
                {
                    Url = "https://webhook.site/your-sandbox-webhook-url",
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow
                }
            },
            Users = users


        }
    };
        }

        private List<Workflow> BuildDefaultWorkflowAsync(List<Zkyc.Domain.Kyc.Clients.Application> applications)
        {
            List<Workflow> workflows = new List<Workflow>();

            foreach (var app in applications)
            {
                //  Get JSON from AppConfig table
                var appConfig = _db.AppConfigs
                    .AsNoTracking()
                    .FirstOrDefault(x => x.Key == "default_workflow");

                if (appConfig == null || string.IsNullOrWhiteSpace(appConfig.Value1))
                    throw new InvalidOperationException("Default workflow configuration not found.");

                // 2️⃣ Deserialize JSON into DTO
                WorkflowTemplateDto? template;

                try
                {
                    template = JsonSerializer.Deserialize<WorkflowTemplateDto>(
                        appConfig.Value1,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                }
                catch (JsonException ex)
                {
                    throw new InvalidOperationException("Invalid workflow JSON format.", ex);
                }

                if (template == null)
                    throw new InvalidOperationException("Workflow template is empty.");

                // 3️⃣ Create Workflow entity
                var workflow = new Workflow
                {
                    ApplicationId = app.Id,
                    Name = template.Name,
                    Description = template.Description,
                    IsActive = template.IsActive,
                    CreatedAt = DateTimeOffset.UtcNow,
                    Steps = new List<Step>(),
                    Configurations = new List<WorkflowConfiguration>()
                };

                // 4 Map Steps (Implicit Many-to-Many)
                if (template.Steps != null && template.Steps.Any())
                {
                    var stepIds = template.Steps
                        .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                        .Select(x => x.Id)
                        .ToList();

                    // Load existing steps
                    var existingSteps = _db.Steps
                        .Where(s => stepIds.Contains(s.Id))
                        .ToList();

                    if (existingSteps.Count != stepIds.Count)
                        throw new InvalidOperationException("One or more steps not found.");

                    foreach (var step in existingSteps)
                    {
                        workflow.Steps.Add(step);
                    }
                }


                //  Map Configurations
                if (template.Configurations != null && template.Configurations.Any())
                {
                    foreach (var configTemplate in template.Configurations)
                    {
                        workflow.Configurations.Add(new WorkflowConfiguration
                        {
                            StepId = configTemplate.StepId, // nullable
                            Key = configTemplate.Key,
                            Value = configTemplate.Value,
                            ValueType = configTemplate.ValueType,
                        });
                    }
                }

                workflows.Add(workflow);
            }


            return workflows;
        }

        private async Task<string> GenerateJwtToken(KycUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                  new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                  new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                  new Claim(ClaimTypes.Name, user.UserName!),
                  new Claim("client_id", user.ClientId!),
                  new Claim(ClaimTypes.Role, roles.FirstOrDefault()!),

            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<RefreshToken> GenerateRefreshTokenAsync(KycUser user)
        {
            var refreshToken = new RefreshToken
            {
                Token = "rt_" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddDays(7)
            };

            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();

            return refreshToken;
        }

        private async Task<UserDto> MapUser(KycUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email!,
                Name = user.FullName,
                Role = roles.FirstOrDefault() ?? "",
                EmailVerified = user.EmailConfirmed,
                Organization = new OrganizationDto
                {
                    Id = user?.Client?.Id ?? "",
                    Name = user?.Client?.OrganizationName ?? "",
                    Status = user?.Client?.Status.ToString() ?? ""
                }
            };
        }


    }

}