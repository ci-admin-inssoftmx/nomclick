using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System.Collections.Generic;

namespace com.inssoftmx.Business
{
    public class BusCargaMasiva
    {
        /// <summary>
        /// Variable de instancia que hace referencia al objeto de Data.
        /// El objeto Data se encarga de hacer las peticiones a BBDD.
        /// </summary>
        private DatCargaMasiva datCargaMasiva = new DatCargaMasiva();

        /// <summary>
        /// Obtiene el catalogo con base a una consulta y si es requerido el identificador.
        /// </summary>
        /// <param name="consulta">Consulta del catalogo.</param>
        /// <param name="identificador">Identificador del catalogo</param>
        /// <returns>Conjunto de opciones del catalogo.</returns>
        public List<EntCatNom035> obtenerCatalogo(string consulta, int identificador)
        {
            return datCargaMasiva.obtenerCatalogo(consulta, identificador);
        }

        /// <summary>
        /// Verifica si existe el empleado, por RFC o CURP o AP, AM, Nombres y Fecha nacimiento.
        /// </summary>
        /// <param name="empleado">Datos del empleado.</param>
        /// <returns>Si el empleado existe retorna los datos del Empleado.</returns>
        public EntEmpleado existeEmpleado(EntEmpleado empleado)
        {
            return datCargaMasiva.existeEmpleado(empleado);
        }

        /// <summary>
        /// Obtiene el identificador de la empresa con base a la coincidencia del nombre de una empresa.
        /// </summary>
        /// <param name="empresa">Nombre de la empresa</param>
        /// <returns>Identificador de la empresa.</returns>
        public int obtenerIdEmpresa(string empresa)
        {
            return datCargaMasiva.obtenerIdEmpresa(empresa);
        }
    }
}
