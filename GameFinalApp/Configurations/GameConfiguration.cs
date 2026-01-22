using GameFinalApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GameFinalApp.Configurations
{
    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Game> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
            builder.Property(x => x.CategoryId).IsRequired();
            builder.Property(x => x.Price).IsRequired();
            builder.Property(x => x.ImageUrl).IsRequired();


        }
    }
}
