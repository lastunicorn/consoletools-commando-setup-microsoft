using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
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
	/// specified assemblies, using the default command line syntax, <see cref="CliSyntax"/>.
	/// </summary>
	public static void AddCommando(this IServiceCollection serviceCollection, params Assembly[] assemblies)
	{
		AddCommando(serviceCollection, typeof(CliSyntax), assemblies);
	}

	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the specified command line syntax, which must implement
	/// <see cref="ICliSyntax"/>.
	/// </summary>
	public static void AddCommando(this IServiceCollection serviceCollection, Type commandParserType, params Assembly[] assemblies)
	{
		serviceCollection.AddTransient<EnhancedConsole>();

		serviceCollection.AddTransient<CommandRouter>();
		serviceCollection.AddTransient<ICommandFactory, CommandFactory>();
		serviceCollection.AddTransient(typeof(ICliSyntax), commandParserType);

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.LoadFrom(assemblies);

		metadataContext.Freeze();

		serviceCollection.AddSingleton(metadataContext);

		foreach (Type type in metadataContext.Commands.GetCommandTypes())
			serviceCollection.AddTransient(type);

		foreach (Type type in metadataContext.Views.GetViewTypes())
			serviceCollection.AddTransient(type);

		serviceCollection.AddSingleton<Application>();
	}
}