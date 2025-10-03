using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Configurations
{
    internal class StudentCourse : IEntityTypeConfiguration<Test.Models.std_crs>
    {
        public void Configure(EntityTypeBuilder<Models.std_crs> builder)
        {
            builder.HasKey(sc => new { sc.StudentId, sc.CourseId });
        }
    }
}
