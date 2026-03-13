using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatEstadoCivil
    {
        //public int IdCatEstadoCivil { get; set; }
        private int idCatEstadoCivil;

        public int IdCatEstadoCivil
        {
            get { return idCatEstadoCivil; }
            set
            {
                idCatEstadoCivil = value;
            }
        }


        public string DescCatEstadoCivil { get; set; }
    }
}
