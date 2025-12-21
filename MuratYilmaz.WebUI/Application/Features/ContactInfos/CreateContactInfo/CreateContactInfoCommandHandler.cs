using AutoMapper;
using GenericRepository;
using MediatR;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using MuratYilmaz.WebUI.Application.Features.ContactInfos.CreateContactInfo;
using MuratYilmaz.WebUI.Application.Services;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.CreateContactInfo;

internal sealed class CreateContactInfoCommandHandler(
    IContactInfoRepository contactInfoRepository,
    IUnitOfWork unitOfWork,
    ICacheService cacheService,
    IMapper mapper) : IRequestHandler<CreateContactInfoCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateContactInfoCommand request, CancellationToken cancellationToken)
    {
        // İstersen burada "Aynı başlıktan var mı?" kontrolü yapabilirsin senin product'taki gibi.
        bool isExists = await contactInfoRepository.AnyAsync(p => p.Title == request.Title, cancellationToken);
        if (isExists)
        {
            return Result<string>.Failure("Bu başlıkta bir iletişim bilgisi zaten var.");
        }

        ContactInfo contactInfo = mapper.Map<ContactInfo>(request);

        await contactInfoRepository.AddAsync(contactInfo, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        cacheService.Remove("contactinfos");

        return "İletişim bilgisi başarıyla oluşturuldu";
    }
}