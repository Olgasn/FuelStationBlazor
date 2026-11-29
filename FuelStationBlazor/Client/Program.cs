using FuelStationBlazor.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace FuelStationBlazor.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            //WebAPIURL (wwwroot/appsettings*.json) - адрес Web API; "/" означает тот же сервер, что и у приложения.
            //Если адрес не задан, включается демо-режим: данные берутся из статических файлов wwwroot/data
            //(так приложение работает на GitHub Pages, где нет сервера).
            string apiUrl = builder.Configuration["WebAPIURL"];
            if (string.IsNullOrWhiteSpace(apiUrl))
                builder.Services.AddScoped<IFuelStationApi, DemoFuelStationApi>();
            else
                builder.Services.AddScoped<IFuelStationApi>(sp => new HttpFuelStationApi(sp.GetRequiredService<HttpClient>(), apiUrl));

            await builder.Build().RunAsync();
        }
    }
}
