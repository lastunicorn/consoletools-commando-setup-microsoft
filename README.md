# ConsoleTools.Commando.Setup.Microsoft

[![GitHub Repo](https://img.shields.io/badge/github-repo-blue?logo=github)](https://github.com/lastunicorn/consoletools-commando-setup-microsoft) [![GitHub Build](https://img.shields.io/github/actions/workflow/status/lastunicorn/consoletools-commando-setup-microsoft/build-master.yml?logo=github)](https://github.com/lastunicorn/consoletools-commando-setup-microsoft/actions/workflows/build-master.yml) [![NuGet Version](https://img.shields.io/nuget/v/ConsoleTools.Commando.Setup.Microsoft?logo=nuget)](https://www.nuget.org/packages/ConsoleTools.Commando.Setup.Microsoft) [![NuGet Downloads](https://img.shields.io/nuget/dt/ConsoleTools.Commando.Setup.Microsoft?logo=nuget)](https://www.nuget.org/packages/ConsoleTools.Commando.Setup.Microsoft)

`ConsoleTools.Commando.Setup.Microsoft` is a .NET library that sets up a Console Tools Commando application using Microsoft Dependency Injection.

## Installation

Package Manager:

```powershell
Install-Package ConsoleTools.Commando.Setup.Microsoft
```

.NET CLI:

```bash
dotnet add package ConsoleTools.Commando.Setup.Microsoft
```

> **Note**
>
> - The `ConsoleTools.Commando` package will be automatically included.

## Runtime Requirements

- Library target framework: `.NET 8.0` (`net8.0`)

## Quick Start

### 1) Build and run the `Application`

```c#
Application application = ApplicationBuilder.Create()
    .RegisterCommandsFrom(typeof(ReadCommand).Assembly) // Provide here the assembly containing your commands.
    .Build();

await application.RunAsync(args);
```

### 2) Create your commands

```c#
[NamedCommand("read", Description = "Display the content of a text file.")]
internal class ReadCommand : IConsoleCommand
{
    [NamedParameter("file", ShortName = 'f', Description = "The full path of the file.")]
    public string FilePath { get; set; }

    public Task Execute()
    {
        ...
    }
}
```

## Demo Projects

The repository includes two sample CLI projects:

- `sources/ConsoleTools.Commando.Setup.Microsoft.Demo.Builder`: sets up the application with the `ApplicationBuilder`, the recommended approach.
- `sources/ConsoleTools.Commando.Setup.Microsoft.Demo.DependencyInjection`: sets up the application by registering Commando into an `IServiceCollection` with `AddCommando`.

You can use these projects as reference implementations.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
