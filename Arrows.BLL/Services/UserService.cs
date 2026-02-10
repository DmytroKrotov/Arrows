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
    public class UserService : IUserService
    {
        private UserManager<UserEntity> _userManager;
        public UserService(UserManager<UserEntity> userManager)
        {
            _userManager=userManager;
        }
        public async Task<ResultDto<UserDto>> AddToRoleAsync(string userName, string role)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return new ResultDto<UserDto>()
                {
                    Status = false,
                    Descriptions = new List<string>()
                    {
                        $"User with Name {userName} not found "
                    }
                };

            }
            var result = await _userManager.AddToRoleAsync(user, role);
            if(!result.Succeeded)
            {
                return new ResultDto<UserDto>()
                {
                    Status = false,
                    Descriptions = new List<string>()
                    {
                        $"Role did not add "
                    }
                };
            }
            UserDto userDto = new UserDto()
            {
                Id = user.Id,
                Name = user.UserName,
                Email = user.Email,
                Phone = user.PhoneNumber
            };
            return new ResultDto<UserDto>()
            {
                Value = userDto,
                Status = true

            };
        }

        public async Task<ResultDto<UserDto>> GetByIdAsync(string id)
        {
            var user=await _userManager.FindByIdAsync(id);

            
            if (user == null)
            {
                return new ResultDto<UserDto>()
                {
                    Status = false,
                    Descriptions = new List<string>()
                    {
                        $"User with Id {id} not found "
                    }
                };

            }

            UserDto userDto = new UserDto()
            {
                Id = user.Id,
                Name=user.UserName,
                Email=user.Email,
                Phone=user.PhoneNumber
            };
            return new ResultDto<UserDto>()
            {
                Value=userDto,
                Status = true
                
            };

        }

        public async Task<ResultDto<UserDto>> GetByNameAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return new ResultDto<UserDto>()
                {
                    Status = false,
                    Descriptions = new List<string>()
                    {
                        $"User with Name {userName} not found "
                    }
                };

            }
            UserDto userDto = new UserDto()
            {
                Id = user.Id,
                Name = user.UserName,
                Email = user.Email,
                Phone = user.PhoneNumber
            };
            return new ResultDto<UserDto>()
            {
                Value = userDto,
                Status = true

            };
        }

        public async Task<ResultDto<IList<string>>> GetRolesAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return new ResultDto<IList<string>>()
                {
                    Status = false,
                    Descriptions = new List<string>()
                    {
                        $"User with Name {userName} not found "
                    }
                };

            }
            IList<string> roles = await _userManager.GetRolesAsync(user);
            
            return new ResultDto<IList<string>>()
            {
                Value = roles,
                Status = true

            };
        }
    }
}
