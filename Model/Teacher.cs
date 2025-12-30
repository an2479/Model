using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Teacher: Person
    {
        private bool isEducated;
        private DateTime startWorkingDate;

        public bool IsEducated { get => isEducated; set => isEducated = value; }
        public DateTime StartWorkingDate { get => startWorkingDate; set => startWorkingDate = value; }
    }
}
