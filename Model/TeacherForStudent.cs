using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TeacherForStudent:BaseEntity
    {
        private Teacher tech;
        private Student stud;
        public Teacher Tech { get => tech; set => tech = value; }
        public Student Stud { get => stud; set => stud = value; }
    }
}
