using GenericRepository;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;

using MuratYilmaz.WebUI.Infrastructure.Context;

namespace MuratYilmaz.Infrastructure.Repositories;

internal sealed class ContactInfoRepository : Repository<ContactInfo, ApplicationDbContext>, IContactInfoRepository
{
    public ContactInfoRepository(ApplicationDbContext context) : base(context)
    {
    }
}