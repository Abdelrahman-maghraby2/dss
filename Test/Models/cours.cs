using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    public class cours
    {
        [Key]
        public int CourseId { get; set; }
        public string CName { get; set; }
        public string? Descriptions { get; set; }

        public int TopicId { get; set; }
    }
}
