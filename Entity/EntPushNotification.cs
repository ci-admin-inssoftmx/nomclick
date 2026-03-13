using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntPushNotification
    {
        public int IdNotificacion { get; set; }

        public EntEmpleado Empleado { get; set; }

        public string IdToken { get; set; }

        public int IdEstatus { get; set; }

        public DateTime FechaNotificacion { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public EntCatDevice Device { get; set; }

        public EntCatIdiomas CatIdiomas  { get; set; }


    }
}
