using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Product;

namespace DreamLanka.Application.Interfaces;

public interface IProductService
{
    Task<ServiceResponse<ProductDto>> CreateProductAsync(Guid vendorId, CreateProductDto dto);
    Task<ServiceResponse<ProductDto>> UpdateProductAsync(Guid vendorId, Guid productId, UpdateProductDto dto);
    Task<ServiceResponse> DeleteProductAsync(Guid vendorId, Guid productId);
    Task<ServiceResponse<ProductDto>> GetProductByIdAsync(Guid productId);
    Task<ServiceResponse<List<ProductDto>>> GetVendorProductsAsync(Guid vendorId);
    Task<ServiceResponse<List<ProductDto>>> GetAllProductsAsync(string? searchTerm, Guid? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<ServiceResponse> UpdateStockAsync(Guid vendorId, Guid productId, int quantity);
    Task<ServiceResponse> UpdatePriceAsync(Guid vendorId, Guid productId, decimal price);
}


