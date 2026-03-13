using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatNacionalidades
    {
        private int idCatNacionalidad;

        public int IdCatNacionalidad
        {
            get { return idCatNacionalidad; }
            set
            {
               
                idCatNacionalidad = value;
            }
        }


        public string DescCatNacionalidad { get; set; }
    }
}
