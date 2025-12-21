using MediatR;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.UpdateContactInfo;

public sealed record UpdateContactInfoCommand(
    Guid Id,
    string Title,
    string Content,
    string Description,
    string Icon
) : IRequest<Result<string>>;