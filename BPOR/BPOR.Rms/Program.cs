using Amazon;
using Amazon.CloudWatchLogs;
using Amazon.Runtime;
using BPOR.Domain.Entities.Configuration;
using BPOR.Infrastructure.Services.Development;
using BPOR.Rms;
using BPOR.Rms.Ms4;
using BPOR.Rms.Startup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Options;
using NIHR.Infrastructure.AspNetCore.Authorization;
using NIHR.Infrastructure.AspNetCore.TrustedUris;
using NIHR.Infrastructure.Interfaces;
using Quartz;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;
using Serilog.Sinks.AwsCloudWatch;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Logger.Information("Stating application...");

var builder = WebApplication
    .CreateBuilder(args);

builder.Services.AddOptions<AwsCloudWatchOptions>().BindConfiguration("AwsCloudWatch");

builder.Services.AddSerilog((services, lc) =>
{
    var cloudWatchOptions = services.GetRequiredService<IOptions<AwsCloudWatchOptions>>();
    lc.ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.AmazonCloudWatch(cloudWatchOptions.Value.LogGroupName, new JsonFormatter(renderMessage: true));
});

builder.AddNihrConfiguration();

builder.AddIdgAuthentication(authOptions =>
    {
        authOptions.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireRole(RoleConfiguration.GetRoles().Select(x => x.Code))
            .Build();
        authOptions.AddPolicy(PolicyNames.IsAdmin, policy =>
        {
            policy.Requirements.Add(new RolesAuthorizationRequirement(["Admin"]));
        });
        authOptions.AddPolicy(PolicyNames.IsResearcher, policy =>
        {
            policy.Requirements.Add(new RolesAuthorizationRequirement(["Researcher"]));
        });
    }
);

builder.Services.AddQuartz();
builder.Services.AddQuartzHostedService(options =>
{
    // when shutting down we want jobs to complete gracefully
    options.WaitForJobsToComplete = true;
});

builder.AddAWSSystemsManagerDataProtection("/BPOR/RMS");

builder.Services.RegisterServices(builder.Configuration, builder.Environment);

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddOptions<BPOR.Domain.Settings.DevelopmentSettings>().BindConfiguration("DevelopmentSettings");
    builder.Services.Decorate<IEmailService, DevelopmentEmailService>();
}

builder.Services.AddScoped<AnyPolicyAuthorizationFilter>();
builder.Services.AddTrustedUriValidation();

builder.WebHost.UseStaticWebAssets();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<AnyPolicyAuthorizationFilter>();
    options.AddTrustedUriValidation();
}).AddRazorRuntimeCompilation();

var app = builder.Build();

app.ConfigureSwagger(builder.Environment);

app.UseApplicationMiddleware();

await app.ScheduleDraftStudyCleanup();

app.Run();
