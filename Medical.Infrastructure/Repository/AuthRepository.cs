using AutoMapper;
using Medical.Application.DTO;
using Medical.Application.Service.Interface;
using Medical.Infrastructure.Prsistance.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Medical.Infrastructure.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public AuthRepository(UserManager<ApplicationUser> userManager,
                              IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<UserResponse> RegisterAsync(UserRegisterRequest requestDto)
        {
            var userMapped = _mapper.Map<ApplicationUser>(requestDto);

            var result = await _userManager.CreateAsync(userMapped, requestDto.PasswordHash);
            var result2 = await _userManager.AddToRoleAsync(userMapped, requestDto.Role);
            var response = _mapper.Map<UserResponse>(userMapped);
            return response;
        }

        public async Task<UserResponse> LoginAsync(UserLoginRequest requestDto)
        {
            var user = await _userManager.FindByEmailAsync(requestDto.Email);
            if (user == null)
                return new UserResponse();

            var check = await _userManager.CheckPasswordAsync(user, requestDto.Password);
            if (check==false)return new UserResponse();
            var response = _mapper.Map<UserResponse>(user);
            return response;
        }
        public async Task<UserResponse> checkToken(string token)
        {
            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.AccessToken == token);
            if (user == null) { throw new Exception(); }
            ;

            var response = _mapper.Map<UserResponse>(user);
            return response;
        }

        public async Task<bool> updateUserRefreshToken(UserResponse user)
        {
            var mappedUser = _mapper.Map<ApplicationUser>(user);
            var result = await _userManager.UpdateAsync(mappedUser);

            if (result.Succeeded)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}

