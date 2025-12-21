using MediatR;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using TS.Result;

namespace MuratYilmaz.Application.Features.Products.GetProductById;

internal sealed class GetProductByIdQueryHandler(
    IProductRepository productRepository) : IRequestHandler<GetProductByIdQuery, Result<Product>>
{
    public async Task<Result<Product>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        // Tracking ile çekiyoruz ki güncelleme işleminde Entity Framework değişiklikleri algılayabilsin (ihtiyaç olursa)
        var product = await productRepository.GetByExpressionAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return Result<Product>.Failure("Ürün bulunamadı");
        }
        return product;
    }
}