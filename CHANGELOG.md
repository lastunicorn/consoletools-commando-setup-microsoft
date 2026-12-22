# ConsoleTools.Commando.Setup.Microsoft

## Unreleased

- [none] The publish workflow uses NuGet Trusted Publishing instead of the NUGET_API_KEY secret.
- [none] The publish workflow rejects prerelease labels with leading zeros, like v3.0.0-alpha.01,
  at its version check: NuGet does not accept them, so the build failed later.
- [none] Renamed the Demo project to Demo.DependencyInjection, to match Demo.Builder.
- [none] All text files use LF line endings on every OS, instead of CRLF for the C# files.

## v3.0.0-alpha.2

- [change] Targets .NET 8.0 instead of .NET 6.0.
- [change] Licensed under MIT instead of GPL v3. The source files no longer carry the GPL header.
- [none] Added the Demo.Builder project, a demo that sets up the application with ApplicationBuilder.
- [none] The publish workflow accepts prerelease tags, like v3.0.0-alpha.2.
- [none] Disabled nullable reference types, and reformatted the C# files with tabs and CRLF line endings.
- [none] Added the package icon and a .gitattributes file.
- [none] Documented the public types, fixed the README sample to use IConsoleCommand, and renamed the
  Demo namespaces to match its folder.
