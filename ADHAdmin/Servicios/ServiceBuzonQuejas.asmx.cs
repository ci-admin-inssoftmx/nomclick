using com.inssoftmx.Entity;
using com.inssoftmx.Business;
using System.Web.Services;
using System.Collections.Generic;
using com.inssoftmx.Utils;
using System;
using System.Web;
using System.IO;
using System.Configuration;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceBuzonQuejas
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceBuzonQuejas : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Constante EXTENSION_ARCHIVO.
        /// </summary>
        private string extensionArchivo = "pdf";

        private BusBuzonDeQuejas busBuzonDeQuejas = new BusBuzonDeQuejas();

        /// <summary>
        /// Metodo que retorna el conjunto de clasificaciones de denuncias.
        /// </summary>
        /// <returns>Conjunto de clasificaciones de denuncias.</returns>
        [WebMethod]
        public List<EntClasificacionDenuncia> obtenerClasificacionDenuncia()
        {
            return busBuzonDeQuejas.obtenerClasificacionDenuncia();
        }

        /// <summary>
        /// Metodo que retorna el conjunto de estatus de denuncias.
        /// </summary>
        /// <returns>Conjunto de estatus de denuncias.</returns>
        [WebMethod]
        public List<EntCatValores> obtenerEstatusDenuncia()
        {
            return busBuzonDeQuejas.obtenerEstatusDenuncia();
        }

        /// <summary>
        /// Metodo que retorna el conjunto de estatus de denuncias.
        /// </summary>
        /// <returns>Entidad respuesta.</returns>
        [WebMethod]
        public EntRespuesta cambiarEstatusTicket(string ticket, int idEstatus)
        {
            return busBuzonDeQuejas.cambiarEstatusTicket(ticket, idEstatus);
        }

        

        /// <summary>
        /// Metodo que recibe archivo HTTPContext y lo guarda en base de datos.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public EntRespuesta guardarBuzonQueja()
        {
            EntRespuesta respuesta = new EntRespuesta();
            HttpRequest requestParams = HttpContext.Current.Request;
            EntBuzonDeQuejas queja = new EntBuzonDeQuejas();
            EntClasificacionDenuncia clasificacion = new EntClasificacionDenuncia();
            EntAccesoUsuarios accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            queja.ticket = new UtTicketBuzon().generar();
            queja.idEmpleado = accesoUsuario.Empleado.IdEmpleado;
            queja.comoSeDioCuenta = obtenerRequestParametro("comoSeDioCuenta", requestParams);
            queja.personasInvlucradas = obtenerRequestParametro("personasInvlucradas", requestParams);
            queja.dondeSucedieronHechos = obtenerRequestParametro("dondeSucedieronHechos", requestParams);
            queja.direccionHechos = obtenerRequestParametro("direccionHechos", requestParams);
            queja.descripcionOcurrido = obtenerRequestParametro("descripcionOcurrido", requestParams);
            queja.fechaInicioHechos = obtenerFechaRequestParametro("fechaInicioHechos", requestParams);
            queja.fechaFinHechos = obtenerFechaRequestParametro("fechaFinHechos", requestParams);
            queja.entClasificacionDenuncia = clasificacion;
            queja.entClasificacionDenuncia.idClasificacionDenuncia = obtenerIdRequestParametros("idClasificacionDenuncia", requestParams);

            int archivosSeleccionados = requestParams.Files.Count;
            respuesta = guardarQuejayArchivos(archivosSeleccionados, requestParams, queja);
            respuesta.ticket = queja.ticket;

            return respuesta;
        }

        /// <summary>
        /// Metodo que recibe archivo HTTPContext y lo guarda en base de datos.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public EntRespuesta guardarBuzonQuejaSeguimiento()
        {
            EntRespuesta respuesta = new EntRespuesta();
            HttpRequest requestParams = HttpContext.Current.Request;
            EntSeguimientoQueja seguimiento = new EntSeguimientoQueja();
            seguimiento.ticket = obtenerRequestParametro("ticket", requestParams);
            seguimiento.titulo = obtenerRequestParametro("titulo", requestParams);
            seguimiento.seguimiento = obtenerRequestParametro("seguimiento", requestParams);
           
            int archivosSeleccionados = requestParams.Files.Count;
            
            respuesta = guardarQuejayArchivosSeguimiento(archivosSeleccionados, requestParams, seguimiento);
            return respuesta;
        }

        /// <summary>
        /// obtenerIdRequestParametros:
        /// Metodo que obtiene un string de un HttpRequest.
        /// </summary>
        /// <param name="parametro"></param>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        private string obtenerRequestParametro(string parametro, HttpRequest requestParams)
        {
            return requestParams.Params[parametro] != null ?
                    Convert.ToString(requestParams.Params[parametro]) : "";
        }

        /// <summary>
        /// obtenerIdRequestParametros:
        /// Metodo que obtiene un entero de un HttpRequest.
        /// </summary>
        /// <param name="parametro"></param>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        private int obtenerIdRequestParametros(string parametro, HttpRequest requestParams)
        {
            return requestParams.Params[parametro] != null ?
                    Convert.ToInt32(requestParams.Params[parametro]) : 0;
        }
        /// <summary>
        /// obtenerFechaRequestParametro:
        /// Metodo que obtiene una fecha de un HttpRequest.
        /// </summary>
        /// <param name="parametro"></param>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        private DateTime obtenerFechaRequestParametro(string parametro, HttpRequest requestParams)
        {
            return requestParams.Params[parametro] != null ?
                   Convert.ToDateTime(Convert.ToString(requestParams.Params[parametro])) : DateTime.Now;
        }
        private EntRespuesta guardarQuejayArchivos(int archivosSeleccionados, HttpRequest requestParams, EntBuzonDeQuejas queja)
        {
            EntRespuesta resultadoGuardaQueja = new EntRespuesta();
            resultadoGuardaQueja = busBuzonDeQuejas.guardaQueja(queja);
            if (!resultadoGuardaQueja.esExcepcion)
            {
                if (resultadoGuardaQueja.respuesta && archivosSeleccionados > 0)
                {
                    byte[] archivoBinario = null;
                    for (int i = 0; i < archivosSeleccionados; i++)
                    {
                        using (var lectorBinario = new BinaryReader(requestParams.Files[i].InputStream))
                        {
                            extensionArchivo = requestParams.Files[i].FileName.Split(new char[] { '.' })[1];
                            string nombreArchivo = generarNombreArchivo(queja.ticket, i.ToString());// se puede enviar solo dos identificadores
                            archivoBinario = lectorBinario.ReadBytes(requestParams.Files[i].ContentLength);
                            if (!string.IsNullOrEmpty(nombreArchivo) && archivoBinario.Length > 0)
                            {
                                resultadoGuardaQueja = busBuzonDeQuejas.guardaArchivosQueja(archivoBinario, extensionArchivo, nombreArchivo, queja.ticket);
                            }
                            lectorBinario.Dispose();

                        }
                    }
                }
            }
            return resultadoGuardaQueja;

        }
        private EntRespuesta guardarQuejayArchivosSeguimiento(int archivosSeleccionados, HttpRequest requestParams, EntSeguimientoQueja seguimiento)
        {
            EntRespuesta resultadoGuardaSeguimiento = new EntRespuesta();
            resultadoGuardaSeguimiento = busBuzonDeQuejas.guardaSeguimiento(seguimiento);
            int idSeguimiento = resultadoGuardaSeguimiento.idSeguimiento;
            if (!resultadoGuardaSeguimiento.esExcepcion)
            {
                if (resultadoGuardaSeguimiento.respuesta && archivosSeleccionados > 0)
                {
                    byte[] archivoBinario = null;
                    for (int i = 0; i < archivosSeleccionados; i++)
                    {
                        using (var lectorBinario = new BinaryReader(requestParams.Files[i].InputStream))
                        { 
                            extensionArchivo = obtenerExtensionArchivo(requestParams.Files[i].FileName);
                            string nombreArchivo = generarNombreArchivo(idSeguimiento.ToString(), i.ToString());// se puede enviar solo dos identificadores
                            archivoBinario = lectorBinario.ReadBytes(requestParams.Files[i].ContentLength);
                            if (!string.IsNullOrEmpty(nombreArchivo) && archivoBinario.Length > 0)
                            {
                                resultadoGuardaSeguimiento = busBuzonDeQuejas.guardaArchivosQuejaSeguimientos(archivoBinario, extensionArchivo, nombreArchivo, idSeguimiento);
                            }
                            lectorBinario.Dispose();

                        }
                    }
                }
            }
            return resultadoGuardaSeguimiento;

        }
        private string obtenerExtensionArchivo(string nombre)
        {
            return Path.GetExtension(nombre);
        }

        /// <summary>
        /// generarNombreArchivo:
        /// Método que genera el nombre a guardar para un archivo pdf.
        /// </summary>
        /// <param name="identificadorUno">puede ser id empleado, ticket, idEvaluacion, guia </param>
        /// <param name="identificadorDos">puede ser id empleado, ticket, idEvaluacion, guia </param>
        /// <returns></returns>
        private string generarNombreArchivo(string identificadorUno, string identificadorDos)
        {
            string nombreArchivo = "";
            if (!string.IsNullOrEmpty(identificadorUno) && !string.IsNullOrEmpty(identificadorDos))
            {
                string fechaActual = DateTime.Now.ToString("ddMMyyyy_HHmmss");
                nombreArchivo = $"{identificadorUno}_{identificadorDos}_{fechaActual}.{extensionArchivo}";
            }
            return nombreArchivo;
        }

        /// <summary>
        /// Metodo para obtener informacion para las tablas en base de datos.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<EntBuzonDeQuejas> obtenerQuejas()
        {
            EntAccesoUsuarios accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            string tipoAccesoSesion = (string)Session["tipoAccesoSesion"];
            int idEmpleado = accesoUsuario.Empleado.IdEmpleado;
            EntCentroDeTrabajo entCentroDeTrabajo = new MasterService().obtenerSesionCentroDeTrabajo(idEmpleado);
            return busBuzonDeQuejas.obtenerQuejas(tipoAccesoSesion, idEmpleado, entCentroDeTrabajo.idCentroDeTrabajo);
        }

        /// <summary>
        /// Metodo que recibe archivo HTTPContext y lo guarda en base de datos.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public EntBuzonDeQuejas obtenerInfoTicket(string ticket)
        {
            return busBuzonDeQuejas.obtenerInfoTicket(ticket);
        }

        /// <summary>
        /// Metodo que recibe ticket para contabilizar los archivos por qureja
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<int> contadorArchivosQueja(string ticket)
        {
            return busBuzonDeQuejas.contadorArchivosQueja(ticket);
        }

        /// <summary>
        /// Metodo que recibe idSeguimiento para contabilizar los archivos por seguimiento
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<int> contadorArchivosSeguimiento(string idSeguimiento)
        {
            return busBuzonDeQuejas.contadorArchivosSeguimiento(idSeguimiento);
        }

        ///// <summary>
        ///// Metodo que recibe el ticketpara descargar sus archivos.
        ///// </summary>
        ///// <returns></returns>
        //[WebMethod(EnableSession = true)]
        //public void descargarArchivosQuejas(string ticket)
        //{
        //    EntArchivosBuzonQueja> archivos = new List<EntArchivosBuzonQueja>();
        //    archivos = busBuzonDeQuejas.obtenerArchivosTicket(ticket);

        //    foreach(EntArchivosBuzonQueja archivo in archivos)
        //    {
        //        HttpResponse Response = Context.Response;
        //        Response.ClearContent();
        //        Response.ContentType = "application/pdf";
        //        Response.AddHeader("Content-Disposition", "inline; filename=");
        //        Response.BinaryWrite(archivo.binario);
        //    }

        //}

        /// <summary>
        /// Metodo que obtiene el valor si es o no obligatorio el archivo de buzon de quejas.
        /// </summary>
        /// <returns>0,1.</returns>
        [WebMethod(EnableSession = true)]
        public int esArchivoBuzonObligatorio()
        {
            return Convert.ToInt16(ConfigurationManager.AppSettings["esArchivoBuzonObligatorio"].ToString());
        }

        /// <summary>
        /// Metodo que guarda archivos y campos de buzon de quejas
        /// </summary>
        /// <returns>Conjunto de clasificaciones de denuncias.</returns>
        [WebMethod]
        public void guardarArchivoBuzonDeQuejas()
        {
            try
            {
                byte[] archivoBinario = null;
                HttpRequest requestParams = HttpContext.Current.Request;

                int countArchivos = requestParams.Files.Count;

                if (countArchivos > 0)
                {
                    for (int x = 0; x < countArchivos; x++)
                    {

                        using (var lectorBinario = new BinaryReader(requestParams.Files[x].InputStream))
                        {
                            archivoBinario = lectorBinario.ReadBytes(requestParams.Files[x].ContentLength);                                                                                
                        }

                        //El siguiente código renderiza en una ruta físia el archivo binario, si se renderiza bien el binario es correcto.

                        /*var path = @"C:\Users\jorge.hernandez\Documents\NOM-035\" + requestParams.Files[x].FileName;
                        var fs = new BinaryWriter(new FileStream(path,
                                FileMode.Create, FileAccess.Write));
                        fs.Write(archivoBinario);
                        fs.Close();*/
                    }

                }
                else {
                    log.Info("No se encontraron archivos para procesar");
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
            }

        }

        

    }
}
