using Restaurant.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Restaurant.Models;
using Restaurant.Services.Interfaces;

namespace Restaurant.Components.Pages.Admin
{
    public partial class Admin
    {
        [Inject] public ITableService tableService { get; set; } = default!;
        [Inject] public NavigationManager navManager { get; set; } = default!;
        private TableRequest tableRequest { get; set; } = new();
        private string errorMessage = "";
        private IEnumerable<Table>? tables;

        private bool isAdding = false;
        private bool isEditing = false;
        private int selectedTableId;

        protected override async Task OnInitializedAsync()
        {
            await loadTables();
        }

        private void openAddPanel()
        {
            isEditing = false;
            tableRequest = new TableRequest { Capacity = 2 };
            isAdding = true;
        }

        private void closePanels()
        {
            isAdding = false;
            isEditing = false;
            selectedTableId = 0;
            errorMessage = "";
        }

        private async Task handleTable()
        {
            errorMessage = "";
            bool success = await tableService.createTableAsync(tableRequest);

            if (success)
            {
                tableRequest = new TableRequest();
                closePanels();
                await loadTables();
            }
            else
            {
                errorMessage = "Database failed to create table configuration. Please check inputs.";
            }
        }

        private async Task loadTables()
        {
            try
            {
                tables = await tableService.getAllTablesAsync();
            }
            catch (Exception ex)
            {
                errorMessage = "Could not load tables. Please check your database server connectivity.";
                Console.WriteLine($"Fatal Load Exception: {ex.Message}");
            }
        }

        private async Task deleteTables(int tableId)
        {
            errorMessage = "";
            if (isEditing && selectedTableId == tableId) closePanels();

            try
            {
                bool success = await tableService.deleteTableAsync(tableId);

                if (success)
                {
                    await loadTables();
                }
                else
                {
                    errorMessage = "Could not delete the table. It might be linked to an active booking.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "An error occurred while trying to delete the table.";
                Console.WriteLine($"Delete error: {ex.Message}");
            }
        }

        private void prepareEdit(Table table)
        {
            isAdding = false;
            selectedTableId = table.Id;

            tableRequest = new TableRequest
            {
                TableNumber = table.TableNumber,
                Capacity = table.Capacity
            };

            isEditing = true;
        }

        private async Task handleUpdate()
        {
            errorMessage = "";
            bool success = await tableService.updateTableAsync(selectedTableId, tableRequest);

            if (success)
            {
                closePanels();
                await loadTables();
            }
            else
            {
                errorMessage = "Failed to update table configuration in the database.";
            }
        }
    }
}
