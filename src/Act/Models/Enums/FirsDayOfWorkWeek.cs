using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FirsDayOfWorkWeek>))]
public sealed record FirsDayOfWorkWeek : OpenStringEnum<FirsDayOfWorkWeek>
{
    private FirsDayOfWorkWeek(string value) : base(value)
    {
    }

    public static readonly FirsDayOfWorkWeek Sunday = new("Sunday");

    public static readonly FirsDayOfWorkWeek Monday = new("Monday");

    public static readonly FirsDayOfWorkWeek Tuesday = new("Tuesday");

    public static readonly FirsDayOfWorkWeek Wednesday = new("Wednesday");

    public static readonly FirsDayOfWorkWeek Thursday = new("Thursday");

    public static readonly FirsDayOfWorkWeek Friday = new("Friday");

    public static readonly FirsDayOfWorkWeek Saturday = new("Saturday");

    public TResult Match<TResult>(Func<TResult> onSunday,
        Func<TResult> onMonday,
        Func<TResult> onTuesday,
        Func<TResult> onWednesday,
        Func<TResult> onThursday,
        Func<TResult> onFriday,
        Func<TResult> onSaturday,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sunday => onSunday(),
            _ when this == Monday => onMonday(),
            _ when this == Tuesday => onTuesday(),
            _ when this == Wednesday => onWednesday(),
            _ when this == Thursday => onThursday(),
            _ when this == Friday => onFriday(),
            _ when this == Saturday => onSaturday(),
            _ => otherwise(Value)
        };

    public void Match(Action onSunday,
        Action onMonday,
        Action onTuesday,
        Action onWednesday,
        Action onThursday,
        Action onFriday,
        Action onSaturday,
        Action<string> otherwise)
    {
        if (this == Sunday) onSunday();
        else if (this == Monday) onMonday();
        else if (this == Tuesday) onTuesday();
        else if (this == Wednesday) onWednesday();
        else if (this == Thursday) onThursday();
        else if (this == Friday) onFriday();
        else if (this == Saturday) onSaturday();
        else otherwise(Value);
    }
}
