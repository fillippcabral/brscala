using Branef.BRPlantao.Application.AuditLogs;
using Branef.BRPlantao.Application.Dashboard;
using Branef.BRPlantao.Application.DoctorAffiliations.QueryHandlers;
using Branef.BRPlantao.Application.DoctorDuties.QueryHandlers;
using Branef.BRPlantao.Application.Duties.QueryHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;
using Branef.BRPlantao.Application.DutyApplications.QueryHandlers;
using Branef.BRPlantao.Application.DutyDefinitions.QueryHandlers;
using Branef.BRPlantao.Application.DutySchedules.QueryHandlers;
using Branef.BRPlantao.Application.Groups.QueryHandlers;
using Branef.BRPlantao.Application.Institutions.QueryHandlers;
using Branef.BRPlantao.Application.Localities.QueryHandlers;
using Branef.BRPlantao.Application.MedicalSpecialties.QueryHandlers;
using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.Application.Sectors.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.QueryHandlers;
using Branef.BRPlantao.Application.UserDoctors.QueryHandlers;
using Branef.BRPlantao.Application.UserInstitutions.QueryHandler;
using Branef.BRPlantao.Application.Users.QueryHandlers;
using Conecti.Cqrs.MassTransit;
using Conecti.Cqrs.Requests;
using Microsoft.Extensions.DependencyInjection;

namespace Branef.BRPlantao.Infrastructure.Installers;

public static class QueryInstaller
{
    public static IServiceCollection RegisterQueries(IServiceCollection services)
    {
        //Users
        services.AddSingleton<GetUserByIdQueryHandler>();
        services.AddSingleton<GetUsersQueryHandler>();

        services.AddSingleton<GetMyAccountBackofficeQueryHandler>();
        services.AddSingleton<GetCurrentUserQueryHandler>();

        //UserDoctors
        services.AddSingleton<GetUserDoctorByIdQueryHandler>();
        services.AddSingleton<GetUserDoctorsByDutyShiftQueryHandler>();
        services.AddSingleton<SearchUserDoctorsQueryHandler>();

        //UserInstitution
        services.AddSingleton<GetUserInstitutionsQueryHandler>();
        services.AddSingleton<GetUserInstitutionByIdQueryHandler>();
        services.AddSingleton<GetUnitiesByUserInstitutionIdQueryHandler>();
        services.AddSingleton<GetCurrentUserInstitutionQueryHandler>();
        services.AddSingleton<GetMyAccountInstitutionQueryHandler>();

        //Institutions
        services.AddSingleton<GetInstitutionsQueryHandler>();
        services.AddSingleton<GetInstitutionByIdQueryHandler>();
        services.AddSingleton<GetResponsibleInstitutionByIdQueryHandler>();
        services.AddSingleton<GetUnitsByInstitutionQueryHandler>();
        services.AddSingleton<GetInstitutionsByDoctorIdQueryHandler>();
        services.AddSingleton<GetInstitutionDetailsByDoctorIdQueryHandler>();

        //Sectors
        services.AddSingleton<GetSectorsByInstitutionQueryHandler>();
        services.AddSingleton<GetSectorByIdQueryHandler>();
        services.AddSingleton<GetSectorsCategoriesQueryHandler>();

        //Groups
        services.AddSingleton<GetGroupsByInstitutionQueryHandler>();
        services.AddSingleton<GetGroupByIdQueryHandler>();
        services.AddSingleton<GetGroupsByDoctorQueryHandler>();
        services.AddSingleton<GetGroupSummariesByDoctorQueryHandler>();

        //Shifts
        services.AddSingleton<GetShiftByIdQueryHandler>();
        services.AddSingleton<GetShiftsByInstitutionQueryHandler>();

        //Localities
        services.AddSingleton<GetStatesQueryHandler>();
        services.AddSingleton<GetCitiesQueryHandler>();
        services.AddSingleton<GetAddressByZipcodeQueryHandler>();
        services.AddSingleton<GetActiveHigherEducationInstitutionNamesQueryHandler>();

        //Doctor Affiliations
        services.AddSingleton<GetDoctorAffiliationsByInstitutionIdQueryHandler>();
        services.AddSingleton<GetDoctorAffiliationByIdQueryHandler>();
        services.AddSingleton<GetAffiliationsInvitesByUserIdQueryHandler>();
        services.AddSingleton<GetAffiliationInvitesByInstitutionIdQueryHandler>();
        services.AddSingleton<GetUserDoctorByAffiliationIdQueryHandler>();

        // Duty Definitions
        services.AddSingleton<GetDutyDefinitionByIdQueryHandler>();
        services.AddSingleton<GetActiveDutyDefinitionsByInstitutionIdQueryHandler>();

        // Medical Specialties
        services.AddSingleton<GetMedicalSpecialtiesQueryHandler>();

        // Duties
        services.AddSingleton<GetDutyByIdQueryHandler>();
        services.AddSingleton<GetDutiesQueryHandler>();
        services.AddSingleton<GetDutySummaryByIdQueryHandler>();

        // Doctor Duties
        services.AddSingleton<GetUpcomingDoctorDutiesByInstitutionIdQueryHandler>();
        services.AddSingleton<GetUpcomingDutiesByAutenticatorIdQueryHandler>();
        services.AddSingleton<GetMonthlyDutyDatesByAutenticatorIdQueryHandler>();

        // Duty Schedules
        services.AddSingleton<GetDutyScheduleByInstitutionIdQueryHandler>();
        services.AddSingleton<GetUpcomingDutyScheduleSummariesQueryHandler>();

        // Duty Announcements
        services.AddSingleton<GetDutyAnnouncementsByInstitutionQueryHandler>();
        services.AddSingleton<GetDutyAnnouncementByIdQueryHandler>();
        services.AddSingleton<GetDutyApplicationsByAnnouncementIdQueryHandler>();
        services.AddSingleton<GetDutyAnnouncementsQueryHandler>();
        services.AddSingleton<GetDutyAnnouncementsByUserAutenticatorIdQueryHandler>();
        services.AddSingleton<GetDutyAnnouncementsStatusCountByInstitutionQueryHandler>();

        // Duty Applications
        services.AddSingleton<GetPendingDutyApplicationsByDoctorQueryHandler>();

        // Reports
        services.AddSingleton<GetDutyHistoryQueryHandler>();
        services.AddSingleton<GetDutyAnnouncementHistoryQueryHandler>();
        services.AddSingleton<GetDutyExchangeHistoryQueryHandler>();
        services.AddSingleton<ExportDutyHistoryQueryHandler>();
        services.AddSingleton<ExportDutyAnnouncementHistoryQueryHandler>();
        services.AddSingleton<ExportDutyExchangeHistoryQueryHandler>();
        services.AddSingleton<GetUserExportRequestsQueryHandler>();

        // Audit Logs
        services.AddSingleton<GetAuditLogsQueryHandler>();
        services.AddSingleton<ExportAuditLogsQueryHandler>();

        // Dashboard
        services.AddSingleton<GetInstitutionsSummaryQueryHandler>();
        services.AddSingleton<GetInstitutionsGrowthQueryHandler>();
        services.AddSingleton<GetDashboardMetricsQueryHandler>();
        services.AddSingleton<GetUnitSummaryQueryHandler>();
        services.AddSingleton<GetSectorSummaryQueryHandler>();
        services.AddSingleton<GetDashboardSectorsQueryHandler>();

        services.AddSingleton<IRequestBus>(a =>
        {
            var queryBus = a.GetService<MemoryContainerBus>() ?? throw new Exception("queryBus is not found");

            //Users
            var getUserByIdQueryHandler = a.GetService<GetUserByIdQueryHandler>();
            queryBus.Register(getUserByIdQueryHandler);

            var getUsersQueryHandler = a.GetService<GetUsersQueryHandler>();
            queryBus.Register(getUsersQueryHandler);

            var getCurrentUserQueryHandler = a.GetService<GetCurrentUserQueryHandler>();
            queryBus.Register(getCurrentUserQueryHandler);

            var getMyAccountBackofficeQueryHandler = a.GetService<GetMyAccountBackofficeQueryHandler>();
            queryBus.Register(getMyAccountBackofficeQueryHandler);

            //User Doctors
            var getUserDoctorByIdQueryHandler = a.GetService<GetUserDoctorByIdQueryHandler>();
            queryBus.Register(getUserDoctorByIdQueryHandler);

            var getUserDoctorsByDutyShiftQueryHandler = a.GetService<GetUserDoctorsByDutyShiftQueryHandler>();
            queryBus.Register(getUserDoctorsByDutyShiftQueryHandler);

            //User Institutions
            var getUsersByInstitutionIdQueryHandler = a.GetService<GetUserInstitutionsQueryHandler>();
            queryBus.Register(getUsersByInstitutionIdQueryHandler);

            var getCurrentUserInstitutionQueryHandler = a.GetService<GetCurrentUserInstitutionQueryHandler>();
            queryBus.Register(getCurrentUserInstitutionQueryHandler);

            var getMyAccountInstitutionQueryHandler = a.GetService<GetMyAccountInstitutionQueryHandler>();
            queryBus.Register(getMyAccountInstitutionQueryHandler);

            var getUserInstitutionByIdQueryHandler = a.GetService<GetUserInstitutionByIdQueryHandler>();
            queryBus.Register(getUserInstitutionByIdQueryHandler);

            //Institutions
            var getInstitutionsQueryHandler = a.GetService<GetInstitutionsQueryHandler>();
            queryBus.Register(getInstitutionsQueryHandler);

            var getInstitutionByIdQueryHandler = a.GetService<GetInstitutionByIdQueryHandler>();
            queryBus.Register(getInstitutionByIdQueryHandler);

            var getResponsibleInstitutionByIdQueryHandler = a.GetService<GetResponsibleInstitutionByIdQueryHandler>();
            queryBus.Register(getResponsibleInstitutionByIdQueryHandler);

            var getUnitiesByInstitutionQueryHandler = a.GetService<GetUnitsByInstitutionQueryHandler>();
            queryBus.Register(getUnitiesByInstitutionQueryHandler);

            var getInstitutionsByDoctorIdQueryHandler = a.GetService<GetInstitutionsByDoctorIdQueryHandler>();
            queryBus.Register(getInstitutionsByDoctorIdQueryHandler);

            var getInstitutionDetailsByDoctorIdQueryHandler = a.GetService<GetInstitutionDetailsByDoctorIdQueryHandler>();
            queryBus.Register(getInstitutionDetailsByDoctorIdQueryHandler);

            var getUserInstitutionUnitiesByIdQueryHandler = a.GetService<GetUnitiesByUserInstitutionIdQueryHandler>();
            queryBus.Register(getUserInstitutionUnitiesByIdQueryHandler);

            //Sectors
            var getSectorsByInstitutionQueryHandler = a.GetService<GetSectorsByInstitutionQueryHandler>();
            queryBus.Register(getSectorsByInstitutionQueryHandler);

            var getSectorByIQueryHandler = a.GetService<GetSectorByIdQueryHandler>();
            queryBus.Register(getSectorByIQueryHandler);

            var getSectorsCategoriesQueryHandler = a.GetService<GetSectorsCategoriesQueryHandler>();
            queryBus.Register(getSectorsCategoriesQueryHandler);

            //Groups
            var getGroupsByInstitutionQueryHandler = a.GetService<GetGroupsByInstitutionQueryHandler>();
            queryBus.Register(getGroupsByInstitutionQueryHandler);

            var getGroupByIdQueryHandler = a.GetService<GetGroupByIdQueryHandler>();
            queryBus.Register(getGroupByIdQueryHandler);

            var getGroupsByDoctorQueryHandler = a.GetService<GetGroupsByDoctorQueryHandler>();
            queryBus.Register(getGroupsByDoctorQueryHandler);

            var getGroupSummariesByDoctorQueryHandler = a.GetService<GetGroupSummariesByDoctorQueryHandler>();
            queryBus.Register(getGroupSummariesByDoctorQueryHandler);

            //Shifts
            var getShiftByIdQueryHandler = a.GetService<GetShiftByIdQueryHandler>();
            queryBus.Register(getShiftByIdQueryHandler);

            var getShiftsByInstitutionQueryHandler = a.GetService<GetShiftsByInstitutionQueryHandler>();
            queryBus.Register(getShiftsByInstitutionQueryHandler);

            //Localities
            var getStatesQueryHandler = a.GetService<GetStatesQueryHandler>();
            queryBus.Register(getStatesQueryHandler);

            var getCitiesQueryHandler = a.GetService<GetCitiesQueryHandler>();
            queryBus.Register(getCitiesQueryHandler);

            var getAddressByZipcodeQueryHandler = a.GetService<GetAddressByZipcodeQueryHandler>();
            queryBus.Register(getAddressByZipcodeQueryHandler);

            var getActiveHigherEducationInstitutionNamesQueryHandler = a.GetService<GetActiveHigherEducationInstitutionNamesQueryHandler>();
            queryBus.Register(getActiveHigherEducationInstitutionNamesQueryHandler);

            //Doctor Affiliations
            var getInstitutionDoctorAffiliationsQueryHandler = a.GetService<GetDoctorAffiliationsByInstitutionIdQueryHandler>();
            queryBus.Register(getInstitutionDoctorAffiliationsQueryHandler);

            var getInstitutionDoctorAffiliationByIdQueryHandler = a.GetService<GetDoctorAffiliationByIdQueryHandler>();
            queryBus.Register(getInstitutionDoctorAffiliationByIdQueryHandler);

            var getUserDoctorByAffiliationIdQueryHandler = a.GetService<GetUserDoctorByAffiliationIdQueryHandler>();
            queryBus.Register(getUserDoctorByAffiliationIdQueryHandler);

            //Duty Definitions
            var getDutyDefinitionByIdQueryHandler = a.GetService<GetDutyDefinitionByIdQueryHandler>();
            queryBus.Register(getDutyDefinitionByIdQueryHandler);
            var getAffiliationsInvitesByUserIdQueryHandler = a.GetService<GetAffiliationsInvitesByUserIdQueryHandler>();
            queryBus.Register(getAffiliationsInvitesByUserIdQueryHandler);

            var getAffiliationInvitesByInstitutionIdQueryHandler = a.GetService<GetAffiliationInvitesByInstitutionIdQueryHandler>();
            queryBus.Register(getAffiliationInvitesByInstitutionIdQueryHandler);

            var getActiveDutyDefinitionsByInstitutionIdQueryHandler = a.GetService<GetActiveDutyDefinitionsByInstitutionIdQueryHandler>();
            queryBus.Register(getActiveDutyDefinitionsByInstitutionIdQueryHandler);

            // Medical Specialties
            var getMedicalSpecialtiesQueryHandler = a.GetService<GetMedicalSpecialtiesQueryHandler>();
            queryBus.Register(getMedicalSpecialtiesQueryHandler);

            // Duties
            var getDutyByIdQueryHandler = a.GetService<GetDutyByIdQueryHandler>();
            queryBus.Register(getDutyByIdQueryHandler);

            var getDutiesQueryHandler = a.GetService<GetDutiesQueryHandler>();
            queryBus.Register(getDutiesQueryHandler);

            var getDutySummaryByIdQueryHandler = a.GetService<GetDutySummaryByIdQueryHandler>();
            queryBus.Register(getDutySummaryByIdQueryHandler);

            // Doctor Duties
            var getUpcomingDoctorDutiesByInstitutionIdQueryHandler = a.GetService<GetUpcomingDoctorDutiesByInstitutionIdQueryHandler>();
            queryBus.Register(getUpcomingDoctorDutiesByInstitutionIdQueryHandler);

            var getUpcomingDutiesByAutenticatorIdQueryHandler = a.GetService<GetUpcomingDutiesByAutenticatorIdQueryHandler>();
            queryBus.Register(getUpcomingDutiesByAutenticatorIdQueryHandler);

            var getMonthlyDutyDatesByAutenticatorIdQueryHandler = a.GetService<GetMonthlyDutyDatesByAutenticatorIdQueryHandler>();
            queryBus.Register(getMonthlyDutyDatesByAutenticatorIdQueryHandler);

            // Duty Schedules
            var getDutyScheduleByInstitutionIdQueryHandler = a.GetService<GetDutyScheduleByInstitutionIdQueryHandler>();
            queryBus.Register(getDutyScheduleByInstitutionIdQueryHandler);

            var getUpcomingDutyScheduleSummariesQueryHandler = a.GetService<GetUpcomingDutyScheduleSummariesQueryHandler>();
            queryBus.Register(getUpcomingDutyScheduleSummariesQueryHandler);

            // Duty Announcements
            var getDutyAnnouncementsByInstitutionQueryHandler = a.GetService<GetDutyAnnouncementsByInstitutionQueryHandler>();
            queryBus.Register(getDutyAnnouncementsByInstitutionQueryHandler);

            var getDutyAnnouncementByIdQueryHandler = a.GetService<GetDutyAnnouncementByIdQueryHandler>();
            queryBus.Register(getDutyAnnouncementByIdQueryHandler);

            var getDutyApplicationsByAnnouncementIdQueryHandler = a.GetService<GetDutyApplicationsByAnnouncementIdQueryHandler>();
            queryBus.Register(getDutyApplicationsByAnnouncementIdQueryHandler);

            var getDutyAnnouncementsQueryHandler = a.GetService<GetDutyAnnouncementsQueryHandler>();
            queryBus.Register(getDutyAnnouncementsQueryHandler);

            var getDutyAnnouncementsByUserAutenticatorIdQueryHandler = a.GetService<GetDutyAnnouncementsByUserAutenticatorIdQueryHandler>();
            queryBus.Register(getDutyAnnouncementsByUserAutenticatorIdQueryHandler);

            var getDutyAnnouncementsStatusCountByInstitutionQueryHandler = a.GetService<GetDutyAnnouncementsStatusCountByInstitutionQueryHandler>();
            queryBus.Register(getDutyAnnouncementsStatusCountByInstitutionQueryHandler);

            // Duty Applications
            var getPendingDutyApplicationsByDoctorQueryHandler = a.GetService<GetPendingDutyApplicationsByDoctorQueryHandler>();
            queryBus.Register(getPendingDutyApplicationsByDoctorQueryHandler);

            // Reports
            var getDutyHistoryQueryHandler = a.GetService<GetDutyHistoryQueryHandler>();
            queryBus.Register(getDutyHistoryQueryHandler);

            var getDutyAnnouncementHistoryQueryHandler = a.GetService<GetDutyAnnouncementHistoryQueryHandler>();
            queryBus.Register(getDutyAnnouncementHistoryQueryHandler);

            var getDutyExchangeHistoryQueryHandler = a.GetService<GetDutyExchangeHistoryQueryHandler>();
            queryBus.Register(getDutyExchangeHistoryQueryHandler);

            var exportDutyHistoryQueryHandler = a.GetService<ExportDutyHistoryQueryHandler>();
            queryBus.Register(exportDutyHistoryQueryHandler);

            var exportDutyAnnouncementHistoryQueryHandler = a.GetService<ExportDutyAnnouncementHistoryQueryHandler>();
            queryBus.Register(exportDutyAnnouncementHistoryQueryHandler);

            var exportDutyExchangeHistoryQueryHandler = a.GetService<ExportDutyExchangeHistoryQueryHandler>();
            queryBus.Register(exportDutyExchangeHistoryQueryHandler);

            var getUserExportRequestsQueryHandler = a.GetService<GetUserExportRequestsQueryHandler>();
            queryBus.Register(getUserExportRequestsQueryHandler);

            // Audit Logs
            var getAuditLogsQueryHandler = a.GetService<GetAuditLogsQueryHandler>();
            queryBus.Register(getAuditLogsQueryHandler);

            var exportAuditLogsQueryHandler = a.GetService<ExportAuditLogsQueryHandler>();
            queryBus.Register(exportAuditLogsQueryHandler);

            // Dashboard
            var getInstitutionsSummaryQueryHandler = a.GetService<GetInstitutionsSummaryQueryHandler>();
            queryBus.Register(getInstitutionsSummaryQueryHandler);

            var getInstitutionsGrowthQueryHandler = a.GetService<GetInstitutionsGrowthQueryHandler>();
            queryBus.Register(getInstitutionsGrowthQueryHandler);

            var getDashboardMetricsQueryHandler = a.GetService<GetDashboardMetricsQueryHandler>();
            queryBus.Register(getDashboardMetricsQueryHandler);

            var getUnitSummaryQueryHandler = a.GetService<GetUnitSummaryQueryHandler>();
            queryBus.Register(getUnitSummaryQueryHandler);

            var getSectorSummaryQueryHandler = a.GetService<GetSectorSummaryQueryHandler>();
            queryBus.Register(getSectorSummaryQueryHandler);

            var getDashboardSectorsQueryHandler = a.GetService<GetDashboardSectorsQueryHandler>();
            queryBus.Register(getDashboardSectorsQueryHandler);

            return queryBus;
        });
        return services;
    }

}
