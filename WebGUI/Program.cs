using System.Globalization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WebGUI;
using WebGUI.Data;

// WPF-bindningar formaterar datum och tal med en-US oavsett systemspråk
// (t.ex. "10/1/2023" och "6:00 AM"), så webbversionen gör likadant.
CultureInfo culture = CultureInfo.GetCultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// SQLite i webbläsaren i stället för skolans SQL Server
WebDatabase.Initialize();

await builder.Build().RunAsync();
