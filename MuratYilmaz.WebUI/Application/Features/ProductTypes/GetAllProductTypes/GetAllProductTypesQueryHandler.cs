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

namespace MuratYilmaz.Application.Features.ProductTypes.GetAllProductTypes;

internal sealed class GetAllProductTypesQueryHandler(
    IProductTypeRepository productTypeRepository,
    ICacheService cacheService) : IRequestHandler<GetAllProductTypesQuery, Result<List<ProductType>>>
{
    public async Task<Result<List<ProductType>>> Handle(GetAllProductTypesQuery request, CancellationToken cancellationToken)
    {
        List<ProductType>? productTypes = cacheService.Get<List<ProductType>>("productTypes");

        if (productTypes is null)
        {
            productTypes = await productTypeRepository.GetAll().Where(p => !p.IsDeleted).OrderBy(p => p.Name).ToListAsync(cancellationToken);

            cacheService.Set("productTypes", productTypes);
        }

        return productTypes;
    }
}