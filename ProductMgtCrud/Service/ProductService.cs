using Microsoft.EntityFrameworkCore;
using ProductMgtCrud.Data;
using ProductMgtCrud.Dto;
using ProductMgtCrud.Entity;
using ProductMgtCrud.Service.Interface;

namespace ProductMgtCrud.Service
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _appDbContext;

        public ProductService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task CreateProductAsync(ProductCreateDto productCreateDto)
        {
            var product =new Product
            {
                Name = productCreateDto.Name
            };
            await _appDbContext.Products.AddAsync(product);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int Id)
        {
            var product =await _appDbContext.Products.FindAsync(Id);
            if(product != null)
            {
                _appDbContext.Products.Remove(product);
                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ProductReadDto>> GetAllProductsAsync()
        {
            return await _appDbContext.Products
              .Select(p => new ProductReadDto
              {
                  Id = p.Id,
                  Name = p.Name
              })
              .ToListAsync();
        }

        public async Task<ProductReadDto> GetProductByIdAsync(int Id)
        {
            var product = await _appDbContext.Products.FindAsync(Id);
            if (product == null)
            {
                return null;
            }
            return new ProductReadDto
            {
                Id = product.Id,
                Name = product.Name
            };
        }

        public async Task UpdateProductAsync(int Id,ProductUpdateDto productUpdateDto)
        {
            var product = await _appDbContext.Products.FindAsync(productUpdateDto.Id);
            if(product != null)
            {
                product.Name=productUpdateDto.Name;
                await _appDbContext.SaveChangesAsync();

            }
        }
    }
}
