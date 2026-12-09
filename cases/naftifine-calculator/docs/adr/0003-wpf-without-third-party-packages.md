# WPF on .NET 10, with no third-party packages

The calculator is a C# WPF application on .NET 10, the only SDK on the lab PC. The lab PC cannot reach nuget.org, so the program uses only what ships with the SDK, such as `System.Text.Json` for the catalog file. Test projects use the xUnit packages already in the local NuGet cache (`%USERPROFILE%\.nuget\packages`). WPF beat WinForms on the **Weighing sheet**. A WPF `FlowDocument` lays out a header, a table, breakdown lines and «Итого», then paginates and previews them for printing. WinForms would need every line drawn by coordinates in a `PrintDocument`, with page breaks done by hand. The live-recalculating Composition grid, with its locked «по хитозану» cell and breakdown sub-rows, also maps more directly onto WPF data binding.

## Considered Options

- **WinForms**: simpler, but printing and the grid would need much more hand-written code. Its main advantage, the Visual Studio form designer, does not apply: there is no Visual Studio on the PC, and the agent writes the code.
- **Avalonia, WinUI 3 or .NET MAUI**: each ships as NuGet packages or workloads that cannot be installed offline, and cross-platform support is not needed for a single Windows PC.
- **Third-party libraries** (MVVM toolkits, grid or print components): not available offline, and the program is small enough not to need them.

## Consequences

- MVVM plumbing such as `INotifyPropertyChanged` and commands is hand-written instead of coming from CommunityToolkit.Mvvm.
- The calculation core is a separate class library with no UI references, so the xUnit tests cover it without WPF.
