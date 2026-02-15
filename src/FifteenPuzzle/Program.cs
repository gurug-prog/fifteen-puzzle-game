using FifteenPuzzle;
using Microsoft.Extensions.DependencyInjection;

using var provider = ServiceRegistration.BuildServiceProvider();
var session = provider.GetRequiredService<GameSession>();
session.Run();
