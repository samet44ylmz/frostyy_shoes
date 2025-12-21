using MediatR;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.GetContactInfoById;

internal sealed class GetContactInfoByIdQueryHandler(
    IContactInfoRepository contactInfoRepository) : IRequestHandler<GetContactInfoByIdQuery, Result<ContactInfo>>
{
    public async Task<Result<ContactInfo>> Handle(GetContactInfoByIdQuery request, CancellationToken cancellationToken)
    {
        var contactInfo = await contactInfoRepository.GetByExpressionAsync(p => p.Id == request.Id, cancellationToken);

        if (contactInfo is null)
        {
            return Result<ContactInfo>.Failure("Kayıt bulunamadı");
        }

        return contactInfo;
    }
}