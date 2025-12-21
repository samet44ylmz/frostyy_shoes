using MediatR;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using MuratYilmaz.WebUI.Application.Services;
using TS.Result;

namespace MuratYilmaz.Application.Features.Products.GetAllProducts;

internal sealed class GetAllProductsQueryHandler(
    IProductRepository productRepository,
    ICacheService cacheService) : IRequestHandler<GetAllProductsQuery, Result<List<Product>>>
{
    public async Task<Result<List<Product>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        List<Product>? products;

        // Eğer dışarıdan bir Kategori ID'si veya Ürün Tipi ID'si gelmişse (Filtreleme isteniyorsa)
        if (request.CategoryId.HasValue || request.ProductTypeId.HasValue)
        {
            // Direkt veri tabanından filtrelenmiş, silinmemiş ürünleri getir
            var query = productRepository
                .GetAll()
                .Include(p => p.Category)
                .Include(p => p.ProductType)
                .Where(p => !p.IsDeleted);

            if (request.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == request.CategoryId.Value);
            }

            if (request.ProductTypeId.HasValue)
            {
                query = query.Where(p => p.ProductTypeId == request.ProductTypeId.Value);
            }

            products = await query
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
        }
        else
        {
            // Kategori veya Ürün Tipi seçilmemişse, senin mevcut cache sistemin çalışsın (Tüm ürünler)
            products = cacheService.Get<List<Product>>("products");

            if (products is null)
            {
                products = await productRepository
                    .GetAll()
                    .Include(p => p.Category)
                    .Include(p => p.ProductType)
                    .Where(p => !p.IsDeleted)
                    .OrderBy(p => p.Name)
                    .ToListAsync(cancellationToken);

                cacheService.Set("products", products);
            }
        }

        return (products);
    }
}