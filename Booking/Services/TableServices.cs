using System.Collections;
using Azure.Core;
using Microsoft.EntityFrameworkCore;
using Restaurant.Data;
using Restaurant.DTOs;
using Restaurant.Models;
using Restaurant.Services.Interfaces;

public class TableService : ITableService
{
    private readonly ApplicationDbContext _context;
    public TableService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> createTableAsync(TableRequest request)
    {
        var tableExist = await _context.Tables
            .Where(t => t.TableNumber == request.TableNumber)
            .FirstOrDefaultAsync();

        if (tableExist != null)
        {
            return false;
        }

        var newTable = new Table
        {
            TableNumber = request.TableNumber,
            Capacity = request.Capacity
        };

        _context.Tables.Add(newTable);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Table>> getAllTablesAsync()
    {
        return await _context.Tables.ToListAsync();
    }

    public async Task<bool> deleteTableAsync(int tableId)
    {
        int rowsAffected = await _context.Tables
            .Where(t => t.Id == tableId)
            .ExecuteDeleteAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> updateTableAsync(int tableId, TableRequest request)
    {
        var tableExist = await _context.Tables
            .FirstOrDefaultAsync(t => t.Id == tableId);

        if (tableExist == null)
        {
            return false;
        }

        tableExist.TableNumber = request.TableNumber;
        tableExist.Capacity = request.Capacity;

        await _context.SaveChangesAsync();
        return true;
    }
}
