# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`ConsoleTools.Commando.Setup.Microsoft` is a .NET library that sets up a Console Tools Commando application using Microsoft Dependency Injection. It is published on nuget.org as `ConsoleTools.Commando.Setup.Microsoft`, the package ID it had in the `ConsoleTools.Commando` repo. The assembly name and the root namespace keep the `DustInTheWind.` prefix.

The solution `ConsoleTools.Commando.Setup.Microsoft.slnx` has four projects under `sources/`:

- `ConsoleTools.Commando.Setup.Microsoft`: the library, the only project packed. Targets `net8.0`.
- `ConsoleTools.Commando.Setup.Microsoft.Demo.Builder`: a console app that sets up the library with `ApplicationBuilder`. Targets `net10.0`.
- `ConsoleTools.Commando.Setup.Microsoft.Demo.DependencyInjection`: a console app that sets up the library with `AddCommando` on an `IServiceCollection`. Targets `net10.0`.
- `ConsoleTools.Commando.Setup.Microsoft.Tests`: the tests (xunit v3).

## Commands

```bash
dotnet build ConsoleTools.Commando.Setup.Microsoft.slnx -c Release
dotnet test ConsoleTools.Commando.Setup.Microsoft.slnx -c Release --no-build
dotnet run --project sources/ConsoleTools.Commando.Setup.Microsoft.Demo.Builder
dotnet run --project sources/ConsoleTools.Commando.Setup.Microsoft.Demo.DependencyInjection
```

## Architecture

The library holds only what is specific to Microsoft Dependency Injection. The setup itself is in the `ConsoleTools.Commando` package, in the `DustInTheWind.ConsoleTools.Commando.Setup` namespace, the parent of the library's namespace:

- `ApplicationBuilder` derives from `ApplicationBuilderBase<ApplicationBuilder>` of the core, which has the `RegisterCommandsFrom...` methods, `UseSyntax`, `HandleExceptions`, `HandleUsageErrors`, `Build` and `RunAsync`, and loads the built-in commands. A new builder setting goes in the core, not here. The builder adds:
  - `Create()`, next to its public constructor;
  - `ConfigureServices(Action<IServiceCollection>)`, which records the action;
  - `BuildContainer`, called by `Build`: it creates a `ServiceCollection`, adds the Commando services, runs the recorded actions, builds the `ServiceProvider`, and returns `new BuiltContainer(x => serviceProvider.GetRequiredService(x), serviceProvider.DisposeAsync)`. The actions come last, so a service that they add replaces the Commando one. The core disposes the provider when the run of `RunAsync` ends, or when the builder is disposed after `Build`. It is disposed with `DisposeAsync`, since its `Dispose` throws for a service that implements only `IAsyncDisposable`. It disposes the services that it created, the transients resolved from it included, but not the instances that it was given.
- `ServiceCollectionExtensions.AddServices` (internal) translates the `ServiceRegistration` list of the core into `ServiceDescriptor`s: an `Instance`, an `ImplementationType`, or a `Factory` called with `GetRequiredService`, with `ServiceLifetime.Singleton` or `ServiceLifetime.Transient` from the `Lifetime`.
- `DependencyInjectionSetup.AddCommando`, the legacy setup, adds `CommandoServices.CreateRegistrations(syntaxType, assemblies)` to the user's `IServiceCollection`. Without a syntax type, it uses `PosixSyntax`.

The list of services comes from the core, with its own `ICommandFactory`, which creates the commands and the views through the service provider. The adapter has no command factory.

## Documentation

- [doc/code-conventions.md](doc/code-conventions.md): the C# conventions, imported at the end of this file.

## Changelog

`CHANGELOG.md` and `releasenotes.txt` are written for the users of the package: the changelog is packed into it, and the release notes are shown on nuget.org. Record only what they need to know.

A change that affects the users gets an entry under `## Unreleased` at the top of `CHANGELOG.md`, in the same commit as the change: a change to the public API or to its behavior, a fix of a bug in a released version, a change to the target frameworks, to the package dependencies or to the license. Any other change gets no entry: refactoring, non-public code, tests, the demos, build, CI, documentation, code style.

Describe what the users see, not how it was done: `- [bugfix] Loading a missing file returns NotFound instead of throwing.`, not `- [bugfix] Added a check in the file loader.`

The users see only the difference between two releases. A change to something already in the `Unreleased` section updates its entry instead of adding one: fixing a feature that was not released yet is not a `[bugfix]`, and removing it deletes its entry.

An entry is a list item that starts with its tag:

- `[new]`: a new feature
- `[change]`: changed behavior, target frameworks, dependencies or license
- `[bugfix]`: a fix of a bug in a released version
- `[delete]`: a removed feature

A long entry continues on the next lines, indented with 2 spaces.

Don't rename the `Unreleased` section or edit `releasenotes.txt`: the `dotnet-lib-release` skill does both at release time.

@doc/code-conventions.md
