
using Microsoft.EntityFrameworkCore;
using Produtos.Data;
using Produtos.Models.DTOs;

namespace Produtos.Services.Category
{
    public class CategoryService : ICategory
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<CategoryDto>> GetCategories()
        {
            return await _context.Categories.Select(c =>
                new CategoryDto
                {
                    Id = c.Uid,
                    Name = c.Name
                }
            ).ToListAsync();
        }
    }
}
