// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SlayTheRelicsExporter.RelicStats;

internal enum ActionScopeKind
{
    Damage,
    Block,
    Energy,
    Draw,
    Power,
    Upgrade,
    MummifiedHand,
    GremlinHorn,
}

internal sealed class ActionScope
{
    public ulong PlayerId { get; }
    public string RelicEntry { get; }
    public ActionScopeKind Kind { get; }
    public int IntAccum { get; set; }
    public int SecondaryAccum { get; set; }
    public List<string>? CardNames { get; set; }
    public ActionScope? Parent { get; }

    public ActionScope(ulong playerId, string relicEntry, ActionScopeKind kind, ActionScope? parent)
    {
        PlayerId = playerId;
        RelicEntry = relicEntry;
        Kind = kind;
        Parent = parent;
    }
}

internal sealed class HandDrawTurnContext
{
    public ulong PlayerId { get; }
    public int BaseDraw { get; set; } = 5;
    public List<(string Key, int Delta)> Modifiers { get; } = new();
    public HandDrawTurnContext? Parent { get; }

    public HandDrawTurnContext(ulong playerId, HandDrawTurnContext? parent)
    {
        PlayerId = playerId;
        Parent = parent;
    }
}

internal static class AsyncTaskTracker
{
    private static readonly AsyncLocal<ActionScope?> CurrentScope = new();
    private static readonly AsyncLocal<HandDrawTurnContext?> CurrentHandDraw = new();

    public static ActionScope? ActiveScope => CurrentScope.Value;
    public static HandDrawTurnContext? ActiveHandDraw => CurrentHandDraw.Value;

    public static ActionScope? FindScope(ActionScopeKind kind)
    {
        var cur = CurrentScope.Value;
        while (cur != null)
        {
            if (cur.Kind == kind)
                return cur;
            cur = cur.Parent;
        }
        return null;
    }

    public static ActionScope PushScope(ulong playerId, string relicEntry, ActionScopeKind kind)
    {
        var scope = new ActionScope(playerId, relicEntry, kind, CurrentScope.Value);
        CurrentScope.Value = scope;
        return scope;
    }

    public static void PopScope(ActionScope expected)
    {
        var cur = CurrentScope.Value;
        while (cur != null)
        {
            if (cur == expected)
            {
                CurrentScope.Value = expected.Parent;
                return;
            }
            cur = cur.Parent;
        }
    }

    public static HandDrawTurnContext PushHandDraw(ulong playerId)
    {
        var ctx = new HandDrawTurnContext(playerId, CurrentHandDraw.Value);
        CurrentHandDraw.Value = ctx;
        return ctx;
    }

    public static void PopHandDraw(HandDrawTurnContext expected)
    {
        var cur = CurrentHandDraw.Value;
        while (cur != null)
        {
            if (cur == expected)
            {
                CurrentHandDraw.Value = expected.Parent;
                return;
            }
            cur = cur.Parent;
        }
    }

    public static async Task WrapTask(Task original, Action onSuccess)
    {
        await original;
        onSuccess();
    }

    public static async Task<T> WrapTask<T>(Task<T> original, Action<T> onSuccess)
    {
        T result = await original;
        onSuccess(result);
        return result;
    }
}
