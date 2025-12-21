using MediatR;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.DeleteContactInfoById;

public sealed record DeleteContactInfoByIdCommand(Guid Id) : IRequest<Result<string>>;