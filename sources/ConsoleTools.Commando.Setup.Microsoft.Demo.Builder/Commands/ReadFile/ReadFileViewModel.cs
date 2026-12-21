using System.Text;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft.Demo.Builder.Commands.ReadFile;

internal class ReadFileViewModel
{
	public string FilePath { get; set; }

	public Encoding Encoding { get; set; }

	public string Content { get; set; }
}