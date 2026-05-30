using Restaurant.DTOs;
using Restaurant.Models;

namespace Restaurant.Services.Interfaces
{
    public interface ITableService
    {
        Task<bool> createTableAsync(TableRequest request);
        Task<IEnumerable<Table>> getAllTablesAsync();
        Task<bool> deleteTableAsync(int tableId);
        Task<bool> updateTableAsync(int tableId, TableRequest request);
    }
}
