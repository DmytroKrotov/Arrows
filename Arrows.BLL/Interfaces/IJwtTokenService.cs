using Arrows.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.BLL.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateJwtToken(UserEntity user, IList<string> roles);
    }
}
