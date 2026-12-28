# ConsoleTools.Commando.Setup.Microsoft

## Unreleased

## v3.0.1

- [change] References ConsoleTools.Commando 3.0.1.
- [change] The package has a new icon, the one of ConsoleTools.Commando: a C around a gold prompt
  chevron, on olive.

## v3.0.0-beta

- [change] References ConsoleTools.Commando 3.0.0-alpha.5.
- [change] ApplicationBuilder derives from ApplicationBuilderBase<ApplicationBuilder>, from the
  ConsoleTools.Commando package. Its methods are the same, except UseCommandParser(Type), which is
  removed, so the code that calls the others compiles unchanged, but it must be recompiled.
- [new] UseSyntax(ICliSyntax), UseSyntax<TSyntax>() and UseSyntax(Type) choose the syntax.
- [delete] UseCommandParser(Type) is removed. UseSyntax(Type) replaces it:
  `UseSyntax(typeof(WindowsSyntax))`, or `UseSyntax<WindowsSyntax>()`.
- [new] UseConsoleOutput, HandleUnknownArguments, UseParsingCulture, AddValueConverter and
  RegisterCommandsFromAssemblyContaining<T>() come from the builder of ConsoleTools.Commando
  3.0.0-alpha.5, whose changelog describes them.
- [change] The syntax is created once, with ApplicationBuilder and with AddCommando, and the
  application and the help command share it. It was created for each service that needed it.
- [new] HandleUsageErrors sets the handler called for a mistake on the command line, like an unknown
  command or a missing parameter. It can report the error in its own words and choose the exit code.
- [new] RunAsync builds the application, runs it, disposes the service provider and returns the
  exit code. Disposing the service provider disposes the services that it created, like files or
  connections. A failure while building the application, or while disposing the service provider,
  reaches the HandleExceptions handler, and the run exits with code 1, or keeps its own exit code
  when it is not 0.
- [new] ApplicationBuilder is IAsyncDisposable. After Build(), dispose it once the application has
  run, to dispose the service provider: `await using ApplicationBuilder builder = ...`. Before,
  nothing disposed it.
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
