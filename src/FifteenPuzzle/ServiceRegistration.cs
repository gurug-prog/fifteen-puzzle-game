using FifteenPuzzle.Game;
using FifteenPuzzle.IO;
using Microsoft.Extensions.DependencyInjection;

namespace FifteenPuzzle;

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
        services.AddTransient<Random>(_ => Random.Shared);
        services.AddTransient<BoardGenerator>();
        services.AddSingleton<Board>(sp => sp.GetRequiredService<BoardGenerator>().Generate());

        services.AddTransient<IRenderer, ConsoleRenderer>();
        services.AddTransient<IInputReader, ConsoleInputReader>();

        services.AddTransient<GameSession>();
    }
}
