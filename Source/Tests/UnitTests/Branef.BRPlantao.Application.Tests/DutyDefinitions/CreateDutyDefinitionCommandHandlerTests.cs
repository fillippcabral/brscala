using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.MedicalSpecialty;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Events;
using Conecti.Data;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyDefinitions
{
    public class CreateDutyDefinitionCommandHandlerTests
    {
        private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
        private readonly Mock<IInstitutionRepository> _institutionRepositoryMock;
        private readonly Mock<IDutyDefinitionRepository> _dutyDefinitionRepositoryMock;
        private readonly Mock<IMedicalSpecialtyRepository> _medicalSpecialtyRepositoryMock;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEventBus> _eventBusMock;
        private readonly CreateDutyDefinitionCommandHandler _handler;

        public CreateDutyDefinitionCommandHandlerTests()
        {
            _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
            _institutionRepositoryMock = new Mock<IInstitutionRepository>();
            _dutyDefinitionRepositoryMock = new Mock<IDutyDefinitionRepository>();
            _medicalSpecialtyRepositoryMock = new Mock<IMedicalSpecialtyRepository>();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _eventBusMock = new Mock<IEventBus>();

            _unitOfWorkFactoryMock
                .Setup(x => x.Get(true, null))
                .Returns(_unitOfWorkMock.Object);

            _dutyDefinitionRepositoryMock
                .Setup(r => r.GetActiveDefinitionsAsyncBySectorId(It.IsAny<Guid>()))
                .ReturnsAsync([]);

            _handler = new CreateDutyDefinitionCommandHandler(
                _unitOfWorkFactoryMock.Object,
                _institutionRepositoryMock.Object,
                _dutyDefinitionRepositoryMock.Object,
                _medicalSpecialtyRepositoryMock.Object,
                _eventBusMock.Object
            );
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldCreateFixedDutyDefinition()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "UTI", 1, true);
            var shift = new Shift(institution.Id, "Plantão Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            var medicalSpecialty = new MedicalSpecialty { Id = 1, Name = "Cardiologia" };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Cardiologia",
                Value = 1500.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = true,
                Description = "Plantão de cardiologia na UTI",
                Days = [DayOfWeek.Monday]
            };
            command.SetInstitutionId(institution.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.Is<DutyDefinition>(d =>
                d.Name == command.Name &&
                d.Value == command.Value &&
                d.Type == DutyDefinitionTypeEnum.Fixed &&
                d.IsCriticalCare == true &&
                d.InstitutionId == institution.Id &&
                d.SpecialtyId == medicalSpecialty.Id &&
                d.ShiftId == shift.Id &&
                d.SectorId == sector.Id
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WithValidData_ShouldCreateExtraDutyDefinition()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "Emergência", 1, false);
            var shift = new Shift(institution.Id, "Plantão Noite", new TimeSpan(20, 0, 0), new TimeSpan(8, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            var medicalSpecialty = new MedicalSpecialty { Id = 2, Name = "Pediatria" };
            var scheduledDate = DateTime.Today.AddDays(7);

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Extra Pediatria",
                Value = 2000.00m,
                Type = DutyDefinitionTypeEnum.Extra,
                IsCriticalCare = false,
                Description = "Plantão extra de emergência",
                ScheduledDate = scheduledDate
            };
            command.SetInstitutionId(institution.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.Is<DutyDefinition>(d =>
                d.Name == command.Name &&
                d.Value == command.Value &&
                d.Type == DutyDefinitionTypeEnum.Extra &&
                d.IsCriticalCare == false &&
                d.ScheduledDate == scheduledDate
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WhenInstitutionNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(default(Institution)!);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = Guid.NewGuid(),
                ShiftId = Guid.NewGuid(),
                SpecialtyId = 1,
                Name = "Plantão Teste",
                Value = 1000.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [DayOfWeek.Monday]
            };
            command.SetInstitutionId(Guid.NewGuid());

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Instituição não encontrada.", exception.Message);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DutyDefinition>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_WhenHasMedicalSpecialtyAndItsNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "UTI", 1, true);
            var shift = new Shift(institution.Id, "Plantão Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(default(MedicalSpecialty)!);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                HasSpecialty = true,
                SpecialtyId = 999,
                Name = "Plantão Teste",
                Value = 1000.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [DayOfWeek.Monday]
            };
            command.SetInstitutionId(institution.Id);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Especialidade médica não encontrada.", exception.Message);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DutyDefinition>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_WhenSectorNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var shift = new Shift(institution.Id, "Plantão Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Shifts.Add(shift);

            var medicalSpecialty = new MedicalSpecialty { Id = 1, Name = "Cardiologia" };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = Guid.NewGuid(),
                ShiftId = shift.Id,
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Teste",
                Value = 1000.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [DayOfWeek.Monday]
            };
            command.SetInstitutionId(institution.Id);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Setor não encontrado nesta instituição.", exception.Message);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DutyDefinition>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_WhenShiftNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "UTI", 1, true);
            institution.Sectors.Add(sector);

            var medicalSpecialty = new MedicalSpecialty { Id = 1, Name = "Cardiologia" };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = Guid.NewGuid(),
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Teste",
                Value = 1000.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [DayOfWeek.Monday]
            };
            command.SetInstitutionId(institution.Id);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
            Assert.Equal("Turno não encontrado nesta instituição.", exception.Message);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DutyDefinition>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Theory]
        [InlineData(DayOfWeek.Monday)]
        [InlineData(DayOfWeek.Tuesday)]
        [InlineData(DayOfWeek.Wednesday)]
        [InlineData(DayOfWeek.Thursday)]
        [InlineData(DayOfWeek.Friday)]
        [InlineData(DayOfWeek.Saturday)]
        [InlineData(DayOfWeek.Sunday)]
        public async Task HandleAsync_WithDifferentDays_ShouldCreateDutyDefinitionWithCorrectDay(DayOfWeek day)
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "UTI", 1, true);
            var shift = new Shift(institution.Id, "Plantão Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            var medicalSpecialty = new MedicalSpecialty { Id = 1, Name = "Clínica Geral" };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Semanal",
                Value = 1500.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [day]
            };
            command.SetInstitutionId(institution.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.Is<DutyDefinition>(d =>
                d.Day == day
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WithDescription_ShouldCreateDutyDefinitionWithDescription()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "UTI", 1, true);
            var shift = new Shift(institution.Id, "Plantão Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            var medicalSpecialty = new MedicalSpecialty { Id = 1, Name = "Neurologia" };
            var description = "Plantão específico para atendimento neurológico";

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Neurologia",
                Value = 2500.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = true,
                Description = description,
                Days = [DayOfWeek.Tuesday]
            };
            command.SetInstitutionId(institution.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.Is<DutyDefinition>(d =>
                d.Description == description
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WithMultipleDays_ShouldCreateMultipleDutyDefinitions()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "UTI", 1, true);
            var shift = new Shift(institution.Id, "Plantão Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            var medicalSpecialty = new MedicalSpecialty { Id = 1, Name = "Clínica Geral" };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Semanal",
                Value = 1500.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday]
            };
            command.SetInstitutionId(institution.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.Is<DutyDefinition>(d =>
                d.Day == DayOfWeek.Monday
            )), Times.Once);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.Is<DutyDefinition>(d =>
                d.Day == DayOfWeek.Wednesday
            )), Times.Once);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.Is<DutyDefinition>(d =>
                d.Day == DayOfWeek.Friday
            )), Times.Once);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DutyDefinition>()), Times.Exactly(3));

            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_WhenDutyDefinitionWithSameNameExistsInSector_ShouldThrowBusinessException()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "UTI", 1, true);
            var shift = new Shift(institution.Id, "Plantão Dia", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            const string duplicateName = "Plantão Cardiologia";

            var existingDutyDefinition = new DutyDefinition(duplicateName, 1500m, false, DutyDefinitionTypeEnum.Fixed,
                institution.Id, null, shift.Id, sector.Id, null, DayOfWeek.Monday, null);

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _dutyDefinitionRepositoryMock
                .Setup(r => r.GetActiveDefinitionsAsyncBySectorId(sector.Id))
                .ReturnsAsync([existingDutyDefinition]);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                Name = duplicateName,
                Value = 1000.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [DayOfWeek.Monday]
            };
            command.SetInstitutionId(institution.Id);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BusinessException>(() => _handler.HandleAsync(command));
            Assert.Equal("Já existe um plantão com o mesmo nome neste setor.", exception.Message);

            _dutyDefinitionRepositoryMock.Verify(r => r.AddAsync(It.IsAny<DutyDefinition>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
        }

        [Fact]
        public async Task HandleAsync_ShouldCallUnitOfWorkCompleteOnlyOnce()
        {
            // Arrange
            var institution = new Institution { Id = Guid.NewGuid() };
            var sector = new Sector(institution.Id, "Enfermaria", 1, false);
            var shift = new Shift(institution.Id, "Plantão Tarde", new TimeSpan(14, 0, 0), new TimeSpan(22, 0, 0), "#000000");
            institution.Sectors.Add(sector);
            institution.Shifts.Add(shift);

            var medicalSpecialty = new MedicalSpecialty { Id = 1, Name = "Ginecologia" };

            _institutionRepositoryMock
                .Setup(r => r.GetByAsync(
                    It.IsAny<Expression<Func<Institution, bool>>>(),
                    It.IsAny<List<Expression<Func<Institution, object>>>>()))
                .ReturnsAsync(institution);

            _medicalSpecialtyRepositoryMock
                .Setup(r => r.GetAsyncBy(It.IsAny<Expression<Func<MedicalSpecialty, bool>>>()))
                .ReturnsAsync(medicalSpecialty);

            var command = new CreateDutyDefinitionCommand
            {
                SectorId = sector.Id,
                ShiftId = shift.Id,
                SpecialtyId = medicalSpecialty.Id,
                Name = "Plantão Ginecologia",
                Value = 1400.00m,
                Type = DutyDefinitionTypeEnum.Fixed,
                IsCriticalCare = false,
                Days = [DayOfWeek.Saturday]
            };
            command.SetInstitutionId(institution.Id);

            // Act
            await _handler.HandleAsync(command);

            // Assert
            _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        }
    }
}
