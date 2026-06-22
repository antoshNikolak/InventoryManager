using MyBlazorApp.Entity;

namespace MyBlazorApp.UseCases.Inventories;

public interface IAddInventoryUseCase
{
    Task ExecuteAsync(Inventory inventory);
}