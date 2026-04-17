using System.ComponentModel;

namespace Branef.BRPlantao.Domain.Users.Enums;

public enum ProfessionalRecordTypeEnum
{
    [Description("Ensino Superior")]
    HigherEducation = 1,

    [Description("Especialização")]
    Specialization = 2,

    [Description("Pós - Graduação")]
    Postgraduate = 3,

    [Description("Certificações")]
    Certifications = 4
}
