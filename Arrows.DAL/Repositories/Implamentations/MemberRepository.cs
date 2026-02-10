using Arrows.DAL.Models;
using Arrows.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Repositories.Implamentations
{
    public class MemberRepository : IMemberRepository
    {
        public Task<MemberEntity> Create(MemberEntity member)
        {
            throw new NotImplementedException();
        }

        public Task Delete(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<MemberEntity>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<MemberEntity> GetById(string id)
        {
            throw new NotImplementedException();
        }

        public Task<MemberEntity> GetByName(string name)
        {
            throw new NotImplementedException();
        }

        public Task<MemberEntity> Update(MemberEntity member)
        {
            throw new NotImplementedException();
        }
    }
}
