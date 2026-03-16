namespace Api.DependencyInjection;

public abstract class DisposedService : IHasInstanceId, IDisposable
{
    public Guid InstanceId { get; } = Guid.NewGuid();
    protected abstract string ServiceName { get; }

    protected DisposedService()
    {
        Console.WriteLine($"[CREATE] {ServiceName}: {InstanceId}");
    }

    public void Dispose()
    {
        Console.WriteLine($"[DISPOSE] {ServiceName}: {InstanceId}");
    }
}