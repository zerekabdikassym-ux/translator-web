
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Translator.Client;
using Translator.Client.Services;
using Translator.Client.State;

var b = WebAssemblyHostBuilder.CreateDefault(args);
b.RootComponents.Add<App>("#app");
b.RootComponents.Add<HeadOutlet>("head::after");

b.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5000/") });
b.Services.AddScoped<TranslateService>();
b.Services.AddScoped<AppState>();

await b.Build().RunAsync();
