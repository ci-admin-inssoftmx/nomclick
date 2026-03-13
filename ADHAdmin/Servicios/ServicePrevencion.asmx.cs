using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Services;
using com.inssoftmx.Utils;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServicePrevencion
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServicePrevencion : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private BusPrevencion busPrevencion = new BusPrevencion();
        private BusNom035 busNom035 = new BusNom035();
        [WebMethod(EnableSession = true)]
        public List<EntEmpleado> obtenerListaDeTrabajadores(int idEmpresa, int idCentroDeTrabajo)
        {
            return busPrevencion.obtenerListaDeTrabajadores(idEmpresa, idCentroDeTrabajo);
        }

        [WebMethod(EnableSession = true)]
        public int guardarEventoPrevencion()
        {
            int resultado = 0;
            try
            {

                HttpRequest requestParams = HttpContext.Current.Request;

                EntEvento evento = parsearStringAentidad(requestParams);

                EntEvaluacion evaluacion = busNom035.obtenerEvaluacionEnCurso(evento.idEmpresa, evento.idCentroDeTrabajo);

                log.Info("Inicia el proceso para guardar el evento");

                try
                {
                    int eliminarEvidencia = obtenerIdFromHttpRequest(requestParams, "eliminarEvidencia");
                    int eliminarMaterial = obtenerIdFromHttpRequest(requestParams, "eliminarMaterial");

                    if (eliminarEvidencia == -1)
                    {
                        eliminarDocumento(evento.idEvento, 1, 0, "evidencia");
                    }

                    if (eliminarMaterial == -1)
                    {
                        eliminarDocumento(evento.idEvento, 1, 0, "material");
                    }
                }
                catch (Exception ex)
                {
                    log.Info("Ha ocurrido una exepcion: " + ex.StackTrace);
                }

                if (eventoCorrecto(evaluacion, evento))
                {
                    log.Info("Guardando el evento :" + evento.nombre + " empresa:" + evento.idEmpresa + " centroDeTrabajo:" + evento.idCentroDeTrabajo);
                    evento.idEvaluacion = evaluacion.idEvaluacion;
                    resultado = guardarInformacionEvento(evento, requestParams);

                }
                else {
                    resultado = evaluacion == null ? 8 : resultado;

                    log.Error("Informacion del evento incorrecta evento");
                }

            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

       

        private bool esModificacionDeEvento(EntEvento evento)
        {
            return evento.idEvento > 0;
        }

        private int guardarInformacionEvento(EntEvento evento, HttpRequest requestParams)
        {

            int resultado = 0;

            if (!esModificacionDeEvento(evento))
            {
                log.Info("Guardando el evento :" + evento.nombre + " empresa:" + evento.idEmpresa + " centroDeTrabajo:" + evento.idCentroDeTrabajo);
                int idEventoInsertado = busPrevencion.guardaEventoPrevencion(evento);

                actulizaIPlanAccionRecomendacion(evento, idEventoInsertado,"2");
                actulizaFechaRealizacionPlanAccion(evento, idEventoInsertado);

                if (idEventoInsertado > 0 && evento.tipoAsignacion == 1)
                {
                    resultado = guardaEventoIndividual(evento, requestParams, idEventoInsertado);
                }
                else if (idEventoInsertado > 0 && evento.tipoAsignacion == 2)
                {
                    resultado = guardaEventoGrupal(evento, requestParams, idEventoInsertado);
                }
                else {
                    log.Error("El id del evento no es valido, no se pueden insertar los empleados y los archivos");
                }
            }
            else {
                resultado = actualizaInformacionEvento(evento, requestParams);
            }

            return resultado;
        }

        private void actulizaIPlanAccionRecomendacion(EntEvento evento,int idEventoInsertado, string clave) {
            if (esRecomendacionValida(evento, idEventoInsertado))
            {
              int actualizar = busPrevencion.modificarEstatusRecomendacionPlanAccion(evento,clave);
                if(actualizar == 0){
                    log.Error("No se pudo actulizar el estatus de la recomendacion");
                }
            }
        }

        private void actulizaFechaRealizacionPlanAccion(EntEvento evento, int idEventoInsertado)
        {
            if (esRecomendacionValida(evento, idEventoInsertado) && idEventoInsertado > 0)
            {
                int actualizar = busPrevencion.modificarFechaDeRealizacionPlanAccion(evento);
                if (actualizar == 0)
                {
                    log.Error("No se pudo actulizar la fecha de realizacion de la recomendacion");
                }
            }
        }

        private bool esRecomendacionValida(EntEvento evento,int idEventoInsertado) {
            return evento.idPlanDeAccion > 0 && evento.idRecomendacion > 0
                && !String.IsNullOrEmpty(evento.tipoRecomendacion.Trim());
        }

        private int actualizaInformacionEvento(EntEvento evento, HttpRequest requestParams)
        {

            int resultado = busPrevencion.modificarEventoPrevencion(evento);
            if (resultado > 0)
            {
                resultado = procesoGuardaArchivo(requestParams, evento.idEvento);
                if (evento.tipoAsignacion == 1)
                {
                    resultado = busPrevencion.modificarTrabajadorEventoPrevencion(evento);
                }
                else if (evento.tipoAsignacion == 2)
                {
                   resultado = procesoActualizaEventoGrupal(evento);
                }
            }
            else {
                log.Info("No se puedo actualizar la información del evento");
                resultado = 3;
            }

            return resultado;
        }



        private int procesoActualizaEventoGrupal(EntEvento evento) {
            int resultado = 0;
            foreach (EntGruposPrevencion grupo in evento.grupos)
            {
                grupo.idEvento = evento.idEvento;
                if (grupo.idGrupo > 0)
                {
                    log.Info("No es un nuevo grupo, se procede a actualizar información");
                    resultado = busPrevencion.modificarGruposEvento(grupo);
                    if (resultado > 0)
                    {
                        eiminarTrabajadoresPorGrupo(grupo);
                        insertarTrabajadoresNuevosPorGrupo(grupo, evento.tipoAsignacion);
                        resultado = 1;
                    }
                }
                else {
                    resultado = 1;
                    guardaNuevosGrupos(grupo);
                }
            }
            return resultado;
        }

        private void insertarTrabajadoresNuevosPorGrupo(EntGruposPrevencion grupo, int tipoAsignacion) {

            foreach (EntEmpleado trabajador in grupo.trabajadores)
            {

                try
                {
                    int resultado = busPrevencion.guardarEmpleadoPorEvento(trabajador.IdEmpleado, grupo.idEvento, tipoAsignacion);
                    if (resultado == 0 || resultado == 1 || resultado == -1)
                    {
                        int idTrabajadorGrupo = busPrevencion.guardaTrabajadorPorGrupo(trabajador, grupo.idGrupo);
                        if (idTrabajadorGrupo == 0)
                        {
                            log.Info("Problemas insertando el empleado " + trabajador.IdEmpleado + " en el grupo: " + grupo.idGrupo);
                            resultado = 1;
                        }
                        else {
                            resultado = 1;
                        }
                    }
                    else {
                        log.Error("No se pudo insertar el trabajado en la tabla tb_EventoTrabajador");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Error eliminando trabajadores" + ex.StackTrace);
                }          
            }

        }

        private void eiminarTrabajadoresPorGrupo(EntGruposPrevencion grupo) {
            List<EntEmpleado> empleadosViejos = busPrevencion.obtenerTrabajadoresPorGrupoEvento(grupo.idGrupo);

            foreach (EntEmpleado trabajadorViejo in empleadosViejos)
            {
                try {
                    bool existe = false;
                    foreach (EntEmpleado trabajadorNuevo in grupo.trabajadores)
                    {
                        log.Info("Analizando al trabajador:" + trabajadorViejo.IdEmpleado);
                        if (trabajadorViejo.IdEmpleado == trabajadorNuevo.IdEmpleado)
                        {
                            existe = true;
                            break;
                        }
                    }

                    if (!existe)
                    {
                        log.Info("El trabajador se elimino de la nueva lista del grupo, se procede a eliminar :" + trabajadorViejo.IdEmpleado);
                        busPrevencion.eliminaTrabajadoresPorGrupoEvento(grupo.idGrupo, trabajadorViejo.IdEmpleado, grupo.idEvento);
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Error eliminando trabajadores" + ex.StackTrace);               
                }
            }
        }

        private int  guardaNuevosGrupos(EntGruposPrevencion grupo) {
            int resultado = 0;
            int idGrupo = busPrevencion.guardaGrupo(grupo);
            if (idGrupo > 0 && grupo.trabajadores != null && grupo.trabajadores.Count > 0)
            {
                foreach (EntEmpleado trabajador in grupo.trabajadores)
                {
                    int idTrabajadorGrupo = busPrevencion.guardaTrabajadorPorGrupo(trabajador, idGrupo);
                    if (idTrabajadorGrupo > 0)
                    {
                        resultado = 1;
                    }
                }
            }
            else {
                log.Error("Problemas para insertar nuevos grupos");
                resultado = 0;
            }
            return resultado;
        }

        private int guardaEventoGrupal(EntEvento evento, HttpRequest requestParams, int idEvento)
        {
            int resultado = 0;
            resultado = procesoGuardaArchivo(requestParams, idEvento);
            if (evento != null && evento.grupos != null)
            {
                List<EntGruposPrevencion> gruposPoEvento = evento.grupos;

                foreach (EntGruposPrevencion grupo in gruposPoEvento)
                {
                    grupo.idEvento = idEvento;
                    int idGrupo = busPrevencion.guardaGrupo(grupo);
                    if (idGrupo > 0 && grupo.trabajadores != null && grupo.trabajadores.Count > 0)
                    {
                        foreach (EntEmpleado trabajador in grupo.trabajadores)
                        {
                            resultado = busPrevencion.guardarEmpleadoPorEvento(trabajador.IdEmpleado, idEvento, evento.tipoAsignacion);
                            if (resultado == 1 || resultado == -1)
                            {
                                int idTrabajadorGrupo = busPrevencion.guardaTrabajadorPorGrupo(trabajador, idGrupo);
                                if (idTrabajadorGrupo > 0)
                                {
                                    resultado = 1;
                                }
                            }
                        }
                    }
                    else {
                        log.Info("no se puedo insertar  el grupo");
                    }
                }
            }
            else {
                log.Info("La información de los grupos no es correcta.");
            }

            return resultado;
        }


        private int guardaEventoIndividual(EntEvento evento, HttpRequest requestParams, int idEvento)
        {
            int resultado = 0;
            if (evento.idEmpleado > 0)
            {
                resultado = busPrevencion.guardarEmpleadoPorEvento(evento.idEmpleado, idEvento, evento.tipoAsignacion);
                if (resultado > 0)
                {
                    resultado = procesoGuardaArchivo(requestParams, idEvento);
                }
                else {
                    log.Error("No se pudo guardar el empleado, se procede a borar el evento.");
                    busPrevencion.eliminaEventoGuardado(idEvento);
                }
            }
            else {
                log.Info("No hay empleados");
            }

            return resultado;
        }

        private int procesoGuardaArchivo(HttpRequest requestParams, int idEvento)
        {

            int resultado = guardaArchivosPorEvento(requestParams, idEvento);
            if (resultado > 0)
            {
                log.Info("El archivo se guardo corrcetamente id: " + resultado);
                resultado = 1;
            }
            else {
                resultado = 0;
                busPrevencion.eliminaTrabajadoresPorEvento(idEvento);
                busPrevencion.eliminaEventoGuardado(idEvento);
                log.Info("El archivo se no guardo correctamente, no se guarda el evento");
            }

            return resultado;
        }


        private int guardaArchivosPorEvento(HttpRequest requestParams, int idEvento)
        {
            int resultado = 1;
            string nombreArchivo;
            string nombreArchivoGenerado;
            string nombreTipo;
            byte[] archivoBinario = null;

            int archivosSeleccionados = requestParams.Files.Count;
            if (archivosSeleccionados > 0)
            {

                for (int x = 0; x < archivosSeleccionados; x++)
                {

                    using (var lectorBinario = new BinaryReader(requestParams.Files[x].InputStream))
                    {
                        archivoBinario = lectorBinario.ReadBytes(requestParams.Files[x].ContentLength);
                        nombreArchivo = requestParams.Files[x].FileName;
                        nombreArchivoGenerado = generarNombreArchivo(nombreArchivo);
                        nombreTipo = requestParams.Files.AllKeys[x];
                        if (!string.IsNullOrEmpty(nombreArchivoGenerado))
                        {
                           
                          resultado = busPrevencion.guardaArchivosPorEvento(nombreArchivoGenerado, archivoBinario, idEvento, nombreTipo, nombreArchivo);
                            
                        }
                        else {
                            log.Error("No se puede guardar el archivo porque el nombre no es correcto");
                        }
                    }
                }

            }
            else {
                log.Info("No hay archivos para guardar");
            }
            return resultado;
        }

        private Boolean eventoCorrecto(EntEvaluacion evaluacion, EntEvento evento)
        {
            return evaluacion != null && evaluacion.idEvaluacion > 0 && evento != null;

        }


        /// <summary>
        /// generarNombreArchivo:
        /// Método que genera el nombre a guardar para un archivo pdf.
        /// </summary>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        private string generarNombreArchivo(string nombreArchivo)
        {
            string nombre = null; ;
            string extension = obtenerExtensionArchivo(nombreArchivo);
            string fechaActual = DateTime.Now.ToString("ddMMyyyy_HHmmss");
            if (procedeNombre(extension, nombreArchivo, fechaActual))
            {
                nombre = $"evento_{fechaActual}{extension}";
            }
            else
            {
                log.Error("Problemas para generar el nombre del documento");
            }

            return nombre;
        }

        private bool procedeNombre(string extension, string nombreArchivo, string fechaActual)
        {

            return !string.IsNullOrEmpty(extension) && !string.IsNullOrEmpty(nombreArchivo) && !string.IsNullOrEmpty(fechaActual);
        }
        private string obtenerExtensionArchivo(string nombre)
        {
            return Path.GetExtension(nombre);
        }



        private int obtenerIdFromHttpRequest(HttpRequest requestParams, string parametro)
        {
            int id = 0;
            if (requestParams.Params[parametro] != null)
            {
                id = Convert.ToInt32(requestParams.Params[parametro]);
            }
            return id;

        }


        private EntEvento parsearStringAentidad(HttpRequest requestParams)
        {
            string jsonEvento = "";
            if (requestParams.Params["evento"] != null)
            {
                jsonEvento = requestParams.Params["evento"];
            }
            return JsonTo.entidad<EntEvento>(jsonEvento);

        }


        [WebMethod(EnableSession = true)]
        public List<EntEvento> obtenerPrevenciones(string modulo, int idEmpresa, int idCentroDeTrabajo)
        {
            return busPrevencion.obtenerPrevenciones(modulo, idEmpresa, idCentroDeTrabajo);
        }

        [WebMethod(EnableSession = true)]
        public int bajaPrevencion(int idEventoBaja)
        {
            return busPrevencion.bajaPrevencion(idEventoBaja);
        }


        [WebMethod(EnableSession = true)]
        public EntListasNom035 obtenerListasNom035(int idEmpresa, int idCentroDeTrabajo)
        {
            EntListasNom035 entListasNom035 = null;
            EntEvaluacion entEvaluacion = new BusNom035().obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);
            if (entEvaluacion != null && entEvaluacion.idEvaluacion > 0)
            {
                entListasNom035 = busPrevencion.obtenerListasNom035(entEvaluacion.idEvaluacion);
            }
            return entListasNom035;
        }

        [WebMethod(EnableSession = true)]
        public EntEvento consultaInfoPrevencion(int idPrevencion, int idCentroDeTrabajo, string tipoAcceso)
        {
            //return busPrevencion.consultaInfoPrevencion(idPrevencion);
            EntAccesoUsuarios datosAcceso = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int idEmpleado = datosAcceso.Empleado.IdEmpleado;
            
            EntEvento evento = busPrevencion.consultaInfoPrevencion(idPrevencion, idEmpleado);
            if (evento != null && evento.idEvento > 0)
            {
                int idEvento = evento.idEvento;
                int cumplio = busPrevencion.cumplioEvento(idEvento, idEmpleado, evento.idAsignacion);
                int invitacion = busPrevencion.aceptoInvitacionEvento(idEvento,idEmpleado,evento.idAsignacion);
                invitacion = invitacion > 0 ? 1 : 0;
                cumplio = cumplio > 0 ? 1 : 0;
                // 1 confirmo, 0 no confirmo
                evento.confirmoAsistencia = invitacion;
                evento.cumplioEvento = cumplio;

                List<EntGruposPrevencion> grupos = busPrevencion.consultaGruposPorEvento(idEvento, idCentroDeTrabajo, tipoAcceso, idEmpleado);

                evento.grupos = grupos;
            }


            return evento;
        }


        [WebMethod(EnableSession = true)]
        public bool actualizarEstatusEvento(int idEvento, EntEvento evento)
        {
            bool estatusActualizado = false;
            if (idEvento > 0)
            {
                estatusActualizado = busPrevencion.actualizarEstatusEvento(idEvento);
                if (estatusActualizado) {
                    actulizaIPlanAccionRecomendacion(evento, 0, "3");
                }
            }
            return estatusActualizado;
        }


        
        [WebMethod(EnableSession = true)]
        public EntEvento conusltaInfoRecomendacion(int idPlanAccion,int idRecomendacion,string tipoRecomendacion,
            int idCentroDeTrabajo, string tipoAcceso)
        {
            EntEvento evento = null;
            try
            {
                log.Info("consultando informacion de la recomendacion: ");
                int idEvento = 0;
                //return busPrevencion.consultaInfoPrevencion(idPrevencion);
                EntAccesoUsuarios datosAcceso = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                int idEmpleado = datosAcceso.Empleado.IdEmpleado;

                if ("prevenir".Equals(tipoRecomendacion))
                {
                    idEvento = idRecomendacion;
                }
                else {
                    idEvento = busPrevencion.obtenerIdEvento(idPlanAccion, idRecomendacion, tipoRecomendacion);
                }

                evento = busPrevencion.consultaInfoPrevencion(idEvento, idEmpleado);
                if (evento != null && evento.idEvento > 0)
                {
                    idEvento = evento.idEvento;
                    int cumplio = busPrevencion.cumplioEvento(idEvento, idEmpleado, evento.idAsignacion);
                    int invitacion = busPrevencion.aceptoInvitacionEvento(idEvento, idEmpleado, evento.idAsignacion);
                    invitacion = invitacion > 0 ? 1 : 0;
                    cumplio = cumplio > 0 ? 1 : 0;
                    // 1 confirmo, 0 no confirmo
                    evento.confirmoAsistencia = invitacion;
                    evento.cumplioEvento = cumplio;

                    List<EntGruposPrevencion> grupos = busPrevencion.consultaGruposPorEvento(idEvento, idCentroDeTrabajo, tipoAcceso, idEmpleado);

                    evento.grupos = grupos;
                }

            }
            catch (Exception ex) {
                log.Error("Ha ocurrido una exepcion (conusltaInfoRecomendacion) : " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
           
            return evento;
        }


        

        /// <summary>
        /// Metodo que elimina un grupo de evento
        /// </summary>
        /// <param name="idGrupo"></param>
        /// <returns>No filas eliminadas</returns>
        [WebMethod(EnableSession = true)]
        public int eliminarGrupoEvento(int idGrupo)
        {
            //return busPrevencion.consultaInfoPrevencion(idPrevencion);
            int evento = busPrevencion.eliminarGrupoEvento(idGrupo);
            return evento;
        }

        /// <summary>
        /// Metodo que extra la informacion del evento que se selecciono desde centro de trabajo
        /// </summary>
        /// <param name="idEvento"></param>
        /// <returns>EntEvento</returns>
        [WebMethod(EnableSession = true)]
        public int confirmarAsistencia(int idEvento, string tipoAccion,int tipoAsignacion, string comentarioEvaluacion)
        {
           EntAccesoUsuarios datosAcceso = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
           int idEmpleado = datosAcceso.Empleado.IdEmpleado;

            return busPrevencion.confirmarAsistencia(idEvento, idEmpleado, tipoAccion, tipoAsignacion, comentarioEvaluacion);
        }

        
        [WebMethod(EnableSession = true)]
        public int guardarEvidenciaTrabajadorPrevencion()
        {
            int resultado = 0;
            try
            {

                HttpRequest requestParams = HttpContext.Current.Request;

                EntAccesoUsuarios accesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

                if (accesoUsuario != null)
                {

                    int idEmpleado = accesoUsuario.Empleado.IdEmpleado;
                    int idEvento = obtenerIdFromHttpRequest(requestParams, "idEvento");
                    int countArchivos = requestParams.Files.Count;
                    int eliminarEvidencia = 0;

                    try
                    {
                        eliminarEvidencia = obtenerIdFromHttpRequest(requestParams, "eliminarEvidencia");

                        if (eliminarEvidencia == -1)
                        {
                            eliminarEvidencia = eliminarDocumento(idEvento, 2, idEmpleado, "evidencia");
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Info("Ha ocurrido una exepcion: " + ex.StackTrace);
                    }

                    if (idEmpleado > 0 && idEvento > 0 && countArchivos > 0)
                    {
                        int idArchivo = busPrevencion.existeArchivoEvidenciaTrabajador(idEvento, idEmpleado);

                        byte[] archivoBinario = null;
                        string nombreArchivo = "";
                        string nombreArchivoGenerado = "";
                        string nombreTipo = "";
                        for (int x = 0; x < countArchivos; x++)
                        {

                            using (var lectorBinario = new BinaryReader(requestParams.Files[x].InputStream))
                            {
                                archivoBinario = lectorBinario.ReadBytes(requestParams.Files[x].ContentLength);
                                nombreArchivo = requestParams.Files[x].FileName;
                                nombreArchivoGenerado = generarNombreArchivo(nombreArchivo);
                                nombreTipo = requestParams.Files.AllKeys[x];
                                if (!string.IsNullOrEmpty(nombreArchivoGenerado))
                                {
                                    if (idArchivo > 0)
                                    {
                                        int filas = busPrevencion.actualizaEvidenciaTrabajador(idArchivo, idEvento, idEmpleado, archivoBinario, nombreArchivoGenerado, nombreTipo, nombreArchivo);
                                        resultado = filas > 0 ? 2 : 0;
                                    }
                                    else {
                                        int idArchivoInsertado = busPrevencion.guardaEvidenciaTrabajador(idEvento, idEmpleado, archivoBinario, nombreArchivoGenerado, nombreTipo, nombreArchivo);
                                        resultado = idArchivoInsertado > 0 ? 1 : 0;
                                    }
                                }
                                else {
                                    log.Error("No se puede guardar el archivo porque el nombre no es correcto");
                                }
                            }
                        }
                    } else if (eliminarEvidencia > 0)
                    {
                        resultado = 3;
                    }

                }
                else {
                    log.Error("La sesión del usuario no fue encontrada, no se puede extraer datos");
                }
                
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        [WebMethod(EnableSession = true)]
        public string obtenerDocumento(int idEvento, int tipo, int idEmpleado, string tipoDoc)
        {
            string base64 = string.Empty;
            byte[] bytes = busPrevencion.obtenerArchivoPrevencion(idEvento, tipo, idEmpleado, tipoDoc);

            if (bytes != null && bytes.Length > 0)
            {
                base64 = Convert.ToBase64String(bytes);
            }

            return base64;
        }

        [WebMethod(EnableSession = true)]
        public int eliminarDocumento(int idEvento, int tipo, int idEmpleado, string tipoDoc)
        {
            return busPrevencion.eliminarDocumento(idEvento, tipo, idEmpleado, tipoDoc);
        }
    }

}
