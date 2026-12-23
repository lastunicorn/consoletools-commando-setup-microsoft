# ConsoleTools.Commando.Setup.Microsoft

## Unreleased

- [change] References ConsoleTools.Commando 3.0.0-alpha.4.
- [change] ApplicationBuilder derives from ApplicationBuilderBase<ApplicationBuilder>, from the
  ConsoleTools.Commando package. Its methods are the same, so the code that calls them compiles
  unchanged, but it must be recompiled.
- [new] UseSyntax(ICliSyntax) and UseSyntax<TSyntax>() choose the syntax. UseCommandParser(Type) is
  obsolete.
- [change] The syntax is created once, with ApplicationBuilder and with AddCommando, and the
  application and the help command share it. It was created for each service that needed it.
- [new] HandleUsageErrors sets the handler called for a mistake on the command line, like an unknown
  command or a missing parameter. It can report the error in its own words and choose the exit code.
- [new] RunAsync builds the application, runs it and returns the exit code. A failure while building
  it reaches the HandleExceptions handler, and the run exits with code 1.
- [change] ConfigureServices runs its action when the application is built, after the Commando
  services are registered, instead of at once. A service that it registers replaces the Commando
  one, the syntax and the commands included.
- [change] A second Build throws InvalidOperationException.
- [change] AddCommando with a syntax type throws ArgumentException at once when the type is not a
  syntax, instead of failing later, when the service provider is built or the application resolved.

## v3.0.0-alpha.3

- [change] References ConsoleTools.Commando 3.0.0-alpha.3, and no longer ConsoleTools.Commando.Parsing.
  The default syntax is PosixSyntax, from the DustInTheWind.ConsoleTools.Commando.Syntax namespace,
  instead of the obsolete CliSyntax, which was the same syntax. An application that names CliSyntax
  itself uses PosixSyntax instead, or references ConsoleTools.Commando.Parsing.
- [change] An application that passes typeof(WindowsSyntax) to UseCommandParser imports
  DustInTheWind.ConsoleTools.Commando.Syntax instead of DustInTheWind.ConsoleTools.Commando.Parsing.

## v3.0.0-alpha.2

- [change] Targets .NET 8.0 instead of .NET 6.0.
- [change] Licensed under MIT instead of GPL v3. The source files no longer carry the GPL header.
- [none] Added the Demo.Builder project, a demo that sets up the application with ApplicationBuilder.
- [none] The publish workflow accepts prerelease tags, like v3.0.0-alpha.2.
- [none] Disabled nullable reference types, and reformatted the C# files with tabs and CRLF line endings.
- [none] Added the package icon and a .gitattributes file.
- [none] Documented the public types, fixed the README sample to use IConsoleCommand, and renamed the
  Demo namespaces to match its folder.
