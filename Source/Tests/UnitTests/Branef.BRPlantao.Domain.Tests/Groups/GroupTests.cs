using Conecti.Common.Exceptions;
using FluentAssertions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.Domain.Institutions.Entities;

namespace Branef.BRPlantao.Domain.Tests.Groups
{
    public class GroupTests
    {
        #region Helpers

        private static Group CreateGeneralistGroup()
        {
            var institutionId = Guid.NewGuid();
            var group = new Group(institutionId, "grupo teste", GroupTypeEnum.Generalist, Guid.NewGuid(), null, null);
            return group;
        }

        private static Group CreateSpecialistGroup()
        {
            var institutionId = Guid.NewGuid();
            var group = new Group(institutionId, "grupo teste", GroupTypeEnum.Specialist, Guid.NewGuid(), 1, null);
            group.AssignSpecialty(1);
            return group;
        }

        #endregion

        #region Construtor

        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateGeneralistGroup()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var type = GroupTypeEnum.Generalist;

            // Act
            var group = new Group(institutionId, "grupo teste", type, null, null);

            // Assert
            group.Id.Should().NotBeEmpty();
            group.Name.Should().NotBeEmpty();
            group.InstitutionId.Should().Be(institutionId);
            group.Description.Should().BeNull();
            group.Type.Should().Be(type);
            group.SpecialtyId.Should().BeNull();
 
            group.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            group.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            group.DeletedOn.Should().BeNull();
        }

        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateSpecialistGroupWithSpecialty()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var type = GroupTypeEnum.Specialist;
            var medicalSpecialtyId = 1;

            // Act
            var group = new Group(institutionId, "grupo teste", type, Guid.NewGuid(), medicalSpecialtyId, null);

            // Assert
            group.Id.Should().NotBeEmpty();
            group.InstitutionId.Should().Be(institutionId);
            group.Type.Should().Be(type);
            group.SpecialtyId.Should().Be(medicalSpecialtyId);
            group.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            group.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            group.DeletedOn.Should().BeNull();
        }


        #endregion

        #region Update

        [Fact]
        public void Update_WithValidParameters_ShouldUpdateGroup()
        {
            // Arrange
            var group = CreateGeneralistGroup();
            var novoNome = "Grupo Plantão Geral";
            var novoTipo = GroupTypeEnum.Generalist;
            var usersDoctors = new List<Guid>();

            // Act
            group.Update(novoNome, novoTipo, usersDoctors, null, null, null);

            // Assert
            group.Name.Should().Be(novoNome);
            group.Type.Should().Be(novoTipo);
            group.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Update_SpecialistGroupToSpecialty_ShouldUpdateSpecialty()
        {
            // Arrange
            var group = CreateSpecialistGroup();
            var novoNome = "Grupo Cardiologia";
            var novoTipo = GroupTypeEnum.Specialist;
            var novaEspecialidade = 2;
            var usersDoctors = new List<Guid>();

            // Act
            group.Update(novoNome, novoTipo, usersDoctors, null, novaEspecialidade, null);

            // Assert
            group.Name.Should().Be(novoNome);
            group.Type.Should().Be(novoTipo);
            group.SpecialtyId.Should().Be(novaEspecialidade);
            group.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Update_SpecialistGroupWithoutSpecialty_ShouldThrowBusinessException()
        {
            // Arrange
            var group = CreateSpecialistGroup();
            var novoNome = "Grupo Especialista";
            var novoTipo = GroupTypeEnum.Specialist;
            var usersDoctors = new List<Guid>();

            // Act
            Action act = () => {
                group.Update(novoNome, novoTipo, usersDoctors, null, null, null);
            };

            // Assert
            act.Should().Throw<BusinessException>()
                .WithMessage("*Especialidade é obrigatória para grupos especialistas.*");
        }

        [Fact]
        public void Update_GeneralistGroupWithSpecialty_ShouldThrowBusinessException()
        {
            // Arrange
            var group = CreateSpecialistGroup();
            var novoNome = "Grupo Generalista";
            var novoTipo = GroupTypeEnum.Generalist;
            var novaEspecialidade = 2;
            var usersDoctors = new List<Guid>();

            // Act
            Action act = () => {
                group.Update(novoNome, novoTipo, usersDoctors, null, novaEspecialidade, null);
            };

            // Assert
            act.Should().Throw<BusinessException>()
                .WithMessage("*Generalistas não podem ter especialidade.*");
        }

        #endregion

        #region AddMember

        [Fact]
        public void AddMember_WithValidParameters_ShouldAddMemberToGeneralistGroup()
        {
            // Arrange
            var group = CreateGeneralistGroup();
            var doctorId = Guid.NewGuid();

            // Act
            group.AddMember(doctorId);

            // Assert
            group.Members.Should().ContainSingle();
            group.Members.First().DoctorAffiliationId.Should().Be(doctorId);
            group.Members.First().GroupId.Should().Be(group.Id);
            group.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void AddMember_WithValidParameters_ShouldAddMemberToSpecialistGroup()
        {
            // Arrange
            var group = CreateSpecialistGroup();
            var doctorId = Guid.NewGuid();

            // Act
            group.AddMember(doctorId);

            // Assert
            group.Members.Should().ContainSingle();
            group.Members.First().DoctorAffiliationId.Should().Be(doctorId);
            group.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void AddMember_DoctorAlreadyMemberOfGroup_ShouldThrowBusinessException()
        {
            // Arrange
            var group = CreateGeneralistGroup();
            var doctorId = Guid.NewGuid();
            
            group.AddMember(doctorId);

            // Act
            Action act = () => group.AddMember(doctorId);

            // Assert
            act.Should().Throw<BusinessException>()
                .WithMessage("*O médico já é membro deste grupo*");
        }

        [Fact]
        public void AddMember_MultipleMembers_ShouldAddAll()
        {
            // Arrange
            var group = CreateGeneralistGroup();
            var doctorId1 = Guid.NewGuid();
            var doctorId2 = Guid.NewGuid();
            var doctorId3 = Guid.NewGuid();

            // Act
            group.AddMember(doctorId1);
            group.AddMember(doctorId2);
            group.AddMember(doctorId3);

            // Assert
            group.Members.Should().HaveCount(3);
            group.Members.Select(m => m.DoctorAffiliationId).Should().Contain(new[] { doctorId1, doctorId2, doctorId3 });
        }

        #endregion

        #region RemoveMember


        [Fact]
        public void RemoveMember_WithExistingMember_ShouldRemoveFromGroup()
        {
            // Arrange
            var group = CreateGeneralistGroup();
            var doctorId = Guid.NewGuid();

            group.AddMember(doctorId);
            var member = group.GetMemberByIdOrThrow(doctorId);

            // Act
            member.Remove();

            // Assert
            group.Members.FirstOrDefault().DeletedOn.Should().NotBeNull();
        }

        #endregion
    }
}