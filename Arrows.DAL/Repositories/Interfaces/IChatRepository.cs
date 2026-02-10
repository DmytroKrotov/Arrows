using Arrows.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Repositories.Interfaces
{
    public interface IChatRepository
    {
        public Task<ChatEntity> GetById(string id);
        public Task<ChatEntity> GetByName(string name);
        public Task<List<ChatEntity>> GetAll();
        public Task<ChatEntity> Create(ChatEntity member);
        public Task<ChatEntity> Update(ChatEntity member);
        public Task Delete(string id);
    }
}
