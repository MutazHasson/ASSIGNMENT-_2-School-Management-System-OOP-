
using static System.Console;
using School_Management_System.Abstractions;
using School_Management_System.Classes;


WriteLine("School Management System - User Info Display\n");


AUserBase user1 = new Student(14, "Alice Johnson", 16, 6, 1500.00m, 2);
AUserBase user2 = new Teacher(45, "Mr. Robert Smith", 40, 4, 3000.00m, 5);
WriteLine(user1.DisplayInfo());
//WriteLine(user1.CaluclateFees); // This line would cause an error because AUserBase does not have CalculateFees method/ ?? CASTING COMES IN...
Student std1 = (Student)user1; // Casting to Student to access CalculateFees method
std1.CalculateFees();
WriteLine($"Total Fees with discount: {std1.CalculateFees(10):C}"); // In case there is Discount


WriteLine("\n*************SMS- User Info Display**************\n");
WriteLine(user2.DisplayInfo());
Teacher teacher = (Teacher)user2; // Casting to Teacher to access CalculateSalary method
teacher.CalculateSalary();
WriteLine($"Total Salary with bonus: {teacher.CalculateSalary(300):C}"); // In case there is Bonus




WriteLine("\n******************SMS- MUtAZ HASSAN *****************\n");