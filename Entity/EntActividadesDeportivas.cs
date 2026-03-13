using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntActividadesDeportivas
    {
        public int IdActividadDeportiva { get; set; }
        private string nombreActividadDeportiva;
        public string NombreActividadDeportiva
        {
            get { return nombreActividadDeportiva; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    nombreActividadDeportiva = value;
                }
                else {
                    throw new ApplicationException("El nombre de la actividad no puedes estar vacío");
                }
            }
        }

        private string descActividadDeportiva;

        public string DescActividadDeportiva
        {
            get { return descActividadDeportiva; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    descActividadDeportiva = value;
                }
                else {
                    throw new ApplicationException("La descripción de la actividad no puede estar vacía");
                }

            }
        }

        public EntCatTipoActividadDeportiva ActividadDeportiva { get; set; }

        public string Estatus { get; set; }

        public byte[] Fotografia { get; set; }

        public string FotografiaString;


        private string descImagen;

        public string DescImagen
        {
            get { return descImagen; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    descImagen = value;
                }
                else {
                    throw new ApplicationException("Debes de seleccionar una imagen");
                }
            }
        }

        public EntEmpresas Empresa { get; set; }


        public int Borrado { get; set; }

    }
}
