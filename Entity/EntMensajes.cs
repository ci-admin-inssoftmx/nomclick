using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntMensajes
    {
        private string registroAgregado;
        public string RegistroAgregado
        {
            get { return "RegistroAgregado"; }
            set { registroAgregado = value; }
        }
        private string noHayRetos;

        public string NoHayRetos
        {
            get { return "NoHayRetos"; }
            set { noHayRetos = value; }
        }
        private string bajaRegistro;

      
        public string BajaRegistro
        {
            get { return "BajaRegistro"; }
            set { bajaRegistro = value; }
        }


        private string modificacionRegistro;
        public string ModificacionRegistro
        {
            get { return "ModificacionRegistro"; }
            set { modificacionRegistro = value; }
        }


        private string preguntaConfirmacionEliminar;
        public string PreguntaConfirmacionEliminar
        {
            get { return "PreguntaConfirmacionEliminar"; }
            set { preguntaConfirmacionEliminar = value; }
        }


        private string preguntaConfirmacionModificar;
        public string PreguntaConfirmacionModificar
        {
            get { return "PpreguntaConfirmacionModificar"; }
            set { preguntaConfirmacionModificar = value; }
        }

        private string cargarColaborador;

        public string CargarColaborador
        {
            get { return "CargarColaborador"; }
            set { cargarColaborador = value; }
        }

        private string bajaReto;

        public string BajaReto
        {
            get { return "BajaReto"; }
            set { bajaReto = value; }
        }
        private string preguntaConfirmacionModificarReto;
        public string PreguntaConfirmacionModificarReto
        {
            get { return "PpreguntaConfirmacionModificarReto"; }
            set { preguntaConfirmacionModificarReto = value; }
        }
    }
}
