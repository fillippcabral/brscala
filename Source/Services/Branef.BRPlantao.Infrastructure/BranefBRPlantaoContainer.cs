using Amazon.S3;
using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Application.Institutions.Services;
using Branef.BRPlantao.Application.Reports.Contracts;
using Branef.BRPlantao.Application.Users.Services;
using Branef.BRPlantao.Domain.DutyAnnouncements.Services;
using Branef.BRPlantao.Domain.DutySchedules.Entities.Services;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Institutions.Services;
using Branef.BRPlantao.Domain.Localities.Services;
using Branef.BRPlantao.Domain.Security;
using Branef.BRPlantao.Domain.Users.Services;
using Branef.BRPlantao.Infrastructure.Installers;
using Branef.BRPlantao.Infrastructure.Jobs;
using Branef.BRPlantao.Infrastructure.Providers;
using Branef.BRPlantao.Infrastructure.Services.Security;
using Branef.BRPlantao.SharedKernel.Configurations;
using Branef.BRPlantao.SharedKernel.Constants;
using Branef.BRPlantao.SharedKernel.Providers;
using Branef.BRPlantao.SharedKernel.Services.Files;
using Branef.BRPlantao.SharedKernel.Services.Notifications;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cache;
using Conecti.Data.Nhibernate;
using Conecti.Notification;
using Conecti.Storage.Files;
using Conecti.Trace.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Branef.BRPlantao.Infrastructure;

public class BranefBRPlantaoContainer
{
    public static void Install(IConfiguration configuration, IServiceCollection services, bool isLambda = false)
    {
        var nhFactory = DatabaseInstaller.CreateNHFactory(configuration, GlobalConstants.DefaultConnectionStringName);

        var appSettings = configuration.GetSection("AppSettings").Get<AppSettings>();

        services.Configure<AppSettings>(options =>
        {
            options.ApiUrl = appSettings?.ApiUrl;
            options.AppSettingsApplications = appSettings?.AppSettingsApplications ?? new AppSettingsApplications
            {
                BackofficeUrl = appSettings?.AppSettingsApplications?.BackofficeUrl,
                InstitutionUrl = appSettings?.AppSettingsApplications?.InstitutionUrl
            };
        });

        var compactTokenSettings = configuration.GetSection("CompactTokenSettings").Get<CompactTokenSettings>();
        services.Configure<CompactTokenSettings>(options =>
        {
            options.SecretKey = compactTokenSettings?.SecretKey;
        });

        services.AddNhibernate(nhFactory);
        services.AddTrace().WithGuidProvider();
        services.AddCache(new CacheOptions(CacheType.LocalMemory));
        services.AddHttpClient();
        services.AddDistributedMemoryCache();
        services.AddHttpContextAccessor();

        DatabaseInstaller.RegisterRepositories(services);
        IntegrationInstaller.RegisterIntegrationServices(services, configuration);

        RegisterDomainServices(configuration, services);
        RegisterApplicationServices(configuration, services);
        RegisterServices(configuration, services);
        RegisterProviders(configuration, services);

        CommandBusInstaller.RegisterBus(services, isLambda);
        CommandBusInstaller.RegisterCommandsBus(services);
        QueryInstaller.RegisterQueries(services);
        EventBusInstaller.RegisterEventsBus(services);
    }

    private static IServiceCollection RegisterServices(IConfiguration configuration, IServiceCollection services)
    {
        services.AddSingleton<IIdentityAcl, MockIdentityAcl>();
        services.AddSingleton<ICompactTokenGenerator, CompactTokenGenerator>();
        services.AddSingleton<IFileService, S3FileSystem>();
        services.AddSingleton<IAmazonS3, AmazonS3Client>();
        services.AddSingleton<IFileTransferService, FileTransferService>();
        services.AddSingleton<IExportJobDispatcher, HangfireExportJobDispatcher>();

        return services;
    }

    private static IServiceCollection RegisterProviders(IConfiguration configuration, IServiceCollection services)
    {
        services.AddNotification();
        services.AddSingleton<ISendEmailNotificationService, SendEmailNotificationService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        return services;
    }

    private static IServiceCollection RegisterDomainServices(IConfiguration configuration, IServiceCollection services)
    {
        // Users
        services.AddSingleton<ICreateUserFactory, CreateUserFactory>();
        services.AddSingleton<ICreateUserInstitutionStrategy, CreateUserInstitutionStrategy>();
        services.AddSingleton<ICreateUserBackofficeStrategy, CreateUserBackofficeStrategy>();
        services.AddSingleton<ICreateUserDoctorStrategy, CreateUserDoctorStrategy>();
        services.AddSingleton<ISendFirstAccessEmailService, SendFirstAccessEmailService>();

        //Institutions
        services.AddScoped<ICompanyDataProvider, JucebCompanyDataProvider>();
        services.AddScoped<IEnrichInstitutionAddressFromCnpjService, EnrichInstitutionAddressFromCnpjService>();
        services.AddScoped<ICreatePublicInstitutionStrategy, CreatePublicInstitutionStrategy>();
        services.AddScoped<ICreatePrivateInstitutionStrategy, CreatePrivateInstitutionStrategy>();
        services.AddScoped<ICreateHeadInstitutionStrategy, CreateHeadInstitutionStrategy>();
        services.AddSingleton<ICreateUnitInstitutionStrategy, CreateUnitInstitutionStrategy>();
        services.AddSingleton<ICreateInstitutionFactory, CreateInstitutionFactory>();

        // Duty Schedules
        services.AddSingleton<IHandleScheduleRecurrenceCoordinator, HandleScheduleRecurrenceCoordinator>();
        services.AddSingleton<IGenerateDutyScheduleService, GenerateDutyScheduleService>();
        services.AddSingleton<IHandleDutyDefinitionPropagationService, HandleDutyDefinitionPropagationService>();
        services.AddSingleton<IValidateDoctorCommitmentsService, ValidateDoctorCommitmentsService>();

        // Duties
        services.AddSingleton<IHandleDutyConflictService, HandleDutyConflictService>();

        // Duty Announcements
        services.AddSingleton<ICreateDutyAnnouncementFactory, CreateDutyAnnouncementFactory>();

        return services;
    }

    private static IServiceCollection RegisterApplicationServices(IConfiguration configuration, IServiceCollection services)
    {
        // Services
        services.AddScoped<ISearchLocalityService, SearchLocalityService>();
        services.AddSingleton<IValidateCNPJService, ValidateCNPJService>();
        services.AddScoped<ICreateUserService, CreateUserService>();
        services.AddSingleton<ICreateKeycloakUserService, CreateKeycloakUserService>();
        services.AddSingleton<IFetchDutyContextService, FetchDutyContextService>();
        services.AddScoped<IAssignDutyByDayDoctorService, AssignDutyByDayDoctorService>();

        return services;
    }
}