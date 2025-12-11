using AutoMapper;
using DreamLanka.Application.DTOs.Auth;
using DreamLanka.Application.DTOs.Order;
using DreamLanka.Application.DTOs.Product;
using DreamLanka.Application.DTOs.User;
using DreamLanka.Domain.Entities;

namespace DreamLanka.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<UpdateProfileDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Role, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

        // Product mappings
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.FirstName + " " + src.Vendor.LastName : string.Empty))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
            .ForMember(dest => dest.ImageUrls, opt => opt.MapFrom(src => src.ProductImages.OrderBy(x => x.DisplayOrder).Select(x => x.ImageUrl).ToList()))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Ratings != null && src.Ratings.Any() ? (decimal?)src.Ratings.Average(r => r.RatingValue) : null))
            .ForMember(dest => dest.TotalRatings, opt => opt.MapFrom(src => src.Ratings != null ? src.Ratings.Count : 0));

        // Order mappings
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.FirstName + " " + src.Customer.LastName : string.Empty))
            .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.FirstName + " " + src.Vendor.LastName : null))
            .ForMember(dest => dest.DeliveryPartnerName, opt => opt.MapFrom(src => src.DeliveryPartner != null ? src.DeliveryPartner.FirstName + " " + src.DeliveryPartner.LastName : null))
            .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.Payment != null ? (Domain.Enums.PaymentStatus?)src.Payment.Status : null));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
            .ForMember(dest => dest.ProductImageUrl, opt => opt.MapFrom(src => src.Product.ProductImages.FirstOrDefault(x => x.IsPrimary) != null ? src.Product.ProductImages.FirstOrDefault(x => x.IsPrimary)!.ImageUrl : null));

        // Bank Detail mappings
        CreateMap<BankDetail, BankDetailDto>();
        CreateMap<BankDetailDto, BankDetail>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

        // Product Category mappings
        CreateMap<ProductCategory, ProductCategoryDto>()
            .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count));
    }
}

