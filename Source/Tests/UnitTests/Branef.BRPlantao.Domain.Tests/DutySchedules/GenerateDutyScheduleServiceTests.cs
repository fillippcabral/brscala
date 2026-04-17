using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Data;
using Moq;


namespace Branef.BRPlantao.Domain.Tests.DutySchedules
{
    public class GenerateDutyScheduleServiceTests
    {
        private readonly Mock<IDutyScheduleRepository> _scheduleRepo;
        private readonly Mock<IDutyDefinitionRepository> _defRepo;
        private readonly Mock<IDutyRecurrenceRepository> _recRepo;
        private readonly Mock<IUnitOfWorkFactory> _uow;
        private readonly GenerateDutyScheduleService _service;

        public GenerateDutyScheduleServiceTests()
        {
            _scheduleRepo = new Mock<IDutyScheduleRepository>();
            _defRepo = new Mock<IDutyDefinitionRepository>();
            _recRepo = new Mock<IDutyRecurrenceRepository>();
            _uow = new Mock<IUnitOfWorkFactory>();
            _uow.Setup(x => x.Get(true, null)).Returns(new Mock<IUnitOfWork>().Object);

            _service = new GenerateDutyScheduleService(_defRepo.Object, _recRepo.Object, _scheduleRepo.Object, _uow.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldGenerateDuties_ForFixedDefinitions()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var sectorId = Guid.NewGuid();
            var def = new DutyDefinition("Segunda", 100, false, DutyDefinitionTypeEnum.Fixed, Guid.NewGuid(), 1, Guid.NewGuid(), sectorId, null,
                DayOfWeek.Monday, null);

            _defRepo.Setup(x => x.GetActiveDefinitionsAsyncBySectorId(sectorId)).ReturnsAsync([def]);
            _recRepo.Setup(x => x.GetAsyncBySectorId(sectorId)).ReturnsAsync([]);

            // Act
            await _service.ExecuteAsync(institutionId, sectorId, 1, 2026);

            // Assert
            _scheduleRepo.Verify(r => r.AddAsync(It.Is<DutySchedule>(s =>
                s.Duties.Count == 4 &&
                s.Duties.All(d => d.DutyDefinitionId == def.Id)
            )), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ShouldApplyRecurrence_DuringGeneration()
        {
            // Arrange
            var scheduleId = Guid.NewGuid();
            var sectorId = Guid.NewGuid();
            var def = new DutyDefinition("Segunda", 100, false, DutyDefinitionTypeEnum.Fixed, Guid.NewGuid(), 1, Guid.NewGuid(), sectorId, null,
                DayOfWeek.Monday, null);

            var rec = new DutyRecurrence("doc1", def.Id, sectorId, new DateTime(2026, 1, 1), new DateTime(2026, 12, 31), RecurrenceTypeEnum.Weekly);

            _defRepo.Setup(x => x.GetActiveDefinitionsAsyncBySectorId(sectorId)).ReturnsAsync([def]);
            _recRepo.Setup(x => x.GetAsyncBySectorId(sectorId)).ReturnsAsync([rec]);

            // Act
            await _service.ExecuteAsync(scheduleId, sectorId, 1, 2026);

            // Assert
            _scheduleRepo.Verify(r => r.AddAsync(It.Is<DutySchedule>(s =>
                s.Duties.Any() &&
                s.Duties.All(d => d.UserDoctorId == "doc1")
            )), Times.Once);
        }
    }
}
