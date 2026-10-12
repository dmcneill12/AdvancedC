using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractShapeLab
{
    public abstract class Shape
    {
        //Concrete property
        public string Color { get; set; }
    

    //Constructor assignes color
    public Shape(string color)
        {
            Color = color;
        }
    }
}
