using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.SimpleEmail;
using Amazon.SimpleNotificationService;
using Branef.BRPlantao.Integration.BrasilApi.Services;
using Branef.BRPlantao.Integration.Emec.Services;
using Branef.BRPlantao.Integration.Juceb.Services;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Configurations;
using Conecti.Storage.Files;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Branef.BRPlantao.Infrastructure.Installers;

public static class IntegrationInstaller
{
    public static IServiceCollection RegisterIntegrationServices(IServiceCollection services, IConfiguration configuration)
    {
        AddAWS(services, configuration);

        var keycloakSettings = configuration.GetSection("KeycloakSettings").Get<KeycloakSettings>();

        services.Configure<KeycloakSettings>(options =>
        {
            options.AuthorityUrl = keycloakSettings.AuthorityUrl;
            options.Audience = keycloakSettings.Audience;
            options.ClientId = keycloakSettings.ClientId;
            options.ClientSecret = keycloakSettings.ClientSecret;
            options.RequireHttps = keycloakSettings.RequireHttps;
            options.ValidateAudience = keycloakSettings.ValidateAudience;
            options.ValidateIssuer = keycloakSettings.ValidateIssuer;
            options.ValidateLifetime = keycloakSettings.ValidateLifetime;
            options.ClockSkew = keycloakSettings.ClockSkew;
            options.Realm = keycloakSettings.Realm;
            options.SSO_URL = keycloakSettings.SSO_URL;
        });

        services.AddScoped<IAuthKeycloakService, AuthKeycloakService>();
        services.AddScoped<ICreateUserKeycloakService, CreateUserKeycloakService>();
        services.AddScoped<ISearchUserKeycloakByEmailService, SearchUserKeycloakByEmailService>();
        services.AddScoped<IResetUserPasswordKeycloakService, ResetUserPasswordKeycloakService>();
        services.AddScoped<ISessiongKeycloakService, SessiongKeycloakService>();
        services.AddScoped<IVerifyUserEmailKeycloakService, VerifyUserEmailKeycloakService>();
        services.AddScoped<IRefreshUserTokenKeycloakService, RefreshUserTokenKeycloakService>();
        services.AddScoped<IUpdateUserAttributesKeycloakService, UpdateUserAttributesKeycloakService>();
        services.AddScoped<IUpdateUserKeycloakService, UpdateUserKeycloakService>();

        var brasilApiSettings = configuration.GetSection("IntegrationSettings:BrasilApiSettings").Get<BrasilApiSettings>();
        services.Configure<BrasilApiSettings>(options =>
        {
            options.Url = brasilApiSettings.Url;
        });

        services.AddScoped<IGetAddressByZipcodeService, GetAddressByZipcodeService>();

        var emecSettings = configuration.GetSection("IntegrationSettings:EmecSettings").Get<EmecSettings>();
        services.Configure<EmecSettings>(options =>
        {
            options.Url = emecSettings.Url;
        });

        services.AddScoped<IGetHigherEducationDataService, GetHigherEducationDataService>();

        var jucebSettings = configuration.GetSection("IntegrationSettings:JucebSettings").Get<JucebSettings>();
        services.Configure<JucebSettings>(options =>
        {
            options.Url = jucebSettings.Url;
            options.ClientName = jucebSettings.ClientName;
            options.SecretKey = jucebSettings.SecretKey;
        });

        services.AddScoped<IGetEmpresaByCnpjJucebService, GetEmpresaByCnpjJucebService>();

        var emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>();
        services.Configure<EmailSettings>(options =>
        {
            options.CompanyName = emailSettings.CompanyName;
            options.CompanyAddress = emailSettings.CompanyAddress;
            options.LogoUrl = emailSettings.LogoUrl;
            options.From = emailSettings.From;
            options.SupportEmail = emailSettings.SupportEmail;
        });

        return services;
    }

    private static void AddAWS(IServiceCollection services, IConfiguration configuration)
    {
        // SES
        var sesSettings = configuration.GetSection("AWSSettings:SES").Get<SESSettings>();

        services.Configure<SESSettings>(options =>
        {
            options.AccessKey = sesSettings.AccessKey;
            options.SecretKey = sesSettings.SecretKey;
            options.Region = sesSettings.Region;
        });

        var credentials = new BasicAWSCredentials(sesSettings.AccessKey, sesSettings.SecretKey);
        var sesRegion = RegionEndpoint.GetBySystemName(sesSettings.Region);
        services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(credentials, sesRegion));

        // S3
        var s3Settings = configuration.GetSection("AWSSettings:S3").Get<S3Settings>();

        //services.Configure<S3Settings>(options =>
        //{
        //    options.AccessKey = s3Settings.AccessKey;
        //    options.SecretKey = s3Settings.SecretKey;
        //    options.Region = s3Settings.Region;
        //    options.RootBucket = s3Settings.RootBucket;
        //    options.Domain = s3Settings.Domain;
        //    options.ACL = s3Settings.ACL;
        //});

        services.Configure<AmazonS3Options>(options =>
        {
            options.AccessKey = s3Settings.AccessKey;
            options.SecretKey = s3Settings.SecretKey;
            options.Region = s3Settings.Region;
            options.RootBucket = s3Settings.RootBucket;
            options.Domain = s3Settings.Domain;
            options.ACL  = S3ACL.PublicRead;
        });

        var s3Credentials = new BasicAWSCredentials(s3Settings.AccessKey, s3Settings.SecretKey);
        var s3Region = RegionEndpoint.GetBySystemName(s3Settings.Region);
        services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(s3Credentials, s3Region));

        // SNS
        services.AddSingleton<IAmazonSimpleNotificationService>(_ => new AmazonSimpleNotificationServiceClient(credentials, sesRegion));
    }
}