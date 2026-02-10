using Arrows.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL
{
    public class ArrowsDbContext:IdentityDbContext<UserEntity>
    {
        public ArrowsDbContext(DbContextOptions<ArrowsDbContext> options):base(options)
        {
            
        }
    }
}
