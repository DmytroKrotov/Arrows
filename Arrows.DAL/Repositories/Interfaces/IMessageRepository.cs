using Arrows.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Repositories.Interfaces
{
    public interface IMessageRepository
    {
        public Task<MessageEntity> GetById(string id);
        public Task<MessageEntity> GetByName(string name);
        public Task<List<MessageEntity>> GetAll();
        public Task<MessageEntity> Create(MessageEntity member);
        public Task<MessageEntity> Update(MessageEntity member);
        public Task Delete(string id);
    }
}
