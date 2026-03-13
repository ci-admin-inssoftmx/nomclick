using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusSegmentacionOrganizacional
    {

        public int InsertSegmentacionOrganizacional(int IdEmpleado, string privilegios)
        {
            string Privilegios = privilegios.TrimEnd(',');
            var lineasAfectadas = new DatSegmentacionOrganizacional().InsertSegmentacionOrganizacional(IdEmpleado, Privilegios);
            return lineasAfectadas;
        }

        public int UpdateSegmentacionOrganizacional(int IdEmpleado, string privilegios)
        {
            int lineasAfectadas = 0;
            string valPrivilegios = "";
            string Privilegios = privilegios.TrimEnd(',');
            valPrivilegios = new DatSegmentacionOrganizacional().validarEmpleado(IdEmpleado);
            if (valPrivilegios == "0")
            {
               lineasAfectadas = new DatSegmentacionOrganizacional().InsertSegmentacionOrganizacional(IdEmpleado, Privilegios);
            }
            else
            {
                if (!string.IsNullOrEmpty(Privilegios))
                    lineasAfectadas = new DatSegmentacionOrganizacional().UpdateSegmentacionOrganizacional(IdEmpleado, Privilegios);
            }

            return lineasAfectadas;
        }

        public EntSegmentacionOrganizacional ObtenerEntSegmentacionOrganizacional(int idEmpleado)
        {
            EntSegmentacionOrganizacional LstEntSegmentacionOrganizacional = new DatSegmentacionOrganizacional().GetListSegmentacionOrganizacional(idEmpleado);
            return LstEntSegmentacionOrganizacional;
        }
        public EntEmpleado ObtenerEntEmpleado(string NoColaborador,int idEmpresa)
        {
            EntEmpleado LstEntEmpleado = new DatSegmentacionOrganizacional().GetEmpleado(NoColaborador, idEmpresa);
            return LstEntEmpleado;
        }

        public EntSegmentacionOrganizacional obtenerDatosEmpleadoUnidadNegocio(int idEmpleado)
        {
            EntSegmentacionOrganizacional unidadNegocio = new DatSegmentacionOrganizacional().UnidadNegocio(idEmpleado);
            return unidadNegocio;
        }

        public List<EntCatUnidadNegocio> obtenerPrivilegiosAlta(string Privilegios, int IdEmpresa)
        {
            List<EntCatUnidadNegocio> LstEntSegmentacionOrganizacional = new DatSegmentacionOrganizacional().GetPrivilegios(Privilegios,  IdEmpresa);
            return LstEntSegmentacionOrganizacional;
        }
     
          

    }
}
