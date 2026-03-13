using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusCatTipoAtencionMedica
    {
        public List<EntCatTipoAtencionMedica> ObtenerTipoAtencionMedica() {
            List<EntCatTipoAtencionMedica> TipoAtencion = new DatCatTipoAtencionMedica().ObtenerTipoAtencionMedica();

            return TipoAtencion;
        }

        public List<EntGrupoEnfermedades> obtenerGrupoEnfermedades()
        {
            List<EntGrupoEnfermedades> entGrupoEnfermedades = new DatCatTipoAtencionMedica().obtenerGrupoEnfermedades();

            return entGrupoEnfermedades;
        }

        public List<EntTipoConsulta> obtenerTipoConsulta()
        {
            List<EntTipoConsulta> TipoConsulta = new DatCatTipoAtencionMedica().obtenerTipoConsulta();

            return TipoConsulta;
        }
    }
}
