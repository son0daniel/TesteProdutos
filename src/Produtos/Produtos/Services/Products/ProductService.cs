using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Produtos.Data;
using Produtos.Models.DTOs;
using Produtos.Models.Entities;

namespace Produtos.Services.Products
{
    public class ProductService : IProduct
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context) 
        {
            _context = context;
        }

        public async Task<ProductResponse?> CreateProduct(ProductRequest product)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == product.Category);

            if (category == null || product.Price <= 0)
                return null;

            var newProduct = new Product
            {
                Uid = Guid.NewGuid().ToString(),
                Name = product.Name,
                Price = product.Price,
                CategoryId = category.Id
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return new ProductResponse
            {
                Id = newProduct.Uid,
                Name = newProduct.Name,
                Price = newProduct.Price,
                Category = category.Name
            };
        }

        public async Task<ProductResponse?> GetProductByUid(string uid)
        {
            return await _context.Products
            .Where(p => p.Uid == uid)
            .Select(p => 
                new ProductResponse
                {
                    Id = p.Uid,
                    Name = p.Name,
                    Price = p.Price,
                    Category = p.Category.Name
                }
            )
            .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<ProductResponse>> ListAllProducts()
        {
            return await _context.Products.Select(p => 
                new ProductResponse
                {
                    Id = p.Uid,
                    Name = p.Name,
                    Price = p.Price,
                    Category = p.Category.Name
                }
            ).ToListAsync();
        }
    }
}
