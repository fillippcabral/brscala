using Branef.BRPlantao.Domain.Institutions.Enums;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Institutions.Entities
{
    public class SectorCategory : IEntity<int>
    {
        public SectorCategory()
        {

        }
        public int Id { get; set; }
        public string Name { get; set; }
        public MedicalComplexityEnum MedicalComplexity { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public DateTime? DeletedOn { get; set; }

    }
}
