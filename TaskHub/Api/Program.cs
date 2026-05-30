using Api.DependencyInjection;
using LoggingLibrary;

namespace Api;

public sealed class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Жизненные циклы DI");

        var host = Host.CreateDefaultBuilder(args)
            .UseInfraSerilog()
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            })
            .Build();

        var serviceProvider = host.Services;

        
        Console.WriteLine("\nСоздание Singleton сервисов");
        using (var tempScope = serviceProvider.CreateScope())
        {
            // Резолвим Singleton для создания
            tempScope.ServiceProvider.GetService<ISingletonService1>();
            tempScope.ServiceProvider.GetService<ISingletonService2>();
        }

        
        Console.WriteLine("\nПервый scope");
        using (var scope1 = serviceProvider.CreateScope())
        {
            DemonstrateAllServices(scope1.ServiceProvider, "первом scope");
        }

        Console.WriteLine("\nВторой scope");
        using (var scope2 = serviceProvider.CreateScope())
        {
            DemonstrateAllServices(scope2.ServiceProvider, "втором scope");
        }

        host.Run();
    }

    private static void DemonstrateAllServices(IServiceProvider serviceProvider, string scopeName)
    {
        Console.WriteLine($"\nДемонстрация в {scopeName}:");

        
        serviceProvider.DemonstrateServiceLifetime<ISingletonService1>("SingletonService1");
        serviceProvider.DemonstrateServiceLifetime<ISingletonService2>("SingletonService2");

        
        serviceProvider.DemonstrateServiceLifetime<IScopedService1>("ScopedService1");
        serviceProvider.DemonstrateServiceLifetime<IScopedService2>("ScopedService2");

        
        serviceProvider.DemonstrateServiceLifetime<ITransientService1>("TransientService1");
        serviceProvider.DemonstrateServiceLifetime<ITransientService2>("TransientService2");
    }
}