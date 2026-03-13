using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfAntecedentes : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string message;

        public void CargarEmpleado()
        {
            try {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                Image ImagenColaborador = (Image)WfBusquedaSocio1.FindControl("imagenColaborador");
                ImagenColaborador.ImageUrl = "~/WfImagenes.aspx?Id=" + Empleado.IdEmpleado + "&TipoImagen=" + TipoImagen.ImagenEmpleado;
                Label lblNombreEmpleado = (Label)WfBusquedaSocio1.FindControl("lblnombreCompleto");
                lblNombreEmpleado.Text = Empleado.NombreCompleto;
                WfBusquedaSocio1.FindControl("associateContainer").Visible = true;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {              
                WfBusquedaSocio1.generarImagen();
                ObtenerSesionesModulo();
                ObtenerTituloModulo();
                if (Session["ListaColaborador"] != null)
                {
                    ConsultaImage.Visible = false;
                    GenerarTablaHistoriaFamiliar();
                    llenarlistaantecedentes();
                    LLenarHistorialPersonal(lblDiabetes, lblCardiovasculares, lblRenales, lblNeurologicos, lblOncologicos, lblRespiratorios,
                    lblTraumaticos, lblQuirurgicos, lblEpilepticos, lblLumbalgia, lblAlergicos, lblOtros, lblHipertensos);
                    validateAssociateInformation();
                    if (!IsPostBack)
                    {

                        switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                        {

                            case Acciones.Alta:

                                MostrarPaneles(true, true, false, false);
                                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                                
                                LlenarAntecedentes(Empleado.IdEmpleado);
                              
                                break;
                            case Acciones.Consulta:


                                EntEmpleado EmpleadoC = (EntEmpleado)Session["ListaColaborador"];
                                //LlenarAntecedentes(EmpleadoC.IdEmpleado);
                                
                                LLenarConsultaGrid(EmpleadoC.IdEmpleado);
                                MostrarPaneles(false, false, true, false);
                                BloquearCampos(PnlAlta);


                                break;
                            case Acciones.Modificaciones:
                                EntEmpleado EmpleadoM = (EntEmpleado)Session["ListaColaborador"];
                           
                                LLenarConsultaGrid(EmpleadoM.IdEmpleado);

                                //LlenarAntecedentes(EmpleadoM.IdEmpleado);
                                MostrarPaneles(false, false, true, false);
                                break;
                        }
                    }
                }
                else
                {
                    MostrarPaneles(false, false, false, false);
                    throw new ApplicationException("Debes cargar un colaborador ");
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                //MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //throw new ApplicationException(ex.Message);
            }
        }

        //Genera tabla Historia Familiar -Antecedestes familiares
        public void GenerarTablaHistoriaFamiliar()
        {
            try
            {
                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text = "   <table id='tbHistorialFamiliar' class='table table-striped jambo_table bulk_action'>";
                PhHistoriaFamiliar.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<tr class='headings'>";
                LtHtml.Text += "<td class='column-title'>Antecedente</td>";
                LtHtml.Text += "<td class='column-title'>Abuelos</td>";
                LtHtml.Text += "<td class='column-title'>Padres</td>";
                LtHtml.Text += "<td class='column-title'>Hermanos</td>";
                LtHtml.Text += "<td class='column-title'>Hijos</td>";
                LtHtml.Text += "<td class='column-title'>Otros(especificar)</td>";
                LtHtml.Text += "<td class='column-title'>Comentarios</td>";
                LtHtml.Text += "</tr>";
                PhHistoriaFamiliar.Controls.Add(LtHtml);

                List<EntCatAntecedentesFamiliares> lstCatAgentesDet = new BusAntecedentesFamiliares().ListaAntecedentesFamiliares();

                foreach (EntCatAntecedentesFamiliares agentesDet in lstCatAgentesDet)
                {
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<tr class='even pointer'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);
                    //Primera Columna
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<td class='a-center'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    Label lblAgenteDet = new Label();
                    lblAgenteDet.ID = "AnteFam" + agentesDet.IdCatAntecedentesFamiliares.ToString();
                    lblAgenteDet.Text = agentesDet.DescCaAntecedentesFamiliares;
                    PhHistoriaFamiliar.Controls.Add(lblAgenteDet);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</td>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);
                    //Segunda Columna
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<td class='a-center'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    CheckBox cblAbuelos = new CheckBox();
                    cblAbuelos.ID = "cblAbuelos" + agentesDet.IdCatAntecedentesFamiliares;
                    cblAbuelos.CssClass = "flat";
                    PhHistoriaFamiliar.Controls.Add(cblAbuelos);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</td>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    //tercera Columna
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<td class='a-center'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    CheckBox cblPadres = new CheckBox();
                    cblPadres.ID = "cblPadres" + agentesDet.IdCatAntecedentesFamiliares;
                    cblPadres.CssClass = "flat";
                    PhHistoriaFamiliar.Controls.Add(cblPadres);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</td>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);
                    //cuarta Columna
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<td class='a-center'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    CheckBox cblHermanos = new CheckBox();
                    cblHermanos.ID = "cblHermanos" + agentesDet.IdCatAntecedentesFamiliares;
                    cblHermanos.CssClass = "flat";
                    PhHistoriaFamiliar.Controls.Add(cblHermanos);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</td>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);
                    //quinta Columna
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<td class='a-center'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    CheckBox cblHijos = new CheckBox();
                    cblHijos.ID = "cblHijos" + agentesDet.IdCatAntecedentesFamiliares;
                    cblHijos.CssClass = "flat";
                    PhHistoriaFamiliar.Controls.Add(cblHijos);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</td>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);
                    //sexta Columna
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<td class='a-center'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    TextBox txtOtros = new TextBox();
                    txtOtros.ID = "txtOtros" + agentesDet.IdCatAntecedentesFamiliares;
                    txtOtros.MaxLength = 1000;
                    txtOtros.CssClass = "form-control";
                    txtOtros.Style.Add("Placeholder", "Otros Antecedentes");
                    txtOtros.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
                    txtOtros.TextMode = TextBoxMode.MultiLine;
                    PhHistoriaFamiliar.Controls.Add(txtOtros);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</td>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);
                    //septima Columna
                    LtHtml = new LiteralControl();
                    LtHtml.Text += "<td class='a-center'>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    TextBox txtAgenteDet = new TextBox();
                    txtAgenteDet.ID = "txtComentarios" + agentesDet.IdCatAntecedentesFamiliares;
                    txtAgenteDet.MaxLength = 1000;
                    txtAgenteDet.CssClass = "form-control";
                    txtAgenteDet.TextMode = TextBoxMode.MultiLine;
                    txtAgenteDet.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
                    PhHistoriaFamiliar.Controls.Add(txtAgenteDet);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</td>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);

                    LtHtml = new LiteralControl();
                    LtHtml.Text += "</tr>";
                    PhHistoriaFamiliar.Controls.Add(LtHtml);
                }

                LtHtml = new LiteralControl();
                LtHtml.Text = "</table>";
                PhHistoriaFamiliar.Controls.Add(LtHtml);

            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void LLenarHistorialPersonal(Label lblDiabetes, Label lblCardiovasculares, Label lblRenales, Label lblNeurologicos, Label lblOncologicos, Label lblRespiratorios,
                                          Label lblTraumaticos, Label lblQuirurgicos, Label lblEpilepticos, Label lblLumbalgia, Label lblAlergicos, Label lblOtros, Label lblHipertensos)
        {
            try {
                List<EntCatAntecedentesPersonalesPatologicos> lstCatAgentesDet = new BusCatAntecedentesPersonalesPatologicos().ObtenerListaTablaPersonal();
                lblDiabetes.Text = lstCatAgentesDet[0].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblCardiovasculares.Text = lstCatAgentesDet[1].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblRenales.Text = lstCatAgentesDet[2].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblNeurologicos.Text = lstCatAgentesDet[3].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblOncologicos.Text = lstCatAgentesDet[4].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblRespiratorios.Text = lstCatAgentesDet[5].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblHipertensos.Text = lstCatAgentesDet[6].DescCatAntecedentesPersonalesPatologicos.ToString();

                List<EntCatAntecedentesPersonalesPatologicos> lstCatAgentesDet7 = new BusCatAntecedentesPersonalesPatologicos().ObtenerListaTablaPersonalMayor7();

                lblTraumaticos.Text = lstCatAgentesDet7[0].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblQuirurgicos.Text = lstCatAgentesDet7[1].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblEpilepticos.Text = lstCatAgentesDet7[2].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblLumbalgia.Text = lstCatAgentesDet7[3].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblAlergicos.Text = lstCatAgentesDet7[4].DescCatAntecedentesPersonalesPatologicos.ToString();
                lblOtros.Text = lstCatAgentesDet7[5].DescCatAntecedentesPersonalesPatologicos.ToString();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void llenarlistaantecedentes()
        {
            try {
                #region Antecedentes Patologicos
                //List<EntAntecedentesPersonalesPatologicos> lstAntPersonales = new List<EntAntecedentesPersonalesPatologicos>();

                //List<EntCatAntecedentesPersonalesPatologicos> lstCatAgentesDet = new BusCatAntecedentesPersonalesPatologicos().ObtenerListaTablaPersonal();
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                //antecedentes personales
                List<EntAntecedentesPersonalesPatologicos> lstAntPersonales = new List<EntAntecedentesPersonalesPatologicos>();
                List<EntCatAntecedentesPersonalesPatologicos> lstCatAgentesDet = new BusCatAntecedentesPersonalesPatologicos().ObtenerListaTablaPersonal(); //obtengo lista de antecedentes personales derecho

                EntAntecedentesPersonalesPatologicos entAntePersonales = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet[0].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbDiabetes.Checked);
                entAntePersonales.Comentarios = txtDiabetesCometarios.Text;
                lstAntPersonales.Add(entAntePersonales);

                EntAntecedentesPersonalesPatologicos entAntePersonales1 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales1.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales1.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales1.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet[1].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales1.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbCardiovascular.Checked);
                entAntePersonales1.Comentarios = txtCardiovascularComentarios.Text;
                lstAntPersonales.Add(entAntePersonales1);

                EntAntecedentesPersonalesPatologicos entAntePersonales2 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales2.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales2.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales2.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet[2].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales2.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbRenales.Checked);
                entAntePersonales2.Comentarios = txtRenalesComentario.Text;
                lstAntPersonales.Add(entAntePersonales2);

                EntAntecedentesPersonalesPatologicos entAntePersonales3 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales3.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales3.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales3.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet[3].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales3.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbNeurologicos.Checked);
                entAntePersonales3.Comentarios = txtNeurologicasComentarios.Text;
                lstAntPersonales.Add(entAntePersonales3);

                EntAntecedentesPersonalesPatologicos entAntePersonales4 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales4.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales4.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales4.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet[4].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales4.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbOncologicos.Checked);
                entAntePersonales4.Comentarios = txtOncologicosCometarios.Text;
                lstAntPersonales.Add(entAntePersonales4);

                EntAntecedentesPersonalesPatologicos entAntePersonales5 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales5.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales5.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales5.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet[5].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales5.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbRespiratorios.Checked);
                entAntePersonales5.Comentarios = txtRespiratoriosComtearios.Text;
                lstAntPersonales.Add(entAntePersonales5);

                EntAntecedentesPersonalesPatologicos entAntePersonales6 = new EntAntecedentesPersonalesPatologicos();
                //Hipertenso
                entAntePersonales6.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales6.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales6.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet[6].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales6.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(chbHipertensos.Checked);
                entAntePersonales6.Comentarios = txtHipertensos.Text;
                lstAntPersonales.Add(entAntePersonales6);

                List<EntCatAntecedentesPersonalesPatologicos> lstCatAgentesDet7 = new BusCatAntecedentesPersonalesPatologicos().ObtenerListaTablaPersonalMayor7();//obtengo lista de antecedentes personales izquierdo
                EntAntecedentesPersonalesPatologicos entAntePersonales7 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales7.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales7.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales7.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet7[0].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales7.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cblTraumaticos.Checked);
                entAntePersonales7.Comentarios = txtTraumaticosComentarios.Text;
                lstAntPersonales.Add(entAntePersonales7);

                EntAntecedentesPersonalesPatologicos entAntePersonales8 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales8.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales8.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales8.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet7[1].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales8.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbQuirurgicos.Checked);
                entAntePersonales8.Comentarios = txtQuirurgicosComentarios.Text;
                lstAntPersonales.Add(entAntePersonales8);

                EntAntecedentesPersonalesPatologicos entAntePersonales9 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales9.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales9.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales9.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet7[2].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales9.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbEpilepticos.Checked);
                entAntePersonales9.Comentarios = txtEpilepticosComentarios.Text;
                lstAntPersonales.Add(entAntePersonales9);

                EntAntecedentesPersonalesPatologicos entAntePersonales11 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales11.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales11.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales11.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet7[3].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales11.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbLumbalgia.Checked);
                entAntePersonales11.Comentarios = txtLumbalgiaComentaios.Text;
                lstAntPersonales.Add(entAntePersonales11);

                EntAntecedentesPersonalesPatologicos entAntePersonales12 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales12.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales12.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales12.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet7[4].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales12.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbAlergicos.Checked);
                entAntePersonales12.Comentarios = txtAlergicosComentarios.Text;
                lstAntPersonales.Add(entAntePersonales12);

                EntAntecedentesPersonalesPatologicos entAntePersonales13 = new EntAntecedentesPersonalesPatologicos();
                entAntePersonales13.IdEmpleado = Empleado.IdEmpleado;
                entAntePersonales13.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                entAntePersonales13.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = lstCatAgentesDet7[5].IdCatAntecedentesPersonalesPatologicos;
                entAntePersonales13.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(cbOtros.Checked);
                entAntePersonales13.Comentarios = txtOtrosComentarios.Text;
                lstAntPersonales.Add(entAntePersonales13);

                Session["DatosPatologicos"] = lstAntPersonales;
                #endregion
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
            pnlMensaje.Visible = false;
        }
        protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        {
            if ((Acciones)Enum.Parse(typeof(Acciones), Accion) == Acciones.Alta)
            {
            }
            pnlMensaje.Visible = false;
        }
        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
            try {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Modificaciones:

                        break;
                }
                pnlMensaje.Visible = false;
                Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.ModificacionRegistro);
                MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                Alertas.Message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {             
                #region HistoriaFamilirar
                List<EntAntecedentesFamiliares> lstAntFam = new List<EntAntecedentesFamiliares>();
                List<EntCatAntecedentesFamiliares> lstCatAntFam = new BusAntecedentesFamiliares().ListaAntecedentesFamiliares();
                foreach (EntCatAntecedentesFamiliares entCatAntFam in lstCatAntFam)
                {
                    EntAntecedentesFamiliares entAntFam = new EntAntecedentesFamiliares();
                    CheckBox cblAbuelos = (CheckBox)PhHistoriaFamiliar.FindControl("cblAbuelos" + entCatAntFam.IdCatAntecedentesFamiliares.ToString());
                    CheckBox cblPadres = (CheckBox)PhHistoriaFamiliar.FindControl("cblPadres" + entCatAntFam.IdCatAntecedentesFamiliares.ToString());
                    CheckBox cblHermanos = (CheckBox)PhHistoriaFamiliar.FindControl("cblHermanos" + entCatAntFam.IdCatAntecedentesFamiliares.ToString());
                    CheckBox cblHijos = (CheckBox)PhHistoriaFamiliar.FindControl("cblHijos" + entCatAntFam.IdCatAntecedentesFamiliares.ToString());
                    TextBox txtOtros = (TextBox)PhHistoriaFamiliar.FindControl("txtOtros" + entCatAntFam.IdCatAntecedentesFamiliares.ToString());
                    TextBox txtComentarios = (TextBox)PhHistoriaFamiliar.FindControl("txtComentarios" + entCatAntFam.IdCatAntecedentesFamiliares.ToString());

                    entAntFam.CatAntecedentesFamiliares = new EntCatAntecedentesFamiliares();
                    entAntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares = Convert.ToInt32(cblAbuelos.ID.ToString().Replace("cblAbuelos", ""));
                    entAntFam.Abuelos = Convert.ToBoolean(cblAbuelos.Checked);
                    entAntFam.Padres = Convert.ToBoolean(cblPadres.Checked);
                    entAntFam.Hermanos = Convert.ToBoolean(cblHermanos.Checked);
                    entAntFam.Hijos = Convert.ToBoolean(cblHijos.Checked);
                    entAntFam.Otros = txtOtros.Text;
                    entAntFam.Comentarios = txtComentarios.Text;
                    EntEmpleado entEmpleadoFam = (EntEmpleado)Session["ListaColaborador"];
                    entAntFam.IdEmpleado = entEmpleadoFam.IdEmpleado;


                    lstAntFam.Add(entAntFam);
                }
                #endregion

                #region Antecedentes Patologicos

                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                List<EntAntecedentesPersonalesPatologicos> lstAntPersonales = (List<EntAntecedentesPersonalesPatologicos>)Session["DatosPatologicos"];
                #endregion
                EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {

                    case Acciones.Alta:
                        if (lstAntFam != null)
                        {
                            new BusAntecedentesFamiliares().InsertAntecedentes(lstAntFam, Empleado.IdEmpleado);
                            new BusAntecedentesFamiliares().AltaBitacorAntecedentes(EntMedico.Empleado.IdEmpleado, Empleado.IdEmpleado);
                        }

                        if (lstAntPersonales != null)
                        {
                            int LineasAfectadasInsert = new BusCatAntecedentesPersonalesPatologicos().InsertarAntecedentesPersonales(lstAntPersonales, Empleado.IdEmpleado);
                            if (LineasAfectadasInsert != 0)
                            {


                                Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                                MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                                Alertas.Message, TipoMensaje.MensajeExcepcion, ImgNotificacion);

                            }
                        }


                        LimpiaControles(PnlAlta);
                        break;

                    case Acciones.Modificaciones:

                        new BusAntecedentesFamiliares().udpateAntecedentesFamiliaresAntecedentes(lstAntFam, Empleado.IdEmpleado);
                        int LineasAfectadasUpdate = new BusCatAntecedentesPersonalesPatologicos().UpdateAntecedentesPatologicosMenor6(lstAntPersonales, Empleado.IdEmpleado);
                        //int LineasAfectadasUpdate = new BusExploracionFisica().UpdatePlicometria(Plicometria, entEmpleadoUpdate.IdEmpleado, FechaGv);
                        if (LineasAfectadasUpdate != 0)
                        {
                            Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionModificar);
                            MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                            Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
                        }
                        LimpiaControles(PnlAlta);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje, message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void LimpiaControles(Control controlAccion)
        {
            try {
                switch (controlAccion.GetType().Name)
                {
                    case "TextBox":
                        ((TextBox)controlAccion).Text = string.Empty;
                        break;
                    case "CheckBox":
                        ((CheckBox)controlAccion).Checked = false;
                        break;
                }
                if (controlAccion.HasControls())
                {
                    foreach (Control control in controlAccion.Controls)
                    {
                        LimpiaControles(control);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void BtnCancelar_Click(object sender, EventArgs e)
        {

        }
        public void MostrarPaneles(bool Alta, bool Botones, bool Consulta, bool DatosConsulta)
        {
            PnlAlta.Visible = Alta;
            PnlBotones.Visible = Botones;
            PnlConsulta.Visible = Consulta;
            //PnlDatosConsulta.Visible = DatosConsulta;
        }
        private void OcultarPanel()
        {
            pnlMensaje.Visible = false;
        }
        protected void validateAssociateInformation()
        {
            try {
                if (Session["ListaColaborador"] != null)
                {
                    EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];

                    if (Empleado.IdEmpleado == 0)
                    {
                        throw new ApplicationException("Colaborador no existe");
                    }
                    else
                    {
                        switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                        {
                            case Acciones.Alta:

                                LimpiaControles(PnlAlta);
                                //EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                                LlenarAntecedentes(Empleado.IdEmpleado);

                                MostrarPaneles(true, true, false, false);
                                break;
                            case Acciones.Consulta:
                                EntEmpleado EmpleadoC = (EntEmpleado)Session["ListaColaborador"];
                                //LlenarAntecedentes(EmpleadoC.IdEmpleado);
                                LLenarConsultaGrid(EmpleadoC.IdEmpleado);
                                MostrarPaneles(false, false, true, false);
                                BloquearCampos(PnlAlta);
                                break;
                            case Acciones.Modificaciones:
                                EntEmpleado EmpleadoM = (EntEmpleado)Session["ListaColaborador"];
                                LLenarConsultaGrid(EmpleadoM.IdEmpleado);
                                //LlenarAntecedentes(EmpleadoM.IdEmpleado);
                                MostrarPaneles(false, false, true, false);
                                break;
                        }

                        //EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                        //  MostrarPaneles(true, true, false, false);
                        //LlenarAntecedentes(Empleado.IdEmpleado);
                        CargarEmpleado();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void BloquearCampos(Control controlAccion)
        {
            try {
                switch (controlAccion.GetType().Name)
                {
                    case "TextBox":
                        ((TextBox)controlAccion).Enabled = false;
                        break;
                    case "CheckBox":
                        ((CheckBox)controlAccion).Enabled = false;
                        break;
                }
                if (controlAccion.HasControls())
                {
                    foreach (Control control in controlAccion.Controls)
                    {
                        BloquearCampos(control);
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarAntecedentes(int IdEmpleado)
        {
            try {
                List<EntAntecedentesFamiliares> lstFam = new BusAntecedentesFamiliares().lstAntecedentes(IdEmpleado);
                if (lstFam.Count > 0)
                {
                    //PhHistoriaFamiliar.Controls.Clear();
                    //GenerarTablaHistoriaFamiliar();
                    foreach (EntAntecedentesFamiliares entCatAntFam in lstFam)
                    {
                        EntAntecedentesFamiliares entAntFam = new EntAntecedentesFamiliares();
                        CheckBox cblAbuelos = (CheckBox)PhHistoriaFamiliar.FindControl("cblAbuelos" + entCatAntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares.ToString());
                        CheckBox cblPadres = (CheckBox)PhHistoriaFamiliar.FindControl("cblPadres" + entCatAntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares.ToString());
                        CheckBox cblHermanos = (CheckBox)PhHistoriaFamiliar.FindControl("cblHermanos" + entCatAntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares.ToString());
                        CheckBox cblHijos = (CheckBox)PhHistoriaFamiliar.FindControl("cblHijos" + entCatAntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares.ToString());
                        TextBox txtOtros = (TextBox)PhHistoriaFamiliar.FindControl("txtOtros" + entCatAntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares.ToString());
                        TextBox txtComentarios = (TextBox)PhHistoriaFamiliar.FindControl("txtComentarios" + entCatAntFam.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares.ToString());

                        cblAbuelos.Checked = entCatAntFam.Abuelos;
                        cblPadres.Checked = entCatAntFam.Padres;
                        cblHermanos.Checked = entCatAntFam.Hermanos;
                        cblHijos.Checked = entCatAntFam.Hijos;
                        txtOtros.Text = entCatAntFam.Otros.ToString();
                        txtComentarios.Text = entCatAntFam.Comentarios.ToString();
                    }

                }
                if (lstFam.Count == 0)
                {
                    PhHistoriaFamiliar.Controls.Clear();
                    //  LimpiaControles(PnlAlta);
                    GenerarTablaHistoriaFamiliar();

                }

                #region antecedentesPersonales
                List<EntAntecedentesPersonalesPatologicos> lstAntece = new BusCatAntecedentesPersonalesPatologicos().lstAntecednetesPa(IdEmpleado);
                if (lstAntece.Count > 0)
                {
                    cbDiabetes.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[0].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[0].PadecioAntecedentesPersonalesPatologicos));
                    txtDiabetesCometarios.Text = lstAntece[0].Comentarios.ToString();

                    cbCardiovascular.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[1].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[1].PadecioAntecedentesPersonalesPatologicos));
                    txtCardiovascularComentarios.Text = lstAntece[1].Comentarios.ToString();

                    cbRenales.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[2].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[2].PadecioAntecedentesPersonalesPatologicos));
                    txtRenalesComentario.Text = lstAntece[2].Comentarios.ToString();

                    cbNeurologicos.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[3].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[3].PadecioAntecedentesPersonalesPatologicos));
                    txtNeurologicasComentarios.Text = lstAntece[3].Comentarios.ToString();

                    cbOncologicos.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[4].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[4].PadecioAntecedentesPersonalesPatologicos));
                    txtOncologicosCometarios.Text = lstAntece[4].Comentarios.ToString();

                    cbRespiratorios.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[5].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[5].PadecioAntecedentesPersonalesPatologicos));
                    txtRespiratoriosComtearios.Text = lstAntece[5].Comentarios.ToString();

                    chbHipertensos.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[6].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[6].PadecioAntecedentesPersonalesPatologicos));
                    txtHipertensos.Text = lstAntece[6].Comentarios.ToString();

                    cblTraumaticos.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[7].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[7].PadecioAntecedentesPersonalesPatologicos));
                    txtTraumaticosComentarios.Text = lstAntece[7].Comentarios.ToString();

                    cbQuirurgicos.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[8].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[8].PadecioAntecedentesPersonalesPatologicos));
                    txtQuirurgicosComentarios.Text = lstAntece[8].Comentarios.ToString();

                    cbEpilepticos.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[9].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[9].PadecioAntecedentesPersonalesPatologicos));
                    txtEpilepticosComentarios.Text = lstAntece[9].Comentarios.ToString();

                    cbLumbalgia.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[10].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[10].PadecioAntecedentesPersonalesPatologicos));
                    txtLumbalgiaComentaios.Text = lstAntece[10].Comentarios.ToString();

                    cbAlergicos.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[11].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[11].PadecioAntecedentesPersonalesPatologicos));
                    txtAlergicosComentarios.Text = lstAntece[11].Comentarios.ToString();

                    cbOtros.Checked = Convert.ToBoolean(string.IsNullOrEmpty(lstAntece[12].PadecioAntecedentesPersonalesPatologicos.ToString()) ? false : Convert.ToBoolean(lstAntece[12].PadecioAntecedentesPersonalesPatologicos));
                    txtOtrosComentarios.Text = lstAntece[12].Comentarios.ToString();
                }
                // else
                //{
                //    MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                //        "El Colaborador no cuenta con Antecedentes", TipoMensaje.MensajeExcepcion, ImgNotificacion);
                //}

                #endregion
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void LLenarConsultaGrid(int IdEmpleado)
        {
            try {
                CargarEmpleado();
                List<EntBitacoraAntecedentes> lstBitacora = new BusAntecedentesFamiliares().BitacoraAntecdentes(IdEmpleado);
                if (lstBitacora.Count > 0)
                {
                    ImagenesAccionesGrid(GvAntecedentes, Accion);
                    GvAntecedentes.DataSource = lstBitacora;
                    GvAntecedentes.DataBind();
                }
                else
                {
                    MostrarMensaje(pnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        "El Colaborador no cuenta con antecedentes ", TipoMensaje.MensajeExcepcion, ImgNotificacion);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void GvAntecedentes_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            try {
                int idKey = int.Parse(GvAntecedentes.DataKeys[e.NewSelectedIndex].Value.ToString());

                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Consulta:
                        LlenarAntecedentes(Empleado.IdEmpleado);
                        MostrarPaneles(true, false, false, false);
                        break;
                    case Acciones.Modificaciones:

                        LlenarAntecedentes(Empleado.IdEmpleado);
                        MostrarPaneles(true, true, false, false);
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        protected void GvAntecedentes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try {
                EntEmpleado entEmpleadoCosulta = (EntEmpleado)Session["ListaColaborador"];
                GvAntecedentes.PageIndex = e.NewPageIndex;
                LLenarConsultaGrid(entEmpleadoCosulta.IdEmpleado);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}