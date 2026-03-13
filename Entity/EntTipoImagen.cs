using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntTipoImagen
    {
        private string imagenEmpresa;

        public string ImagenEmpresa
        {
            get { return "ImgEmpresa"; }           
            set { imagenEmpresa = value;}
        }

        private string imagenEmpleado;

        public string ImagenEmpleado
        {
            get { return "ImgEmpleado";}
            set { imagenEmpleado = value; }            
        }


        private string imagenActividadDeportiva;

        public string ImagenActividadDeportiva
        {
            get { return "ImgActividadesDeportivas"; }
            set { imagenActividadDeportiva = value; }
        }

    }
}
