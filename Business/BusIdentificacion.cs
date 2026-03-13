using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusIdentificacion
    {
        private DatIdentificacion datIdentificacion = new DatIdentificacion();
        /// <summary>
        /// obtenerTrabajadoresPrimeraVez:
        /// Obtiene un listado de trabajodores por filtro primera vez.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Lista de trabajadores.</returns>
        public List<EntEmpleado> obtenerTrabajadoresPrimeraVez(int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatIdentificacion().obtenerTrabajadoresPrimeraVez(idEmpresa, idCentroDeTrabajo);
        }

        public List<EntEmpleado> obtenerTrabajadoresPrimeraVezSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatIdentificacion().obtenerTrabajadoresPrimeraVezSindicato(idEmpresa, idCentroDeTrabajo);
        }


      

        /// <summary>
        /// obtenerTrabajadoresNuevoIngreso:
        ///  Obtiene un listado de trabajodores por filtro Nuevo Ingreso.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Lista de trabajadores.</returns>
        public List<EntEmpleado> obtenerTrabajadoresNuevoIngreso(int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatIdentificacion().obtenerTrabajadoresNuevoIngreso(idEmpresa, idCentroDeTrabajo);
        }

        public List<EntEmpleado> obtenerTrabajadoresNuevoIngresoSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatIdentificacion().obtenerTrabajadoresNuevoIngresoSindicato(idEmpresa, idCentroDeTrabajo);
        }

        

        /// <summary>
        /// obtenerSeguimientoPorGuiaDeReferencia:
        /// 
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <param name="idGuia">Identificador de la Guia de referencia</param>
        /// <returns>Lista de trabajadores.</returns>
        public List<EntEmpleado> obtenerSeguimientoPorGuiaDeReferencia(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            return new DatIdentificacion().obtenerSeguimientoTrabajadoresPorIdGuia(idEmpresa, idCentroDeTrabajo, idGuia);
        }

        /// <summary>
        /// Metodo que obtiene las guias de seguimiento para una instancia de tipo
        /// Sindicato
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <param name="idCentroDeTrabajo"></param>
        /// <param name="idGuia"></param>
        /// <returns></returns>
        public List<EntEmpleado> obtenerSeguimientoPorGuiaDeReferenciaSindicato(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            return new DatIdentificacion().obtenerSeguimientoTrabajadoresPorIdGuiaSindicato(idEmpresa, idCentroDeTrabajo, idGuia);
        }


        /// <summary>
        /// obtenerListaResultadoGuiasPorTrabajador:
        /// 
        /// </summary>
        /// <param name="idEmpleado">Identificador del empleado.</param>
        /// <returns>Lista de trabajadores con resultados de guias.</returns>
        public List<EntEmpleado> obtenerListaResultadoGuiasPorTrabajador(int idEmpleado)
        {
            return new DatIdentificacion().obtenerListaResultadoGuiasPorTrabajador(idEmpleado);
        }

        /// <summary>
        /// obtenerGuiasDeReferencia:
        /// Método que recupera las guias de referencia.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>lista de guias.</returns>
        public List<EntGuiaReferencia> obtenerGuiasDeReferencia(int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatIdentificacion().obtenerGuiasDeReferencia(idEmpresa, idCentroDeTrabajo);
        }
        public List<EntGuiaReferencia> obtenerGuiasDeReferenciaSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatIdentificacion().obtenerGuiasDeReferenciaSindicato(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// guardarArchivo:
        /// Guarda los datos del archivo.
        /// </summary>
        /// <param name="archivo"> byte[] del archivo</param>
        /// <param name="extension">extension</param>
        /// <param name="nombreArchivo">nombre generado</param>
        /// <param name="idGuia">Identificador de la aguia</param>
        /// <param name="idEnvio">Identificador del envio</param>
        /// <returns> filas afectadas</returns>
        public int guardarArchivo(byte[] archivo, string extension, string nombreArchivo, int idGuia, int idEnvio)
        {
            return new DatIdentificacion().guardarArchivo(archivo, extension, nombreArchivo, idGuia, idEnvio);
        }

        /// <summary>
        /// obtenerArchivosSeguimiento:
        /// Recupera el archvo guardado para el seguimiento.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <param name="idGuia">Identificador de la aguia</param>
        /// <param name="idEnvio">Identificador del envio</param>
        /// <returns>Datos del archivo</returns>
        public EntArchivosIdentificacion obtenerArchivosSeguimiento(int idEmpresa, int idCentroDeTrabajo, int idGuia, int idEnvio)
        {
            return new DatIdentificacion().obtenerArchivoSeguimiento(idEmpresa,idCentroDeTrabajo,idGuia,idEnvio);
        }

        /// <summary>
        /// ontenerArchivoBinario:
        /// Obtiene un byte[]
        /// </summary>
        /// <param name="idArchivo">Identificador del archivo.</param>
        /// <returns>byte[] del archivo.</returns>
        public byte[] ontenerArchivoBinario(int idArchivo)
        {
            return new DatIdentificacion().obtenerArchivoBinario(idArchivo);
        }

        /// <summary>
        /// elimarArchivoSeguimiento:
        /// Elimina de Base de datos un archivo.
        /// </summary>
        /// <param name="idArchivo">Identificador del archivo.</param>
        /// <returns> filas afactedas.</returns>
        public int elimarArchivoSeguimiento(int idArchivo)
        {
            return new DatIdentificacion().eliminarArchivoSeguimiento(idArchivo);
        }

        /// <summary>
        /// Recupera conjunto de empleados con un seguimiento.
        /// </summary>
        /// <param name="idEvaluacion">Indentificador de la evaluacion.</param>
        /// <param name="idGuia">Identificador de la guia de referencia.</param>
        /// <returns>Conjunto de empleados con un seguimiento.</returns>
        public List<EntDiagnostico> obtenerEmpleadosSeguimiento(int idEvaluacion, int idGuia)
        {
            return new DatIdentificacion().obtenerEmpleadosSeguimiento(idEvaluacion, idGuia);
        }
        public List<EntRespuestasGuias> obtenerRespuestasTrabajadorPorGuia(int idGuia, int idEnvio )
        {
            return new DatIdentificacion().obtenerRespuestasTrabajadorPorGuia(idGuia,idEnvio);
        }

        public List<EntCatNom035> obtenerPlantillaGuia(int idGrupo, string clave)
        {
            return new DatIdentificacion().obtenerPlantillaGuia(idGrupo, clave);
        }
        
        public EntEmpleado obtenerEmpleadoPorIdEnvio(int idEnvio, int idEvaluacion)
        {
            return new DatIdentificacion().obtenerEmpleadoPorIdEnvio(idEnvio, idEvaluacion);
        }

        public EntEmpleado obtenerEmpleadoIdEnvio(int idEnvio)
        {
            return new DatIdentificacion().obtenerEmpleadoIdEnvio(idEnvio);
        }

        public int obtenerSeccionesPorGuia(int idGuia)
        {
            return new DatIdentificacion().obtenerSeccionesPorGuia(idGuia);
        }
        public List<EntCatNom035> obtenerParametrosPlantillaCuestionario(string claveGuia)
        {
            return new DatIdentificacion().obtenerParametrosPlantillaCuestionario(claveGuia);
        }

        public byte[] obtenerLogoEmpresa(int idEmpresa)
        {
            return new DatIdentificacion().obtenerImagenEmpresa(idEmpresa);
        }
    }
}
