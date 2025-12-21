using GenericRepository;
using MediatR;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using MuratYilmaz.WebUI.Application.Services;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.DeleteContactInfoById;

internal sealed class DeleteContactInfoByIdCommandHandler(
    IContactInfoRepository contactInfoRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService) : IRequestHandler<DeleteContactInfoByIdCommand, Result<string>>
{
    public async Task<Result<string>> Handle(DeleteContactInfoByIdCommand request, CancellationToken cancellationToken)
    {
        ContactInfo? contactInfo = await contactInfoRepository.GetByExpressionWithTrackingAsync(p => p.Id == request.Id, cancellationToken);

        if (contactInfo is null)
        {
            return Result<string>.Failure("Kayıt bulunamadı");
        }

        contactInfoRepository.Delete(contactInfo);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        cacheService.Remove("contactinfos");

        return "Kayıt başarıyla silindi";
    }
}