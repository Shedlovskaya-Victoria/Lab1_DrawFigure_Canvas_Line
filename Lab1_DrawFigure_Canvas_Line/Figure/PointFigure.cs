using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_DrawFigure_Canvas_Line.Figure
{
    public class PointFigure
    {
        private int X;
        private int Y;

        public PointFigure(int x , int y)
        {
            this.X = x;
            this.Y = y;
        }
        public int getX()
        {
            return X;
        }
        public int getY()
        {
            return Y;
        }
        
        public void editX(int x)
        {
            X += x;
        }
        public void editY(int y)
        {
            Y += y;
        }
    }
}
