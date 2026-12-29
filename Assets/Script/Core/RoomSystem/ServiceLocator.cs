using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Minimal service registry for decoupling cross-system dependencies (DIP).
/// Always unregister in OnDestroy to prevent stale references across scenes or play sessions.
/// </summary>
public static class ServiceLocator
{
    private static readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        services.Clear();
    }

    public static void Register<T>(T service) where T : class
    {
        if (service == null) return;
        services[typeof(T)] = service;
    }

    public static void Unregister<T>(T service) where T : class
    {
        Type key = typeof(T);
        if (services.TryGetValue(key, out object existing) && ReferenceEquals(existing, service))
        {
            services.Remove(key);
        }
    }

    public static bool TryGet<T>(out T service) where T : class
    {
        if (services.TryGetValue(typeof(T), out object existing) && existing is T typed)
        {
            service = typed;
            return true;
        }

        service = null;
        return false;
    }

    public static T Get<T>() where T : class
    {
        TryGet(out T service);
        return service;
    }

    public static void Clear()
    {
        services.Clear();
    }
}
