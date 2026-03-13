using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatTipoActividadDeportiva
    {
        //public int IdTipoActividadDeportiva { get; set; }

        private int idTipoActividadDeportiva;

        public int IdTipoActividadDeportiva
        {
            get { return idTipoActividadDeportiva; }
            set
            {
                if (value != 0 )
                {
                    idTipoActividadDeportiva = value;
                }
                else {
                    throw new ApplicationException("Debes seleccionar una opcion valida");
                }
            }
        }


        public string DescActividadDeportiva { get; set; }
    }
}
