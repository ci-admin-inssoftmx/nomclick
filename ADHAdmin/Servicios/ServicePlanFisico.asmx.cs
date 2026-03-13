using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using com.inssoftmx.Entity;
using com.inssoftmx.Business;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServicePlanFisico
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServicePlanFisico : System.Web.Services.WebService
    {
        [WebMethod(EnableSession = true)]
        public List<EntCatTipoFiltroPlanFisico> GetDdlTipoDeFiltro()
        {
            List<EntCatTipoFiltroPlanFisico> ListTipoDeFiltro = new BusCatTipoFiltroPlanFisico().GetCatTipoFiltroPlanFisico();
            return ListTipoDeFiltro;

        }

        [WebMethod(EnableSession = true)]

        public List<EntCatTipoRiesgo> GetDdlTipoDeRiesgoOrGenero(string data)
        {
            int IdTipoDeFiltro = Convert.ToInt32(data);
            List<EntCatTipoRiesgo> ListTipoRiesgo = new List<EntCatTipoRiesgo>();

            switch (IdTipoDeFiltro)
            {
                case 1:
                    ListTipoRiesgo = new BusCatTipoRiesgo().GetCatTipoFiltroPlanFisico();
                    break;

                case 2:
                    ListTipoRiesgo.Add(new EntCatTipoRiesgo { IdCatTipoRiesgo = 0, DescCatTipoRiesgo = "Femenino" });
                    ListTipoRiesgo.Add(new EntCatTipoRiesgo { IdCatTipoRiesgo = 1, DescCatTipoRiesgo = "Masculino" });

                    break;
            }


            return ListTipoRiesgo;

        }

        [WebMethod(EnableSession = true)]
        public List<EntActividadesDeportivas> GetSportActivitiesFromDB(int idCatTypeActivity)
        {
            //Cambiar los datos harcodeados 
            EntAccesoUsuarios EntMedico = validateAccesUser();
            List<EntActividadesDeportivas> ListSportActivities = new BusActividadesDeportivas().ListActividadesDeportivasActivas(idCatTypeActivity, EntMedico.Empleado.Empresa.IdEmpresa);
            return ListSportActivities;
        }

        [WebMethod(EnableSession = true)]
        public int InsertPhysicalPlan(string[] parameters, string[] ListActivities)
        {
            int AffectedRows = 0;
            int IdPhysicalPlan = 0;
            List<EntActividadesFisicasPorPlan> ListEntActivities = LoadSportActivities(ListActivities);
            EntPlanFisico Plan = LoadEntPlanFisico(parameters);


            switch (parameters[3])
            {
                case "1":

                    break;
                case "2":
                    AffectedRows = new BusPlanFisico().AltaPlanFisico(Plan, out IdPhysicalPlan);
                    AffectedRows = new BusActividadesFisicasPorPlan().AltaActividadesFisicaPorPlan(ListEntActivities, IdPhysicalPlan);
                    AffectedRows = new BusPlanFisicoDet().AltaPlanFisicoDetGenero(Plan.EntCatTipoRiesgo.IdCatTipoRiesgo, IdPhysicalPlan);

                    break;
                case "3":
                    AffectedRows = new BusPlanFisico().AltaPlanFisico(Plan, out IdPhysicalPlan);
                    AffectedRows = new BusActividadesFisicasPorPlan().AltaActividadesFisicaPorPlan(ListEntActivities, IdPhysicalPlan);
                    AffectedRows = new BusPlanFisicoDet().AltaPlanFiscoDetColaborador(Convert.ToInt32(parameters[6]), IdPhysicalPlan);
                    break;
            }

            return AffectedRows;
        }

        private EntPlanFisico LoadEntPlanFisico(string[] parameters)
        {
            EntPlanFisico Plan = new EntPlanFisico();
            Plan.FiltroPlanFisico = new EntCatTipoFiltroPlanFisico();
            Plan.Empresa = new EntEmpresas();
            EntAccesoUsuarios EntMedico = validateAccesUser();

            Plan.DescPlanFisico = parameters[0];//Nombre 
            Plan.FechaInicio = parameters[1];//Fecha inicio 
            Plan.FechaFin = parameters[2];//Fecha fin 
            Plan.FiltroPlanFisico.IdCatTipoFiltroPlanFisico = Convert.ToInt32(parameters[3]); //Tipo de filtro 
            if (parameters[4] != "Seleccione:") {
                Plan.EntCatTipoRiesgo.IdCatTipoRiesgo = Convert.ToInt32(parameters[4]);  //Tipo de Riesgo ,
            }
            Plan.IdTipoPlanFisico = Convert.ToInt32(parameters[5]);
            Plan.Empresa.IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa; //IdEmpresa 

            return Plan;

        }

        private List<EntActividadesFisicasPorPlan> LoadSportActivities(string[] ListActivities)
        {
            List<EntActividadesFisicasPorPlan> ListEntActivities = new List<EntActividadesFisicasPorPlan>();

            for (var i = 0; i < ListActivities.Length; i++)
            {
                EntActividadesFisicasPorPlan Acivity = new EntActividadesFisicasPorPlan();
                Acivity.IdActividadFisicaPorPlan = Convert.ToInt32(ListActivities[i]);
                ListEntActivities.Add(Acivity);

            }

            return ListEntActivities;

        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado GenerateImage(string EmployeeName)
        {
            Session["ListaColaborador"] = null;
            EntTipoImagen TypeImage = new EntTipoImagen();
            EntEmpleado LoadEmployee = new EntEmpleado();

            if (validateAccesUser() != null)
            {
                EntAccesoUsuarios EntMedico = validateAccesUser();
                int IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
                string Name = string.Empty;
                string LastName = string.Empty;
                string SecondLastName = string.Empty;

                if (Session["ListaColaborador"] == null)
                {
                    if (!string.IsNullOrEmpty(EmployeeName))
                    {
                        string[] SearchEmployees = EmployeeName.Split('-');
                        string IdAssociated = string.Empty;
                        string NameEmployee = string.Empty;

                        if (SearchEmployees.Length > 1)
                        {
                            IdAssociated = SearchEmployees[0];
                            NameEmployee = SearchEmployees[1];
                        }

                        if (Session["AutoCompleteList"] != null)
                        {
                            List<EntEmpleado> Employees = (List<EntEmpleado>)Session["AutoCompleteList"];

                            foreach (var Employee in Employees)
                            {
                                if (IdAssociated.Trim().Equals(Employee.NoColaborador.ToString()) &&
                                    NameEmployee.Trim().Equals(Employee.NombreCompleto.Trim()))
                                {
                                    IdEmpresa = Employee.IdEmpresa;
                                    Name = Employee.Nombres;
                                    LastName = Employee.ApellidoPaterno;
                                    SecondLastName = Employee.ApellidoMaterno;
                                    break;
                                }
                            }
                            if (!string.IsNullOrEmpty(Name))
                            {

                                EntEmpleado Empleado = new BusEmpleado().BusquedaEmpleado(IdEmpresa, IdAssociated, Name, LastName, SecondLastName);
                                LoadEmployee = Empleado;
                                Session["ListaColaborador"] = Empleado;
                            }
                            else {

                                Session["ListaColaborador"] = null;
                            }


                        }
                        else {
                            Session["ListaColaborador"] = null;
                            LoadEmployee = null;
                        }

                    }
                    else {
                        Session["ListaColaborador"] = null;
                        LoadEmployee = null;
                    }
                }

            }
            else {

                LoadEmployee = null;
            }

            return LoadEmployee;
        }

        [WebMethod(EnableSession = true)]
        public List<EntActividadesDeportivas> HasActivities(int IdTipoPlanFisico)
        {
            int Actividades = 0;
            EntAccesoUsuarios EntMedico = validateAccesUser();
            int IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
            

            List<EntActividadesDeportivas> ListActividades = new BusActividadesDeportivas().ListActividadesDeportivasActivas(IdTipoPlanFisico, IdEmpresa);

            if (ListActividades.Count > 0)
            {
                Actividades = ListActividades.Count;
            }

            return ListActividades;
        }

        [WebMethod(EnableSession = true)]
        public List<EntPlanFisico> getDataPlanesFisico(int IdTipoPlanFisico) {

            EntAccesoUsuarios EntMedico = null;
            int IdEmpresa = 0;

            if (validateAccesUser() != null)
            {
                 EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                 IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
                return  new BusPlanFisico().GetListPhysicalPlan(IdTipoPlanFisico, IdEmpresa);
            }
            

            return null;
        }


        [WebMethod(EnableSession = true)]
        public int BorrarPlanFisico(int idPlanFisico) {
            int AffectedRow = new BusPlanFisico().DeletePhysicalPlan(idPlanFisico);
            return AffectedRow;

        }

        [WebMethod(EnableSession = true)]
        public List<EntActividadesDeportivas> ObtenerActividadesPorPlan(int idPlanFisico) {
            List<EntActividadesDeportivas> ListActividades = new BusActividadesFisicasPorPlan().GetActividadesFisicasPorPlan(idPlanFisico);
            return ListActividades;
        }

        [WebMethod(EnableSession = true)]
        public EntPlanFisico ObtenerInformacionPlan(int idPlanFisico) {

            EntPlanFisico PlanFisico = new BusPlanFisico().GetPlanFisicoPorId(idPlanFisico);
            return PlanFisico;
        }

        [WebMethod(EnableSession = true)]
        public EntEmpleado ObtenerEntEmpelado(int idPlanFisico) {
            int IdEmpleado = new BusPlanFisicoDet().GetIdEmpleado(Convert.ToInt32(idPlanFisico));
            EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(IdEmpleado);
            Session["ListaColaborador"] = Empleado;
            return Empleado;
        }

        [WebMethod(EnableSession = true)]
        public List<EntActividadesDeportivas> ActividadesPorIdPlan(int idPlanFisico) {
            List<EntActividadesDeportivas> Actividades = new BusActividadesFisicasPorPlan().GetActividadesFisicasPorPlan(idPlanFisico);
            return Actividades;
        }

        [WebMethod(EnableSession = true)]
        public int updatePhysicalPlan(string[] parameters, string[] ListActivities) {
            int AffectedRows = 0;
            int IdTipoRiesgo = Convert.ToInt32(parameters[5]);
            int IdPhysicalPlan = Convert.ToInt32(parameters[4]);
            List<EntActividadesFisicasPorPlan> ListEntActivities = LoadSportActivities(ListActivities);
            EntPlanFisico Plan = LoadEntPlanFisicoMod(parameters);


            switch (parameters[3])
            {
                case "1":

                    break;
                case "2":
                    AffectedRows = new BusPlanFisico().UpdatePlanFisicoPorGenero(Plan);
                    AffectedRows = new BusActividadesFisicasPorPlan().DeleteActividadesDeportivasPorPlan(IdPhysicalPlan);
                    AffectedRows = new BusActividadesFisicasPorPlan().AltaActividadesFisicaPorPlan(ListEntActivities, IdPhysicalPlan);
                    AffectedRows = new BusPlanFisicoDet().DeletePlanFisicoDet(IdPhysicalPlan);
                    AffectedRows = new BusPlanFisicoDet().InsertPlanFisicoDet(IdTipoRiesgo, IdPhysicalPlan);
                    break;
                case "3":
                    EntEmpleado Empleado = (EntEmpleado) Session["ListaColaborador"];
                    AffectedRows = new BusPlanFisico().UpdatePlanFisico(Plan);
                    AffectedRows = new BusPlanFisicoDet().DeletePlanFisicoDet(IdPhysicalPlan);
                    AffectedRows = new BusPlanFisicoDet().AltaPlanFiscoDetColaborador(Empleado.IdEmpleado, IdPhysicalPlan);
                    AffectedRows = new BusActividadesFisicasPorPlan().DeleteActividadesDeportivasPorPlan(IdPhysicalPlan);
                    AffectedRows = new BusActividadesFisicasPorPlan().AltaActividadesFisicaPorPlan(ListEntActivities,IdPhysicalPlan);
                    break;
            }

            return AffectedRows;

        }


        private EntPlanFisico LoadEntPlanFisicoMod(string[] parameters)
        {
            EntPlanFisico Plan = new EntPlanFisico();
            Plan.FiltroPlanFisico = new EntCatTipoFiltroPlanFisico();
            Plan.Empresa = new EntEmpresas();
            EntAccesoUsuarios EntMedico = validateAccesUser();

           
            Plan.DescPlanFisico = parameters[0];//Nombre 
            Plan.FechaInicio = parameters[1];//Fecha inicio 
            Plan.FechaFin = parameters[2];//Fecha fin 
            Plan.FiltroPlanFisico.IdCatTipoFiltroPlanFisico = Convert.ToInt32(parameters[3]); //Tipo de filtro 
            Plan.IdPlanFisico = Convert.ToInt32(parameters[4]);
            //Tipo de Riesgo ,
            Plan.EntCatTipoRiesgo.IdCatTipoRiesgo = Convert.ToInt32(parameters[5]);
            Plan.IdTipoPlanFisico = Convert.ToInt32(parameters[6]);
            Plan.Empresa.IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa; //IdEmpresa 

            return Plan;

        }


        [WebMethod(EnableSession = true)]
        public List<EntPlanFisico> HasPhysicalPlan(int IdTipoPlanFisico)
        {
            EntAccesoUsuarios EntMedico = validateAccesUser();
            int IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;

            List<EntPlanFisico> ListPlanes = new BusPlanFisico().GetListPhysicalPlan(IdTipoPlanFisico,IdEmpresa);

            return ListPlanes;

        }

        private EntAccesoUsuarios validateAccesUser()
        {
            EntAccesoUsuarios EntMedico = null;
            if (Session["UsuarioEmpleado"] != null)
            {
                EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            }

            return EntMedico;
        }

        [WebMethod(EnableSession = true)]
        public void ClearSession() {
            Session["ListaColaborador"] = null;
        }

    }
}
