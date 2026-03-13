using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusEscalaDeEstres : BusAbstracta
    {
        public List<EntCatPreguntasEscalaDeEstres> ObtenerPreguntasEscalaDeEstres()
        {
            List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new DatEscalaDeEstres().GetPreguntasEscalaDeEstres();
            return LstPreguntas;
        }

        public List<EntCatRespuestasEscalaDeEstres> ObtenerRespuestasEscalaDeEstres(int Tipo)
        {
            List<EntCatRespuestasEscalaDeEstres> LstRespuestas = new DatEscalaDeEstres().GetRespuestasEscalaDeEstres(Tipo);
            return LstRespuestas;
        }

        public int InsertarEncuestaEscalaEstres(EntEncuestaEscalaDeEstres EncuestaEscalaEstres)
        {
            int IdEscalaEstres = new DatEscalaDeEstres().InsertarEncuestaEscalaEstres(EncuestaEscalaEstres);
            return IdEscalaEstres;
        }

        public void InsertarEncuestaEscalaEstresDetalle(List<EntRespuestasEscalaDeEstres> LstRespuestasEscalaEstres)
        {
            int LineasAfectadas = new DatEscalaDeEstres().InsertarEncuestaEscalaEstresDetalle(LstRespuestasEscalaEstres);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al agregar las respuestas");
            }
        }

        public List<EntEncuestaEscalaDeEstres> ObtenerEncuestasEscalaDeEstresPorIdEmpleado(int IdEmpleado)
        {
            List<EntEncuestaEscalaDeEstres> LstEncuestas = new DatEscalaDeEstres().GetEncuestasEscalaDeEstresPorIdEmpleado(IdEmpleado);
            return LstEncuestas;
        }

        public EntEncuestaEscalaDeEstres ObtenerEncuestaPorIdEncuesta(int IdEncuesta)
        {
            EntEncuestaEscalaDeEstres Encuesta = new DatEscalaDeEstres().GetEncuestaPorIdEncuesta(IdEncuesta);
            return Encuesta;
        }

        public List<EntRespuestasEscalaDeEstres> ObtenerEncuestaDetallePorIdEncuesta(int IdEncuesta)
        {
            List<EntRespuestasEscalaDeEstres> LstEncuesta = new DatEscalaDeEstres().GetEncuestaDetallePorIdEncuesta(IdEncuesta);
            return LstEncuesta;
        }

        public void ActualizarEncuestaEscalaEstres(EntEncuestaEscalaDeEstres EncuestaEscalaEstres)
        {
            int LineasAfectadas = new DatEscalaDeEstres().ActualizarEncuestaEscalaEstres(EncuestaEscalaEstres);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al actualizar la encuesta");
            }
        }

        public void ActualizarEncuestaEscalaDeEstresDetalle(List<EntRespuestasEscalaDeEstres> Respuestas)
        {
            int LineasAfectadas = new DatEscalaDeEstres().ActualizarEncuestaEscalaEstresDetalle(Respuestas);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al actualizar las respuestas");
            }
        }

        public void VerificarFechaRegistro(int IdEmpleado)
        {
            bool existe = new DatEscalaDeEstres().VerificarFechaRegistro(IdEmpleado);
            if (existe)
            {
                throw new ApplicationException("Ya existe un registro el día de hoy");
            }
        }

        #region Pdf

        public EntEncuestaEscalaDeEstres ObtenerEncuestaEscaladeEstresPorId(int IdEscalaEstres)
        {
            EntEncuestaEscalaDeEstres Encuesta = new DatEscalaDeEstres().GetEncuestaEscalaEstresPorId(IdEscalaEstres);
            return Encuesta;
        }

        public List<EntRespuestasEscalaDeEstres> ObtenerRespuestasEncuestaEscaladeEstresPorId(int IdEscalaEstres)
        {
            List<EntRespuestasEscalaDeEstres> LstRespuestas = new DatEscalaDeEstres().GetRespuestasEncuesEscalaEstresPorId(IdEscalaEstres);
            return LstRespuestas;
        }
        #endregion
    }
}
