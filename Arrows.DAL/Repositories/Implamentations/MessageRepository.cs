using Arrows.DAL.Models;
using Arrows.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Repositories.Implamentations
{
    public class MessageRepository : IMessageRepository
    {
        public Task<MessageEntity> Create(MessageEntity member)
        {
            throw new NotImplementedException();
        }

        public Task Delete(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<MessageEntity>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<MessageEntity> GetById(string id)
        {
            throw new NotImplementedException();
        }

        public Task<MessageEntity> GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public Task<MessageEntity> Update(MessageEntity member)
        {
            throw new NotImplementedException();
        }
    }
}
