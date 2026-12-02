using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Act.Core.Hooks;
using Act.Core.Models;

namespace Act.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<HeaderParam>? Headers { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
