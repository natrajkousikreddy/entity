using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFrameworkCore.Data.Configuration
{
    internal class LeagueConfiguration : IEntityTypeConfiguration<League>
    {
        public void Configure(EntityTypeBuilder<League> builder)
        {
            builder.HasData(
                   new League
                   {
                       Id = 1,
                       Name = "La Liga",
                       
                   },
                   new League
                   { 
                       Id = 2,
                       Name = "Premier League",
                      
                   },
                   new League
                   {
                       Id = 3,
                       Name = "BundesLiga",
                       
                   }



               );
        }
    }
}
