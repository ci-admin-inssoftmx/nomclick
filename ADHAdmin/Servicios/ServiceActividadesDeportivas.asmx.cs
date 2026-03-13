using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using com.inssoftmx.Entity;
using com.inssoftmx.Business;
using System.Text;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServiceActividadesFisicas
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceActividadesFisicas : System.Web.Services.WebService
    {

        [WebMethod(EnableSession = true)]
        public string HelloWorld()
        {
            return "Hola a todos";
        }


        [WebMethod(EnableSession = true)]

        public List<EntActividadesDeportivasImgDefault> GeneratePhysicalActivitiesDefault()
        {
            List<EntActividadesDeportivasImgDefault> ListActividadesDefault = new BusActividadesDeportivasImgDefault().GetImageActividadesDeportivasDefault();

            return ListActividadesDefault;
        }

        [WebMethod(EnableSession = true)]
        public int InsertActividadDeportiva(string [] parameters)
        {
            EntActividadesDeportivas ActividadDeportiva = LoadActividadDeportiva(parameters);
            int AffectedRows = new BusActividadesDeportivas().AltaActividadesDeportivas(ActividadDeportiva);
            return AffectedRows;
        }


        public EntActividadesDeportivas LoadActividadDeportiva(string [] parameters )
        {
            byte[] ArrayByte;
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            EntActividadesDeportivas Activida = new EntActividadesDeportivas();
            if (parameters[3].Length < 2)
            {
                ArrayByte = new BusActividadesDeportivasImgDefault()
                    .GetImageActividadesDeportivasDefault().FirstOrDefault(actividad => actividad.IdImageDefault == Convert.ToInt32(parameters[3])).Fotografia;
            }
            else {
                ArrayByte = Convert.FromBase64String(parameters[3]);
            }

            Activida.NombreActividadDeportiva = parameters[0];
            Activida.ActividadDeportiva = new EntCatTipoActividadDeportiva();
            Activida.ActividadDeportiva.IdTipoActividadDeportiva = Convert.ToInt32(parameters[1]);
            Activida.Estatus = parameters[2];
            Activida.Fotografia = ArrayByte;
            Activida.DescActividadDeportiva = parameters[4];
            Activida.DescImagen = parameters[5];
            Activida.Empresa = new EntEmpresas();
            Activida.Empresa.IdEmpresa = IdEmpresa;
            Activida.Borrado = Convert.ToInt32(parameters[6]);

            return Activida;

        }

        [WebMethod(EnableSession = true)]
        public List<EntActividadesDeportivas> getActividadesFisicas(int idTipoActividadDeportiva) {
            EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            int IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;

            List<EntActividadesDeportivas> ListActividades = new BusActividadesDeportivas().ListActividadesDeportivas(idTipoActividadDeportiva, IdEmpresa);

            return ListActividades;
        }

        [WebMethod(EnableSession = true)]
        public int DeleteActividadDeportiva(int idActividadDeportiva) {

            int RowAffected = new BusActividadesDeportivas().BajaActividadesDeportivas(idActividadDeportiva);
            return RowAffected;

        }


        [WebMethod(EnableSession = true)]
        public EntActividadesDeportivas ObtenerDatosConsulta(int idActividadDeportiva) {
            EntActividadesDeportivas Actividad = new BusActividadesDeportivas().GetActividadDeportivaPorId(idActividadDeportiva);
            return Actividad;
        }

        [WebMethod(EnableSession = true)]
        public int ActualizarDatosMod(string [] parameters) {
            EntActividadesDeportivas Actividad = fillActividadDeportiva(parameters);
            int RowAffected = new BusActividadesDeportivas().ModificacionActividadDeportiva(Actividad);
            return RowAffected;
        }


        public EntActividadesDeportivas fillActividadDeportiva(string[] parameters) {
            byte[] ArrayByte;
            EntActividadesDeportivas EntActividad = new EntActividadesDeportivas();

            EntActividad.IdActividadDeportiva = Convert.ToInt32(parameters[6]);
            EntActividad.NombreActividadDeportiva = parameters[0];
            EntActividad.ActividadDeportiva = new EntCatTipoActividadDeportiva();
            EntActividad.ActividadDeportiva.IdTipoActividadDeportiva = Convert.ToInt32(parameters[1]);
            EntActividad.Estatus = parameters[2];

            if (parameters[3].Length <= 1)
            {
                ArrayByte = new BusActividadesDeportivasImgDefault()
                    .GetImageActividadesDeportivasDefault().FirstOrDefault(actividad => actividad.IdImageDefault == Convert.ToInt32(parameters[3])).Fotografia;
            }
            else {
                ArrayByte = Convert.FromBase64String(parameters[3]);
            }

            EntActividad.Fotografia = ArrayByte;
            EntActividad.DescActividadDeportiva = parameters[4];
            EntActividad.DescImagen = parameters[5];

            return EntActividad;
        }


    }
}
