using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServiceConsultaNutricional
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceConsultaNutricional : System.Web.Services.WebService
    {
        [WebMethod(EnableSession = true)]
        public int GuardarConsultaNutricional(string[] parametros)
        {
            EntExploracionFisicaA ExpA = new EntExploracionFisicaA();
            ExpA = ObtenerInfoConsultaNutriAlta(parametros);
            EntPlicometria Plicometria = new EntPlicometria();
            Plicometria = ObtenerInfoPlicometriaAlta(parametros);
            return new BusExploracionFisica().InsertarConsultaMedica(ExpA, Plicometria);
        }

        public EntExploracionFisicaA ObtenerInfoConsultaNutriAlta(string[] parametros)
        {
            EntEmpleado entEmpleadoConsultaNutricional = (EntEmpleado)Session["ListaColaborador"];
            EntExploracionFisicaA ExpA = new EntExploracionFisicaA();
            ExpA.Fecha = Convert.ToDateTime(parametros[0]);
            ExpA.IdEmpleado = entEmpleadoConsultaNutricional.IdEmpleado;
            ExpA.Talla = Convert.ToDecimal(parametros[1]);
            ExpA.Peso = Convert.ToDecimal(parametros[2]);
            ExpA.IMC = parametros[3];
            ExpA.PesoActual = Convert.ToDecimal(parametros[4]);
            ExpA.PesoMeta = Convert.ToDecimal(parametros[5]);
            ExpA.PesoMaximo = Convert.ToDecimal(parametros[6]);
            ExpA.PesoMinimo = Convert.ToDecimal(parametros[7]);
            ExpA.PesoIdeal = Convert.ToDecimal(parametros[8]);
            ExpA.Grasaporcentaje = Convert.ToDecimal(parametros[9]);
            ExpA.GrasaKg = Convert.ToDecimal(parametros[10]);
            ExpA.GrasaViceral = Convert.ToDecimal(parametros[11]);
            ExpA.Musculoporcentaje = Convert.ToDecimal(parametros[12]);
            ExpA.MusculoKg = Convert.ToDecimal(parametros[13]);
            ExpA.CincunferenciaCintura = Convert.ToDecimal(parametros[14]);
            ExpA.CincunferenciaCadera = Convert.ToDecimal(parametros[15]);
            ExpA.IndeciceCinturaCadera = Convert.ToDecimal(parametros[16]);
            ExpA.MetasyObjetivos = parametros[17];

            return ExpA;
        }

        public EntPlicometria ObtenerInfoPlicometriaAlta(string[] parametros)
        {
            EntEmpleado entEmpleadoConsultaNutricional = (EntEmpleado)Session["ListaColaborador"];
            EntPlicometria Plicometria = new EntPlicometria();
            Plicometria.PliegueSubescapular = Convert.ToDecimal(parametros[18]);
            Plicometria.PliegueTriceps = Convert.ToDecimal(parametros[19]);
            Plicometria.PliegueBiceps = Convert.ToDecimal(parametros[20]);
            Plicometria.Plieguesupraileaco = Convert.ToDecimal(parametros[21]);
            Plicometria.MetabolismoBasal = Convert.ToDecimal(parametros[22]);
            Plicometria.ObservacionesPlicometria = parametros[23];
            Plicometria.Empleado = new EntEmpleado();
            Plicometria.Empleado.IdEmpleado = entEmpleadoConsultaNutricional.IdEmpleado;
            Plicometria.FechaPlicometria = Convert.ToDateTime(parametros[27]);
            return Plicometria;
        }

        [WebMethod(EnableSession = true)]

        public EntExploracionFisicaA ConsultaNutrucional(int IdConsulta)
        {
            EntExploracionFisicaA ExpoConsulta = new BusExploracionFisica().DatosConsultaNutricionalExpo(IdConsulta);
            return ExpoConsulta;
        }
        [WebMethod(EnableSession = true)]
        public EntPlicometria ConsultaPlicometria(int IdEmpleado, string Fecha)
        {
            EntPlicometria plicometriaConsulta = new BusExploracionFisica().DatosConsultaNutricional(IdEmpleado, Fecha);
            return plicometriaConsulta;
        }

        [WebMethod(EnableSession = true)]
        public List<EntExploracionFisicaA> ConsultarConsultaNutricional()
        {
            EntEmpleado EntEmpleado;
            List<EntExploracionFisicaA> lstExploracion = new List<EntExploracionFisicaA>();
            if (Session["ListaColaborador"] != null)
            {
                EntEmpleado = (EntEmpleado)Session["ListaColaborador"];
                return lstExploracion = new BusExploracionFisica().lstConsultaNutricional(EntEmpleado.IdEmpleado);
            }

            return lstExploracion;
        }

        [WebMethod(EnableSession = true)]
        public int ModificacionConsultaNutricional(string[] parametros)
        {
            EntExploracionFisicaA ExpA = new EntExploracionFisicaA();
            ExpA = ObtenerInfoConsultaNutriAlta(parametros);
            EntPlicometria Plicometria = new EntPlicometria();
            Plicometria = ObtenerInfoPlicometriaAlta(parametros);
            return new BusExploracionFisica().UpdateConsultaMedica(ExpA, Plicometria, parametros[26], parametros[24], parametros[25]);
        }

        [WebMethod(EnableSession = true)]
        public EntExploracionFisicaA ValidarFecha()
        {
            EntEmpleado BuscarFecha = (EntEmpleado)Session["ListaColaborador"];
            EntExploracionFisicaA Datos = new BusExploracionFisica().DatosFecha(BuscarFecha.IdEmpleado);

            return Datos;
        }


    }
}
