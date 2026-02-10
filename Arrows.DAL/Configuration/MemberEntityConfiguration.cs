using Arrows.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrows.DAL.Configuration
{
    public class MemberEntityConfiguration : IEntityTypeConfiguration<MemberEntity>
    {
        public void Configure(EntityTypeBuilder<MemberEntity> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x=>x.JoinedAt).IsRequired();

            builder.HasOne(m => m.ChatEntity)
                   .WithMany(c => c.MemberEntities)
                   .HasForeignKey(m => m.ChatEntityId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
