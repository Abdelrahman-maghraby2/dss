using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    public  class InsCours
    {
        
        public int InstractorId { get; set; }
        public int CourseId { get; set; }

        public int Evaluate { get; set; }
    }
}
