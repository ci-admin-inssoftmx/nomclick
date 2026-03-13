using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntArchivosBuzonQueja
    {
        /// <summary>
        /// ticket de segimiento de queja
        /// </summary>
        public string ticket { set; get; }
        /// <summary>
        /// nombre del archivo del ticket
        /// </summary>
        public string nombre { set; get; }
        /// <summary>
        /// extension del archivo del ticket
        /// </summary>
        public string extension { set; get; }
        /// <summary>
        /// archivo por ticket
        /// </summary>
        public byte[] binario { set; get; }
    }
}
