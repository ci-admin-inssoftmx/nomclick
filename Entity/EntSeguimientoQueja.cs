using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntSeguimientoQueja
    {
        /// <summary>
        /// ticket de id segimiento de queja
        /// </summary>
        public int idSegimiento { set; get; }
        /// <summary>
        /// ticket de segimiento de queja
        /// </summary>
        public string ticket { set; get; }
        /// <summary>
        /// titulo de seguimiento
        /// </summary>
        public string titulo { set; get; }
        /// <summary>
        /// descripcion del seguimiento
        /// </summary>
        public string seguimiento { set; get; }
        /// <summary>
        /// archivo por seguimiento
        /// </summary>
        public byte[] binario { set; get; }
    }
}
