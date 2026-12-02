using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesPutContactSalutationPreferences610E1A3F operation.
/// </summary>
public sealed record PreferencesPutContactSalutationPreferences610E1A3FRequest
{
    /// <summary>
    /// List of affix types and values.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsPreferencesNameAffixSetting>? NameAffixSettings { get; init; }

    /// <summary>
    /// List of salutation types.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsPreferencesSalutationSetting>? SalutationSettings { get; init; }

    public bool? AutoShowDialog { get; init; }
}
