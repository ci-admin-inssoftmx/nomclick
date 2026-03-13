using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServiceNotaEvolucion
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceNotaEvolucion : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        /*
         * Metodo que da de alta una nota de evolucion
         * @params recibe los datos que vienen del formulario
         * @return regresa el numero de a nota medica 
         */
        [WebMethod(EnableSession = true)]
        public int agregarNotaEvolucion(string[] parametros)
        {
            EntEmpleado Empleado = validaSesionEntidadEmpleado();

            if (Empleado != null)
                return new BusEvolucionMedica().AltaNotaMedicaEvolucion(GetEntidadNotaMedicaEvolucion(parametros), Empleado);

            return 0;
        }

        [WebMethod(EnableSession = true)]
        public int actualizaNotaEvolucion(string[] parametros)
        {
            EntEmpleado Empleado = validaSesionEntidadEmpleado();

            if (Empleado != null)
                return new BusEvolucionMedica().ModificacionNotaMedicaEvolucion(GetEntidadNotaMedicaEvolucion(parametros), Empleado.IdEmpleado);

            return 0;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEvolucionMedica> ConsultarNotaEvolucion()
        {
            List<EntEvolucionMedica> listNotas = null;
            EntEmpleado entEmpleado = validaSesionEntidadEmpleado();

            if (entEmpleado != null)
            {
                listNotas = new BusEvolucionMedica().ObtenerListaConsultasMedicas(entEmpleado.IdEmpleado);
            }

            return listNotas;
        }

        [WebMethod(EnableSession = true)]
        public List<EntEvolucionMedica> ConsultarModificacionNotaEvolucion()
        {
            EntEmpleado entEmpleado = validaSesionEntidadEmpleado();
            List<EntEvolucionMedica> listNotas = null;

            if (entEmpleado != null)
            {
                listNotas = new BusEvolucionMedica().ObtenerListaConsultasMedicas(entEmpleado.IdEmpleado);
            }

            return listNotas;
        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado ConsultarInfoNotaEvolucion()
        {
            EntEmpleado Colaborador = validaSesionEntidadEmpleado();
            EntEmpleado Empleado = null;
            if (Colaborador != null)
            {
                Empleado = new BusEmpleado().ObtenerEmpleado(Colaborador.IdEmpleado);
            }

            return Empleado;
        }

        [WebMethod(EnableSession = true)]
        public EntEvolucionMedica ObtenerConsultaPorId(int IdEvolucionMedica)
        {
            EntEvolucionMedica ConsultaMedica = new BusEvolucionMedica().ObtenerConsultaPorId(IdEvolucionMedica);

            return ConsultaMedica;
        }

        [WebMethod(EnableSession = true)]
        public string getArchivoPdfConsultaEvolucion(int idEvolucionMedica)
        {
            return new BusEvolucionMedica().getArchivoPdfConsultaEvolucion(idEvolucionMedica); ;
        }

        [WebMethod(EnableSession = true)]
        public List<EntCatTipoAtencionMedica> ObtenerTipoAtencionMedica()
        {
            return new BusCatTipoAtencionMedica().ObtenerTipoAtencionMedica();
        }


        private EntEvolucionMedica GetEntidadNotaMedicaEvolucion(string[] parametros)
        {
            CultureInfo cultureMex = new CultureInfo("es-MX");
            EntEvolucionMedica Consulta = new EntEvolucionMedica();
            EntEmpleado EntEmpleado = validaSesionEntidadEmpleado();
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            Consulta.Empleado = new EntEmpleado();
            Consulta.Empleado.IdEmpleado = EntEmpleado.IdEmpleado;
            Consulta.EdadEmpleado = Convert.ToInt32(parametros[1]);
            Consulta.AntiguedadEmpresa = parametros[2];
            Consulta.AntiguedadPuesto = "Pendiente";
            Consulta.UnidadOperativaEmpleado = new EntCatLugaresTrabajo();
            Consulta.UnidadOperativaEmpleado.IdCatLugarTrabajo = int.Parse(parametros[4]);
            Consulta.PuestoEmpleado = new EntCatNivelesEmpresa();
            Consulta.PuestoEmpleado.IdCatNivel = int.Parse(parametros[5]);
            Consulta.ImpresionDiagnostica = parametros[6];
            Consulta.FechaAtencion = Convert.ToDateTime(parametros[7]);
            Consulta.AtencionMedica = new EntCatTipoAtencionMedica();
            Consulta.Medico = new EntEmpleado();
            Consulta.Medico.IdEmpleado = int.Parse(parametros[8]);
            Consulta.Subjetivo = parametros[9];
            Consulta.Objetivo = parametros[10];
            Consulta.Evaluacion = parametros[11];
            Consulta.PlanEvolucion = parametros[12];
            Consulta.Incapacidad = int.Parse(parametros[13]);
            Consulta.AtencionMedica.IdCatTipoAtencionMedica = Convert.ToInt32(parametros[3]);
            Consulta.Observaciones = parametros[14];
            if(parametros[15]  != null)
            {
                Consulta.archivoPdf = Convert.FromBase64String(parametros[15]);
            }
            else
            {
                Consulta.archivoPdf = Convert.FromBase64String("");
            }

            if(parametros[16] == "" || parametros[16] == null)
            {
                Consulta.ProximaConsulta = Convert.ToDateTime("01/01/2015 07:00");
            }
            else
            {
                Consulta.ProximaConsulta = Convert.ToDateTime(parametros[16], cultureMex);
            }
            Consulta.IdEvolucionMedica = int.Parse(parametros[17]);
            Consulta.entTipoConsulta = new EntTipoConsulta();
            Consulta.entTipoConsulta.idTipoConsulta = Convert.ToInt32(parametros[18]);
            Consulta.entGrupoEnfermedades = new EntGrupoEnfermedades();
            Consulta.entGrupoEnfermedades.idGrupoEnfermedad = Convert.ToInt32(parametros[19]);
            Consulta.Extension = parametros[20];
            return Consulta;
        }

        /*
         * Metodo que valida que la sesion del colaborador este activa 
         */
        private EntEmpleado validaSesionEntidadEmpleado()
        {
            EntEmpleado entEmpleado = null;
            if (Session["ListaColaborador"] != null)
            {
                return (EntEmpleado)Session["ListaColaborador"];
            }

            return entEmpleado;
        }

        /*
         * Metodo trae grupo de enfermedades
         */
        [WebMethod(EnableSession = true)]
        public List<EntGrupoEnfermedades> cargaGrupoEnfermedades()
        {
            return new BusCatTipoAtencionMedica().obtenerGrupoEnfermedades();
        }

        /*
        * Metodo trae tipo de consultas
        */
        [WebMethod(EnableSession = true)]
        public List<EntTipoConsulta> cargaTipoConsulta()
        {
            return new BusCatTipoAtencionMedica().obtenerTipoConsulta();
        }


        [WebMethod(EnableSession = true)]
        public int ingresaArchivoNE(string fragmento, string esUltimoFragmento, int idFichaMedica, int idTipoAuxiliar, string tipoArchivo)
        {
            EntEvolucionMedica Consulta = new EntEvolucionMedica();
            EntAuxiliaresDiagnosticoArchivo entArchivo = new EntAuxiliaresDiagnosticoArchivo();
            int lineasAfectadas = 0;
            int delete = 0;
            string archivo = "";

            if (esUltimoFragmento != "True")
            {
                int lineafectada = new BusEvolucionMedica().insertChunkNE(fragmento, idFichaMedica, idTipoAuxiliar);
            }
            else
            {
                try
                {
                    List<String> listChunked = new BusEvolucionMedica().getChunkedNEE(idFichaMedica, idTipoAuxiliar);

                    foreach (string chunk in listChunked)
                    {
                        archivo += chunk;
                    }
                    archivo += fragmento;
                    Consulta.archivoPdf = Convert.FromBase64String(archivo);
                    Consulta.Extension = tipoArchivo;
                    Consulta.IdEvolucionMedica = idFichaMedica;
                    lineasAfectadas = new BusEvolucionMedica().insertArchivoNE(Consulta);
                    delete = new BusEvolucionMedica().deleteChunkedArchivosNE(idFichaMedica, idTipoAuxiliar);

                }
                catch (Exception ex)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                }
            }
            return lineasAfectadas;
        }

        /// <summary>
        /// Metodo que recibe archio en HTTPContext
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public int ingresaArchivoNotaEvolucion()
        {
            String IdEvolucionMedica = HttpContext.Current.Request.Params["IdEvolucionMedica"] ?? "0";
            int lineasAfectadas = 0;
            int numArchivos = HttpContext.Current.Request.Files.Count;
            if (numArchivos > 0)
            {
                try
                {
                    for (int i = 0; i < numArchivos; i++)
                    {
                        EntAuxiliaresDiagnosticoArchivo entArchivo = new EntAuxiliaresDiagnosticoArchivo();
                        byte[] Archivo;
                        string sNombreArchivo = HttpContext.Current.Request.Files[i].FileName;
                        using (var lectorBinario = new BinaryReader(HttpContext.Current.Request.Files[i].InputStream))
                        { Archivo = lectorBinario.ReadBytes(HttpContext.Current.Request.Files[i].ContentLength); }
                        string NombreArchivo = sNombreArchivo.Replace(Path.GetExtension(sNombreArchivo), "");
                        string Extension = (HttpContext.Current.Request.Files[i].ContentType);
                        lineasAfectadas += new BusEvolucionMedica().ingresaArchivoNotaEvolucion(Archivo,Extension,NombreArchivo,IdEvolucionMedica);
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                }
            }
            return lineasAfectadas;
        }

        /// <summary>
        /// Metodo para consultar configuraciones generales de Nota de evolucion
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public string ConfiguracionesGenerales()
        {
            JavaScriptSerializer seralizador = new JavaScriptSerializer();
            return seralizador.Serialize(new BusEvolucionMedica().ConfiguracionesGenerales());
        }

    }
}
