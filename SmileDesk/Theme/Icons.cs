using System.Drawing;
using System.Drawing.Drawing2D;

namespace SmileDesk
{
    public enum IconName
    {
        LayoutGrid,
        Users,
        Calendar,
        CreditCard,
        Tag,
        User,
        Search,
        UserPlus
    }

    // Lucide icons are lines on a 24 x 24 grid with a 2 px round stroke; we draw the
    // same shapes with GDI+ and scale the grid, so any size and colour stays sharp
    public static class Icons
    {
        public static void Draw(Graphics graphics, IconName name, Rectangle bounds, Color color, float strokeWidth)
        {
            GraphicsState state = graphics.Save();
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TranslateTransform(bounds.X, bounds.Y);
            graphics.ScaleTransform(bounds.Width / 24f, bounds.Height / 24f);

            using (Pen pen = new Pen(color, strokeWidth))
            using (GraphicsPath path = new GraphicsPath())
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                if (name == IconName.LayoutGrid)
                {
                    Theme.AddRoundedRectangle(path, new RectangleF(3, 3, 7, 7), 1);
                    Theme.AddRoundedRectangle(path, new RectangleF(14, 3, 7, 7), 1);
                    Theme.AddRoundedRectangle(path, new RectangleF(14, 14, 7, 7), 1);
                    Theme.AddRoundedRectangle(path, new RectangleF(3, 14, 7, 7), 1);
                }
                else if (name == IconName.Users)
                {
                    path.AddEllipse(5, 3, 8, 8);
                    AddShoulders(path, 2, 16);
                    // the second person, half hidden behind the first
                    path.StartFigure();
                    path.AddArc(14, 15, 8, 8, 284.5f, 75.5f);
                    path.AddLine(22, 19, 22, 21);
                    path.StartFigure();
                    path.AddArc(11, 3, 8, 8, 284.5f, 151f);
                }
                else if (name == IconName.User)
                {
                    path.AddEllipse(8, 3, 8, 8);
                    AddShoulders(path, 5, 19);
                }
                else if (name == IconName.UserPlus)
                {
                    path.AddEllipse(5, 3, 8, 8);
                    AddShoulders(path, 2, 16);
                    AddLine(path, 19, 8, 19, 14);
                    AddLine(path, 22, 11, 16, 11);
                }
                else if (name == IconName.Calendar)
                {
                    AddLine(path, 8, 2, 8, 6);
                    AddLine(path, 16, 2, 16, 6);
                    Theme.AddRoundedRectangle(path, new RectangleF(3, 4, 18, 18), 2);
                    AddLine(path, 3, 10, 21, 10);
                }
                else if (name == IconName.CreditCard)
                {
                    Theme.AddRoundedRectangle(path, new RectangleF(2, 5, 20, 14), 2);
                    AddLine(path, 2, 10, 22, 10);
                }
                else if (name == IconName.Tag)
                {
                    path.AddLine(12.59f, 2.59f, 11.17f, 2f);
                    path.AddLine(11.17f, 2f, 4f, 2f);
                    path.AddArc(2, 2, 4, 4, 270, -90);
                    path.AddLine(2f, 4f, 2f, 11.17f);
                    path.AddLine(2f, 11.17f, 2.59f, 12.59f);
                    path.AddLine(2.59f, 12.59f, 11.29f, 21.29f);
                    path.AddArc(10.57f, 17.14f, 4.85f, 4.85f, 135, -90);
                    path.AddLine(14.71f, 21.29f, 21.29f, 14.71f);
                    path.AddArc(17.14f, 10.57f, 4.85f, 4.85f, 45, -90);
                    path.CloseFigure();
                    path.AddEllipse(7, 7, 1, 1);
                }
                else if (name == IconName.Search)
                {
                    path.AddEllipse(3, 3, 16, 16);
                    AddLine(path, 21, 21, 16.65f, 16.65f);
                }

                graphics.DrawPath(pen, path);
            }

            graphics.Restore(state);
        }

        // a ready-made image, for controls that take an Image (PictureBox, a text box icon)
        public static Bitmap ToBitmap(IconName name, int size, Color color)
        {
            Bitmap bitmap = new Bitmap(size, size);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                Draw(graphics, name, new Rectangle(0, 0, size, size), color, 2f);
            }
            return bitmap;
        }

        // head-and-shoulders outline shared by the person icons: two 4 px corners, 15 to 21 high
        private static void AddShoulders(GraphicsPath path, float left, float right)
        {
            path.StartFigure();
            path.AddLine(left, 21, left, 19);
            path.AddArc(left, 15, 8, 8, 180, 90);
            path.AddArc(right - 8, 15, 8, 8, 270, 90);
            path.AddLine(right, 19, right, 21);
        }

        private static void AddLine(GraphicsPath path, float x1, float y1, float x2, float y2)
        {
            path.StartFigure();
            path.AddLine(x1, y1, x2, y2);
        }
    }
}
