using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatTipoFiltroPlanFisico
    {

        private int idCatTipoFiltroPlanFisico;

        public int IdCatTipoFiltroPlanFisico
        {
            get { return idCatTipoFiltroPlanFisico; }
            set
            {
                if (value != 0)
                {
                    idCatTipoFiltroPlanFisico = value;
                }
                else {
                    throw new ApplicationException("Debe seleccionar el tipo de filtro.");
                }
            }
        }


        public string DescTipoFiltroPlanFisico { get; set; }
    }
}
