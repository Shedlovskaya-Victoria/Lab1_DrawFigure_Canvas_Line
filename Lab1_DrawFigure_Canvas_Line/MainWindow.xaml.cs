using Lab1_DrawFigure_Canvas_Line.Figure;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab1_DrawFigure_Canvas_Line
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public IEnumerable<string> TypeData { get; set; } = ["Случайный", "Свой"];
        public string SelectedTypeData { 
            get => selectedTypeData;
            set
            {
                selectedTypeData = value;
                if(value == "Случайный")
                {
                    side_a = 0;
                    side_b = 0;

                    Signal(nameof(side_a));
                    Signal(nameof(side_b));
                }
            }
        }
        public int side_a { 
            get => side_a1;
            set
            {
                side_a1 = value;
                if(SelectedTypeData != "Свой" & value > 0)
                {
                    SelectedTypeData = TypeData.Last();
                    Signal(nameof(SelectedTypeData));
                }
            }
        }
        public int side_b { 
            get => side_b1;
            set
            {
                side_b1 = value;
                if (SelectedTypeData != "Свой" & value > 0)
                {
                    SelectedTypeData = TypeData.Last();
                    Signal(nameof(SelectedTypeData));
                }
            }
        }
        public int Slider_x 
        { 
            get => slider_x;
            set
            {
                slider_x = value;
                if(tr != null)
                {
                    if (tr.getA().getX() + value >= 0 & tr.getB().getX() + value >= 0 & tr.getC().getX() + value >= 0 &
                        tr.getA().getX() + value <= (int)Scene.Width & tr.getB().getX() + value <= (int)Scene.Width & tr.getC().getX() + value <= (int)Scene.Width)
                    {
                        tr.editX(value);
                        Scene.Children.Clear();
                        DrawTriangle(tr);
                    }
                }
                if (rtg != null)
                {
                    if (rtg.getA().getX() + value >= 0 & rtg.getB().getX() + value <= (int)Scene.Width) 
                    {
                        rtg.editX(value);
                        Scene.Children.Clear();
                        DrawRectangle(rtg);
                    }  
                    

                }
            }
        }
        public int Slider_y { 
            get => slider_y;
            set
            {
                slider_y = value;
                if( tr != null)
                {
                    if (tr.getA().getY() + value >= 0 & tr.getC().getY() + value >= 0 & tr.getB().getY() + value >= 0 
                        & tr.getC().getY() + value <= (int)Scene.Height & tr.getB().getY() + value <= (int)Scene.Height & tr.getA().getY() + value <= (int)Scene.Height) 
                    {
                        tr.editY(value);
                        Scene.Children.Clear();
                        DrawTriangle(tr);
                    }
                }
                if (rtg != null)
                {
                    if (rtg.getA().getY() + value >= 0 & rtg.getC().getY() + value <= (int)Scene.Height)
                    {
                        rtg.editY(value);
                        Scene.Children.Clear();
                        DrawRectangle(rtg);
                    }
                }
            }
        }

        Random rnd; 
        Triangle tr;
        RectangleFigure rtg;
        private int side_a1 = 0;
        private int side_b1 = 0;
        private string selectedTypeData = "";
        private int slider_x = 0;
        private int slider_y = 0;
       

        public MainWindow()
        {
            InitializeComponent();
            SelectedTypeData = TypeData.First();
            rnd = new Random();
            DataContext = this;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void Signal([CallerMemberName]string prop = null)=>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        private void Button_Triangle(object sender, RoutedEventArgs e)
        {
            if (rtg != null)
            {
                rtg = null;
            }
            if (SelectedTypeData == "Случайный")  
            {
                PointFigure a = CreateRandomValue();
                PointFigure b = CreateRandomValue();
                PointFigure c = CreateRandomValue();
                tr = new Triangle(a, b, c);
                DrawTriangle(tr);
            }
            else
            {
                if(side_a != 0 & side_b != 0)
                {
                    PointFigure a = CreateRandomValue();
                    if (a.getX() + side_b > (int)Scene.Width | a.getY() + side_a > (int)Scene.Height )
                    {
                        while (a.getX() + side_b > (int)Scene.Width | a.getY() + side_a > (int)Scene.Height)
                        {
                            a = CreateRandomValue();
                        }
                    }
                    PointFigure b = new PointFigure(a.getX(), a.getY()+side_a);
                    PointFigure c = new PointFigure(a.getX()+side_b, b.getY());
                    tr = new Triangle(a, b, c); 
                    DrawTriangle(tr);
                }
                else
                {
                    MessageBox.Show($"Сторона не может быть равна 0 единиц! Сторона a = {side_a}; b = {side_b}!");
                }
            }


        }
        void DrawTriangle(Triangle tr)
        {
            DrawLine(tr.getA(), tr.getB());
            DrawLine(tr.getB(), tr.getC());
            DrawLine(tr.getC(), tr.getA());
        }

        PointFigure CreateRandomValue()
        {
            return new PointFigure(rnd.Next(0, (int)Scene.Width), rnd.Next(0, (int)Scene.Height));
        }
        private void Button_Rectangle(object sender, RoutedEventArgs e)
        {
            if (tr != null)
            {
                tr = null;
            }   
            if (SelectedTypeData == "Случайный")
            {

                PointFigure a = new PointFigure(rnd.Next(0, (int)Scene.Width-11), rnd.Next(0, (int)Scene.Height-11));
                PointFigure b = new PointFigure(rnd.Next(a.getX(), (int)Scene.Width), a.getY());
                if (b.getX() - a.getX() < 10)
                    b.editX(10-(b.getX() - a.getX()));

                PointFigure c = new PointFigure(a.getX(), rnd.Next(a.getY(), (int)Scene.Height));
                if(c.getY() - a.getY() < 10)
                    c.editY(10 - (c.getY() - a.getY()));

                PointFigure d = new PointFigure(b.getX(), c.getY());
                rtg = new RectangleFigure(a, b, c, d);
                DrawRectangle(rtg);
            }
            else
            {
                PointFigure a = CreateRandomValue();
                if (a.getX() + side_b > (int)Scene.Width | a.getY() + side_a > (int)Scene.Height)
                {
                    while (a.getX() + side_b > (int)Scene.Width | a.getY() + side_a > (int)Scene.Height)
                    {
                        a = CreateRandomValue();
                    }
                }
                PointFigure b = new PointFigure(a.getX() + side_b, a.getY());
                PointFigure c = new PointFigure(a.getX(), a.getY() + side_a);
                PointFigure d = new PointFigure(b.getX(), c.getY());
                rtg = new RectangleFigure(a, b, c, d);
                DrawRectangle(rtg);
            }

        }
        void DrawRectangle(RectangleFigure rtg)
        {
            DrawLine(rtg.getA(), rtg.getB());
            DrawLine(rtg.getB(), rtg.getD());
            DrawLine(rtg.getD(), rtg.getC());
            DrawLine(rtg.getC(), rtg.getA());
        }
        private void Button_Clean(object sender, RoutedEventArgs e)
        {
             Scene.Children.Clear();
        }

        public void DrawLine(PointFigure p1, PointFigure p2)
        {
            Line line = new Line();
            line.Stroke = Brushes.Purple;
            line.StrokeThickness = 3;

            line.X1 = p1.getX();
            line.Y1 = p1.getY();
            line.X2 = p2.getX();
            line.Y2 = p2.getY();

            Scene.Children.Add(line);
        }
    }
}