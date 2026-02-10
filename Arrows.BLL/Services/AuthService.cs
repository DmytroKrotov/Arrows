using Arrows.BLL.Interfaces;
using Arrows.BLL.Models;
using Arrows.DAL.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<UserEntity> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        public AuthService(UserManager<UserEntity> userManager,IJwtTokenService jwtTokenService)
        {
            _jwtTokenService = jwtTokenService;
            _userManager = userManager;
        }
        public async Task<ResultDto<string>> LoginAsync(LoginDto login)
        {
            var user=await _userManager.FindByNameAsync(login.Name);
            if (user == null || !await _userManager.CheckPasswordAsync(user, login.Password))
            {
                return new ResultDto<string>()
                {
                    Status = false,
                    Descriptions= new[] { "Invalid credentials" }
                };
            }
            return await GenerateAuthResultAsync(user);
        }

        public async Task<ResultDto<string>> RegisterAsync(RegisterDto register)
        {
            UserEntity user = new UserEntity()
            {
                UserName = register.Name,

                Email = register.Email,

            };

            var result= await _userManager.CreateAsync(user,register.Password);
            if(!result.Succeeded)
            {
                return new ResultDto<string>() 
                { 
                    Status=false,
                    Descriptions=result.Errors.Select(e=>e.Description).ToList()
                };
            }
            return await GenerateAuthResultAsync(user);
            

        }
        private async Task<ResultDto<string>> GenerateAuthResultAsync(UserEntity user)
        {
            var roles= await _userManager.GetRolesAsync(user);
            var token = _jwtTokenService.GenerateJwtToken(user,roles);

            return new ResultDto<string>()
            {
                Status = true,
                Value = token
            };
        }
    }
}
