using MyBlazorApp.Entity;

namespace MyBlazorApp.UseCases.Inventories.interfaces
{

    public interface IViewInventoriesByNameUseCase
    {
        Task<IEnumerable<Inventory>> ExecuteAsync(string name = "");
    }
}