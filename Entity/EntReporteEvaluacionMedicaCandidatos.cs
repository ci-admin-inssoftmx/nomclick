using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntReporteEvaluacionMedicaCandidatos
    {
        public int Compatible { get; set; }
        public int NoCompatible { get; set; }
        public int Incompleto { get; set; }

        public int NA { get; set; }
        public int ColumnaLumbar { get; set; }
        public int Visual { get; set; }
        public int Audiologico { get; set; }
        public int Cardiovascular { get; set; }
        public int MusculoEsqueleticos { get; set; }
        public int Metabolicos { get; set; }
        public int Genitourinario { get; set; }
        public int Adicciones { get; set; }
        public int Neurologicos { get; set; }
        public int Respiratorios { get; set; }
        public int Sanguineos { get; set; }
        public int OtrasCausas { get; set; }

        public int Masculino { get; set; }
        public int Femenino { get; set; }
        public int Genero { get; set; }
        public int consultas { get; set; }
    }
}

