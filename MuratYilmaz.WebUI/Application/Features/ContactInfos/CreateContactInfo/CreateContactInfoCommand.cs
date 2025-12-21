using MediatR;
using TS.Result;

namespace MuratYilmaz.WebUI.Application.Features.ContactInfos.CreateContactInfo;

public sealed record CreateContactInfoCommand(
    string Title,
    string Content,
    string Description,
    string Icon
) : IRequest<Result<string>>;