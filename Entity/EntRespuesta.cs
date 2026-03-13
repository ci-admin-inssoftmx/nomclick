using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRespuesta
    {
        //mensaje de seguimiento de logs
        public string mensaje { get; set; }
        //variable que siempre se inicialice con el valor false
        public bool respuesta { get; set; }
        //variable para saber si es una exceptcion
        public bool esExcepcion { get; set; }
        //variable para retornar el ticket que  se inserto en buzon
        public String ticket { get; set; }
        //variable para retornar el idSeguimiento que  se inserto en seguimiento
        public int idSeguimiento { get; set; }
    }
}
