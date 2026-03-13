using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusEstiloDeVida : BusAbstracta
    {
        public List<EntCatPreguntasEstiloDeVida> ObtenerPreguntasEstiloDeVida()
        {
            List<EntCatPreguntasEstiloDeVida> LstPreguntas = new DatEstiloDeVida().GetPreguntasEstiloDeVida();
            return LstPreguntas;
        }

        public List<EntCatRespuestasEstiloDeVida> ObtenerRespuestasPorPregunta(int IdPregunta)
        {
            List<EntCatRespuestasEstiloDeVida> LstRespuestas = new DatEstiloDeVida().GetRespuestasPorPregunta(IdPregunta);
            return LstRespuestas;
        }

        public List<EntCatRespuestasEstiloDeVida> ObtenerRespuestasPorId(int IdRespuesta)
        {
            List<EntCatRespuestasEstiloDeVida> LstRespuestas = new DatEstiloDeVida().GetRespuestasPorId(IdRespuesta);
            return LstRespuestas;
        }

        public List<EntCatRespuestasEstiloDeVida> ObtenerRespuestasSodioPorId(string IdRespuesta)
        {
            int Respuesta = 43;
            if (!string.IsNullOrEmpty(IdRespuesta))
            {
                Respuesta = Convert.ToInt32(IdRespuesta);
            }

            List<EntCatRespuestasEstiloDeVida> LstRespuestas = new DatEstiloDeVida().GetRespuestasPorId(Respuesta);
            return LstRespuestas;
        }

        public int InsertarEstiloDeVida(EntEncuestaEstiloDeVida EncuestaEstiloDeVida)
        {
            int IdEstiloVida = new DatEstiloDeVida().InsertarEncuestaEstiloDeVida(EncuestaEstiloDeVida);
            if (IdEstiloVida == 0)
            {
                throw new ApplicationException("Ocurrió un problema al insertar la encuesta");
            }
            return IdEstiloVida;
        }

        public void InsertarEstiloDeVidaDetalle(List<EntRespuestasEstiloDeVida> LstRespuestasEstiloDeVida, int IdEmpleado)
        {
            int LineasAfectadas = new DatEstiloDeVida().InsertarEncuestaEstiloDeVidaDetalle(LstRespuestasEstiloDeVida, IdEmpleado);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un problema al insertar las respuestas");
            }
            else
            {
                new DatEstiloDeVida().ActualizarMediciones(LstRespuestasEstiloDeVida, IdEmpleado);
                new BusPonderacionEmpleado().PonderacionEmpleadoEstiloVida(LstRespuestasEstiloDeVida, IdEmpleado);
            }
        }

        public List<EntRespuestasEstiloDeVida> ObtenerEncuestasEstiloDevidaPorIdEmpleado(int IdEmpleado)
        {
            List<EntRespuestasEstiloDeVida> LstEncuestas = new DatEstiloDeVida().GetEncuestasEstiloDeVidaPorIdEmpleado(IdEmpleado);
            return LstEncuestas;
        }

        public EntEncuestaEstiloDeVida ObtenerEncuestaEstiloDeVidaPorId(int IdEstiloVida)
        {
            EntEncuestaEstiloDeVida Encuesta = new DatEstiloDeVida().GetEncuestaEstiloDeVidaPorId(IdEstiloVida);
            return Encuesta;
        }

        public List<EntRespuestasEstiloDeVida> ObtenerRespuestasEncuestaEstiloDeVidaPorId(int IdEstiloVida)
        {
            List<EntRespuestasEstiloDeVida> LstRespuestas = new DatEstiloDeVida().GetRespuestasEncuestaEstiloDeVidaPorId(IdEstiloVida);
            return LstRespuestas;
        }

        public void ActualizarEncuestaEstiloDeVida(EntEncuestaEstiloDeVida EncuestaEstiloDeVida)
        {
            int LineasAfectadas = new DatEstiloDeVida().ActualizarEncuestaEstiloDeVida(EncuestaEstiloDeVida);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al actualizar la encuesta");
            }
        }

        public void ActualizarEncuestaEstiloDeVidaDetalle(List<EntRespuestasEstiloDeVida> LstRespuestasEstiloDeVida, int IdEmpleado)
        {
            int LineasAfectadas = new DatEstiloDeVida().ActualizarEncuestaEstiloDeVidaDetalle(LstRespuestasEstiloDeVida);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al actualizar las respuestas de la encuesta");
            }
            else
            {
                new DatEstiloDeVida().ActualizarMediciones(LstRespuestasEstiloDeVida, IdEmpleado);
                new BusPonderacionEmpleado().PonderacionEmpleadoEstiloVida(LstRespuestasEstiloDeVida, IdEmpleado);
            }
        }

        public DataTable ObtenerResultados(int IdEmpleado)
        {
            int IdEstiloVida = new DatEstiloDeVida().ObtenerIdEstiloDeVida(IdEmpleado);
            DataTable Resultados = new DatEstiloDeVida().ObtenerResultados(IdEstiloVida);
            return Resultados;
        }

        public DataTable ObtenerResultados(int IdEmpleado, int IdEncuesta)
        {
            DataTable Resultados = new DatEstiloDeVida().ObtenerResultados(IdEncuesta);
            return Resultados;
        }

        public List<EntCatRespuestasEstiloDeVida> ObtenerRespuestasSodio(string IdRespuestas)
        {
            List<EntCatRespuestasEstiloDeVida> LstRespuestas = new DatEstiloDeVida().GetRespuestasSodio(IdRespuestas);
            return LstRespuestas;
        }

        public void VerificarFechaRegistro(int IdEmpleado)
        {
            bool existe = new DatEstiloDeVida().VerificarFechaRegistro(IdEmpleado);
            if (existe)
            {
                throw new ApplicationException("Validacion: Ya existe un registro el día de hoy");
            }
        }

        public EntExploracionFisicaA ObtenerInfoExploracionFisica(int IdEmpleado)
        {
            EntExploracionFisicaA ExploracionFisica = new DatEstiloDeVida().GetInfoExploracionFisica(IdEmpleado);
            return ExploracionFisica;
        }
    }
}
