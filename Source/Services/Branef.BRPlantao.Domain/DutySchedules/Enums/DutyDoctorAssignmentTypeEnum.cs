using System.ComponentModel;

namespace Branef.BRPlantao.Domain.DutySchedules.Enums
{
    public enum DutyDoctorAssignmentTypeEnum
    {
        [Description("Fixo")]
        Fixed = 1,

        [Description("Diarista")]
        ByDay = 2
    }
}
