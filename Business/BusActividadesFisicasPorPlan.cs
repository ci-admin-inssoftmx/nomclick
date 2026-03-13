using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Data;

namespace com.inssoftmx.Entity
{
    public class BusActividadesFisicasPorPlan
    {
        public int AltaActividadesFisicaPorPlan(List<EntActividadesFisicasPorPlan> ListEntActivities, int IdPhysicalPlan)
        {
            int LineasAfectadas = 0;

            foreach (var item in ListEntActivities)
            {
                item.IdPlanFisico = IdPhysicalPlan;
                LineasAfectadas = new DatActividadesFisicasPorPlan().AltaActividadesFisicasPorPlan(item);
            }

            return LineasAfectadas;
        }

        public List<EntActividadesDeportivas> GetActividadesFisicasPorPlan(int IdPlanFisico)
        {
            List<EntActividadesDeportivas> ListActividadesFisicasPorPlan = new DatActividadesFisicasPorPlan().GetActividadesFisicasPorPlan(IdPlanFisico);
            return ListActividadesFisicasPorPlan;
        }

        public int DeleteActividadesDeportivasPorPlan(int IdPlanFisico)
        {
            int LineasAfectadas = 0;
            LineasAfectadas = new DatActividadesFisicasPorPlan().DeleteActividadesDeportivasPorPlan(IdPlanFisico);
            return LineasAfectadas;

        }

        public int InsertActividadesDeportivasPorPlan(List<EntActividadesFisicasPorPlan> ListActividadesEliminar)
        {
            int LineasAfectadas = 0;

            foreach (var Actividad in ListActividadesEliminar)
            {
                LineasAfectadas = new DatActividadesFisicasPorPlan().AltaActividadesFisicasPorPlan(Actividad);
            }

            return LineasAfectadas;

        }
    }
}
