using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;

/// <summary>
/// Registers Commando into an existing Microsoft <see cref="IServiceCollection"/>.
/// The recommended setup is the one using <see cref="ApplicationBuilder"/>.
/// </summary>
public static class DependencyInjectionSetup
{
	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the default command line syntax, <see cref="PosixSyntax"/>.
	/// </summary>
	public static void AddCommando(this IServiceCollection serviceCollection, params Assembly[] assemblies)
	{
		AddCommando(serviceCollection, typeof(PosixSyntax), assemblies);
	}

	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the specified command line syntax, which must implement
	/// <see cref="ICliSyntax"/>.
	/// </summary>
	public static void AddCommando(this IServiceCollection serviceCollection, Type commandParserType, params Assembly[] assemblies)
	{
		IReadOnlyList<ServiceRegistration> registrations = CommandoServices.CreateRegistrations(commandParserType, assemblies);
		serviceCollection.AddServices(registrations);
	}
}