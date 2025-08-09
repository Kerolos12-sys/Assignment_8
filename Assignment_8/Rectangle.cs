using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_8
{
    internal class Rectangle : IRectangle
    {

        private double _width;
        private double _height;
        public double Width
        {
            set
            {
                if (value > 0)
                { _width = value; }
                else { _width = 0; }
            }

            get { return _width; }
        }

        public double Height
        {
            set
            {
                if (value > 0)
                { _height = value; }
                else { _height = 0; }
            }

            get { return _height; }
        }

        public double Area {
        get {return _height*_width;}
        
        }




        void IShape.DisplayShapeInfo()
        {
            Console.WriteLine($"the aera of the rectangle is {Area}");
        }



    }
}
