using System;
using System.Collections.Generic;
using System.Text;
using tasksfolder.Models;

namespace tasksfolder.Data
{
    public class AppDbContext
    {
        public Student[] students;


        public AppDbContext()
        {
            students = new Student[5];

            students[0] = new Student(1, "Yusif", "Melikov", 19);
            students[1] = new Student(2, "Cavidan", "Seferov", 16);
            students[2] = new Student(3, "Murat", "Allahverdiyev", 23);
            students[3] = new Student(4, "Reyhan", "Melikova", 18);
        }

        public void GetAllDatas()
        {
            foreach (var item in students)
            {
                Console.WriteLine($"{item.name}, {item.sourname}, {item.age}, {item.age}");
            }

        }


        public void GetAllDatasByRange(int minAge, int maxAge)
        {
            foreach (var item in students)
            {
                if (item.age >= minAge && item.age <= maxAge)
                {
                    Console.WriteLine($"{item.name}, {item.sourname}, {item.age}");
                }
            }
        }

    }
}


