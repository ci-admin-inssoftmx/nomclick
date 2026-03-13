using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntHabitosEjercicio
    {
        public int IdHabitosEjercicio { get; set; }
        public int RealizaEjercicio { get; set; }
        public string Cual { get; set; }
        public string Frecuencia { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }


    }
}
