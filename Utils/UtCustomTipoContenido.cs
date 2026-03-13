using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Utils
{
    public static class UtCustomTipoContenido
    {
        public static string getMimeType(string extension)
        {
            if (extension == null)
                throw new ArgumentNullException("extension");

            if (extension.StartsWith("."))
                extension = extension.Substring(1);


            switch (extension.ToLower())
            {
                case "png": return "image/png";
                case "jpe": return "image/jpeg";
                case "jpeg": return "image/jpeg";
                case "jpg": return "image/jpeg";
                case "pdf": return "application/pdf";
                case "doc": return "application/msword";
                case "xls": return "application/vnd.ms-excel";
                default: return "application/octet-stream";
            }
        }
    }
}
