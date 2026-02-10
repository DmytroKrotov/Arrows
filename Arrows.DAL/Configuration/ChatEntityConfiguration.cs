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
    public class ChatEntityConfiguration : IEntityTypeConfiguration<ChatEntity>
    {
        public void Configure(EntityTypeBuilder<ChatEntity> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c=>c.IsGroup).IsRequired();
            builder.Property(c=>c.Name).HasMaxLength(256);
            builder.Property(c=>c.CreatedAt).IsRequired();

            builder.HasMany(c => c.MemberEntities)
                   .WithOne(m => m.ChatEntity)
                   .HasForeignKey(m => m.ChatEntityId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.MessageEntities)
                   .WithOne(m => m.ChatEntity)
                   .HasForeignKey(m => m.ChatEntityId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
