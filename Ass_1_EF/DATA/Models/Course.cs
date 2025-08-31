using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass_1_EF.DATA.Models
{
    internal class Course
    {

        public int Id { get; set; }

        public double Duration { get; set; }
          

        public string Name { get; set; }

        public string Description { get; set; }

        public int TOP_id {  get; set; }


    }
}
