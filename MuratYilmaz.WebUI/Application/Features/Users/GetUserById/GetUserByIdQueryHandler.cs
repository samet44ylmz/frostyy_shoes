using MediatR;
using Microsoft.AspNetCore.Identity;
using MuratYilmaz.Domain.Entities;
using TS.Result;

namespace MuratYilmaz.Application.Features.Users.GetUserById;

// 1. IRequestHandler'a hem talebi (Query) hem de dönecek tipi (Result<GetUserByIdQuery>) veriyoruz.
internal sealed class GetUserByIdQueryHandler(
    UserManager<AppUser> userManager) : IRequestHandler<GetUserByIdQuery, Result<GetUserByIdQuery>>
{
    public async Task<Result<GetUserByIdQuery>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        // 2. Kullanıcıyı veritabanından ID ile buluyoruz.
        var user = await userManager.FindByIdAsync(request.Id.ToString());

        if (user == null)
        {
            // Kullanıcı yoksa hata dön.
            return Result<GetUserByIdQuery>.Failure("Kullanıcı bulunamadı");
        }

        // 3. Bulunan kullanıcı bilgilerini senin record yapına (GetUserByIdQuery) dolduruyoruz.
        var result = new GetUserByIdQuery(
            user.Id,
            user.FirstName,
            user.LastName,
            user.UserName,
            user.Email);

        // 4. Başarılı sonucu TS.Result ile sarmalayıp geri gönderiyoruz.
        return Result<GetUserByIdQuery>.Succeed(result);
    }
}