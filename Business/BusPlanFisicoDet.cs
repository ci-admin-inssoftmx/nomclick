using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusPlanFisicoDet
    {
        public int AltaPlanFisicoDetGenero(int TipoGenero, int IdPlanFisica)
        {
            int LineasAfectadas = new DatPlanFisicoDet().AltaPlanFisicoDetGenero(TipoGenero, IdPlanFisica);
            return LineasAfectadas;
        }

        public int AltaPlanFiscoDetColaborador(int IdEmpleado, int IdPlanFisico) {
            int LineasAfectadas = new DatPlanFisicoDet().AltaPlanFiscoDetColaborador(IdEmpleado, IdPlanFisico);
            return LineasAfectadas;
        }

        public int DeletePlanFisicoDet(int IdPlanFisico) {
            int LineasAfectadas = new DatPlanFisicoDet().DeletePlanFisicoDet(IdPlanFisico);
            return LineasAfectadas;
        }

        public int InsertPlanFisicoDet(int TipoGenero, int IdPlanFisico) {
            int LineasAfectadas = new DatPlanFisicoDet().AltaPlanFisicoDetGenero(TipoGenero, IdPlanFisico);
            return LineasAfectadas;

        }

        public int GetIdEmpleado(int IdPlanFisico)
        {
            int IdEmpleado = new DatPlanFisicoDet().GetIdEmpleado(IdPlanFisico);
            return IdEmpleado;
        }
    }
}
