using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusRoles : BusAbstracta
    {
        public List<EntRoles> ObtenerRolesActivosPorEmpresa(int IdEmpresa)
        {
            List<EntRoles> LstRoles = new DatRoles().GetListRolesActivosPorEmpresa(IdEmpresa);
            return LstRoles;
        }

        public List<EntRoles> ObtenerRolesActivosPorNombre(int IdEmpresa, string DescRol)
        {
            List<EntRoles> LstRoles = new DatRoles().GetListRolesActivosPorNombre(IdEmpresa, DescRol);
            return LstRoles;
        }

        public List<EntRoles> ObtenerRolesPorNombre(int IdEmpresa, string DescRol)
        {
            List<EntRoles> LstRoles = new DatRoles().GetListRolesPorNombre(IdEmpresa, DescRol);
            return LstRoles;
        }

        public void EliminarEmpresa(int IdRol)
        {
            int LineasAfectadas = new DatRoles().EliminarRol(IdRol);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un problema al eliminar el rol");
            }
        }

        public List<EntRoles> ObtenerRolesPorEmpresa(int IdEmpresa)
        {
            List<EntRoles> LstRoles = new DatRoles().GetListRolesPorEmpresa(IdEmpresa);
            return LstRoles;
        }

        public EntRoles ObtenerRolPorId(int IdRol)
        {
            EntRoles Rol = new DatRoles().GetRolPorId(IdRol);
            return Rol;
        }
    }
}
