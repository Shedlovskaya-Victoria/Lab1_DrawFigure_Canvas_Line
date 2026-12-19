using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_DrawFigure_Canvas_Line.Figure
{
    public class RectangleFigure
    {
        private PointFigure a;
        private PointFigure b;
        private PointFigure c;
        private PointFigure d;

        public RectangleFigure(PointFigure a, PointFigure b, PointFigure c, PointFigure d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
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

        public PointFigure getD()
        {
            return d;
        }

        public void editX(int x)
        {
            a.editX(x);
            b.editX(x);
            c.editX(x);
            d.editX(x);
        }

        public void editY(int y)
        {
            a.editY(y);
            b.editY(y);
            c.editY(y);
            d.editY(y);
        }
    }
}
