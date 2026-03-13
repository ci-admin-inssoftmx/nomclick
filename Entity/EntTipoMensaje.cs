using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntTipoMensaje
    {
        private string mensajeAlerta;

        public string MensajeAlerta
        {
            get { return "alert"; }
            set { mensajeAlerta = value; }
        }

        private string mensajeConfirmacion;

        public string MensajeConfirmacion
        {
            get { return "confirm"; }
            set { mensajeConfirmacion = value; }
        }

        public string MensajeExcepcion
        {
            get { return "exception"; }
            set { mensajeConfirmacion = value; }
        }

        private string mensajeColaborador;

        public string MensajeColaborador
        {
            get { return "CargarSocio"; }
            set { mensajeColaborador = value; }
        }

        private string mensajeNotaEvolucion;

        public string MensajeNotaEvolucion
        {
            get { return "NotaEvolucion"; }
            set { mensajeNotaEvolucion = value; }
        }



    }
}
