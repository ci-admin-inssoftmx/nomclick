using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;

using System.Web;
using System.Web.Services;
using System.IO;
using SelectPdf;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceIdentificacion
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
     [System.Web.Script.Services.ScriptService]
    public class ServiceIdentificacion : System.Web.Services.WebService
    {       

        /// <summary>
        /// Constante para logger.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const string EXTENSION_ARCHIVO = "pdf";
        private BusIdentificacion busIdentificacion = new BusIdentificacion();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceNom035.
        /// </summary>
        private ServiceNom035 serviceNom035 = new ServiceNom035();

        /// <summary>
        /// Método que obtiene los trabajadores por tipo de envio elegido.
        /// </summary>
        /// <param name="idEmpresa"> Empresa a la que pertenece el usuario</param>
        /// <param name="idCentroDeTrabajo"> Centro de trabajo a la que pertenece el usuario en sesión</param>
        /// <param name="tipoEnvio">  Primera vez o Nuevo Ingreso</param>
        /// <returns> Lista de empleados</returns>
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtenerTrabajadoresPorTipoEnvio(int idEmpresa, int idCentroDeTrabajo,int tipoEnvio)
        {
            List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();

                if (validateSessionData(idEmpresa, idCentroDeTrabajo)) {
                    if (tipoEnvio == 1)
                    {
                        listaDeEmpleados = new BusIdentificacion().obtenerTrabajadoresPrimeraVez(idEmpresa, idCentroDeTrabajo);

                    }
                    else if (tipoEnvio == 2)
                    {
                        listaDeEmpleados = new BusIdentificacion().obtenerTrabajadoresNuevoIngreso(idEmpresa, idCentroDeTrabajo);

                    }
                }
            
            return listaDeEmpleados;
        }


        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtenerTrabajadoresPorTipoEnvioSindicato(EntFiltrosBusqueda filtrosBusqueda)
        {
            List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();

            int idEmpresa = filtrosBusqueda.idEmpresa;
            int idCentroDeTrabajo = filtrosBusqueda.idCentroDeTrabajo;
            int tipoEnvio = filtrosBusqueda.tipoEnvio;

            if (idEmpresa > 0)
            {

                if (filtrosBusqueda.tipoEnvio == 1)
                {
                    listaDeEmpleados = new BusIdentificacion().obtenerTrabajadoresPrimeraVezSindicato(idEmpresa, idCentroDeTrabajo);

                }
                else if (filtrosBusqueda.tipoEnvio == 2)
                {
                    listaDeEmpleados = new BusIdentificacion().obtenerTrabajadoresNuevoIngresoSindicato(idEmpresa, idCentroDeTrabajo);

                }
            }

            return listaDeEmpleados;
        }


        /// <summary>
        /// Método que obtiene las guias de referencia relacionadas con la evaluacion y el usuario en sesión.
        /// </summary>
        /// <param name="idEmpresa">Empresa a la que pertenece el usuario</param>
        /// <param name="idCentroDeTrabajo"> Centro de trabajo a la que pertenece el usuario</param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<EntGuiaReferencia> obtenerGuiasDeReferencia(int idEmpresa, int idCentroDeTrabajo)
        {
            List<EntGuiaReferencia> listaDeGuias = new List<EntGuiaReferencia>();
            listaDeGuias = new BusIdentificacion().obtenerGuiasDeReferencia(idEmpresa, idCentroDeTrabajo);
            return listaDeGuias;
        }

        [WebMethod(EnableSession = true)]
        public List<EntGuiaReferencia> obtenerGuiasDeReferenciaSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            List<EntGuiaReferencia> listaDeGuias = null;

            listaDeGuias = new BusIdentificacion().obtenerGuiasDeReferenciaSindicato(idEmpresa, idCentroDeTrabajo);
            return listaDeGuias;
        }


        

        /// <summary>
        /// Método que obtiene los empleados y su resultado por seguimiento para las guías 1,2,3.
        /// </summary>
        /// <param name="idEmpresa">Empresa a la que pertenece el usuario</param>
        /// <param name="idCentroDeTrabajo"> Centro de trabajo a la que pertenece el usuario</param>
        /// <param name="idGuia"> Tipo de guía elegida por el usuario.</pamram>
        /// <returns>Lista de empleados</returns>
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtenerSeguimientoPorGuia(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();

            if (validateSessionData(idEmpresa, idCentroDeTrabajo))
            {
                    listaDeEmpleados = new BusIdentificacion().obtenerSeguimientoPorGuiaDeReferencia(idEmpresa, idCentroDeTrabajo,idGuia);
            }
            return listaDeEmpleados;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtenerSeguimientoPorGuiaSindicato(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();

            if (idEmpresa > 0 && idGuia > 0)
            {
                listaDeEmpleados = new BusIdentificacion().obtenerSeguimientoPorGuiaDeReferenciaSindicato(idEmpresa, idCentroDeTrabajo, idGuia);
            }
            return listaDeEmpleados;
        }

        /// <summary>
        /// Método que obtiene los empleados y su resultado por seguimiento para las guías 1,2,3.
        /// </summary>
        /// <param name="idEmleado">Empleado que requiere la informacion</param>
        /// <returns>Lista de resultados dl empleado</returns>
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtenerResultadoGuiasPorTrabajador(int idEmpleado)
        {
            List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();

            if (idEmpleado > 0)
            {
                listaDeEmpleados = new BusIdentificacion().obtenerListaResultadoGuiasPorTrabajador(idEmpleado);
            }
            return listaDeEmpleados;
        }

        /// <summary>
        /// Método que valida que los id de la empresa y el centro de trabajo sean mayres a 1.
        /// <param name="idEmpresa">Empresa a la que pertenece el usuario</param>
        /// <param name="idCentroDeTrabajo"> Centro de trabajo a la que pertenece el usuario</param>
        /// <returns> true si se cumple la condición.</returns>
        private bool validateSessionData(int idEmpresa, int idCentroDeTrabajo)
        {
            return idEmpresa > 0 && idCentroDeTrabajo > 0;
        }
        /// <summary>
        /// Metodo que recibe archivo HTTPContext y lo guarda en base de datos.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public int guardarArchivosSeguimiento()
        {
            try
            {
                HttpRequest requestParams = HttpContext.Current.Request;

                int idEnvio = obtenerIdRequestParametros("idEnvio", requestParams);
                int idGuia = obtenerIdRequestParametros("idGuia", requestParams);
                int archivosSeleccionados = requestParams.Files.Count;

                if (idEnvio > 0 && idGuia > 0 && archivosSeleccionados > 0)
                {
                    if (!guardarArchivosPDF(archivosSeleccionados, requestParams, idGuia, idEnvio)) {
                        guardarArchivosImagen(archivosSeleccionados, requestParams, idGuia, idEnvio);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
            }
            return 0;
               
        }


        /// <summary>
        /// guardarArchivosPDF:
        /// Método que guarda solo los archivos de tipo pdf.
        /// </summary>
        /// <param name="archivosSeleccionados"></param>
        /// <param name="requestParams"></param>
        /// <param name="idGuia"></param>
        /// <param name="idEnvio"></param>
        /// <returns> true si se seleccionaron archiovos pdf</returns>
        private Boolean guardarArchivosPDF(int archivosSeleccionados, HttpRequest requestParams, int idGuia, int idEnvio) {          
            byte[] archivoBinario = null;
            Boolean exitenArchivosPDF = false;
            for (int i = 0; i < archivosSeleccionados; i++)
            {
                string contentType = requestParams.Files[i].ContentType;
                if (contentType.Contains(EXTENSION_ARCHIVO))
                {
                    exitenArchivosPDF = true;
                    using (var lectorBinario = new BinaryReader(requestParams.Files[i].InputStream))
                    {
                        string nombreArchivo = generarNombreArchivo(requestParams);
                        archivoBinario = lectorBinario.ReadBytes(requestParams.Files[i].ContentLength);
                        if (!string.IsNullOrEmpty(nombreArchivo) && archivoBinario.Length > 0)
                        {
                            busIdentificacion.guardarArchivo(archivoBinario, EXTENSION_ARCHIVO, nombreArchivo, idGuia, idEnvio);
                        }
                        lectorBinario.Dispose();

                    }
                }
                  
            }
            return exitenArchivosPDF;
        }


        /// <summary>
        /// guardarArchivosImagen:
        /// Método que guarda un archivo pdf generado apartir de imagenes.
        /// </summary>
        /// <param name="archivosSeleccionados"></param>
        /// <param name="requestParams"></param>
        /// <param name="idGuia"></param>
        /// <param name="idEnvio"></param>
        private void guardarArchivosImagen(int archivosSeleccionados, HttpRequest requestParams, int idGuia, int idEnvio)
        {
            byte[] archivoBinario = obtenerBytesImagenesPdf(archivosSeleccionados, requestParams);
            string nombreArchivo = generarNombreArchivo(requestParams);
            if (!string.IsNullOrEmpty(nombreArchivo) && archivoBinario.Length > 0)
            {
                busIdentificacion.guardarArchivo(archivoBinario, EXTENSION_ARCHIVO, nombreArchivo, idGuia, idEnvio);
            }
        }


        /// <summary>
        /// obtenerIdRequestParametros:
        /// Metodo que obtiene un entero de un HttpRequest.
        /// </summary>
        /// <param name="parametro"></param>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        private int obtenerIdRequestParametros(string parametro, HttpRequest requestParams) {
            return requestParams.Params[parametro] != null ?
                    Convert.ToInt32(requestParams.Params[parametro]) : 0;
        }

        /// <summary>
        /// Recupera conjunto de empleados con un seguimiento.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <param name="idGuia">Identificador de la guia de referencia.</param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<EntDiagnostico> obtenerEmpleadosSeguimiento(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            List<EntDiagnostico> seguimientos = new List<EntDiagnostico>();

            if (validateSessionData(idEmpresa, idCentroDeTrabajo))
            {
                EntEvaluacion evaluacion = serviceNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);

                if (evaluacion != null && evaluacion.idEvaluacion > 0)
                {
                    seguimientos = new BusIdentificacion().obtenerEmpleadosSeguimiento(evaluacion.idEvaluacion, idGuia);
                }
            }

            return seguimientos;
        }

        /// <summary>
        /// ObtenerBytesImagenesPdf:
        /// Metodo que agrega imagenes a un documento pdf. 
        /// </summary>
        /// <param name="archivosSeleccionados">número de archivo seleccionados por el usuario.</param>
        /// <param name="requestParams"> HttpRequest</param>
        /// <returns></returns>
        private byte[] obtenerBytesImagenesPdf(int archivosSeleccionados, HttpRequest requestParams)
        {
            PdfWriter writerPdf;
            Document document;
            Image imageInPdf;
            byte[] byteImagenPdfArray = null;
            byte[] archivoBinario = null;

            using (MemoryStream memoryStream = new System.IO.MemoryStream())
            {
                Rectangle defaultPageSize = PageSize.A4;
                document = new Document(PageSize.A4, 40f, 40f, 40f, 40f);
                writerPdf = PdfWriter.GetInstance(document, memoryStream);

                float anchoDocumento = defaultPageSize.Width - document.RightMargin - document.LeftMargin;
                float alturaDocumento = defaultPageSize.Height - document.TopMargin - document.BottomMargin;

                document.Open();
                for (int i = 0; i < archivosSeleccionados; i++)
                {
                    using (var lectorBinario = new BinaryReader(requestParams.Files[i].InputStream))
                    {
                        archivoBinario = lectorBinario.ReadBytes(requestParams.Files[i].ContentLength);
                        document.NewPage();
                        imageInPdf = ajustarImagenDocumento(archivoBinario, anchoDocumento, alturaDocumento, defaultPageSize);
                        document.Add(imageInPdf);
                        lectorBinario.Close();
                    }
                }
                document.Close();
                byteImagenPdfArray = memoryStream.ToArray();
                writerPdf.Close();
                memoryStream.Close();
               
            }

            return byteImagenPdfArray;

        }


        /// <summary>
        /// AjustarImagenDocumento
        /// Método que ajusta el tamaño de una imagen y la acomoda al centro de la pgina del pdf.
        /// </summary>
        /// <param name="archivoBinario">Imagen en byte[]</param>
        /// <param name="anchoDocumento">Ancho de la página pdf</param>
        /// <param name="alturaDocumento">Alto del la pagina pdf</param>
        /// <param name="defaultPageSize"> Tamaño de hoja</param>
        /// <returns>imagen</returns>
        private Image ajustarImagenDocumento(byte[] archivoBinario, float anchoDocumento,
            float alturaDocumento, Rectangle defaultPageSize)
        {

            Image imageInPdf = Image.GetInstance(archivoBinario);
            float alturaImagen = imageInPdf.ScaledHeight;
            float anchoImagen = imageInPdf.ScaledWidth;
            float porcentajeEscala;

            if (alturaImagen > anchoImagen && alturaImagen > alturaDocumento)
            {
                porcentajeEscala = alturaDocumento / alturaImagen;
                imageInPdf.ScaleAbsolute(anchoImagen * porcentajeEscala, alturaImagen * porcentajeEscala);

            }
            else if (anchoImagen > anchoDocumento)
            {
                porcentajeEscala = anchoDocumento / anchoImagen;
                imageInPdf.ScaleAbsolute(anchoImagen * porcentajeEscala, alturaImagen * porcentajeEscala);
            }
            imageInPdf.SetAbsolutePosition((PageSize.A4.Width - imageInPdf.ScaledWidth) / 2, (PageSize.A4.Height - imageInPdf.ScaledHeight) / 2);

            return imageInPdf;
        }

        /// <summary>
        /// generarNombreArchivo:
        /// Método que genera el nombre a guardar para un archivo pdf.
        /// </summary>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        private string generarNombreArchivo(HttpRequest requestParams)
        {
            string nombreArchivo = "";
            BusNom035 busNom035;
            int idEmpresa = obtenerIdRequestParametros("idEmpresa", requestParams);
            int idCentroDeTrabajo = obtenerIdRequestParametros("idCentroDeTrabajo", requestParams);

            string numeroTrabajador = requestParams.Params["numeroTrabajador"] != null ?
              Convert.ToString(requestParams.Params["numeroTrabajador"]) : "";


            if (idEmpresa > 0 && idCentroDeTrabajo > 0 && !string.IsNullOrEmpty(numeroTrabajador))
            {
                busNom035 = new BusNom035();
                EntEvaluacion evaluacion = busNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
                if (evaluacion != null && evaluacion.idEvaluacion > 0)
                {
                    string fechaActual = DateTime.Now.ToString("ddMMyyyy_HHmmss");
                    int idEvaluacion = evaluacion.idEvaluacion;
                    nombreArchivo = $"{numeroTrabajador}_{idEvaluacion}_{fechaActual}.{EXTENSION_ARCHIVO}";
                }
            }

            return nombreArchivo;
        }

        /// <summary>
        /// ObtenerArchivosPorSeguimiento.
        /// Método que obtiene el archivo PDF que pertenece a un usuario.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <param name="idCentroDeTrabajo"></param>
        /// <param name="idGuia"></param>
        /// <param name="idEnvio"></param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public EntArchivosIdentificacion obtenerArchivosPorSeguimiento(int idEmpresa, int idCentroDeTrabajo, int idGuia,int idEnvio)
        {
            EntArchivosIdentificacion entArchivosIdentificacion = busIdentificacion.obtenerArchivosSeguimiento(idEmpresa,idCentroDeTrabajo,idGuia,idEnvio);                
            return entArchivosIdentificacion;
        }

        /// <summary>
        /// EliminarArchivosSeguimiento
        /// </summary>
        /// <param name="idArchivo"> Id del archivo a eliminar.</param>
        /// <returns> nuemero de filas eliminadas</returns>
        [WebMethod(EnableSession = true)]
        public int eliminarArchivosSeguimiento(int idArchivo)
        {
            int filaEliminada = busIdentificacion.elimarArchivoSeguimiento(idArchivo);

            return filaEliminada;
        }
    }
}
