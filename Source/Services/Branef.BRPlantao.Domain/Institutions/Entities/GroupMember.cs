using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Institutions.Entities
{
    public class GroupMember : IEntity<Guid>
    {
        protected GroupMember() 
        {
            Id = Guid.NewGuid();
            BindingDate = DateTime.UtcNow;
        }

        public GroupMember(Guid groupId, Guid doctorAffiliationId) : this()
        {
            GroupId = groupId;
            DoctorAffiliationId = doctorAffiliationId;

        }
        public Guid Id { get; set; }
        public Guid GroupId { get; protected set; }
        public Guid DoctorAffiliationId { get; protected set; }
        public DateTime BindingDate { get; protected set; }
        public DateTime? DeletedOn { get; protected set; }

        public void Remove() => DeletedOn = DateTime.Now;
    }
}
