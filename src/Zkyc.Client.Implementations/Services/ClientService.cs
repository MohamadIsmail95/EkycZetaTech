using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Contracts.V1.DTOs.Account;
using Zkyc.Client.Contracts.V1.DTOs.Client;
using Zkyc.Client.Contracts.V1.DTOs.Shared;
using Zkyc.Client.Implementations.Helper;
using Zkyc.Domain.Enums;
using Zkyc.Domain.Kyc.Generic;
using Zkyc.Infrastructure.Persistence;

namespace Zkyc.Client.Implementations.Services
{
    public class ClientService : IClientService
    {
        private readonly ZkycDbContext _db;

        public ClientService(ZkycDbContext db)
        {
            _db = db;
        }

        public async Task<GeneralResponse> GetClientProfileAsync(string clientId)
        {
            var errors = new Dictionary<string, string[]>();
            var client = await _db.Clients.Include(c => c.Country)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == clientId);

            if (client == null)
            {
                errors.Add("ClientId", new[] { "Client not found." });
                throw new ValidationException(errors, (int)StatusCodeEnum.CLIENT_NOT_FOUND, "Client not found");
            }

            return new GeneralResponse(new ClientProfileDto
            {
                Id = client.Id,
                Name = client.OrganizationName,
                Country = client.Country?.Name ?? "",
                CreatedAt = client.CreatedAt.UtcDateTime,
                UpdatedAt = client.UpdatedAt?.UtcDateTime ?? client.CreatedAt.UtcDateTime,
                Status = client.Status.ToString(),
                LegalName = client.LegalName,
                AddressLine1 = client.AddressLine1,
                AddressLine2 = client.AddressLine2,
                City = client.City,
                StateProvince = client.State,
                Phone = client.PhoneNumber,
                TaxId = client.TaxId.ToString(),
                Website = client.WebsiteUrl,
                TermsOfServiceUrl = client.TermsOfServiceUrl,
                StatusReason = client.StatusReason,

            });
        }

        public async Task<GeneralResponse> UpdateClientProfileAsync(string Id, UpdateClientRequest input)
        {
            var errors = new Dictionary<string, string[]>();
            Country country = null;
            var client = await _db.Clients.Include(c => c.Country).FirstOrDefaultAsync(c => c.Id == Id);

            if (client == null)
            {
                errors.Add("ClientId", new[] { "Client not found." });
                throw new ValidationException(errors, (int)StatusCodeEnum.CLIENT_NOT_FOUND, "Client not found");
            }

            if (!string.IsNullOrEmpty(input.CountryId) && input.CountryId != client.CountryId)
            {
                country = await _db.Countries.FirstOrDefaultAsync(c => c.Id == input.CountryId);
            }

            client.LegalName = input.LegalName ?? client.LegalName;
            client.AddressLine1 = input.AddressLine1 ?? client.AddressLine1;
            client.AddressLine2 = input.AddressLine2 ?? client.AddressLine2;
            client.City = input.City ?? client.City;
            client.State = input.StateProvince ?? client.State;
            client.CountryId = input.CountryId ?? client.CountryId;
            client.PhoneNumber = input.Phone ?? client.PhoneNumber;
            client.TaxId = input.TaxId ?? client.TaxId;
            client.WebsiteUrl = input.Website ?? client.WebsiteUrl;
            client.TermsOfServiceUrl = input.TermsOfServiceUrl ?? client.TermsOfServiceUrl;
            client.StatusReason = input.StatusReason ?? client.StatusReason;

            _db.Clients.Update(client);
            await _db.SaveChangesAsync();

            return new GeneralResponse(new ClientProfileDto
            {
                Id = client.Id,
                Name = client.OrganizationName,
                Country = country?.Name ?? client.Country?.Name ?? "",
                CreatedAt = client.CreatedAt.UtcDateTime,
                UpdatedAt = client.UpdatedAt?.UtcDateTime ?? client.CreatedAt.UtcDateTime,
                Status = client.Status.ToString(),
                LegalName = client.LegalName,
                AddressLine1 = client.AddressLine1,
                AddressLine2 = client.AddressLine2,
                City = client.City,
                StateProvince = client.State,
                Phone = client.PhoneNumber,
                TaxId = client.TaxId.ToString(),
                Website = client.WebsiteUrl,
                TermsOfServiceUrl = client.TermsOfServiceUrl,
                StatusReason = client.StatusReason,
            });
        }
    }
}
