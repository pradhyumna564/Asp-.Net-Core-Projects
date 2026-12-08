using SportsStore.API.DTOS;
using SportsStore.Core.Entities.Identity;

namespace SportsStore.API.Extensions
{
    public static class AccountMapping_Extension
    {
        public static AppUser ToAppUser(this RegisterDTO registerDto)
        {
            return new AppUser()
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                UserName = registerDto.Email
            };
        }

        public static UserDTO ToUserDTO(this AppUser appUser, string token)
        {
            return new UserDTO()
            {
                DisplayName = appUser.DisplayName,
                Email = appUser.Email,
                Token = token
            };
        }
    }
}
