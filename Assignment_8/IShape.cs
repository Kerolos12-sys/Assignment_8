using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_8
{
    internal interface IShape
    {
        double Area { get; }  
        void DisplayShapeInfo();
    }
}