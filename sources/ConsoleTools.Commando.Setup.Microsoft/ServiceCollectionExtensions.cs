using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;

internal static class ServiceCollectionExtensions
{
	/// <summary>
	/// Adds the Commando services to the service collection.
	/// </summary>
	public static void AddServices(this IServiceCollection serviceCollection, IEnumerable<ServiceRegistration> registrations)
	{
		foreach (ServiceRegistration registration in registrations)
		{
			ServiceDescriptor serviceDescriptor = CreateServiceDescriptor(registration);
			serviceCollection.Add(serviceDescriptor);
		}
	}

	private static ServiceDescriptor CreateServiceDescriptor(ServiceRegistration registration)
	{
		if (registration.Instance != null)
			return new ServiceDescriptor(registration.ServiceType, registration.Instance);

		ServiceLifetime lifetime = registration.Lifetime == RegistrationLifetime.Singleton
			? ServiceLifetime.Singleton
			: ServiceLifetime.Transient;

		if (registration.Factory != null)
			return new ServiceDescriptor(registration.ServiceType, x => registration.Factory(x.GetRequiredService), lifetime);

		return new ServiceDescriptor(registration.ServiceType, registration.ImplementationType, lifetime);
	}
}