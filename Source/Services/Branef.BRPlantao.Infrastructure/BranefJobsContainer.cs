using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Branef.BRPlantao.Application.Reports.Contracts;
using Branef.BRPlantao.Application.Reports.Export;
using Branef.BRPlantao.Application.Reports.Strategies;
using Branef.BRPlantao.Infrastructure.Installers;
using Branef.BRPlantao.Infrastructure.Jobs;
using Branef.BRPlantao.Infrastructure.Providers;
using Branef.BRPlantao.SharedKernel.Configurations;
using Branef.BRPlantao.SharedKernel.Constants;
using Branef.BRPlantao.SharedKernel.Providers;
using Conecti.Cache;
using Conecti.Data.Nhibernate;
using Conecti.Storage.Files;
using Conecti.Trace.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Branef.BRPlantao.Infrastructure;

public class BranefJobsContainer
{
    public static void Install(IConfiguration configuration, IServiceCollection services)
    {
        var nhFactory = DatabaseInstaller.CreateNHFactory(configuration, GlobalConstants.DefaultConnectionStringName);
        services.AddNhibernate(nhFactory);
        services.AddTrace().WithGuidProvider();
        DatabaseInstaller.RegisterRepositories(services);
        QueryInstaller.RegisterQueries(services);

        var s3Settings = configuration.GetSection("AWSSettings:S3").Get<S3Settings>();
        services.Configure<S3Settings>(options =>
        {
            options.AccessKey = s3Settings.AccessKey;
            options.SecretKey = s3Settings.SecretKey;
            options.Region = s3Settings.Region;
            options.RootBucket = s3Settings.RootBucket;
            options.Domain = s3Settings.Domain;
            options.ACL = s3Settings.ACL;
        });

        var s3Credentials = new BasicAWSCredentials(s3Settings.AccessKey, s3Settings.SecretKey);
        var s3Region = RegionEndpoint.GetBySystemName(s3Settings.Region);
        services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(s3Credentials, s3Region));
        services.AddSingleton<IFileService, S3FileSystem>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddSingleton<IExportQueryStrategy, ExportAuditLogsStrategy>();
        services.AddSingleton<IExportQueryStrategy, ExportDutyHistoryStrategy>();
        services.AddSingleton<IExportQueryStrategy, ExportDutyAnnouncementHistoryStrategy>();
        services.AddSingleton<IExportQueryStrategy, ExportDutyExchangeHistoryStrategy>();
        services.AddSingleton<IExportQueryExecutor, ExportQueryExecutor>();
        services.AddSingleton<IExportJobDispatcher, HangfireExportJobDispatcher>();
    }
}
