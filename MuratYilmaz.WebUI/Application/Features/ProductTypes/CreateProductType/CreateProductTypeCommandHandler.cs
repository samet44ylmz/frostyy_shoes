using GenericRepository;
using MediatR;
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

namespace MuratYilmaz.Application.Features.ProductTypes.CreateProductType;

internal sealed class CreateProductTypeCommandHandler(
    IProductTypeRepository productTypeRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService) : IRequestHandler<CreateProductTypeCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateProductTypeCommand request, CancellationToken cancellationToken)
    {
        ProductType productType = new()
        {
            Name = request.Name
        };

        await productTypeRepository.AddAsync(productType, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        cacheService.Remove("productTypes");

        return "Ürün tipi başarıyla oluşturuldu";
    }
}