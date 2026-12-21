using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;

internal class CommandFactory : ICommandFactory
{
	private readonly IServiceProvider serviceProvider;

	public CommandFactory(IServiceProvider serviceProvider)
	{
		this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
	}

	public object Create(CommandMetadata commandMetadata)
	{
		switch (commandMetadata.CommandKind)
		{
			case CommandKind.None:
				throw new TypeIsNotCommandException(commandMetadata.Type);

			case CommandKind.WithoutResult:
			case CommandKind.WithResult:
				return serviceProvider.GetService(commandMetadata.Type);

			default:
				throw new ArgumentOutOfRangeException();
		}
	}

	public object CreateView(Type viewType)
	{
		return serviceProvider.GetService(viewType);
	}
}