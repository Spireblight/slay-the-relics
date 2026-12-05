// Derived in part from StsRelicStats (MIT License, Copyright (c) 2020 ForgottenArbiter). See LICENSE-RelicStats.

using System;
using System.Collections.Generic;

namespace SlayTheRelicsExporter.RelicStats.Core;

public sealed class ScopedModelStack<TModel> where TModel : class
{
    private readonly object _gate = new();
    private readonly List<(object Token, TModel Model)> _entries = new();

    public int Count
    {
        get
        {
            lock (_gate)
            {
                return _entries.Count;
            }
        }
    }

    public void Push(object token, TModel model)
    {
        lock (_gate)
        {
            _entries.Add((token, model));
        }
    }

    public void Pop(object token, TModel model)
    {
        lock (_gate)
        {
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_entries[i].Token, token) &&
                    ReferenceEquals(_entries[i].Model, model))
                {
                    _entries.RemoveAt(i);
                    return;
                }
            }
        }
    }

    public TModel? Peek()
    {
        lock (_gate)
        {
            return _entries.Count > 0 ? _entries[^1].Model : null;
        }
    }

    public TModel? FindLast(Func<TModel, bool> predicate)
    {
        lock (_gate)
        {
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                var model = _entries[i].Model;
                if (predicate(model))
                {
                    return model;
                }
            }
            return null;
        }
    }

    public void Clear()
    {
        lock (_gate)
        {
            _entries.Clear();
        }
    }
}
