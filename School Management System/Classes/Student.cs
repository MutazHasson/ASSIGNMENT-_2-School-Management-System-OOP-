using School_Management_System.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System.Classes
{
    // Student class inherits from AUserBase
    public class Student: AUserBase
    {
       public int RegisteredSubjects { get; set; }
        public decimal SchoolFees { get; set; }
        public int ExtraSubjRegistered { get; set; }
        


        // Constructor To initialize student class AND helps later to create an objects for students VIA parent Class AUserBase
        public Student(int id, string name, int age, int regSubject, decimal schoolFees, int extRegSubj): base(id, name, age)
        {
   
            RegisteredSubjects = regSubject;
            SchoolFees = schoolFees;
            ExtraSubjRegistered = extRegSubj;
           
        }

        // Calaculate fee without extra subjects
        public decimal CalculateFees()
        {
            decimal fees;
            fees = SchoolFees + (ExtraSubjRegistered * 200); // Assuming each extra subject costs 200
            return fees;

        }


        // Calculate fee with discount using over load concept
       
        public decimal CalculateFees(int discount)
        {
            if (discount < 0 || discount > 30)
            {
                throw new ArgumentOutOfRangeException(nameof(discount), "Discount must be between 0 and 30.");
            }
            else
            {
                decimal totalFees = CalculateFees();
                decimal discountAmount = (totalFees * discount) / 100;
                return totalFees - discountAmount;

            }
        }

        // Override DisplayInfo method to include student-specific details
        public override string DisplayInfo()
        {
            return base.DisplayInfo() + $"\nRegistered Subjects: {RegisteredSubjects}\nSchool Fees: {SchoolFees:C}\nExtra Subjects Registered: {ExtraSubjRegistered}" +
                $"\n\nTotal Fees with {ExtraSubjRegistered} subjects: {CalculateFees():C}";
                
        }



    }
}
