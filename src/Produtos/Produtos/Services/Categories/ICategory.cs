using Produtos.Models.DTOs;

namespace Produtos.Services.Category
{
    public interface ICategory
    {
        Task<IEnumerable<CategoryDto>> GetCategories();
    }
}
