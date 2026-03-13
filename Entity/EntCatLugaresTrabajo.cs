using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCatLugaresTrabajo
    {
        //public int IdCatLugarTrabajo { get; set; }

        private int idCatLugarTrabajo;

        public int IdCatLugarTrabajo
        {
            get { return idCatLugarTrabajo; }
            set
            {
                //if (value.ToString() == "0")
                //    throw new ApplicationException("El lugar de trabajo es obligatorio");
                idCatLugarTrabajo = value;
            }
        }

        public string DescCatLugarTrabajo { get; set; }

        public EntEmpresas Empresa { get; set; }

        public int Estatus { get; set; }
        public EntCatRegionPlanta RegionPlanta { get; set; }

    }
}
