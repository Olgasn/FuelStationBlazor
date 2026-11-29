using FuelStationBlazor.Client.ViewModels;
using FuelStationBlazor.Shared.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace FuelStationBlazor.Client.Services
{
    //Работа с данными через Web API (проект Server)
    public class HttpFuelStationApi(HttpClient http, string apiUrl) : IFuelStationApi
    {
        //Адрес контроллера операций: "http://localhost:5000/" -> "http://localhost:5000/api/operations"
        private readonly string operationsUrl = apiUrl.TrimEnd('/') + "/api/operations";

        public bool IsDemo => false;

        public async Task<List<OperationViewModel>> GetOperationsAsync() =>
            await http.GetFromJsonAsync<List<OperationViewModel>>(operationsUrl) ?? [];

        public async Task<List<Tank>> GetTanksAsync() =>
            await http.GetFromJsonAsync<List<Tank>>(operationsUrl + "/tanks") ?? [];

        public async Task<List<Fuel>> GetFuelsAsync() =>
            await http.GetFromJsonAsync<List<Fuel>>(operationsUrl + "/fuels") ?? [];

        public async Task SaveOperationAsync(OperationViewModel operation)
        {
            var response = operation.OperationID > 0
                ? await http.PutAsJsonAsync(operationsUrl, operation)   //редактирование
                : await http.PostAsJsonAsync(operationsUrl, operation); //создание
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteOperationAsync(int operationId)
        {
            var response = await http.DeleteAsync($"{operationsUrl}/{operationId}");
            response.EnsureSuccessStatusCode();
        }
    }
}
