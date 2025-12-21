using MediatR;
using TS.Result;

namespace MuratYilmaz.Application.Features.Users.GetUserById;

// image_5f1a9.png dosyasındaki record tanımını bu şekilde güncelle:
public sealed record GetUserByIdQuery(
    Guid Id,
    string FirstName,
    string LastName,
    string UserName,
    string Email) : IRequest<Result<GetUserByIdQuery>>; // Bu kısım eksik olduğu için Handler hata veriyor!