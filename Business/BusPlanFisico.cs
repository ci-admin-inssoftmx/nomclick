using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using com.inssoftmx.Data;

namespace com.inssoftmx.Business
{
    public class BusPlanFisico
    {
        public int AltaPlanFisico(EntPlanFisico PlanFisico, out int IdPlanFisico)
        {
            int Lineasafetadas = new DatPlanFisico().AltaPlanFisico(PlanFisico, out IdPlanFisico);
            return Lineasafetadas;
        }

        public List<EntPlanFisico> GetListPhysicalPlan(int IdTipoPlanFisico, int IdEmpresa)
        {
            List<EntPlanFisico> ListSportActivities = new DatPlanFisico().GetListPhysicalPlan(IdTipoPlanFisico, IdEmpresa);
            return ListSportActivities;
        }

        public EntPlanFisico GetPlanFisicoPorId(int IdPlanFisico)
        {
            EntPlanFisico PlanFisico = new DatPlanFisico().GetPlanFisicoPorId(IdPlanFisico);
            return PlanFisico;
        }

        public int DeletePhysicalPlan(int IdPlanFisico)
        {
            int LineasAfectadas = new DatPlanFisico().DeleteActivitiesPerPlan(IdPlanFisico);
            return LineasAfectadas;
        }

        public int UpdatePlanFisico(EntPlanFisico PlanFisico) {
            int LineasAfectadas = new DatPlanFisico().UpdatePlanFisico(PlanFisico);
            return LineasAfectadas;
        }

        public int UpdatePlanFisicoPorGenero(EntPlanFisico PlanFisico)
        {
            int LineasAfectadas = new DatPlanFisico().UpdatePlanFisicoPorGenero(PlanFisico);
            return LineasAfectadas;
        }
    }
}
