using MediatR;
using MuratYilmaz.Domain.Entities;
using TS.Result;

namespace MuratYilmaz.Application.Features.Products.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<Result<Product>>;