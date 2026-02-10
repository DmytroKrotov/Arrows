using Arrows.BLL.Models;
using Arrows.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.BLL.Interfaces
{
    public interface IAuthService
    {
        public Task<ResultDto<string>> RegisterAsync(RegisterDto register);
        public Task<ResultDto<string>> LoginAsync(LoginDto login);
    }
}
