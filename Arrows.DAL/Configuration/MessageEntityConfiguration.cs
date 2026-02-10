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
    public class MessageEntityConfiguration : IEntityTypeConfiguration<MessageEntity>
    {
        public void Configure(EntityTypeBuilder<MessageEntity> builder)
        {
            builder.HasKey(m=>m.Id);
            builder.Property(m=>m.SendAt).IsRequired();
            builder.Property(m=>m.Content).IsRequired();

            builder.HasOne(m=>m.ChatEntity)
                .WithMany(c=>c.MessageEntities)
                .HasForeignKey(m=>m.ChatEntityId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
