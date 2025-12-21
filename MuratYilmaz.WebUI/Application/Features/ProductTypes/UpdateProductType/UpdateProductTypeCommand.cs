using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TS.Result;

namespace MuratYilmaz.Application.Features.ProductTypes.UpdateProductType;

public sealed record UpdateProductTypeCommand(
    Guid Id,
    string Name) : IRequest<Result<string>>;