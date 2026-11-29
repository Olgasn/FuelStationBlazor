using FuelStationBlazor.Client.ViewModels;
using FuelStationBlazor.Shared.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FuelStationBlazor.Client.Services
{
    //Источник данных приложения: Web API сервера или встроенные демо-данные
    public interface IFuelStationApi
    {
        //true - демо-режим: данные берутся из статических файлов и не сохраняются после перезагрузки страницы
        bool IsDemo { get; }

        //Список всех операций
        Task<List<OperationViewModel>> GetOperationsAsync();
        //Список емкостей
        Task<List<Tank>> GetTanksAsync();
        //Список видов топлива
        Task<List<Fuel>> GetFuelsAsync();
        //Создание новой операции (OperationID == 0) или обновление существующей
        Task SaveOperationAsync(OperationViewModel operation);
        //Удаление операции
        Task DeleteOperationAsync(int operationId);
    }
}
