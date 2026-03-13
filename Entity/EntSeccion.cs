using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntSeccion
    {
        public int claveSeccion { get; set; }
        public string desc { get; set; }
        public bool determinaSeccion { get; set; }
        public bool seccionContestada { get; set; }
        public List<EntPregunta> preguntas { get; set; }
    }
}