using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusPonderacionEmpleado
    {
        public int PonderacionEmpleadoEstiloVida(List<EntRespuestasEstiloDeVida> LstRespuestasEstiloDevida, int IdEmpleado)
        {
            decimal IMC = 0;
            decimal Colesterol = 0;
            decimal Glucosa = 0;
            decimal Peso = 0;
            decimal Talla = 0;

            foreach (EntRespuestasEstiloDeVida RespuestasEstiloDeVida in LstRespuestasEstiloDevida)
            {
                switch (RespuestasEstiloDeVida.Pregunta.IdCatPregunta)
                {
                    case 1:
                        Talla = Convert.ToDecimal(RespuestasEstiloDeVida.DescRespuesta);
                        break;
                    case 2:
                        Peso = Convert.ToDecimal(RespuestasEstiloDeVida.DescRespuesta);
                        break;
                    case 3:
                        IMC = Convert.ToDecimal(RespuestasEstiloDeVida.DescRespuesta);
                        break;
                    case 12:
                        if (!string.IsNullOrEmpty(RespuestasEstiloDeVida.DescRespuesta))
                            Colesterol = Convert.ToDecimal(RespuestasEstiloDeVida.DescRespuesta);
                        break;
                    case 13:
                        if (!string.IsNullOrEmpty(RespuestasEstiloDeVida.DescRespuesta))
                            Glucosa = Convert.ToDecimal(RespuestasEstiloDeVida.DescRespuesta);
                        break;
                }
            }

            new DatPonderacionEmpleado().PonderacionEmpleado(IdEmpleado, Glucosa, 0, Colesterol, IMC,Peso,Talla);
            return 0;
        }

        public void PonderacionEmpleadoMediciones(int IdEmpleado, string IMC, EntMedicion Medicion, string peso, string talla)
        {
            decimal Imc = Convert.ToDecimal(IMC);
            decimal Glucosa = Convert.ToDecimal(Medicion.Glucosa);
            decimal Colesterol = Convert.ToDecimal(Medicion.Colesterol);
            decimal Trigliceridos = Convert.ToDecimal(Medicion.Trigliceridos);
            decimal Peso = Convert.ToDecimal(peso);
            decimal Talla = Convert.ToDecimal(talla);

            new DatPonderacionEmpleado().PonderacionEmpleado(IdEmpleado, Glucosa, Trigliceridos, Colesterol, Imc, Peso, Talla);
        }

        public void PonderacionEmpleadoHistoriaClinica(int IdEmpleado, string IMC, decimal Peso, decimal Talla)
        {
            decimal Imc = (!string.IsNullOrEmpty(IMC) ? Convert.ToDecimal(IMC) : 0);
            bool Existe = new DatPonderacionEmpleado().VerificarRegistroPonderacion(IdEmpleado);
            if (!Existe)
            {
                new DatPonderacionEmpleado().PonderacionEmpleado(IdEmpleado, 0, 0, 0, Imc, Peso, Talla);
            }
            else
            {
                new DatPonderacionEmpleado().ActualizarPonderacionHistoriaClinica(IdEmpleado, Imc, Peso, Talla);

            }
        }
            
        public EntPreLlenado PreLlenadoInformacion(int IdEmpleado)
        {
            EntPreLlenado entPreLlenado = new EntPreLlenado();
            entPreLlenado = new DatPonderacionEmpleado().ObtenerPreLlenadoInformacion(IdEmpleado);
            return entPreLlenado;
        }
    }
}
