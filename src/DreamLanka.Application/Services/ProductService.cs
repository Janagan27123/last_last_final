using AutoMapper;
using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Product;
using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Entities;
using DreamLanka.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IMapper _mapper;
    private readonly IQueryService _queryService;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IUnitOfWork unitOfWork,
        IFileStorageService fileStorageService,
        IMapper mapper,
        IQueryService queryService,
        ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _fileStorageService = fileStorageService;
        _mapper = mapper;
        _queryService = queryService;
        _logger = logger;
    }

    public async Task<ServiceResponse<ProductDto>> CreateProductAsync(Guid vendorId, CreateProductDto dto)
    {
        try
        {
            var vendor = await _unitOfWork.Users.GetByIdAsync(vendorId);
            if (vendor == null || vendor.Role != UserRole.Vendor)
            {
                return ServiceResponse<ProductDto>.FailureResult("Vendor not found");
            }

            var product = new Product
            {
                VendorId = vendorId,
                CategoryId = dto.CategoryId,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                Unit = dto.Unit,
                DiscountPercentage = dto.DiscountPercentage,
                IsActive = true
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            // Upload product images
            for (int i = 0; i < dto.Images.Count; i++)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(dto.Images[i], "products");
                var productImage = new ProductImage
                {
                    ProductId = product.Id,
                    ImageUrl = imageUrl,
                    IsPrimary = i == 0,
                    DisplayOrder = i
                };
                await _unitOfWork.ProductImages.AddAsync(productImage);
            }

            await _unitOfWork.SaveChangesAsync();

            var productDto = await GetProductDtoAsync(product.Id);
            return ServiceResponse<ProductDto>.SuccessResult(productDto, "Product created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return ServiceResponse<ProductDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<ProductDto>> UpdateProductAsync(Guid vendorId, Guid productId, UpdateProductDto dto)
    {
        try
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null || product.VendorId != vendorId)
            {
                return ServiceResponse<ProductDto>.FailureResult("Product not found");
            }

            product.CategoryId = dto.CategoryId;
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.Unit = dto.Unit;
            product.IsActive = dto.IsActive;
            product.DiscountPercentage = dto.DiscountPercentage;
            product.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            var productDto = await GetProductDtoAsync(product.Id);
            return ServiceResponse<ProductDto>.SuccessResult(productDto, "Product updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product");
            return ServiceResponse<ProductDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> DeleteProductAsync(Guid vendorId, Guid productId)
    {
        try
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null || product.VendorId != vendorId)
            {
                return ServiceResponse.FailureResult("Product not found");
            }

            await _unitOfWork.Products.DeleteAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("Product deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<ProductDto>> GetProductByIdAsync(Guid productId)
    {
        try
        {
            var productDto = await GetProductDtoAsync(productId);
            if (productDto == null)
            {
                return ServiceResponse<ProductDto>.FailureResult("Product not found");
            }

            return ServiceResponse<ProductDto>.SuccessResult(productDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product");
            return ServiceResponse<ProductDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<List<ProductDto>>> GetVendorProductsAsync(Guid vendorId)
    {
        try
        {
            var products = await _queryService.GetVendorProductsWithDetailsAsync(vendorId);
            var productDtos = products.Select(p => _mapper.Map<ProductDto>(p)).ToList();
            return ServiceResponse<List<ProductDto>>.SuccessResult(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vendor products");
            return ServiceResponse<List<ProductDto>>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<List<ProductDto>>> GetAllProductsAsync(string? searchTerm, Guid? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        try
        {
            var products = await _queryService.GetAllProductsWithDetailsAsync(searchTerm, categoryId, minPrice, maxPrice);
            var productDtos = products.Select(p => _mapper.Map<ProductDto>(p)).ToList();
            return ServiceResponse<List<ProductDto>>.SuccessResult(productDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            return ServiceResponse<List<ProductDto>>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> UpdateStockAsync(Guid vendorId, Guid productId, int quantity)
    {
        try
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null || product.VendorId != vendorId)
            {
                return ServiceResponse.FailureResult("Product not found");
            }

            product.StockQuantity = quantity;
            product.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("Stock updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating stock");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> UpdatePriceAsync(Guid vendorId, Guid productId, decimal price)
    {
        try
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product == null || product.VendorId != vendorId)
            {
                return ServiceResponse.FailureResult("Product not found");
            }

            product.Price = price;
            product.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("Price updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating price");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    private async Task<ProductDto?> GetProductDtoAsync(Guid productId)
    {
        var product = await _queryService.GetProductWithDetailsAsync(productId);
        return product != null ? _mapper.Map<ProductDto>(product) : null;
    }
}

