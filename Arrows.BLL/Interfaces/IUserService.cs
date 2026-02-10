using Arrows.BLL.Models;
using Arrows.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.BLL.Interfaces
{
    public interface IUserService
    {
        public Task<ResultDto<UserDto>> GetByNameAsync(string userName);
        public Task<ResultDto<UserDto>> GetByIdAsync(string id);
        public Task<ResultDto<IList<string>>> GetRolesAsync(string userName);
        public Task<ResultDto<UserDto>> AddToRoleAsync(string userName,string role);
    }
}
