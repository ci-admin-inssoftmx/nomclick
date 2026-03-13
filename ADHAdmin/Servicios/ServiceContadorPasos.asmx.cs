using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServiceContadordePasos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceContadordePasos : System.Web.Services.WebService
    {
        #region Métodos Post para Agregar, Modificar y dar de Baja un reto.
        //-----------
        //Acción Alta 
        //-----------
        [WebMethod(EnableSession = true)]
        public int AgregarRetos(string[] parametros)
        {
            EntRetos Reto = new EntRetos();
            Reto = ObtenerInfoEntReto(parametros);
            int lineasAfectadas = new BusRetos().AgreagarReto(Reto);
            return lineasAfectadas;
        }
        //-----------
        //Acción Baja. 
        //-----------
        [WebMethod(EnableSession = true)]
        public int BajaRetos(int idReto)
        {
            int IdReto = Convert.ToInt32(idReto);                        
            return new BusRetos().BajaLogicaRetos(IdReto); 
        }
        //-------------------
        //Acción Modificación.
        //-------------------
        [WebMethod(EnableSession = true)]
        public int ModificarRetos(string[] parametros)
        {
            EntRetos Reto = new EntRetos();
            Reto = ObtenerInfoEntReto(parametros);
            int lineasAfectadas = new BusRetos().ModificarReto(Reto);
            return lineasAfectadas;
        }
        //-------------------------------
        //Acción Modificación por estatus.
        //-------------------------------
        [WebMethod(EnableSession = true)]
        public int ModificarRetosEstatus(string[] parametros)
        {
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            EntRetos Reto = new EntRetos();
            Reto = ObtenerInfoEntReto(parametros);
            int lineasAfectadas = new BusRetos().ModificarRetoEstatus(Reto, AccesoUsuario.Empleado.Empresa.IdEmpresa);
            return lineasAfectadas;
        }
        #endregion
        #region Métodos para llenar Taba según la acción 
        //-------------------------------------------------
        //Acción para llenar la tabla en la acción de baja.
        //-------------------------------------------------
        [WebMethod(EnableSession = true)]
        public List<EntRetos>ListaLlenarTablaBaja()
        {            
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            string Estatus = "1,2";
            List<EntRetos> LstRetos = new BusRetos().ObtenerListaRetos(Estatus, AccesoUsuario.Empleado.Empresa.IdEmpresa);
            return LstRetos;
        }
        //----------------------------------------------
        //Acción para llenar tabla en la acción Consulta. 
        //----------------------------------------------
        [WebMethod(EnableSession = true)]
        public List<EntRetos> ListaLlenarTablaConsulta()
        {
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            string Estatus = "0,1,2,3";
            List<EntRetos> LstRetos = new BusRetos().ObtenerListaRetos(Estatus, AccesoUsuario.Empleado.Empresa.IdEmpresa);
            return LstRetos;
        }
        //---------------------------------------------------
        //Acción para llenar tabla en la acción Modificación.
        //---------------------------------------------------
        [WebMethod(EnableSession = true)]
        public List<EntRetos> ListaLlenarTablaModificacion()
        {
            
            string Estatus = "0,1,2";
            EntAccesoUsuarios AccesoUsuario = null;
            List<EntRetos> LstRetos = null;
            if (Session["UsuarioEmpleado"] != null)
            {
                AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                LstRetos = new BusRetos().ObtenerListaRetos(Estatus, AccesoUsuario.Empleado.Empresa.IdEmpresa);

            }
            return LstRetos;
        }
        //-------------------------------------------------------------------
        //Consulta para traer los participantes de un reto para llenar tabla.
        //-------------------------------------------------------------------
        [WebMethod(EnableSession = true)]
        public List<EntEmpleadoReto> ObtenerParticipantesRetos(int idReto)
        {
            List<EntEmpleadoReto> LstRetos = new BusRetos().ObtenerParticipantesReto(idReto);
            return LstRetos;
        }
        #endregion
        #region Consulta para llenar los campos del formulario de Modificación.
        //----------------------------------------------------------------
        //Consulta para llenar el formulario en la acción de Modificación.
        //----------------------------------------------------------------
        [WebMethod(EnableSession = true)]
        public EntRetos ObtenerRetoPorId(int idReto)
        {
            EntRetos entReto = new BusRetos().ObtenerRetoCosultaPorId(idReto);
            return entReto;
        }

        #endregion
        #region Obtiene los valores del formulario para Alta de reto. 

        public EntRetos ObtenerInfoEntReto(string[] parametros)
        {

            EntRetos EntRetos = new EntRetos();

            EntRetos.NombreReto = parametros[0];
            EntRetos.FechaInicio = parametros[1];
            EntRetos.FechaFin = parametros[2];
            EntRetos.Categoria = new EntCatCategoria();
            EntRetos.Categoria.IdCategoria = Convert.ToInt32(parametros[3]);       
            EntRetos.IdSubCategoria = "0";
            EntRetos.Premio = parametros[4];
            EntRetos.DescPremio = parametros[5];
            EntRetos.TipoReto = new EntTipoReto();
            EntRetos.IdTipoReto = Convert.ToInt32(parametros[6]);
            EntRetos.ValorReto = parametros[7];
            EntRetos.Empleado = new EntEmpleado();
            EntRetos.IdTipoUsuario = 1;
            EntRetos.IdReto = Convert.ToInt32(parametros[8]);
            EntAccesoUsuarios AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            EntRetos.IdEstatus = (Convert.ToDateTime(parametros[1]).Date == DateTime.Now.Date ? 1 : 2);
            EntRetos.Empleado.IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
            EntRetos.IdEmpresa = AccesoUsuario.Empleado.Empresa.IdEmpresa;
            return EntRetos;
        }
        #endregion
        #region Desplegables de catálogos tipo reto y categoría
        //-------------------
        //Desplegables de catálosgos.
        //------------------
        [WebMethod(EnableSession = true)]
        public List<EntCatCategoria> ObtenerEntCatCategoria()
        {
            List<EntCatCategoria> LstCatCategoria = new BusCatCategoria().ObtenerEntCatCategoria();
            return LstCatCategoria;
        }
        [WebMethod(EnableSession = true)]
        public List<EntTipoReto> ObtenerEntTipoReto()
        {
            List<EntTipoReto> LstTipoReto = new BusTipoReto().ObtenerEntTipoReto();
            return LstTipoReto;
        }
        #endregion  
    }
}
