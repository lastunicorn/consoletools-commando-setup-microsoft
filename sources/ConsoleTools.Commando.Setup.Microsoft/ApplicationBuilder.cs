using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;

/// <summary>
/// Builds a Commando <see cref="Application"/> whose commands, views and services are created by
/// the Microsoft dependency injection container.
/// </summary>
public class ApplicationBuilder : ApplicationBuilderBase<ApplicationBuilder>
{
	private readonly List<Action<IServiceCollection>> configureServicesActions = [];

	/// <summary>
	/// Initializes a new instance of the <see cref="ApplicationBuilder"/> class, with the built-in
	/// commands, like help, already registered.
	/// </summary>
	public ApplicationBuilder()
	{
	}

	/// <summary>
	/// Creates a new <see cref="ApplicationBuilder"/>, so that the whole setup can be written as a
	/// single chain of calls.
	/// </summary>
	public static ApplicationBuilder Create()
	{
		return new ApplicationBuilder();
	}

	/// <summary>
	/// Registers more services in the <see cref="IServiceCollection"/>, like the ones the commands
	/// depend on. The action runs when the application is built, after the Commando services are
	/// registered, so a service that it registers replaces the Commando one.
	/// </summary>
	public ApplicationBuilder ConfigureServices(Action<IServiceCollection> action)
	{
		if (action == null)
			throw new ArgumentNullException(nameof(action));

		configureServicesActions.Add(action);

		return this;
	}

	/// <summary>
	/// Adds the services to a new <see cref="IServiceCollection"/>, then runs the actions given to
	/// <see cref="ConfigureServices"/>, and builds the service provider. Disposing it disposes the
	/// services that it created, but not the instances that it was given.
	/// </summary>
	protected override BuiltContainer BuildContainer(IReadOnlyList<ServiceRegistration> registrations)
	{
		ServiceCollection serviceCollection = new();
		serviceCollection.AddServices(registrations);

		foreach (Action<IServiceCollection> action in configureServicesActions)
			action(serviceCollection);

		ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
		return new BuiltContainer(x => serviceProvider.GetRequiredService(x), serviceProvider.DisposeAsync);
	}
}