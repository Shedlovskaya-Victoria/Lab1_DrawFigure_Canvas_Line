using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_DrawFigure_Canvas_Line.Figure
{
    public class Triangle
    {
        private PointFigure a;
        private PointFigure b;
        private PointFigure c;

        public Triangle(PointFigure a, PointFigure b, PointFigure c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public PointFigure getA()
        {
            return a;
        }

        public PointFigure getB()
        {
            return b;
        }

        public PointFigure getC()
        {
            return c;
        }

        public void editX(int X)
        {
            a.editX(X);
            b.editX(X);
            c.editX(X);
        }

        public void editY(int Y)
        {
            a.editY(Y);
            b.editY(Y);
            c.editY(Y);
        }
    }
}
