using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Services;
using System.Configuration;
using System.Threading;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceCargaMasiva
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceCargaMasiva : System.Web.Services.WebService
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /* Constantes de tipos de movimientos */
        private const string CONST_ALTA = "A";
        private const string CONST_BAJA = "B";
        private const string CONST_CAMBIO = "C";

        /* Contantes del los encabezados. */
        private const string CONST_TIPO_MOV = "Tipo de Movimiento";
        private const string CONST_EMPRESA_CORP = "Empresa Corporativa";
        private const string CONST_EMPRESA = "Empresa";
        private const string CONST_SUB_EMPRESA = "Sub-empresa";
        private const string CONST_CT = "Centro de trabajo";
        private const string CONST_NUM_TRABAJADOR = "Número del trabajador";
        private const string CONST_AP = "Apellido paterno";
        private const string CONST_AM = "Apellido materno";
        private const string CONST_NOMBRES = "Nombre(s)";
        private const string CONST_GENERO = "Género";
        private const string CONST_FEC_NACIMIENTO = "Fecha de nacimiento";
        private const string CONST_EST_CIVIL = "Estado civil";
        private const string CONST_NIV_ESTUDIOS = "Nivel de estudios";
        private const string CONST_SEGMENTO = "Segmento";
        private const string CONST_PUESTO = "Puesto";
        private const string CONST_AREA = "Área";
        private const string CONST_TIPO_PUESTO = "Tipo de puesto";
        private const string CONST_TIPO_CONTRA = "Tipo de contratación";
        private const string CONST_TIPO_PERSONAL = "Tipo de personal";
        private const string CONST_TMP_PUESTO = "Tiempo en el puesto actual";
        private const string CONST_TMP_EXPERIENCIA = "Tiempo de experiencia laboral";
        private const string CONST_TIPO_JORNADA = "Tipo de jornada de trabajo";
        private const string CONST_ROTACION = "Realiza rotación de turnos";
        private const string CONST_FEC_ALTA = "Fecha alta empresa";
        private const string CONST_TIPO_TRABAJADOR = "Tipo de trabajador";
        private const string CONST_LUGAR_NACIMIENTO = "Lugar de nacimiento";
        private const string CONST_NACIONALIDAD = "Nacionalidad";
        private const string CONST_CURP = "CURP";
        private const string CONST_RFC = "RFC";
        private const string CONST_TEL_PARTICULAR = "Teléfono particular";
        private const string CONST_TEL_OFICINA = "Teléfono oficina";
        private const string CONST_EXT_OFICINA = "Extensión oficina";
        private const string CONST_RELIGION = "Religión";
        private const string CONST_CEDULA = "Cédula profesional";
        private const string CONST_CELULAR = "Celular";
        private const string CONST_CORREO = "Correo";
        private const string CONST_CALLE = "Calle";
        private const string CONST_NUMERO = "Número";
        private const string CONST_CP = "CP";
        private const string CONST_COLONIA = "Colonia";
        private const string CONST_ERRORES = "Errores";

        /// <summary>
        /// Variable que contiene los encabezados el archivo de carga.
        /// </summary>
        private object[] CONST_ENCABEZADOS = { CONST_TIPO_MOV, CONST_EMPRESA, CONST_SUB_EMPRESA, CONST_CT, CONST_NUM_TRABAJADOR,
            CONST_AP, CONST_AM, CONST_NOMBRES, CONST_GENERO, CONST_FEC_NACIMIENTO, CONST_EST_CIVIL, CONST_NIV_ESTUDIOS,
            CONST_SEGMENTO, CONST_PUESTO, CONST_AREA, CONST_TIPO_PUESTO, CONST_TIPO_CONTRA, CONST_TIPO_PERSONAL,
            CONST_TMP_PUESTO, CONST_TMP_EXPERIENCIA, CONST_TIPO_JORNADA, CONST_ROTACION, CONST_FEC_ALTA, CONST_TIPO_TRABAJADOR,
            CONST_LUGAR_NACIMIENTO, CONST_NACIONALIDAD, CONST_CURP, CONST_RFC, CONST_TEL_PARTICULAR, CONST_TEL_OFICINA,
            CONST_EXT_OFICINA, CONST_RELIGION, CONST_CEDULA, CONST_CELULAR, CONST_CORREO, CONST_CALLE, CONST_NUMERO, CONST_CP, CONST_COLONIA };

        private object[] CONST_ENCABEZADOS_CORP = { CONST_TIPO_MOV, CONST_EMPRESA_CORP, CONST_EMPRESA, CONST_CT, CONST_NUM_TRABAJADOR,
            CONST_AP, CONST_AM, CONST_NOMBRES, CONST_GENERO, CONST_FEC_NACIMIENTO, CONST_EST_CIVIL, CONST_NIV_ESTUDIOS,
            CONST_SEGMENTO, CONST_PUESTO, CONST_AREA, CONST_TIPO_PUESTO, CONST_TIPO_CONTRA, CONST_TIPO_PERSONAL,
            CONST_TMP_PUESTO, CONST_TMP_EXPERIENCIA, CONST_TIPO_JORNADA, CONST_ROTACION, CONST_FEC_ALTA, CONST_TIPO_TRABAJADOR,
            CONST_LUGAR_NACIMIENTO, CONST_NACIONALIDAD, CONST_CURP, CONST_RFC, CONST_TEL_PARTICULAR, CONST_TEL_OFICINA,
            CONST_EXT_OFICINA, CONST_RELIGION, CONST_CEDULA, CONST_CELULAR, CONST_CORREO, CONST_CALLE, CONST_NUMERO, CONST_CP, CONST_COLONIA };

        private bool validarMultipleMovimiento;

        /// <summary>
        /// Determina si la instancia es de tipo sindicato.
        /// </summary>
        bool esInstanciaSindicato = new MasterService().esInstanciaSindicato();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusCargaMasiva.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusCargaMasiva busCargaMasiva = new BusCargaMasiva();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusNom035.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusNom035 busNom035 = new BusNom035();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusNom035.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusEmpresas busEmpresas = new BusEmpresas();

        /// <summary>
        /// Mantiene el conjunto de validaciones de los campos del archivo de carga.
        /// </summary>
        private List<EntValidacionesCampo> validacionesCampos;

        /// <summary>
        /// Mantiene el conjunto de referencias a los catalogos de los campos del archivo de carga.
        /// </summary>
        private List<Dictionary<string, string>> referenciasCatalogosCampos;

        /// <summary>
        /// Mantiene el conjunto de catalogos.
        /// </summary>
        private Dictionary<string, object> catalogosAlmacenados;

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceCentroDeTrabajo.
        /// </summary>
        private ServiceCentroDeTrabajo serviceCentroDeTrabajo = new ServiceCentroDeTrabajo();

        /// <summary>
        /// Nivel organizacionales prederminados.
        /// </summary>
        private string[] nivelesPredeterminados = { CONST_SEGMENTO, CONST_AREA, CONST_PUESTO };

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServicePersonalEmpresa.
        /// </summary>
        private ServicePersonalEmpresa servicePersonalEmpresa = new ServicePersonalEmpresa();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceUsuarios.
        /// </summary>
        private ServiceUsuarios serviceUsuarios = new ServiceUsuarios();

        /// <summary>
        /// Mantiene el numero consecutivo del homonimo para el usuario de acceso.
        /// </summary>
        private int contadorHomonimo = 0;

        /// <summary>
        /// Mantiene el conjunto de empleados correctos para alta.
        /// </summary>
        List<EntEmpleado> empleadosCorrectosAlta;

        /// <summary>
        /// Mantiene el conjunto de empleados correctos para baja.
        /// </summary>
        List<EntEmpleado> empleadosCorrectosBaja;

        /// <summary>
        /// Mantiene el conjunto de empleados correctos para cambio.
        /// </summary>
        List<EntEmpleado> empleadosCorrectosCambio;

        /// <summary>
        /// Verifica si el achivo corresponde a la plantilla del sistema.
        /// </summary>
        /// <param name="archivoCargaMasiva">Archivo de carga codificado.</param>
        /// <returns>True si el archivo corresponde a la plantilla del sistema, en caso contrario False.</returns>
        [WebMethod(EnableSession = true)]
        public bool verificarArchivo(string archivoCargaMasiva)
        {
            bool respuesta = false;
            byte[] bytesArchivo = null;

            Session["bytesArchivoCargaMasiva"] = null;

            if (!string.IsNullOrEmpty(archivoCargaMasiva))
            {
                bytesArchivo = Convert.FromBase64String(archivoCargaMasiva);

                try
                {
                    using (MemoryStream ms = new MemoryStream(bytesArchivo))
                    {
                        using (var erf = ExcelReaderFactory.CreateReader(ms))
                        {
                            DataSet dataset = erf.AsDataSet();
                            DataTable table = dataset.Tables[0];
                            DataRowCollection rows = table.Rows;

                            if (rows != null && rows.Count >= 1)
                            {
                                DataRow header = rows[0];

                                if (header != null)
                                {
                                    object[] encabezados = esInstanciaSindicato ? CONST_ENCABEZADOS_CORP : CONST_ENCABEZADOS;
                                    //Se remueve del conjuto de encabezados aquellos que sean nulos y/o vacios.
                                    var headerItems = header.ItemArray.Where(item => item != null && !string.IsNullOrEmpty(item.ToString())).ToArray();
                                    respuesta = (headerItems.Length == encabezados.Length);

                                    if (respuesta)
                                    {
                                        respuesta = (encabezados.SequenceEqual(headerItems));
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                }
            }

            if (respuesta && bytesArchivo != null && bytesArchivo.Length > 0)
            {
                Session["bytesArchivoCargaMasiva"] = bytesArchivo;
            }

            return respuesta;
        }

        /// <summary>
        /// Determina si los registros del archivo de carga masiva, campo por campo son correctos.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>Resultado de la validacion por registros procesado.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, Dictionary<string, object>> validarArchivoCargaMasiva(int idEmpresa)
        {
            Dictionary<string, Dictionary<string, object>> respuesta = new Dictionary<string, Dictionary<string, object>>();
            validacionesCampos = null;
            referenciasCatalogosCampos = null;
            catalogosAlmacenados = null;
            reiniciarVariables();

            if (idEmpresa > 0 && Session["bytesArchivoCargaMasiva"] != null)
            {
                obtenerValidacionesCampos();
                obtenerCatalogosCampos();
                validarMultipleMovimiento = true;

                byte[] bytesArchivo = Session["bytesArchivoCargaMasiva"] as byte[];

                try
                {
                    using (MemoryStream ms = new MemoryStream(bytesArchivo))
                    {
                        using (var erf = ExcelReaderFactory.CreateReader(ms))
                        {
                            DataSet dataset = erf.AsDataSet(new ExcelDataSetConfiguration
                            {
                                ConfigureDataTable = _ => new ExcelDataTableConfiguration
                                {
                                    UseHeaderRow = true
                                }
                            });

                            DataTable table = dataset.Tables[0];

                            object[] encabezados = esInstanciaSindicato ? CONST_ENCABEZADOS_CORP : CONST_ENCABEZADOS;

                            //Se remueven las columnas con encabezados que sean nulos y/o vacios.
                            if (table.Columns.Count > encabezados.Length)
                            {
                                while (table.Columns.Count > encabezados.Length)
                                {
                                    table.Columns.RemoveAt(encabezados.Length);
                                }
                            }

                            if (!table.Columns.Contains(CONST_ERRORES))
                            {
                                table.Columns.Add(new DataColumn(CONST_ERRORES, typeof(string)));
                            }

                            respuesta["respuestaB"] = procesarRegistrosCargaMasiva(idEmpresa, table, CONST_BAJA, empleadosCorrectosBaja);
                            respuesta["respuestaC"] = procesarRegistrosCargaMasiva(idEmpresa, table, CONST_CAMBIO, empleadosCorrectosCambio);
                            respuesta["respuestaA"] = procesarRegistrosCargaMasiva(idEmpresa, table, CONST_ALTA, empleadosCorrectosAlta);
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                }
            }

            return respuesta;
        }

        /// <summary>
        /// Reinicia las variables de instancia y de sesion.
        /// </summary>
        private void reiniciarVariables()
        {
            empleadosCorrectosAlta = new List<EntEmpleado>();
            empleadosCorrectosBaja = new List<EntEmpleado>();
            empleadosCorrectosCambio = new List<EntEmpleado>();
            Session["empleadosCorrectosCargaMasivaA"] = null;
            Session["empleadosCorrectosCargaMasivaB"] = null;
            Session["empleadosCorrectosCargaMasivaC"] = null;
            Session["registrosIncorrectosCargaMasivaA"] = null;
            Session["registrosIncorrectosCargaMasivaB"] = null;
            Session["registrosIncorrectosCargaMasivaC"] = null;
            Session["enviarCorreoCargaMasiva"] = null;
            Session["registrosBajaCargaMasiva"] = null;
            Session["registrosActualizadosCargaMasiva"] = null;
            Session["registrosCreadosCargaMasiva"] = null;
            Session["registrosNoProcesadosCargaMasiva"] = null;
            Session["empleadosDuplicadosCargaMasiva"] = null;
            Session["usuariosAccesoCargaMasiva"] = null;
        }

        /// <summary>
        /// Procesa los registros con base al tipo de movimiento, los divide por esa categoria 
        /// porsteriormento procede a validar registro por registro.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="table">Tabla de registros.</param>
        /// <param name="tipoMovimiento">Tipo de movimiento, Alta, Baja o Cambio.</param>
        /// <param name="empleadosCorrectos">Conjunto donde se almacenaran temporalmente los registros correctos.</param>
        /// <returns>Resultado/Estadistica del procesamiento por tipo de movimiento.</returns>
        private Dictionary<string, object> procesarRegistrosCargaMasiva(int idEmpresa, DataTable table, string tipoMovimiento, List<EntEmpleado> empleadosCorrectos)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            DateTime horaInicio = DateTime.Now;
            DateTime horaFin = DateTime.Now;
            TimeSpan tiempoTotal = TimeSpan.Zero;

            int registrosLeidos = 0;
            int registrosIncorrectos = 0;
            int registrosCorrectos = 0;

            List<DataRow> rows = null;

            if (validarMultipleMovimiento)
            {
                procesarRegistrosMultipleMovimiento(table);

                validarMultipleMovimiento = false;
            }

            if (CONST_ALTA.Equals(tipoMovimiento))
            {
                rows = table.Select(string.Format("[{0}]='{1}' OR [{2}] IS NULL OR [{3}] NOT IN ('{4}', '{5}')",
                    CONST_TIPO_MOV, tipoMovimiento, CONST_TIPO_MOV, CONST_TIPO_MOV, CONST_BAJA, CONST_CAMBIO)).ToList();
            }
            else
            {
                rows = table.Select(string.Format("[{0}]='{1}'", CONST_TIPO_MOV, tipoMovimiento)).ToList();
            }

            if (rows != null && rows.Count > 0)
            {
                DataTable empleadosIncorrectos = table.Clone();

                for (int iRow = 0; iRow < rows.Count; iRow++)
                {
                    registrosLeidos++;
                    DataRow row = rows[iRow];

                    Dictionary<string, object> datosEntidad = generarEntidad(idEmpresa, row);
                    EntEmpleado empleado = datosEntidad["empleado"] as EntEmpleado;
                    StringBuilder mensajes = datosEntidad["mensajes"] as StringBuilder;

                    if (!string.IsNullOrEmpty(Convert.ToString(row[CONST_ERRORES])) || !string.IsNullOrEmpty(mensajes.ToString()))
                    {
                        registrosIncorrectos++;

                        row[CONST_ERRORES] = Convert.ToString(row[CONST_ERRORES]) + mensajes.ToString();

                        empleadosIncorrectos.ImportRow(row);
                    }
                    else
                    {
                        registrosCorrectos++;

                        empleadosCorrectos.Add(empleado);
                    }
                }

                Session["empleadosCorrectosCargaMasiva" + tipoMovimiento] = empleadosCorrectos;
                Session["registrosIncorrectosCargaMasiva" + tipoMovimiento] = empleadosIncorrectos;
            }

            horaFin = DateTime.Now;
            tiempoTotal = new TimeSpan(horaInicio.Ticks - horaFin.Ticks);

            respuesta["registrosLeidos"] = registrosLeidos;
            respuesta["registrosIncorrectos"] = registrosIncorrectos;
            respuesta["registrosCorrectos"] = registrosCorrectos;
            respuesta["horaInicio"] = horaInicio.ToString("hh:mm tt");
            respuesta["horaFin"] = horaFin.ToString("hh:mm tt");
            respuesta["tiempoTotal"] = tiempoTotal.ToString("hh\\:mm\\:ss");
            respuesta["fecha"] = DateTime.Now.ToString("dd/MM/yyyy");

            return respuesta;
        }

        /// <summary>
        /// Procesa los registro de la tabla para determinar si hay registros con 
        /// multiple tipo de movimiento y son señalados con un mensaje.
        /// </summary>
        /// <param name="table">Tabla de registros.</param>
        private void procesarRegistrosMultipleMovimiento(DataTable table)
        {
            List<DataRow> rows = table.Select().ToList();

            if (rows != null)
            {
                List<DataRow> rowsDup = new List<DataRow>();
                string empresa = esInstanciaSindicato ? CONST_EMPRESA_CORP : CONST_EMPRESA;

                foreach (DataRow row in rows)
                {
                    List<DataRow> dup = null;

                    if (!string.IsNullOrEmpty(Convert.ToString(row[CONST_RFC])))
                    {
                        dup = rows.FindAll(item => Convert.ToString(item[CONST_RFC]).Trim().Equals(Convert.ToString(row[CONST_RFC]).Trim(), StringComparison.OrdinalIgnoreCase));
                    }
                    else if (!string.IsNullOrEmpty(Convert.ToString(row[CONST_CURP])))
                    {
                        dup = rows.FindAll(item => Convert.ToString(item[CONST_CURP]).Trim().Equals(Convert.ToString(row[CONST_CURP]).Trim(), StringComparison.OrdinalIgnoreCase));
                    }
                    else if (!string.IsNullOrEmpty(Convert.ToString(row[CONST_AP])) && !string.IsNullOrEmpty(Convert.ToString(row[CONST_AM])) &&
                        !string.IsNullOrEmpty(Convert.ToString(row[CONST_NOMBRES])) && !string.IsNullOrEmpty(Convert.ToString(row[CONST_FEC_NACIMIENTO])))
                    {
                        dup = rows.FindAll(item => Convert.ToString(item[CONST_AP]).Trim().Equals(Convert.ToString(row[CONST_AP]).Trim(), StringComparison.OrdinalIgnoreCase) &&
                        Convert.ToString(item[CONST_AM]).Trim().Equals(Convert.ToString(row[CONST_AM]).Trim(), StringComparison.OrdinalIgnoreCase) &&
                        Convert.ToString(item[CONST_NOMBRES]).Trim().Equals(Convert.ToString(row[CONST_NOMBRES]).Trim(), StringComparison.OrdinalIgnoreCase) &&
                        reemplazarCaracteresFecha(item[CONST_FEC_NACIMIENTO]).Equals(reemplazarCaracteresFecha(row[CONST_FEC_NACIMIENTO])));
                    }

                    if ((dup == null || dup.Count == 1) && !string.IsNullOrEmpty(Convert.ToString(row[empresa])) && !string.IsNullOrEmpty(Convert.ToString(row[CONST_CT])) &&
                        !string.IsNullOrEmpty(Convert.ToString(row[CONST_NUM_TRABAJADOR])))
                    {
                        dup = rows.FindAll(item => Convert.ToString(item[empresa]).Trim().Equals(Convert.ToString(row[empresa]).Trim(), StringComparison.OrdinalIgnoreCase) &&
                        Convert.ToString(item[CONST_CT]).Trim().Equals(Convert.ToString(row[CONST_CT]).Trim(), StringComparison.OrdinalIgnoreCase) &&
                        Convert.ToString(item[CONST_NUM_TRABAJADOR]).Trim().Equals(Convert.ToString(row[CONST_NUM_TRABAJADOR]).Trim(), StringComparison.OrdinalIgnoreCase));
                    }

                    if (dup != null && dup.Count > 1)
                    {
                        foreach (DataRow d in dup)
                        {
                            if (!rowsDup.Contains(d))
                            {
                                rowsDup.Add(d);
                            }
                        }
                    }
                }

                if (rowsDup.Count > 0)
                {
                    foreach (DataRow row in rowsDup)
                    {
                        table.Rows[table.Rows.IndexOf(row)][CONST_ERRORES] = "Tipo de Movimiento no es único, debe ser único.\n";
                    }
                }
            }
        }

        /// <summary>
        /// Realiza el guardado de los registros correctos y permite identificar los registros duplicados.
        /// </summary>
        /// <param name="enviarCorreo">Bandera, si se envia o no el correo de bienvenida.</param>
        /// <returns>Resultado de la carga de registros correctos.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, object> guardarRegistrosCargaMasiva(bool enviarCorreo)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            List<Dictionary<string, object>> registrosDuplicadosProcesados = new List<Dictionary<string, object>>();
            int registrosBaja = 0;
            int registrosActualizados = 0;
            int registrosCreados = 0;
            int registrosNoProcesados = 0;
            int totalUsuariosAcceso = 0;

            if (Session["empleadosCorrectosCargaMasivaB"] != null)
            {
                List<EntEmpleado> empleados = Session["empleadosCorrectosCargaMasivaB"] as List<EntEmpleado>;

                foreach (EntEmpleado empleado in empleados)
                {
                    EntEmpleado empleadoExistente = existeEmpleado(empleado);

                    if (empleadoExistente.IdEmpleado > 0 && empleadoExistente.Estatus == 1)
                    {
                        empleado.IdEmpleado = empleadoExistente.IdEmpleado;

                        int resultado = eliminarEmpleado(empleado.IdEmpleado);

                        if (resultado > 0)
                        {
                            registrosBaja++;
                        }
                        else
                        {
                            registrosNoProcesados++;
                        }
                    }
                    else
                    {
                        registrosNoProcesados++;
                    }
                }
            }

            if (Session["empleadosCorrectosCargaMasivaC"] != null)
            {
                List<EntEmpleado> empleados = Session["empleadosCorrectosCargaMasivaC"] as List<EntEmpleado>;

                foreach (EntEmpleado empleado in empleados)
                {
                    EntEmpleado empleadoExistente = existeEmpleado(empleado);

                    if (empleadoExistente.IdEmpleado > 0)
                    {
                        empleado.IdEmpleado = empleadoExistente.IdEmpleado;

                        if (empleadoExistente.Estatus == 1)
                        {
                            int resultado = cambiarDatosEmpleado(empleado);

                            if (resultado > 0)
                            {
                                registrosActualizados++;
                            }
                            else
                            {
                                registrosNoProcesados++;
                            }
                        }
                        else if (validarLicenciasDisponibles(empleado.Empresa.IdEmpresa))
                        {
                            int resultado = cambiarDatosEmpleado(empleado);

                            if (resultado > 0)
                            {
                                registrosActualizados++;
                            }
                            else
                            {
                                registrosNoProcesados++;
                            }
                        }
                        else
                        {
                            registrosNoProcesados++;
                        }
                    }
                    else
                    {
                        registrosNoProcesados++;
                    }
                }
            }


            if (Session["empleadosCorrectosCargaMasivaA"] != null)
            {
                List<EntAccesoUsuarios> usuariosAcceso = new List<EntAccesoUsuarios>();
                List<EntEmpleado> empleados = Session["empleadosCorrectosCargaMasivaA"] as List<EntEmpleado>;

                log.Debug("(CargaMasiva) Hora inicio: " + DateTime.Now.ToString("hh\\:mm\\:ss") + ", registros a procesar: " + empleados.Count);

                int multiplo = 0;
                int segundos = 0;
                int contadorRegistros = 0;

                try
                {
                    multiplo = int.Parse(ConfigurationManager.AppSettings["multiploEnvioCorreosCM"]);
                    segundos = int.Parse(ConfigurationManager.AppSettings["segundosEnvioCorreosCM"]); ;
                }
                catch (Exception ex)
                {
                    log.Error(ex.StackTrace);
                }

                foreach (EntEmpleado empleado in empleados)
                {
                    EntEmpleado empleadoExistente = existeEmpleado(empleado);

                    empleado.IdEmpleado = empleadoExistente.IdEmpleado;

                    if (empleado.IdEmpleado > 0)
                    {
                        int index = registrosDuplicadosProcesados.FindIndex(item => (item["empleadoExistente"] as EntEmpleado).IdEmpleado == empleadoExistente.IdEmpleado);

                        if (index >= 0)
                        {
                            (registrosDuplicadosProcesados.ElementAt(index)["empleadosDuplicados"] as List<EntEmpleado>).Add(empleado);
                        }
                        else
                        {
                            Dictionary<string, object> duplicados = new Dictionary<string, object>();
                            List<EntEmpleado> empleadosDuplicados = new List<EntEmpleado>();

                            empleadosDuplicados.Add(empleado);

                            duplicados["empleadoExistente"] = empleadoExistente;
                            duplicados["empleadosDuplicados"] = empleadosDuplicados;

                            registrosDuplicadosProcesados.Add(duplicados);
                        }
                    }
                    else if (validarLicenciasDisponibles(empleado.Empresa.IdEmpresa))
                    {
                        empleado.IdEmpleado = registrarEmpleado(empleado);

                        if (empleado.IdEmpleado > 0)
                        {
                            contadorRegistros++;

                            log.Debug("(CargaMasiva) Registro #" + contadorRegistros + " -------------------------------------------------");

                            registrosCreados++;

                            EntAccesoUsuarios usuarioAcceso = registrarUsuarioAcceso(empleado, enviarCorreo);

                            if (usuarioAcceso != null && !string.IsNullOrEmpty(usuarioAcceso.Usuario))
                            {
                                usuariosAcceso.Add(usuarioAcceso);
                            }

                            if (multiplo > 0 && segundos > 0 && contadorRegistros % multiplo == 0)
                            {
                                log.Debug("(CargaMasiva) Se suspende proceso por: " + segundos + "s, en mutiplos de: " + multiplo);

                                Thread.Sleep(1000 * segundos);
                            }
                        }
                    }
                    else
                    {
                        registrosNoProcesados++;
                    }
                }

                log.Debug("(CargaMasiva) Hora fin: " + DateTime.Now.ToString("hh\\:mm\\:ss") + ", registros procesados: " + contadorRegistros);

                Session["enviarCorreoCargaMasiva"] = enviarCorreo;
                Session["registrosBajaCargaMasiva"] = registrosBaja;
                Session["registrosActualizadosCargaMasiva"] = registrosActualizados;
                Session["registrosCreadosCargaMasiva"] = registrosCreados;
                Session["registrosNoProcesadosCargaMasiva"] = registrosNoProcesados;

                if (registrosDuplicadosProcesados.Count > 0)
                {
                    Session["empleadosDuplicadosCargaMasiva"] = registrosDuplicadosProcesados;
                }

                if (usuariosAcceso.Count > 0)
                {
                    totalUsuariosAcceso = usuariosAcceso.Count;
                    Session["usuariosAccesoCargaMasiva"] = usuariosAcceso;
                }
            }

            respuesta["registrosBaja"] = registrosBaja;
            respuesta["registrosActualizados"] = registrosActualizados;
            respuesta["registrosCreados"] = registrosCreados;
            respuesta["registrosNoProcesados"] = registrosNoProcesados;
            respuesta["totalUsuariosAcceso"] = totalUsuariosAcceso;
            respuesta["registrosDuplicadosProcesados"] = registrosDuplicadosProcesados;

            return respuesta;
        }

        /// <summary>
        /// Manipula los datos del empleado a modificar, los campos no obligatorios,
        /// si el registro de BBDD tiene informacion y el registro del archivo no tiene informacion
        /// se conserva la infomacion del registro de BBDD.
        /// </summary>
        /// <param name="empleado">Datos del empleado.</param>
        /// <returns>Numero de filas afectadas en la actualizacion.</returns>
        private int cambiarDatosEmpleado(EntEmpleado empleado)
        {
            EntEmpleado empleadoExistente = servicePersonalEmpresa.ObtenerPersonalEmpleadoPorId(empleado.IdEmpleado);

            if (empleadoExistente != null)
            {
                if (empleado.EstadoCivil == null || empleado.EstadoCivil.IdCatEstadoCivil == 0)
                {
                    empleado.EstadoCivil = empleadoExistente.EstadoCivil;
                }
                if (empleado.Escolaridad == null || empleado.Escolaridad.IdCatEscolaridad == 0)
                {
                    empleado.Escolaridad = empleadoExistente.Escolaridad;
                }
                if (empleado.TipoColaborador == 0)
                {
                    empleado.TipoColaborador = empleadoExistente.TipoColaborador;
                }
                if (string.IsNullOrEmpty(empleado.LugarNacimiento))
                {
                    empleado.LugarNacimiento = empleadoExistente.LugarNacimiento;
                }
                if (empleado.Nacionalidades == null || empleado.Nacionalidades.IdCatNacionalidad == 0)
                {
                    empleado.Nacionalidades = empleadoExistente.Nacionalidades;
                }
                if (string.IsNullOrEmpty(empleado.CURP))
                {
                    empleado.CURP = empleadoExistente.CURP;
                }
                if (string.IsNullOrEmpty(empleado.RFC))
                {
                    empleado.RFC = empleadoExistente.RFC;
                }
                if (string.IsNullOrEmpty(empleado.TelefonoParticular))
                {
                    empleado.TelefonoParticular = empleadoExistente.TelefonoParticular;
                }
                if (string.IsNullOrEmpty(empleado.TelefonoOficina))
                {
                    empleado.TelefonoOficina = empleadoExistente.TelefonoOficina;
                }
                if (string.IsNullOrEmpty(empleado.ExtOficina))
                {
                    empleado.ExtOficina = empleadoExistente.ExtOficina;
                }
                if (empleado.Religion == null || empleado.Religion.IdCatReligion == 0)
                {
                    empleado.Religion = empleadoExistente.Religion;
                }
                if (string.IsNullOrEmpty(empleado.CedulaProfesional))
                {
                    empleado.CedulaProfesional = empleadoExistente.CedulaProfesional;
                }
                if (string.IsNullOrEmpty(empleado.Celular))
                {
                    empleado.Celular = empleadoExistente.Celular;
                }
                if (string.IsNullOrEmpty(empleado.Email))
                {
                    empleado.Email = empleadoExistente.Email;
                }
                if (string.IsNullOrEmpty(empleado.Calle))
                {
                    empleado.Calle = empleadoExistente.Calle;
                }
                if (string.IsNullOrEmpty(empleado.Numero))
                {
                    empleado.Numero = empleadoExistente.Numero;
                }
                if (empleado.CodigoPostal == null || string.IsNullOrEmpty(empleado.CodigoPostal.CodigoPostal))
                {
                    empleado.CodigoPostal = empleadoExistente.CodigoPostal;
                }
            }

            return modificarEmpleado(empleado);
        }

        /// <summary>
        /// Realiza el guardado de los registros encontrados duplicados, 
        /// el ultimo registro duplicado por cada uno identificado como duplicado.
        /// </summary>
        /// <param name="tipoProceso">Identificador del proceso.</param>
        /// <returns>Resultado de la carga de registros duplicados.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, object> guardarRegistrosDuplicadosCargaMasiva(int tipoProceso)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            int registrosBaja = 0;
            int registrosActualizados = 0;
            int registrosCreados = 0;
            int registrosNoProcesados = 0;
            int totalUsuariosAcceso = 0;

            if (Session["empleadosDuplicadosCargaMasiva"] != null)
            {
                List<EntAccesoUsuarios> usuariosAcceso = new List<EntAccesoUsuarios>();
                List<Dictionary<string, object>> duplicados = Session["empleadosDuplicadosCargaMasiva"] as List<Dictionary<string, object>>;
                bool enviarCorreo = false;

                if (Session["enviarCorreoCargaMasiva"] != null)
                {
                    enviarCorreo = Convert.ToBoolean(Session["enviarCorreoCargaMasiva"]);
                }

                if (Session["registrosBajaCargaMasiva"] != null)
                {
                    registrosBaja = Convert.ToInt32(Session["registrosBajaCargaMasiva"]);
                }

                if (Session["registrosActualizadosCargaMasiva"] != null)
                {
                    registrosActualizados = Convert.ToInt32(Session["registrosActualizadosCargaMasiva"]);
                }

                if (Session["registrosCreadosCargaMasiva"] != null)
                {
                    registrosCreados = Convert.ToInt32(Session["registrosCreadosCargaMasiva"]);
                }

                if (Session["registrosNoProcesadosCargaMasiva"] != null)
                {
                    registrosNoProcesados = Convert.ToInt32(Session["registrosNoProcesadosCargaMasiva"]);
                }

                if (Session["usuariosAccesoCargaMasiva"] != null)
                {
                    usuariosAcceso = Session["usuariosAccesoCargaMasiva"] as List<EntAccesoUsuarios>;
                }

                if (tipoProceso == 3)
                {
                    registrosNoProcesados += duplicados.Count;
                }
                else
                {
                    log.Debug("(CargaMasiva) Hora inicio: " + DateTime.Now.ToString("hh\\:mm\\:ss") + ", registros a procesar: " + (tipoProceso == 2 ? duplicados.Count : 0));

                    int multiplo = 0;
                    int segundos = 0;
                    int contadorRegistros = 0;

                    try
                    {
                        multiplo = int.Parse(ConfigurationManager.AppSettings["multiploEnvioCorreosCM"]);
                        segundos = int.Parse(ConfigurationManager.AppSettings["segundosEnvioCorreosCM"]); ;
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex.StackTrace);
                    }

                    foreach (Dictionary<string, object> registroDuplicado in duplicados)
                    {
                        EntEmpleado empleadoExistente = registroDuplicado["empleadoExistente"] as EntEmpleado;
                        List<EntEmpleado> empleadosDuplicados = registroDuplicado["empleadosDuplicados"] as List<EntEmpleado>;

                        if (empleadoExistente != null && empleadosDuplicados != null && empleadosDuplicados.Count > 0)
                        {
                            EntEmpleado empleado = empleadosDuplicados.Last();

                            if (tipoProceso == 1)
                            {
                                empleado.IdEmpleado = empleadoExistente.IdEmpleado;

                                if (empleadoExistente.Estatus == 1)
                                {
                                    int resultado = modificarEmpleado(empleado);

                                    if (resultado > 0)
                                    {
                                        registrosActualizados++;
                                    }
                                    else
                                    {
                                        registrosNoProcesados++;
                                    }
                                }
                                else if (validarLicenciasDisponibles(empleado.Empresa.IdEmpresa))
                                {
                                    int resultado = modificarEmpleado(empleado);

                                    if (resultado > 0)
                                    {
                                        registrosActualizados++;
                                    }
                                    else
                                    {
                                        registrosNoProcesados++;
                                    }
                                }
                                else
                                {
                                    registrosNoProcesados++;
                                }
                            }
                            else if (tipoProceso == 2)
                            {
                                if (validarLicenciasDisponibles(empleado.Empresa.IdEmpresa))
                                {
                                    empleado.IdEmpleado = registrarEmpleado(empleado);

                                    if (empleado.IdEmpleado > 0)
                                    {
                                        contadorRegistros++;

                                        log.Debug("(CargaMasiva) Registro #" + contadorRegistros + " -------------------------------------------------");

                                        registrosCreados++;

                                        EntAccesoUsuarios usuarioAcceso = registrarUsuarioAcceso(empleado, enviarCorreo);

                                        if (usuarioAcceso != null && !string.IsNullOrEmpty(usuarioAcceso.Usuario))
                                        {
                                            usuariosAcceso.Add(usuarioAcceso);
                                        }

                                        if (multiplo > 0 && segundos > 0 && contadorRegistros % multiplo == 0)
                                        {
                                            log.Debug("(CargaMasiva) Se suspende proceso por: " + segundos + "s, en mutiplos de: " + multiplo);

                                            Thread.Sleep(1000 * segundos);
                                        }
                                    }
                                }
                                else
                                {
                                    registrosNoProcesados++;
                                }
                            }
                        }
                    }

                    log.Debug("(CargaMasiva) Hora fin: " + DateTime.Now.ToString("hh\\:mm\\:ss") + ", registros procesados: " + contadorRegistros);
                }

                if (usuariosAcceso.Count > 0)
                {
                    totalUsuariosAcceso = usuariosAcceso.Count;
                    Session["usuariosAccesoCargaMasiva"] = usuariosAcceso;
                }
            }

            respuesta["registrosBaja"] = registrosBaja;
            respuesta["registrosActualizados"] = registrosActualizados;
            respuesta["registrosCreados"] = registrosCreados;
            respuesta["registrosNoProcesados"] = registrosNoProcesados;
            respuesta["totalUsuariosAcceso"] = totalUsuariosAcceso;

            return respuesta;
        }

        /// <summary>
        /// Recupera el numero de licencias disponibles por empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>Numero de licencias disponibles de la empresa.</returns>
        [WebMethod(EnableSession = true)]
        public int obtenerLicenciasDisponibles(int idEmpresa)
        {
            int respuesta = 0;

            if (idEmpresa > 0)
            {
                try
                {
                    respuesta = busEmpresas.tieneLicenciasDisponibles(idEmpresa, string.Empty);
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                }
            }

            return respuesta;
        }

        /// <summary>
        /// Permite determinar si un registro procesado existe en la plataforma.
        /// </summary>
        /// <param name="empleado">Informacion del registro correcto procesado.</param>
        /// <returns>Entidad con los datos del empleado encontrado.</returns>
        private EntEmpleado existeEmpleado(EntEmpleado empleado)
        {
            EntEmpleado empleadoExistente = new EntEmpleado();

            if (empleado != null)
            {
                try
                {
                    empleadoExistente = busCargaMasiva.existeEmpleado(empleado);
                }
                catch (Exception ex)
                {
                    log.Error(ex.StackTrace);
                }
            }

            return empleadoExistente;
        }

        /// <summary>
        /// Se reutiliza el servicio de validacion de licencias de Carga individual.
        /// </summary>
        /// <param name="idEmpresa">Identificados de la empresa.</param>
        /// <returns>True si aun hay licencias disponibles, en caso contrario False.</returns>
        private bool validarLicenciasDisponibles(int idEmpresa)
        {
            bool respuesta = false;

            try
            {
                Dictionary<string, object> licencias = servicePersonalEmpresa.validarLicencias(idEmpresa);

                respuesta = Convert.ToBoolean(licencias["existenLicencias"]);
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
            }

            return respuesta;
        }

        /// <summary>
        /// Se reutiliza el servicio de Baja de empleado de Carga individual.
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <returns>Numero de filas afectadas.</returns>
        private int eliminarEmpleado(int idEmpleado)
        {
            int respuesta = 0;

            try
            {
                respuesta = servicePersonalEmpresa.BajaLogicaPersonalEmpleado(idEmpleado);
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
            }

            return respuesta;
        }

        /// <summary>
        /// Se reutiliza el servicio de Actualizacion de empleado de Carga individual.
        /// </summary>
        /// <param name="empleado">Informacion del registro correcto procesado.</param>
        /// <returns>Numero de filas afectadas.</returns>
        private int modificarEmpleado(EntEmpleado empleado)
        {
            int respuesta = 0;

            try
            {
                respuesta = servicePersonalEmpresa.UpdatePersonalEmpleado(empleado);
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
            }

            return respuesta;
        }

        /// <summary>
        /// Se reutiliza el servicio de Registro de empleado de Carga individual.
        /// </summary>
        /// <param name="empleado">Informacion del registro correcto procesado.</param>
        /// <returns>El identificaro del nuevo registro.</returns>
        private int registrarEmpleado(EntEmpleado empleado)
        {
            int respuesta = 0;

            try
            {
                respuesta = servicePersonalEmpresa.AgregarEmpleado(empleado);
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
            }

            return respuesta;
        }

        /// <summary>
        /// Perminte registrar el usuario creado con base a la infomacion procesada
        /// del registro.
        /// </summary>
        /// <param name="empleado">Informacion del registro correcto procesado.</param>
        /// <param name="enviarCorreo">Bandera que determina si se envia el correo de bienvenida.</param>
        /// <returns>Entidad con la informacion del usuario creado.</returns>
        private EntAccesoUsuarios registrarUsuarioAcceso(EntEmpleado empleado, bool enviarCorreo)
        {
            EntAccesoUsuarios datosAcceso = new EntAccesoUsuarios();

            try
            {
                string usuarioAcceso = generarUsuarioAcceso(empleado, contadorHomonimo);

                if (!string.IsNullOrEmpty(usuarioAcceso))
                {
                    string contraseniaAcceso = serviceUsuarios.generaPassword(empleado.Empresa.IdEmpresa, "2");

                    string[] datosUsuario = {
                        Convert.ToString(empleado.Empresa.IdEmpresa),
                        "2", //Tipo Trabajador
                        usuarioAcceso,
                        contraseniaAcceso,
                        "1", //Activo
                        Convert.ToString(empleado.IdEmpleado),
                        empleado.NombreCompletoEmpleado,
                        empleado.Email,
                        "3", //Perfil Trabajador
                        "0"
                    };

                    if (!enviarCorreo)
                    {
                        ConfigurationManager.AppSettings["valueEnvioCorreoUsuario"] = "0";
                    }

                    int resultado = serviceUsuarios.altaUsuario(datosUsuario, null);

                    if (resultado <= 0)
                    {
                        contadorHomonimo++;

                        datosAcceso = registrarUsuarioAcceso(empleado, enviarCorreo);
                    }
                    else
                    {
                        contadorHomonimo = 0;

                        datosAcceso.Empleado = empleado;
                        datosAcceso.Usuario = usuarioAcceso;
                        datosAcceso.Contrasenia = contraseniaAcceso;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
            }

            return datosAcceso;
        }

        /// <summary>
        /// Permite generar el usuario de acceso a la plataforma,
        /// basado en el nombre(s) y apellido (paterno o materno).
        /// </summary>
        /// <param name="empleado">Informacion del registro correcto procesado.</param>
        /// <param name="contador">En caso de existir el usuario se tiene el numero consecutivo del homonimo del usuario.</param>
        /// <returns>Usuario creado.</returns>
        private string generarUsuarioAcceso(EntEmpleado empleado, int contador)
        {
            string usuarioAcceso = string.Empty;

            if (empleado != null && !string.IsNullOrEmpty(empleado.Nombres))
            {
                usuarioAcceso = "{0}.{1}{2}";

                char[] separador = { ' ' };
                string nombre = empleado.Nombres.Split(separador)[0];
                string apellido = "";

                if (!string.IsNullOrEmpty(empleado.ApellidoPaterno))
                {
                    apellido = empleado.ApellidoPaterno.Trim();
                }
                else
                {
                    apellido = empleado.ApellidoMaterno.Trim();
                }

                if (contador > 0)
                {
                    usuarioAcceso = string.Format(usuarioAcceso, nombre, apellido, contador);
                }
                else
                {
                    usuarioAcceso = string.Format(usuarioAcceso, nombre, apellido, "");
                }
            }

            return usuarioAcceso.ToLower();
        }

        /// <summary>
        /// Perminte generar la entidad del empleado, con base a los valores del registro procesado.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="row">Registro a procesar</param>
        /// <returns>Resultado del proceso del registro, en caso de error se adicionan los mensajes por campo.</returns>
        private Dictionary<string, object> generarEntidad(int idEmpresa, DataRow row)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            EntEmpleado empleado = new EntEmpleado();
            StringBuilder mensajes = new StringBuilder();

            try
            {
                object[] encabezados = esInstanciaSindicato ? CONST_ENCABEZADOS_CORP : CONST_ENCABEZADOS;

                for (int iCell = 0; iCell < encabezados.Length; iCell++)
                {
                    int identificador = 0;
                    string campo = encabezados[iCell].ToString();
                    string valor = row[iCell].ToString().Trim();

                    switch (campo)
                    {
                        case CONST_EMPRESA_CORP:
                        case CONST_EMPRESA:
                        case CONST_SUB_EMPRESA:
                        case CONST_CT:
                        case CONST_NUM_TRABAJADOR:
                            identificador = idEmpresa;
                            break;
                        case CONST_SEGMENTO:
                        case CONST_AREA:
                        case CONST_PUESTO:
                            if (empleado.EntCentroDeTrabajoList != null && empleado.EntCentroDeTrabajoList.Count > 0)
                            {
                                identificador = empleado.EntCentroDeTrabajoList[0].idCentroDeTrabajo;
                            }
                            break;
                        case CONST_COLONIA:
                            if (empleado.CodigoPostal != null && !string.IsNullOrEmpty(empleado.CodigoPostal.CodigoPostal))
                            {
                                identificador = Convert.ToInt32(empleado.CodigoPostal.CodigoPostal);
                            }
                            break;
                    }

                    Dictionary<string, object> resultado = validarCampo(identificador, campo, valor);

                    object clave = resultado["clave"];
                    valor = resultado["valor"] as string;
                    string mensaje = Convert.ToString(resultado["mensaje"]);

                    if (!string.IsNullOrEmpty(mensaje))
                    {
                        mensajes.Append(mensaje).AppendLine("\n");
                    }
                    else
                    {
                        mensaje = validacionesAdicionales(empleado, campo, valor);

                        if (!string.IsNullOrEmpty(mensaje))
                        {
                            mensajes.Append(mensaje).AppendLine("\n");
                        }
                        else
                        {
                            asignarValor(empleado, campo, clave, valor);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                mensajes.Append("Su petición no pudo ser procesada.");
                log.Error(ex.StackTrace);
            }

            //Datos requeridos para el alta del empleado.
            empleado.Estatus = 1;
            empleado.NivelEmpresa = new EntCatNivelesEmpresa();
            empleado.NivelEmpresa.IdCatNivel = 0;
            empleado.IdServicioMedico = 0;
            empleado.DescServiciomedico = string.Empty;
            empleado.LugarDeTrabajo = new EntCatLugaresTrabajo();
            empleado.LugarDeTrabajo.IdCatLugarTrabajo = 1;
            empleado.AreadeSalud = new EntCatAreaDeSalud();
            empleado.AreadeSalud.IdCatAreaSalud = 1;
            empleado.Division = new EntCatDivision();
            empleado.Division.IdCatDivision = 1;
            empleado.Territorio = new EntCatTerritorio();
            empleado.Territorio.IdCatTerritorio = 1;
            empleado.EstatalBinomio = new EntCatEstatalBinomio();
            empleado.EstatalBinomio.IdCatEstatalBinomio = 1;
            empleado.RegionPlanta = new EntCatRegionPlanta();
            empleado.RegionPlanta.IdCatRegionPlanta = 1;
            empleado.UnidadNegocio = new EntCatUnidadNegocio();
            empleado.UnidadNegocio.IdCatUnidadNegocio = 1;
            empleado.NivelPuesto = new EntCatNivelPuesto();
            empleado.NivelPuesto.IdCatNivelPuesto = 1;

            respuesta.Add("empleado", empleado);
            respuesta.Add("mensajes", mensajes);

            return respuesta;
        }

        /// <summary>
        /// Permite validar informacion con reglas de negocio adicionales a las definidas de carga masiva.
        /// </summary>
        /// <param name="empleado">Entidad donde sara asignado el valor.</param>
        /// <param name="campo">Campo que determina a que variable sera asignado.</param>
        /// <param name="clave">Identificador en caso de ser un catalogo el valor.</param>
        /// <returns></returns>
        private string validacionesAdicionales(EntEmpleado empleado, string campo, string valor)
        {
            string mensaje = string.Empty;
            EntValidacionesCampo validacionesCampo = validacionesCampos.Find(item => item.campo.Equals(campo));

            if (validacionesCampo != null)
            {
                DateTime hoy = DateTime.Now;

                switch (campo)
                {
                    case CONST_NUM_TRABAJADOR:
                        if (!string.IsNullOrEmpty(empleado.tipoMovimiento) && CONST_ALTA.Equals(empleado.tipoMovimiento))
                        {
                            int numExistente = -1;

                            if (empleadosCorrectosAlta != null && empleadosCorrectosAlta.Count > 0 &&
                                empleado.EntCentroDeTrabajoList != null && empleado.EntCentroDeTrabajoList.Count > 0)
                            {
                                numExistente = empleadosCorrectosAlta.FindIndex(item =>
                                (item.Empresa != null && item.Empresa.IdEmpresa == empleado.Empresa.IdEmpresa) &&
                                (item.EntCentroDeTrabajoList != null && item.EntCentroDeTrabajoList.Count > 0 &&
                                 item.EntCentroDeTrabajoList[0].idCentroDeTrabajo == empleado.EntCentroDeTrabajoList[0].idCentroDeTrabajo) &&
                                 item.NoColaborador.Equals(valor, StringComparison.OrdinalIgnoreCase));
                            }

                            if (numExistente >= 0)
                            {
                                mensaje = validacionesCampo.mensaje;
                            }
                            else
                            {
                                if (empleado.EntCentroDeTrabajoList != null && empleado.EntCentroDeTrabajoList.Count > 0)
                                {
                                    numExistente = Convert.ToInt32(servicePersonalEmpresa.ValidarNoColaborador(empleado.Empresa.IdEmpresa, empleado.EntCentroDeTrabajoList[0].idCentroDeTrabajo, valor));
                                }

                                if (numExistente > 0)
                                {
                                    mensaje = validacionesCampo.mensaje;
                                }
                            }
                        }
                        break;
                    case CONST_FEC_NACIMIENTO:
                        DateTime fechaNacimiento = Convert.ToDateTime(reemplazarCaracteresFecha(valor));
                        int edad = hoy.Year - fechaNacimiento.Year;

                        if (edad < 18 || edad > 100)
                        {
                            mensaje = validacionesCampo.mensaje;
                        }
                        break;
                    case CONST_FEC_ALTA:
                        DateTime fechaAlta = Convert.ToDateTime(reemplazarCaracteresFecha(valor));

                        if (fechaAlta.Date > hoy.Date)
                        {
                            mensaje = validacionesCampo.mensaje;
                        }
                        break;
                }
            }

            return mensaje;
        }

        /// <summary>
        /// Permite asignar el valor del campo que ya fue procesado
        /// a su correspondinte variable de la entidad de empleado.
        /// </summary>
        /// <param name="empleado">Entidad donde sara asignado el valor.</param>
        /// <param name="campo">Campo que determina a que variable sera asignado.</param>
        /// <param name="clave">Identificador en caso de ser un catalogo el valor.</param>
        /// <param name="valor">Valor que sera asignado.</param>
        /// <returns>Entidad con los valores asignados.</returns>
        private EntEmpleado asignarValor(EntEmpleado empleado, string campo, object clave, string valor)
        {
            switch (campo)
            {
                case CONST_TIPO_MOV:
                    empleado.tipoMovimiento = valor;
                    break;
                case CONST_EMPRESA_CORP:
                case CONST_EMPRESA:
                case CONST_SUB_EMPRESA:
                    if (empleado.Empresa == null)
                    {
                        empleado.Empresa = new EntEmpresas();
                    }

                    if (soloDigitos(clave))
                    {
                        empleado.Empresa.IdEmpresa = Convert.ToInt32(clave);
                    }
                    break;
                case CONST_CT:
                    EntCentroDeTrabajo centroDeTrabajo = new EntCentroDeTrabajo();

                    if (soloDigitos(clave))
                    {
                        centroDeTrabajo.idCentroDeTrabajo = Convert.ToInt32(clave);
                    }

                    empleado.EntCentroDeTrabajoList = new List<EntCentroDeTrabajo>();
                    empleado.EntCentroDeTrabajoList.Add(centroDeTrabajo);//Nuevo CT
                    empleado.EntCentroDeTrabajoList.Add(centroDeTrabajo);//Anterior CT
                    break;
                case CONST_NUM_TRABAJADOR:
                    empleado.NoColaborador = valor;
                    break;
                case CONST_AP:
                    empleado.ApellidoPaterno = valor;
                    break;
                case CONST_AM:
                    empleado.ApellidoMaterno = valor;
                    break;
                case CONST_NOMBRES:
                    empleado.Nombres = valor;
                    break;
                case CONST_GENERO:
                    if (clave != null && clave is EntCatNom035)
                    {
                        EntCatNom035 opcion = clave as EntCatNom035;

                        empleado.IdGenero = Convert.ToInt32(opcion.clave);
                    }
                    break;
                case CONST_FEC_NACIMIENTO:
                    valor = reemplazarCaracteresFecha(valor);
                    DateTime hoy = DateTime.Now;
                    DateTime fecha = Convert.ToDateTime(valor);

                    int edad = hoy.Year - fecha.Year;

                    empleado.FechaNacimiento = valor;
                    empleado.Edad = edad;
                    break;
                case CONST_EST_CIVIL:
                    empleado.EstadoCivil = new EntCatEstadoCivil();

                    if (soloDigitos(clave))
                    {
                        empleado.EstadoCivil.IdCatEstadoCivil = Convert.ToInt32(clave);
                    }
                    break;
                case CONST_NIV_ESTUDIOS:
                    empleado.Escolaridad = new EntCatEscolaridades();

                    if (soloDigitos(clave))
                    {
                        empleado.Escolaridad.IdCatEscolaridad = Convert.ToInt32(clave);
                    }
                    break;
                case CONST_SEGMENTO:
                case CONST_PUESTO:
                case CONST_AREA:
                    if (empleado.nivelesAsignados == null)
                    {
                        empleado.nivelesAsignados = new List<EntNivel>();
                    }

                    if (clave != null && clave is EntNivel)
                    {
                        empleado.nivelesAsignados.Add(clave as EntNivel);
                    }
                    break;
                case CONST_TIPO_PUESTO:
                case CONST_TIPO_CONTRA:
                case CONST_TIPO_PERSONAL:
                case CONST_TMP_PUESTO:
                case CONST_TMP_EXPERIENCIA:
                case CONST_TIPO_JORNADA:
                case CONST_ROTACION:
                    if (empleado.CatNom035List == null)
                    {
                        empleado.CatNom035List = new List<EntCatNom035>();
                    }

                    if (clave != null && clave is EntCatNom035)
                    {
                        empleado.CatNom035List.Add(clave as EntCatNom035);
                    }
                    break;
                case CONST_FEC_ALTA:
                    empleado.FechaAltaEmpresa = reemplazarCaracteresFecha(valor);
                    break;
                case CONST_TIPO_TRABAJADOR:
                    if (soloDigitos(clave))
                    {
                        empleado.TipoColaborador = Convert.ToInt32(clave);
                    }
                    else
                    {
                        empleado.TipoColaborador = 1;//Interno
                    }
                    break;
                case CONST_LUGAR_NACIMIENTO:
                    empleado.LugarNacimiento = valor;
                    break;
                case CONST_NACIONALIDAD:
                    empleado.Nacionalidades = new EntCatNacionalidades();

                    if (soloDigitos(clave))
                    {
                        empleado.Nacionalidades.IdCatNacionalidad = Convert.ToInt32(clave);
                    }
                    else
                    {
                        empleado.Nacionalidades.IdCatNacionalidad = 73;//MEXICANA
                    }
                    break;
                case CONST_CURP:
                    empleado.CURP = valor;
                    break;
                case CONST_RFC:
                    empleado.RFC = valor;
                    break;
                case CONST_TEL_PARTICULAR:
                    empleado.TelefonoParticular = valor;
                    break;
                case CONST_TEL_OFICINA:
                    empleado.TelefonoOficina = valor;
                    break;
                case CONST_EXT_OFICINA:
                    empleado.ExtOficina = valor;
                    break;
                case CONST_RELIGION:
                    empleado.Religion = new EntCatReligiones();

                    if (soloDigitos(clave))
                    {
                        empleado.Religion.IdCatReligion = Convert.ToInt32(clave);
                    }
                    break;
                case CONST_CEDULA:
                    empleado.CedulaProfesional = valor;
                    break;
                case CONST_CELULAR:
                    empleado.Celular = valor;
                    break;
                case CONST_CORREO:
                    empleado.Email = valor;
                    break;
                case CONST_CALLE:
                    empleado.Calle = valor;
                    break;
                case CONST_NUMERO:
                    empleado.Numero = valor;
                    break;
                case CONST_CP:
                    empleado.CodigoPostal = new EntCodigosPostales();
                    empleado.CodigoPostal.CodigoPostal = valor;

                    if (soloDigitos(valor))
                    {
                        empleado.CodigoPostal.IdCP = Convert.ToInt32(valor);
                    }
                    break;
                case CONST_COLONIA:
                    if (empleado.CodigoPostal != null && soloDigitos(clave))
                    {
                        empleado.CodigoPostal.IdColonia = Convert.ToString(clave);
                    }
                    break;
            }

            return empleado;
        }

        /// <summary>
        /// Permite procesar cada campo con sus respectivas validaciones,
        /// para determinar si la infomacion corresponde a las validaciones.
        /// </summary>
        /// <param name="identificador">Identificador requerido par algun catalogo.</param>
        /// <param name="campo">Campo que sera validado.</param>
        /// <param name="valor">Valor del campo a validar.</param>
        /// <returns>Resultado de la validacion del campo.</returns>
        private Dictionary<string, object> validarCampo(int identificador, string campo, string valor)
        {
            Dictionary<string, object> resultado = new Dictionary<string, object>();
            object clave = null;
            string mensaje = string.Empty;

            if (validacionesCampos != null && validacionesCampos.Count > 0)
            {
                EntValidacionesCampo validacionesCampo = validacionesCampos.Find(item => item.campo.Equals(campo));

                if (validacionesCampo != null && validacionesCampo.obligatorio)
                {
                    if (string.IsNullOrEmpty(valor))
                    {
                        mensaje = validacionesCampo.mensaje;
                    }
                }

                if (validacionesCampo != null && !string.IsNullOrEmpty(valor))
                {
                    if (CONST_CP.Equals(campo))
                    {
                        valor = valor.PadLeft(validacionesCampo.max, '0');
                    }

                    if (validacionesCampo.catalogo && referenciasCatalogosCampos != null && referenciasCatalogosCampos.Count > 0)
                    {
                        Dictionary<string, string> referenciaCatalogo = referenciasCatalogosCampos.Find(item => item["campo"].Equals(campo));

                        if (referenciaCatalogo != null && !string.IsNullOrEmpty(referenciaCatalogo["referencia"]))
                        {
                            string campoCatalogo = referenciaCatalogo["campo"];
                            string referencia = referenciaCatalogo["referencia"];

                            if (catalogosAlmacenados == null)
                            {
                                catalogosAlmacenados = new Dictionary<string, object>();
                            }

                            if ("nivelesOrganizacionales".Equals(referencia) && nivelesPredeterminados.Contains(campo))
                            {
                                List<EntNivel> nivelesOrganizacionales = null;

                                if (catalogosAlmacenados.ContainsKey(Convert.ToString(identificador)))
                                {
                                    nivelesOrganizacionales = catalogosAlmacenados[Convert.ToString(identificador)] as List<EntNivel>;
                                }
                                else
                                {
                                    nivelesOrganizacionales = serviceCentroDeTrabajo.obtenerNivelesOrganizacionales(3, identificador);
                                    catalogosAlmacenados.Add(Convert.ToString(identificador), nivelesOrganizacionales);
                                }

                                if (nivelesOrganizacionales != null && nivelesOrganizacionales.Count > 0)
                                {
                                    EntNivel nivel = nivelesOrganizacionales.Find(item => item.descripcion.Equals(campo, StringComparison.OrdinalIgnoreCase));
                                    EntNivel opcion = nivel.subNiveles.Find(item => item.descripcion.Equals(valor, StringComparison.OrdinalIgnoreCase));

                                    if (opcion != null && opcion.idNivel > 0)
                                    {
                                        clave = opcion;
                                    }
                                    else
                                    {
                                        mensaje = validacionesCampo.mensaje;
                                    }
                                }
                            }
                            else
                            {
                                List<EntCatNom035> catalogo = null;
                                EntCatNom035 opcion = null;

                                if (catalogosAlmacenados.ContainsKey(campo))
                                {
                                    catalogo = catalogosAlmacenados[campo] as List<EntCatNom035>;
                                }
                                else
                                {
                                    catalogo = busCargaMasiva.obtenerCatalogo(referencia, identificador);

                                    if (!CONST_EMPRESA_CORP.Equals(campo) && !CONST_EMPRESA.Equals(campo) && !CONST_SUB_EMPRESA.Equals(campo) &&
                                        !CONST_CT.Equals(campo) && !CONST_COLONIA.Equals(campo))
                                    {
                                        catalogosAlmacenados.Add(campo, catalogo);
                                    }
                                }

                                if (catalogo != null)
                                {
                                    opcion = catalogo.Find(item => item.valor.Equals(valor, StringComparison.OrdinalIgnoreCase));
                                }

                                if (opcion != null)
                                {
                                    if (opcion.idGrupo > 0 && !string.IsNullOrEmpty(opcion.clave))
                                    {
                                        clave = opcion;
                                    }
                                    else
                                    {
                                        clave = opcion.clave;
                                    }
                                }
                                else if (CONST_NACIONALIDAD.Equals(campo))
                                {
                                    clave = 999; //OTRO
                                }
                                else
                                {
                                    mensaje = validacionesCampo.mensaje;
                                }
                            }
                        }
                    }
                    else if (valor.Length >= validacionesCampo.min && valor.Length <= validacionesCampo.max)
                    {
                        if (!string.IsNullOrEmpty(validacionesCampo.regex))
                        {
                            Regex reg = new Regex(validacionesCampo.regex, RegexOptions.IgnoreCase);
                            Match match = reg.Match(valor);

                            if (!match.Success)
                            {
                                mensaje = validacionesCampo.mensaje;
                            }
                        }
                    }
                    else
                    {
                        if (valor.Length > validacionesCampo.max)
                        {
                            valor = valor.Remove(validacionesCampo.max);

                            if (!string.IsNullOrEmpty(validacionesCampo.regex))
                            {
                                Regex reg = new Regex(validacionesCampo.regex, RegexOptions.IgnoreCase);
                                Match match = reg.Match(valor);

                                if (!match.Success)
                                {
                                    mensaje = validacionesCampo.mensaje;
                                }
                            }
                        }
                        else
                        {
                            mensaje = validacionesCampo.mensaje;
                        }
                    }
                }
            }

            resultado.Add("clave", clave);
            resultado.Add("valor", valor);
            resultado.Add("mensaje", mensaje);

            return resultado;
        }

        /// <summary>
        /// Permoite recuperar las validaciones definidas para cada campos
        /// que sera procesado por registro.
        /// </summary>
        /// <returns>Conjunto de validaciones por campo.</returns>
        private List<EntValidacionesCampo> obtenerValidacionesCampos()
        {
            if (validacionesCampos == null)
            {
                List<EntCatNom035> parametrizaciones = busNom035.obtenerCatalogo(37);
                EntCatNom035 parametrizacion = parametrizaciones.Find(item => "validacionesCampos".Equals(item.clave));

                if (parametrizacion != null && !string.IsNullOrEmpty(parametrizacion.valor))
                {
                    validacionesCampos = JsonTo.entidad<List<EntValidacionesCampo>>(parametrizacion.valor);
                }
            }

            return validacionesCampos;
        }

        /// <summary>
        /// Permite recuperar las referencias de los catalogos de los campos que asi
        /// lo requieran para las validaciones y el registro del empleado.
        /// </summary>
        /// <returns>Conjunto de referencias a los catalogos.</returns>
        private List<Dictionary<string, string>> obtenerCatalogosCampos()
        {
            if (referenciasCatalogosCampos == null)
            {
                List<EntCatNom035> parametrizaciones = busNom035.obtenerCatalogo(37);
                EntCatNom035 parametrizacion = parametrizaciones.Find(item => "referenciasCatalogosCampos".Equals(item.clave));

                if (parametrizacion != null && !string.IsNullOrEmpty(parametrizacion.valor))
                {
                    referenciasCatalogosCampos = JsonTo.entidad<List<Dictionary<string, string>>>(parametrizacion.valor);
                }
            }

            return referenciasCatalogosCampos;
        }

        /// <summary>
        /// Permite de terminar si el valor esta formado de solo digitos.
        /// </summary>
        /// <param name="valor">Caractes a validar</param>
        /// <returns>True si los caracteres son solo digitos, de lo contrario False.</returns>
        private bool soloDigitos(object valor)
        {
            string cadena = (valor == null ? "" : Convert.ToString(valor));

            Regex reg = new Regex("^[\\d]+$");
            Match match = reg.Match(cadena);

            return match.Success;
        }

        /// <summary>
        /// Permite reemplazar los caracteres no validos en una fecha, por "/".
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        private string reemplazarCaracteresFecha(object valor)
        {
            string fecha = Convert.ToString(valor).Trim();

            try
            {
                fecha = Convert.ToDateTime(valor).ToString("dd/MM/yyyy");
            }
            catch (Exception ex)
            {
                log.Error(ex.StackTrace);
            }

            fecha = Regex.Replace(fecha, @"([\.\,\;\:\-_\$\%\&\(\)\=\?\¿])", "/");

            return fecha;
        }
    }
}
