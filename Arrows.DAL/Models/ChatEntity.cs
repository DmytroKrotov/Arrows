using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Models
{
    public class ChatEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public bool IsGroup { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<MemberEntity> MemberEntities { get; set; }
        public ICollection<MessageEntity> MessageEntities { get; set; }

    }
}
