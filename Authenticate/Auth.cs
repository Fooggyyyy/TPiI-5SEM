using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Authenticate
{
    public interface IAuthenticateService
    {
        Task<SignInResult> SignInAsync(string login, string password, bool rememberMe = false);
        Task SignOutAsync();
    }

    public class AuthenticateService : IAuthenticateService
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AuthenticateService(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<SignInResult> SignInAsync(string login, string password, bool rememberMe = false)
        {
            var user = await _userManager.FindByNameAsync(login);
            if (user == null)
                return SignInResult.Failed;

            return await _signInManager.PasswordSignInAsync(user, password, rememberMe, false);
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
