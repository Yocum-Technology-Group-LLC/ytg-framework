#Claude.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

##Repository Overview
The YTG packages are used as the base of every project implementation we do as a company for internal tools as well as client projects. These aren't a "framework" as they are a toolset to make implementations more uniform across clients. Base classes and other helpers are part of this. The YTG.Framework is the core of the YTG packages. The Ytg.Framework.ConnectionManager contains the shared data access code across different data access technologies. Each technology we support has its own package: Ytg.Framework.Oracle, Ytg.Framework.SqlServer. As more data access dals are implemented, we'll add them here. 

##Build and Test Commands
###Build everything (framework and tests)
dotnet build Ytg.Framework.NuGet\Ytg.Framework.NuGet.sln

###Run all tests
dotnet test Ytg.Framework.NuGet\Ytg.Framework.NuGet.sln --no-build --verbosity normal --filter TestCategory!=SkipOnCIServer

## Solution Files

| Solution | Purpose |
|---|---|
| `Ytg.Framework.NuGet\Ytg.Framework.NuGet.sln` | **Primary** — framework + all tests (used by CI) |


Do not make any changes until you have 95% confidence in what you need to build. Ask me follow-up questions until you reach that confidence.