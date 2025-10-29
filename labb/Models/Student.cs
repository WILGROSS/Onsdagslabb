using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb.Models
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string School { get; set; }
        public bool IsActive { get; set; }

        public void SetName(string name)
        {
            Name = name;
        }

        public void SetAge(int age)
        {
            Age = age;
        }

        public void SetSchool(string school)
        {
            School = school;
        }

        public void SetActive(bool active) {
            IsActive = active;
        }
    }
}
