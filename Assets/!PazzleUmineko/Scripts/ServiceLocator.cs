using System;
using System.Collections.Generic;
using UnityEngine;

public interface IService { }

public static partial class ServiceLocator
{
    private static Dictionary<string, IService> _itemsNameMap;
    private static Dictionary<Type, IService> _itemsTypeMap;

    [RuntimeInitializeOnLoadMethod]
    static void Initialize()
    {
        _itemsNameMap = new();
        _itemsTypeMap = new();
    }

    public static TP Get<TP>(string name) where TP : IService
    {
        if (!_itemsNameMap.ContainsKey(name))
        {
            throw new Exception();
        }

        return (TP)_itemsNameMap[name];
    }

    public static TP Get<TP>() where TP : IService
    {
        if (!_itemsTypeMap.ContainsKey(typeof(TP)))
        {
            throw new Exception();
        }

        return (TP)_itemsTypeMap[typeof(TP)];
    }

    public static TP Register<TP>(TP newService, string name) where TP: IService
    {
        if (_itemsNameMap.ContainsKey(name))
        {
            throw new Exception();
        }

        _itemsNameMap[name] = newService;

        return newService;
    }

    public static TP Register<TP>(TP newService) where TP : IService
    {
        if (_itemsTypeMap.ContainsKey(typeof(TP)))
        {
            throw new Exception();
        }

        _itemsTypeMap[typeof(TP)] = newService;

        return newService;
    }

    public static TP Unregister<TP>(string name) where TP : IService
    {
        if (!_itemsNameMap.ContainsKey(name))
        {
            throw new Exception();
        }

        _itemsNameMap.Remove(name, out var val);

        return (TP)val;
    }

    public static TP Unregister<TP>() where TP : IService
    {
        if (!_itemsTypeMap.ContainsKey(typeof(TP)))
        {
            throw new Exception();
        }

        _itemsTypeMap.Remove(typeof(TP), out var val);

        return (TP)val;
    }
}