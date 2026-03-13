using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRetos
    {

        public int IdReto { get; set; }
        public string NombreReto { get; set; }

        public string fechaInicio;
        public string fechaFin;
        public string ValorReto { get; set; }
        public string DescPremio { get; set; }
        public string Premio { get; set; }

        public string FechaInicio { get; set; }

        public string FechaFin{ get; set; }
        public EntCatCategoria Categoria { get; set; }
        public string DescSubCategoria { get; set; }
        public EntTipoReto TipoReto { get; set; }
        public int IdTipoReto { get; set; }
        public EntEmpleado Empleado { get; set; }
        public int IdTipoUsuario { get; set; }
        public string DescTipoUsuario { get; set; }
        public int IdEstatus { get; set; }
        public string DescEstatus { get; set; }
        public string IdSubCategoria { get; set; }
        public string Retador { get; set; }
        public int IdEmpresa { get; set; }

    }
}
