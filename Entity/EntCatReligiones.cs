using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatReligiones
    {
        //public int IdCatReligion { get; set; }
        private int idCatReligion;

        public int IdCatReligion
        {
            get { return idCatReligion; }
            set
            {
                idCatReligion = value;
            }
        }

        public string DescCatReligion { get; set; }



    }
}
