using FifteenPuzzle.Game;
using FifteenPuzzle.IO;
using Microsoft.Extensions.DependencyInjection;

namespace FifteenPuzzle;

/// <summary>
/// Configures the DI container for the 15 Puzzle game.
/// </summary>
public static class ServiceRegistration
{
    public static ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        return services.BuildServiceProvider();
    }

    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<Random>(_ => Random.Shared);
        services.AddSingleton<BoardGenerator>();
        services.AddSingleton<Board>(sp => sp.GetRequiredService<BoardGenerator>().Generate());

        services.AddSingleton<IRenderer, ConsoleRenderer>();
        services.AddSingleton<IInputReader, ConsoleInputReader>();
        services.AddSingleton<ActionDispatcher>();

        services.AddTransient<GameSession>();
    }
}
