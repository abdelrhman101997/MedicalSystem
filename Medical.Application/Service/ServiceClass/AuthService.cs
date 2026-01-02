using Medical.Application.DTO;
using Medical.Application.Service.Interface;
using Medical.Domain.Interface;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Medical.Application.Service.ServiceClass
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly ITokenService _tokenService;
      

        public AuthService(IAuthRepository authRepository, ITokenService tokenService)
        {
            _authRepository = authRepository;
            _tokenService = tokenService;
        }


        public async Task<UserResponse> RegisterAsync(UserRegisterRequest request)
        {
            var userObj = await _authRepository.RegisterAsync(request);
            var user = (UserResponse)userObj;

            var token = await _tokenService.GenerateToken(user);
            user.AccessToken = token;
            var refreshToken = _tokenService.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            return user;
        }

        public async Task<UserResponse> LoginAsync(UserLoginRequest request)
        {
           
            var userObj = await _authRepository.LoginAsync(request);
            var user = (UserResponse)userObj;

            var token = await _tokenService.GenerateToken(user);
            user.AccessToken = token;
            var refreshToken = _tokenService.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            return user;
        }

        public async Task<UserResponse> RefreshTokenAsync(string token)
        {
            var userResponse = new UserResponse();

            var user = await _authRepository.checkToken(token);



            var newRefreshToken = _tokenService.GenerateRefreshToken();
            user.RefreshToken = newRefreshToken;

            await _authRepository.updateUserRefreshToken(user);


            userResponse.AccessToken = user.AccessToken;
            userResponse.Email = user.Email;
            userResponse.FirstName = user.FirstName;
            userResponse.LastName = user.LastName;

            userResponse.RefreshToken = newRefreshToken;

            userResponse.RefreshTokenExpiryTime = DateTime.Now.AddMinutes(10);
            return userResponse;
        }


        public async Task<bool> Logout(string token)
        {
            try
            {
                var user = await _authRepository.checkToken(token);

                if (user == null)
                    return false;

                user.AccessToken = null;
                user.ExpireToken = DateTime.Now;

                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = null;

                user.RevokeOn = DateTime.Now;  // logout

                await _authRepository.updateUserRefreshToken(user);

                return true;
            }
               catch (Exception ex)
            {
                return false;
            }
        }


    }
}
