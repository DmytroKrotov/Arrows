using Arrows.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        public Task<MemberEntity> GetById(string id);
        public Task<MemberEntity> GetByName(string name);
        public Task<List<MemberEntity>> GetAll();
        public Task<MemberEntity> Create(MemberEntity member);
        public Task<MemberEntity> Update(MemberEntity member);
        public Task Delete(string id);
    }
}
