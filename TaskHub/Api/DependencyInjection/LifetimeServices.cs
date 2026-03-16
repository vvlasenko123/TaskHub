namespace Api.DependencyInjection;

// Интерфейсы
public interface ISingletonService1 : IHasInstanceId { }
public interface ISingletonService2 : IHasInstanceId { }
public interface IScopedService1 : IHasInstanceId { }
public interface IScopedService2 : IHasInstanceId { }
public interface ITransientService1 : IHasInstanceId { }
public interface ITransientService2 : IHasInstanceId { }

// Реализации Singleton
public class SingletonService1 : DisposedService, ISingletonService1
{
    protected override string ServiceName => nameof(SingletonService1);
}

public class SingletonService2 : DisposedService, ISingletonService2
{
    protected override string ServiceName => nameof(SingletonService2);
}

// Реализации Scoped
public class ScopedService1 : DisposedService, IScopedService1
{
    protected override string ServiceName => nameof(ScopedService1);
}

public class ScopedService2 : DisposedService, IScopedService2
{
    protected override string ServiceName => nameof(ScopedService2);
}

// Реализации Transient
public class TransientService1 : DisposedService, ITransientService1
{
    protected override string ServiceName => nameof(TransientService1);
}

public class TransientService2 : DisposedService, ITransientService2
{
    protected override string ServiceName => nameof(TransientService2);
}