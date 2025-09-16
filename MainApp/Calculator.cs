using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainApp
{
    public class Calculator
    {
        private int _first;
        private int _second;

        public Calculator(int first, int second)
        {
            _first = first;
            _second = second;
        }

        public int Add()
        { 
            return _first + _second;
        }
    }
}
