using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;

/// <summary>
/// Builds a Commando <see cref="Application"/> whose commands, views and services are created by
/// the Microsoft dependency injection container.
/// </summary>
public class ApplicationBuilder
{
	private readonly IServiceCollection serviceCollection;
	private readonly MetadataContext metadataContext;
	private bool isCommandParserConfigured;
	private EventHandler<UnhandledApplicationExceptionEventArgs> unhandledExceptionHandler;

	/// <summary>
	/// Initializes a new instance of the <see cref="ApplicationBuilder"/> class, with the Commando
	/// services and the built-in commands, like help, already registered.
	/// </summary>
	public ApplicationBuilder()
	{
		serviceCollection = new ServiceCollection();
		metadataContext = new MetadataContext();

		ConfigureDefaultServices();
		LoadDefaultCommands();
	}

	/// <summary>
	/// Creates a new <see cref="ApplicationBuilder"/>, so that the whole setup can be written as a
	/// single chain of calls.
	/// </summary>
	public static ApplicationBuilder Create()
	{
		return new ApplicationBuilder();
	}

	private void ConfigureDefaultServices()
	{
		serviceCollection.AddTransient<EnhancedConsole>();

		serviceCollection.AddTransient<CommandRouter>();
		serviceCollection.AddTransient<ICommandFactory, CommandFactory>();

		serviceCollection.AddSingleton(metadataContext);

		serviceCollection.AddSingleton<Application>();
	}

	private void LoadDefaultCommands()
	{
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
	}

	/// <summary>
	/// Registers the commands and views found in the assembly returned by the specified provider.
	/// </summary>
	public ApplicationBuilder RegisterCommandsFrom(Func<Assembly> assemblyProvider)
	{
		if (assemblyProvider == null) throw new ArgumentNullException(nameof(assemblyProvider));

		Assembly assembly = assemblyProvider();
		metadataContext.LoadFrom(assembly);

		return this;
	}

	/// <summary>
	/// Registers the commands and views found in the assemblies returned by the specified provider.
	/// </summary>
	public ApplicationBuilder RegisterCommandsFrom(Func<IEnumerable<Assembly>> assemblyProvider)
	{
		if (assemblyProvider == null) throw new ArgumentNullException(nameof(assemblyProvider));

		Assembly[] assemblies = assemblyProvider().ToArray();
		metadataContext.LoadFrom(assemblies);

		return this;
	}

	/// <summary>
	/// Registers the commands and views found in the specified assemblies.
	/// </summary>
	public ApplicationBuilder RegisterCommandsFrom(params Assembly[] assemblies)
	{
		metadataContext.LoadFrom(assemblies);

		return this;
	}

	/// <summary>
	/// Registers the commands and views found in the assembly that contains the specified type.
	/// </summary>
	public ApplicationBuilder RegisterCommandsFromAssemblyContaining(Type type)
	{
		if (type == null) throw new ArgumentNullException(nameof(type));

		metadataContext.LoadFrom(type.Assembly);

		return this;
	}

	/// <summary>
	/// Registers the commands and views found in the assembly that calls this method.
	/// </summary>
	public ApplicationBuilder RegisterCommandsFromCurrentAssembly()
	{
		Assembly assembly = Assembly.GetCallingAssembly();
		metadataContext.LoadFrom(assembly);

		return this;
	}

	/// <summary>
	/// Registers the commands and views found in the entry assembly of the process.
	/// </summary>
	public ApplicationBuilder RegisterCommandsFromEntryAssembly()
	{
		Assembly assembly = Assembly.GetEntryAssembly();
		metadataContext.LoadFrom(assembly);

		return this;
	}

	/// <summary>
	/// Replaces the default command line syntax, <see cref="CliSyntax"/>, with the specified type,
	/// which must implement <see cref="ICliSyntax"/>.
	/// </summary>
	public ApplicationBuilder UseCommandParser(Type commandParserType)
	{
		if (commandParserType == null) throw new ArgumentNullException(nameof(commandParserType));

		bool typeIsCommandParser = typeof(ICliSyntax).IsAssignableFrom(commandParserType);

		if (!typeIsCommandParser)
		{
			string typeFullName = commandParserType.FullName;
			string commandParserTypeFullName = typeof(ICliSyntax).FullName;
			string message = $"Type {typeFullName} does not represent a command parser. A command parser must implement the {commandParserTypeFullName} interface.";

			throw new ArgumentException(message, nameof(commandParserType));
		}

		serviceCollection.AddTransient(typeof(ICliSyntax), commandParserType);

		isCommandParserConfigured = true;

		return this;
	}

	/// <summary>
	/// Gives access to the underlying <see cref="IServiceCollection"/>, to register more services,
	/// like the ones the commands depend on.
	/// </summary>
	public ApplicationBuilder ConfigureServices(Action<IServiceCollection> action)
	{
		if (action == null) throw new ArgumentNullException(nameof(action));

		action(serviceCollection);

		return this;
	}

	/// <summary>
	/// Sets the handler called when the application run throws an exception. The handler can set
	/// <see cref="UnhandledApplicationExceptionEventArgs.IsHandled"/> to stop Commando from displaying
	/// the error.
	/// </summary>
	public ApplicationBuilder HandleExceptions(EventHandler<UnhandledApplicationExceptionEventArgs> eventHandler)
	{
		unhandledExceptionHandler = eventHandler;

		return this;
	}

	/// <summary>
	/// Builds the dependency container and returns the <see cref="Application"/> created by it.
	/// No more commands can be registered after this call.
	/// </summary>
	public Application Build()
	{
		IServiceProvider serviceProvider = FinalizeContainerSetup();
		Application application = serviceProvider.GetService<Application>();

		if (unhandledExceptionHandler != null)
			application.UnhandledApplicationException += unhandledExceptionHandler;

		return application;
	}

	private IServiceProvider FinalizeContainerSetup()
	{
		if (!isCommandParserConfigured)
			serviceCollection.AddTransient(typeof(ICliSyntax), typeof(CliSyntax));

		metadataContext.Freeze();

		foreach (Type type in metadataContext.Commands.GetCommandTypes())
			serviceCollection.AddTransient(type);

		foreach (Type type in metadataContext.Views.GetViewTypes())
			serviceCollection.AddTransient(type);

		return serviceCollection.BuildServiceProvider();
	}
}