using labb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace labb.Services
{
    public class StudentCreator
    {
        public Student CreateStudent(string name, int age, string school, bool isActive)
        {
            Student student = new Student();
            student.SetName(name);
            student.SetAge(age);
            student.SetSchool(school);
            student.SetActive(isActive);
            return student;
        }

        public void UpdateStudent(Student student, string name, int age, string school, bool isActive)
        {
            student.SetName(name);
            student.SetAge(age);
            student.SetSchool(school);
            student.SetActive(isActive);
        }
    }
}
