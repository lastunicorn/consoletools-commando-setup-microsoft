using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft.Demo.DependencyInjection;

/// <summary>
/// Note: The suggested setup approach is the one using <see cref="ApplicationBuilder"/>.
/// </summary>
internal static class Program
{
	private static async Task Main(string[] args)
	{
		IServiceProvider serviceProvider = Setup.ConfigureServices();

		using IServiceScope serviceScope = serviceProvider.CreateScope();

		Application application = serviceScope.ServiceProvider.GetService<Application>();
		await application.RunAsync(args);
	}
}