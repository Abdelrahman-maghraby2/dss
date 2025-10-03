using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Configurations
{
    internal class InsCours : IEntityTypeConfiguration<Test.Models.InsCours>
    {
        public void Configure(EntityTypeBuilder<Models.InsCours> builder)
        {
            builder.HasKey(ic => new { ic.InstractorId, ic.CourseId });
        }
    }
}
