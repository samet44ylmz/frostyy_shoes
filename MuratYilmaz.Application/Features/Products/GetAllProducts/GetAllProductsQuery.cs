using MediatR;
using MuratYilmaz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TS.Result;

namespace MuratYilmaz.Application.Features.Products.GetAllProducts;

public sealed record GetAllProductsQuery(
    Guid? CategoryId = null,
    Guid? ProductTypeId = null) : IRequest<Result<List<Product>>>;