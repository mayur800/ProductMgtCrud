using ProductMgtCrud.Dto;

namespace ProductMgtCrud.Service.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductReadDto>> GetAllProductsAsync();
        Task<ProductReadDto> GetProductByIdAsync(int Id);
        Task CreateProductAsync(ProductCreateDto productCreateDto);
        Task UpdateProductAsync(int Id,ProductUpdateDto productUpdateDto);
        Task DeleteProductAsync(int Id);

    }
}
