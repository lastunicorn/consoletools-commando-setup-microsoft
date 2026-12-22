using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft.Demo.DependencyInjection;

internal class Setup
{
	public static IServiceProvider ConfigureServices()
	{
		IServiceCollection serviceCollection = new ServiceCollection();

		Assembly presentationAssembly = Assembly.GetExecutingAssembly();
		serviceCollection.AddCommando(presentationAssembly);

		return serviceCollection.BuildServiceProvider();
	}
}