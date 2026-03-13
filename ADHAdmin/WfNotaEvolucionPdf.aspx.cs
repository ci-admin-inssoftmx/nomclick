using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Web;
namespace ADHAdmin
{
    public partial class PdfPrueba : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            try {
                int IdEvolucionMedica = Convert.ToInt32(Request.QueryString["IdEvolucionMedica"]);
                int IdReporte = Convert.ToInt32(Request.QueryString["IdReporteMedicoPdf"]);

                switch (IdReporte)
                {
                    //Generacion del pdf Alta 
                    case 1:
                        GenerateConsultaMedicaPdf(IdEvolucionMedica, IdReporte);
                        break;
                    case 2:
                        GenerateConsultaMedicaPdfFirmado(IdEvolucionMedica, IdReporte);
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        #region PDF EVOLUCION MEDICA 
        public void GenerateConsultaMedicaPdf(int IdEvolucionMedica, int IdReporte)
        {
            try {
                EntEvolucionMedica NotaMedica = new BusEvolucionMedica().ObtenerConsultaPorId(IdEvolucionMedica);
                EntEmpleado EntEmpleado = (EntEmpleado)Session["ListaColaborador"];
                EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(EntEmpleado.IdEmpleado);


                System.Web.HttpContext.Current.Response.ContentType = "application/pdf";
                System.Web.HttpContext.Current.Response.AddHeader("content-disposition", "inline;filename=NotaEvolucion-" + Empleado.NoColaborador +
                    "-" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss.mmm") + ".pdf");
                Document DocumnetConsulta = new Document(PageSize.LETTER);
                System.Web.HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                PdfWriter Writer = PdfWriter.GetInstance(DocumnetConsulta, System.Web.HttpContext.Current.Response.OutputStream);
                DocumnetConsulta.Open();

                CreateEvolucionMedicaPDF(DocumnetConsulta, Writer, NotaMedica);

                DocumnetConsulta.Close();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void GenerateConsultaMedicaPdfFirmado(int IdEvolucionMedica, int IdReporte) {
            try {
                EntEvolucionMedica NotaMedica = new BusEvolucionMedica().ObtenerConsultaPorId(IdEvolucionMedica);
                string Ruta = Server.MapPath("ConsultaMedica");
                System.Web.HttpContext.Current.Response.ContentType = "application/pdf";
                System.Web.HttpContext.Current.Response.AddHeader("content-disposition", "inline;filename=" + NotaMedica.Archivo);
                Response.TransmitFile(Ruta + "/" + NotaMedica.Archivo);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void CreateEvolucionMedicaPDF(Document Doc, PdfWriter writer, EntEvolucionMedica NotaMedica)
        {
            try {
                CreateHeaderEvolucionMedica(Doc, NotaMedica);
                CreateBodyEvolucionMedica(Doc, NotaMedica);
                CreateFotterEvolucionMedica(Doc);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        //ACOMODANDOLO

        private void CreateHeaderEvolucionMedica(Document Doc, EntEvolucionMedica NotaMedica)
        {
            try {
                string Ruta = Server.MapPath("AppTema/");
                Ruta += "imagenes\\GeneracionPDF\\";
                string FileName = string.Empty;
                string LabelEvolucionMedica = "Nota de evolución médica";

                FileName = "LogoPorUnaVidaSaludable.png";
                iTextSharp.text.Image LogoVidaSaludableImg = iTextSharp.text.Image.GetInstance(Ruta + FileName);
                LogoVidaSaludableImg.ScaleAbsoluteWidth(80); //ancho de la imagen
                LogoVidaSaludableImg.ScaleAbsoluteHeight(50);
                LogoVidaSaludableImg.SetAbsolutePosition(25, 735);
                Doc.Add(LogoVidaSaludableImg);

                FileName = "linea.png";
                iTextSharp.text.Image LineaVidaSaludableImg = iTextSharp.text.Image.GetInstance(Ruta + FileName);
                LineaVidaSaludableImg.ScaleAbsoluteWidth(10); //ancho de la imagen
                LineaVidaSaludableImg.ScaleAbsoluteHeight(60);
                LineaVidaSaludableImg.SetAbsolutePosition(140, 727);
                Doc.Add(LineaVidaSaludableImg);

                Color GrisFuerte = new Color(220, 220, 220);
                Color HeaderGris = new Color(93, 93, 93);

                Font LetterGrisFuerte = new Font(Font.HELVETICA, 18, Font.NORMAL, HeaderGris);

                PdfPTable TableEvolucionMedica = new PdfPTable(1);
                TableEvolucionMedica.HorizontalAlignment = 2;
                TableEvolucionMedica.LockedWidth = true;
                TableEvolucionMedica.DefaultCell.Border = Rectangle.NO_BORDER;
                TableEvolucionMedica.TotalWidth = 320f;
                TableEvolucionMedica.LockedWidth = true;
                TableEvolucionMedica.SpacingAfter = 30f;

                CreateLabelHeader(LabelEvolucionMedica, TableEvolucionMedica, LetterGrisFuerte);
                Doc.Add(TableEvolucionMedica);

                PdfPTable TableLine = new PdfPTable(1);
                TableLine.WidthPercentage = 600f;
                TableLine.SpacingAfter = 10f;
                PdfPCell CellItem = new PdfPCell();
                CellItem.BackgroundColor = Color.RED;
                CellItem.Border = 0;
                TableLine.AddCell(CellItem);
                Doc.Add(TableLine);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void CreateLabelHeader(string LabelEvolucionMedica, PdfPTable TableEvolucionMedica, Font LetterGrisFuerte)
        {
            try {
                PdfPCell CellEvolucionMedica = new PdfPCell(new Phrase(LabelEvolucionMedica, LetterGrisFuerte));
                CellEvolucionMedica.HorizontalAlignment = Element.ALIGN_LEFT;
                CellEvolucionMedica.VerticalAlignment = Element.ALIGN_TOP;
                CellEvolucionMedica.PaddingTop = -20;
                CellEvolucionMedica.Border = 0;
                TableEvolucionMedica.AddCell(CellEvolucionMedica);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void CreateBodyEvolucionMedica(Document Doc, EntEvolucionMedica NotaMedica)
        {
            try {
                EntEmpleado EntEmpleado = (EntEmpleado)Session["ListaColaborador"];
                EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(EntEmpleado.IdEmpleado);
                //int IdEvolucionMedica = Convert.ToInt32(Request.QueryString["IdEvolucionMedica"]);
                //EntEvolucionMedica NotaMedica1 = new BusEvolucionMedica().ObtenerConsultaPorId(IdEvolucionMedica);

                Color GrisFuerte = new Color(220, 220, 220);
                Color GrisClaro = new Color(239, 239, 239);
                Color Negro = new Color(0, 0, 0);
                Color Rojo = new Color(255, 0, 0);
                Color Blanco = new Color(255, 255, 255);
                Color GrisObscuro = new Color(157, 157, 157);

                Font LetterTittleClear = new Font(Font.HELVETICA, 9, Font.BOLD, GrisClaro);
                Font LetterTitleBlack = new Font(Font.HELVETICA, 9, Font.BOLD, Negro);
                Font LetterTitleAtencionMedica = new Font(Font.HELVETICA, 11, Font.BOLD, Blanco);
                Font LetterTitleGrisObscuro = new Font(Font.HELVETICA, 9, Font.BOLD, GrisObscuro);
                Font LetterSoapEvolucionMedica = new Font(Font.HELVETICA, 30, Font.BOLD, Blanco);

                Font LetterSoapChicas = new Font(Font.HELVETICA, 9, Font.BOLD, Blanco);

                PdfPTable TableEvolucionMedicaEmpleado = new PdfPTable(new float[] { 1, 2, 1, 2 });
                TableEvolucionMedicaEmpleado.WidthPercentage = 110f;
                TableEvolucionMedicaEmpleado.HorizontalAlignment = 1;
                TableEvolucionMedicaEmpleado.DefaultCell.Border = Rectangle.NO_BORDER;

                createTableEmpleado("Nombre del trabajador", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(Empleado.NombreCompletoEmpleado, TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Edad", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(Empleado.EdadEmpleado + " Años", TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Antigüedad empresa", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(NotaMedica.AntiguedadEmpresa, TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Antigüedad puesto actual", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado("Pendiente", TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Área de trabajo/Unidad operativa", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(NotaMedica.UnidadOperativaEmpleado.DescCatLugarTrabajo, TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Puesto de trabajo", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(NotaMedica.PuestoEmpleado.DescCatNivel, TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Impresión diagnostica", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(NotaMedica.ImpresionDiagnostica, TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Fecha de atención", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(Convert.ToDateTime(NotaMedica.FechaAtencionMedica).ToString("dd/MM/yyyy"), TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Próxima consulta", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                if(NotaMedica.FechaProximaConsultaMedica == "2015-01-01 07:00:00.00")
                {
                    createTableEmpleado("Sin próxima consulta", TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);
                }
                else
                {
                    createTableEmpleado(Convert.ToDateTime(NotaMedica.FechaProximaConsultaMedica).ToString("dd/MM/yyyy hh:mm"), TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);
                }

                createTableEmpleado("Tipo de consulta", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(NotaMedica.entTipoConsulta.descTipoConsulta, TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("Grupo de enfermedades", TableEvolucionMedicaEmpleado, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(NotaMedica.entGrupoEnfermedades.descGrupoEnfermedad, TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, GrisClaro);

                createTableEmpleado("", TableEvolucionMedicaEmpleado, LetterTitleBlack, Color.WHITE);
                createTableEmpleado("", TableEvolucionMedicaEmpleado, LetterTitleGrisObscuro, Color.WHITE);

                Doc.Add(TableEvolucionMedicaEmpleado);


                //HEADER EVOLUCION MEDICA 
                PdfPTable TableHeaderEvolucionMedica = new PdfPTable(1);
                TableHeaderEvolucionMedica.SpacingBefore = 15;
                TableHeaderEvolucionMedica.WidthPercentage = 110;
                TableHeaderEvolucionMedica.DefaultCell.Border = Rectangle.NO_BORDER;
                CreateHeaderAtencionMedica(TableHeaderEvolucionMedica, "Tipo de atención", Rojo, LetterTitleAtencionMedica);
                Doc.Add(TableHeaderEvolucionMedica);

                //CUERPO TIPO DE ATENCION 

                PdfPTable TableDataAtencionMedica = new PdfPTable(new float[] { 3, 1, 3, 1, 3, 1 });
                TableDataAtencionMedica.WidthPercentage = 100f;
                TableDataAtencionMedica.SpacingBefore = 5;
                TableDataAtencionMedica.SpacingAfter = 5;
                TableDataAtencionMedica.DefaultCell.Border = Rectangle.NO_BORDER;
                CreateDataAtencionMedica(TableDataAtencionMedica, Rojo, LetterTitleBlack, NotaMedica);
                Doc.Add(TableDataAtencionMedica);

                //CUERPO DATOS MEDICOS                      
                EntEmpleado Medico = new BusEmpleado().ObtenerEmpleado(NotaMedica.Medico.IdEmpleado);
                PdfPTable TablaDataMedico = new PdfPTable(2);
                TablaDataMedico.SpacingBefore = 5;
                TablaDataMedico.WidthPercentage = 110f;
                TablaDataMedico.DefaultCell.Border = Rectangle.NO_BORDER;

                CreateTexTMedico(TablaDataMedico, "Nombre del médico tratante", Negro, LetterTitleBlack);
                CreateDataMedico(TablaDataMedico, Medico.NombreCompletoMedico, Rojo, LetterTitleBlack);
                CreateTexTMedico(TablaDataMedico, "Cédula profesional del médico tratante", Negro, LetterTitleBlack);
                CreateDataMedico(TablaDataMedico, Medico.CedulaProfesional, Rojo, LetterTitleBlack);
                //CreateTexTMedico(TablaDataMedico, "Firma del Médico tratante", Negro, LetterTitleBlack);
                //CreateDataMedico(TablaDataMedico,"", Rojo, LetterTitleBlack);
                Doc.Add(TablaDataMedico);

                //CUERPO DATOS SOAP 

                PdfPTable TablaSoap = new PdfPTable(new float[] { 1, 4 });
                TablaSoap.SpacingBefore = 10f;
                TablaSoap.WidthPercentage = 110f;
                TablaSoap.DefaultCell.Border = Rectangle.NO_BORDER;
                CreateTextSoap(TablaSoap, "S", LetterSoapEvolucionMedica, GrisFuerte);
                CreateDataSoap(TablaSoap, NotaMedica.Subjetivo, LetterTitleGrisObscuro, GrisClaro);
                CreateTextSoap(TablaSoap, "O", LetterSoapEvolucionMedica, GrisFuerte);
                CreateDataSoap(TablaSoap, NotaMedica.Objetivo, LetterTitleGrisObscuro, GrisClaro);
                CreateTextSoap(TablaSoap, "A", LetterSoapEvolucionMedica, GrisFuerte);
                CreateDataSoap(TablaSoap, NotaMedica.Evaluacion, LetterTitleGrisObscuro, GrisClaro);
                CreateTextSoap(TablaSoap, "P", LetterSoapEvolucionMedica, GrisFuerte);
                CreateDataSoap(TablaSoap, NotaMedica.PlanEvolucion, LetterTitleGrisObscuro, GrisClaro);
                CreateTextSoap(TablaSoap, "Observaciones", LetterTitleGrisObscuro, GrisFuerte);
                CreateDataSoap(TablaSoap, NotaMedica.Observaciones, LetterTitleGrisObscuro, GrisClaro);

                Doc.Add(TablaSoap);

                //INCAPACIDAD
                PdfPTable TableIncapacidad = new PdfPTable(new float[] { 1, 2 });
                TableIncapacidad.SpacingBefore = 5;
                TableIncapacidad.SpacingAfter = 5;
                TableIncapacidad.WidthPercentage = 62f;
                TableIncapacidad.DefaultCell.Border = Rectangle.NO_BORDER;
                TableIncapacidad.HorizontalAlignment = Element.ALIGN_LEFT;
                CreateTextIncapacidad("Requiere incapacidad", TableIncapacidad, LetterTitleBlack, NotaMedica);
                Doc.Add(TableIncapacidad);

                PdfPTable TableExtras = new PdfPTable(new float[] { 1, 2, 1, 2 });
                TableExtras.WidthPercentage = 110f;
                TableExtras.HorizontalAlignment = 1;
                TableIncapacidad.SpacingAfter = 5;
                TableExtras.DefaultCell.Border = Rectangle.NO_BORDER;

                createTableEmpleado("Firma del médico", TableExtras, LetterTitleBlack, GrisFuerte);
                createTableEmpleado(" ", TableExtras, LetterTitleGrisObscuro, GrisClaro);
                createTableEmpleado("", TableExtras, LetterTitleBlack, Color.WHITE);
                createTableEmpleado("", TableExtras, LetterTitleGrisObscuro, Color.WHITE);

                Doc.Add(TableExtras);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void createTableEmpleado(string HeaderName, PdfPTable TableEvolucionMedicaEmpleado, Font Letra, Color BackgroundColor)
        {
            try {
                PdfPTable TableItemEmpleado = new PdfPTable(1);
                TableItemEmpleado.WidthPercentage = 100;
                PdfPCell ItemNotaMedica = new PdfPCell(new Phrase(HeaderName, Letra));
                ItemNotaMedica.HorizontalAlignment = Element.ALIGN_LEFT;
                ItemNotaMedica.VerticalAlignment = Element.ALIGN_JUSTIFIED;
                ItemNotaMedica.BackgroundColor = BackgroundColor;
                ItemNotaMedica.Border = 0;
                ItemNotaMedica.PaddingBottom = 10;
                ItemNotaMedica.Top = 10;
                ItemNotaMedica.BorderColorRight = new Color(255, 255, 255);
                TableItemEmpleado.AddCell(ItemNotaMedica);
                TableEvolucionMedicaEmpleado.AddCell(TableItemEmpleado);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void CreateHeaderAtencionMedica(PdfPTable TableHeaderAtencionMedica, string HeaderAtencion, Color Red, Font FontAtencionMedica)
        {
            try {
                PdfPTable Spacing = new PdfPTable(1);
                Spacing.SpacingBefore = 7f;
                Spacing.SpacingAfter = 7f;
                PdfPCell HeaderAtencionMedica = new PdfPCell(new Phrase(HeaderAtencion, FontAtencionMedica));
                HeaderAtencionMedica.Colspan = 3;
                HeaderAtencionMedica.Border = 0;
                HeaderAtencionMedica.BackgroundColor = Red;
                HeaderAtencionMedica.HorizontalAlignment = Element.ALIGN_CENTER;
                Spacing.AddCell(HeaderAtencionMedica);
                TableHeaderAtencionMedica.AddCell(Spacing);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void CreateDataAtencionMedica(PdfPTable TableDataAtencionMedica, Color Red, Font FontAtencionMedica, EntEvolucionMedica NotaMedica)
        {
            try {
                List<EntCatTipoAtencionMedica> ListAtencionMedica = new BusCatTipoAtencionMedica().ObtenerTipoAtencionMedica();
                string Ruta = Server.MapPath("AppTema/");
                string FileName = string.Empty;
                FileName = "seleccion.png";
                Ruta += "imagenes\\GeneracionPDF\\";
                Ruta += FileName;
                iTextSharp.text.Image Paloma = iTextSharp.text.Image.GetInstance(Ruta);


                for (int i = 0; i < ListAtencionMedica.Count; i++)
                {
                    PdfPCell CellAtencionMedica = new PdfPCell(new Phrase(ListAtencionMedica[i].DescTipoAtencionMedica, FontAtencionMedica));
                    CellAtencionMedica.Border = Rectangle.NO_BORDER;
                    CellAtencionMedica.HorizontalAlignment = Rectangle.ALIGN_CENTER;
                    TableDataAtencionMedica.AddCell(CellAtencionMedica);

                    if (ListAtencionMedica[i].IdCatTipoAtencionMedica == NotaMedica.AtencionMedica.IdCatTipoAtencionMedica)
                    {
                        PdfPCell CellAtencionPaloma = new PdfPCell(Paloma);
                        CellAtencionPaloma.Border = Rectangle.NO_BORDER;
                        CellAtencionPaloma.VerticalAlignment = Element.ALIGN_LEFT;
                        CellAtencionPaloma.HorizontalAlignment = Element.ALIGN_LEFT;
                        TableDataAtencionMedica.AddCell(CellAtencionPaloma);
                    }
                    else {
                        PdfPCell CellAtencionPaloma = new PdfPCell(new Phrase(""));
                        CellAtencionPaloma.Border = Rectangle.NO_BORDER;
                        TableDataAtencionMedica.AddCell(CellAtencionPaloma);
                    }

                    if (i == (ListAtencionMedica.Count - 1))
                    {
                        if ((ListAtencionMedica.Count % 2) != 0)
                        {
                            PdfPCell CellBlanca = new PdfPCell(new Phrase(""));
                            CellBlanca.Border = Rectangle.NO_BORDER;
                            TableDataAtencionMedica.AddCell(CellBlanca);
                            TableDataAtencionMedica.AddCell(CellBlanca);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void CreateTexTMedico(PdfPTable TableHeaderAtencionMedica, string HeaderAtencion, Color Red, Font FontAtencionMedica)
        {
            try {
                PdfPCell CellAtencionMedica = new PdfPCell(new Phrase(HeaderAtencion, FontAtencionMedica));
                CellAtencionMedica.Border = Rectangle.NO_BORDER;
                CellAtencionMedica.HorizontalAlignment = Rectangle.ALIGN_LEFT;
                TableHeaderAtencionMedica.AddCell(CellAtencionMedica);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void CreateTextSoap(PdfPTable TableHeaderAtencionMedica, string HeaderAtencion, Font LetterMedico, Color BackGround)
        {
            try {
                PdfPTable TablaInterna = new PdfPTable(1);
                TablaInterna.WidthPercentage = 100;
                PdfPCell ItemNotaMedica = new PdfPCell(new Phrase(HeaderAtencion, LetterMedico));
                ItemNotaMedica.HorizontalAlignment = Element.ALIGN_CENTER;
                ItemNotaMedica.VerticalAlignment = Element.ALIGN_CENTER;
                ItemNotaMedica.BackgroundColor = BackGround;
                ItemNotaMedica.Border = 0;
                ItemNotaMedica.PaddingBottom = 10;
                ItemNotaMedica.PaddingTop = 10;
                ItemNotaMedica.BorderColorRight = new Color(255, 255, 255);
                TablaInterna.AddCell(ItemNotaMedica);
                TableHeaderAtencionMedica.AddCell(TablaInterna);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void CreateDataMedico(PdfPTable TableHeaderAtencionMedica, string HeaderAtencion, Color Red, Font LetterMedico)
        {
            try {
                PdfPCell CellAtencionMedica = new PdfPCell(new Phrase(HeaderAtencion, LetterMedico));
                CellAtencionMedica.BorderWidthBottom = 2;
                CellAtencionMedica.BorderColorBottom = Color.RED;
                CellAtencionMedica.BorderWidthTop = 0;
                CellAtencionMedica.BorderColorTop = Color.WHITE;
                CellAtencionMedica.BorderWidthRight = 0;
                CellAtencionMedica.BorderColorRight = Color.WHITE;
                CellAtencionMedica.BorderWidthLeft = 0;
                CellAtencionMedica.BorderColorLeft = Color.WHITE;
                CellAtencionMedica.HorizontalAlignment = Rectangle.ALIGN_LEFT;
                CellAtencionMedica.PaddingBottom = 4;
                CellAtencionMedica.VerticalAlignment = Element.ALIGN_TOP;
                TableHeaderAtencionMedica.AddCell(CellAtencionMedica);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void CreateDataSoap(PdfPTable TableHeaderAtencionMedica, string HeaderAtencion, Font LetterMedico, Color BackGround)
        {
            try {
                PdfPTable TablaInterna = new PdfPTable(1);
                TablaInterna.WidthPercentage = 100;
                PdfPCell ItemNotaMedica = new PdfPCell(new Phrase(HeaderAtencion, LetterMedico));
                ItemNotaMedica.HorizontalAlignment = Element.ALIGN_LEFT;
                //ItemNotaMedica.VerticalAlignment = Element.ALIGN_JUSTIFIED;
                ItemNotaMedica.BackgroundColor = BackGround;
                ItemNotaMedica.Border = 0;
                ItemNotaMedica.PaddingBottom = 10;
                ItemNotaMedica.Top = 10;
                ItemNotaMedica.BorderColorRight = new Color(255, 255, 255);
                TablaInterna.AddCell(ItemNotaMedica);
                TableHeaderAtencionMedica.AddCell(TablaInterna);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void CreateTextIncapacidad(string HeaderAtencion, PdfPTable TableHeaderAtencionMedica, Font LetterMedico, EntEvolucionMedica NotaMedica)
        {
            try {
                string Ruta = Server.MapPath("AppTema/");
                string FileName = string.Empty;
                FileName = "seleccion.png";
                Ruta += "imagenes\\GeneracionPDF\\";
                iTextSharp.text.Image Paloma = iTextSharp.text.Image.GetInstance(Ruta + "seleccion.png");
                iTextSharp.text.Image Tache = iTextSharp.text.Image.GetInstance(Ruta + "tache.png");

                PdfPCell ItemNotaMedica = new PdfPCell(new Phrase(HeaderAtencion, LetterMedico));
                ItemNotaMedica.Border = Rectangle.NO_BORDER;
                TableHeaderAtencionMedica.AddCell(ItemNotaMedica);

                if (NotaMedica.Incapacidad == 1)
                {
                    PdfPCell CellAtencionPaloma = new PdfPCell(Paloma);
                    CellAtencionPaloma.Border = Rectangle.NO_BORDER;
                    TableHeaderAtencionMedica.AddCell(CellAtencionPaloma);
                }
                else
                {
                    PdfPCell CellAtencionPaloma = new PdfPCell(Tache);
                    CellAtencionPaloma.Border = Rectangle.NO_BORDER;
                    TableHeaderAtencionMedica.AddCell(CellAtencionPaloma);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void CreateFotterEvolucionMedica(Document Doc)
        {
            try {
                Color GrisObscuro = new Color(157, 157, 157);
                Font LetterTitleGrisObscuro = new Font(Font.HELVETICA, 10, Font.BOLD, GrisObscuro);
                PdfPTable TableMensaje = new PdfPTable(1);
                string Mensaje = "En caso de Riesgo de trabajo llenar los antecedentes solicitados en el paso 6 , apartado 5 del Procedimiento Atención Medica Primaria, referente a Riesgos de trabajo.";
                TableMensaje.HorizontalAlignment = Element.ALIGN_CENTER;
                TableMensaje.SpacingBefore = 20f;
                TableMensaje.WidthPercentage = 100;
                TableMensaje.DefaultCell.Border = Rectangle.NO_BORDER;
                CreateMensaje(TableMensaje, Mensaje, LetterTitleGrisObscuro);
                Doc.Add(TableMensaje);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void CreateMensaje(PdfPTable TableHeaderAtencionMedica, string HeaderAtencion, Font LetterMedico)
        {
            try {
                PdfPCell ItemNotaMedica = new PdfPCell(new Phrase(HeaderAtencion, LetterMedico));
                ItemNotaMedica.HorizontalAlignment = Element.ALIGN_CENTER;
                ItemNotaMedica.VerticalAlignment = Element.ALIGN_CENTER;
                ItemNotaMedica.Border = 0;
                ItemNotaMedica.PaddingBottom = 10;
                ItemNotaMedica.Top = 10;
                TableHeaderAtencionMedica.AddCell(ItemNotaMedica);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        #endregion
    }
}