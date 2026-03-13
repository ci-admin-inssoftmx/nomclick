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

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceCargaMasivaCT
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceCargaMasivaCT : WebService
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /* Constantes de tipos de movimientos */
        private const string CONST_ALTA = "A";
        private const string CONST_BAJA = "B";
        private const string CONST_CAMBIO = "C";

        /* Constantes del los encabezados. */
        private const string CONST_EMPRESA = "Empresa Corporativa";
        private const string CONST_SUB_EMPRESA = "Empresa";
        private const string CONST_CT = "Centro de trabajo";
        private const string CONST_RESPONSABLE = "Responsable";
        private const string CONST_CALLE = "Calle";
        private const string CONST_NUM_EXT = "Número exterior";
        private const string CONST_NUM_INT = "Número interior";
        private const string CONST_TELEFONO = "Teléfono";
        private const string CONST_CP = "CP";
        private const string CONST_COLONIA = "Colonia";
        private const string CONST_SEGMENTO = "Segmento";
        private const string CONST_PUESTO = "Puesto";
        private const string CONST_AREA = "Área";
        private const string CONST_ERRORES = "Errores";

        /// <summary>
        /// Variable que contiene los encabezados el archivo de carga.
        /// </summary>
        private object[] CONST_ENCABEZADOS = { CONST_EMPRESA, CONST_SUB_EMPRESA, CONST_CT,
            CONST_RESPONSABLE, CONST_CALLE, CONST_NUM_EXT, CONST_NUM_INT, CONST_TELEFONO,
            CONST_CP, CONST_COLONIA, CONST_SEGMENTO, CONST_PUESTO, CONST_AREA
        };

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
        /// Mantiene el conjunto de registros correctos para alta.
        /// </summary>
        List<EntCentroDeTrabajo> registrosCorrectosAlta;

        /// <summary>
        /// Recupera los tipos de cargas masivas.
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerTiposCargas()
        {
            return busNom035.obtenerCatalogo(43);
        }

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
                                    //Se remueve del conjuto de encabezados aquellos que sean nulos y/o vacios.
                                    var headerItems = header.ItemArray.Where(item => item != null && !string.IsNullOrEmpty(item.ToString())).ToArray();
                                    respuesta = (headerItems.Length == CONST_ENCABEZADOS.Length);

                                    if (respuesta)
                                    {
                                        respuesta = (CONST_ENCABEZADOS.SequenceEqual(headerItems));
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
        /// <returns>Resultado de la validacion por registros procesado.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, Dictionary<string, object>> validarArchivoCargaMasiva()
        {
            Dictionary<string, Dictionary<string, object>> respuesta = new Dictionary<string, Dictionary<string, object>>();
            reiniciarVariables();

            if (Session["bytesArchivoCargaMasiva"] != null)
            {
                obtenerValidacionesCampos();
                obtenerCatalogosCampos();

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

                            //Se remueven las columnas con encabezados que sean nulos y/o vacios.
                            if (table.Columns.Count > CONST_ENCABEZADOS.Length)
                            {
                                while (table.Columns.Count > CONST_ENCABEZADOS.Length)
                                {
                                    table.Columns.RemoveAt(CONST_ENCABEZADOS.Length);
                                }
                            }

                            if (!table.Columns.Contains(CONST_ERRORES))
                            {
                                table.Columns.Add(new DataColumn(CONST_ERRORES, typeof(string)));
                            }

                            respuesta["respuestaA"] = procesarRegistrosCargaMasiva(table, CONST_ALTA, this.registrosCorrectosAlta);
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
            this.validacionesCampos = null;
            this.referenciasCatalogosCampos = null;
            this.catalogosAlmacenados = null;
            this.registrosCorrectosAlta = new List<EntCentroDeTrabajo>();

            Session["registrosCorrectosCargaMasivaA"] = null;
            Session["registrosIncorrectosCargaMasivaA"] = null;
            Session["registrosDuplicadosCargaMasiva"] = null;
            Session["registrosCreadosCargaMasiva"] = null;
            Session["registrosNoProcesadosCargaMasiva"] = null;
        }

        /// <summary>
        /// Procesa los registros con base al tipo de movimiento, los divide por esa categoria 
        /// posteriormento procede a validar registro por registro.
        /// </summary>
        /// <param name="table">Tabla de registros.</param>
        /// <param name="tipoMovimiento">Tipo de movimiento, Alta, Baja o Cambio.</param>
        /// <param name="registrosCorrectos">Conjunto donde se almacenaran temporalmente los registros correctos.</param>
        /// <returns>Resultado/Estadistica del procesamiento por tipo de movimiento.</returns>
        private Dictionary<string, object> procesarRegistrosCargaMasiva(DataTable table, string tipoMovimiento, List<EntCentroDeTrabajo> registrosCorrectos)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            DateTime horaInicio = DateTime.Now;
            DateTime horaFin = DateTime.Now;
            TimeSpan tiempoTotal = TimeSpan.Zero;

            int registrosLeidosContador = 0;
            int registrosIncorrectosContador = 0;
            int registrosCorrectosContador = 0;

            List<DataRow> rows = table.Select().ToList();

            if (rows != null && rows.Count > 0)
            {
                DataTable registrosIncorrectos = table.Clone();

                for (int iRow = 0; iRow < rows.Count; iRow++)
                {
                    registrosLeidosContador++;
                    DataRow row = rows[iRow];

                    Dictionary<string, object> datosEntidad = generarEntidad(row);
                    EntCentroDeTrabajo registro = datosEntidad["registro"] as EntCentroDeTrabajo;
                    StringBuilder mensajes = datosEntidad["mensajes"] as StringBuilder;

                    if (!string.IsNullOrEmpty(Convert.ToString(row[CONST_ERRORES])) || !string.IsNullOrEmpty(mensajes.ToString()))
                    {
                        registrosIncorrectosContador++;

                        row[CONST_ERRORES] = Convert.ToString(row[CONST_ERRORES]) + mensajes.ToString();

                        registrosIncorrectos.ImportRow(row);
                    }
                    else
                    {
                        registrosCorrectosContador++;

                        registrosCorrectos.Add(registro);
                    }
                }

                Session["registrosCorrectosCargaMasiva" + tipoMovimiento] = registrosCorrectos;
                Session["registrosIncorrectosCargaMasiva" + tipoMovimiento] = registrosIncorrectos;
            }

            horaFin = DateTime.Now;
            tiempoTotal = new TimeSpan(horaInicio.Ticks - horaFin.Ticks);

            respuesta["registrosLeidos"] = registrosLeidosContador;
            respuesta["registrosIncorrectos"] = registrosIncorrectosContador;
            respuesta["registrosCorrectos"] = registrosCorrectosContador;
            respuesta["horaInicio"] = horaInicio.ToString("hh:mm tt");
            respuesta["horaFin"] = horaFin.ToString("hh:mm tt");
            respuesta["tiempoTotal"] = tiempoTotal.ToString("hh\\:mm\\:ss");
            respuesta["fecha"] = DateTime.Now.ToString("dd/MM/yyyy");

            return respuesta;
        }

        /// <summary>
        /// Realiza el guardado de los registros correctos y permite identificar los registros duplicados.
        /// </summary>
        /// <returns>Resultado de la carga de registros correctos.</returns>
        [WebMethod(EnableSession = true)]
        public Dictionary<string, object> guardarRegistrosCargaMasiva()
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            List<Dictionary<string, object>> registrosDuplicadosProcesados = new List<Dictionary<string, object>>();
            int registrosCreadosContador = 0;
            int registrosNoProcesadosContador = 0;

            if (Session["registrosCorrectosCargaMasivaA"] != null)
            {
                List<EntCentroDeTrabajo> registros = Session["registrosCorrectosCargaMasivaA"] as List<EntCentroDeTrabajo>;

                foreach (EntCentroDeTrabajo registro in registros)
                {
                    int existe = existeRegistro(registro.infoEmpresa.IdEmpresa, registro.nombre);

                    if (existe >= 1)
                    {
                        manipularRegistrosDuplicados(registrosDuplicadosProcesados, registro);
                    }
                    else if (existe <= 0)
                    {
                        int estadoInsercion = insertarRegistro(registro);

                        if (estadoInsercion > 0)
                        {
                            registrosCreadosContador++;
                        }
                        else
                        {
                            registrosNoProcesadosContador++;
                        }
                    }
                }

                if (registrosDuplicadosProcesados.Count > 0)
                {
                    Session["registrosDuplicadosCargaMasiva"] = registrosDuplicadosProcesados;
                }

                Session["registrosCreadosCargaMasiva"] = registrosCreadosContador;
                Session["registrosNoProcesadosCargaMasiva"] = registrosNoProcesadosContador;
            }

            respuesta["registrosDuplicadosProcesados"] = registrosDuplicadosProcesados;
            respuesta["registrosCreados"] = registrosCreadosContador;
            respuesta["registrosNoProcesados"] = registrosNoProcesadosContador;

            return respuesta;
        }

        /// <summary>
        /// Manipula los registros duplicados.
        /// </summary>
        /// <param name="registrosDuplicadosProcesados"></param>
        /// <param name="registro"></param>
        private void manipularRegistrosDuplicados(List<Dictionary<string, object>> registrosDuplicadosProcesados, EntCentroDeTrabajo registro)
        {
            List<EntCentroDeTrabajo> registrosExistentes = obtenerRegistros(registro);
            EntCentroDeTrabajo registroExistente = null;

            if (registrosExistentes != null && registrosExistentes.Count > 0)
            {
                registroExistente = registrosExistentes.Find(item => item.nombre.Equals(registro.nombre, StringComparison.OrdinalIgnoreCase));
            }

            if (registroExistente != null)
            {
                registroExistente = obtenerInfoRegistro(registroExistente);

                int index = registrosDuplicadosProcesados.FindIndex(item => (item["registroExistente"] as EntCentroDeTrabajo).idCentroDeTrabajo == registroExistente.idCentroDeTrabajo);

                if (index >= 0)
                {
                    (registrosDuplicadosProcesados.ElementAt(index)["registrosDuplicados"] as List<EntCentroDeTrabajo>).Add(registro);
                }
                else
                {
                    Dictionary<string, object> duplicados = new Dictionary<string, object>();
                    List<EntCentroDeTrabajo> registrosDuplicados = new List<EntCentroDeTrabajo>();

                    registrosDuplicados.Add(registro);

                    duplicados["registroExistente"] = registroExistente;
                    duplicados["registrosDuplicados"] = registrosDuplicados;

                    registrosDuplicadosProcesados.Add(duplicados);
                }
            }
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
            int registrosActualizadosContador = 0;
            int registrosCreadosContador = 0;
            int registrosNoProcesadosContador = 0;

            if (Session["registrosDuplicadosCargaMasiva"] != null)
            {
                List<Dictionary<string, object>> duplicados = Session["registrosDuplicadosCargaMasiva"] as List<Dictionary<string, object>>;

                if (Session["registrosCreadosCargaMasiva"] != null)
                {
                    registrosCreadosContador = Convert.ToInt32(Session["registrosCreadosCargaMasiva"]);
                }

                if (Session["registrosNoProcesadosCargaMasiva"] != null)
                {
                    registrosNoProcesadosContador = Convert.ToInt32(Session["registrosNoProcesadosCargaMasiva"]);
                }

                if (tipoProceso == 3)//No procesar
                {
                    registrosNoProcesadosContador += duplicados.Count;
                }
                else
                {
                    foreach (Dictionary<string, object> registroDuplicado in duplicados)
                    {
                        EntCentroDeTrabajo registroExistente = registroDuplicado["registroExistente"] as EntCentroDeTrabajo;
                        List<EntCentroDeTrabajo> registrosDuplicados = registroDuplicado["registrosDuplicados"] as List<EntCentroDeTrabajo>;

                        if (registroExistente != null && registrosDuplicados != null && registrosDuplicados.Count > 0)
                        {
                            if (tipoProceso == 1)//Reemplazar
                            {
                                EntCentroDeTrabajo registro = registrosDuplicados.Last();
                                registro.idCentroDeTrabajo = registroExistente.idCentroDeTrabajo;
                                registro.idNivel = registroExistente.idNivel;

                                List<EntNivel> nivelesExistentes = serviceCentroDeTrabajo.obtenerNivelesOrganizacionales(3, registro.idCentroDeTrabajo);
                                List<int> borrarNiveles = new List<int>();
                                List<EntNivel> nuevosNiveles = new List<EntNivel>();

                                foreach (EntNivel nuevoNivel in registro.niveles)
                                {
                                    List<EntNivel> nuevoSubNiveles = new List<EntNivel>();
                                    EntNivel nivelExistente = nivelesExistentes.Find(item => item.descripcion.Equals(nuevoNivel.descripcion, StringComparison.OrdinalIgnoreCase));

                                    if (nivelExistente == null)
                                    {
                                        nivelExistente = new EntNivel();
                                        nivelExistente.subNiveles = new List<EntNivel>();
                                    }

                                    //Si el nivel de BBDD no existe en los niveles de la plantilla.
                                    foreach (EntNivel subNivelExistente in nivelExistente.subNiveles)
                                    {
                                        bool existe = nuevoNivel.subNiveles.Exists(item => item.descripcion.Equals(subNivelExistente.descripcion, StringComparison.OrdinalIgnoreCase));

                                        if (!existe)
                                        {
                                            borrarNiveles.Add(subNivelExistente.idNivel);
                                        }
                                    }

                                    //Si el nivel de la plantilla no existe en los niveles de BBDD.
                                    foreach (EntNivel nuevoSubNivel in nuevoNivel.subNiveles)
                                    {
                                        EntNivel existe = nivelExistente.subNiveles.Find(item => item.descripcion.Equals(nuevoSubNivel.descripcion, StringComparison.OrdinalIgnoreCase));

                                        if (existe == null)
                                        {
                                            nuevoSubNivel.idPadre = nivelExistente.idNivel;
                                            nuevoSubNiveles.Add(nuevoSubNivel);
                                        }
                                    }

                                    if (nuevoSubNiveles.Count > 0)
                                    {
                                        nuevoNivel.subNiveles = nuevoSubNiveles;
                                    }

                                    nuevoNivel.idNivel = nivelExistente.idNivel;
                                    nuevoNivel.idPadre = nivelExistente.idPadre;
                                    nuevosNiveles.Add(nuevoNivel);
                                }

                                //Se eliminan los niveles antes de aplicar la modificacion.
                                eliminarNiveles(borrarNiveles);
                                registro.niveles = nuevosNiveles;
                                registro.estatus = 1;

                                int estadoActualizacion = actualizarRegistro(registro);

                                if (estadoActualizacion > 0)
                                {
                                    registrosActualizadosContador++;
                                }
                                else
                                {
                                    if (registrosDuplicados.Count > 1)
                                    {
                                        registrosNoProcesadosContador += registrosDuplicados.Count;
                                    }
                                    else {
                                        registrosNoProcesadosContador++;
                                    }
                                }
                            }
                            else if (tipoProceso == 2)//Nuevo
                            {
                                foreach (EntCentroDeTrabajo registro in registrosDuplicados)
                                {
                                    List<EntCentroDeTrabajo> registrosExistentes = obtenerRegistros(registro);

                                    int valorMaximo = 1;
                                    foreach (EntCentroDeTrabajo r in registrosExistentes)
                                    {
                                        string[] valores = Regex.Split(r.nombre, @"[^\d]+");

                                        if (valores != null && valores.Length > 0)
                                        {
                                            string ultimoValor = string.IsNullOrEmpty(valores.Last()) ? "0" : valores.Last();
                                            int valor = Convert.ToInt32(ultimoValor);

                                            if (valor > valorMaximo)
                                            {
                                                valorMaximo = valor;
                                            }
                                        }
                                    }

                                    registro.nombre = registro.nombre.Replace(Convert.ToString(valorMaximo), string.Empty);
                                    registro.nombre = registro.nombre + Convert.ToString(++valorMaximo);

                                    int estadoInsercion = insertarRegistro(registro);

                                    if (estadoInsercion > 0)
                                    {
                                        registrosCreadosContador++;
                                    }
                                    else
                                    {
                                        registrosNoProcesadosContador++;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            respuesta["registrosActualizados"] = registrosActualizadosContador;
            respuesta["registrosCreados"] = registrosCreadosContador;
            respuesta["registrosNoProcesados"] = registrosNoProcesadosContador;

            return respuesta;
        }

        /// <summary>
        /// Permite determinar si un registro procesado existe en la plataforma.
        /// </summary>
        /// <param name="idEmpresa">Identificador del registro.</param>
        /// <param name="nombreCT">Nombre del registro.</param>
        /// <returns></returns>
        private int existeRegistro(int idEmpresa, string nombreCT)
        {
            return serviceCentroDeTrabajo.existeNombreCentroDeTrabajo(idEmpresa, nombreCT);
        }

        /// <summary>
        /// Se reutiliza el servicio de Alta de Centro de trabajo.
        /// </summary>
        /// <param name="registro">Informacion del registro correcto procesado.</param>
        /// <returns></returns>
        private int insertarRegistro(EntCentroDeTrabajo registro)
        {
            registro.estatus = 1;

            return serviceCentroDeTrabajo.agregarCentroDeTrabajo(registro);
        }

        /// <summary>
        /// Recupera el listado de centros de trabajo de una empresa.
        /// </summary>
        /// <param name="registro">Informacion del registro correcto procesado.</param>
        /// <returns></returns>
        private List<EntCentroDeTrabajo> obtenerRegistros(EntCentroDeTrabajo registro)
        {
            return serviceCentroDeTrabajo.obtenerCentrosDeTrabajoActivosYnoActivos(registro.infoEmpresa.IdEmpresa);
        }

        /// <summary>
        /// Recupera la informacion del registro existente.
        /// </summary>
        /// <param name="registro">Informacion del registro correcto procesado.</param>
        /// <returns></returns>
        private EntCentroDeTrabajo obtenerInfoRegistro(EntCentroDeTrabajo registro)
        {
            return serviceCentroDeTrabajo.obtenerInformacionCentroDeTrabajoPorId(registro.idCentroDeTrabajo);
        }

        /// <summary>
        /// Actualiza la informacion del registro.
        /// </summary>
        /// <param name="registro"></param>
        /// <returns></returns>
        private int actualizarRegistro(EntCentroDeTrabajo registro)
        {
            return serviceCentroDeTrabajo.modificarCentroDeTrabajo(registro, registro.idCentroDeTrabajo);
        }

        /// <summary>
        /// Permite eliminar los niveles.
        /// </summary>
        /// <param name="niveles"></param>
        /// <returns></returns>
        private bool eliminarNiveles(List<int> niveles)
        {
            return serviceCentroDeTrabajo.eliminarNiveles(niveles);
        }

        /// <summary>
        /// Perminte generar la entidad del registro, con base a los valores del registro procesado.
        /// </summary>
        /// <param name="row">Registro a procesar</param>
        /// <returns>Resultado del proceso del registro, en caso de error se adicionan los mensajes por campo.</returns>
        private Dictionary<string, object> generarEntidad(DataRow row)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            EntCentroDeTrabajo registro = new EntCentroDeTrabajo();
            StringBuilder mensajes = new StringBuilder();

            try
            {
                string empresa = !string.IsNullOrEmpty(Convert.ToString(row[CONST_SUB_EMPRESA])) ?
                Convert.ToString(row[CONST_SUB_EMPRESA]) : Convert.ToString(row[CONST_EMPRESA]);
                int idEmpresa = busCargaMasiva.obtenerIdEmpresa(empresa);

                for (int iCell = 0; iCell < CONST_ENCABEZADOS.Length; iCell++)
                {
                    int identificador = 0;
                    string campo = CONST_ENCABEZADOS[iCell].ToString();
                    string valor = row[iCell].ToString().Trim();

                    switch (campo)
                    {
                        case CONST_EMPRESA:
                        case CONST_SUB_EMPRESA:
                        case CONST_CT:
                            identificador = idEmpresa;
                            break;
                        case CONST_COLONIA:
                            if (registro.infoCP != null && !string.IsNullOrEmpty(registro.infoCP.CodigoPostal))
                            {
                                identificador = Convert.ToInt32(registro.infoCP.CodigoPostal);
                            }
                            break;
                        case CONST_SEGMENTO:
                        case CONST_PUESTO:
                        case CONST_AREA:
                            if (registro.niveles == null)
                            {
                                registro.niveles = new List<EntNivel>();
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
                        asignarValor(registro, campo, clave, valor);
                    }
                }
            }
            catch (Exception ex)
            {
                mensajes.Append("Su petición no pudo ser procesada.");
                log.Error(ex.StackTrace);
            }

            respuesta.Add("registro", registro);
            respuesta.Add("mensajes", mensajes);

            return respuesta;
        }

        /// <summary>
        /// Permite asignar el valor del campo que ya fue procesado
        /// a su correspondinte variable de la entidad de registro.
        /// </summary>
        /// <param name="registro">Entidad donde sara asignado el valor.</param>
        /// <param name="campo">Campo que determina a que variable sera asignado.</param>
        /// <param name="clave">Identificador en caso de ser un catalogo el valor.</param>
        /// <param name="valor">Valor que sera asignado.</param>
        /// <returns>Entidad con los valores asignados.</returns>
        private EntCentroDeTrabajo asignarValor(EntCentroDeTrabajo registro, string campo, object clave, string valor)
        {
            switch (campo)
            {
                case CONST_EMPRESA:
                case CONST_SUB_EMPRESA:
                    if (registro.infoEmpresa == null)
                    {
                        registro.infoEmpresa = new EntEmpresas();
                    }

                    if (soloDigitos(clave))
                    {
                        registro.infoEmpresa.IdEmpresa = Convert.ToInt32(clave);
                        registro.infoEmpresa.DescEmpresa = valor;
                    }
                    break;
                case CONST_CT:
                    registro.nombre = valor;
                    break;
                case CONST_RESPONSABLE:
                    registro.responsable = valor;
                    break;
                case CONST_CALLE:
                    registro.calle = valor;
                    break;
                case CONST_TELEFONO:
                    if (soloDigitos(valor))
                    {
                        registro.telefono = valor;
                    }
                    break;
                case CONST_NUM_EXT:
                    registro.numeroExterior = valor;
                    break;
                case CONST_NUM_INT:
                    registro.numeroInterior = valor;
                    break;
                case CONST_CP:
                    registro.infoCP = new EntCodigosPostales();
                    registro.infoCP.CodigoPostal = valor;

                    if (soloDigitos(valor))
                    {
                        registro.infoCP.IdCP = Convert.ToInt32(valor);
                    }
                    break;
                case CONST_COLONIA:
                    if (registro.infoCP != null && soloDigitos(clave))
                    {
                        registro.infoCP.IdColonia = Convert.ToString(clave);
                    }
                    break;
                case CONST_SEGMENTO:
                case CONST_PUESTO:
                case CONST_AREA:
                    if (!string.IsNullOrEmpty(valor))
                    {
                        EntNivel nivel = generarEntidadNiveles(campo, valor);

                        registro.niveles.Add(nivel);
                    }
                    break;
            }

            return registro;
        }

        /// <summary>
        /// Genera apartir de una cadena con valores separados por comas, 
        /// los nivel organizaciones (Segmento, Area y Puesto).
        /// </summary>
        /// <param name="campo"></param>
        /// <param name="valor"></param>
        /// <returns></returns>
        private EntNivel generarEntidadNiveles(string campo, string valor)
        {
            EntNivel nivelPadre = new EntNivel();
            List<string> niveles = new List<string>();

            if (valor.Contains(","))
            {
                niveles = valor.Split(',').ToList();
            }
            else
            {
                niveles.Add(valor);
            }

            if (niveles.Count > 0)
            {
                nivelPadre.descripcion = campo;
                nivelPadre.subNiveles = new List<EntNivel>();

                foreach (string nivel in niveles)
                {
                    if (!string.IsNullOrEmpty(nivel))
                    {
                        EntNivel subNivel = new EntNivel();
                        subNivel.descripcion = nivel.Trim();
                        subNivel.subNiveles = new List<EntNivel>();

                        bool existe = nivelPadre.subNiveles.Exists(item => item.descripcion.Equals(subNivel.descripcion, StringComparison.OrdinalIgnoreCase));

                        if (!existe)
                        {
                            nivelPadre.subNiveles.Add(subNivel);
                        }
                    }
                }
            }

            return nivelPadre;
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

            if (this.validacionesCampos != null && this.validacionesCampos.Count > 0)
            {
                EntValidacionesCampo validacionesCampo = this.validacionesCampos.Find(item => item.campo.Equals(campo));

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

                    if (validacionesCampo.catalogo && this.referenciasCatalogosCampos != null && this.referenciasCatalogosCampos.Count > 0)
                    {
                        Dictionary<string, string> referenciaCatalogo = this.referenciasCatalogosCampos.Find(item => item["campo"].Equals(campo));

                        if (referenciaCatalogo != null && !string.IsNullOrEmpty(referenciaCatalogo["referencia"]))
                        {
                            string campoCatalogo = referenciaCatalogo["campo"];
                            string referencia = referenciaCatalogo["referencia"];

                            if (this.catalogosAlmacenados == null)
                            {
                                this.catalogosAlmacenados = new Dictionary<string, object>();
                            }

                            if ("nivelesOrganizacionales".Equals(referencia) && nivelesPredeterminados.Contains(campo))
                            {
                                List<EntNivel> nivelesOrganizacionales = null;

                                if (this.catalogosAlmacenados.ContainsKey(Convert.ToString(identificador)))
                                {
                                    nivelesOrganizacionales = this.catalogosAlmacenados[Convert.ToString(identificador)] as List<EntNivel>;
                                }
                                else
                                {
                                    nivelesOrganizacionales = serviceCentroDeTrabajo.obtenerNivelesOrganizacionales(3, identificador);
                                    this.catalogosAlmacenados.Add(Convert.ToString(identificador), nivelesOrganizacionales);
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

                                if (this.catalogosAlmacenados.ContainsKey(campo))
                                {
                                    catalogo = this.catalogosAlmacenados[campo] as List<EntCatNom035>;
                                }
                                else
                                {
                                    catalogo = busCargaMasiva.obtenerCatalogo(referencia, identificador);

                                    if (!CONST_EMPRESA.Equals(campo) && !CONST_SUB_EMPRESA.Equals(campo) &&
                                        !CONST_CT.Equals(campo) && !CONST_COLONIA.Equals(campo))
                                    {
                                        this.catalogosAlmacenados.Add(campo, catalogo);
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
            if (this.validacionesCampos == null)
            {
                List<EntCatNom035> parametrizaciones = new BusNom035().obtenerCatalogo(37);
                EntCatNom035 parametrizacion = parametrizaciones.Find(item => "validacionesCamposCT".Equals(item.clave));

                if (parametrizacion != null && !string.IsNullOrEmpty(parametrizacion.valor))
                {
                    this.validacionesCampos = JsonTo.entidad<List<EntValidacionesCampo>>(parametrizacion.valor);
                }
            }

            return this.validacionesCampos;
        }

        /// <summary>
        /// Permite recuperar las referencias de los catalogos de los campos que asi
        /// lo requieran para las validaciones y el registro del registro.
        /// </summary>
        /// <returns>Conjunto de referencias a los catalogos.</returns>
        private List<Dictionary<string, string>> obtenerCatalogosCampos()
        {
            if (this.referenciasCatalogosCampos == null)
            {
                List<EntCatNom035> parametrizaciones = new BusNom035().obtenerCatalogo(37);
                EntCatNom035 parametrizacion = parametrizaciones.Find(item => "referenciasCatalogosCamposCT".Equals(item.clave));

                if (parametrizacion != null && !string.IsNullOrEmpty(parametrizacion.valor))
                {
                    this.referenciasCatalogosCampos = JsonTo.entidad<List<Dictionary<string, string>>>(parametrizacion.valor);
                }
            }

            return this.referenciasCatalogosCampos;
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

    }
}