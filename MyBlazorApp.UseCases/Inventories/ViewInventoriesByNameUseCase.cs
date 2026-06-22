using MyBlazorApp.Entity;
using MyBlazorApp.UseCases.Inventories.interfaces;
using MyBlazorApp.UseCases.PluginInterfaces;

namespace MyBlazorApp.UseCases.Inventories
{
    public class ViewInventoriesByNameUseCase : IViewInventoriesByNameUseCase
    {

        private readonly IInventoryRepository inventoryRepository;

        public ViewInventoriesByNameUseCase(IInventoryRepository inventoryRepository)
        {
            this.inventoryRepository = inventoryRepository;
        }
        
        public async Task<IEnumerable<Inventory>> ExecuteAsync(string name = "")
        {
             return await inventoryRepository.GetInvengtoriesByNameAsync(name);
        }

    }

}