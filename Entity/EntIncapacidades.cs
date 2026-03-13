using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntIncapacidades
    {
        public int IdIncapacidad { get; set; }
        public EntCatIncapacidades CatIncapacidad { get; set; }
        public int PadeceIncapacidad { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }
    }
}
