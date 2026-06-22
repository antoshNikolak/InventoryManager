using MyBlazorApp.Entity;
using MyBlazorApp.UseCases.PluginInterfaces;

namespace MyBlazorApp.UseCases.Inventories;

public class AddInventoryUseCase : IAddInventoryUseCase
{
    private readonly IInventoryRepository inventoryRepository;

    public AddInventoryUseCase(IInventoryRepository inventoryRepository)
    {
        this.inventoryRepository = inventoryRepository;
    }

    public async Task ExecuteAsync(Inventory inventory)
    {
        await this.inventoryRepository.AddInventoryAsync(inventory);
    }
}