using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntRespuestasGuias
    {

        private int idPregunta;
        private int idGuia;
        private int seccion;
        private int noPregunta;
        private string pregunta;
        private string respuesta;

        public int IdPregunta
        {
            get
            {
                return idPregunta;
            }

            set
            {
                idPregunta = value;
            }
        }

        public int IdGuia
        {
            get
            {
                return idGuia;
            }

            set
            {
                idGuia = value;
            }
        }

        public int NoPregunta
        {
            get
            {
                return noPregunta;
            }

            set
            {
                noPregunta = value;
            }
        }

        public string Pregunta
        {
            get
            {
                return pregunta;
            }

            set
            {
                pregunta = value;
            }
        }

        public string Respuesta
        {
            get
            {
                return respuesta;
            }

            set
            {
                respuesta = value;
            }
        }

        public int Seccion
        {
            get
            {
                return seccion;
            }

            set
            {
                seccion = value;
            }
        }
    }
}
