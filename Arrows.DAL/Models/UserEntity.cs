using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Models
{
    public class UserEntity:IdentityUser
    {

        public ICollection<MemberEntity> MemberEntities { get; set; }
        public ICollection<MessageEntity> MessageEntities { get; set; }
    }
}
