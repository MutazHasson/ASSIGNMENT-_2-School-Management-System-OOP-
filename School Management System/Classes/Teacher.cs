using School_Management_System.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System.Classes
{
    // Teacher class inherits from parent or BaseClass and adds its own characteristics and behaivors, Stdnt does the same 
    public class Teacher: AUserBase
    {
        public int SubjectsAssigned { get; set; }
        public decimal Salary { get; set; }
        public int ExtraClassesTaken { get; set; }

        // Constructor to initialize teacher class and give ability to create objects for teachers using base Class AUserbase
        public Teacher(int id, string name, int age, int subjectsAssigned, decimal salary, int extraClassesTaken) : base(id, name, age)
        {
            SubjectsAssigned = subjectsAssigned;
            Salary = salary;
            ExtraClassesTaken = extraClassesTaken;
        }

        // Calsculate total salary including extra classe
        public decimal CalculateSalary() { 
            decimal totalSalary;
            totalSalary = Salary + (ExtraClassesTaken * 150); // Assuming each extra class pays 150
            return totalSalary;
        }

        // Calculate total salary with bonus using overload concept
        public decimal CalculateSalary(decimal bonus)
        {
           return CalculateSalary() + bonus;
        }

        // Override DisplayInfo method to include teacher-specific details
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nSubjects Assigned: {SubjectsAssigned}\nSalary: {Salary:C}\nExtra Classes Taken: {ExtraClassesTaken}" +
                $"\n\nTotal Salary: {CalculateSalary():C}";
        }
    }
}
