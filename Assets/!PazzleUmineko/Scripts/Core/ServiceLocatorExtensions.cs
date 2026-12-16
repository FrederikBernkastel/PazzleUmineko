public static class ServiceLocatorExtensions
{
    public static TP Register<TP>(this TP newService) where TP : IService
    {
        return ServiceLocator.Register(newService);
    }

    public static TP Unregister<TP>(this TP _) where TP : IService
    {
        return ServiceLocator.Unregister<TP>();
    }

    public static TP Register<TP>(this TP newService, string name) where TP : IService
    {
        return ServiceLocator.Register(newService, name);
    }

    public static TP Unregister<TP>(this TP _, string name) where TP : IService
    {
        return ServiceLocator.Unregister<TP>(name);
    }
}