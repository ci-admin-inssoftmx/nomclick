using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Utils
{
   public static class UtRespuesta
    {
        public static string siguiente()
        {
            byte[] buffer = Guid.NewGuid().ToByteArray();
            return BitConverter.ToUInt32(buffer, 10).ToString();
        }

        public static int obtenerTipoAcceso(string tipoAccesoSesion)
        {
            int tipoAcceso = 0;

            switch (tipoAccesoSesion)
            {
                case "Master":
                    tipoAcceso = 1;
                    break;

                case "Staff":
                    tipoAcceso = 2;
                    break;

                case "Colaborador":
                    tipoAcceso = 3;
                    break;

            }
            return tipoAcceso;
        }
    }
}
