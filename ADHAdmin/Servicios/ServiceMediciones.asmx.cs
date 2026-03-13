using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using com.inssoftmx.Entity;
using com.inssoftmx.Business;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Descripción breve de ServiceMediciones
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 

    [System.Web.Script.Services.ScriptService]
    public class ServiceMediciones : System.Web.Services.WebService
    {
        private BusMedicion busMedicion = new BusMedicion();
        private BusExploracionFisica busExploracionFisica = new BusExploracionFisica();

        [WebMethod(EnableSession = true)]
        public List<EntCatFlexibilidadMediciones> CargarDdlFelexibilidad()
        {
            return new BusCatFlexibilidadMediciones().ListCatFlexibildiadMediciones();
        }

        [WebMethod(EnableSession = true)]
        public EntExploracionFisicaA cargarPesoTallaSiExiste(string[] parametros)
        {
            EntEmpleado Empleado = CargarEntEmpleado(parametros);
            return new BusExploracionFisica().cargarPesoTallaSiExiste(Empleado);
        }

        [WebMethod(EnableSession = true)]
        public EntPreLlenado cargarPreLlenado(int  IdEmpleado)
        {
         
            return new BusPonderacionEmpleado().PreLlenadoInformacion(IdEmpleado);
        }

        private EntEmpleado CargarEntEmpleado(string[] parametros)
        {
            EntEmpleado Empleado = new EntEmpleado
            {
                Nombres = parametros[0],
                ApellidoPaterno = parametros[1],
                ApellidoMaterno = parametros[2],
                NoColaborador = parametros[3],
                IdEmpleado = Convert.ToInt32(parametros[4])

            };

            return Empleado;
        }

        [WebMethod(EnableSession = true)]
        public int insertarDatosMedicion(string[] parametros)
        {
            EntEmpleado empleado = (EntEmpleado)Session["ListaColaborador"];
            EntExploracionFisicaA entExploracionFisicaA = new EntExploracionFisicaA();
            int resultadoExploracionFisica = 0;
            if (empleado != null)
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                EntMedicion newMedicion = cargarEntMediciones(parametros);
                newMedicion.Empleado.IdEmpleado = empleado.IdEmpleado;
                newMedicion.FechaMedicion = DateTime.Now.ToShortDateString();
                newMedicion.idMedico = AccesoUsuario.Empleado.IdEmpleado;
                if (busExploracionFisica.existeRegistroEnExploracionFisicaA(empleado.IdEmpleado))
                {
                    entExploracionFisicaA = busExploracionFisica.getPesoTalla(empleado.IdEmpleado);
                    busExploracionFisica.actualizarTallaPeso(/*cintura*/parametros[0],/*imc*/parametros[31],/*peso*/parametros[30], /*talla*/parametros[29],/*idExploracionFisica*/entExploracionFisicaA.IdExploracionFisicaA);
                    resultadoExploracionFisica = 3;
                }
                else
                {
                    resultadoExploracionFisica = busExploracionFisica.insertarTallaPeso(/*cintura*/parametros[0],/*imc*/parametros[31],/*peso*/parametros[30], /*estatura*/parametros[29], empleado.IdEmpleado);
                }

                //Validacion de resultado
                if (0 == resultadoExploracionFisica)
                {
                    return resultadoExploracionFisica;

                }
                else if (3 == resultadoExploracionFisica)
                {
                    int idMedicion = busMedicion.existeMedicion(empleado.IdEmpleado, entExploracionFisicaA.FechaStr);
                    if (0 != idMedicion)
                    {
                        newMedicion.IdMediciones = idMedicion;
                        busMedicion.actualizaMedicion(newMedicion);
                        return 3;
                    }
                    else
                    {
                        int LineasAfectadas = busMedicion.altaMedicion(newMedicion);
                        new BusPonderacionEmpleado().PonderacionEmpleadoMediciones(empleado.IdEmpleado, /*imc*/parametros[31], newMedicion, /*peso*/parametros[30], /*talla*/parametros[29]);
                        return LineasAfectadas;
                    }
                }
                else
                {
                    int LineasAfectadas = busMedicion.altaMedicion(newMedicion);
                    new BusPonderacionEmpleado().PonderacionEmpleadoMediciones(empleado.IdEmpleado, /*imc*/parametros[31], newMedicion, /*peso*/parametros[30], /*talla*/parametros[29]);
                    return LineasAfectadas;
                }

            }
            else
            {
                return 0;
            }

        }

        public EntMedicion cargarEntMediciones(string[] parametros)
        {
            
            EntMedicion newMedicion = new EntMedicion();
            newMedicion.CinturaCms = Convert.ToDecimal(parametros[0]);
            newMedicion.ReferenciaCintura.IdCatReferenciaCintura = Convert.ToInt32(parametros[1]);
            newMedicion.FCP0 = Convert.ToInt32(parametros[2]);
            newMedicion.Columna1 = Convert.ToInt32(parametros[3]);
            newMedicion.FCP1 = Convert.ToInt32(parametros[4]);
            newMedicion.Columna2 = Convert.ToInt32(parametros[5]);
            newMedicion.FCP2 = Convert.ToInt32(parametros[6]);
            newMedicion.Columna3 = Convert.ToInt32(parametros[7]);
            newMedicion.IndiceRuffier = Convert.ToDecimal(parametros[8]);
            newMedicion.IdClasificacionRuffier = Convert.ToInt32(parametros[9]);
            newMedicion.NoLagartijas = Convert.ToInt32(parametros[10]);
            newMedicion.IdClasificacionLagartijas = Convert.ToInt32(parametros[11]);
            newMedicion.Columna4 = Convert.ToInt32(parametros[12]);
            newMedicion.NoAbdominales = Convert.ToInt32(parametros[13]);
            newMedicion.IdClasificacionAbdominales = Convert.ToInt32(parametros[14]);
            newMedicion.Columna5 = Convert.ToInt32(parametros[15]);
            newMedicion.FlexibilidadMediciones.IdCatFlexibilidad = Convert.ToInt32(parametros[16]);
            newMedicion.FlexibilidadMediciones.ICFFlexibilidad = Convert.ToInt32(parametros[17]);
            newMedicion.ClasificacionIGCF = parametros[18];
            newMedicion.ReferenciaIGCF = parametros[19];
            newMedicion.TensionArterialSistolica = Convert.ToDecimal(parametros[20]);
            newMedicion.TensionArterialDistolica = Convert.ToDecimal(parametros[21]);
            newMedicion.IdCatReferenciaTA = Convert.ToInt32(parametros[22]);
            newMedicion.Glucosa = Convert.ToInt32(Double.Parse(parametros[23]));
            newMedicion.IdCatReferenciaGlucosa = Convert.ToInt32(parametros[24]);
            newMedicion.Colesterol = Convert.ToInt32(Double.Parse(parametros[25]));
            newMedicion.IdCatReferenicaColesterol = Convert.ToInt32(parametros[26]);
            newMedicion.Trigliceridos = Convert.ToInt32(Double.Parse(parametros[27]));
            newMedicion.IdCatReferenciaTrigliceridos = Convert.ToInt32(parametros[28]);
            return newMedicion;
        }
        [WebMethod(EnableSession = true)]
        public List<EntMedicion> obtenerDatosMedicionesPorIdEmpleado(int idEmpleado)
        {
            return busMedicion.obtenerDatosMedicionesPorIdEmpleado(idEmpleado);
        }
        [WebMethod(EnableSession = true)]
        public EntMedicion obtenerDatosMedicionesPorIdMediciones(int idMedicion)
        {
            return busMedicion.obtenerDatosMedicionesPorIdMediciones(idMedicion);
        }

        [WebMethod(EnableSession = true)]
        public int actualizaDatosMedicion(string[] parametros)
        {
            EntEmpleado empleado = (EntEmpleado)Session["ListaColaborador"];
            int resultado = 0;
            if (empleado != null)
            {
                EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                EntMedicion newMedicion = cargarEntMediciones(parametros);
                newMedicion.Empleado.IdEmpleado = empleado.IdEmpleado;
                newMedicion.idMedico = AccesoUsuario.Empleado.IdEmpleado;
                newMedicion.IdMediciones = Convert.ToInt32(parametros[32]);
                resultado = busExploracionFisica.actualizarTallaPeso(/*cintura*/parametros[0],/*imc*/parametros[31],/*peso*/parametros[30], /*talla*/parametros[29],/*idExploracionFisica*/Convert.ToInt32(parametros[33]));
                if (0 == resultado)
                {
                    return resultado;
                }
                else
                {
                    int LineasAfectadas = busMedicion.actualizaMedicion(newMedicion);
                    new BusPonderacionEmpleado().PonderacionEmpleadoMediciones(empleado.IdEmpleado, /*imc*/parametros[31], newMedicion, /*peso*/parametros[30], /*talla*/parametros[29]);
                    return LineasAfectadas;
                }

            }
            else
            {
                return resultado;
            }
        }
    }
}
