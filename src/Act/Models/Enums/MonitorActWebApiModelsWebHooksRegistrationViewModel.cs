using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The entity that the webhook will monitor and raise events for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MonitorActWebApiModelsWebHooksRegistrationViewModel>))]
public sealed class MonitorActWebApiModelsWebHooksRegistrationViewModel : OpenStringEnum<MonitorActWebApiModelsWebHooksRegistrationViewModel>
{
    private MonitorActWebApiModelsWebHooksRegistrationViewModel(string value) : base(value)
    {
    }

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Activities = new("Activities");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Companies = new("Companies");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Contacts = new("Contacts");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Fields = new("Fields");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Groups = new("Groups");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel History = new("History");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Opportunities = new("Opportunities");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Products = new("Products");

    public static readonly MonitorActWebApiModelsWebHooksRegistrationViewModel Custom = new("Custom");

    public TResult Match<TResult>(Func<TResult> onActivities,
        Func<TResult> onCompanies,
        Func<TResult> onContacts,
        Func<TResult> onFields,
        Func<TResult> onGroups,
        Func<TResult> onHistory,
        Func<TResult> onOpportunities,
        Func<TResult> onProducts,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activities => onActivities(),
            _ when this == Companies => onCompanies(),
            _ when this == Contacts => onContacts(),
            _ when this == Fields => onFields(),
            _ when this == Groups => onGroups(),
            _ when this == History => onHistory(),
            _ when this == Opportunities => onOpportunities(),
            _ when this == Products => onProducts(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivities,
        Action onCompanies,
        Action onContacts,
        Action onFields,
        Action onGroups,
        Action onHistory,
        Action onOpportunities,
        Action onProducts,
        Action onCustom,
        Action<string> otherwise)
    {
        if (this == Activities) onActivities();
        else if (this == Companies) onCompanies();
        else if (this == Contacts) onContacts();
        else if (this == Fields) onFields();
        else if (this == Groups) onGroups();
        else if (this == History) onHistory();
        else if (this == Opportunities) onOpportunities();
        else if (this == Products) onProducts();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
