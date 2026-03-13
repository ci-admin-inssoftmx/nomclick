using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRoles
    {
        //public int IdRol { get; set; }
        private int idRol;

        public int IdRol
        {
            get { return idRol; }
            set
            {
                if (value.ToString() == "")
                throw new ApplicationException("El rol es obligatorio");
                idRol = value;
            }
        }
        //public string DescRol { get; set; }

        private string descRol;

        public string DescRol
        {
            get { return descRol; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("El nombre del rol es obligatorio");
                descRol = value;
            }
        }


        public EntEmpresas Empresa { get; set; }
        public int Estatus { get; set; }

        private string descEstatus;

        public string DescEstatus
        {
            get
            {
                descEstatus = (Estatus == 1 ? "Activo" : "Inactivo");
                return descEstatus;
            }
        }
    }
}
