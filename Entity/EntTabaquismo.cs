using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntTabaquismo
    {
        public int IdTabaquismo { get; set; }
        public int Fuma { get; set; }
        public EntCatTabaquismoFrecuencia CatTabaquismoFrecuencia { get; set; }
        public string FrecuenciaDesc { get; set; }
        public int EdadInico { get; set; }
        public EntCatTabaquismoAnosHabito CatTabaquismoAnosHabito { get; set; }
        public EntCatTabaquismoExfumador CatTabaquismoExfumador { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }

        public int NumeroCigarrosDia { get; set; }
        public decimal AniosHabito { get; set; }

        public decimal IndiceTabaquico { get; set; }


    }
}
