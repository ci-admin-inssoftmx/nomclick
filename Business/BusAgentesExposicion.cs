using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusAgentesExposicion
    {
        public List<EntCatAgentesExposicionDet> LlenarTablaAgentes(int agentes)
        {
            List<EntCatAgentesExposicionDet> AgentesExposicion = new DatAgentesExposicion().LLenarTablaAgentes(agentes);
            return AgentesExposicion;
        }
        public List<EntCatAgentesExposicionDet> LlenarTablaAgentesTrabajo()
        {
            List<EntCatAgentesExposicionDet> AgentesExposicion = new DatAgentesExposicion().LlenarTablaAgentesTrabajo();
            return AgentesExposicion;
        }

        public List<EntCatAgentesExposicion> LlenarTablaAgentesCat()
        {
            List<EntCatAgentesExposicion> AgentesExposicion = new DatAgentesExposicion().LLenarTablaAgentesCat();
            return AgentesExposicion;
        }

        public int InsertarAntecedentesExposicion(List<EntAgentesExposicion> AntecedenteExpo)
        {
            int InserExpo = new DatAgentesExposicion().InsertarAntecedentesExpo(AntecedenteExpo);
            return InserExpo;
        }

        public List<EntAgentesExposicion> lstExposicion(int idHistoria)
        {
            List<EntAgentesExposicion> lst = new DatAgentesExposicion().lstExposicion(idHistoria);
            return lst;
        }

        public int UpdateAntecedentesExposicion(List<EntAgentesExposicion> AntecedenteExpo)
        {
            int InserExpo = new DatAgentesExposicion().udpateAntecedentesExpo(AntecedenteExpo);
            return InserExpo;
        }

        public List<EntAgentesExposicion> lstAgentesExposicionPorAgente(int IdEmpleado, int IdCatAgente,string Fecha) {
            List<EntAgentesExposicion> lst = new DatAgentesExposicion().LstAgentesExposicionPorAgente(IdEmpleado, IdCatAgente, Fecha);
            return lst;
        }
    }
}
