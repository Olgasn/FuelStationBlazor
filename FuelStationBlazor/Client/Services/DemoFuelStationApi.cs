using FuelStationBlazor.Client.ViewModels;
using FuelStationBlazor.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace FuelStationBlazor.Client.Services
{
    //Демо-режим: данные читаются из статических файлов wwwroot/data/*.json и хранятся в памяти браузера.
    //Изменения действуют до перезагрузки страницы. Нужен для GitHub Pages, где нет сервера с API.
    public class DemoFuelStationApi(HttpClient http) : IFuelStationApi
    {
        private List<OperationViewModel> operations = [];
        private List<Tank> tanks = [];
        private List<Fuel> fuels = [];
        private int nextOperationId = 1;
        private Task loadTask;

        public bool IsDemo => true;

        public async Task<List<OperationViewModel>> GetOperationsAsync()
        {
            await EnsureLoadedAsync();
            //Отдаем копии, как это делает сервер: правка в форме не должна менять данные до сохранения
            return operations.Select(o => o.Clone()).ToList();
        }

        public async Task<List<Tank>> GetTanksAsync()
        {
            await EnsureLoadedAsync();
            return [.. tanks];
        }

        public async Task<List<Fuel>> GetFuelsAsync()
        {
            await EnsureLoadedAsync();
            return [.. fuels];
        }

        public async Task SaveOperationAsync(OperationViewModel operation)
        {
            await EnsureLoadedAsync();
            var saved = operation.Clone();
            //Названия топлива и емкости подставляются по кодам, как при запросе списка с сервера
            saved.FuelType = fuels.FirstOrDefault(f => f.FuelID == saved.FuelID)?.FuelType;
            saved.TankType = tanks.FirstOrDefault(t => t.TankID == saved.TankID)?.TankType;

            if (saved.OperationID > 0)//редактирование
            {
                int index = operations.FindIndex(o => o.OperationID == saved.OperationID);
                if (index < 0)
                    throw new InvalidOperationException($"Операция {saved.OperationID} не найдена");
                operations[index] = saved;
            }
            else//создание
            {
                saved.OperationID = nextOperationId++;
                operations.Add(saved);
            }
        }

        public async Task DeleteOperationAsync(int operationId)
        {
            await EnsureLoadedAsync();
            operations.RemoveAll(o => o.OperationID == operationId);
        }

        //Данные загружаются один раз; после неудачной загрузки следующая попытка повторит запрос
        private async Task EnsureLoadedAsync()
        {
            loadTask ??= LoadAsync();
            try
            {
                await loadTask;
            }
            catch
            {
                loadTask = null;
                throw;
            }
        }

        private async Task LoadAsync()
        {
            //Относительные адреса: файлы лежат рядом с приложением (учитывается <base href> на GitHub Pages)
            var loadedFuels = await http.GetFromJsonAsync<List<Fuel>>("data/fuels.json") ?? [];
            var loadedTanks = await http.GetFromJsonAsync<List<Tank>>("data/tanks.json") ?? [];
            var loadedOperations = await http.GetFromJsonAsync<List<OperationViewModel>>("data/operations.json") ?? [];

            fuels = loadedFuels;
            tanks = loadedTanks;
            operations = loadedOperations;
            nextOperationId = operations.Count == 0 ? 1 : operations.Max(o => o.OperationID) + 1;
        }
    }
}
