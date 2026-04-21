using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class bear : Animal {
        public bear(string name, int age) : base(name, "Bear", age) { }
        public void eat() {
                Console.WriteLine("The bear is eating.");
        }
    }
}
