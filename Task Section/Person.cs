using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_in_OOP
{
    internal struct Person
    {
        public string Name;
        public int Age;



        #region Constructor
        public Person(string name, int age)
        {
            if (Name is not null)
            {
                Name = name;
            }

            Age = age;

        }

        #endregion

        #region Methods

        public override string ToString()
        {
            return $"Name is {Name} and age is {Age}";
        }

        #endregion
    }
}


