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
    /// Descripción breve de ServiceCargaMasivaEmpresas
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceCargaMasivaEmpresas : WebService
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
        private const string CONST_NUM_LICENCIAS = "Número de licencias asignadas";
        private const string CONST_BAJO_DEMANDA = "Licencias bajo demanda";
        private const string CONST_EMPRESA = "Empresa Corporativa";
        private const string CONST_SUB_EMPRESA = "Empresa";
        private const string CONST_GIRO = "Giro";
        private const string CONST_RFC = "RFC";
        private const string CONST_RAZON_SOCIAL = "Denominación o Razón social";
        private const string CONST_REPRESENTANTE = "Representante legal";
        private const string CONST_CALLE = "Calle";
        private const string CONST_NUM_EXT = "Número exterior";
        private const string CONST_NUM_INT = "Número interior";
        private const string CONST_CP = "CP";
        private const string CONST_COLONIA = "Colonia";
        private const string CONST_TELEFONO = "Teléfono";
        private const string CONST_AVISO = "Aviso de privacidad";
        private const string CONST_ERRORES = "Errores";

        /// <summary>
        /// Variable que contiene los encabezados el archivo de carga.
        /// </summary>
        private object[] CONST_ENCABEZADOS = { CONST_NUM_LICENCIAS, CONST_BAJO_DEMANDA, CONST_EMPRESA,
                CONST_SUB_EMPRESA, CONST_GIRO, CONST_RFC, CONST_RAZON_SOCIAL, CONST_REPRESENTANTE,
                CONST_CALLE, CONST_NUM_EXT, CONST_NUM_INT, CONST_CP, CONST_COLONIA, CONST_TELEFONO,
                CONST_AVISO
            };

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusCargaMasiva.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusCargaMasiva busCargaMasiva = new BusCargaMasiva();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusEmpresas.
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
        /// Variable de instancia, que hace referencia al objecto de ServiceSubEmpresa.
        /// </summary>
        private ServiceSubEmpresa serviceSubEmpresa = new ServiceSubEmpresa();

        /// <summary>
        /// Mantiene el conjunto de registros correctos para alta.
        /// </summary>
        List<EntEmpresas> registrosCorrectosAlta;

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
            this.registrosCorrectosAlta = new List<EntEmpresas>();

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
        private Dictionary<string, object> procesarRegistrosCargaMasiva(DataTable table, string tipoMovimiento, List<EntEmpresas> registrosCorrectos)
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
                    EntEmpresas registro = datosEntidad["registro"] as EntEmpresas;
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
                List<EntEmpresas> registros = Session["registrosCorrectosCargaMasivaA"] as List<EntEmpresas>;

                foreach (EntEmpresas registro in registros)
                {
                    bool existe = existeRegistro(registro);

                    if (existe)
                    {
                        manipularRegistrosDuplicados(registrosDuplicadosProcesados, registro);
                    }
                    else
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
        private void manipularRegistrosDuplicados(List<Dictionary<string, object>> registrosDuplicadosProcesados, EntEmpresas registro)
        {
            List<EntEmpresas> registrosExistentes = obtenerRegistros(registro);
            EntEmpresas registroExistente = null;

            if (registrosExistentes != null && registrosExistentes.Count > 0)
            {
                registroExistente = registrosExistentes.Find(item => obtenerInfoRegistro(item).RFC.Equals(registro.RFC, StringComparison.OrdinalIgnoreCase));
            }

            if (registroExistente != null)
            {
                registroExistente = obtenerInfoRegistro(registroExistente);

                int index = registrosDuplicadosProcesados.FindIndex(item => (item["registroExistente"] as EntEmpresas).IdEmpresa == registroExistente.IdEmpresa);

                if (index >= 0)
                {
                    (registrosDuplicadosProcesados.ElementAt(index)["registrosDuplicados"] as List<EntEmpresas>).Add(registro);
                }
                else
                {
                    Dictionary<string, object> duplicados = new Dictionary<string, object>();
                    List<EntEmpresas> registrosDuplicados = new List<EntEmpresas>();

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
                        EntEmpresas registroExistente = registroDuplicado["registroExistente"] as EntEmpresas;
                        List<EntEmpresas> registrosDuplicados = registroDuplicado["registrosDuplicados"] as List<EntEmpresas>;

                        if (registroExistente != null && registrosDuplicados != null && registrosDuplicados.Count > 0)
                        {
                            if (tipoProceso == 1)//Reemplazar
                            {
                                EntEmpresas registro = registrosDuplicados.Last();
                                registro.IdEmpresa = registroExistente.IdEmpresa;
                                registro.Estatus = 1;

                                bool estadoActualizacion = actualizarRegistro(registro);

                                if (estadoActualizacion)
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
                                foreach (EntEmpresas registro in registrosDuplicados)
                                {
                                    List<EntEmpresas> registrosExistentes = obtenerRegistros(registro);
                                    bool existeDesc = registrosExistentes.Exists(item => item.DescEmpresa.StartsWith(registro.DescEmpresa));

                                    if (existeDesc)
                                    {
                                        int valorMaximo = 1;

                                        foreach (EntEmpresas r in registrosExistentes)
                                        {
                                            if (r.DescEmpresa.StartsWith(registro.DescEmpresa))
                                            {
                                                string[] valores = Regex.Split(r.DescEmpresa, @"[^\d]+");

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
                                        }

                                        registro.DescEmpresa = registro.DescEmpresa.Replace(Convert.ToString(valorMaximo), string.Empty);
                                        registro.DescEmpresa = registro.DescEmpresa + Convert.ToString(++valorMaximo);
                                    }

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
        /// <param name="registro"></param>
        /// <returns></returns>
        private bool existeRegistro(EntEmpresas registro)
        {
            return serviceSubEmpresa.existeRFC(registro.RFC);
        }

        /// <summary>
        /// Se reutiliza el servicio de Alta de Centro de trabajo.
        /// </summary>
        /// <param name="registro">Informacion del registro correcto procesado.</param>
        /// <returns></returns>
        private int insertarRegistro(EntEmpresas registro)
        {
            registro.Estatus = 1;
            string[] datos = generarArreglo(registro);

            return serviceSubEmpresa.AgregarSubEmpresa(datos);
        }

        /// <summary>
        /// Recupera el listado de sub-empresas de una empresa.
        /// </summary>
        /// <param name="registro">Informacion del registro correcto procesado.</param>
        /// <returns></returns>
        private List<EntEmpresas> obtenerRegistros(EntEmpresas registro)
        {
            return serviceSubEmpresa.ObtenerSubEmpresas(registro.idEmpresaPadre);
        }

        /// <summary>
        /// Recupera la informacion del registro existente.
        /// </summary>
        /// <param name="registro">Informacion del registro correcto procesado.</param>
        /// <returns></returns>
        private EntEmpresas obtenerInfoRegistro(EntEmpresas registro)
        {
            return serviceSubEmpresa.ObtenerSubEmpresaPorId(registro.IdEmpresa);
        }

        /// <summary>
        /// Actualiza la informacion del registro.
        /// </summary>
        /// <param name="registro"></param>
        /// <returns></returns>
        private bool actualizarRegistro(EntEmpresas registro)
        {
            string[] datos = generarArreglo(registro);
            string codigo = serviceSubEmpresa.ModificarSubEmpresa(datos);

            return "01".Equals(codigo);
        }

        /// <summary>
        /// Permite generar el arreglo con los datos de la empresa.
        /// </summary>
        /// <param name="registro"></param>
        /// <returns></returns>
        private string[] generarArreglo(EntEmpresas registro)
        {
            string licencias = registro.eslicenciBajoDemanda > 0 ? "SI" : Convert.ToString(registro.licenciasAsignadas);

            return new string[]
            {
                Convert.ToString(registro.IdEmpresaPadre),
                registro.DescEmpresa,
                registro.RFC,
                registro.RazonSocial,
                registro.RepresentanteLegal,
                registro.CodigoPostal.CodigoPostal,
                registro.CodigoPostal.IdColonia,
                registro.Calle,
                registro.NumeroExterior,
                registro.NumeroInterior,
                registro.AvisoPrivacidad,
                "",
                "",
                Convert.ToString(registro.Estatus),
                Convert.ToString(registro.IdEmpresa),
                registro.ClaveGiro,
                registro.Telefono,
                licencias
            };
        }

        /// <summary>
        /// Perminte generar la entidad del registro, con base a los valores del registro procesado.
        /// </summary>
        /// <param name="row">Registro a procesar</param>
        /// <returns>Resultado del proceso del registro, en caso de error se adicionan los mensajes por campo.</returns>
        private Dictionary<string, object> generarEntidad(DataRow row)
        {
            Dictionary<string, object> respuesta = new Dictionary<string, object>();
            EntEmpresas registro = new EntEmpresas();
            StringBuilder mensajes = new StringBuilder();

            try
            {
                string empresa = Convert.ToString(row[CONST_EMPRESA]);
                int idEmpresa = busCargaMasiva.obtenerIdEmpresa(empresa);

                for (int iCell = 0; iCell < CONST_ENCABEZADOS.Length; iCell++)
                {
                    int identificador = 0;
                    string campo = CONST_ENCABEZADOS[iCell].ToString();
                    string valor = row[iCell].ToString().Trim();

                    switch (campo)
                    {
                        case CONST_NUM_LICENCIAS:
                            string bajoDemanda = Convert.ToString(row[CONST_BAJO_DEMANDA]);

                            if (!string.IsNullOrEmpty(bajoDemanda) && ("SÍ".Equals(bajoDemanda, StringComparison.OrdinalIgnoreCase)))
                            {
                                continue;
                            }
                            break;
                        case CONST_EMPRESA:
                            if (idEmpresa > 0)
                            {
                                identificador = idEmpresa;
                            }
                            break;
                        case CONST_COLONIA:
                            if (registro.CodigoPostal != null && !string.IsNullOrEmpty(registro.CodigoPostal.CodigoPostal))
                            {
                                identificador = Convert.ToInt32(registro.CodigoPostal.CodigoPostal);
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
        private EntEmpresas asignarValor(EntEmpresas registro, string campo, object clave, string valor)
        {
            switch (campo)
            {
                case CONST_NUM_LICENCIAS:
                    if (soloDigitos(valor))
                    {
                        registro.licenciasAsignadas = Convert.ToInt32(valor);
                    }
                    break;
                case CONST_BAJO_DEMANDA:
                    if (!string.IsNullOrEmpty(valor) && ("SÍ".Equals(valor, StringComparison.OrdinalIgnoreCase)))
                    {
                        registro.eslicenciBajoDemanda = 1;
                    }
                    break;
                case CONST_EMPRESA:
                    if (soloDigitos(clave))
                    {
                        registro.IdEmpresaPadre = Convert.ToInt32(clave);
                    }
                    break;
                case CONST_SUB_EMPRESA:
                    if (!string.IsNullOrEmpty(valor))
                    {
                        registro.DescEmpresa = valor;
                    }
                    break;
                case CONST_GIRO:
                    if (clave != null && clave is EntCatNom035)
                    {
                        registro.ClaveGiro = (clave as EntCatNom035).clave;
                    }
                    break;
                case CONST_RFC:
                    if (!string.IsNullOrEmpty(valor))
                    {
                        registro.RFC = valor;
                    }
                    break;
                case CONST_RAZON_SOCIAL:
                    if (!string.IsNullOrEmpty(valor))
                    {
                        registro.RazonSocial = valor;
                    }
                    break;
                case CONST_REPRESENTANTE:
                    if (!string.IsNullOrEmpty(valor))
                    {
                        registro.RepresentanteLegal = valor;
                    }
                    break;
                case CONST_CALLE:
                    registro.Calle = valor;
                    break;
                case CONST_NUM_EXT:
                    registro.NumeroExterior = valor;
                    break;
                case CONST_NUM_INT:
                    registro.NumeroInterior = valor;
                    break;
                case CONST_CP:
                    registro.CodigoPostal = new EntCodigosPostales();
                    registro.CodigoPostal.CodigoPostal = valor;

                    if (soloDigitos(valor))
                    {
                        registro.CodigoPostal.IdCP = Convert.ToInt32(valor);
                    }
                    break;
                case CONST_COLONIA:
                    if (registro.CodigoPostal != null && soloDigitos(clave))
                    {
                        registro.CodigoPostal.IdColonia = Convert.ToString(clave);
                    }
                    break;
                case CONST_TELEFONO:
                    if (soloDigitos(valor))
                    {
                        registro.Telefono = valor;
                    }
                    break;
                case CONST_AVISO:
                    registro.AvisoPrivacidad = valor;
                    break;
            }

            return registro;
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

                            List<EntCatNom035> catalogo = null;
                            EntCatNom035 opcion = null;

                            if (this.catalogosAlmacenados.ContainsKey(campo))
                            {
                                catalogo = this.catalogosAlmacenados[campo] as List<EntCatNom035>;
                            }
                            else
                            {
                                catalogo = busCargaMasiva.obtenerCatalogo(referencia, identificador);

                                if (!CONST_EMPRESA.Equals(campo) && !CONST_NUM_LICENCIAS.Equals(campo) &&
                                    !CONST_BAJO_DEMANDA.Equals(campo) && !CONST_COLONIA.Equals(campo))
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
                EntCatNom035 parametrizacion = parametrizaciones.Find(item => "validacionesCamposEmpresas".Equals(item.clave));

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
                EntCatNom035 parametrizacion = parametrizaciones.Find(item => "referenciasCatalogosCamposEmpresas".Equals(item.clave));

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