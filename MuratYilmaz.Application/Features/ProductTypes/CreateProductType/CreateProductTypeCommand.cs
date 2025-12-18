using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TS.Result;

namespace MuratYilmaz.Application.Features.ProductTypes.CreateProductType;

public sealed record CreateProductTypeCommand(
    string Name) : IRequest<Result<string>>;