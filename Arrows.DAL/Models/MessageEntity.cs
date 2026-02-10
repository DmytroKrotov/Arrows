using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Models
{
    public class MessageEntity
    {
        public Guid Id { get; set; }
        public Guid ChatEntityId { get; set; }
        public ChatEntity ChatEntity { get; set; }
        public Guid UserEntityId { get; set; }
        public UserEntity UserEntity { get; set; }
        public string Content { get; set; }
        public DateTime SendAt { get; set; }

    }
}
