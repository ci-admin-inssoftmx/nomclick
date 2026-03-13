using com.inssoftmx.Entity;
using com.inssoftmx.Business;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Services;
using SelectPdf;
using System.Drawing;
using System.IO;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServicePoliticas
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServicePoliticas : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de Business.
        /// El objetos Business se encargan de referenciar al objeto Data.
        /// </summary>
        protected BusPoliticas busPoliticas = new BusPoliticas();

        /// <summary>
        /// Metodo que da de alta una politica
        /// </summary>
        /// <param name="parametros"></param>
        /// <returns>numero de lineas insertadas</returns>
        [WebMethod(EnableSession = true)]
        public int guardarPolitica(string[] parametros)
        {      
            return busPoliticas.guardaPolitica(obtenerCamposPolitcas(parametros));
        }


        /// <summary>
        /// Método para obtener los valores provenientes de la pantalla políticas.
        /// </summary>
        /// 
        /// <param name="camposPolitica"> Dictionary  que contienen
        /// los valores de la pantalla politicas.</param>
        /// 
        /// <returns>EntPoliticas object</returns>
        public EntPoliticas obtenerCamposPolitcas(string[] parametros)
        {
            EntPoliticas entPoliticas =  new EntPoliticas();
           
            entPoliticas = new EntPoliticas();
            entPoliticas.idEmpresa = Convert.ToInt32(parametros[0]);
            entPoliticas.idCentroDeTrabajo = Convert.ToInt32(parametros[1]);
            entPoliticas.entTipoComunicado = new EntTipoComunicado();
            entPoliticas.entTipoComunicado.idTipoDoc = Convert.ToInt32(parametros[2]);
            entPoliticas.nombreDoc = Convert.ToString(parametros[3]);
            entPoliticas.fechaVigor = Convert.ToString(parametros[4]);
            entPoliticas.fechaVigencia = Convert.ToString(parametros[5]);
            entPoliticas.obligatorio = Convert.ToInt32(parametros[6]);
            entPoliticas.entEstatusProceso = new EntEstatusProceso();
            entPoliticas.entEstatusProceso.idEstatusDoc = Convert.ToInt32(parametros[8]);
            entPoliticas.idDoComp = Convert.ToInt32(parametros[9]);
            entPoliticas.estatus = Convert.ToString(parametros[10]);
            if (!string.IsNullOrEmpty(parametros[7]))
            {
                Byte[] desenriptar = Convert.FromBase64String(parametros[7]);
                entPoliticas.docBinario = desenriptar;
            }
            else
            {
                entPoliticas.docBinario = Encoding.UTF8.GetBytes("");
            }

            return entPoliticas;
        }


        /// <summary>
        /// Metodo que carga los tipos de comunicados
        /// </summary>
        /// <returns>EntTipoComunicado</returns>
        [WebMethod(EnableSession = true)]
        public List<EntTipoComunicado> cargaTipoComunicado()
        {
            return busPoliticas.cargaTipoComunicado();
        }

        /// <summary>
        /// Metodo que carga los estatus del proceso del documento.
        /// </summary>
        /// <returns>EntEstatusProceso</returns>
        [WebMethod(EnableSession = true)]
        public List<EntEstatusProceso> cargarEstatusProcesos()
        {
            return busPoliticas.cargarEstatusProcesos();
        }

        /// <summary>
        /// Metodo que muestra las politicas Activas
        /// </summary>
        /// <returns>List<EntPoliticas></returns>
        [WebMethod(EnableSession = true)]
        public List<EntPoliticas> buscaPoliticasBaja(string[] parametros)
        {
            return busPoliticas.obtenerPoliticasBaja(obtenerCamposPolitcas(parametros));
        }

        /// <summary>
        /// Metodo que muestra las politicas Activas
        /// </summary>
        /// <returns>List<EntPoliticas></returns>
        [WebMethod(EnableSession = true)]
        public List<EntPoliticas> obtenerPoliticasActivasConsulta(string[] parametros)
        {
            return busPoliticas.obtenerPoliticasActivasConsulta(obtenerCamposPolitcas(parametros));
        }

        /// <summary>
        /// Metodo que muestra las politicas Activas he Inactivas
        /// </summary>
        /// <param name="parametros"></param>
        /// <returns>List<EntPoliticas></returns>
        [WebMethod(EnableSession = true)]
        public List<EntPoliticas> obtenerPoliticasConsulta(string[] parametros)
        {
            return busPoliticas.obtenerPoliticasConsulta(obtenerCamposPolitcas(parametros));
        }

        /// <summary>
        /// Metodo que muestra las politicas Activas he Inactivas
        /// </summary>
        /// <param name="parametros"></param>
        /// <returns>List<EntPoliticas></returns>
        [WebMethod(EnableSession = true)]
        public List<EntPoliticas> obtenerPoliticasModificacion(string[] parametros)
        {
            return busPoliticas.obtenerPoliticasModificacion(obtenerCamposPolitcas(parametros));
        }

        /// <summary>
        /// Metodo que inactiva una politica
        /// </summary>
        /// <param name="idDoComp"></param>
        /// <returns>int</returns>
        [WebMethod(EnableSession = true)]
        public int borraPolitica(int idDoComp)
        {
            return busPoliticas.bajaPolitica(idDoComp);
        }

        /// <summary>
        /// Metodo que modifica una politica
        /// </summary>
        /// <param name="idDoComp"></param>
        /// <returns>int</returns>
        [WebMethod(EnableSession = true)]
        public int modificaPolitica(string[] parametros)
        {
            return busPoliticas.modificarPolitica(obtenerCamposPolitcas(parametros));
        }

        /// <summary>
        /// Metodo que retornas las politicas obligatorias y publicadas no leidas para 
        /// el usuario en sesion.
        /// </summary>
        /// <returns>Conjunto de politicas</returns>
        [WebMethod(EnableSession = true)]
        public List<EntPoliticas> obtenerDocsComplementarios()
        {
            List<EntPoliticas> documentos = new List<EntPoliticas>();

            if (Session["UsuarioEmpleado"] != null && Session["tipoAccesoSesion"] != null)
            {
                try
                {
                    EntAccesoUsuarios datosAcceso = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                    string tipoAccesoSesion = (string)Session["tipoAccesoSesion"];

                    if ("Colaborador".Equals(tipoAccesoSesion) || "Staff".Equals(tipoAccesoSesion))
                    {
                        int idEmpleado = datosAcceso.Empleado.IdEmpleado;
                        int idEmpresa = datosAcceso.Empleado.Empresa.IdEmpresa;
                        int idCentroDeTrabajo = 0;

                        if (datosAcceso.Empleado.EntCentroDeTrabajoList != null && datosAcceso.Empleado.EntCentroDeTrabajoList.Count > 0)
                        {
                            idCentroDeTrabajo = datosAcceso.Empleado.EntCentroDeTrabajoList[0].idCentroDeTrabajo;
                        }

                        documentos = busPoliticas.obtenerPoliticasObligatorias(idEmpleado, idEmpresa, idCentroDeTrabajo);
                    }
                } catch(Exception ex)
                {
                    log.Error(this, ex);
                }
            }

            foreach(EntPoliticas documento in documentos)
            {
                if (!string.IsNullOrEmpty(documento.docBinarioStr) && documento.docBinarioStr.Contains("html"))
                {
                    documento.docBinarioStr = generarBase64Pdf(documento.docBinarioStr);
                }
            }

            return documentos;
        }

        private string generarBase64Pdf(string plantilla)
        {
            string base64 = "";
            string baseUrl = "";
            int margen = 10;

            try
            {
                HtmlToPdf convertir = new HtmlToPdf();

                convertir.Options.PdfPageSize = PdfPageSize.A4;
                convertir.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
                convertir.Options.MarginTop = margen;
                convertir.Options.MarginBottom = margen;

                PdfDocument pdfDoc = convertir.ConvertHtmlString(plantilla, baseUrl);

                byte[] binario = pdfDoc.Save();

                base64 = Convert.ToBase64String(binario);

                pdfDoc.Close();
            } catch(Exception ex)
            {
                log.Error(this, ex);
            }

            return base64;
        }

        /// <summary>
        /// Metodo que registra la lectura del documento complementario.
        /// </summary>
        /// <param name="idDoComp">Identificador del documento leido.</param>
        /// <param name="clave">Identificador del estatus, 1 Leido, 4 Leido y Aceptado.</param>
        /// <returns>Digito entero</returns>
        [WebMethod(EnableSession = true)]
        public int guardarLecturaPorDoc(int idDoComp, int clave)
        {
            int resultado = 0;

            if (Session["UsuarioEmpleado"] != null) { 
                try
                {
                    EntAccesoUsuarios datosAcceso = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                    int idEmpleado = datosAcceso.Empleado.IdEmpleado;

                    resultado = busPoliticas.guardarLecturaPorDoc(idDoComp, idEmpleado, clave);
                } catch (Exception ex)
                {
                    log.Error(this, ex);
                }
            }

            return resultado;
        }

        /// <summary>
        /// Recupera la politica por el id del documento.
        /// </summary>
        /// <param name="idDoComp">Identificador del documento.</param>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public EntPoliticas obtenerPolitica(int idDoComp, int idEmpresa)
        {
            EntPoliticas documento = new EntPoliticas();
            int idEmpresaSesion = new MasterService().obtenerIdEmpresaSesion();

            if (idDoComp > 0)
            {
                idEmpresa = idEmpresa > 0 ? idEmpresa : idEmpresaSesion;
                documento = busPoliticas.obtenerPolitica(idDoComp, idEmpresa);

                if (!string.IsNullOrEmpty(documento.docBinarioStr) && documento.docBinarioStr.Contains("html"))
                {
                    documento.docBinarioStr = generarBase64Pdf(documento.docBinarioStr);
                }
            }

            return documento;
        }
    }

}
