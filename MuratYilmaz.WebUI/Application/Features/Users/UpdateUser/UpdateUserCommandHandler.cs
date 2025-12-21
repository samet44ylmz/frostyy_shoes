using AutoMapper;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.WebUI.Application.Services;
using TS.Result;

namespace MuratYilmaz.Application.Features.Users.UpdateUser;

internal sealed class UpdateUserCommandHandler(
    ICacheService cacheService,
   
    UserManager<AppUser> userManager,
   
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateUserCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        AppUser? appUser =
            await userManager.Users
            .Where(p => p.Id == request.Id)
          
            .FirstOrDefaultAsync(cancellationToken);

      

        if (appUser is null)
        {
            return Result<string>.Failure("Kullanıcı bulunamadı");
        }

        if (appUser.UserName != request.UserName)
        {
            bool isUserNameExists = await userManager.Users.AnyAsync(p => p.UserName == request.UserName, cancellationToken);

            if (isUserNameExists)
            {
                return Result<string>.Failure("Bu kullanıcı adı daha önce kullanılmış");
            }
        }

        if (appUser.Email != request.Email)
        {
            bool isEmailExists = await userManager.Users.AnyAsync(p => p.Email == request.Email, cancellationToken);

            if (isEmailExists)
            {
                return Result<string>.Failure("Bu mail adresi daha önce kullanılmış");
            }

           
        }

        mapper.Map(request, appUser);

        IdentityResult identityResult = await userManager.UpdateAsync(appUser);


        if (!identityResult.Succeeded)
        {
            return Result<string>.Failure(identityResult.Errors.Select(s => s.Description).ToList());
        }

        if (request.Password is not null)
        {
            string token = await userManager.GeneratePasswordResetTokenAsync(appUser);

            identityResult = await userManager.ResetPasswordAsync(appUser, token, request.Password);

            if (!identityResult.Succeeded)
            {
                return Result<string>.Failure(identityResult.Errors.Select(s => s.Description).ToList());
            }
        }

     
  
      
        await unitOfWork.SaveChangesAsync(cancellationToken);

        cacheService.Remove("users");

        return "Kullanıcı başarıyla güncellendi";
    }
}