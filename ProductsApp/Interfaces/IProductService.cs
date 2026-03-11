using ProductsApp.Models;

namespace ProductsApp.Interfaces
{
    public interface IProductService
    {

        Task<IEnumerable<Product>> GetAllProductAsync();
        Task AddProductAsync(Product product);
        Task UpdateAsync(Product product);
        

    }
}
