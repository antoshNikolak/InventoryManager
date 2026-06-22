using MyBlazorApp.Entity;
using MyBlazorApp.UseCases.PluginInterfaces;

namespace MyBlazorApp.Plugins.InMemory
{

    public class InventoryRepository : IInventoryRepository
    {

        private List<Inventory> _inventories;
        
        public InventoryRepository()
        {
            _inventories = new List<Inventory>()
            {
                new Inventory { InventoryId = 1, InventoryName = "Bike Seat", Quantity = 7, Price = 32 },
                new Inventory { InventoryId = 2, InventoryName = "Bike Body", Quantity = 3, Price = 23 },
                new Inventory { InventoryId = 3, InventoryName = "Bike Wheels", Quantity = 5, Price = 52 },

            };
        }

        public async Task<IEnumerable<Inventory>> GetInvengtoriesByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return await Task.FromResult(_inventories);
            }
            return _inventories.Where(x0 => x0.InventoryName.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        public Task AddInventoryAsync(Inventory inventory)
        {
            if (_inventories.Any(x => x.InventoryId == inventory.InventoryId)) 
                return Task.CompletedTask;
            
            var maxId = _inventories.Max(x => x.InventoryId);
            inventory.InventoryId = maxId + 1;
            _inventories.Add(inventory);
            return Task.CompletedTask;

        }
    }
}