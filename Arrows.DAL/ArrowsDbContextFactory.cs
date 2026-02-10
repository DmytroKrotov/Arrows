using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL
{
    public class ArrowsDbContextFactory : IDesignTimeDbContextFactory<ArrowsDbContext>
    {
        public ArrowsDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<ArrowsDbContext>();

            
            const string connectionString =
                "Server=DESKTOP-GJDJ52U\\SQLEXPRESS;Database=ArrowsMessengerDev;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

            builder.UseSqlServer(connectionString);

            return new ArrowsDbContext(builder.Options);
        }
    }
}
