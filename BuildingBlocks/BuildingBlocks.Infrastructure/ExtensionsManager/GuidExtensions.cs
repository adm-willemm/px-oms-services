namespace BuildingBlocks.Infrastructure.ExtensionsManager;

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

public static class GuidExtension
{
    [DebuggerStepThrough]
    public static bool IsEmpty(this Guid target)
    {
        return target == Guid.Empty;
    }

    [DebuggerStepThrough]
    public static bool IsNotEmpty([NotNullWhen(true)] this Guid target)
    {
        return target != Guid.Empty;
    }

    public static bool IsNotNullOrEmpty(this Guid? target)
    {
        return target.GetValueOrDefault() != Guid.Empty;
    }

    public static bool IsNullOrEmpty(this Guid? target)
    {
        return target.GetValueOrDefault() == Guid.Empty;
    }

    [DebuggerStepThrough]
    public static string ToWithoutHypen(this Guid target)
    {
        return target.IsNotEmpty() ? target.ToString("N").Substring(0, 20) : "";
    }
    public static string ConvertIdToSubmissionFormat(this Guid id) => id.ToString().Replace("-", "");

    public static bool IsValidGuid(this Guid? target)  
    {
        if (target.IsNullOrEmpty())
        {
            return false;
        }
        return Guid.TryParse(target.ToString(), out _);
    }

}

