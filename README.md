# RazorDock Gallery

**Fast by nature.**

Explore RazorDock in a real .NET 10 Blazor Interactive Server application. The Gallery contains runnable examples and C# and Razor snippets; it consumes the published NuGet packages, not the library source.

## Run locally

Prerequisite: .NET 10 SDK. Open a terminal in this repository.

```sh
dotnet restore Gallery/Gallery.csproj
dotnet run --project Gallery/Gallery.csproj -c Release -- --urls http://localhost:5080
```

Open [http://localhost:5080](http://localhost:5080).

The Gallery uses [RazorDock.Blazor](https://www.nuget.org/packages/RazorDock.Blazor/0.1.0-alpha.9) and its transitive dependency [RazorDock.Core](https://www.nuget.org/packages/RazorDock.Core/0.1.0-alpha.9). Version 0.1.0-alpha.9 is a prerelease; APIs may change. The packages must be available on NuGet.org for a clean restore.

## Explore

- Docking and tabs, floating panels, AutoHide and Pin.
- MultiWindow: use Shift + drag on an eligible document, and move it to another monitor. Browser permissions and placement policy apply; one external window per workspace in this version.
- Panel configuration, layout persistence, appearance and themes.
- Panel lifecycle and combined workspace playground.

## License

The Gallery example source code is available under the [MIT License](LICENSE). RazorDock names, logos and brand identity are not licensed as trademarks by this license.

The RazorDock libraries and runtime assets are separate proprietary dependencies, free for personal, commercial and public-sector use under the RazorDock Free License 1.0 included in their NuGet packages. No library source code or package binaries are included in this repository.

Created by Marco De Boni.
