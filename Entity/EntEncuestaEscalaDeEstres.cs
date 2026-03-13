using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEncuestaEscalaDeEstres
    {
        public int IdEscalaEstres { get; set; }

        public EntEmpleado Empleado { get; set; }

        public string FechaAplicacion { get; set; }

        public int Puntuacion { get; set; }

        public EntEmpleado Medico { get; set; }

        private string descripcionPuntuacion;


        public string DescripcionPuntuacion
        {
            get
            {
                if (Puntuacion >= 0 && Puntuacion <= 13)
                {
                    descripcionPuntuacion = "Bajo estrés";
                }
                else if (Puntuacion >= 14 && Puntuacion <= 26)
                {
                    descripcionPuntuacion = "Moderado estrés";
                }
                else if (Puntuacion >= 27 && Puntuacion <= 40)
                {
                    descripcionPuntuacion = "Alto estrés";
                }
                else {
                    descripcionPuntuacion = "Bajo estrés";
                }
                return descripcionPuntuacion;

            }
        }


    }
}
