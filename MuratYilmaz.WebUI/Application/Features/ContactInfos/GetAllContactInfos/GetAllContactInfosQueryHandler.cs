using MediatR;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using MuratYilmaz.WebUI.Application.Services;
using TS.Result;

namespace MuratYilmaz.Application.Features.ContactInfos.GetAllContactInfos;

internal sealed class GetAllContactInfosQueryHandler(
    IContactInfoRepository contactInfoRepository,
    ICacheService cacheService) : IRequestHandler<GetAllContactInfosQuery, Result<List<ContactInfo>>>
{
    public async Task<Result<List<ContactInfo>>> Handle(GetAllContactInfosQuery request, CancellationToken cancellationToken)
    {
        List<ContactInfo>? contactInfos = cacheService.Get<List<ContactInfo>>("contactinfos");

        if (contactInfos is null)
        {
            contactInfos = await contactInfoRepository
                .GetAll()
                .OrderBy(p => p.Title)
                .ToListAsync(cancellationToken);

            cacheService.Set("contactinfos", contactInfos);
        }

        return contactInfos;
    }
}