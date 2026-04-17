using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Branef.BRPlantao.Domain.Institutions.Enums
{
    public enum MedicalComplexityEnum
    {
        [Description("Não se aplica")]
        None = 0,
        [Description("Baixa Complexidade")]
        Low = 1,
        [Description("Média Complexidade")]
        Medium = 2,
        [Description("Alta Complexidade")]
        High = 3,
        [Description("Especialista")]
        Specialist = 4
    }
}
