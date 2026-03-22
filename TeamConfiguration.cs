using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFrameworkCore.Data.Configuration
{
    internal class TeamConfiguration : IEntityTypeConfiguration<Team>

    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.HasData(
                   new Team
                   {
                       Id = 1,
                       Name = "RealMadrid",
                       CreatedDate = new DateTime(2024, 1, 1),
                   },
                   new Team
                   {
                       Id = 2,
                       Name = "ManchesterCity",
                       CreatedDate = new DateTime(2024, 2, 2)
                   },
                   new Team
                   {
                       Id = 3,
                       Name = "Barcelona",
                       CreatedDate = new DateTime(2024, 3, 3),
                   }



               );
        }
    }
}
