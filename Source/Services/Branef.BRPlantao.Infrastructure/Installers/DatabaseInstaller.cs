using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.Localities.Services;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Domain.MedicalSpecialty;
using Branef.BRPlantao.Domain.Notifications.Repositories;
using Branef.BRPlantao.Domain.ProcessedEvents;
using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Infrastructure.AuditLogs;
using Branef.BRPlantao.Infrastructure.Database.Maps;
using Branef.BRPlantao.Infrastructure.Database.Repositories;
using Conecti.Data.ConnectionStrings;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using FluentNHibernate.Conventions.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NHibernate;
using NHibernate.Dialect;
using NHibernate.Dialect.Function;
using NHibernate.Event;

namespace Branef.BRPlantao.Infrastructure.Installers;

public static class DatabaseInstaller
{
    public static ISessionFactory CreateNHFactory(IConfiguration configuration, string connectionStringName)
    {
        var connection = configuration.ConnectionString(connectionStringName);

        var db = MsSqlConfiguration.MsSql2012
            .IsolationLevel(System.Data.IsolationLevel.ReadCommitted)
            .ConnectionString(connection.ConnectionString)
            .Dialect<CustomMsSql2012Dialect>();

        #if DEBUG
            db = db.ShowSql();
        #endif

        var auditInterceptor = new NHibernateAuditInterceptor();

        return Fluently
            .Configure()
            .Database(db)
            .Mappings(m => m
                .FluentMappings
                .AddFromAssemblyOf<DatabaseAssembly>()
                .Conventions.Add(DefaultLazy.Never()))
            .ExposeConfiguration(cfg =>
            {
                cfg.AppendListeners(ListenerType.PostInsert, new IPostInsertEventListener[] { auditInterceptor });
                cfg.AppendListeners(ListenerType.PostUpdate, new IPostUpdateEventListener[] { auditInterceptor });
                cfg.AppendListeners(ListenerType.PostDelete, new IPostDeleteEventListener[] { auditInterceptor });
            })
            .BuildSessionFactory();
    }

    public static IServiceCollection RegisterRepositories(IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserNHRepository>();
        services.AddScoped<IEmailNotificationRepository, NotificationNHRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogNHRepository>();
        services.AddScoped<IProcessedEventRepository, ProcessedEventNHRepository>();
        services.AddScoped<IInstitutionRepository, InstitutionNHRepository>();
        services.AddScoped<IDutyDefinitionRepository, DutyDefinitionNHRepository>();
        services.AddScoped<IMedicalSpecialtyRepository, MedicalSpecialtyNHRepository>();
        services.AddScoped<IDutyRecurrenceRepository, DutyRecurrenceNHRepository>();
        services.AddScoped<IDutyScheduleRepository, DutyScheduleNHRepository>();
        services.AddScoped<IDoctorAffiliationRepository, DoctorAffiliationNHRepository>();
        services.AddScoped<IAffiliationInviteRepository, AffiliationInviteNHRepository>();
        services.AddScoped<IDutyAnnouncementRepository, DutyAnnouncementNHRepository>();
        services.AddScoped<ILocalityRepository, LocalityNHRepository>();
        services.AddScoped<IExportRequestRepository, ExportRequestNHRepository>();

        return services;
    }

}

public class CustomMsSql2012Dialect : MsSql2012Dialect
{
    public CustomMsSql2012Dialect()
    {
        RegisterFunction("collate", new SQLFunctionTemplate(NHibernateUtil.String, "?1 COLLATE SQL_Latin1_General_CP1_CI_AI ?2"));
    }
}
