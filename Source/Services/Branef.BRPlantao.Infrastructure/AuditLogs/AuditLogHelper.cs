#nullable disable
using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils.Extensions;
using Conecti.Common.Exceptions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Globalization;
using System.Reflection;

namespace Branef.BRPlantao.Infrastructure.AuditLogs;

/// <summary>
/// Classe auxiliar com métodos comuns para os observers de auditoria.
/// </summary>
public static class AuditLogHelper
{
    /// <summary>
    /// Converte a string do tipo de aplicação para o enum correspondente.
    /// </summary>
    public static ApplicationTypeEnum ToApplicationType(UserTypeEnum userTypeEnum)
       => userTypeEnum switch
       {
           UserTypeEnum.BackOffice => ApplicationTypeEnum.BackOffice,
           UserTypeEnum.Institution => ApplicationTypeEnum.Institution,
           UserTypeEnum.Doctor => ApplicationTypeEnum.Doctor,
           _ => throw new BusinessException(nameof(userTypeEnum), "Erro ao salvar ApplicationType")
       };

    /// <summary>
    /// Serializa um objeto para JSON mascarando propriedades marcadas com [SensitiveData].
    /// </summary>
    public static string Serialize(object obj)
    {
        return JsonConvert.SerializeObject(obj,
            new JsonSerializerSettings
            {
                ContractResolver = new SensitiveDataMaskingContractResolver(),
                NullValueHandling = NullValueHandling.Include
            });
    }

    /// <summary>
    /// Obtém o valor de uma propriedade de um objeto por reflexão.
    /// </summary>
    public static string GetPropertyValue(Type type, object obj, string propertyName)
        => Convert.ToString(type.GetProperty(propertyName)?.GetValue(obj), CultureInfo.InvariantCulture);

    /// <summary>
    /// Salva os logs de auditoria (AuditLog e AuditLogInternal).
    /// </summary>
    public static async Task SaveAuditLogsAsync(AuditLogDTO data, IAuditLogRepository auditLogRepository)
    {
        var auditLog = new AuditLog(
            data.UserId,
            data.ApplicationType,
            data.IpAddress,
            data.EntityId,
            data.ParentEntityId,
            data.EntityName,
            data.EventName,
            data.Key,
            data.OldValue,
            data.CurrentValue,
            data.Description,
            data.Message);

        await auditLogRepository.AddAsync(auditLog);

        var auditInternalLog = new AuditLogInternal(
            data.UserId,
            data.ApplicationType,
            data.Method,
            data.Route,
            data.IpAddress,
            DateTime.Now,
            data.StatusCode);

        await auditLogRepository.AddAsync(auditInternalLog);
    }

    /// <summary>
    /// Contract resolver que substitui o valor de propriedades [SensitiveData] por "**********" no JSON de auditoria.
    /// </summary>
    private sealed class SensitiveDataMaskingContractResolver : CamelCasePropertyNamesContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var property = base.CreateProperty(member, memberSerialization);

            if (member.GetCustomAttribute<SensitiveDataAttribute>() is not null)
            {
                property.ValueProvider = new MaskedValueProvider(MaskedFieldExtensions.MaskedValue);
            }

            return property;
        }
    }

    private sealed class MaskedValueProvider : IValueProvider
    {
        private readonly string _maskedValue;
        public MaskedValueProvider(string maskedValue) => _maskedValue = maskedValue;
        public object GetValue(object target) => _maskedValue;
        public void SetValue(object target, object value) { }
    }
}
