namespace DustInTheWind.ConsoleTools.Commando.Setup.Microsoft.Demo.Builder.Commands.ReadFile;

internal class ReadFileView : ViewBase<ReadFileViewModel>
{
	public override void Display(ReadFileViewModel viewModel)
	{
		WriteTitle("Reading a text file");
		WriteValue("File", viewModel.FilePath);
		WriteValue("Encoding", viewModel.Encoding.EncodingName);
		WriteValueBelowName("Content", viewModel.Content);
	}
}