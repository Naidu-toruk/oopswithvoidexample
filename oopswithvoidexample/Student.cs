using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopswithvoidexample
{
    internal class Student
    {
        int stno;//instance variables or  class variables
        string stname;
        public void SetValues()
        {
            stno = 101;
            stname = "user1";
        }
        public void DisplayValues()
        {
            Console.WriteLine("student numis" + stno);
            Console.WriteLine("student name is" + stname);
        }
    }
}
