using Branef.BRPlantao.Application.DoctorAffiliations.EventHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.EventHandlers;
using Branef.BRPlantao.Application.DutyDefinitions.EventHandlers;
using Branef.BRPlantao.Application.DutyRecurrences.EventHandlers;
using Branef.BRPlantao.Application.Institutions.EventHandlers;
using Branef.BRPlantao.Application.Reports.EventHandlers;
using Branef.BRPlantao.Application.UserInstitutions.EventHandlers;
using Branef.BRPlantao.Domain.DoctorAffiliations.Events;
using Branef.BRPlantao.Domain.DutyAnnouncements.Events;
using Branef.BRPlantao.Domain.DutyDefinitions.Events;
using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.Institutions.Events;
using Branef.BRPlantao.Domain.Reports.Events;
using Branef.BRPlantao.Domain.Users.Events;
using Branef.BRPlantao.Infrastructure.Wrapers;
using Conecti.Cqrs.Events;
using Conecti.Cqrs.MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Branef.BRPlantao.Infrastructure.Installers;

public static class EventBusInstaller
{
    public static IServiceCollection RegisterEventsBus(IServiceCollection services)
    {
        services.AddSingleton<SnsEventBus>();

        // Institution
        services.AddSingleton<UnitInstitutionUserCreatedDomainEventHandler>();
        services.AddSingleton<InstitutionActivatedDomainEventHandler>();

        // Duty Definitions
        services.AddSingleton<DutyDefinitionCreatedEventHandler>();

        // Duty Recurrences
        services.AddSingleton<DutyRecurrenceCreatedEventHandler>();
        services.AddSingleton<DutyRecurrenceUpdatedEventHandler>();
        services.AddSingleton<DutyRecurrenceCanceledEventHandler>();

        // Duty Announcements
        services.AddSingleton<DutyAnnoucentmentClosedEventHandler>();

        // Doctor Affiliation
        services.AddSingleton<DoctorAffiliationCreatedEventHandler>();

        // UserInstitution
        services.AddSingleton<UserInstitutionUpdatedEventHandler>();

        // Export Reports
        services.AddSingleton<ExportRequestCreatedEventHandler>();

        services.AddSingleton<IEventBus>(a =>
        {
            var memoryBus = a.GetService<MemoryContainerBus>() ?? throw new Exception("MemoryContainerBus is not found. Make sure CommandBusInstaller.RegisterBus is called before EventBusInstaller.RegisterEventsBus.");
            var snsBus = a.GetRequiredService<SnsEventBus>();

            var compositeEventBus = new CompositeEventBus(memoryBus, snsBus);

            // Institution
            var unitUserCreatedDomainEventHandler = a.GetRequiredService<UnitInstitutionUserCreatedDomainEventHandler>();
            var wrappedUnitUserCreatedHandler = AuditLogWrapper.WrapEventWithAuditLog<UnitUserCreatedDomainEvent>(unitUserCreatedDomainEventHandler, a);
            memoryBus.Register(wrappedUnitUserCreatedHandler);

            var institutionActivatedDomainEventHandler = a.GetRequiredService<InstitutionActivatedDomainEventHandler>();
            var wrappedInstitutionActivatedHandler = AuditLogWrapper.WrapEventWithAuditLog<InstitutionActivatedDomainEvent>(institutionActivatedDomainEventHandler, a);
            memoryBus.Register(wrappedInstitutionActivatedHandler);

            // Duty Definitions
            var dutyDefinitionCreatedEventHandler = a.GetRequiredService<DutyDefinitionCreatedEventHandler>();
            memoryBus.Register(dutyDefinitionCreatedEventHandler);

            // Duty Recurrences
            var dutyRecurrenceCreatedEventHandler = a.GetRequiredService<DutyRecurrenceCreatedEventHandler>();
            var wrappedDutyRecurrenceCreatedHandler = AuditLogWrapper.WrapEventWithAuditLog<DutyRecurrenceCreatedEvent>(dutyRecurrenceCreatedEventHandler, a);
            memoryBus.Register(wrappedDutyRecurrenceCreatedHandler);

            var dutyRecurrenceUpdatedEventHandler = a.GetRequiredService<DutyRecurrenceUpdatedEventHandler>();
            var wrappedDutyRecurrenceUpdatedHandler = AuditLogWrapper.WrapEventWithAuditLog<DutyRecurrenceUpdatedEvent>(dutyRecurrenceUpdatedEventHandler, a);
            memoryBus.Register(wrappedDutyRecurrenceUpdatedHandler);

            var dutyRecurrenceCanceledEventHandler = a.GetRequiredService<DutyRecurrenceCanceledEventHandler>();
            var wrappedDutyRecurrenceCanceledHandler = AuditLogWrapper.WrapEventWithAuditLog<DutyRecurrenceCanceledEvent>(dutyRecurrenceCanceledEventHandler, a);
            memoryBus.Register(wrappedDutyRecurrenceCanceledHandler);

            // Duty Announcements
            var dutyAnnoucentmentClosedEventHandler = a.GetRequiredService<DutyAnnoucentmentClosedEventHandler>();
            var wrappedDutyAnnoucentmentClosedHandler = AuditLogWrapper.WrapEventWithAuditLog<DutyAnnoucentmentClosedEvent>(dutyAnnoucentmentClosedEventHandler, a);
            memoryBus.Register(wrappedDutyAnnoucentmentClosedHandler);

            // Doctor Affiliation
            var doctorAffiliationCreatedEventHandler = a.GetRequiredService<DoctorAffiliationCreatedEventHandler>();
            var wrappedDoctorAffiliationCreatedHandler = AuditLogWrapper.WrapEventWithAuditLog<DoctorAffiliationCreatedEvent>(doctorAffiliationCreatedEventHandler, a);
            memoryBus.Register(wrappedDoctorAffiliationCreatedHandler);

            // UserInstitution
            var userInstitutionUpdatedEventHandler = a.GetRequiredService<UserInstitutionUpdatedEventHandler>();
            var wrappedUserInstitutionUpdatedHandler = AuditLogWrapper.WrapEventWithAuditLog<UserInstitutionUpdatedEvent>(userInstitutionUpdatedEventHandler, a);
            memoryBus.Register(wrappedUserInstitutionUpdatedHandler);

            // Export Reports
            var exportRequestCreatedHandler = a.GetRequiredService<ExportRequestCreatedEventHandler>();
            memoryBus.Register<ExportRequestCreatedEvent>(exportRequestCreatedHandler);

            return compositeEventBus;
        });

        return services;
    }
}