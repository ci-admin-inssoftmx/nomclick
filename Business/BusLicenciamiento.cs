using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{

    public class BusLicenciamiento
    {
        /// <summary>
        ///  Obtiene la información de licenciamiento por empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <returns>Lista de sub-empresas.</returns>
        public List<EntLicenciamiento> obtenerLicenciasPorSubEmpresas(int idEmpresa) {
            return new DatLicenciamiento().obtenerLicenciasPorSubEmpresas(idEmpresa);
        }

        public List<EntLicenciamiento> obtenerLicenciasPorEmpresas(int idEmpresa)
        {
            return new DatLicenciamiento().obtenerLicenciasPorEmpresas(idEmpresa);
        }

        
        /// <summary>
        /// Obtiene la información de licencias por centro de trabajo.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa</param>
        /// <returns>Lista de Centros de trabajo</returns>
        public List<EntLicenciamiento> obtenerLicenciasPorCentrosDeTrabajo(int idEmpresa)
        {
            return new DatLicenciamiento().obtenerLicenciasPorCentrosDeTrabajo(idEmpresa);
        }
    }
}
