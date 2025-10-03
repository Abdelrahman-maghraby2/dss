using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    public class Instractor
    {
        public int InstractorId { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
      
        public int DepartmentId { get; set; }
    }
}
