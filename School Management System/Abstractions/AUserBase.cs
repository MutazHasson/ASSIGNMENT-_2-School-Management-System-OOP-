using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School_Management_System.Abstractions
{
    public abstract class AUserBase
    {
        // Create properties for user base class
        public int Id { get; set; }
        public string Name { get; set; }  
        public int Age { get; set; }

        // Constructor to initialize user base class
        public AUserBase(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;

        }

        // Create method for user base class To display user info
        public virtual string DisplayInfo()
        {
                        return $"Id: {Id}\nName: {Name},\nAge: {Age}";
        }


        
    }
}
