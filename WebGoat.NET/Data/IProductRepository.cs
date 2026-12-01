using WebGoatCore.Models;

namespace WebGoatCore.Data
{
    public interface IProductRepository
    {
        Product GetProductById(int productId);
    }
}
