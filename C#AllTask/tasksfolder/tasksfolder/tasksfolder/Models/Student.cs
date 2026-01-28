using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace tasksfolder.Models
{
    public class Student
    {
        public int id;
        public string name;
        public string sourname;
        public int age;

        public Student(int id, string name, string sourname, int age)
        {
            this.id = id;
            this.name = name;
            this.sourname = sourname;
            this.age = age;
        }
    }
}
