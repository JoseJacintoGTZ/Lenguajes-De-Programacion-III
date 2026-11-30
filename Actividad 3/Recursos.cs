using System.Drawing;
using System.IO;

namespace Actividad_3_CRUD
{
    public static class Recursos
    {
        public static Icon IconoUMI
        {
            get { return new Icon(new MemoryStream(Properties.Resources.iconoUMI)); }
        }

        public static Bitmap RecortarTransparente(Bitmap origen)
        {
            int minX = origen.Width, minY = origen.Height, maxX = -1, maxY = -1;

            for (int y = 0; y < origen.Height; y++)
            {
                for (int x = 0; x < origen.Width; x++)
                {
                    if (origen.GetPixel(x, y).A > 10)
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX < 0) return origen;

            Rectangle area = Rectangle.FromLTRB(minX, minY, maxX + 1, maxY + 1);
            return origen.Clone(area, origen.PixelFormat);
        }
    }
}