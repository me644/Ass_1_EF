using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ass_1_EF.DATA.Models
{
    internal class Instrcutor
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public double Salary {  get; set; }



        [NotMapped]
        public double Bouns
        {
            get { return Salary * 0.1; }///  make as dervied!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        }





        public string Adress {  get; set; }

        public int HourRate {  get; set; }


        public int Dept_ID {  get; set; }

        
    }
}
