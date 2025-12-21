using AutoMapper;
using MuratYilmaz.Application.Features.Categories.CreateCategory;
using MuratYilmaz.Application.Features.Categories.UpdateCategory;
using MuratYilmaz.Application.Features.ContactInfos.UpdateContactInfo;
using MuratYilmaz.Application.Features.Products.CreateProduct;
using MuratYilmaz.Application.Features.Products.UpdateProduct;
using MuratYilmaz.Application.Features.Users.CreateUser;
using MuratYilmaz.Application.Features.Users.UpdateUser;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.WebUI.Application.Features.ContactInfos.CreateContactInfo;

namespace MuratYilmaz.Application.Mapping;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateUserCommand, AppUser>();
        CreateMap<UpdateUserCommand, AppUser>();
        
        CreateMap<CreateProductCommand, Product>();
        CreateMap<UpdateProductCommand, Product>();

        CreateMap<CreateCategoryCommand, Domain.Entities.Category>();
        CreateMap<UpdateCategoryCommand, Domain.Entities.Category>();

        CreateMap<CreateContactInfoCommand, ContactInfo>();
        CreateMap<UpdateContactInfoCommand, ContactInfo>();

    }
}