using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.MedicalSpecialty
{
    public interface IMedicalSpecialtyRepository : IRepository<MedicalSpecialty>
    {
        Task<MedicalSpecialty> GetAsyncBy(Expression<Func<MedicalSpecialty, bool>> predicate);
    }
}
