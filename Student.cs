using System;
using System.Collections.Generic;
using System.Text;

namespace BTStudent_Buoi2
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        // 
        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"ID: {Id}_Ten: {Name}_Tuoi: {Age}";
        }
    }
}
