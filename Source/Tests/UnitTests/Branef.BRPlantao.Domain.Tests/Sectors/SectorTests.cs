using Conecti.Common.Exceptions;
using FluentAssertions;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;

namespace Branef.BRPlantao.Domain.Tests.Sectors
{
    public class SectorTests
    {

        #region Helpers

        private static Institution CreateInstitution()
        {
            var institution = new PrivateInstitution("Instituição Teste", "12345678000190");
            institution.Id = Guid.NewGuid();
            return institution;
        }

        private static HeadInstitution CreateInstitutionWithUnit()
        {
            var institution = new HeadInstitution("Instituição Matriz", "12345678000190");
            institution.Id = Guid.NewGuid();

            var unit = new UnitInstitution("Unidade Teste", "84188681000153", institution.Id);
            institution.Unities.Add(unit);

            return institution;
        }

        #endregion

        #region Construtor
        
        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateSectorWithoutUnit()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var name = "UTI";
            var categoryId = 1;
            var isCriticalCare = true;

            // Act
            var sector = new Sector(institutionId, name, categoryId, isCriticalCare);

            // Assert
            sector.Id.Should().NotBeEmpty();
            sector.InstitutionId.Should().Be(institutionId);
            sector.Name.Should().Be(name);
            sector.CategoryId.Should().Be(categoryId);
            sector.IsCriticalCare.Should().Be(isCriticalCare);
            sector.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            sector.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            sector.DeletedOn.Should().BeNull();
        }

        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateSectorWithUnit()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var unitId = Guid.NewGuid();
            var name = "Enfermaria";
            var categoryId = 2;
            var isCriticalCare = false;

            // Act
            var sector = new Sector(institutionId, name, categoryId, isCriticalCare);

            // Assert
            sector.Id.Should().NotBeEmpty();
            sector.InstitutionId.Should().Be(institutionId);
            sector.Name.Should().Be(name);
            sector.CategoryId.Should().Be(categoryId);
            sector.IsCriticalCare.Should().Be(isCriticalCare);
            sector.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            sector.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            sector.DeletedOn.Should().BeNull();
        }

        #endregion

        #region CreateSector

        [Fact]
        public void CreateSector_WithoutUnitId_ShouldCreateSectorInInstitution()
        {
            // Arrange
            var institution = CreateInstitution();
            var name = "UTI";
            var categoryId = 1;
            var isCriticalCare = true;

            // Act
            var sector = institution.CreateSector(name, categoryId, isCriticalCare);

            // Assert
            sector.Should().NotBeNull();
            sector.InstitutionId.Should().Be(institution.Id);
            sector.Name.Should().Be(name);
            sector.CategoryId.Should().Be(categoryId);
            sector.IsCriticalCare.Should().Be(isCriticalCare);
            institution.Sectors.Should().ContainSingle();
            institution.Sectors.Should().Contain(sector);
        }

        [Fact]
        public void CreateSector_WithValidUnitId_ShouldCreateSectorInUnit()
        {
            // Arrange
            var institution = CreateInstitutionWithUnit();
            var unit = institution.Unities.First();
            var name = "Enfermaria";
            var categoryId = 2;
            var isCriticalCare = false;

            // Act
            var sector = unit.CreateSector(name, categoryId, isCriticalCare);

            // Assert
            sector.Should().NotBeNull();
            sector.InstitutionId.Should().Be(unit.Id);
            sector.Name.Should().Be(name);
            unit.Sectors.Should().ContainSingle();
            unit.Sectors.Should().Contain(sector);
        }

        [Fact]
        public void CreateSector_MultipleSectorsInInstitution_ShouldAddAll()
        {
            // Arrange
            var institution = CreateInstitution();

            // Act
            var sector1 = institution.CreateSector("UTI", 1, true);
            var sector2 = institution.CreateSector("Enfermaria", 2, false);
            var sector3 = institution.CreateSector("Emergência", 3, true);

            // Assert
            institution.Sectors.Should().HaveCount(3);
            institution.Sectors.Should().Contain(new[] { sector1, sector2, sector3 });
        }

        #endregion

        #region UpdateSector

        [Fact]
        public void UpdateSector_WithValidParameters_ShouldUpdateSector()
        {
            // Arrange
            var institution = CreateInstitution();
            var sector = institution.CreateSector("UTI", 1, false);
            var novoNome = "UTI Neonatal";
            var novaCategoria = 2;
            var novaDefinicaoDeAtendimentoVermelhista = true;

            // Act
            sector.Update(novoNome, novaDefinicaoDeAtendimentoVermelhista, novaCategoria);

            // Assert
            sector.Name.Should().Be(novoNome);
            sector.CategoryId.Should().Be(novaCategoria);
            sector.IsCriticalCare.Should().Be(novaDefinicaoDeAtendimentoVermelhista);
            sector.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void UpdateSector_SectorInUnit_ShouldUpdateUnitSector()
        {
            // Arrange
            var institution = CreateInstitutionWithUnit();
            var unit = institution.Unities.First();
            var sector = unit.CreateSector("Enfermaria", 2, false);
            var novoNome = "Enfermaria Pediátrica";
            var novaCategoria = 3;
            var novaDefinicaoDeAtendimentoVermelhista = true;

            // Act
            sector.Update(novoNome, novaDefinicaoDeAtendimentoVermelhista, novaCategoria);

            // Assert
            sector.Name.Should().Be(novoNome);
            sector.CategoryId.Should().Be(novaCategoria);
            sector.IsCriticalCare.Should().Be(novaDefinicaoDeAtendimentoVermelhista);
            unit.Sectors.Should().Contain(sector);
            sector.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        #endregion

        #region RemoveSector


        [Fact]
        public void DeleteSector_WhenSectorExists_ShouldMarkAsDeleted()
        {
            // Arrange
            var institution = CreateInstitution();
            var sector = institution.CreateSector("UTI", 1, false);

            // Act
            institution.RemoveSector(sector.Id);

            // Assert
            sector.DeletedOn.Should().NotBeNull();
            sector.DeletedOn!.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));

            institution.Sectors.Should().Contain(sector);
        }

        [Fact]
        public void DeleteSector_WhenSectorIsInUnit_ShouldMarkUnitSectorAsDeleted()
        {
            // Arrange
            var institution = CreateInstitutionWithUnit();
            var unit = institution.Unities.First();

            var sector = unit.CreateSector("Enfermaria", 2, false);

            // Act
            unit.RemoveSector(sector.Id);

            // Assert
            sector.DeletedOn.Should().NotBeNull();
            sector.DeletedOn!.Value.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));

            unit.Sectors.Should().Contain(sector);
        }

        #endregion
    }
}