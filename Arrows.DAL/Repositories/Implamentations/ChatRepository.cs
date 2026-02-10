using Arrows.DAL.Models;
using Arrows.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Repositories.Implamentations
{
    public class ChatRepository : IChatRepository
    {
        public Task<ChatEntity> Create(ChatEntity member)
        {
            throw new NotImplementedException();
        }

        public Task Delete(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ChatEntity>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<ChatEntity> GetById(string id)
        {
            throw new NotImplementedException();
        }

        public Task<ChatEntity> GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public Task<ChatEntity> Update(ChatEntity member)
        {
            throw new NotImplementedException();
        }
    }
}
