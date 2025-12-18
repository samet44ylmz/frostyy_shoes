using MediatR;
using MuratYilmaz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TS.Result;

namespace MuratYilmaz.Application.Features.ProductTypes.GetAllProductTypes;

public sealed record GetAllProductTypesQuery() : IRequest<Result<List<ProductType>>>;