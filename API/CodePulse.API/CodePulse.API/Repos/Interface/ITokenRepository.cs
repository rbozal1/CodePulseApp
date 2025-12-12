using Microsoft.AspNetCore.Identity;

namespace CodePulse.API.Repos.Interface
{
    public interface ITokenRepository
    {
        string CreateJwtToken( IdentityUser user, List<string> roles);

    }
}
