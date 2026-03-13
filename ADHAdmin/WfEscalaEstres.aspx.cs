using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfEscalaEstres : LlenaControles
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
                    ValidacionSwitch();
                    ConsultaImage.Visible = false;
                    if (!IsPostBack)
                    {

                        switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                        {
                            case Acciones.Alta:
                                MostrarPaneles(true, false);
                                CargarEmpleado();
                                MostrarBotones(true, true);
                                TituloModulo("ALTA");
                                break;
                            case Acciones.Consulta:
                                LlenarGridEncuestas();
                                CargarEmpleado();
                                MostrarPaneles(false, true);
                                MostrarBotones(false, false);
                                TituloModulo("CONSULTA");
                                break;
                            case Acciones.Modificaciones:
                                LlenarGridEncuestas();
                                CargarEmpleado();
                                MostrarPaneles(false, true);
                                MostrarBotones(false, false);
                                TituloModulo("MODIFICACIÓN");
                                break;
                        }
                    }
                }
                else
                {
                    MostrarBotones(false, false);
                    switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                    {
                        case Acciones.Alta:
                            TituloModulo("ALTA");
                            break;
                        case Acciones.Consulta:
                            TituloModulo("CONSULTA");
                            break;
                        case Acciones.Modificaciones:
                            TituloModulo("MODIFICACIÓN");
                            break;
                    }
                    //Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.CargarColaborador);
                    //MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                    //Alertas.Message, TipoMensaje.MensajeColaborador, ImgNotificacion);
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ValidacionSwitch()
        {
            try {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        MostrarPaneles(true, true);
                        MostrarBotones(true, true);
                        CargarEmpleado();
                        CargarPreguntasEscalaDeEstres();
                        TituloModulo("ALTA");
                        break;
                    case Acciones.Consulta:
                        LlenarGridEncuestas();
                        CargarEmpleado();
                        MostrarPaneles(false, true);
                        MostrarBotones(false, false);
                        TituloModulo("CONSULTA");
                        break;
                    case Acciones.Modificaciones:
                        LlenarGridEncuestas();
                        //CargarPreguntasEscalaDeEstres();
                        CargarEmpleado();
                        MostrarPaneles(false, true);
                        MostrarBotones(false, false);
                        TituloModulo("MODIFICACIÓN");
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnCancelarMensaje_Click(object sender, EventArgs e)
        {
            PnlMensaje.Visible = false;
        }

        protected void BtnAceptarMensaje_Click(object sender, EventArgs e)
        {
            try {
                PnlMensaje.Visible = false;
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        if (lblTextoMensaje.Text == "Ya existe un registro el día de hoy")
                        {
                            PhPreguntas.Controls.Clear();
                            CargarPreguntasEscalaDeEstres();
                        }
                        break;
                    case Acciones.Modificaciones:
                        MostrarBotones(false, false);
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                CargarPreguntasEscalaDeEstresModificacion();
                #region Obtener campos
                DropDownList DdlPregunta1 = (DropDownList)PhPreguntas.FindControl("1");
                DropDownList DdlPregunta2 = (DropDownList)PhPreguntas.FindControl("2");
                DropDownList DdlPregunta3 = (DropDownList)PhPreguntas.FindControl("3");
                DropDownList DdlPregunta4 = (DropDownList)PhPreguntas.FindControl("4");
                DropDownList DdlPregunta5 = (DropDownList)PhPreguntas.FindControl("5");
                DropDownList DdlPregunta6 = (DropDownList)PhPreguntas.FindControl("6");
                DropDownList DdlPregunta7 = (DropDownList)PhPreguntas.FindControl("7");
                DropDownList DdlPregunta8 = (DropDownList)PhPreguntas.FindControl("8");
                DropDownList DdlPregunta9 = (DropDownList)PhPreguntas.FindControl("9");
                DropDownList DdlPregunta10 = (DropDownList)PhPreguntas.FindControl("10");
                #endregion
                ValidarCampos(DdlPregunta1, DdlPregunta2, DdlPregunta3, DdlPregunta4, DdlPregunta5,
                    DdlPregunta6, DdlPregunta7, DdlPregunta8, DdlPregunta9, DdlPregunta10);
                #region Obtener valores
                string Pregunta1 = DdlPregunta1.SelectedValue.Split('-')[1];
                string Pregunta2 = DdlPregunta2.SelectedValue.Split('-')[1];
                string Pregunta3 = DdlPregunta3.SelectedValue.Split('-')[1];
                string Pregunta4 = DdlPregunta4.SelectedValue.Split('-')[1];
                string Pregunta5 = DdlPregunta5.SelectedValue.Split('-')[1];
                string Pregunta6 = DdlPregunta6.SelectedValue.Split('-')[1];
                string Pregunta7 = DdlPregunta7.SelectedValue.Split('-')[1];
                string Pregunta8 = DdlPregunta8.SelectedValue.Split('-')[1];
                string Pregunta9 = DdlPregunta9.SelectedValue.Split('-')[1];
                string Pregunta10 = DdlPregunta10.SelectedValue.Split('-')[1];
                #endregion

                EntEncuestaEscalaDeEstres Encuesta = ObtenerEntidadEscalaEstres();
                new BusEscalaDeEstres().ActualizarEncuestaEscalaEstres(Encuesta);

                List<EntRespuestasEscalaDeEstres> LstRespuestas = ObtenerEntidadEscalaEstresDetalle(Pregunta1, Pregunta2,
                            Pregunta3, Pregunta4, Pregunta5, Pregunta6, Pregunta7, Pregunta8, Pregunta9, Pregunta10, Encuesta.IdEscalaEstres);
                new BusEscalaDeEstres().ActualizarEncuestaEscalaDeEstresDetalle(LstRespuestas);
                Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.ModificacionRegistro);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                Session["IdEncuestaBusqueda"] = null;
                LlenarGridEncuestas();
                LimpiarHiddenField();
                MostrarPaneles(false, true);
                MostrarBotones(false, false);
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        PhPreguntas.Controls.Clear();
                        CargarPreguntasEscalaDeEstres();
                        MostrarPaneles(true, false);
                        MostrarBotones(true, true);
                        LimpiarHiddenField();
                        break;
                    case Acciones.Modificaciones:
                        PhPreguntas.Controls.Clear();
                        LlenarGridEncuestas();
                        MostrarPaneles(false, true);
                        MostrarBotones(false, false);
                        LimpiarHiddenField();
                        break;
                }
                LimpiarHiddenField();
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    #region Alta
                    case Acciones.Alta:
                        EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                        #region Obtener campos
                        DropDownList DdlPregunta1 = (DropDownList)PhPreguntas.FindControl("1");
                        DropDownList DdlPregunta2 = (DropDownList)PhPreguntas.FindControl("2");
                        DropDownList DdlPregunta3 = (DropDownList)PhPreguntas.FindControl("3");
                        DropDownList DdlPregunta4 = (DropDownList)PhPreguntas.FindControl("4");
                        DropDownList DdlPregunta5 = (DropDownList)PhPreguntas.FindControl("5");
                        DropDownList DdlPregunta6 = (DropDownList)PhPreguntas.FindControl("6");
                        DropDownList DdlPregunta7 = (DropDownList)PhPreguntas.FindControl("7");
                        DropDownList DdlPregunta8 = (DropDownList)PhPreguntas.FindControl("8");
                        DropDownList DdlPregunta9 = (DropDownList)PhPreguntas.FindControl("9");
                        DropDownList DdlPregunta10 = (DropDownList)PhPreguntas.FindControl("10");
                        #endregion
                        ValidarCampos(DdlPregunta1, DdlPregunta2, DdlPregunta3, DdlPregunta4, DdlPregunta5,
                            DdlPregunta6, DdlPregunta7, DdlPregunta8, DdlPregunta9, DdlPregunta10);
                        #region Obtener valores
                        string Pregunta1 = DdlPregunta1.SelectedValue.Split('-')[1];
                        string Pregunta2 = DdlPregunta2.SelectedValue.Split('-')[1];
                        string Pregunta3 = DdlPregunta3.SelectedValue.Split('-')[1];
                        string Pregunta4 = DdlPregunta4.SelectedValue.Split('-')[1];
                        string Pregunta5 = DdlPregunta5.SelectedValue.Split('-')[1];
                        string Pregunta6 = DdlPregunta6.SelectedValue.Split('-')[1];
                        string Pregunta7 = DdlPregunta7.SelectedValue.Split('-')[1];
                        string Pregunta8 = DdlPregunta8.SelectedValue.Split('-')[1];
                        string Pregunta9 = DdlPregunta9.SelectedValue.Split('-')[1];
                        string Pregunta10 = DdlPregunta10.SelectedValue.Split('-')[1];
                        #endregion
                        new BusEscalaDeEstres().VerificarFechaRegistro(Empleado.IdEmpleado);
                        EntEncuestaEscalaDeEstres Encuesta = ObtenerEntidadEscalaEstres();
                        int IdEncuestaEstres = new BusEscalaDeEstres().InsertarEncuestaEscalaEstres(Encuesta);

                        List<EntRespuestasEscalaDeEstres> LstRespuestas = ObtenerEntidadEscalaEstresDetalle(Pregunta1, Pregunta2,
                            Pregunta3, Pregunta4, Pregunta5, Pregunta6, Pregunta7, Pregunta8, Pregunta9, Pregunta10, IdEncuestaEstres);
                        new BusEscalaDeEstres().InsertarEncuestaEscalaEstresDetalle(LstRespuestas);
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                        PhPreguntas.Controls.Clear();
                        CargarPreguntasEscalaDeEstres();
                        LimpiarHiddenField();
                        break;
                    #endregion
                    case Acciones.Modificaciones:
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionModificar);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
                        CargarPreguntasEscalaDeEstresModificacion();
                        MostrarPaneles(true, false);
                        MostrarBotones(true, true);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
            }
        }

        protected void GvEncuesta_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GvEncuesta.PageIndex = e.NewPageIndex;
                LlenarGridEncuestas();
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        protected void GvEncuesta_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            try
            {
                HiddenField HfIdEncuesta = (HiddenField)GvEncuesta.Rows[e.NewSelectedIndex].FindControl("hfIdEscalaEstres");
                int IdEncuestaBusqueda = Convert.ToInt32(HfIdEncuesta.Value);
                Session["IdEncuestaBusqueda"] = IdEncuestaBusqueda;
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Baja:
                        break;
                    case Acciones.Consulta:
                        //Response.Redirect("WfEscalaEstresPdf.aspx?IdEncuesta=" + IdEncuestaBusqueda,false);
                        string _open = "window.open('WfEscalaEstresPdf.aspx?IdEncuesta=" + IdEncuestaBusqueda + "', '_blank');";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), _open, true);
                        break;
                    case Acciones.Modificaciones:
                        PhPreguntas.Controls.Clear();
                        CargarPreguntasEscalaDeEstresModificacion(IdEncuestaBusqueda);
                        CargarInfoPreguntas(IdEncuestaBusqueda);
                        MostrarPaneles(true, false);
                        MostrarBotones(true, true);
                        break;
                }
            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message, TipoMensaje.MensajeExcepcion, ImgNotificacion);
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void MostrarBotones(bool Guardar, bool Cancelar)
        {
            BtnGuardar.Visible = Guardar;
            BtnCancelar.Visible = Cancelar;
        }

        public void MostrarPaneles(bool Alta, bool Busqueda)
        {
            PnlAlta.Visible = Alta;
            PnlBusqueda.Visible = Busqueda;
        }

        public void CargarPreguntasEscalaDeEstres()
        {
            try {
                List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new BusEscalaDeEstres().ObtenerPreguntasEscalaDeEstres();
                List<EntCatRespuestasEscalaDeEstres> LstRespuestasTipoUno = new BusEscalaDeEstres().ObtenerRespuestasEscalaDeEstres(1);
                List<EntCatRespuestasEscalaDeEstres> LstRespuestasTipoDos = new BusEscalaDeEstres().ObtenerRespuestasEscalaDeEstres(2);

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";

                LtHtml.Text += "<div class='col-md-11 c-ext estres'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";
                LtHtml.Text += "<span>Las preguntas en esta escala hacen referencia a sus sentimientos y pensamientos durante el último mes. Para cada una de las siguientes preguntas, elije una de las siguientes alternativas.</span>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Preguntas
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estres'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";
                LtHtml.Text += "<span>Durante el último mes...</span>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Columna 1
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                LtHtml.Text += "<div class='estres-contaner'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEscalaDeEstres Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta <= 5)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estres-contaner-item'>";
                        LtHtml.Text += "<span>" + Pregunta.DescCatPregunta + "</span>";
                        LtHtml.Text += "<div class='col-md-6 no-padding'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        DropDownList DdlRespuesta = new DropDownList();
                        DdlRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        DdlRespuesta.CssClass = "campos_importantes";
                        DdlRespuesta.Attributes.Add("onchange", "CalcularResultado(this)");
                        DdlRespuesta.Items.Add(new ListItem("Seleccione", string.Empty));

                        if (Pregunta.IdCatPregunta == 4 || Pregunta.IdCatPregunta == 5)
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoDos)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        else
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoUno)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        
                        PhPreguntas.Controls.Add(DdlRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                #region Columna 2
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                LtHtml.Text += "<div class='estres-contaner'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEscalaDeEstres Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta > 5)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estres-contaner-item'>";
                        LtHtml.Text += "<span>" + Pregunta.DescCatPregunta + "</span>";
                        LtHtml.Text += "<div class='col-md-6 no-padding'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        DropDownList DdlRespuesta = new DropDownList();
                        DdlRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        DdlRespuesta.CssClass = "campos_importantes";
                        DdlRespuesta.Attributes.Add("onchange", "CalcularResultado(this)");
                        DdlRespuesta.Items.Add(new ListItem("Seleccione", string.Empty));

                        if (Pregunta.IdCatPregunta == 7 || Pregunta.IdCatPregunta == 8)
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoDos)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        else
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoUno)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        
                        PhPreguntas.Controls.Add(DdlRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                #region Resultados
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estilo-resultado'>";
                LtHtml.Text += "<div>";
                LtHtml.Text += "<span>Resultado</span>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<h2>";
                PhPreguntas.Controls.Add(LtHtml);

                Label lblResultado = new Label();
                lblResultado.ID = "lblResultado";
                lblResultado.Text = "0";
                PhPreguntas.Controls.Add(lblResultado);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</h2>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='bajo' id='DivResultado' runat='server'>Bajo Estrés</div>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 col-xs-12'>";
                LtHtml.Text += "<div class='campos-obligatorios'>";
                LtHtml.Text += "<br />";
                LtHtml.Text += "<div></div>";
                LtHtml.Text += "* Campos obligatorios</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CargarPreguntasEscalaDeEstresModificacion(int IdEncuesta)
        {
            try {
                List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new BusEscalaDeEstres().ObtenerPreguntasEscalaDeEstres();
                List<EntCatRespuestasEscalaDeEstres> LstRespuestasTipoUno = new BusEscalaDeEstres().ObtenerRespuestasEscalaDeEstres(1);
                List<EntCatRespuestasEscalaDeEstres> LstRespuestasTipoDos = new BusEscalaDeEstres().ObtenerRespuestasEscalaDeEstres(2);

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";

                LtHtml.Text += "<div class='col-md-11 c-ext estres'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";
                LtHtml.Text += "<span>Las preguntas en esta escala hacen referencia a sus sentimientos y pensamientos durante el último mes. Para cada una de las siguientes preguntas, elije una de las siguientes alternativas.</span>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Preguntas
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estres'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";
                LtHtml.Text += "<span>Durante el último mes...</span>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Columna 1
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                LtHtml.Text += "<div class='estres-contaner'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEscalaDeEstres Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta <= 5)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estres-contaner-item'>";
                        LtHtml.Text += "<span>" + Pregunta.DescCatPregunta + "</span>";
                        LtHtml.Text += "<div class='col-md-6 no-padding'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        DropDownList DdlRespuesta = new DropDownList();
                        DdlRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        DdlRespuesta.CssClass = "campos_importantes";
                        DdlRespuesta.Attributes.Add("onchange", "CalcularResultado(this)");
                        DdlRespuesta.Items.Add(new ListItem("Seleccione", string.Empty));

                        if (Pregunta.IdCatPregunta == 4 || Pregunta.IdCatPregunta == 5)
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoDos)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        else
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoUno)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        
                        PhPreguntas.Controls.Add(DdlRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                #region Columna 2
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                LtHtml.Text += "<div class='estres-contaner'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEscalaDeEstres Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta > 5)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estres-contaner-item'>";
                        LtHtml.Text += "<span>" + Pregunta.DescCatPregunta + "</span>";
                        LtHtml.Text += "<div class='col-md-6 no-padding'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        DropDownList DdlRespuesta = new DropDownList();
                        DdlRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        DdlRespuesta.CssClass = "campos_importantes";
                        DdlRespuesta.Attributes.Add("onchange", "CalcularResultado(this)");
                        DdlRespuesta.Items.Add(new ListItem("Seleccione", string.Empty));

                        if (Pregunta.IdCatPregunta == 7 || Pregunta.IdCatPregunta == 8)
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoDos)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        else
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoUno)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        
                        PhPreguntas.Controls.Add(DdlRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                #region Resultados
                EntEncuestaEscalaDeEstres Encuesta = new BusEscalaDeEstres().ObtenerEncuestaPorIdEncuesta(IdEncuesta);
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-12 c-ext estilo-resultado'>";
                LtHtml.Text += "<div>";
                LtHtml.Text += "<span>Resultado</span>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<h2>";
                PhPreguntas.Controls.Add(LtHtml);

                Label lblResultado = new Label();
                lblResultado.ID = "lblResultado";
                lblResultado.Text = Encuesta.Puntuacion.ToString();
                PhPreguntas.Controls.Add(lblResultado);
                hfTotal.Value = Encuesta.Puntuacion.ToString();

                LtHtml = new LiteralControl();
                LtHtml.Text += "</h2>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                if (Encuesta.Puntuacion >= 0 && Encuesta.Puntuacion <= 13)
                {
                    LtHtml.Text += "<div class='bajo' id='DivResultado' runat='server'>Bajo estrés</div>";
                }
                if (Encuesta.Puntuacion >= 14 && Encuesta.Puntuacion <= 26)
                {
                    LtHtml.Text += "<div class='intermedio' id='DivResultado' runat='server'>Moderado estrés</div>";
                }
                if (Encuesta.Puntuacion >= 27 && Encuesta.Puntuacion <= 40)
                {
                    LtHtml.Text += "<div class='alta' id='DivResultado' runat='server'>Alto estrés</div>";
                }

                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-12 col-xs-12'>";
                LtHtml.Text += "<div class='campos-obligatorios'>";
                LtHtml.Text += "<br />";
                LtHtml.Text += "<div></div>";
                LtHtml.Text += "* Campos obligatorios</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ValidarCampos(DropDownList DdlPregunta1, DropDownList DdlPregunta2, DropDownList DdlPregunta3, DropDownList DdlPregunta4,
            DropDownList DdlPregunta5, DropDownList DdlPregunta6, DropDownList DdlPregunta7, DropDownList DdlPregunta8, DropDownList DdlPregunta9,
            DropDownList DdlPregunta10)
        {
            try {
                if (string.IsNullOrEmpty(DdlPregunta1.SelectedValue))
                    throw new ApplicationException("La pregunta 1 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta2.SelectedValue))
                    throw new ApplicationException("La pregunta 2 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta3.SelectedValue))
                    throw new ApplicationException("La pregunta 3 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta4.SelectedValue))
                    throw new ApplicationException("La pregunta 4 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta5.SelectedValue))
                    throw new ApplicationException("La pregunta 5 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta6.SelectedValue))
                    throw new ApplicationException("La pregunta 6 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta7.SelectedValue)) 
                    throw new ApplicationException("La pregunta 7 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta8.SelectedValue))
                    throw new ApplicationException("La pregunta 8 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta9.SelectedValue))
                    throw new ApplicationException("La pregunta 9 es obligatoria.");

                if (string.IsNullOrEmpty(DdlPregunta10.SelectedValue))
                    throw new ApplicationException("La pregunta 10 es obligatoria.");
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntEncuestaEscalaDeEstres ObtenerEntidadEscalaEstres()
        {
            try {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                Label lblResultado = (Label)PhPreguntas.FindControl("lblResultado");
                int Resultado = Convert.ToInt32(hfTotal.Value);
                int IdEncuesta = (Session["IdEncuestaBusqueda"] == null ? 0 : Convert.ToInt32(Session["IdEncuestaBusqueda"]));
                EntEncuestaEscalaDeEstres EncuestaEscalaEstres = new EntEncuestaEscalaDeEstres();
                EncuestaEscalaEstres.Empleado = new EntEmpleado();
                EncuestaEscalaEstres.Empleado.IdEmpleado = Empleado.IdEmpleado;
                EncuestaEscalaEstres.Puntuacion = Resultado;
                EncuestaEscalaEstres.IdEscalaEstres = IdEncuesta;
                EncuestaEscalaEstres.Medico = new EntEmpleado();
                EncuestaEscalaEstres.Medico.IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
                return EncuestaEscalaEstres;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntRespuestasEscalaDeEstres> ObtenerEntidadEscalaEstresDetalle(string Pregunta1, string Pregunta2,
            string Pregunta3, string Pregunta4, string Pregunta5, string Pregunta6, string Pregunta7, string Pregunta8,
            string Pregunta9, string Pregunta10, int IdEscalaEstres)
        {
            try {
                List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new BusEscalaDeEstres().ObtenerPreguntasEscalaDeEstres();
                List<EntRespuestasEscalaDeEstres> LstRespuestas = new List<EntRespuestasEscalaDeEstres>();
                foreach (EntCatPreguntasEscalaDeEstres Pregunta in LstPreguntas)
                {
                    EntRespuestasEscalaDeEstres Respuesta = new EntRespuestasEscalaDeEstres();
                    switch (Pregunta.IdCatPregunta)
                    {
                        case 1:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta1);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 2:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta2);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 3:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta3);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 4:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta4);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 5:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta5);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 6:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta6);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 7:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta7);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 8:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta8);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 9:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta9);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                        case 10:
                            Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                            Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(Pregunta10);
                            Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                            Respuesta.EscalaEstres.IdEscalaEstres = IdEscalaEstres;
                            LstRespuestas.Add(Respuesta);
                            break;
                    }

                }
                return LstRespuestas;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void LlenarGridEncuestas()
        {
            try {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                List<EntEncuestaEscalaDeEstres> LstEncuestas = new BusEscalaDeEstres().ObtenerEncuestasEscalaDeEstresPorIdEmpleado(Empleado.IdEmpleado);

                if (LstEncuestas.Count > 0)
                {
                    GvEncuesta.Visible = true;
                    ImagenesAccionesGrid(GvEncuesta, Accion);
                    GvEncuesta.DataSource = LstEncuestas;
                    GvEncuesta.DataBind();
                }
                else
                {
                    MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        "El colaborador no cuenta con información.", TipoMensaje.MensajeExcepcion, ImgNotificacion);
                    GvEncuesta.Visible = false;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CargarInfoPreguntas(int IdEncuesta)
        {
            try {
                List<EntRespuestasEscalaDeEstres> LstEncuestaDetalle = new BusEscalaDeEstres().ObtenerEncuestaDetallePorIdEncuesta(IdEncuesta);
                foreach (EntRespuestasEscalaDeEstres Respuesta in LstEncuestaDetalle)
                {
                    DropDownList DdlRespuesta = (DropDownList)PhPreguntas.FindControl(Respuesta.Pregunta.IdCatPregunta.ToString());
                    DdlRespuesta.SelectedValue = Respuesta.Pregunta.IdCatPregunta + "-" + Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;

                    switch (Respuesta.Pregunta.IdCatPregunta)
                    {
                        case 1:
                            hfPregunta1.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 2:
                            hfPregunta2.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 3:
                            hfPregunta3.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 4:
                            hfPregunta4.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 5:
                            hfPregunta5.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 6:
                            hfPregunta6.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 7:
                            hfPregunta7.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 8:
                            hfPregunta8.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 9:
                            hfPregunta9.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
                            break;
                        case 10:
                            hfPregunta10.Value = Respuesta.Respuesta.ValorRespuesta.ToString();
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

        public void LimpiarHiddenField()
        {
            hfPregunta1.Value = "0";
            hfPregunta2.Value = "0";
            hfPregunta3.Value = "0";
            hfPregunta4.Value = "0";
            hfPregunta5.Value = "0";
            hfPregunta6.Value = "0";
            hfPregunta7.Value = "0";
            hfPregunta8.Value = "0";
            hfPregunta9.Value = "0";
            hfPregunta10.Value = "0";
            hfTotal.Value = "0";
        }

        public void CargarPreguntasEscalaDeEstresModificacion()
        {
            try {
                List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new BusEscalaDeEstres().ObtenerPreguntasEscalaDeEstres();
                List<EntCatRespuestasEscalaDeEstres> LstRespuestasTipoUno = new BusEscalaDeEstres().ObtenerRespuestasEscalaDeEstres(1);
                List<EntCatRespuestasEscalaDeEstres> LstRespuestasTipoDos = new BusEscalaDeEstres().ObtenerRespuestasEscalaDeEstres(2);

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";

                LtHtml.Text += "<div class='col-md-11 c-ext estres'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";
                LtHtml.Text += "<span>Las preguntas en esta escala hacen referencia a sus sentimientos y pensamientos durante el último mes. Para cada una de las siguientes preguntas, elije una de las siguientes alternativas.</span>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Preguntas
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estres'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-12'>";
                LtHtml.Text += "<span>Durante el último mes...</span>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Columna 1
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                LtHtml.Text += "<div class='estres-contaner'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEscalaDeEstres Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta <= 5)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estres-contaner-item'>";
                        LtHtml.Text += "<span>" + Pregunta.DescCatPregunta + "</span>";
                        LtHtml.Text += "<div class='col-md-6 no-padding'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        DropDownList DdlRespuesta = new DropDownList();
                        DdlRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        DdlRespuesta.CssClass = "campos_importantes";
                        DdlRespuesta.Attributes.Add("onchange", "CalcularResultado(this)");
                        DdlRespuesta.Items.Add(new ListItem("Seleccione", string.Empty));

                        if (Pregunta.IdCatPregunta == 4 || Pregunta.IdCatPregunta == 5)
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoDos)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        else
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoUno)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }

                        switch (Pregunta.IdCatPregunta)
                        {
                            case 1:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta1.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta1.Value;
                                break;
                            case 2:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta2.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta2.Value;
                                break;
                            case 3:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta3.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta3.Value;
                                break;
                            case 4:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta4.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta4.Value;
                                break;
                            case 5:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta5.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta5.Value;
                                break;
                        }

                        PhPreguntas.Controls.Add(DdlRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                #region Columna 2
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                LtHtml.Text += "<div class='estres-contaner'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEscalaDeEstres Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta > 5)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estres-contaner-item'>";
                        LtHtml.Text += "<span>" + Pregunta.DescCatPregunta + "</span>";
                        LtHtml.Text += "<div class='col-md-6 no-padding'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        DropDownList DdlRespuesta = new DropDownList();
                        DdlRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        DdlRespuesta.CssClass = "campos_importantes";
                        DdlRespuesta.Attributes.Add("onchange", "CalcularResultado(this)");
                        DdlRespuesta.Items.Add(new ListItem("Seleccione", string.Empty));

                        if (Pregunta.IdCatPregunta == 7 || Pregunta.IdCatPregunta == 8)
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoDos)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }
                        else
                        {
                            foreach (EntCatRespuestasEscalaDeEstres Respuesta in LstRespuestasTipoUno)
                            {
                                DdlRespuesta.Items.Add(new ListItem(Respuesta.DescCatRespuesta, Pregunta.IdCatPregunta + "-" + Respuesta.IdCatRespuesta.ToString() + "-" + Respuesta.ValorRespuesta));
                            }
                        }                        

                        switch (Pregunta.IdCatPregunta)
                        {
                            case 6:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta6.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta6.Value;
                                break;
                            case 7:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta7.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta7.Value;
                                break;
                            case 8:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta8.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta8.Value;
                                break;
                            case 9:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta9.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta9.Value;
                                break;
                            case 10:
                                DdlRespuesta.SelectedValue = Pregunta.IdCatPregunta + "-" + ObtenerIdRespuestaPorValor(Convert.ToInt32(hfPregunta10.Value), Pregunta.IdCatPregunta) + "-" + hfPregunta10.Value;
                                break;
                        }

                        PhPreguntas.Controls.Add(DdlRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                #region Resultados
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-12 c-ext estilo-resultado'>";
                LtHtml.Text += "<div>";
                LtHtml.Text += "<span>Resultado</span>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<h2>";
                PhPreguntas.Controls.Add(LtHtml);

                Label lblResultado = new Label();
                lblResultado.ID = "lblResultado";
                lblResultado.Text = hfTotal.Value;
                PhPreguntas.Controls.Add(lblResultado);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</h2>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                if (Convert.ToInt32(hfTotal.Value) >= 0 && Convert.ToInt32(hfTotal.Value) <= 13)
                {
                    LtHtml.Text += "<div class='bajo' id='DivResultado' runat='server'>Bajo estrés</div>";
                }
                if (Convert.ToInt32(hfTotal.Value) >= 14 && Convert.ToInt32(hfTotal.Value) <= 26)
                {
                    LtHtml.Text += "<div class='intermedio' id='DivResultado' runat='server'>Moderado estrés</div>";
                }
                if (Convert.ToInt32(hfTotal.Value) >= 27 && Convert.ToInt32(hfTotal.Value) <= 40)
                {
                    LtHtml.Text += "<div class='alta' id='DivResultado' runat='server'>Alto estrés</div>";
                }

                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-12 col-xs-12'>";
                LtHtml.Text += "<div class='campos-obligatorios'>";
                LtHtml.Text += "<br />";
                LtHtml.Text += "<div></div>";
                LtHtml.Text += "* Campos obligatorios</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerIdRespuestaPorValor(int ValorRespuesta, int IdPregunta)
        {
            try {
                switch (ValorRespuesta)
                {
                    case 0:
                        if (IdPregunta == 4 || IdPregunta == 5 || IdPregunta == 7 || IdPregunta == 8)
                        {
                            return 10;
                        }
                        else
                        {
                            return 1;
                        }
                    case 1:
                        if (IdPregunta == 4 || IdPregunta == 5 || IdPregunta == 7 || IdPregunta == 8)
                        {
                            return 9;
                        }
                        else
                        {
                            return 2;
                        }  
                    case 2:
                        if (IdPregunta == 4 || IdPregunta == 5 || IdPregunta == 7 || IdPregunta == 8)
                        {
                            return 8;
                        }
                        else
                        {
                            return 3;
                        }
                    case 3:
                        if (IdPregunta == 4 || IdPregunta == 5 || IdPregunta == 7 || IdPregunta == 8)
                        {
                            return 7;
                        }
                        else
                        {
                            return 4;
                        }
                            
                    case 4:
                        if (IdPregunta == 4 || IdPregunta == 5 || IdPregunta == 7 || IdPregunta == 8)
                        {
                            return 6;
                        }
                        else
                        {
                            return 5;
                        }
                    default:
                        return 0;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}