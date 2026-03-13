using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Utils
{
    public static class UtMensajes
    {
        public static EntMensajes Mensajes = new EntMensajes();
        public static Dictionary<String, String> DiccionarioMensajes = new Dictionary<string, string>()
        {
            {Mensajes.RegistroAgregado, "Registro agregado satisfactoriamente." },
            {Mensajes.BajaRegistro, "El registro ha sido eliminado satisfactoriamente." },
            {Mensajes.ModificacionRegistro, "Registro actualizado satisfactoriamente." },
            {Mensajes.PreguntaConfirmacionModificar, "¿Está seguro que desea modificar este registro?" },
            {Mensajes.PreguntaConfirmacionEliminar, "¿Está seguro que desea eliminar este registro?" },
            {Mensajes.NoHayRetos, "No hay retos disponibles." },
            {Mensajes.CargarColaborador, "Es necesario cargar un colaborador." },
            {Mensajes.BajaReto, "Modificación a estatus inactivo satisfactoriamente." },
            {Mensajes.PreguntaConfirmacionModificarReto, "¿Está seguro de cambiar de estatus este registro?" },
        };
    }

    public class UtilsDictionary
    {  
        public EntAlertas getValueMensaje(String key)
        {
            EntAlertas Alertas = new EntAlertas();

            foreach (KeyValuePair<string, string> entry in UtMensajes.DiccionarioMensajes)
            {
                if (entry.Key.CompareTo(key) == 0)
                {
                    Alertas.Code = key;
                    Alertas.Message = entry.Value;
                    break;
                }
            }
            return Alertas;
        }
    }
}