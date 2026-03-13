using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntAuxiliaresDiagnosticoArchivo
    {

        public int IdAuxiliaresDiagnosticoArchivo { get; set; }
        public byte[] Archivo { get; set; }
        public string NombreArchivo { get; set; }
        public string Archivo64 { get; set; }
        public string ExtensionArchivo { get; set; }
        public int IdTipoAuxiliares { get; set; }
        public int IdHistoriaClinica { get; set; }
        public int Estatus { get; set; }

        public string Tamano { get; set; }
    }
}
