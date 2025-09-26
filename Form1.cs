using SeidelTest.triangulator.models;
using SeidelTest.triangulator;
using System.Numerics;

namespace SeidelTest
{
    public partial class Form1 : Form
    {
        List<List<Vector2>> room = new List<List<Vector2>>() { new List<Vector2>()
                {
                    new Vector2(1, -1),
                    new Vector2(175, 143),
                    new Vector2(426, 75),
                    new Vector2(584, 204),
                    new Vector2(179, 307),
                    new Vector2(-17, 203),
                    new Vector2(18, 101)
                }, new List<Vector2>()
                {
                    new Vector2(0, -4),
                    new Vector2(82, 132),
                    new Vector2(36, 172),
                    new Vector2(-53, 101)
                }
            };

        public Form1()
        {
            InitializeComponent();
            var s1Orig = new Vector2(0, 0);
            var s2Orig = new Vector2(60, 80);
            for (int i = 0; i < room[0].Count; i++)
            {
                room[0][i] += s1Orig;
            }
            for (int i = 0; i < room[1].Count; i++)
            {
                room[1][i] += s2Orig;
            }
            Paint += new PaintEventHandler(Form1_Paint);
            Refresh();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            
            List<Triangle> tris = Triangulator.Triangulate(room);
            var points = CorrectPoints(room);
            using (Pen pen = new Pen(Color.Black, 2))
            {
                using (SolidBrush brush = new SolidBrush(Color.LightBlue))
                {
                    foreach (var tri in tris)
                    {
                        var p = points[tri.P];
                        var q = points[tri.Q];
                        var r = points[tri.R];

                        g.FillPolygon(brush, new PointF[] { p, q, r });

                        g.DrawLine(pen, p, q);
                        g.DrawLine(pen, q, r);
                        g.DrawLine(pen, r, p);
                    }
                }
            }
        }

        private List<PointF> CorrectPoints(List<List<Vector2>> points)
        {
            var result = new List<PointF>();
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            foreach (var point in points[0])
            {
                min.X = Math.Min(min.X, point.X);
                min.Y = Math.Min(min.Y, point.Y);
                max.X = Math.Max(max.X, point.X);
                max.Y = Math.Max(max.Y, point.Y);
            }

            var pWidth = max.X - min.X;
            var pHeight = max.Y - min.Y;
            var ratio = Math.Min(this.Width / pWidth, this.Height / pHeight) * 0.8;

            foreach (var ring in points)
            {
                for (var i = 0; i < ring.Count; i++)
                {
                    result.Add(new PointF(
                        (float)((ring[i].X - ((max.X - min.X) / 2)) * ratio) + Width / 2,
                        (float)((ring[i].Y - ((max.Y - min.Y) / 2)) * ratio) + Height / 2
                    ));
                }
            }

            return result;
        }
    }
}
