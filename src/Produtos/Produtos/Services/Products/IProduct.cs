using Produtos.Models.DTOs;

namespace Produtos.Services.Products
{
    public interface IProduct
    {
        Task<IEnumerable<ProductResponse>> ListAllProducts();

        Task<ProductResponse?> GetProductByUid(string uid);

        Task<ProductResponse?> CreateProduct(ProductRequest product);
    }
}
