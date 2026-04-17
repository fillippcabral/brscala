using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Institutions.ValueObjects;

public class HourRange : ValueObject<HourRange>
{
    private static readonly TimeSpan MinTime = TimeSpan.Zero;
    private static readonly TimeSpan MaxTime = TimeSpan.FromDays(1);
    private HourRange() 
    { 
    }

    private HourRange(TimeSpan start, TimeSpan end)
    {
        Start = start;
        End = end;
    }
    public TimeSpan Start { get; private set; }
    public TimeSpan End { get; private set; }

    protected override IEnumerable<object> EqualityCheckAttributes
    {
        get
        {
            yield return Start;
            yield return End;
        }
    }

    public static HourRange Create(TimeSpan start, TimeSpan end)
    {
        var errors = new List<ErrorMessage>();

        if (start < TimeSpan.Zero || start >= TimeSpan.FromDays(1))
        {
            errors.Add(new ErrorMessage(
                "INVALID_START_TIME",
                "Horário de início inválido. Deve estar entre 00:00 e 23:59",
                nameof(Start)));
        }

        if (end < TimeSpan.Zero || end >= TimeSpan.FromDays(1))
        {
            errors.Add(new ErrorMessage(
                "INVALID_END_TIME",
                "Horário de término inválido. Deve estar entre 00:00 e 23:59",
                nameof(End)));
        }

        if (errors.Any())
            throw new BusinessException(errors);

        if (start == end)
        {
            throw new BusinessException(
                "EQUAL_TIMES",
                "Horários de início e término não podem ser iguais",
                nameof(Start));
        }

        return new HourRange(start, end);
    }
}

