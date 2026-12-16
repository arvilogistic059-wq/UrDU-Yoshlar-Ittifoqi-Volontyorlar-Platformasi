using System;
using System.Text;
using QRCoder;

namespace UrduYoshlarServer
{
    public static class VerificationQr
    {
        public static System.Collections.Generic.List<System.Collections.BitArray> Matrix(string url)
        {
            using (var generator = new QRCodeGenerator())
            using (var data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.M))
            {
                var copy = new System.Collections.Generic.List<System.Collections.BitArray>();
                foreach (var row in data.ModuleMatrix) copy.Add(new System.Collections.BitArray(row));
                return copy;
            }
        }
        public static string Svg(string url)
        {
            var matrix = Matrix(url);
            var svg = new StringBuilder();
            svg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 ").Append(matrix.Count).Append(" ").Append(matrix.Count).Append("\" shape-rendering=\"crispEdges\"><rect width=\"100%\" height=\"100%\" fill=\"white\"/><path fill=\"#071324\" d=\"");
            for (int y = 0; y < matrix.Count; y++)
                for (int x = 0; x < matrix.Count; x++)
                    if (matrix[y][x]) svg.Append("M").Append(x).Append(" ").Append(y).Append("h1v1h-1z");
            return svg.Append("\"/></svg>").ToString();
        }
    }
}
