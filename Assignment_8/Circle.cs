using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_8
{
    internal class Circle : ICircle
    {
        private double _radius;
        private double _area;
        public double Radius {
            set {
                if (value > 0)
                { _radius = value; }
                else { _radius = 0; }
           }

            get {  return _radius; }
        }

        public double Area {
            get { return Math.PI * _radius * _radius; }

        }

        void IShape.DisplayShapeInfo()
        {
            Console.WriteLine($"the aera of the circle is {Area}");
        }
    }
}
