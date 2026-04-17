using Branef.BRPlantao.Application.AuditLogs.CommandHandlers;
using Branef.BRPlantao.Application.Reports.CommandHandlers;
using Branef.BRPlantao.Application.Reports.Validators;
using Branef.BRPlantao.Application.Auths.CommandHandlers;
using Branef.BRPlantao.Application.Auths.Commands;
using Branef.BRPlantao.Application.Auths.Validators;
using Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;
using Branef.BRPlantao.Application.DoctorAffiliations.Validators;
using Branef.BRPlantao.Application.Duties.CommandHandlers;
using Branef.BRPlantao.Application.Duties.Validators;
using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.Validators;
using Branef.BRPlantao.Application.DutyApplications.CommandHandlers;
using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using Branef.BRPlantao.Application.DutyDefinitions.Validators;
using Branef.BRPlantao.Application.DutySchedules.CommandHandlers;
using Branef.BRPlantao.Application.DutySchedules.Validators;
using Branef.BRPlantao.Application.Groups.CommandHandlers;
using Branef.BRPlantao.Application.Groups.Validators;
using Branef.BRPlantao.Application.Institutions.CommandHandlers;
using Branef.BRPlantao.Application.Institutions.Commands;
using Branef.BRPlantao.Application.Institutions.Validators;
using Branef.BRPlantao.Application.Sectors.CommandHandlers;
using Branef.BRPlantao.Application.Sectors.Validators;
using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using Branef.BRPlantao.Application.Shifts.Validators;
using Branef.BRPlantao.Application.UserDoctors.CommandHandlers;
using Branef.BRPlantao.Application.UserDoctors.Validators;
using Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;
using Branef.BRPlantao.Application.UserInstitutions.Validators;
using Branef.BRPlantao.Application.Users.CommandHandlers;
using Branef.BRPlantao.Application.Users.Validators;
using Branef.BRPlantao.Infrastructure.Wrapers;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.MassTransit;
using Conecti.Cqrs.MassTransit.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Branef.BRPlantao.Infrastructure.Installers;

public static class CommandBusInstaller
{
    public static IServiceCollection RegisterBus(IServiceCollection services, bool isLambda = false)
    {
        services.AddBus(a =>
        {
            a.AddMemory();

            if (isLambda)
            {
                a.AddLoopback();
            }
        });
        return services;
    }

    public static void RegisterCommandsBus(IServiceCollection services)
    {
        //Auth
        services.AddSingleton<ChangePasswordCommandHandler>();
        services.AddSingleton<ForgotPasswordCommandHandler>();
        services.AddSingleton<LoginCommandHandler>();
        services.AddSingleton<LogoutCommandHandler>();
        services.AddSingleton<RefreshTokenCommandHandler>();
        services.AddSingleton<ResetPasswordCommandHandler>();
        services.AddSingleton<ResendVerifyEmailCommandHandler>();
        services.AddSingleton<VerifyEmailCommandHandler>();
        services.AddSingleton<SetUserApplicationTypeCommandHandler>();

        //Users
        services.AddSingleton<CreateBackOfficeUserCommandHandler>();
        services.AddSingleton<CreateUserDoctorCommandHandler>();
        services.AddSingleton<CreateUserInstitutionCommandHandler>();
        services.AddSingleton<UpdateUserInstitutionCommandHandler>();
        services.AddSingleton<UnlinkUserInstitutionCommandHandler>();
        services.AddSingleton<CreateBackOfficeUserCommand>();
        services.AddSingleton<UpdateUserCommandHandler>();
        services.AddSingleton<UpdateUserProfilePictureCommandHandler>();
        services.AddSingleton<AddUserDoctorProfessionalRecordCommandHandler>();
        services.AddSingleton<UpdateUserDoctorProfessionalRecordCommandHandler>();
        services.AddSingleton<UpdateUserDoctorCommandHandler>();
        services.AddSingleton<DeleteUserCommandHandler>();
        services.AddSingleton<ActivateUserCommandHandler>();
        services.AddSingleton<DeactivateUserCommandHandler>();
        services.AddSingleton<UpdateMyAccountBackofficeCommandHandler>();
        services.AddSingleton<UpdateMyAccountInstitutionCommandHandler>();
        services.AddSingleton<ChangeMyPasswordCommandHandler>();

        //Institutions
        services.AddSingleton<CreateInstitutionCommandHandler>();
        services.AddSingleton<CreateInstitutionCommandValidator>();
        services.AddSingleton<ActivateInstitutionCommandHandler>();
        services.AddSingleton<RemoveInstitutionCommandHandler>();
        services.AddSingleton<UpdateInstitutionCommandHandler>();
        services.AddSingleton<UpdateInstitutionCommandValidator>();
        services.AddSingleton<UpdateInstitutionResposibleCommandHandler>();
        services.AddSingleton<UpdateInstitutionResposibleCommandValidator>();
        services.AddSingleton<CreateSectorCommandHandler>();
        services.AddSingleton<UpdateSectorCommandHandler>();
        services.AddSingleton<RemoveSectorCommandHandler>();
        services.AddSingleton<CreateGroupCommandHandler>();
        services.AddSingleton<UpdateGroupCommandHandler>();
        services.AddSingleton<RemoveGroupCommandHandler>();
        services.AddSingleton<RemoveGroupMemberCommandHandler>();
        services.AddSingleton<SelfRemoveGroupMemberCommandHandler>();
        services.AddSingleton<CreateShiftCommandHandler>();
        services.AddSingleton<UpdateShiftCommandHandler>();
        services.AddSingleton<RemoveShiftCommandHandler>();

        // Doctor Affiliations
        services.AddSingleton<SendAffiliationInviteCommandHandler>();
        services.AddSingleton<UpdateDoctorAffiliationActiveStatusCommandHandler>();
        services.AddSingleton<RemoveDoctorAffiliationCommandHandler>();
        services.AddSingleton<RejectAffiliationInviteCommandHandler>();
        services.AddSingleton<AcceptAffiliationInviteCommandHandler>();
        services.AddSingleton<SelfDeactivateDoctorAffiliationCommandHandler>();

        // Duty Definitions
        services.AddSingleton<CreateDutyDefinitionCommandHandler>();
        services.AddSingleton<UpdateDutyDefinitionCommandHandler>();
        services.AddSingleton<DeactivateDutyDefinitionCommandHandler>();

        // Duty Schedules
        services.AddSingleton<CreateDutyScheduleCommandHandler>();

        // Duties
        services.AddSingleton<AssignDutyByDayDoctorCommandHandler>();
        services.AddSingleton<AssignDutyFixedDoctorCommandHandler>();
        services.AddSingleton<UpdateDutyFixedAssignmentCommandHandler>();
        services.AddSingleton<UnassignDutyDoctorCommandHandler>();
        services.AddSingleton<UnassignDutiesDoctorCommandHandler>();
        services.AddSingleton<UpdateDutyBlockedStatusCommandHandler>();

        // DutyAnnouncements
        services.AddSingleton<CreateDutyAnnouncementCommandHandler>();
        services.AddSingleton<CreateDutyAnnouncementExchangeCommandHandler>();
        services.AddSingleton<PauseDutyAnnouncementCommandHandler>();
        services.AddSingleton<ResumeDutyAnnouncementCommandHandler>();
        services.AddSingleton<RemoveDutyAnnouncementCommandHandler>();
        services.AddSingleton<AcceptInterestedDoctorCommandHandler>();
        services.AddSingleton<RejectInterestedDoctorCommandHandler>();
        services.AddSingleton<CreateDutyApplicationCommandHandler>();
        services.AddSingleton<RemoveDutyApplicationCommandHandler>();

        //AuditLogs
        services.AddSingleton<ExportAuditLogsCommandHandler>();

        //Reports
        services.AddSingleton<ExportDutyHistoryCommandHandler>();
        services.AddSingleton<ExportDutyAnnouncementHistoryCommandHandler>();
        services.AddSingleton<ExportDutyExchangeHistoryCommandHandler>();
        services.AddSingleton<ExportDutyHistoryCommandValidator>();
        services.AddSingleton<ExportDutyAnnouncementHistoryCommandValidator>();
        services.AddSingleton<ExportDutyExchangeHistoryCommandValidator>();

        services.AddSingleton<ICommandBus>(static a =>
        {
            var commandBus = a.GetService<MemoryContainerBus>() ?? throw new Exception("commandBus is not found");

            //Users
            var updateUserCommandHandler = a.GetService<UpdateUserCommandHandler>();
            var wrappedUpdateUserHandler = AuditLogWrapper.WrapWithAuditLog(updateUserCommandHandler!, a);
            commandBus.Register<UpdateUserCommand, UpdateUserCommandValidator>(wrappedUpdateUserHandler);

            var createBackOfficeUserCommandHandler = a.GetService<CreateBackOfficeUserCommandHandler>();
            var wrappedCreateBackOfficeUserHandler = AuditLogWrapper.WrapWithAuditLog(createBackOfficeUserCommandHandler!, a);
            commandBus.Register<CreateBackOfficeUserCommand, CreateBackOfficeUserCommandValidator>(wrappedCreateBackOfficeUserHandler);

            var createDoctorUserCommandHandler = a.GetService<CreateUserDoctorCommandHandler>();
            commandBus.Register<CreateDoctorUserCommand, CreateDoctorUserCommandValidator>(createDoctorUserCommandHandler);

            var createInstitutionUserCommandHandler = a.GetService<CreateUserInstitutionCommandHandler>();
            var wrappedCreateInstitutionUserHandler = AuditLogWrapper.WrapWithAuditLog(createInstitutionUserCommandHandler!, a);
            commandBus.Register<CreateUserInstitutionCommand, CreateInstitutionUserCommandValidator>(wrappedCreateInstitutionUserHandler);

            var updateInstitutionUserCommandHandler = a.GetService<UpdateUserInstitutionCommandHandler>();
            var wrappedUpdateInstitutionUserHandler = AuditLogWrapper.WrapWithAuditLog(updateInstitutionUserCommandHandler!, a);
            commandBus.Register<UpdateInstitutionUserCommand, UpdateInstitutionUserCommandValidator>(wrappedUpdateInstitutionUserHandler);

            var unlinkUserInstitutionCommandHandler = a.GetService<UnlinkUserInstitutionCommandHandler>();
            var wrappedUnlinkUserInstitutionHandler = AuditLogWrapper.WrapWithAuditLog(unlinkUserInstitutionCommandHandler!, a);
            commandBus.Register(wrappedUnlinkUserInstitutionHandler);

            var addUserDoctorProfessionalRecordCommandHandler = a.GetService<AddUserDoctorProfessionalRecordCommandHandler>();
            var wrappedAddUserDoctorProfessionalRecordHandler = AuditLogWrapper.WrapWithAuditLog(addUserDoctorProfessionalRecordCommandHandler!, a);
            commandBus.Register<AddUserDoctorProfessionalRecordCommand, AddUserDoctorProfessionalRecordValidator>(wrappedAddUserDoctorProfessionalRecordHandler);

            var updateUserDoctorProfessionalRecordCommandHandler = a.GetService<UpdateUserDoctorProfessionalRecordCommandHandler>();
            var wrappedUpdateUserDoctorProfessionalRecordHandler = AuditLogWrapper.WrapWithAuditLog(updateUserDoctorProfessionalRecordCommandHandler!, a);
            commandBus.Register<UpdateUserDoctorProfessionalRecordCommand, UpdateUserDoctorProfessionalRecordValidator>(wrappedUpdateUserDoctorProfessionalRecordHandler);

            var updateUserDoctorCommandHandler = a.GetService<UpdateUserDoctorCommandHandler>();
            var wrappedUpdateUserDoctorHandler = AuditLogWrapper.WrapWithAuditLog(updateUserDoctorCommandHandler!, a);
            commandBus.Register<UpdateUserDoctorCommand, UpdateUserDoctorCommandValidator>(wrappedUpdateUserDoctorHandler);

            var addUserProfilePictureCommandHandler = a.GetService<UpdateUserProfilePictureCommandHandler>();
            var wrappedUpdateUserProfilePictureHandler = AuditLogWrapper.WrapWithAuditLog(addUserProfilePictureCommandHandler!, a);
            commandBus.Register(wrappedUpdateUserProfilePictureHandler);

            var deleteUserCommandHandler = a.GetService<DeleteUserCommandHandler>();
            var wrappedDeleteUserHandler = AuditLogWrapper.WrapWithAuditLog(deleteUserCommandHandler!, a);
            commandBus.Register(wrappedDeleteUserHandler);

            var activateUserCommandHandler = a.GetService<ActivateUserCommandHandler>();
            var wrappedActivateUserHandler = AuditLogWrapper.WrapWithAuditLog(activateUserCommandHandler!, a);
            commandBus.Register(wrappedActivateUserHandler);

            var deactivateUserCommandHandler = a.GetService<DeactivateUserCommandHandler>();
            var wrappedDeactivateUserHandler = AuditLogWrapper.WrapWithAuditLog(deactivateUserCommandHandler!, a);
            commandBus.Register(wrappedDeactivateUserHandler);

            var setUserApplicationTypeCommandHandler = a.GetService<SetUserApplicationTypeCommandHandler>();
            var wrappedSetUserApplicationTypeHandler = AuditLogWrapper.WrapWithAuditLog(setUserApplicationTypeCommandHandler!, a);
            commandBus.Register(wrappedSetUserApplicationTypeHandler);

            var updateMyAccountBackofficeCommandHandler = a.GetService<UpdateMyAccountBackofficeCommandHandler>();
            var wrappedUpdateMyAccountBackofficeHandler = AuditLogWrapper.WrapWithAuditLog(updateMyAccountBackofficeCommandHandler!, a);
            commandBus.Register<UpdateMyAccountBackofficeCommand, UpdateMyAccountBackofficeCommandValidator>(updateMyAccountBackofficeCommandHandler);

            var updateMyAccountInstitutionCommandHandler = a.GetService<UpdateMyAccountInstitutionCommandHandler>();
            var wrappedUpdateMyAccountInstitutionHandler = AuditLogWrapper.WrapWithAuditLog(updateMyAccountInstitutionCommandHandler!, a);
            commandBus.Register<UpdateMyAccountInstitutionCommand, UpdateMyAccountInstitutionCommandValidator>(wrappedUpdateMyAccountInstitutionHandler);

            var changeMyPasswordCommandHandler = a.GetService<ChangeMyPasswordCommandHandler>();
            var wrappedChangeMyPasswordHandler = AuditLogWrapper.WrapWithAuditLog(changeMyPasswordCommandHandler!, a);
            commandBus.Register(wrappedChangeMyPasswordHandler);

            //Auth
            var loginUserCommandHandler = a.GetService<LoginCommandHandler>();
            commandBus.Register<LoginUserCommand, LoginCommandValidator>(loginUserCommandHandler);

            var logoutUserCommandHandler = a.GetService<LogoutCommandHandler>();
            commandBus.Register(logoutUserCommandHandler);

            var changePasswordCommandHandler = a.GetService<ChangePasswordCommandHandler>();
            commandBus.Register<ChangePasswordCommand, ChangePasswordCommandValidator>(changePasswordCommandHandler);

            var forgotPasswordCommandHandler = a.GetService<ForgotPasswordCommandHandler>();
            commandBus.Register(forgotPasswordCommandHandler);

            var resetPasswordCommandHandler = a.GetService<ResetPasswordCommandHandler>();
            commandBus.Register<ResetPasswordCommand, ResetPasswordCommandValidator>(resetPasswordCommandHandler);

            var refreshTokenCommandHandler = a.GetService<RefreshTokenCommandHandler>();
            commandBus.Register<RefreshTokenCommand, RefreshTokenCommandValidator>(refreshTokenCommandHandler);

            var resendVerifyEmailCommandHandler = a.GetService<ResendVerifyEmailCommandHandler>();
            commandBus.Register(resendVerifyEmailCommandHandler);

            var verifyEmailCommandHandler = a.GetService<VerifyEmailCommandHandler>();
            commandBus.Register(verifyEmailCommandHandler);

            //Institutions
            var createInstitutionCommandHandler = a.GetService<CreateInstitutionCommandHandler>();
            var wrappedCreateInstitutionHandler = AuditLogWrapper.WrapWithAuditLog(createInstitutionCommandHandler!, a);
            commandBus.Register<CreateInstitutionCommand, CreateInstitutionCommandValidator>(wrappedCreateInstitutionHandler);

            var updateInstitutionCommandHandler = a.GetService<UpdateInstitutionCommandHandler>();
            var wrappedUpdateInstitutionHandler = AuditLogWrapper.WrapWithAuditLog(updateInstitutionCommandHandler!, a);
            commandBus.Register<UpdateInstitutionCommand, UpdateInstitutionCommandValidator>(wrappedUpdateInstitutionHandler);

            var activateInstitutionCommandHandler = a.GetService<ActivateInstitutionCommandHandler>();
            var wrappedActivateInstitutionHandler = AuditLogWrapper.WrapWithAuditLog(activateInstitutionCommandHandler!, a);
            commandBus.Register(wrappedActivateInstitutionHandler);

            var removeInstitutionCommandHandler = a.GetService<RemoveInstitutionCommandHandler>();
            var wrappedRemoveInstitutionHandler = AuditLogWrapper.WrapWithAuditLog(removeInstitutionCommandHandler!, a);
            commandBus.Register(wrappedRemoveInstitutionHandler);

            var updateInstitutionResposibleCommandHandler = a.GetService<UpdateInstitutionResposibleCommandHandler>();
            var wrappedUpdateInstitutionResposibleHandler = AuditLogWrapper.WrapWithAuditLog(updateInstitutionResposibleCommandHandler!, a);
            commandBus.Register<UpdateInstitutionResposibleCommand, UpdateInstitutionResposibleCommandValidator>(wrappedUpdateInstitutionResposibleHandler);

            var createSectorCommandHandler = a.GetService<CreateSectorCommandHandler>();
            var wrappedCreateSectorHandler = AuditLogWrapper.WrapWithAuditLog(createSectorCommandHandler!, a);
            commandBus.Register<CreateSectorCommand, CreateSectorCommandValidator>(wrappedCreateSectorHandler);

            var updateSectorCommandHandler = a.GetService<UpdateSectorCommandHandler>();
            var wrappedUpdateSectorHandler = AuditLogWrapper.WrapWithAuditLog(updateSectorCommandHandler!, a);
            commandBus.Register<UpdateSectorCommand, UpdateSectorCommandValidator>(wrappedUpdateSectorHandler);

            var removeSectorCommandHandler = a.GetService<RemoveSectorCommandHandler>();
            var wrappedRemoveSectorHandler = AuditLogWrapper.WrapWithAuditLog(removeSectorCommandHandler!, a);
            commandBus.Register<RemoveSectorCommand, RemoveSectorCommandValidator>(wrappedRemoveSectorHandler);

            var createGroupCommandHandler = a.GetService<CreateGroupCommandHandler>();
            var wrappedCreateGroupHandler = AuditLogWrapper.WrapWithAuditLog(createGroupCommandHandler!, a);
            commandBus.Register<CreateGroupCommand, CreateGroupCommandValidator>(wrappedCreateGroupHandler);

            var updateGroupCommandHandler = a.GetService<UpdateGroupCommandHandler>();
            var wrappedUpdateGroupHandler = AuditLogWrapper.WrapWithAuditLog(updateGroupCommandHandler!, a);
            commandBus.Register<UpdateGroupCommand, UpdateGroupCommandValidator>(wrappedUpdateGroupHandler);

            var removeGroupCommandHandler = a.GetService<RemoveGroupCommandHandler>();
            var wrappedRemoveGroupHandler = AuditLogWrapper.WrapWithAuditLog(removeGroupCommandHandler!, a);
            commandBus.Register<RemoveGroupCommand, RemoveGroupCommandValidator>(wrappedRemoveGroupHandler);

            var removeGroupMemberCommandHandler = a.GetService<RemoveGroupMemberCommandHandler>();
            var wrappedRemoveGroupMemberHandler = AuditLogWrapper.WrapWithAuditLog(removeGroupMemberCommandHandler!, a);
            commandBus.Register<RemoveGroupMemberCommand, RemoveGroupMemberCommandValidator>(wrappedRemoveGroupMemberHandler);

            var selfRemoveGroupMemberCommandHandler = a.GetService<SelfRemoveGroupMemberCommandHandler>();
            var wrappedSelfRemoveGroupMemberHandler = AuditLogWrapper.WrapWithAuditLog(selfRemoveGroupMemberCommandHandler!, a);
            commandBus.Register<SelfRemoveGroupMemberCommand, SelfRemoveGroupMemberCommandValidator>(wrappedSelfRemoveGroupMemberHandler);

            //Shifts
            var createShiftCommandHandler = a.GetService<CreateShiftCommandHandler>();
            var wrappedCreateShiftHandler = AuditLogWrapper.WrapWithAuditLog(createShiftCommandHandler!, a);
            commandBus.Register<CreateShiftCommand, CreateShiftCommandValidator>(wrappedCreateShiftHandler);

            var updateShiftCommandHandler = a.GetService<UpdateShiftCommandHandler>();
            var wrappedUpdateShiftHandler = AuditLogWrapper.WrapWithAuditLog(updateShiftCommandHandler!, a);
            commandBus.Register<UpdateShiftCommand, UpdateShiftCommandValidator>(wrappedUpdateShiftHandler);

            var removeShiftCommandHandler = a.GetService<RemoveShiftCommandHandler>();
            var wrappedRemoveShiftHandler = AuditLogWrapper.WrapWithAuditLog(removeShiftCommandHandler!, a);
            commandBus.Register<RemoveShiftCommand, RemoveShiftCommandValidator>(wrappedRemoveShiftHandler);

            // Doctor Affiliations
            var sendInstitutionDoctorAffiliationInviteCommandHandler = a.GetService<SendAffiliationInviteCommandHandler>();
            var wrappedSendAffiliationInviteHandler = AuditLogWrapper.WrapWithAuditLog(sendInstitutionDoctorAffiliationInviteCommandHandler!, a);
            commandBus.Register(wrappedSendAffiliationInviteHandler);

            var acceptAffiliationInviteCommandHandler = a.GetService<AcceptAffiliationInviteCommandHandler>();
            var wrappedAcceptAffiliationInviteHandler = AuditLogWrapper.WrapWithAuditLog(acceptAffiliationInviteCommandHandler!, a);
            commandBus.Register(wrappedAcceptAffiliationInviteHandler);

            var rejectAffiliationInviteCommand = a.GetService<RejectAffiliationInviteCommandHandler>();
            var wrappedRejectAffiliationInviteHandler = AuditLogWrapper.WrapWithAuditLog(rejectAffiliationInviteCommand!, a);
            commandBus.Register(wrappedRejectAffiliationInviteHandler);

            var updateInstitutionDoctorAffiliationActiveStatusCommandHandler = a.GetService<UpdateDoctorAffiliationActiveStatusCommandHandler>();
            var wrappedUpdateDoctorAffiliationActiveStatusHandler = AuditLogWrapper.WrapWithAuditLog(updateInstitutionDoctorAffiliationActiveStatusCommandHandler!, a);
            commandBus.Register<UpdateDoctorAffiliationActiveStatusCommand, UpdateInstitutionDoctorAffiliationActiveStatusCommandValidator>(wrappedUpdateDoctorAffiliationActiveStatusHandler);

            var removeInstitutionDoctorAffiliationCommandHandler = a.GetService<RemoveDoctorAffiliationCommandHandler>();
            var wrappedRemoveDoctorAffiliationHandler = AuditLogWrapper.WrapWithAuditLog(removeInstitutionDoctorAffiliationCommandHandler!, a);
            commandBus.Register<RemoveDoctorAffiliationCommand, RemoveInstitutionDoctorAffiliationCommandValidator>(wrappedRemoveDoctorAffiliationHandler);

            var selfDeactivateDoctorAffiliationCommandHandler = a.GetService<SelfDeactivateDoctorAffiliationCommandHandler>();
            var wrappedSelfDeactivateDoctorAffiliationHandler = AuditLogWrapper.WrapWithAuditLog(selfDeactivateDoctorAffiliationCommandHandler!, a);
            commandBus.Register<SelfDeactivateDoctorAffiliationCommand, SelfDeactivateDoctorAffiliationCommandValidator>
                (wrappedSelfDeactivateDoctorAffiliationHandler);

            // Duty Definitions
            var createDutyDefinitionCommandHandler = a.GetService<CreateDutyDefinitionCommandHandler>();
            var wrappedCreateDutyDefinitionHandler = AuditLogWrapper.WrapWithAuditLog(createDutyDefinitionCommandHandler!, a);
            commandBus.Register<CreateDutyDefinitionCommand, CreateDutyDefinitionCommandValidator>(wrappedCreateDutyDefinitionHandler);

            var updateDutyDefinitionCommandHandler = a.GetService<UpdateDutyDefinitionCommandHandler>();
            var wrappedUpdateDutyDefinitionHandler = AuditLogWrapper.WrapWithAuditLog(updateDutyDefinitionCommandHandler!, a);
            commandBus.Register<UpdateDutyDefinitionCommand, UpdateDutyDefinitionCommandValidator>(wrappedUpdateDutyDefinitionHandler);

            var deactivateDutyDefinitionCommandHandler = a.GetService<DeactivateDutyDefinitionCommandHandler>();
            var wrappedDeactivateDutyDefinitionHandler = AuditLogWrapper.WrapWithAuditLog(deactivateDutyDefinitionCommandHandler!, a);
            commandBus.Register<DeactivateDutyDefinitionCommand, DeactivateDutyDefinitionCommandValidator>(wrappedDeactivateDutyDefinitionHandler);

            // Duty Schedules
            var createDutyScheduleCommandHandler = a.GetService<CreateDutyScheduleCommandHandler>();
            var wrappedCreateDutyScheduleHandler = AuditLogWrapper.WrapWithAuditLog(createDutyScheduleCommandHandler!, a);
            commandBus.Register<CreateDutyScheduleCommand, CreateDutyScheduleCommandValidator>(wrappedCreateDutyScheduleHandler);

            // Duties
            var assignDutyByDayDoctorCommandHandler = a.GetService<AssignDutyByDayDoctorCommandHandler>();
            var wrappedAssignDutyByDayDoctorHandler = AuditLogWrapper.WrapWithAuditLog(assignDutyByDayDoctorCommandHandler!, a);
            commandBus.Register<AssignDutyByDayDoctorCommand, AssignDutyByDayDoctorCommandValidator>(wrappedAssignDutyByDayDoctorHandler);

            var assignDutyFixedDoctorCommandHandler = a.GetService<AssignDutyFixedDoctorCommandHandler>();
            var wrappedAssignDutyFixedDoctorHandler = AuditLogWrapper.WrapWithAuditLog(assignDutyFixedDoctorCommandHandler!, a);
            commandBus.Register<AssignDutyFixedDoctorCommand, AssignDutyFixedDoctorCommandValidator>(wrappedAssignDutyFixedDoctorHandler);

            var updateDutyFixedAssignmentCommandHandler = a.GetService<UpdateDutyFixedAssignmentCommandHandler>();
            var wrappedUpdateDutyFixedAssignmentHandler = AuditLogWrapper.WrapWithAuditLog(updateDutyFixedAssignmentCommandHandler!, a);
            commandBus.Register<UpdateDutyFixedAssignmentCommand, UpdateDutyFixedAssignmentCommandValidator>(wrappedUpdateDutyFixedAssignmentHandler);

            var unassignDutyDoctorCommandHandler = a.GetService<UnassignDutyDoctorCommandHandler>();
            var wrappedUnassignDutyDoctorHandler = AuditLogWrapper.WrapWithAuditLog(unassignDutyDoctorCommandHandler!, a);
            commandBus.Register<UnassignDutyDoctorCommand, UnassignDutyDoctorCommandValidator>(wrappedUnassignDutyDoctorHandler);

            var unassignDutiesDoctorCommandHandler = a.GetService<UnassignDutiesDoctorCommandHandler>();
            var wrappedUnassignDutiesDoctorHandler = AuditLogWrapper.WrapWithAuditLog(unassignDutiesDoctorCommandHandler!, a);
            commandBus.Register<UnassignDutiesDoctorCommand, UnassignDutiesDoctorCommandValidator>(wrappedUnassignDutiesDoctorHandler);

            var updateDutyBlockedStatusCommandHandler = a.GetService<UpdateDutyBlockedStatusCommandHandler>();
            var wrappedUpdateDutyBlockedStatusHandler = AuditLogWrapper.WrapWithAuditLog(updateDutyBlockedStatusCommandHandler!, a);
            commandBus.Register<UpdateDutyBlockedStatusCommand, UpdateDutyBlockedStatusCommandValidator>(wrappedUpdateDutyBlockedStatusHandler);


            // DutyAnnouncements
            var createDutyAnnouncementCommandHandler = a.GetService<CreateDutyAnnouncementCommandHandler>();
            var wrappedCreateDutyAnnouncementHandler = AuditLogWrapper.WrapWithAuditLog(createDutyAnnouncementCommandHandler!, a);
            commandBus.Register<CreateDutyAnnouncementCommand, CreateDutyAnnouncementCommandValidator>(wrappedCreateDutyAnnouncementHandler);

            var createDutyAnnouncementExchangeCommandHandler = a.GetService<CreateDutyAnnouncementExchangeCommandHandler>();
            var wrappedCreateDutyAnnouncementExchangeCommandHandler = AuditLogWrapper.WrapWithAuditLog(createDutyAnnouncementCommandHandler!, a);
            commandBus.Register<CreateDutyAnnouncementExchangeCommand, CreateDutyAnnouncementExchangeCommandValidator>(createDutyAnnouncementExchangeCommandHandler);

            var pauseDutyAnnouncementCommandHandler = a.GetService<PauseDutyAnnouncementCommandHandler>();
            var wrappedPauseDutyAnnouncementHandler = AuditLogWrapper.WrapWithAuditLog(pauseDutyAnnouncementCommandHandler!, a);
            commandBus.Register<PauseDutyAnnouncementCommand, PauseDutyAnnouncementCommandValidator>(wrappedPauseDutyAnnouncementHandler);

            var resumeDutyAnnouncementCommandHandler = a.GetService<ResumeDutyAnnouncementCommandHandler>();
            var wrappedResumeDutyAnnouncementHandler = AuditLogWrapper.WrapWithAuditLog(resumeDutyAnnouncementCommandHandler!, a);
            commandBus.Register<ResumeDutyAnnouncementCommand, ResumeDutyAnnouncementCommandValidator>(wrappedResumeDutyAnnouncementHandler);

            var removeDutyAnnouncementCommandHandler = a.GetService<RemoveDutyAnnouncementCommandHandler>();
            var wrappedRemoveDutyAnnouncementHandler = AuditLogWrapper.WrapWithAuditLog(removeDutyAnnouncementCommandHandler!, a);
            commandBus.Register<RemoveDutyAnnouncementCommand, RemoveDutyAnnouncementCommandValidator>(wrappedRemoveDutyAnnouncementHandler);

            var acceptInterestedDoctorCommandHandler = a.GetService<AcceptInterestedDoctorCommandHandler>();
            var wrappedAcceptInterestedDoctorHandler = AuditLogWrapper.WrapWithAuditLog(acceptInterestedDoctorCommandHandler!, a);
            commandBus.Register(wrappedAcceptInterestedDoctorHandler);

            var rejectInterestedDoctorCommandHandler = a.GetService<RejectInterestedDoctorCommandHandler>();
            var wrappedRejectInterestedDoctorHandler = AuditLogWrapper.WrapWithAuditLog(rejectInterestedDoctorCommandHandler!, a);
            commandBus.Register(wrappedRejectInterestedDoctorHandler);

            var createDutyApplicationCommandHandler = a.GetService<CreateDutyApplicationCommandHandler>();
            var wrappedCreateDutyApplicationHandler = AuditLogWrapper.WrapWithAuditLog(createDutyApplicationCommandHandler!, a);
            commandBus.Register(wrappedCreateDutyApplicationHandler);

            var removeDutyApplicationCommandHandler = a.GetService<RemoveDutyApplicationCommandHandler>();
            var wrappedRemoveDutyApplicationHandler = AuditLogWrapper.WrapWithAuditLog(removeDutyApplicationCommandHandler!, a);
            commandBus.Register(wrappedRemoveDutyApplicationHandler);

            var exportAuditLogsCommandHandler = a.GetService<ExportAuditLogsCommandHandler>();
            var wrappedExportAuditLogsCommandHandler = AuditLogWrapper.WrapWithAuditLog(exportAuditLogsCommandHandler!, a);
            commandBus.Register(wrappedExportAuditLogsCommandHandler);

            // Reports
            var exportDutyHistoryCommandHandler = a.GetService<ExportDutyHistoryCommandHandler>();
            var wrappedExportDutyHistoryCommandHandler = AuditLogWrapper.WrapWithAuditLog(exportDutyHistoryCommandHandler!, a);
            commandBus.Register<ExportDutyHistoryCommand, ExportDutyHistoryCommandValidator>(wrappedExportDutyHistoryCommandHandler);

            var exportDutyAnnouncementHistoryCommandHandler = a.GetService<ExportDutyAnnouncementHistoryCommandHandler>();
            var wrappedExportDutyAnnouncementHistoryCommandHandler = AuditLogWrapper.WrapWithAuditLog(exportDutyAnnouncementHistoryCommandHandler!, a);
            commandBus.Register<ExportDutyAnnouncementHistoryCommand, ExportDutyAnnouncementHistoryCommandValidator>(wrappedExportDutyAnnouncementHistoryCommandHandler);

            var exportDutyExchangeHistoryCommandHandler = a.GetService<ExportDutyExchangeHistoryCommandHandler>();
            var wrappedExportDutyExchangeHistoryCommandHandler = AuditLogWrapper.WrapWithAuditLog(exportDutyExchangeHistoryCommandHandler!, a);
            commandBus.Register<ExportDutyExchangeHistoryCommand, ExportDutyExchangeHistoryCommandValidator>(wrappedExportDutyExchangeHistoryCommandHandler);

            return commandBus;
        });
    }
}
