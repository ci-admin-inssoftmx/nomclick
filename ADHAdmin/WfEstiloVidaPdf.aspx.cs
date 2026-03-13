using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

namespace ADHAdmin
{
    public partial class WfEstiloVidaPdf : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            try {
                if (!IsPostBack)
                {
                    CrearPdf();
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CrearPdf()
        {
            string Imagen = string.Empty;
            try
            {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                int IdEstiloVida = Convert.ToInt32(Request.QueryString["IdEncuesta"]);
                EntEncuestaEstiloDeVida Encuesta = new BusEstiloDeVida().ObtenerEncuestaEstiloDeVidaPorId(IdEstiloVida);

                System.Web.HttpContext.Current.Response.ContentType = "application/pdf";
                System.Web.HttpContext.Current.Response.AddHeader("content-disposition", "inline;filename=ResumenEstiloDeVida.pdf");
                Document DocumentConsulta = new Document(PageSize.LETTER);
                DocumentConsulta.SetMargins(20, 20, 60, 15);

                System.Web.HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                PdfWriter Writer = PdfWriter.GetInstance(DocumentConsulta, System.Web.HttpContext.Current.Response.OutputStream);

                Writer.Open();
                DocumentConsulta.AddTitle("Resumen Estilo de vida");
                DocumentConsulta.Open();
                PdfContentByte pcb = Writer.DirectContent;

                List<EntCatPreguntasEstiloDeVida> LstPreguntas = new BusEstiloDeVida().ObtenerPreguntasEstiloDeVida();
                List<EntRespuestasEstiloDeVida> LstRespuestas = new BusEstiloDeVida().ObtenerRespuestasEncuestaEstiloDeVidaPorId(IdEstiloVida);

                #region Estilos
                Color Gris = new Color(109, 109, 109);
                Color Negro = new Color(0, 0, 0);
                Color Blanco = new Color(255, 255, 255);
                Color Verde = new Color(138, 204, 70);
                Color Amarillo = new Color(249, 190, 72);
                Color Rojo = new Color(203, 34, 39);

                Font NombreEmpleado = new Font(Font.HELVETICA, 9f, Font.NORMAL, Negro);
                Font FondoBlanco = new Font(Font.HELVETICA, 9f, Font.NORMAL, Color.GRAY);
                Font FondoBlancoLetra = new Font(Font.HELVETICA, 9f, Font.NORMAL, Color.BLACK);
                Font FondoBlancoRed = new Font(Font.HELVETICA, 9f, Font.NORMAL, Color.RED);
                Font FondoVerde = new Font(Font.HELVETICA, 9f, Font.NORMAL, Verde);
                Font FondoAmarillo = new Font(Font.HELVETICA, 9f, Font.NORMAL, Amarillo);
                Font FondoRojo = new Font(Font.HELVETICA, 9f, Font.NORMAL, Rojo);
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

                //iTextSharp.text.Image Titulo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/TituloEstiloVida.png"));

                //Titulo.ScaleAbsoluteWidth(190); //ancho de la imagen
                //Titulo.ScaleAbsoluteHeight(50); //Altura de la imagen                                                                         
                //Titulo.SetAbsolutePosition(250, 718);
                //DocumentConsulta.Add(Titulo);

                Font Titulo = new Font(iTextSharp.text.Font.HELVETICA, 18);
                var lblTitulo = new Chunk("Encuesta de Hábitos de Salud - Alimentación", Titulo);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblTitulo), 190, 735, 0);

                iTextSharp.text.Image LineaHeader = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_Header.png"));

                LineaHeader.ScaleAbsoluteWidth(585); //ancho de la imagen
                LineaHeader.ScaleAbsoluteHeight(9); //Altura de la imagen                                                                         
                LineaHeader.SetAbsolutePosition(15, 705);
                DocumentConsulta.Add(LineaHeader);
                #endregion

                #region Imagen colaborador
                string ImagenSocio = getUrlSocio();
                string RutaServidor = ConfigurationManager.AppSettings["RutaServidor"].ToString();
                //string Ruta = Server.MapPath("AppTema/");
                //Ruta += "imagenes\\imgSocios\\";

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

                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblNoColaborador), 80, 615, 0);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(NoColaborador), 175, 615, 0);
                #endregion

                #region Info Colaborador

                var lblUnidadOperativa = new Chunk("Unidad operativa:", EstiloInformacionlbl);
                var UnidadOperativa = new Chunk(Encuesta.Empleado.UnidadNegocio.DescCatUnidadNegocio, EstiloInformacion);
                var lblAreaOperativa = new Chunk("Área:", EstiloInformacionlbl);
                var AreaOperativa = new Chunk(Encuesta.Empleado.AreadeSalud.DescCatAreaSalud, EstiloInformacion);
                var lblFecha = new Chunk("Fecha:", EstiloInformacionlbl);
                var Fecha = new Chunk(Encuesta.FechaAplicacion, EstiloInformacion);
                var lblNombreMedico = new Chunk("Nombre del médico:", EstiloInformacionlbl);
                var NombreMedico = new Chunk(Encuesta.Medico.NombreCompleto, EstiloInformacion);
                var lblCedulaProfesional = new Chunk("Cédula profesional:", EstiloInformacionlbl);
                var CedulaProfesional = new Chunk(Encuesta.Medico.CedulaProfesional, EstiloInformacion);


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

                // Imgen tipo de riesgo
                #region Tipo de Riesgo
                switch (LstRespuestas[0].EstiloVida.TipoRiesgoEstiloDeVida)
                {
                    case 0:
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/riesgoAlto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(90); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(15); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(500, 620);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case 1:

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/RiesgoIntermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(90); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(15); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(500, 620);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case 2:
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/RiesgoBajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(90); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(15); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(500, 620);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }

                #endregion

                #endregion

                #region Puntuación
                Font EstiloResultado = new Font(Font.HELVETICA, 14);
                var lblResultado = new Chunk("Resultado", EstiloResultado);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblResultado), 510, 690, 0);

                Font EstiloPuntuacion = new Font(Font.HELVETICA, 42);
                var lblCalificacion = new Chunk(Encuesta.Calificacion.ToString(), EstiloPuntuacion);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblCalificacion), 510, 650, 0);
                #endregion

                #region Peso, talla e IMC
                iTextSharp.text.Image Linea1 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_.png"));
                Linea1.ScaleAbsoluteWidth(610); //ancho de la imagen
                Linea1.ScaleAbsoluteHeight(10); //largo de la imagen
                Linea1.SetAbsolutePosition(0, 595);
                DocumentConsulta.Add(Linea1);

                iTextSharp.text.Image Fondogris = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/fondoGris.png"));
                Fondogris.ScaleAbsoluteWidth(610); //ancho de la imagen
                Fondogris.ScaleAbsoluteHeight(30); //largo de la imagen
                Fondogris.SetAbsolutePosition(0, 570);
                DocumentConsulta.Add(Fondogris);

                //Estatura
                Font EstiloEstatura = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Estatura = new Chunk(LstPreguntas[0].DescCatPregunta + ":", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Estatura), 100, 582, 0);

                Font EstiloEstaturaRes = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var EstaturaRes = new Chunk(LstRespuestas[0].DescRespuesta, FondoBlanco);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(EstaturaRes), 155, 582, 0);
                //Peso
                Font EstiloPeso = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Peso = new Chunk(LstPreguntas[1].DescCatPregunta + ":", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Peso), 200, 582, 0);

                Font EstiloPesoRes = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var PesoRes = new Chunk(LstRespuestas[1].DescRespuesta, FondoBlanco);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(PesoRes), 250, 582, 0);
                ////IMC
                Font EstiloIMC = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var IMC = new Chunk(LstPreguntas[2].DescCatPregunta + ":", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(IMC), 300, 582, 0);

                Font EstiloIMCRes = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var IMCRes = new Chunk(LstRespuestas[2].DescRespuesta, FondoBlanco);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(IMCRes), 325, 582, 0);

                #region Tipo de IMC
                int TipoIMC = ObtenerPuntiacionImc(Convert.ToDecimal(LstRespuestas[2].DescRespuesta == "" ? "0": LstRespuestas[2].DescRespuesta));
                switch (TipoIMC)
                {
                    case 0:
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/Obesidad.png"));
                        riesgoAlto.ScaleAbsoluteWidth(65); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(15); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(400, 579);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case 1:

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/Sobrepeso.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(65); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(15); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(400, 579);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case 2:
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/PesoNormal.png"));
                        ResigoBajo.ScaleAbsoluteWidth(65); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(15); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(400, 579);
                        DocumentConsulta.Add(ResigoBajo);
                        break;
                    case 3:
                        iTextSharp.text.Image RiesgoMasBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/pesoBajo.png"));
                        RiesgoMasBajo.ScaleAbsoluteWidth(65); //ancho de la imagen
                        RiesgoMasBajo.ScaleAbsoluteHeight(15); //largo de la imagen
                        RiesgoMasBajo.SetAbsolutePosition(400, 579);
                        DocumentConsulta.Add(RiesgoMasBajo);
                        break;
                }

                #endregion

                iTextSharp.text.Image Linea2 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_.png"));
                Linea2.ScaleAbsoluteWidth(610); //ancho de la imagen
                Linea2.ScaleAbsoluteHeight(10); //largo de la imagen
                Linea2.SetAbsolutePosition(0, 565);
                DocumentConsulta.Add(Linea2);
                #endregion

                #region Datos Preguntas

                #region Tabla
                PdfPTable tblRegsMedicosCont = new PdfPTable(1);
                tblRegsMedicosCont.TotalWidth = 210;
                tblRegsMedicosCont.DefaultCell.FixedHeight = 300;
                tblRegsMedicosCont.LockedWidth = true;

                #region Columna 1
                #region Fila1
                Font EstiloUno = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Uno = new Chunk("1.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Uno), 33, 550, 0);

                PdfPCell Fila1Col1 = new PdfPCell(new Phrase(LstPreguntas[3].DescCatPregunta, FondoBlancoLetra));
                Fila1Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila1Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col1.BackgroundColor = Blanco;
                Fila1Col1.BorderWidth = 0;
                Fila1Col1.BorderWidthBottom = 0;
                //  Fila1Col1.FixedHeight = 15;
                tblRegsMedicosCont.AddCell(Fila1Col1);



                PdfPCell Fila1Col1Res = new PdfPCell(new Phrase(LstRespuestas[3].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila1Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila1Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col1Res.BackgroundColor = Blanco;
                Fila1Col1Res.BorderWidth = 0;
                Fila1Col1Res.BorderWidthBottom = 0;
                // Fila1Col1Res.FixedHeight = 15;
                tblRegsMedicosCont.AddCell(Fila1Col1Res);



                #endregion

                #region Fila2

                Font EstiloDos = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Dos = new Chunk("2.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Dos), 33, 522.5f, 0);

                PdfPCell Fila2Col1 = new PdfPCell(new Phrase(LstPreguntas[4].DescCatPregunta, FondoBlancoLetra));
                Fila2Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila2Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila2Col1.BackgroundColor = Blanco;
                Fila2Col1.BorderWidth = 0;
                Fila2Col1.BorderWidthBottom = 0;
                tblRegsMedicosCont.AddCell(Fila2Col1);

                if (string.IsNullOrEmpty(LstRespuestas[4].DescRespuesta) && string.IsNullOrEmpty(LstRespuestas[5].DescRespuesta))
                {
                    PdfPCell Fila2Col1Res = new PdfPCell(new Phrase("No realiza", FondoBlanco));
                    Fila2Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                    Fila2Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                    Fila2Col1Res.BackgroundColor = Blanco;
                    Fila2Col1Res.BorderWidth = 0;
                    Fila2Col1Res.BorderWidthBottom = 0;
                    tblRegsMedicosCont.AddCell(Fila2Col1Res);
                }
                else
                {
                    PdfPCell Fila2Col1Res = new PdfPCell(new Phrase(LstRespuestas[4].Respuesta.DescCatRespuesta + ": " + (string.IsNullOrEmpty(LstRespuestas[4].DescRespuesta) ? "No realiza" : LstRespuestas[4].DescRespuesta + "min"), FondoBlanco));
                    Fila2Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                    Fila2Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                    Fila2Col1Res.BackgroundColor = Blanco;
                    Fila2Col1Res.BorderWidth = 0;
                    Fila2Col1Res.BorderWidthBottom = 0;
                    tblRegsMedicosCont.AddCell(Fila2Col1Res);

                    PdfPCell Fila2Col1ResB = new PdfPCell(new Phrase(LstRespuestas[5].Respuesta.DescCatRespuesta + ": " + (string.IsNullOrEmpty(LstRespuestas[5].DescRespuesta) ? "No realiza" : LstRespuestas[5].DescRespuesta + "min"), FondoBlanco));
                    Fila2Col1ResB.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                    Fila2Col1ResB.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                    Fila2Col1ResB.BackgroundColor = Blanco;
                    Fila2Col1ResB.BorderWidth = 0;
                    Fila2Col1ResB.BorderWidthBottom = 0;
                    tblRegsMedicosCont.AddCell(Fila2Col1ResB);
                }
                
                #endregion

                #region Fila3
                Font EstilTres = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Tres = new Chunk("3.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Tres), 33, 483f, 0);

                PdfPCell Fila3Col1 = new PdfPCell(new Phrase(LstPreguntas[5].DescCatPregunta, FondoBlancoLetra));
                Fila3Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila3Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila3Col1.BackgroundColor = Blanco;
                Fila3Col1.BorderWidth = 0;
                Fila3Col1.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila3Col1);



                PdfPCell Fila3Col1Res = new PdfPCell(new Phrase(LstRespuestas[6].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila3Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila3Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila3Col1Res.BackgroundColor = Blanco;
                Fila3Col1Res.BorderWidth = 0;
                Fila3Col1Res.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila3Col1Res);


                #endregion

                #region Fila4
                Font EstilCuatro = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Cuatro = new Chunk("4.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Cuatro), 33, 448f, 0);

                PdfPCell Fila4Col1 = new PdfPCell(new Phrase(LstPreguntas[6].DescCatPregunta, FondoBlancoLetra));
                Fila4Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila4Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila4Col1.BackgroundColor = Blanco;
                Fila4Col1.BorderWidth = 0;
                Fila4Col1.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila4Col1);



                PdfPCell Fila4Col1Res = new PdfPCell(new Phrase(LstRespuestas[7].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila4Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila4Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila4Col1Res.BackgroundColor = Blanco;
                Fila4Col1Res.BorderWidth = 0;
                Fila4Col1Res.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila4Col1Res);


                #endregion

                #region Fila5

                Font EstilCinco = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Cinco = new Chunk("5.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Cinco), 33, 414f, 0);

                PdfPCell Fila5Col1 = new PdfPCell(new Phrase(LstPreguntas[7].DescCatPregunta, FondoBlancoLetra));
                Fila5Col1.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila5Col1.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila5Col1.BackgroundColor = Blanco;
                Fila5Col1.BorderWidth = 0;
                Fila5Col1.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila5Col1);

                PdfPCell Fila5Col1Res = new PdfPCell(new Phrase(LstRespuestas[8].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila5Col1Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila5Col1Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila5Col1Res.BackgroundColor = Blanco;
                Fila5Col1Res.BorderWidth = 0;
                Fila5Col1Res.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila5Col1Res);

                #endregion

                #region Fila 6
                Font EstilSeis = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var seis = new Chunk("6.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(seis), 33, 379f, 0);

                PdfPCell Fila1Col2 = new PdfPCell(new Phrase(LstPreguntas[8].DescCatPregunta, FondoBlancoLetra));
                Fila1Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila1Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col2.BackgroundColor = Blanco;
                Fila1Col2.BorderWidth = 0;
                Fila1Col2.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila1Col2);

                PdfPCell Fila1Col2Res = new PdfPCell(new Phrase(LstRespuestas[9].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila1Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila1Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila1Col2Res.BackgroundColor = Blanco;
                Fila1Col2Res.BorderWidth = 0;
                Fila1Col2Res.BorderWidthBottom = 0;

                tblRegsMedicosCont.AddCell(Fila1Col2Res);
                #endregion 
                #endregion

                //tcolumna 2
                PdfPTable tblRegsMedicosCont2 = new PdfPTable(1);
                tblRegsMedicosCont2.TotalWidth = 210;
                tblRegsMedicosCont2.LockedWidth = true;

                #region Columna 2

                #region Fila 1
                Font EstilSiete = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var siete = new Chunk("7.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(siete), 343, 548, 0);

                PdfPCell Fila2Col2 = new PdfPCell(new Phrase(LstPreguntas[9].DescCatPregunta, FondoBlancoLetra));
                Fila2Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila2Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila2Col2.BackgroundColor = Blanco;
                Fila2Col2.BorderWidth = 0;
                Fila2Col2.BorderWidthBottom = 0;

                tblRegsMedicosCont2.AddCell(Fila2Col2);

                PdfPCell Fila2Col2Res = new PdfPCell(new Phrase(LstRespuestas[10].Respuesta.DescCatRespuesta, FondoBlanco));
                Fila2Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                Fila2Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila2Col2Res.BackgroundColor = Blanco;
                Fila2Col2Res.BorderWidth = 0;
                Fila2Col2Res.BorderWidthBottom = 0;

                tblRegsMedicosCont2.AddCell(Fila2Col2Res);
                #endregion

                #region Fila 2
                List<EntCatRespuestasEstiloDeVida> LstRespuestasSodio = new BusEstiloDeVida().ObtenerRespuestasSodio(LstRespuestas[11].DescRespuesta);

                Font EstilOcho = new Font(iTextSharp.text.Font.HELVETICA, 12);
                var Ocho = new Chunk("8.", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Ocho), 343, 513, 0);

                PdfPCell Fila3Col2 = new PdfPCell(new Phrase(LstPreguntas[10].DescCatPregunta, FondoBlancoLetra));
                Fila3Col2.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                Fila3Col2.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                Fila3Col2.BackgroundColor = Blanco;
                Fila3Col2.BorderWidth = 0;
                Fila3Col2.BorderWidthBottom = 0;

                tblRegsMedicosCont2.AddCell(Fila3Col2);

                foreach (EntCatRespuestasEstiloDeVida Respuesta in LstRespuestasSodio)
                {
                    PdfPCell Fila3Col2Res = new PdfPCell(new Phrase(Respuesta.DescCatRespuesta, FondoBlanco));
                    Fila3Col2Res.HorizontalAlignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
                    Fila3Col2Res.VerticalAlignment = iTextSharp.text.Element.ALIGN_TOP;
                    Fila3Col2Res.BackgroundColor = Blanco;
                    Fila3Col2Res.BorderWidth = 0;
                    Fila3Col2Res.BorderWidthBottom = 0;

                    tblRegsMedicosCont2.AddCell(Fila3Col2Res);
                }


                #endregion

                switch (LstRespuestasSodio.Count)
                {
                    case 1:
                        #region Colesterol a 1 respuesta
                        var Nueve = new Chunk("9.", FondoBlancoLetra);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Nueve), 343, 450, 0);
                        
                        var PreguntaCol = new Chunk("¿Cuáles son tus niveles de los siguientes indicadores?", FondoBlancoLetra);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(PreguntaCol), 351, 450, 0);
                        
                        var ColesterolTotal = new Chunk(LstPreguntas[11].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(ColesterolTotal), 383, 438, 0);
                        
                        var ColesterolTotalRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[12].DescRespuesta) ? "No lo conozco" : LstRespuestas[12].DescRespuesta + " (md/dL)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(ColesterolTotalRes), 450, 438, 0);
                        
                        var Glucosa = new Chunk(LstPreguntas[12].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Glucosa), 410, 426, 0);
                        
                        var GlucosaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[13].DescRespuesta) ? "No lo conozco" : LstRespuestas[13].DescRespuesta + " (mg/dL)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(GlucosaRes), 450, 426, 0);
                        
                        var Sistolica = new Chunk(LstPreguntas[13].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Sistolica), 344, 414, 0);
                        
                        var SistolicaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[14].DescRespuesta) ? "No lo conozco" : LstRespuestas[14].DescRespuesta + " (mm/Hg)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(SistolicaRes), 450, 414, 0);
                        
                        var Distoloca = new Chunk(LstPreguntas[14].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Distoloca), 339, 402, 0);
                        
                        var DistolocaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[15].DescRespuesta) ? "No lo conozco" : LstRespuestas[15].DescRespuesta + " (mm/Hg)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(DistolocaRes), 450, 402, 0);
                        #endregion
                        break;
                    case 2:
                        #region Colesterol a 2 respuestas
                        Nueve = new Chunk("9.", FondoBlancoLetra);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Nueve), 343, 420, 0);

                        PreguntaCol = new Chunk("¿Cuáles son tus niveles de los siguientes indicadores?", FondoBlancoLetra);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(PreguntaCol), 351, 420, 0);

                        ColesterolTotal = new Chunk(LstPreguntas[11].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(ColesterolTotal), 383, 408, 0);

                        ColesterolTotalRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[12].DescRespuesta) ? "No lo conozco" : LstRespuestas[12].DescRespuesta + " (md/dL)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(ColesterolTotalRes), 450, 408, 0);

                        Glucosa = new Chunk(LstPreguntas[12].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Glucosa), 410, 396, 0);

                        GlucosaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[13].DescRespuesta) ? "No lo conozco" : LstRespuestas[13].DescRespuesta + " (mg/dL)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(GlucosaRes), 450, 396, 0);

                        Sistolica = new Chunk(LstPreguntas[13].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Sistolica), 344, 384, 0);

                        SistolicaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[14].DescRespuesta) ? "No lo conozco" : LstRespuestas[14].DescRespuesta + " (mm/Hg)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(SistolicaRes), 450, 384, 0);

                        Distoloca = new Chunk(LstPreguntas[14].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Distoloca), 339, 372, 0);

                        DistolocaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[15].DescRespuesta) ? "No lo conozco" : LstRespuestas[15].DescRespuesta + " (mm/Hg)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(DistolocaRes), 450, 372, 0);
                        #endregion
                        break;
                    case 3:
                        #region Colesterol a 3 respuestas
                        Nueve = new Chunk("9.", FondoBlancoLetra);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Nueve), 343, 397, 0);

                        PreguntaCol = new Chunk("¿Cuáles son tus niveles de los siguientes indicadores?", FondoBlancoLetra);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(PreguntaCol), 351, 397, 0);

                        ColesterolTotal = new Chunk(LstPreguntas[11].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(ColesterolTotal), 383, 385, 0);

                        ColesterolTotalRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[12].DescRespuesta) ? "No lo conozco" : LstRespuestas[12].DescRespuesta + " (md/dL)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(ColesterolTotalRes), 450, 385, 0);

                        Glucosa = new Chunk(LstPreguntas[12].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Glucosa), 410, 373, 0);

                        GlucosaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[13].DescRespuesta) ? "No lo conozco" : LstRespuestas[13].DescRespuesta + " (mg/dL)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(GlucosaRes), 450, 373, 0);

                        Sistolica = new Chunk(LstPreguntas[13].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Sistolica), 344, 361, 0);

                        SistolicaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[14].DescRespuesta) ? "No lo conozco" : LstRespuestas[14].DescRespuesta + " (mm/Hg)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(SistolicaRes), 450, 361, 0);

                        Distoloca = new Chunk(LstPreguntas[14].DescCatPregunta + ":", FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Distoloca), 339, 349, 0);

                        DistolocaRes = new Chunk((string.IsNullOrEmpty(LstRespuestas[15].DescRespuesta) ? "No lo conozco" : LstRespuestas[15].DescRespuesta + " (mm/Hg)"), FondoBlanco);
                        ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(DistolocaRes), 450, 349, 0);
                        #endregion
                        break;
                }

                #endregion

                //posicion de toda la tabla 
                tblRegsMedicosCont.CompleteRow();
                tblRegsMedicosCont.WriteSelectedRows(0, -1, 40, 560, pcb);
                tblRegsMedicosCont2.CompleteRow();
                tblRegsMedicosCont2.WriteSelectedRows(0, -1, 350, 560, pcb);
                #endregion

                #endregion

                #region Line Punteada
                iTextSharp.text.Image LineaChica1 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_Vertical-punteada.png"));

                LineaChica1.ScaleAbsoluteWidth(10); //ancho de la imagen
                LineaChica1.ScaleAbsoluteHeight(230); //Altura de la imagen                                                                         
                LineaChica1.SetAbsolutePosition(290, 340);
                DocumentConsulta.Add(LineaChica1);
                #endregion

                #region Line Roja Despues de las preguntas
                iTextSharp.text.Image Linea3 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_.png"));
                Linea3.ScaleAbsoluteWidth(610); //ancho de la imagen
                Linea3.ScaleAbsoluteHeight(10); //largo de la imagen
                Linea3.SetAbsolutePosition(0, 335);
                DocumentConsulta.Add(Linea3);
                #endregion

                #region Imagen de Porcentaje


                iTextSharp.text.Image Fondogris1 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/fondoGris.png"));
                Fondogris1.ScaleAbsoluteWidth(610); //ancho de la imagen
                Fondogris1.ScaleAbsoluteHeight(242); //largo de la imagen
                Fondogris1.SetAbsolutePosition(0, 97);
                DocumentConsulta.Add(Fondogris1);


                Font EstiloResultadoVida = new Font(iTextSharp.text.Font.HELVETICA, 14);
                var ResultadoVida = new Chunk("Resultado de la encuesta de Estilo de Vida", FondoBlancoRed);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(ResultadoVida), 230, 323, 0);

                Font EstiloCalificacion1 = new Font(iTextSharp.text.Font.HELVETICA, 10);
                var Calificacion1 = new Chunk("Del 1 al 10, la calificación de la", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Calificacion1), 120, 300, 0);

                Font EstiloSaludCorazon = new Font(iTextSharp.text.Font.HELVETICA, 10);
                var SaludCorazon = new Chunk("  salud de tu corazón es:", FondoBlancoRed);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(SaludCorazon), 130, 290, 0);

                Font EstiloTuNivel = new Font(iTextSharp.text.Font.HELVETICA, 10);
                var TuNivel = new Chunk("Tu nivel de riesgo por cada ", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(TuNivel), 420, 300, 0);

                Font EstiloArea = new Font(iTextSharp.text.Font.HELVETICA, 10);
                var Area = new Chunk(" área de estilo de vida es:", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Area), 420, 290, 0);

                #region Imagen de Tacometro
                switch (LstRespuestas[0].EstiloVida.TipoRiesgoEstiloDeVida)
                {
                    case 0:
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/Resultado_Alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(150); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(100); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(100, 175);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case 1:
                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/Resultado_Intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(150); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(100); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(100, 175);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case 2:
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/Resultado_Bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(150); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(100); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(100, 175);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }

                #endregion

                #region Riesgos label

                Font EstiloPuntuacion1 = new Font(iTextSharp.text.Font.HELVETICA, 30);
                var lblCalificacion1 = new Chunk(Encuesta.Calificacion.ToString(), EstiloPuntuacion1);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(lblCalificacion1), 158, 145, 0);

                switch (LstRespuestas[0].EstiloVida.TipoRiesgoEstiloDeVida)
                {
                    case 0:
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/riesgoAlto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(90); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(15); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(135, 115);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case 1:
                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/RiesgoIntermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(90); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(15); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(135, 115);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case 2:
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/RiesgoBajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(90); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(15); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(135, 115);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion

                #region Imagenes Colesterol

                #region Datos de Colesterol
                //EntEmpleado Empleadotipo = (EntEmpleado)Session["ListaColaborador"];
                DataTable Resultados = new BusEstiloDeVida().ObtenerResultados(Empleado.IdEmpleado, IdEstiloVida);
                string Calificacion = Resultados.Rows[0]["Calificacion"].ToString();
                string TipoRiesgoEncuesta = Resultados.Rows[0]["TipoRiesgoEncuesta"].ToString();
                string TipoRiesgoPesoCorporal = Resultados.Rows[0]["TipoRiesgoPesoCorporal"].ToString();
                string TipoRiesgoTabaquismo = Resultados.Rows[0]["TipoRiesgoTabaquismo"].ToString();
                string TipoRiesgoEjercicio = Resultados.Rows[0]["TipoRiesgoEjercicio"].ToString();
                string TipoRiesgoDieta = ObtenerPuntuacionDieta(Convert.ToInt32(Resultados.Rows[0]["TipoRiesgoDieta"])).ToString();
                string TipoRiesgoColesterol = Resultados.Rows[0]["TipoRiesgoColesterol"].ToString();
                string TipoRiesgoGlucosa = Resultados.Rows[0]["TipoRiesgoGlucosa"].ToString();
                string TipoRiesgoTensionArterial = Resultados.Rows[0]["TipoRiesgoTensionArterial"].ToString();
                #endregion

                #region Imagenes Colesterol label

                Font EstiloDieta = new Font(iTextSharp.text.Font.HELVETICA, 8);
                var Dieta = new Chunk("Dieta", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Dieta), 400, 267, 0);
                #region 1
                switch (TipoRiesgoDieta)
                {
                    case "0":
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(60); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(12); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(382, 249);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case "1":

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(60); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(12); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(382, 249);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case "2":
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(60); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(12); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(382, 249);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion
                Font EstiloPesoCorporal = new Font(iTextSharp.text.Font.HELVETICA, 8);
                var PesoCorporal = new Chunk("Peso corporal", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(PesoCorporal), 480, 267, 0);
                #region 2
                switch (TipoRiesgoPesoCorporal)
                {
                    case "0":
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(60); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(12); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(478, 249);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case "1":

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(60); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(12); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(478, 249);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case "2":
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(60); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(12); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(478, 249);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion
                Font EstiloColesterol = new Font(iTextSharp.text.Font.HELVETICA, 8);
                var Colesterol = new Chunk("Colesterol", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Colesterol), 390, 233, 0);
                #region 3
                switch (TipoRiesgoColesterol)
                {
                    case "0":
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(60); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(12); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(382, 216);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case "1":

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(60); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(12); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(382, 216);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case "2":
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(60); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(12); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(382, 216);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion
                Font EstiloTabaquismo = new Font(iTextSharp.text.Font.HELVETICA, 8);
                var Tabaquismo = new Chunk("Tabaquismo", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Tabaquismo), 482, 233, 0);
                #region 4
                switch (TipoRiesgoTabaquismo)
                {
                    case "0":
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(60); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(12); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(478, 216);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case "1":

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(60); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(12); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(478, 216);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case "2":
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(60); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(12); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(478, 216);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion
                Font EstiloTensionArterial = new Font(iTextSharp.text.Font.HELVETICA, 8);
                var TensionArterial = new Chunk("Tensión Arterial", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(TensionArterial), 380, 199, 0);
                #region 5
                switch (TipoRiesgoTensionArterial)
                {
                    case "0":
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(60); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(12); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(382, 183);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case "1":

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(60); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(12); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(382, 183);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case "2":
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(60); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(12); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(382, 183);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion
                Font Estiloejercicio = new Font(iTextSharp.text.Font.HELVETICA, 8);
                var Ejercicio = new Chunk("Ejercicio", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Ejercicio), 490, 199, 0);
                #region 6
                switch (TipoRiesgoEjercicio)
                {
                    case "0":
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(60); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(12); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(478, 183);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case "1":

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(60); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(12); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(478, 183);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case "2":
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(60); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(12); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(478, 183);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion
                Font EstiloGlucosa1 = new Font(iTextSharp.text.Font.HELVETICA, 8);
                var Glucosa1 = new Chunk("Glucosa", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Glucosa1), 395, 165, 0);
                #region 7
                switch (TipoRiesgoGlucosa)
                {
                    case "0":
                        iTextSharp.text.Image riesgoAlto = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/alto.png"));
                        riesgoAlto.ScaleAbsoluteWidth(60); //ancho de la imagen
                        riesgoAlto.ScaleAbsoluteHeight(12); //largo de la imagen
                        riesgoAlto.SetAbsolutePosition(382, 150);
                        DocumentConsulta.Add(riesgoAlto);
                        break;
                    case "1":

                        iTextSharp.text.Image RiesgoIntermedio = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/intermedio.png"));
                        RiesgoIntermedio.ScaleAbsoluteWidth(60); //ancho de la imagen
                        RiesgoIntermedio.ScaleAbsoluteHeight(12); //largo de la imagen
                        RiesgoIntermedio.SetAbsolutePosition(382, 150);
                        DocumentConsulta.Add(RiesgoIntermedio);
                        break;
                    case "2":
                        iTextSharp.text.Image ResigoBajo = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/bajo.png"));
                        ResigoBajo.ScaleAbsoluteWidth(60); //ancho de la imagen
                        ResigoBajo.ScaleAbsoluteHeight(12); //largo de la imagen
                        ResigoBajo.SetAbsolutePosition(382, 150);
                        DocumentConsulta.Add(ResigoBajo);

                        break;
                }
                #endregion

                #endregion

                var bajo = new Chunk("Puedes estar orgulloso de los aspectos de tu estilo de", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(bajo), 350, 130, 0);

                var textoA = new Chunk("vida  que  están  con  riesgo", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(textoA), 350, 120, 0);

                var LetraVerde = new Chunk("  bajo", FondoVerde);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(LetraVerde), 463, 120, 0);

                var textoB = new Chunk(" y  debes  enfocarte  ", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(textoB), 486, 120, 0);

                var textoC = new Chunk("en    mejorar    aquellos    componentes    con   riesgo ", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(textoC), 350, 110, 0);

                var textoD = new Chunk("intermedio ", FondoAmarillo);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(textoD), 350, 100, 0);

                var textoE = new Chunk("o ", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(textoE), 394, 100, 0);

                var textoF = new Chunk("alto", FondoRojo);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(textoF), 400, 100, 0);

                var textoG = new Chunk(".", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(textoG), 415, 100, 0);

                #endregion

                #endregion

                #region Line Roja Despues de la imagen
                iTextSharp.text.Image Linea4 = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_.png"));
                Linea4.ScaleAbsoluteWidth(610); //ancho de la imagen
                Linea4.ScaleAbsoluteHeight(10); //largo de la imagen
                Linea4.SetAbsolutePosition(0, 90);
                DocumentConsulta.Add(Linea4);
                #endregion

                #region Linea roja firma
                iTextSharp.text.Image LineaFirma = iTextSharp.text.Image.GetInstance(Server.MapPath("AppTema/imagenes/PDFEstiloVida/linea_PDF_.png"));
                LineaFirma.ScaleAbsoluteWidth(310); //ancho de la imagen
                LineaFirma.ScaleAbsoluteHeight(8); //largo de la imagen
                LineaFirma.SetAbsolutePosition(150, 45);
                DocumentConsulta.Add(LineaFirma);

                Font EstiloFirma = new Font(iTextSharp.text.Font.HELVETICA, 14);
                var Firma = new Chunk("Firma del médico", FondoBlancoLetra);
                ColumnText.ShowTextAligned(Writer.DirectContent, Element.ALIGN_LEFT, new Phrase(Firma), 270, 35, 0);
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

        public int ObtenerPuntuacionDieta(int Total)
        {
            try {
                int Codificacion = 0;
                if (Total <= 1)
                {
                    Codificacion = 0;
                }
                if (Total >= 2 && Total <= 3)
                {
                    Codificacion = 1;
                }
                if (Total >= 4)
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
        public int ObtenerPuntiacionImc(decimal IMC)
        {
            try {
                int Codificacion = 0;
                if (IMC >= 30)
                {
                    Codificacion = 0;
                }
                if (IMC >= 25 && IMC < 30)
                {
                    Codificacion = 1;
                }
                if (IMC > Convert.ToDecimal(15.5) && IMC < 25)
                {
                    Codificacion = 2;
                }
                if (IMC <= Convert.ToDecimal(15.5))
                {
                    Codificacion = 3;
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
                //string serverPath = Server.MapPath(RutaServidor + "/AppTema/imagenes/imgSocios/");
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