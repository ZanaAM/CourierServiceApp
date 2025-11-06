using CourierService.Application.DTOs;
using CourierService.Application.Enums;
using CourierService.Application.Handlers;
using CourierService.Application.Interfaces;
using CourierService.Console.Services;
using CourierService.Inrfrastructure;
using CourierService.Inrfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CourierService.Console;

class Program
{
    static async Task Main(string[] args)
    {
        // Build host with dependency injection
        var host = CreateHostBuilder(args).Build();

        try
        {
            // Initialize database
            await InitializeDatabaseAsync(host);

            // Run the application
            await RunApplicationAsync(host);
        }
        catch (Exception ex)
        {
            var logger = host.Services.GetService<ILogger<Program>>();
            logger?.LogError(ex, "An error occurred while running the application");

            System.Console.WriteLine($"Fatal Error: {ex.Message}");
            Environment.Exit(1);
        }
    }

    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddInfrastructure();
                services.AddSingleton<ConsoleInputService>();
                services.AddSingleton<ConsoleOutputService>();
                services.AddLogging(builder =>
                {
                    builder.AddConsole()
                           .SetMinimumLevel(LogLevel.Warning);
                });
            });

    static async Task InitializeDatabaseAsync(IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CourierDbContext>();
        await context.Database.EnsureCreatedAsync();
    }

    static async Task RunApplicationAsync(IHost host)
    {
        using var scope = host.Services.CreateScope();

        var inputService = scope.ServiceProvider.GetRequiredService<ConsoleInputService>();
        var outputService = scope.ServiceProvider.GetRequiredService<ConsoleOutputService>();
        var factory = scope.ServiceProvider.GetRequiredService<ICalculationHandlerFactory>();

        bool continueApplication = true;

        while (continueApplication)
        {
            try
            {
                System.Console.Clear();
                (var input, int selectedOption) = inputService.ReadInput();

                var handler = factory.GetHandler((InputOptions)selectedOption);
                var result = await handler.HandleAsync(input);
                outputService.DisplayDeliveryResults(result, (InputOptions)selectedOption);
                continueApplication = outputService.AskForContinuation();
            }
            catch (Exception ex)
            {
                outputService.DisplayError(ex.Message);
                System.Console.WriteLine("Please try again with valid input.");
                continueApplication = outputService.AskForContinuation();
            }
        }
        System.Console.ReadLine();
    }
}
