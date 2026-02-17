using Serilog;
using Zkyc.Client.Api.Middlewares;
using Zkyc.Client.Implementations;
using Zkyc.Infrastructure;
using Zkyc.Infrastructure.Persistence.Seeders;
using Zkyc.Notifications.EmailService.Dtos;
var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Services.AddLoggingInfrastructure(builder.Configuration);
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// Add Shared Infrastructure
builder.Services.AddSharedInfrastructure(builder.Configuration);

// Add Client Infrastructure
builder.Services.AddClientInfrastructure(builder.Configuration);

// Add Swagger with JWT support
builder.Services.AddSwaggerJwt();

// Apply Seeders "You can apply it in other pipeline"
builder.Services.ApplySeeders();

//email config

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddTransient<GlobalExceptionMiddleware>();


var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();


// Add Serilog request logging
app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
        diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].ToString());
    };
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

try
{
    Log.Information("Starting Zkyc Client API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Zkyc Client API terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}


