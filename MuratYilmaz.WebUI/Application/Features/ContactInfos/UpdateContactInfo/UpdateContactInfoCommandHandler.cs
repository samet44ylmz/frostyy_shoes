using AutoMapper;
using GenericRepository;
using MediatR;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using MuratYilmaz.WebUI.Application.Services;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.UpdateContactInfo;

internal sealed class UpdateContactInfoCommandHandler(
    IContactInfoRepository contactInfoRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ICacheService cacheService) : IRequestHandler<UpdateContactInfoCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateContactInfoCommand request, CancellationToken cancellationToken)
    {
        ContactInfo? contactInfo = await contactInfoRepository.GetByExpressionWithTrackingAsync(p => p.Id == request.Id, cancellationToken);

        if (contactInfo is null)
        {
            return Result<string>.Failure("Kayıt bulunamadı");
        }

        // Başlık değişiyorsa ve yeni başlık başka kayıtta varsa kontrolü
        if (contactInfo.Title != request.Title)
        {
            bool isTitleExists = await contactInfoRepository.AnyAsync(p => p.Title == request.Title, cancellationToken);
            if (isTitleExists)
            {
                return Result<string>.Failure("Bu başlık zaten kullanılıyor");
            }
        }

        mapper.Map(request, contactInfo); // Mevcut nesneyi request ile güncelle

        await unitOfWork.SaveChangesAsync(cancellationToken);

        cacheService.Remove("contactinfos");

        return "İletişim bilgisi başarıyla güncellendi";
    }
}