using GenericRepository;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using MuratYilmaz.WebUI.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TS.Result;

namespace MuratYilmaz.Application.Features.ProductTypes.DeleteProductType;

internal sealed class DeleteProductTypeCommandHandler(
    IProductTypeRepository productTypeRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService) : IRequestHandler<DeleteProductTypeCommand, Result<string>>
{
    public async Task<Result<string>> Handle(DeleteProductTypeCommand request, CancellationToken cancellationToken)
    {
        ProductType? productType = await productTypeRepository.GetByExpressionWithTrackingAsync(p => p.Id == request.Id, cancellationToken);

        if (productType is null)
        {
            return Result<string>.Failure("Ürün tipi bulunamadı");
        }

        productTypeRepository.Delete(productType);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        cacheService.Remove("productTypes");

        return "Ürün tipi başarıyla silindi";
    }
}