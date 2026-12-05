// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SlayTheRelicsExporter.RelicStats.Core;

namespace SlayTheRelicsExporter.RelicStats.Framework;

internal static class ActiveModelStack
{
    private static readonly ScopedModelStack<AbstractModel> Stack = new();

    public static void Push(object token, AbstractModel model) =>
        Stack.Push(token, model);

    public static void Pop(object token, AbstractModel model) =>
        Stack.Pop(token, model);

    public static void Clear() =>
        Stack.Clear();

    public static AbstractModel? ResolveActiveModel(PlayerChoiceContext? choiceContext)
    {
        var stacked = Stack.FindLast(m => RelicTrackerRegistry.HasModelType(m.GetType()));
        if (stacked != null)
            return stacked;

        if (choiceContext?.ModelStack != null)
        {
            foreach (var model in choiceContext.ModelStack)
            {
                if (model != null && RelicTrackerRegistry.HasModelType(model.GetType()))
                    return model;
            }
        }

        return null;
    }
}
