using GenericRepository;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;

using MuratYilmaz.WebUI.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuratYilmaz.Infrastructure.Repositories;

internal sealed class ProductTypeRepository : Repository<ProductType, ApplicationDbContext>, IProductTypeRepository
{
    public ProductTypeRepository(ApplicationDbContext context) : base(context)
    {
    }
}