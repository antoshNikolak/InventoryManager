using MyBlazorApp.Entity;

namespace MyBlazorApp.UseCases.PluginInterfaces
{
    public interface IInventoryRepository
    {
        public Task<IEnumerable<Inventory>> GetInvengtoriesByNameAsync(string name);

        public Task AddInventoryAsync(Inventory inventory);
    }

}

