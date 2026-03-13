using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web;

namespace ADHAdmin
{
    public partial class WfEscalaEstresPdf : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                GenerarPdf();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void GenerarPdf()
        {
            string Imagen = string.Empty;
            try
            {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                int IdEscalaEstres = Convert.ToInt32(Request.QueryString["IdEncuesta"]);

                EntEncuestaEscalaDeEstres EscalaEstres = new BusEscalaDeEstres().ObtenerEncuestaEscaladeEstresPorId(IdEscalaEstres);

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls12;
                HttpContext.Current.Response.ContentType = "application/pdf";
                HttpContext.Current.Response.AddHeader("content-disposition", "inline;filename=EscaladeEstres" + IdEscalaEstres + ".pdf");
                Document DocumentConsulta = new Document(PageSize.LETTER);
                DocumentConsulta.SetMargins(20, 20, 60, 15);

                HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                PdfWriter Writer = PdfWriter.GetInstance(DocumentConsulta, HttpContext.Current.Response.OutputStream);
                Writer.Open();


                DocumentConsulta.AddTitle("Resumen Escala de Estrés");
                DocumentConsulta.Open();
                PdfContentByte pcb = Writer.DirectContent;

                #region Estilos
                Color Gris = new Color(109, 109, 109);
                Color Negro = new Color(0, 0, 0);
                Color Blanco = new Color(255, 255, 255);
                Color Azul = new Color(3, 55, 80);

                Font NombreEmpleado = new Font(Font.HELVETICA, 9f, Font.NORMAL, Negro);
                Font FondoBlanco = new Font(Font.HELVETICA, 9f, Font.NORMAL, Color.GRAY);
                Font FondoBlancoLetra = new Font(Font.HELVETICA, 9f, Font.NORMAL, Color.BLACK);
                Font FondoBlancoRed = new Font(Font.HELVETICA, 9f, Font.NORMAL, Color.RED);
                Font EstiloInformacion = new Font(iTextSharp.text.Font.HELVETICA, 10, 0, Gris);
                Font EstiloInformacionlbl = new Font(iTextSharp.text.Font.HELVETICA, 10, 0, Negro);
                #endregion

                #region Encabezado
                iTextSharp.text.Image LogoFemsa = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/logoFemsa.png"));
                LogoFemsa.ScaleAbsoluteWidth(100); //ancho de la imagen
                LogoFemsa.ScaleAbsoluteHeight(50); //largo de la imagen
                LogoFemsa.SetAbsolutePosition(35, 720);
                DocumentConsulta.Add(LogoFemsa);

                iTextSharp.text.Image LineaChica = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_Vertical.png"));

                LineaChica.ScaleAbsoluteWidth(5); //ancho de la imagen
                LineaChica.ScaleAbsoluteHeight(60); //Altura de la imagen                                                                         
                LineaChica.SetAbsolutePosition(150, 720);
                DocumentConsulta.Add(LineaChica);
                
                Font Titulo = new Font(iTextSharp.text.Font.HELVETICA, 16);
                var lblTitulo = new Chunk("Encuesta para Determinar Grado y Sobrecarga de Estrés", Titulo);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblTitulo), 170, 740, 0);

                iTextSharp.text.Image LineaHeader = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_Header.png"));

                LineaHeader.ScaleAbsoluteWidth(585); //ancho de la imagen
                LineaHeader.ScaleAbsoluteHeight(9); //Altura de la imagen                                                                         
                LineaHeader.SetAbsolutePosition(15, 705);
                DocumentConsulta.Add(LineaHeader);
                #endregion

                #region Imagen colaborador
                string ImagenSocio = getUrlSocio();
                string RutaServidor = ConfigurationManager.AppSettings["RutaServidor"].ToString();
                Imagen = Server.MapPath("AppTema/imagenes/imgSocios/" + ImagenSocio);

                iTextSharp.text.Image imgSocio = iTextSharp.text.Image.GetInstance(Imagen);
                imgSocio.ScaleAbsoluteWidth(60);
                imgSocio.ScaleAbsoluteHeight(60);
                imgSocio.SetAbsolutePosition(25, 620);
                DocumentConsulta.Add(imgSocio);

                PdfContentByte CX = Writer.DirectContent;
                CX.Circle(55f, 650f, 40f);
                CX.SetColorStroke(Color.WHITE);
                CX.SetLineWidth(18);
                CX.Stroke();

                CX.Circle(55f, 650f, 30f);
                CX.SetColorStroke(Gris);
                CX.SetLineWidth(3f);
                CX.Stroke();

                Font EstiloNombreEmpleado = new Font(Font.HELVETICA, 12);
                var Nombres = new Chunk(Empleado.Nombres, EstiloNombreEmpleado);
                var Apellidos = new Chunk(Empleado.ApellidoPaterno + " " + Empleado.ApellidoMaterno, EstiloNombreEmpleado);
                var lblNoColaborador = new Chunk("No. de Colaborador:", EstiloInformacionlbl);
                var NoColaborador = new Chunk(Empleado.NoColaborador, EstiloInformacion);

                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Nombres), 100, 655, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Apellidos), 100, 635, 0);

                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblNoColaborador), 86, 615, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(NoColaborador), 180, 615, 0);
                #endregion

                #region Info Colaborador

                var lblUnidadOperativa = new Chunk("Unidad operativa:", EstiloInformacionlbl);
                var UnidadOperativa = new Chunk(EscalaEstres.Empleado.UnidadNegocio.DescCatUnidadNegocio, EstiloInformacion);
                var lblAreaOperativa = new Chunk("Área:", EstiloInformacionlbl);
                var AreaOperativa = new Chunk(EscalaEstres.Empleado.AreadeSalud.DescCatAreaSalud, EstiloInformacion);
                var lblFecha = new Chunk("Fecha:", EstiloInformacionlbl);
                var Fecha = new Chunk(EscalaEstres.FechaAplicacion, EstiloInformacion);
                var lblNombreMedico = new Chunk("Nombre del médico:", EstiloInformacionlbl);
                var NombreMedico = new Chunk(EscalaEstres.Medico.NombreCompleto, EstiloInformacion);
                var lblCedulaProfesional = new Chunk("Cédula profesional:", EstiloInformacionlbl);
                var CedulaProfesional = new Chunk(EscalaEstres.Medico.CedulaProfesional, EstiloInformacion);


                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblUnidadOperativa), 241, 688, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(UnidadOperativa), 330, 688, 0);

                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblAreaOperativa), 295, 668, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(AreaOperativa), 330, 668, 0);

                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblFecha), 290, 648, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Fecha), 330, 648, 0);

                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblNombreMedico), 230, 628, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(NombreMedico), 330, 628, 0);

                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblCedulaProfesional), 234, 608, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(CedulaProfesional), 330, 608, 0);
                #endregion

                #region Puntuación
                Font EstiloResultado = new Font(iTextSharp.text.Font.HELVETICA, 14);
                var lblResultado = new Chunk("Resultado", EstiloResultado);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblResultado), 515, 690, 0);

                if (EscalaEstres.Puntuacion < 10)
                {
                    Font EstiloPuntuacion = new Font(iTextSharp.text.Font.HELVETICA, 42);
                    var lblCalificacion = new Chunk(EscalaEstres.Puntuacion.ToString(), EstiloPuntuacion);
                    ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblCalificacion), 530, 650, 0);
                }
                else
                {
                    Font EstiloPuntuacion = new Font(iTextSharp.text.Font.HELVETICA, 42);
                    var lblCalificacion = new Chunk(EscalaEstres.Puntuacion.ToString(), EstiloPuntuacion);
                    ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblCalificacion), 522, 650, 0);
                }

                

                #region Tipo de Estres
                int TipoIMC = ObtenerPuntuacionEscala(Convert.ToInt32(EscalaEstres.Puntuacion));
                switch (TipoIMC)
                {
                    case 0:
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajoEstres.png"));
                        riesgoAlto.ScaleAbsoluteWidth(75); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(15); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(510, 620);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case 1:

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/moderadoEstres.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(75); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(15); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(510, 620);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case 2:
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/AltoEstres.png"));
                        ResigoBajo.ScaleAbsoluteWidth(75); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(15); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(510, 620);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion
                #endregion

                #region Linea roja
                iTextSharp.text.Image Linea1 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_.png"));
                Linea1.ScaleAbsoluteWidth(610); //ancho de la imagen
                Linea1.ScaleAbsoluteHeight(10); //largo de la imagen
                Linea1.SetAbsolutePosition(0, 590);
                DocumentConsulta.Add(Linea1);
                #endregion

                #region Datos del Pdf


                Font EstiloEncabezadoDoc = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Encabezado = new Chunk("Durante el último mes...", EstiloEncabezadoDoc);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Encabezado), 40, 570, 0);

                //Preguntas 
                List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new BusEscalaDeEstres().ObtenerPreguntasEscalaDeEstres();
                List<EntRespuestasEscalaDeEstres> LstRespuestas = new BusEscalaDeEstres().ObtenerRespuestasEncuestaEscaladeEstresPorId(IdEscalaEstres);


                #region Tabla
                PdfPTable tblRegsMedicosCont = new PdfPTable(1);
                tblRegsMedicosCont.TotalWidth = 210;
                tblRegsMedicosCont.DefaultCell.FixedHeight = 300;

                tblRegsMedicosCont.LockedWidth = true;

                #region Fila1
                //Font EstiloUno = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Uno = new Chunk("1.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Uno), 33, 540, 0);

                PdfPCell Fila1Col1 = new PdfPCell(new Phrase(LstPreguntas[0].DescCatPregunta, FondoBlancoLetra));
                Fila1Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila1Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col1.BackgroundColor = Blanco;
                Fila1Col1.BorderWidth = 0;
                Fila1Col1.BorderWidthBottom = 0;
                Fila1Col1.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila1Col1);



                PdfPCell Fila1Col1Res = new PdfPCell(new Phrase(LstRespuestas[0].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila1Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila1Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col1Res.BackgroundColor = Blanco;
                Fila1Col1Res.BorderWidth = 0;
                Fila1Col1Res.BorderWidthBottom = 0;
                Fila1Col1Res.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila1Col1Res);



                #endregion

                #region Fila2

                //Font EstiloDos = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Dos = new Chunk("2.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Dos), 33, 460, 0);
                PdfPCell Fila2Col1 = new PdfPCell(new Phrase(LstPreguntas[1].DescCatPregunta, FondoBlancoLetra));
                Fila2Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila2Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila2Col1.BackgroundColor = Blanco;
                Fila2Col1.BorderWidth = 0;
                Fila2Col1.BorderWidthBottom = 0;
                Fila2Col1.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila2Col1);



                PdfPCell Fila2Col1Res = new PdfPCell(new Phrase(LstRespuestas[1].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila2Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila2Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila2Col1Res.BackgroundColor = Blanco;
                Fila2Col1Res.BorderWidth = 0;
                Fila2Col1Res.BorderWidthBottom = 0;
                Fila2Col1Res.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila2Col1Res);


                #endregion

                #region Fila3
                //Font EstiloTres = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Tres = new Chunk("3.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Tres), 33, 380, 0);
                PdfPCell Fila3Col1 = new PdfPCell(new Phrase(LstPreguntas[2].DescCatPregunta, FondoBlancoLetra));
                Fila3Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila3Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila3Col1.BackgroundColor = Blanco;
                Fila3Col1.BorderWidth = 0;
                Fila3Col1.BorderWidthBottom = 0;
                Fila3Col1.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila3Col1);



                PdfPCell Fila3Col1Res = new PdfPCell(new Phrase(LstRespuestas[2].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila3Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila3Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila3Col1Res.BackgroundColor = Blanco;
                Fila3Col1Res.BorderWidth = 0;
                Fila3Col1Res.BorderWidthBottom = 0;
                Fila3Col1Res.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila3Col1Res);


                #endregion

                #region Fila4
                //Font EstiloCuatro = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Cuatro = new Chunk("4.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Cuatro), 33, 300, 0);
                PdfPCell Fila4Col1 = new PdfPCell(new Phrase(LstPreguntas[3].DescCatPregunta, FondoBlancoLetra));
                Fila4Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila4Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila4Col1.BackgroundColor = Blanco;
                Fila4Col1.BorderWidth = 0;
                Fila4Col1.BorderWidthBottom = 0;
                Fila4Col1.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila4Col1);



                PdfPCell Fila4Col1Res = new PdfPCell(new Phrase(LstRespuestas[3].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila4Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila4Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila4Col1Res.BackgroundColor = Blanco;
                Fila4Col1Res.BorderWidth = 0;
                Fila4Col1Res.BorderWidthBottom = 0;
                Fila4Col1Res.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila4Col1Res);


                #endregion

                #region Fila5
                //Font EstiloCinco = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Cinco = new Chunk("5.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Cinco), 33, 220, 0);
                PdfPCell Fila5Col1 = new PdfPCell(new Phrase(LstPreguntas[4].DescCatPregunta, FondoBlancoLetra));
                Fila5Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila5Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila5Col1.BackgroundColor = Blanco;
                Fila5Col1.BorderWidth = 0;
                Fila5Col1.BorderWidthBottom = 0;
                Fila5Col1.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila5Col1);



                PdfPCell Fila5Col1Res = new PdfPCell(new Phrase(LstRespuestas[4].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila5Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila5Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila5Col1Res.BackgroundColor = Blanco;
                Fila5Col1Res.BorderWidth = 0;
                Fila5Col1Res.BorderWidthBottom = 0;
                Fila5Col1Res.FixedHeight = 40;
                tblRegsMedicosCont.AddCell(Fila5Col1Res);


                #endregion

                //tcolumna 2
                PdfPTable tblRegsMedicosCont2 = new PdfPTable(1);
                tblRegsMedicosCont2.TotalWidth = 210;
                tblRegsMedicosCont2.LockedWidth = true;

                #region Columna 2
                #region Fila 1
                //Font EstiloSeis = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Seis = new Chunk("6.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Seis), 343, 540, 0);

                PdfPCell Fila1Col2 = new PdfPCell(new Phrase(LstPreguntas[5].DescCatPregunta, FondoBlancoLetra));
                Fila1Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila1Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col2.BackgroundColor = Blanco;
                Fila1Col2.BorderWidth = 0;
                Fila1Col2.BorderWidthBottom = 0;
                Fila1Col2.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila1Col2);

                PdfPCell Fila1Col2Res = new PdfPCell(new Phrase(LstRespuestas[5].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila1Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila1Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col2Res.BackgroundColor = Blanco;
                Fila1Col2Res.BorderWidth = 0;
                Fila1Col2Res.BorderWidthBottom = 0;
                Fila1Col2Res.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila1Col2Res);
                #endregion
                #region Fila 2
                //Font EstiloSiete = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Siete = new Chunk("7.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Siete), 343, 460, 0);
                PdfPCell Fila2Col2 = new PdfPCell(new Phrase(LstPreguntas[6].DescCatPregunta, FondoBlancoLetra));
                Fila2Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila2Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila2Col2.BackgroundColor = Blanco;
                Fila2Col2.BorderWidth = 0;
                Fila2Col2.BorderWidthBottom = 0;
                Fila2Col2.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila2Col2);

                PdfPCell Fila2Col2Res = new PdfPCell(new Phrase(LstRespuestas[6].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila2Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila2Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila2Col2Res.BackgroundColor = Blanco;
                Fila2Col2Res.BorderWidth = 0;
                Fila2Col2Res.BorderWidthBottom = 0;
                Fila2Col2Res.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila2Col2Res);
                #endregion
                #region Fila 3
                //Font EstiloOcho = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Ocho = new Chunk("8.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Ocho), 343, 380, 0);
                PdfPCell Fila3Col2 = new PdfPCell(new Phrase(LstPreguntas[7].DescCatPregunta, FondoBlancoLetra));
                Fila3Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila3Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila3Col2.BackgroundColor = Blanco;
                Fila3Col2.BorderWidth = 0;
                Fila3Col2.BorderWidthBottom = 0;
                Fila3Col2.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila3Col2);

                PdfPCell Fila3Col2Res = new PdfPCell(new Phrase(LstRespuestas[7].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila3Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila3Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila3Col2Res.BackgroundColor = Blanco;
                Fila3Col2Res.BorderWidth = 0;
                Fila3Col2Res.BorderWidthBottom = 0;
                Fila3Col2Res.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila3Col2Res);
                #endregion
                #region Fila 4
                //Font EstiloNueve = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Nueve = new Chunk("9.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Nueve), 343, 300, 0);
                PdfPCell Fila4Col2 = new PdfPCell(new Phrase(LstPreguntas[8].DescCatPregunta, FondoBlancoLetra));
                Fila4Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila4Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila4Col2.BackgroundColor = Blanco;
                Fila4Col2.BorderWidth = 0;
                Fila4Col2.BorderWidthBottom = 0;
                Fila4Col2.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila4Col2);

                PdfPCell Fila4Col2Res = new PdfPCell(new Phrase(LstRespuestas[8].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila4Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila4Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila4Col2Res.BackgroundColor = Blanco;
                Fila4Col2Res.BorderWidth = 0;
                Fila4Col2Res.BorderWidthBottom = 0;
                Fila4Col2Res.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila4Col2Res);
                #endregion
                #region Fila 5
                //Font EstiloDiez = new Font(iTextSharp.text.Font.HELVETICA, 12);
                //var Diez = new Chunk("10.", FondoBlancoRed);
                //ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Diez), 339, 220, 0);
                PdfPCell Fila5Col2 = new PdfPCell(new Phrase(LstPreguntas[9].DescCatPregunta, FondoBlancoLetra));
                Fila5Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila5Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila5Col2.BackgroundColor = Blanco;
                Fila5Col2.BorderWidth = 0;
                Fila5Col2.BorderWidthBottom = 0;
                Fila5Col2.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila5Col2);

                PdfPCell Fila5Col2Res = new PdfPCell(new Phrase(LstRespuestas[9].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila5Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila5Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila5Col2Res.BackgroundColor = Blanco;
                Fila5Col2Res.BorderWidth = 0;
                Fila5Col2Res.BorderWidthBottom = 0;
                Fila5Col2Res.FixedHeight = 40;
                tblRegsMedicosCont2.AddCell(Fila5Col2Res);
                #endregion


                #endregion


                //posicion de toda la tabla 
                tblRegsMedicosCont.CompleteRow();
                tblRegsMedicosCont.WriteSelectedRows(0, -1, 40, 550, pcb);
                tblRegsMedicosCont2.CompleteRow();
                tblRegsMedicosCont2.WriteSelectedRows(0, -1, 350, 550, pcb);
                //DocumentConsulta.NewPage();
                //DocumentConsulta.Add(tblRegsMedicosCont);
                //tablas separadas
                // tblRegsMedicosCont.WriteSelectedRows(0, 2, 0, -1, 40, 550, pcb);
                // DocumentConsulta.NewPage();
                //tblRegsMedicosCont.WriteSelectedRows(2, -1, 0, -1,80, 550, pcb);
                //DocumentConsulta.Add(tblRegsMedicosCont);
                #endregion
                #endregion

                #region Linea roja firma
                iTextSharp.text.Image LineaFirma = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_.png"));
                LineaFirma.ScaleAbsoluteWidth(310); //ancho de la imagen
                LineaFirma.ScaleAbsoluteHeight(8); //largo de la imagen
                LineaFirma.SetAbsolutePosition(150, 100);
                DocumentConsulta.Add(LineaFirma);

                Font EstiloFirma = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Firma = new Chunk("Firma del médico", EstiloEncabezadoDoc);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Firma), 250, 90, 0);

                #endregion

                #region Line Punteada
                iTextSharp.text.Image LineaChica1 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_Vertical-punteada.png"));

                LineaChica1.ScaleAbsoluteWidth(10); //ancho de la imagen
                LineaChica1.ScaleAbsoluteHeight(380); //Altura de la imagen                                                                         
                LineaChica1.SetAbsolutePosition(290, 175);
                DocumentConsulta.Add(LineaChica1);
                #endregion
                DocumentConsulta.Close();
                Writer.Close();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerPuntuacionEscala(int Total)
        {
            try {
                int Codificacion = 0;
                if (Total <= 13)
                {
                    Codificacion = 0;
                }
                if (Total >= 14 && Total <= 26)
                {
                    Codificacion = 1;
                }
                if (Total >= 27 && Total <= 40)
                {
                    Codificacion = 2;
                }

                return Codificacion;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public string getUrlSocio()
        {
            try
            {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                string RutaServidor = ConfigurationManager.AppSettings["RutaServidor"].ToString();
                string urlSocio = string.Empty;
                string pathFile = Empleado.IdEmpleado + ".jpg";
                string serverPath = Server.MapPath("AppTema/imagenes/imgSocios/");
                if (File.Exists(serverPath + pathFile))
                {
                    //File.Delete(serverPath + pathFile);
                    urlSocio = pathFile;
                }
                else
                {
                    //crea archivo
                    byte[] byteImage = new BusEmpleado().ObtenerImagenEmpleadoBYte(Empleado.IdEmpleado);
                    if (byteImage != null)
                    {
                        if (byteImage.Length != 0)
                        {
                            File.WriteAllBytes(serverPath + pathFile, byteImage);
                            urlSocio = pathFile;
                        }
                        else
                        {
                            urlSocio = "img-no-user.jpg";
                        }
                    }
                    else
                    {
                        urlSocio = "img-no-user.jpg";

                    }
                }

                return urlSocio;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}