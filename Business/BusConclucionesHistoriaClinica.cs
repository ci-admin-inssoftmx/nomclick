using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusConclucionesHistoriaClinica
    {
        public List<EntCatResultadosCompatibilidadHistoriaClinica> ListaResultado()
        {
            List<EntCatResultadosCompatibilidadHistoriaClinica> lista = new DatConclucionesHistoriaClinica().listaresultadoCompatibilidadHistoriaClinica();
            return lista;
        }
        public List<EntCatGradoSalud> ListaGradoSalud()
        {
            List<EntCatGradoSalud> lista = new DatConclucionesHistoriaClinica().ListaGradoSalud();
            return lista;
        }

        public List<EntCatGradoSalud> ListaSubGradoSalud()
        {
            List<EntCatGradoSalud> lista = new DatConclucionesHistoriaClinica().ListaSubGradoSalud();
            return lista;
        }
        public List<EntCatGradoSaludPordiagnostico> ListaGradoSaludDiag()
        {
            List<EntCatGradoSaludPordiagnostico> lista = new DatConclucionesHistoriaClinica().ListaGradoSaludDiag();
            return lista;
        }
        public List<EntCaracteristicasCompatibilidadHistoriaClinica> ListaCaracteristicas()
        {
            List<EntCaracteristicasCompatibilidadHistoriaClinica> lista = new DatConclucionesHistoriaClinica().listaEntCaracteristicasCompatibilidadHistoriaClinica();
            return lista;
        }
        public List<EntPreguntasSeccionHistoriaClinica> lstCatPre(int TipoSeccion)
        {
            List<EntPreguntasSeccionHistoriaClinica> lstPreguntas = new DatConclucionesHistoriaClinica().lstPreguntas(TipoSeccion);

            return lstPreguntas;
        }
        
        public int InsertConclucion(EntConclusionesHistoriaClinica InsertConc)
        {
            try
            {
                int InsertCon = new DatConclucionesHistoriaClinica().InsertarConclusiones(InsertConc);
                return InsertCon;
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        public EntConclusionesHistoriaClinica Concluciones(int IdHistoria)
        {
            EntConclusionesHistoriaClinica EntCon = new DatConclucionesHistoriaClinica().EntConclusiones(IdHistoria);
            return EntCon;
        }

        public int UpdateConclucion(EntConclusionesHistoriaClinica InsertConc)
        {
            int InsertCon = new DatConclucionesHistoriaClinica().UpdateConclusiones(InsertConc);
            return InsertCon;
        }
    }
}
