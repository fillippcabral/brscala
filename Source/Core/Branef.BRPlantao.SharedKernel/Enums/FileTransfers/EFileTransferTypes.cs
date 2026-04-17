using System.ComponentModel;

namespace Branef.BRPlantao.SharedKernel.Enums.FileTransfers
{
    public enum EFileTransferTypes
    {
        [Description("CADASTRO")]
        REGISTRATION,
        [Description("ATUALIZACAO")]
        UPDATE,
        [Description("DOCUMENTO")]
        DOCUMENT,
        [Description("REMESSA")]
        REMITTANCE
    }
}