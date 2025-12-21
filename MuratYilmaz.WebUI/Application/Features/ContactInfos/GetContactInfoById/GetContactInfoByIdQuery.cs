using MediatR;
using MuratYilmaz.Domain.Entities;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.GetContactInfoById;

public sealed record GetContactInfoByIdQuery(Guid Id) : IRequest<Result<ContactInfo>>;