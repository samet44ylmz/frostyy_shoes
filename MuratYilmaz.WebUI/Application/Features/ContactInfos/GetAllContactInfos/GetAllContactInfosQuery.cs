using MediatR;
using MuratYilmaz.Domain.Entities;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.GetAllContactInfos;

public sealed record GetAllContactInfosQuery() : IRequest<Result<List<ContactInfo>>>;