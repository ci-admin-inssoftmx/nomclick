using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatEstatus
    {
        //public int IdEstatus { get; set; }
        private int idEstatus;

        public int IdEstatus
        {
            get { return idEstatus; }
            set
            {
                if (value.ToString() == "")
                    throw new ApplicationException("El estatus es obligatorio");
                idEstatus = value;
            }
        }

        public string DescripcionEstatus { get; set; }
        public EntEmpresas IdEmpresa { get; set; }
        public int Estatus { get; set; }
    }
}
