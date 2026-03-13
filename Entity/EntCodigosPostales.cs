using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntCodigosPostales
    {
        public int IdCP { get; set; }
        //public string CodigoPostal { get; set; }
        private string codigoPostal;

        public string CodigoPostal
        {
            get { return codigoPostal; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //    throw new ApplicationException("El código postal es obligatorio");
                codigoPostal = value;
            }
        }


        private string idColonia;

        public string IdColonia
        {
            get { return idColonia; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //    throw new ApplicationException("La colonia es obligatoria");
                idColonia = value;
            }
        }


        public string DescColonia { get; set; }
        public string IdTipoColonia { get; set; }
        public string DescTipoColonia { get; set; }
        public string IdDelegacionMunicipio { get; set; }
        public string DescDelegacionMunicipio { get; set; }
        public string IdCiudad { get; set; }
        public string DescCiudad { get; set; }
        public int IdEstado { get; set; }
        public string DescEstado { get; set; }
        public string DescTipoZona { get; set; }
        public int IdPais { get; set; }
        public string DescPais { get; set; }
    }
}
