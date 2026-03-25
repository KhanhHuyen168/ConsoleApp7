
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class person
    {
        string _gt;
        public person()
        {
            this._gt = "nam";
        }
        public virtual void Display()
        {
            Console.WriteLine("Gioi tinh: " + this._gt);
        }

    }
}
