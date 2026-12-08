using SportsStore.Core.Entities.Identity;

namespace SportsStore.Core.Interfaces
{
    public interface ITokenServices
    {
        string CreateToken(AppUser user, IList<String> roles);
    }
}
