using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;

namespace ScanPay.Utility.Model;

public static class CriticalLoggingSafety
{
    public static bool Evaluate(Func<Exception, bool>? policy, Exception error, bool fallback, ILambdaContext context)
    {
        try { return policy?.Invoke(error) ?? fallback; }
        catch (Exception failure) { Signal("CRITICAL_POLICY_FAILED", failure, context); return fallback; }
    }

    public static Dictionary<string, string>? Enrich(Func<Dictionary<string, string>>? factory, ILambdaContext context)
    {
        try { return factory?.Invoke(); }
        catch (Exception failure) { Signal("CRITICAL_ENRICHMENT_FAILED", failure, context); return null; }
    }

    public static void Log(Action action)
    {
        try { action(); } catch { } // Auxiliary logging must not prevent capture/response.
    }

    private static void Signal(string stage, Exception failure, ILambdaContext context)
        => Log(() => context.Logger.LogLine($"{stage} type={failure.GetType().Name}"));
}
