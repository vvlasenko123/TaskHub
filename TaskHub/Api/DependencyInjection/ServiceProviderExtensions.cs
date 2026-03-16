namespace Api.DependencyInjection;

public static class ServiceProviderExtensions
{
    public static void DemonstrateServiceLifetime<TService>(this IServiceProvider serviceProvider, string serviceName)
        where TService : class, IHasInstanceId
    {
        Console.WriteLine($"\nДемонстрация {serviceName}");

        var first = serviceProvider.GetService<TService>();
        var second = serviceProvider.GetService<TService>();

        if (first == null || second == null)
        {
            Console.WriteLine($"Не удалось получить сервис {serviceName}");
            return;
        }

        Console.WriteLine($"Первый InstanceId: {first.InstanceId}");
        Console.WriteLine($"Второй InstanceId: {second.InstanceId}");
        Console.WriteLine($"Это один и тот же объект: {ReferenceEquals(first, second)}");
    }
}