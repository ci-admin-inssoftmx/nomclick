using com.inssoftmx.Entity;
using com.inssoftmx.Business;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.Globalization;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfNotaEvolucion : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string message;

        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                WfBusquedaSocio1.generarImagen();
                if (!IsPostBack)
                {
                    ObtenerSesionesModulo();
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:
                            TituloModulo("ALTA");
                            modulo.Value = Acciones.Alta.ToString();
                            CargarEmpleado();
                            break;
                        case Acciones.Consulta:
                            TituloModulo("CONSULTA");
                            modulo.Value = Acciones.Consulta.ToString();
                            CargarEmpleado();
                            break;
                        case Acciones.Modificaciones:
                            TituloModulo("MODIFICACIÓN");
                            modulo.Value = Acciones.Modificaciones.ToString();
                            CargarEmpleado();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void validateAssociateInformation()
        {
            try {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        if (Session["ListaColaborador"] != null)
                        {
                            EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                            if (Empleado.IdEmpleado == 0)
                            {
                                throw new ApplicationException("Colaborador no existe");
                            }
                            else
                            { CargarEmpleado(); }
                        }
                        break;
                    case Acciones.Consulta:
                        if (Session["ListaColaborador"] != null)
                        {
                            EntEmpleado entEmpleadoCosulta = (EntEmpleado)Session["ListaColaborador"];
                            if (entEmpleadoCosulta.IdEmpleado == 0)
                            {
                                throw new ApplicationException("Colaborador no existe");
                            }
                            else
                            {

                                LlenarGridConsultas(entEmpleadoCosulta.IdEmpleado);
                            }
                        }
                        else {

                            throw new ApplicationException("Es necesario cargar un colaborador ");
                        }
                        break;
                    case Acciones.Modificaciones:
                        if (Session["ListaColaborador"] != null)
                        {
                            EntEmpleado entEmpleadoMod = (EntEmpleado)Session["ListaColaborador"];
                            if (entEmpleadoMod.IdEmpleado == 0)
                            {
                                throw new ApplicationException("Colaborador no existe");
                            }
                            else
                            {

                                //string SessionActualiza = Session["sessionActualiza"].ToString();
                                if (Session["sessionActualiza"] == null)
                                {
                                    LlenarGridConsultas(entEmpleadoMod.IdEmpleado);
                                }

                            }
                        }
                        else {
                            throw new ApplicationException("Es necesario cargar un colaborador ");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void LlenarEvolucionMedicaAlta()
        {
            try {
                EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                EntEmpleado Medico = new BusEmpleado().ObtenerEmpleado(EntMedico.Empleado.IdEmpleado);
                DateTime FechaActual = DateTime.Now;

                if (Session["ListaColaborador"] != null)
                {
                    EntEmpleado Colaborador = (EntEmpleado)Session["ListaColaborador"];
                    EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(Colaborador.IdEmpleado);
                    //DATOS DEL EMPLEADO
                    //txtNombreEmpleado.Text = Empleado.NombreCompletoEmpleado;
                    //txtNombreEmpleado.ReadOnly = true;
                    //txtAntiguedaEnCompania.Text = Empleado.AntiguedadEmpresa;
                    //txtAntiguedaEnCompania.ReadOnly = true;
                    //HidIdCatLugarDeTrabajo.Value = Empleado.LugarDeTrabajo.IdCatLugarTrabajo.ToString();
                    //txtUnidadOperativa.Text = Empleado.LugarDeTrabajo.DescCatLugarTrabajo;
                    //txtUnidadOperativa.ReadOnly = true;
                    //txtEdadEmpleado.Text = Empleado.EdadEmpleado.ToString() + " Años";
                    //txtEdadEmpleado.ReadOnly = true;
                    //txtAntiguedadPosicionActual.Text = "Pendiente";//Se deja con este contenido para el 3 sprint de Femsa
                    //txtAntiguedadPosicionActual.ReadOnly = true;
                    //txtEstacionTrabajo.Text = Empleado.NivelEmpresa.DescCatNivel;
                    //txtEstacionTrabajo.ReadOnly = true;
                    //HidPuestoTrabajo.Value = Empleado.NivelEmpresa.IdCatNivel.ToString();
                    //txtFechaDeAtencion.Text = Empleado.FechaDeAtencionEmpleado;
                    //txtFechaDeAtencion.ReadOnly = true;
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
      

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["ListaColaborador"] != null)
                {
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:
                            EntEvolucionMedica Consulta = GetEntidadNotaMedicaEvolucion();
                            EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                            int AltaConsulta = new BusEvolucionMedica().AltaNotaMedicaEvolucion(Consulta, Empleado);
                            if (AltaConsulta != 0)
                            {
                            }
                            break;
                        case Acciones.Modificaciones:
                            //Session["UploadFileName"] = fluUploadFile;
                            Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionModificar);
                            break;
                    }
                }
                else {
                    throw new ApplicationException("Es necesario cargar un colaborador ");
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void MostrarMensajePDF(Panel PnlMensaje, Label lblTextoMensaje, Button BtnAceptarMensaje, Button BtnCancelarMensaje, Button BtnConfirmarMensaje, string mensaje, int TipoMensaje)
        {
            try {
                lblTextoMensaje.Text = mensaje;

                if (TipoMensaje == 1)//Aceptarmensaje
                {
                    BtnCancelarMensaje.Visible = true;
                    BtnCancelarMensaje.Text = "Descargar PDF";
                    BtnConfirmarMensaje.Visible = false;
                    BtnAceptarMensaje.Visible = true;
                }
                else if (TipoMensaje == 2)
                {
                    BtnCancelarMensaje.Visible = false;
                    BtnConfirmarMensaje.Visible = false;
                    BtnAceptarMensaje.Visible = true;
                }
                else//Confirmar mensaje
                {
                    BtnCancelarMensaje.Visible = true;
                    BtnConfirmarMensaje.Visible = true;
                    BtnAceptarMensaje.Visible = false;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
 
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Alta)
                {
                    EntEmpleado EntEmpleado = (EntEmpleado)Session["ListaColaborador"];

                    int IdEvolucionMedica = new BusEvolucionMedica().GetIdEvolucionMedica(EntEmpleado.IdEmpleado);

                    Response.Write("<script>");
                    Response.Write("window.open('WfNotaEvolucionPdf.aspx?IdReporteMedicoPdf=1&IdEvolucionMedica=" + IdEvolucionMedica + "','_blank')");
                    Response.Write("</script>");
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                EntEmpleado EntEmpleado = (EntEmpleado)Session["ListaColaborador"];
                EntEvolucionMedica NotaEvolucion = GetEntidadNotaMedicaEvolucion();
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Modificaciones:
                        int Modificacion = 0;
                        if (UploadFileConsultaMedica(NotaEvolucion))
                        {
                            Modificacion = new BusEvolucionMedica().ModificacionNotaMedicaEvolucion(NotaEvolucion, EntEmpleado.IdEmpleado);
                        }
                        else {
                            Modificacion = new BusEvolucionMedica().ModificacionNotaMedicaEvolucion(NotaEvolucion, EntEmpleado.IdEmpleado);
                        }
                        break;
                }
                //Session.Remove("sessionActualiza");
                Session["sessionActualiza"] = null;
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {

        }


        //Gridview 
        protected void GvConsultaMedica_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            try
            {
                //HiddenField HfIdConsulta = (HiddenField)GvConsultaMedica.Rows[e.NewSelectedIndex].FindControl("IdEvolucionMedica");
                //int IdEvolucionMedica = Convert.ToInt32(HfIdConsulta.Value);
                //EntEvolucionMedica ConsultaMedica = new BusEvolucionMedica().ObtenerConsultaPorId(IdEvolucionMedica);
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Consulta:
                        //if (ConsultaMedica.Archivo != string.Empty)
                        //{
                        //    //REPORTE YA FIRMADO
                        //    Response.Write("<script>");
                        //    Response.Write("window.open('WfNotaEvolucionPdf.aspx?IdReporteMedicoPdf=2&IdEvolucionMedica=" + IdEvolucionMedica + "','_blank')");
                        //    Response.Write("</script>");

                        //}
                        //else
                        //{
                            //Response.Write("<script>");
                            //Response.Write("window.open('WfNotaEvolucionPdf.aspx?IdReporteMedicoPdf=1&IdEvolucionMedica=" + IdEvolucionMedica + "','_blank')");
                            //Response.Write("</script>");

                        //}

                        break;
                    case Acciones.Modificaciones:
                        //LlenaEvolucionMedicaModificacion(IdEvolucionMedica);
                        Session["sessionActualiza"] = "SI";
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void GvConsultaMedica_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                //GvConsultaMedica.PageIndex = e.NewPageIndex;
                LlenarGridConsultas(Empleado.IdEmpleado);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        private void LlenaEvolucionMedicaModificacion(int IdEvolucionMedica)
        {
            try {
                EntEmpleado Colaborador = (EntEmpleado)Session["ListaColaborador"];
                EntEmpleado Empleado = new BusEmpleado().ObtenerEmpleado(Colaborador.IdEmpleado);
                EntEvolucionMedica ConsultaMedica = new BusEvolucionMedica().ObtenerConsultaPorId(IdEvolucionMedica);
                EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                EntEmpleado Medico = new BusEmpleado().ObtenerEmpleado(ConsultaMedica.Medico.IdEmpleado);
                //List<EntCatTipoAtencionMedica> TipoAtencion = new BusCatTipoAtencionMedica().ObtenerTipoAtencionMedica();
                int IdTipoAtencion = 0;
                //txtNombreEmpleado.ReadOnly = true;
                //txtAntiguedaEnCompania.Text = ConsultaMedica.AntiguedadEmpresa;
                //txtAntiguedaEnCompania.ReadOnly = true;
                //txtUnidadOperativa.Text = ConsultaMedica.UnidadOperativaEmpleado.DescCatLugarTrabajo;
                //HidIdCatLugarDeTrabajo.Value = ConsultaMedica.UnidadOperativaEmpleado.IdCatLugarTrabajo.ToString();
                //txtUnidadOperativa.ReadOnly = true;
                //txtImpresionDiagnostico.Text = ConsultaMedica.ImpresionDiagnostica;
                //txtEdadEmpleado.Text = Empleado.Edad.ToString() + " Años";
                //txtEdadEmpleado.ReadOnly = true;
                //txtImpresionDiagnostico.ReadOnly = true;
                //txtAntiguedadPosicionActual.Text = "";
                //txtAntiguedadPosicionActual.ReadOnly = true;
                //HidPuestoTrabajo.Value = ConsultaMedica.PuestoEmpleado.IdCatNivel.ToString();
                //txtEstacionTrabajo.Text = ConsultaMedica.PuestoEmpleado.DescCatNivel;
                //txtEstacionTrabajo.ReadOnly = true;
                //txtFechaDeAtencion.Text = ConsultaMedica.FechaAtencionMedica;
                //txtFechaDeAtencion.ReadOnly = true;
                var fecha = ConsultaMedica.ProximaConsulta.ToString();
                //txtProximaConsulta.Text = ConsultaMedica.ProximaConsulta.ToString();
                //txtProximaConsulta.ReadOnly = false;
                //txtNombreDoctor.Text = Medico.NombreCompleto;
                //txtNombreDoctor.ReadOnly = true;
                //txtSubjetivo.Text = ConsultaMedica.Subjetivo;
                //txtObjetivo.Text = ConsultaMedica.Objetivo;
                //txtEvaluacion.Text = ConsultaMedica.Evaluacion;
                //txtPlan.Text = ConsultaMedica.PlanEvolucion;
                IdTipoAtencion = int.Parse(ConsultaMedica.AtencionMedica.IdCatTipoAtencionMedica.ToString());
                //HidIdMedico.Value = Medico.IdEmpleado.ToString();
                //HidIdEvolucionMedica.Value = ConsultaMedica.IdEvolucionMedica.ToString();
                //rblTipoDeAtencion.SelectedValue = ConsultaMedica.AtencionMedica.IdCatTipoAtencionMedica.ToString();
                //rblIncapacidaEmpleado.SelectedValue = ConsultaMedica.Incapacidad.ToString();
                //txtNombreDoctor.Text = Medico.NombreCompletoMedico;
                //txtCedulaProfesional.Text = Medico.CedulaProfesional;
                //txtCedulaProfesional.ReadOnly = true;
                //txtObservaciones.Text = ConsultaMedica.Observaciones;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private EntEvolucionMedica GetEntidadNotaMedicaEvolucion()
        {
            try {
                EntEvolucionMedica Consulta = new EntEvolucionMedica();
                CultureInfo cultureMex = new CultureInfo("es-MX");
                EntEmpleado EntEmpleado = (EntEmpleado)Session["ListaColaborador"];
                EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                Regex Rgx = new Regex(@"[^\d]");
                //bool isItemSelected = false;
                Consulta.Empleado = new EntEmpleado();
                Consulta.Empleado.IdEmpleado = EntEmpleado.IdEmpleado;
                //Consulta.EdadEmpleado = int.Parse(Rgx.Replace(txtEdadEmpleado.Text, string.Empty).ToString());
                //Consulta.AntiguedadEmpresa = txtAntiguedaEnCompania.Text;
                Consulta.AntiguedadPuesto = "Pendiente";
                Consulta.UnidadOperativaEmpleado = new EntCatLugaresTrabajo();
                //Consulta.UnidadOperativaEmpleado.IdCatLugarTrabajo = int.Parse(HidIdCatLugarDeTrabajo.Value);
                Consulta.PuestoEmpleado = new EntCatNivelesEmpresa();
                //Consulta.PuestoEmpleado.IdCatNivel = int.Parse(HidPuestoTrabajo.Value);
                //Consulta.ImpresionDiagnostica = txtImpresionDiagnostico.Text;
                //Consulta.FechaAtencion = Convert.ToDateTime(txtFechaDeAtencion.Text);
                Consulta.AtencionMedica = new EntCatTipoAtencionMedica();
                Consulta.Medico = new EntEmpleado();
                //Consulta.Medico.IdEmpleado = int.Parse(HidIdMedico.Value);
                //Consulta.Subjetivo = txtSubjetivo.Text;
                //Consulta.Objetivo = txtObjetivo.Text;
                //Consulta.Evaluacion = txtEvaluacion.Text;
                //Consulta.PlanEvolucion = txtPlan.Text;
                //Consulta.Incapacidad = int.Parse(rblIncapacidaEmpleado.SelectedValue);
                //Consulta.AtencionMedica.IdCatTipoAtencionMedica = Convert.ToInt32(rblTipoDeAtencion.SelectedValue);
                //Consulta.Observaciones = txtObservaciones.Text;
                Consulta.Archivo = "";

                //if (txtProximaConsulta.Text != "")
                //{
                //    var proximaConsulta = txtProximaConsulta.Text.Replace("-", "/");
                //    var date = Convert.ToDateTime(proximaConsulta, cultureMex).Date;

                //    if (DateTime.Compare(date, DateTime.Now.Date) > 0)
                //    {
                //        Consulta.ProximaConsulta = Convert.ToDateTime(proximaConsulta, cultureMex);
                //    }
                //    else {
                //        throw new ApplicationException("La fecha de próxima consulta debe ser posterior a la fecha actual");
                //    }
                //}
                //else {
                //    throw new ApplicationException("La próxima consulta es obligatoria");
                //}

                if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Modificaciones)
                {
                    //Consulta.IdEvolucionMedica = int.Parse(HidIdEvolucionMedica.Value);
                }
                return Consulta;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        //CARGA EL PDF EN LA CARPETA CONSULTA MEDICA Y ESTABLECE EL NOMBRE DEL ARCHIVO EN LA ENTIDAD 
        private bool UploadFileConsultaMedica(EntEvolucionMedica Consulta)
        {
            //bool isUploadFile = false;
            //fluUploadFile = (FileUpload)Session["UploadFileName"];
            //string Ruta = Server.MapPath("ConsultaMedica/");
            //string NameFile = Path.GetFileName(fluUploadFile.FileName);
            //string NewFileName = "EvolucionMedica " + Consulta.IdEvolucionMedica + "" + DateTime.Now.ToString("yyyy-MM-dd") + ".pdf";

            //try
            //{
            //    if (fluUploadFile.HasFile)
            //    {
            //        if (Path.GetExtension(NameFile).ToLower() == ".pdf")
            //        {
            //            fluUploadFile.PostedFile.SaveAs(Ruta + NewFileName);
            //            isUploadFile = true;
            //            Consulta.Archivo = NewFileName;
            //            lblUploadFile.Text = "Archivo cargado correctamente";
            //        }
            //        else {
            //            lblUploadFile.Text = "Solo se admite PDF";
            //        }
            //    }
            //    else {
            //        lblUploadFile.Text = "Selecciona un archivo";
            //    }
            //}
            //catch (Exception ex)
            //{
            //    message = UtExcepciones.GetExceptionMessageByType(ex);


            //}
            return true;
        }

        public void CargarEmpleado()
        {
            try {
                if (Session["ListaColaborador"] != null)
                {
                    EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                    Image ImagenColaborador = (Image)WfBusquedaSocio1.FindControl("imagenColaborador");
                    ImagenColaborador.ImageUrl = "~/WfImagenes.aspx?Id=" + Empleado.IdEmpleado + "&TipoImagen=" + TipoImagen.ImagenEmpleado;
                    Label lblNombreEmpleado = (Label)WfBusquedaSocio1.FindControl("lblnombreCompleto");
                    lblNombreEmpleado.Text = Empleado.NombreCompleto;
                    WfBusquedaSocio1.FindControl("associateContainer").Visible = true;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        private void LlenarGridConsultas(int IdEmpleado)
        {
            try {
                CargarEmpleado();
                List<EntEvolucionMedica> listNotas = new BusEvolucionMedica().ObtenerListaConsultasMedicas(IdEmpleado);
                if (listNotas.Count > 0)
                {
                    //ImagenesAccionesGrid(GvConsultaMedica, Accion);
                    //GvConsultaMedica.DataSource = listNotas;
                    //GvConsultaMedica.DataBind();
                }
                else
                {
                    //ImagenesAccionesGrid(GvConsultaMedica, Accion);
                    //GvConsultaMedica.DataSource = listNotas;
                    //GvConsultaMedica.DataBind();
                    Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void ImgBtnConsulta_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                Response.Write("<script>");
                //Response.Write("window.open('WfNotaEvolucionPdf.aspx?IdReporteMedicoPdf=1&IdEvolucionMedica=" + HidIdEvolucionMedica.Value + "','_blank')");
                Response.Write("</script>");
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}