using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
   public class EntAntecedentesPersonalesPatologicos
    {
           public int IdAntecedentesPersonalesPatologicos { get; set; }
           public EntCatAntecedentesPersonalesPatologicos CatAntecedentesPersonalesPatologicos { get; set; }
           public int PadecioAntecedentesPersonalesPatologicos { get; set; }
           public string Comentarios { get; set; }
           public int IdEmpleado { get; set; }

    }
}
