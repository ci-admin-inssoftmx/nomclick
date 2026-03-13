using System;
using System.Configuration;
using System.IO;
using System.Linq;
using Draw = System.Drawing;
using System.Drawing.Imaging;
using System.ComponentModel;
using System.Web;

namespace com.inssoftmx.Utils
{
    public class UtReduceImagen
    {
        public UtReduceImagen()
        {
                
        }
        //
        // Resumen:
        //     Obtiene el objeto Server, que es una instancia de la clase System.Web.HttpServerUtility.
        //
        // Devuelve:
        //     Objeto Server actual asociado a la página.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HttpServerUtility Server { get; }

        public Byte[] ReduceImagen(string ruta)
        {
            //Servidor mapPath ...
            string rutaVirtual = ConfigurationManager.AppSettings["RutaVirtual"].ToString();

            //Imagen origen
            byte[] bArr = null;

            //Draw.Image ImgP = Draw.Image.FromFile(Server.MapPath(ruta));
            ////Obtiene la cadena en bits
            //bArr = imgToByteArray(ImgP);
            //ImgP.Dispose();
            //File.Delete(Server.MapPath(ruta));

            #region reimagen
            string ext = GetMimeType(new FileInfo(ruta).Extension);
            if (ext == "image/gif")
            {
                Draw.Image ImgP = Draw.Image.FromFile(Server.MapPath(ruta));
                //Obtiene la cadena en bits
                bArr = imgToByteArray(ImgP);
                ImgP.Dispose();
                File.Delete(Server.MapPath(ruta));

            }
            else
            {

                //Servidor mapPath ...
                Draw.Image img2 = Draw.Image.FromFile(Server.MapPath(ruta));

                //Crear bitMap
                decimal Height = img2.Height;
                decimal Width = img2.Width;

                if (Height < 300 || Width < 300)
                {

                    bArr = imgToByteArray(img2);

                    img2.Dispose();
                    File.Delete(Server.MapPath(ruta));

                }
                else {
                    decimal porcentaje = 0;

                    if (Width == Height)
                    {
                        porcentaje = Width / 300;
                    }
                    else
                    {
                        if (Height < Width)
                        {
                            porcentaje = Width / 300;
                        }
                        else
                        {
                            porcentaje = Height / 300;
                        }
                    }

                    if (porcentaje > 1 && porcentaje < 10)
                    {
                        porcentaje = porcentaje / 10;
                    }
                    else if (porcentaje > 10 && porcentaje < 100)
                    {
                        porcentaje = porcentaje / 100;
                    }
                    else if (porcentaje > 100 && porcentaje < 1000)
                    {
                        porcentaje = porcentaje / 1000;
                    }

                    Height = Height * porcentaje;
                    Width = Width * porcentaje;

                    Height = Math.Round(Height, 0);
                    Width = Math.Round(Width, 0);

                    int AnchoNuevo = int.Parse(Height.ToString());
                    int AltoNuevo = int.Parse(Width.ToString());

                    Draw.Bitmap bit = new Draw.Bitmap(AltoNuevo, AnchoNuevo);

                    //Dibujar la imagen
                    Draw.Graphics myGraphics = Draw.Graphics.FromImage(bit);
                    myGraphics.DrawImage(img2, 0, 0, AltoNuevo, AnchoNuevo);
                    //Guarda la imagen

                    //Servidor mapPath ...
                    bit.Save(Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd.jpg"), System.Drawing.Imaging.ImageFormat.Png);
                    img2.Dispose();

                    //Servidor  mapPath ...
                    System.IO.FileInfo info = new System.IO.FileInfo(Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd.jpg"));
                    var tamano = info.Length;

                    if (tamano > 40960)
                    {
                        //Servidor  mapPath ...
                        ComprimirImagen(Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd.jpg"), Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd2.jpg"), 60);
                    }
                    else
                    {
                        //Servidor  mapPath ...
                        bit.Save(Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd2.jpg"));
                    }

                    //Servidor  mapPath ...
                    Draw.Image ImgP = Draw.Image.FromFile(Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd2.jpg"));

                    //Obtiene la cadena en bits
                    bArr = imgToByteArray(ImgP);

                    ImgP.Dispose();

                    ////Servidor path . . .
                    File.Delete(Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd.png"));
                    File.Delete(Server.MapPath(ruta));
                    File.Delete(Server.MapPath(rutaVirtual + "/AppTema/ImgTemp/ImgProd2.png"));
                }
            }

            #endregion

            return bArr;
        }

        public byte[] ReduceImagen(byte[] OptionOne, int largo, int ancho)
        {
            //Imagen origen
            byte[] bArr = null;
            Draw.Image img2 = Bytes_A_Imagen(OptionOne);
            double Height = img2.Height;
            double Width = img2.Width;

            double heightRound = 0;
            double widhtRound = 0;

            int valorMenor = 0;
            //string rutaVirtual = ""; ///Imagenes/Imagencambio.png
            string rutaVirtual = ConfigurationManager.AppSettings.Get("RutaVirtual").ToString(); ///Imagenes/Imagencambio.png

            //Obtener menor valor de largo o ancho
            if (largo > ancho)
            {
                valorMenor = largo;
            }
            else { valorMenor = ancho; }


            //Valido el rango

            if (valorMenor > 0 && valorMenor <= 480)
            {
                double valork = Convert.ToDouble(ConfigurationManager.AppSettings.Get("valueBajo"));
                //Genera proceso para baja
                heightRound = Math.Round(Height * valork);
                widhtRound = Math.Round(Width * valork);
            }
            else if (valorMenor >= 481 && valorMenor <= 780)
            {
                double valork = Convert.ToDouble(ConfigurationManager.AppSettings.Get("valueMedio"));
                //Genera proceso para media
                heightRound = Math.Round(Height * valork);
                widhtRound = Math.Round(Width * valork);
            }
            else if (valorMenor >= 781 && valorMenor <= 1080)
            {
                double valork = Convert.ToDouble(ConfigurationManager.AppSettings.Get("ValueAlto"));
                //Genera proceso para alta
                heightRound = Math.Round(Height * valork);
                widhtRound = Math.Round(Width * valork);
            }
            else if (valorMenor >= 1081)
            {

                //Genera proceso para extra alta
                heightRound = Height;
                widhtRound = Width;
            }


            int AnchoNuevo = int.Parse(heightRound.ToString());
            int AltoNuevo = int.Parse(widhtRound.ToString());

            Draw.Bitmap bit = new Draw.Bitmap(AltoNuevo, AnchoNuevo);


            //Dibujar la imagen
            Draw.Graphics myGraphics = Draw.Graphics.FromImage(bit);
            myGraphics.DrawImage(img2, 0, 0, AltoNuevo, AnchoNuevo);
            //Guarda la imagen


            //Servidor mapPath ...
            bit.Save(System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Fisico/Imagenes/ImgProd.png"), System.Drawing.Imaging.ImageFormat.Png);
            img2.Dispose();

            //Servidor  mapPath ...
            System.IO.FileInfo info = new System.IO.FileInfo(System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Fisico/Imagenes/ImgProd.png"));
            var tamano = info.Length;

            if (tamano > 40960)
            {
                //Servidor  mapPath ...
                ComprimirImagen(System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Fisico/Imagenes/ImgProd.png"), System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Imagenes/ImgProd2.png"), 40);
            }
            else
            {
                //Servidor  mapPath ...
                bit.Save(System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Fisico/Imagenes/ImgProd2.png"));
            }

            //Servidor  mapPath ...
            Draw.Image ImgP = Draw.Image.FromFile(System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Fisico/Imagenes/ImgProd2.png"));


            //Obtiene la cadena en bits
            bArr = imgToByteArray(ImgP);

            ImgP.Dispose();

            ////Servidor path . . .
            File.Delete(System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Fisico/Imagenes/ImgProd.png"));
            //File.Delete(System.Web.HttpContext.Current.Server.MapPath(ruta));
            File.Delete(System.Web.HttpContext.Current.Server.MapPath(rutaVirtual + "/Fisico/Imagenes/ImgProd2.png"));



            return bArr;
        }

        static void ComprimirImagen(string inputFile, string ouputfile, long compression)
        {

            Draw.Image image = Draw.Image.FromFile(inputFile);
            EncoderParameters eps = new EncoderParameters(1);

            eps.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, compression);
            string mimetype = GetMimeType(new System.IO.FileInfo(inputFile).Extension);
            ImageCodecInfo ici = GetEncoderInfo(mimetype);

            image.Save(ouputfile, ici, eps);
            image.Dispose();

        }

        //---------------------------------------------------------------
        //---------------------------------------------------------------

        public byte[] imgToByteArray(Draw.Image img)
        {
            using (MemoryStream mStream = new MemoryStream())
            {
                img.Save(mStream, img.RawFormat);
                return mStream.ToArray();
            }
        }
        static ImageCodecInfo GetEncoderInfo(string mimeType)
        {

            ImageCodecInfo[] encoders;
            encoders = ImageCodecInfo.GetImageEncoders();

            ImageCodecInfo encoder = (from enc in encoders
                                      where enc.MimeType == mimeType
                                      select enc).First();
            return encoder;

        }
        public Draw.Image Bytes_A_Imagen(Byte[] ImgBytes)

        {

            Draw.Bitmap imagen = null;

            Byte[] bytes = (Byte[])(ImgBytes);

            MemoryStream ms = new MemoryStream(bytes);

            imagen = new Draw.Bitmap(ms);

            return imagen;

        }
        static string GetMimeType(string ext)
        {
            //    CodecName FilenameExtension FormatDescription MimeType 
            //    .BMP;*.DIB;*.RLE BMP ==> image/bmp 
            //    .JPG;*.JPEG;*.JPE;*.JFIF JPEG ==> image/jpeg 
            //    *.GIF GIF ==> image/gif 
            //    *.TIF;*.TIFF TIFF ==> image/tiff 
            //    *.PNG PNG ==> image/png 
            switch (ext.ToLower())
            {
                case ".bmp":
                case ".dib":
                case ".rle":
                    return "image/bmp";

                case ".jpg":
                case ".jpeg":
                case ".jpe":
                case ".fif":
                    return "image/jpeg";

                case ".gif":
                    return "image/gif";

                case ".tif":
                case ".tiff":
                    return "image/tiff";

                case "png":
                    return "image/png";

                default:
                    return "image/jpeg";
            }
        }
    }
}
