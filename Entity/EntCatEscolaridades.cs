using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatEscolaridades
    {
        private int idCatEscolaridad;

        public int IdCatEscolaridad
        {
            get { return idCatEscolaridad; }
            set
            {
                idCatEscolaridad = value;
            }
        }


        public string DescCatEscolaridad { get; set; }
    }
}
