using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using com.inssoftmx.Utils;

namespace ADHAdmin
{
    public partial class WfEstiloVida : LlenaControles
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private string message;
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidacionesIniciales();

            try
            {
                WfBusquedaSocio1.generarImagen();
                ObtenerSesionesModulo();
                ObtenerTituloModulo();
                //CargarPreguntasEstiloDeVida();

                if (Session["ListaColaborador"] != null)
                {
                    ValidacionSwitch();
                    ConsultaImage.Visible = false;
                    if (!IsPostBack)
                    {

                        switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                        {
                            case Acciones.Alta:
                                MostrarPaneles(true, true, false, false, true);
                                CargarEmpleado();
                                TituloModulo("ALTA");
                                break;
                            case Acciones.Consulta:
                                LlenarGridEncuestas();
                                CargarEmpleado();
                                MostrarPaneles(false, false, false, true, false);
                                MostrarBotones(false, false);
                                TituloModulo("CONSULTA");
                                break;
                            case Acciones.Modificaciones:
                                LlenarGridEncuestas();
                                CargarEmpleado();
                                MostrarPaneles(false, false, false, true, true);
                                MostrarBotones(false, false);
                                TituloModulo("MODIFICACIÓN");
                                break;
                        }
                    }
                }
                else
                {
                    MostrarBotones(false, false);
                    CargarPreguntasEstiloDeVida();
                    PhPreguntas.Visible = false;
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
                        PhPreguntas.Visible = true;
                        CargarPreguntasEstiloDeVida();
                        MostrarPaneles(true, true, false, false, true);
                        MostrarBotones(true, true);
                        CargarEmpleado();
                        TituloModulo("ALTA");
                        break;
                    case Acciones.Consulta:
                        LlenarGridEncuestas();
                        CargarEmpleado();
                        MostrarPaneles(false, false, false, true, false);
                        MostrarBotones(false, false);
                        TituloModulo("CONSULTA");
                        break;
                    case Acciones.Modificaciones:
                        PhPreguntas.Visible = true;
                        CargarPreguntasEstiloDeVida();
                        LlenarGridEncuestas();
                        CargarEmpleado();
                        MostrarPaneles(false, false, false, true, true);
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

        public void MostrarBotones(bool Guardar, bool Cancelar)
        {
            BtnGuardar.Visible = Guardar;
            BtnCancelar.Visible = Cancelar;
        }

        public void MostrarPaneles(bool Alta, bool AltaCuestionario, bool AltaResultados, bool Busqueda, bool Botones)
        {
            PnlAlta.Visible = Alta;
            DivAltaCuestionario.Visible = AltaCuestionario;
            DivAltaResultados.Visible = AltaResultados;
            PnlBusqueda.Visible = Busqueda;
            PnlBotones.Visible = Botones;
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
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                        if (lblTextoMensaje.Text == Alertas.Message)
                        {
                            GenerarResultados();
                            MostrarPaneles(true, false, true, false, true);
                            MostrarBotones(false, true);
                            BtnCancelar.Text = "Salir";
                        }
                        if (lblTextoMensaje.Text == "Ya existe un registro el día de hoy")
                        {
                            PhPreguntas.Controls.Clear();
                            CargarPreguntasEstiloDeVida();
                        }
                        break;
                    case Acciones.Modificaciones:
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.ModificacionRegistro);
                        if (lblTextoMensaje.Text == Alertas.Message)
                        {
                            GenerarResultados();
                            Session["IdEncuestaBusqueda"] = null;
                            MostrarPaneles(true, false, true, false, true);
                            MostrarBotones(false, true);
                            BtnCancelar.Text = "Salir";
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

        protected void BtnConfirmarMensaje_Click(object sender, EventArgs e)
        {
            try
            {
                #region Obtener campos
                TextBox txtEstatura = (TextBox)PhPreguntas.FindControl("1");
                TextBox txtPeso = (TextBox)PhPreguntas.FindControl("2");
                TextBox txtIMC = (TextBox)PhPreguntas.FindControl("3");
                RadioButtonList RdbLstFuma = (RadioButtonList)PhPreguntas.FindControl("4");
                TextBox txtEjercicioModerado = (TextBox)PhPreguntas.FindControl("5-7");
                TextBox txtEjercicioVigoroso = (TextBox)PhPreguntas.FindControl("5-8");
                CheckBox ChkEjercicio = (CheckBox)PhPreguntas.FindControl("NoRealiza");
                DropDownList DdlTazasVerdura = (DropDownList)PhPreguntas.FindControl("6");
                DropDownList DdlTazasFruta = (DropDownList)PhPreguntas.FindControl("7");
                DropDownList DdlPescado = (DropDownList)PhPreguntas.FindControl("8");
                DropDownList DdlCereales = (DropDownList)PhPreguntas.FindControl("9");
                DropDownList DdlBebidasAzucar = (DropDownList)PhPreguntas.FindControl("10");
                CheckBoxList ChkLstSodio = (CheckBoxList)PhPreguntas.FindControl("11");
                TextBox txtColesterol = (TextBox)PhPreguntas.FindControl("12");
                CheckBox ChkColesterol = (CheckBox)PhPreguntas.FindControl("12-Desconocido");
                TextBox txtGlucosa = (TextBox)PhPreguntas.FindControl("13");
                CheckBox ChkGlucosa = (CheckBox)PhPreguntas.FindControl("13-Desconocido");
                TextBox txtTASistolica = (TextBox)PhPreguntas.FindControl("14");
                TextBox txtTADiastolica = (TextBox)PhPreguntas.FindControl("15");
                CheckBox ChkTensionArterial = (CheckBox)PhPreguntas.FindControl("TADesconocido");
                #endregion
                ValidarCampos(txtEstatura, txtPeso, txtIMC, RdbLstFuma, txtEjercicioModerado, txtEjercicioVigoroso, ChkEjercicio,
                            DdlTazasVerdura, DdlTazasFruta, DdlPescado, DdlCereales, DdlBebidasAzucar, ChkLstSodio, txtColesterol, ChkColesterol,
                            txtGlucosa, ChkGlucosa, txtTASistolica, txtTADiastolica, ChkTensionArterial);
                #region ObtenerValores
                string Estatura = txtEstatura.Text;
                string Peso = txtPeso.Text;
                string IMC = txtIMC.Text;
                string Fuma = RdbLstFuma.SelectedItem.Value.Split('-')[0];
                string EjercicioModerado = txtEjercicioModerado.Text;
                string EjercicioVigoroso = txtEjercicioVigoroso.Text;
                string TazasVerdura = DdlTazasVerdura.SelectedItem.Value.Split('-')[0];
                string TazasFruta = DdlTazasFruta.SelectedItem.Value.Split('-')[0];
                string Pescado = DdlPescado.SelectedItem.Value.Split('-')[0];
                string Cereales = DdlCereales.SelectedItem.Value.Split('-')[0];
                string BebidasAzucar = DdlBebidasAzucar.SelectedItem.Value.Split('-')[0];
                string Sodio = (ValidarItemsSodio(ChkLstSodio) ? ChkLstSodio.SelectedItem.Value.Split('-')[0] : string.Empty);
                string PreguntasSodio = hfSodio.Value.TrimEnd(',');
                string Colesterol = txtColesterol.Text;
                string Glucosa = txtGlucosa.Text;
                string TASistolica = txtTASistolica.Text;
                string TADiastolica = txtTADiastolica.Text;
                #endregion

                EntEncuestaEstiloDeVida EncuestaEstiloDeVida = GenerarEntidadEstiloDeVida();
                new BusEstiloDeVida().ActualizarEncuestaEstiloDeVida(EncuestaEstiloDeVida);

                List<EntRespuestasEstiloDeVida> LstRespuestas = GenerarEntidadEstiloDeVidaDetalle(Estatura, Peso, IMC, Fuma, EjercicioModerado, EjercicioVigoroso,
                    TazasVerdura, TazasFruta, Pescado, Cereales, BebidasAzucar, Sodio, PreguntasSodio, Colesterol,
                    Glucosa, TASistolica, TADiastolica, EncuestaEstiloDeVida.IdEstiloDeVida);
                new BusEstiloDeVida().ActualizarEncuestaEstiloDeVidaDetalle(LstRespuestas, EncuestaEstiloDeVida.Empleado.IdEmpleado);
                Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.ModificacionRegistro);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                //Session["IdEncuestaBusqueda"] = null;
                LlenarGridEncuestas();
                LimpiarHiddenField();
                MostrarPaneles(true, false, true, false,true);
                MostrarBotones(false, false);

            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message.Replace("Validacion: ", ""), TipoMensaje.MensajeExcepcion, ImgNotificacion);
                if (message.IndexOf("Validacion: ") < 0)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                }
            }
          }

        public void CargarPreguntasEstiloDeVida()
        {
            try {
                List<EntCatPreguntasEstiloDeVida> LstPreguntas = new BusEstiloDeVida().ObtenerPreguntasEstiloDeVida();

                CargarPesoTallaIMC(LstPreguntas);
                CargarCuestionario(LstPreguntas);
                CargarCampoResultados();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CargarPreguntasModificacion()
        {
            try {
                int IdEncuesta = Convert.ToInt32(Session["IdEncuestaBusqueda"]);
                List<EntCatPreguntasEstiloDeVida> LstPreguntas = new BusEstiloDeVida().ObtenerPreguntasEstiloDeVida();
                List<EntRespuestasEstiloDeVida> LstRespuestas = new BusEstiloDeVida().ObtenerRespuestasEncuestaEstiloDeVidaPorId(IdEncuesta);
                EntEncuestaEstiloDeVida Encuesta = new BusEstiloDeVida().ObtenerEncuestaEstiloDeVidaPorId(IdEncuesta);
                #region Peso, talla, imc
                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estilo-vida'>";
                LtHtml.Text += "<div class='row'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEstiloDeVida Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta == 1 || Pregunta.IdCatPregunta == 2 || Pregunta.IdCatPregunta == 3)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='col-md-3'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        Label lblPregunta = new Label();
                        lblPregunta.Text = Pregunta.DescCatPregunta;
                        PhPreguntas.Controls.Add(lblPregunta);

                        TextBox txtRespuesta = new TextBox();
                        txtRespuesta.ID = Pregunta.IdCatPregunta.ToString();

                        if (Pregunta.IdCatPregunta != 3)
                        {
                            txtRespuesta.CssClass = "campos_importantes";
                        }

                        txtRespuesta.MaxLength = 10;
                        switch (Pregunta.IdCatPregunta)
                        {
                            case 1:
                                txtRespuesta.Attributes.Add("onBlur", "CalculaEstiloVida()");
                                txtRespuesta.Attributes.Add("placeholder", "Metros");
                                txtRespuesta.Attributes.Add("data-mask", "0.00");
                                break;
                            case 2:
                                txtRespuesta.Attributes.Add("onBlur", "CalculaEstiloVida()");
                                txtRespuesta.Attributes.Add("placeholder", "Kilogramos");
                                break;
                            case 3:
                                txtRespuesta.Enabled = false;
                                txtRespuesta.Attributes.Add("placeholder", "0.00");
                                break;
                        }

                        PhPreguntas.Controls.Add(txtRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);

                    }
                }

                foreach (EntRespuestasEstiloDeVida Respuesta in LstRespuestas)
                {
                    if (Respuesta.Pregunta.IdCatPregunta == 3)
                    {
                        if (Convert.ToDecimal(Respuesta.DescRespuesta) >= 30)
                        {
                            LtHtml = new LiteralControl();
                            LtHtml.Text += "<div class='col-md-3'>";
                            LtHtml.Text += "<div class='normal' id='DivResultado' runat='server'>Obesidad</div>";
                            LtHtml.Text += "</div>";
                            PhPreguntas.Controls.Add(LtHtml);

                        }
                        if (Convert.ToDecimal(Respuesta.DescRespuesta) >= 25 && Convert.ToDecimal(Respuesta.DescRespuesta) < 30)
                        {
                            LtHtml = new LiteralControl();
                            LtHtml.Text += "<div class='col-md-3'>";
                            LtHtml.Text += "<div class='normal' id='DivResultado' runat='server'>Sobrepeso</div>";
                            LtHtml.Text += "</div>";
                            PhPreguntas.Controls.Add(LtHtml);
                        }
                        if (Convert.ToDecimal(Respuesta.DescRespuesta) > Convert.ToDecimal(15.5) && Convert.ToDecimal(Respuesta.DescRespuesta) < 25)
                        {
                            LtHtml = new LiteralControl();
                            LtHtml.Text += "<div class='col-md-3'>";
                            LtHtml.Text += "<div class='normal' id='DivResultado' runat='server'>Peso normal</div>";
                            LtHtml.Text += "</div>";
                            PhPreguntas.Controls.Add(LtHtml);
                        }
                        if (Convert.ToDecimal(Respuesta.DescRespuesta) <= Convert.ToDecimal(15.5))
                        {
                            LtHtml = new LiteralControl();
                            LtHtml.Text += "<div class='col-md-3'>";
                            LtHtml.Text += "<div class='normal' id='DivResultado' runat='server'>Peso bajo</div>";
                            LtHtml.Text += "</div>";
                            PhPreguntas.Controls.Add(LtHtml);
                        }
                    }
                }



                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion
                CargarCuestionario(LstPreguntas);
                #region Resultados
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estilo-vida'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-5'>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "<div class='col-md-4'>";
                LtHtml.Text += "<span>Calificación Final</span>";
                PhPreguntas.Controls.Add(LtHtml);

                TextBox txtResultados = new TextBox();
                txtResultados.ID = "txtCalificacion";
                txtResultados.CssClass = "campos_importantes";
                txtResultados.Text = "0";
                txtResultados.Enabled = false;
                txtResultados.Attributes.Add("placeholder", "Calificación");
                PhPreguntas.Controls.Add(txtResultados);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";

                if (Encuesta.Calificacion <= 5)
                {
                    LtHtml.Text += "<div class='col-md-4 alta' id='DivResultadoTotal' runat='server'>Riesgo alto</div>";
                }
                if (Encuesta.Calificacion > 5 && Encuesta.Calificacion <= 7)
                {
                    LtHtml.Text += "<div class='col-md-4 intermedio' id='DivResultadoTotal' runat='server'>Riesgo medio</div>";
                }
                if (Encuesta.Calificacion > 7)
                {
                    LtHtml.Text += "<div class='col-md-4 bajo' id='DivResultadoTotal' runat='server'>Riesgo bajo</div>";
                }

                LtHtml.Text += "</div>";
                LtHtml.Text += "</div> ";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CargarPesoTallaIMC(List<EntCatPreguntasEstiloDeVida> LstPreguntas)
        {
            try {
                EntPreLlenado entPrellenado = new EntPreLlenado();
                EntExploracionFisicaA ExploracionFisica = new EntExploracionFisicaA();
                if(Session["ListaColaborador"] != null)
                {
                    EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                    ExploracionFisica = new BusEstiloDeVida().ObtenerInfoExploracionFisica(Empleado.IdEmpleado);
                    entPrellenado = new BusPonderacionEmpleado().PreLlenadoInformacion(Empleado.IdEmpleado);
                }
                

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estilo-vida'>";
                LtHtml.Text += "<div class='row'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEstiloDeVida Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta == 1 || Pregunta.IdCatPregunta == 2 || Pregunta.IdCatPregunta == 3)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='col-md-3'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        Label lblPregunta = new Label();
                        lblPregunta.Text = Pregunta.DescCatPregunta.Replace("(m)", "").Replace("(kg)", "");
                        PhPreguntas.Controls.Add(lblPregunta);

                        TextBox txtRespuesta = new TextBox();
                        txtRespuesta.ID = Pregunta.IdCatPregunta.ToString();

                        switch (Pregunta.IdCatPregunta)
                        {
                            case 1:
                                txtRespuesta.Attributes.Add("data-mask", "0.00");
                                txtRespuesta.Attributes.Add("onBlur", "CalculaEstiloVida()");
                                txtRespuesta.Attributes.Add("placeholder", "Metros");
                                txtRespuesta.CssClass = "campos_importantes";
                                txtRespuesta.MaxLength = 4;
                                if (Accion == "1")
                                {
                                    //txtRespuesta.Text = ExploracionFisica.Talla.ToString();
                                    txtRespuesta.Text = (entPrellenado.Talla != null) ? entPrellenado.Talla.ToString():"";
                                }
                                break;
                            case 2:
                                txtRespuesta.Attributes.Add("onBlur", "CalculaEstiloVida()");
                                txtRespuesta.Attributes.Add("placeholder", "Kilogramos");
                                txtRespuesta.CssClass = "campos_importantes";
                                txtRespuesta.MaxLength = 6;
                                if (Accion == "1")
                                {
                                    //txtRespuesta.Text = ExploracionFisica.Peso.ToString();
                                    txtRespuesta.Text = (entPrellenado.Peso != null) ? entPrellenado.Peso.ToString() : "";
                                }
                                break;
                            case 3:
                                txtRespuesta.Enabled = false;
                                txtRespuesta.Attributes.Add("placeholder", "0.00");
                                txtRespuesta.MaxLength = 10;
                                if (Accion == "1")
                                {
                                    //txtRespuesta.Text = (ExploracionFisica.IMC == null ? "0" : ExploracionFisica.IMC.ToString());
                                    txtRespuesta.Text = (entPrellenado.IMC != null) ? entPrellenado.IMC.ToString() : "";
                                }
                                break;
                        }

                        PhPreguntas.Controls.Add(txtRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);

                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-3'>";
                LtHtml.Text += "<div class='normal' id='DivResultado' runat='server'>Peso normal</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CargarCuestionario(List<EntCatPreguntasEstiloDeVida> LstPreguntas)
        {
            try {
                EntPreLlenado entPrellenado = new EntPreLlenado();
                if (Session["ListaColaborador"] != null)
                {
                    EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                   
                    entPrellenado = new BusPonderacionEmpleado().PreLlenadoInformacion(Empleado.IdEmpleado);
                }

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estilo-vida'>";
                LtHtml.Text += "<div>";
                LtHtml.Text += "<p>Instrucciones: Conteste cada una de las preguntas, según se solicita.</p>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</br>";
                LtHtml.Text += "<div class='row'>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Preguntas 4, 5, 6, 7
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-4'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEstiloDeVida Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta == 4 || Pregunta.IdCatPregunta == 5 || Pregunta.IdCatPregunta == 6 || Pregunta.IdCatPregunta == 7)
                    {
                        List<EntCatRespuestasEstiloDeVida> LstRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorPregunta(Pregunta.IdCatPregunta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estilo-vida-contaner'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        Label lblPregunta = new Label();
                        lblPregunta.Text = Pregunta.DescCatPregunta;
                        PhPreguntas.Controls.Add(lblPregunta);

                        #region Pregunta 4
                        if (Pregunta.IdCatPregunta == 4)
                        {
                            RadioButtonList RdbItem = new RadioButtonList();
                            RdbItem.ID = Pregunta.IdCatPregunta.ToString();
                            RdbItem.Attributes.Add("OnChange", "CalculaEstiloVida()");
                            foreach (EntCatRespuestasEstiloDeVida Respuestas in LstRespuestas)
                            {
                                RdbItem.Items.Add(new ListItem(Respuestas.DescCatRespuesta, Respuestas.IdCatRespuesta.ToString() + "-" + Respuestas.ValorRespuesta));
                            }
                            PhPreguntas.Controls.Add(RdbItem);
                        }
                        #endregion

                        #region Pregunta 5
                        if (Pregunta.IdCatPregunta == 5)
                        {
                            LtHtml = new LiteralControl();
                            LtHtml.Text += "<div class='estilo-vida-contaner-item'>";
                            PhPreguntas.Controls.Add(LtHtml);

                            CheckBox ChkItemEjercicio = new CheckBox();
                            ChkItemEjercicio.ID = "NoRealiza";
                            ChkItemEjercicio.Text = "No realiza";
                            ChkItemEjercicio.Attributes.Add("onclick", "BloquearCamposEjercicio()");
                            PhPreguntas.Controls.Add(ChkItemEjercicio);

                            LtHtml = new LiteralControl();
                            LtHtml.Text += "</div>";
                            PhPreguntas.Controls.Add(LtHtml);

                            LtHtml = new LiteralControl();
                            LtHtml.Text += "<div class='estilos-container-2'>";
                            PhPreguntas.Controls.Add(LtHtml);

                            foreach (EntCatRespuestasEstiloDeVida Respuestas in LstRespuestas)
                            {
                                LtHtml = new LiteralControl();
                                LtHtml.Text += "<div class='estilo-vida-contaner-item'>";
                                PhPreguntas.Controls.Add(LtHtml);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "<div>";
                                PhPreguntas.Controls.Add(LtHtml);

                                Label lblActividad = new Label();
                                lblActividad.Text = Respuestas.DescCatRespuesta;
                                PhPreguntas.Controls.Add(lblActividad);

                                TextBox txtActividadFisica = new TextBox();
                                txtActividadFisica.ID = Pregunta.IdCatPregunta.ToString() + "-" + Respuestas.IdCatRespuesta.ToString();
                                txtActividadFisica.Attributes.Add("placeholder", "Minutos");
                                txtActividadFisica.Attributes.Add("onBlur", "CalculaEstiloVida()");
                                txtActividadFisica.CssClass = "campos_importantes";
                                txtActividadFisica.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
                                txtActividadFisica.MaxLength = 10;
                                PhPreguntas.Controls.Add(txtActividadFisica);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "</div>";
                                PhPreguntas.Controls.Add(LtHtml);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "<div class='tool'>";
                                LtHtml.Text += "!";
                                if (Respuestas.IdCatRespuesta == 7)
                                {
                                    LtHtml.Text += "<span class='tooltext'>Algunos ejemplos de ejercicio moderado pueden ser caminar enérgicamente, ciclismo a baja velocidad, baile de salón o jardinería ligera.</span>";
                                }
                                else
                                {
                                    LtHtml.Text += "<span class='tooltext'>Algunos ejemplos de ejercicio vigoroso pueden ser correr, natación, baile intenso, saltar la cuerda, ciclismo intenso, jardinería pesada o montañismo.</span>";
                                }
                                LtHtml.Text += "</div>";
                                PhPreguntas.Controls.Add(LtHtml);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "</div>";
                                PhPreguntas.Controls.Add(LtHtml);
                            }
                            LtHtml = new LiteralControl();
                            LtHtml.Text += "</div>";
                            PhPreguntas.Controls.Add(LtHtml);

                        }
                        #endregion

                        #region Pregunta 6 y 7
                        if (Pregunta.IdCatPregunta == 6 || Pregunta.IdCatPregunta == 7)
                        {
                            LtHtml = new LiteralControl();
                            LtHtml.Text += "<div class='col-md-8 no-padding'>";
                            PhPreguntas.Controls.Add(LtHtml);

                            DropDownList DdlItem = new DropDownList();
                            DdlItem.ID = Pregunta.IdCatPregunta.ToString();
                            DdlItem.CssClass = "campos_importantes";
                            DdlItem.Attributes.Add("onchange", "CalculaEstiloVida()");
                            DdlItem.Items.Add(new ListItem("No. de tazas", string.Empty));
                            foreach (EntCatRespuestasEstiloDeVida Respuestas in LstRespuestas)
                            {
                                DdlItem.Items.Add(new ListItem(Respuestas.DescCatRespuesta, Respuestas.IdCatRespuesta.ToString() + "-" + Respuestas.ValorRespuesta));
                            }
                            PhPreguntas.Controls.Add(DdlItem);

                            LtHtml = new LiteralControl();
                            LtHtml.Text += "</div>";
                            PhPreguntas.Controls.Add(LtHtml);
                        }
                        #endregion

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }


                }
                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion
                #region Preguntas 8, 9, 10
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-4'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEstiloDeVida Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta == 8 || Pregunta.IdCatPregunta == 9 || Pregunta.IdCatPregunta == 10)
                    {
                        List<EntCatRespuestasEstiloDeVida> LstRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorPregunta(Pregunta.IdCatPregunta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estilo-vida-contaner'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        switch (Pregunta.IdCatPregunta)
                        {
                            case 8:
                                Label lblPregunta = new Label();
                                lblPregunta.Text = Pregunta.DescCatPregunta;
                                PhPreguntas.Controls.Add(lblPregunta);
                                break;
                            case 9:
                                LtHtml = new LiteralControl();
                                LtHtml.Text += "<span>";
                                LtHtml.Text += Pregunta.DescCatPregunta;
                                PhPreguntas.Controls.Add(LtHtml);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "<div class='tool'>";
                                LtHtml.Text += "!";
                                LtHtml.Text += "<span class='tooltext'>Algunos ejemplos de cereales integrales pueden ser tortilla de maíz, pan de grano, arroz integral, avena, cereal integral para el desayuno o pan integral.</span>";
                                LtHtml.Text += "</div>";
                                PhPreguntas.Controls.Add(LtHtml);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "</span>";
                                PhPreguntas.Controls.Add(LtHtml);
                                break;
                            case 10:
                                LtHtml = new LiteralControl();
                                LtHtml.Text += "<span>";
                                LtHtml.Text += Pregunta.DescCatPregunta;
                                PhPreguntas.Controls.Add(LtHtml);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "<div class='tool'>";
                                LtHtml.Text += "!";
                                LtHtml.Text += "<span class='tooltext'>Algunos ejemplos de bebidas con azúcar pueden ser:  jugos, agua de fruta con azúcar, refresco con azúcar, té o café con azúcar, leche con chocolate o atoles.</span>";
                                LtHtml.Text += "</div>";
                                PhPreguntas.Controls.Add(LtHtml);

                                LtHtml = new LiteralControl();
                                LtHtml.Text += "</span>";
                                PhPreguntas.Controls.Add(LtHtml);
                                break;
                        }

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='col-md-8 no-padding'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        DropDownList DdlItem = new DropDownList();
                        DdlItem.ID = Pregunta.IdCatPregunta.ToString();
                        DdlItem.CssClass = "campos_importantes";
                        DdlItem.Attributes.Add("onchange", "CalculaEstiloVida()");
                        switch (Pregunta.IdCatPregunta)
                        {
                            case 8:
                                DdlItem.Items.Add(new ListItem("No. de veces a la semana", string.Empty));
                                break;
                            case 9:
                                DdlItem.Items.Add(new ListItem("No. de porciones", string.Empty));
                                break;
                            case 10:
                                DdlItem.Items.Add(new ListItem("No. de litros", string.Empty));
                                break;
                        }
                        foreach (EntCatRespuestasEstiloDeVida Respuestas in LstRespuestas)
                        {
                            DdlItem.Items.Add(new ListItem(Respuestas.DescCatRespuesta, Respuestas.IdCatRespuesta.ToString() + "-" + Respuestas.ValorRespuesta));
                        }
                        PhPreguntas.Controls.Add(DdlItem);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }
                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion
                #region Preguntas 11, 12, 13, 14, 15
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-4'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEstiloDeVida Pregunta in LstPreguntas)
                {
                    #region Pregunta 11
                    if (Pregunta.IdCatPregunta == 11)
                    {
                        List<EntCatRespuestasEstiloDeVida> LstRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorPregunta(Pregunta.IdCatPregunta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='estilo-vida-contaner'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        Label lblPregunta = new Label();
                        lblPregunta.Text = Pregunta.DescCatPregunta;
                        PhPreguntas.Controls.Add(lblPregunta);

                        CheckBoxList ChkLstItem = new CheckBoxList();
                        ChkLstItem.ID = Pregunta.IdCatPregunta.ToString();
                        ChkLstItem.Attributes.Add("OnChange", "CalculaEstiloVida()");
                        foreach (EntCatRespuestasEstiloDeVida Respuestas in LstRespuestas)
                        {
                            ChkLstItem.Items.Add(new ListItem(Respuestas.DescCatRespuesta, Respuestas.IdCatRespuesta.ToString() + "-" + Respuestas.ValorRespuesta));
                        }
                        PhPreguntas.Controls.Add(ChkLstItem);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                    #endregion
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='estilo-vida-contaner'>";
                PhPreguntas.Controls.Add(LtHtml);

                Label lblMedidas = new Label();
                lblMedidas.Text = "¿Cuáles son tus niveles de los siguientes indicadores?";
                PhPreguntas.Controls.Add(lblMedidas);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='row'>";
                PhPreguntas.Controls.Add(LtHtml);

                #region Preguntas 12, 13, 14, 15

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='estilo-vida-contaner-3'>";
                PhPreguntas.Controls.Add(LtHtml);

                foreach (EntCatPreguntasEstiloDeVida Pregunta in LstPreguntas)
                {
                    if (Pregunta.IdCatPregunta == 12 || Pregunta.IdCatPregunta == 13)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='col-md-5'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        Label lblPregunta = new Label();
                        lblPregunta.Text = Pregunta.DescCatPregunta;
                        PhPreguntas.Controls.Add(lblPregunta);

                        TextBox txtRespuesta = new TextBox();
                        txtRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        txtRespuesta.Attributes.Add("onBlur", "CalculaEstiloVida()");
                        txtRespuesta.Attributes.Add("placeholder", "(md/dL)");
                        txtRespuesta.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
                        txtRespuesta.CssClass = "campos_importantes";
                        txtRespuesta.MaxLength = 10;
                        txtRespuesta.Text = (Pregunta.IdCatPregunta == 12) ? (entPrellenado.Colesterol != null)? entPrellenado.Colesterol.ToString(): "" : (entPrellenado.Glucosa != null) ? entPrellenado.Glucosa.ToString() : "";
                        PhPreguntas.Controls.Add(txtRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='col-md-5'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        CheckBox ChkItemColGlu = new CheckBox();
                        ChkItemColGlu.ID = Pregunta.IdCatPregunta.ToString() + "-" + "Desconocido";
                        ChkItemColGlu.Text = "No lo conozco";
                        ChkItemColGlu.Attributes.Add("onclick", "BloquearColesterolGlucosa()");
                        PhPreguntas.Controls.Add(ChkItemColGlu);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }

                    if (Pregunta.IdCatPregunta == 14 || Pregunta.IdCatPregunta == 15)
                    {
                        LtHtml = new LiteralControl();
                        LtHtml.Text += "<div class='col-md-5'>";
                        PhPreguntas.Controls.Add(LtHtml);

                        Label lblPregunta = new Label();
                        lblPregunta.Text = Pregunta.DescCatPregunta;
                        PhPreguntas.Controls.Add(lblPregunta);

                        TextBox txtRespuesta = new TextBox();
                        txtRespuesta.ID = Pregunta.IdCatPregunta.ToString();
                        txtRespuesta.Attributes.Add("onBlur", "CalculaEstiloVida()");
                        txtRespuesta.Attributes.Add("onkeydown", "return (event.keyCode!=13);");
                        txtRespuesta.Attributes.Add("placeholder", "(mm/Hg)");
                        txtRespuesta.CssClass = "campos_importantes";
                        txtRespuesta.MaxLength = 10;
                        PhPreguntas.Controls.Add(txtRespuesta);

                        LtHtml = new LiteralControl();
                        LtHtml.Text += "</div>";
                        PhPreguntas.Controls.Add(LtHtml);
                    }
                }

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-10 text-center'>";
                PhPreguntas.Controls.Add(LtHtml);

                CheckBox ChkItem = new CheckBox();
                ChkItem.ID = "TADesconocido";
                ChkItem.Text = "No conozco mi TA";
                ChkItem.Attributes.Add("onclick", "BloquearTensionArterial()");
                PhPreguntas.Controls.Add(ChkItem);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhPreguntas.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CargarCampoResultados()
        {
            try {
                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext estilo-vida'>";
                LtHtml.Text += "<div class='row'>";
                LtHtml.Text += "<div class='col-md-5'>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "<div class='col-md-4'>";
                LtHtml.Text += "<span>Calificación Final</span>";
                PhPreguntas.Controls.Add(LtHtml);

                TextBox txtResultados = new TextBox();
                txtResultados.ID = "txtCalificacion";
                txtResultados.CssClass = "campos_importantes";
                txtResultados.Text = "0";
                txtResultados.Enabled = false;
                txtResultados.Attributes.Add("placeholder", "Calificación");
                PhPreguntas.Controls.Add(txtResultados);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "<div class='col-md-4 bajo' id='DivResultadoTotal' runat='server'>Riesgo bajo</div>";
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div> <div class='col-md-11 col-xs-12'>   <div class='campos-obligatorios'><div></div>* Campos obligatorios</div><br></br> </div>";
                PhPreguntas.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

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

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            try
            {
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Alta:
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "invocarfuncion", "location.reload();", true);
                        PhPreguntas.Controls.Clear();
                        CargarPreguntasEstiloDeVida();
                        MostrarPaneles(true, true, false, false,true);
                        MostrarBotones(true, true);
                        BtnCancelar.Text = "Cancelar";
                        break;
                    case Acciones.Modificaciones:
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "invocarfuncion", "location.reload();", true);
                        PhPreguntas.Controls.Clear();
                        LlenarGridEncuestas();
                        BtnCancelar.Text = "Cancelar";
                        MostrarPaneles(false, false, false, true,true);
                        MostrarBotones(false, false);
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
                        TextBox txtEstatura = (TextBox)PhPreguntas.FindControl("1");
                        TextBox txtPeso = (TextBox)PhPreguntas.FindControl("2");
                        TextBox txtIMC = (TextBox)PhPreguntas.FindControl("3");
                        RadioButtonList RdbLstFuma = (RadioButtonList)PhPreguntas.FindControl("4");
                        TextBox txtEjercicioModerado = (TextBox)PhPreguntas.FindControl("5-7");
                        TextBox txtEjercicioVigoroso = (TextBox)PhPreguntas.FindControl("5-8");
                        CheckBox ChkEjercicio = (CheckBox)PhPreguntas.FindControl("NoRealiza");
                        DropDownList DdlTazasVerdura = (DropDownList)PhPreguntas.FindControl("6");
                        DropDownList DdlTazasFruta = (DropDownList)PhPreguntas.FindControl("7");
                        DropDownList DdlPescado = (DropDownList)PhPreguntas.FindControl("8");
                        DropDownList DdlCereales = (DropDownList)PhPreguntas.FindControl("9");
                        DropDownList DdlBebidasAzucar = (DropDownList)PhPreguntas.FindControl("10");
                        CheckBoxList ChkLstSodio = (CheckBoxList)PhPreguntas.FindControl("11");
                        TextBox txtColesterol = (TextBox)PhPreguntas.FindControl("12");
                        CheckBox ChkColesterol = (CheckBox)PhPreguntas.FindControl("12-Desconocido");
                        TextBox txtGlucosa = (TextBox)PhPreguntas.FindControl("13");
                        CheckBox ChkGlucosa = (CheckBox)PhPreguntas.FindControl("13-Desconocido");
                        TextBox txtTASistolica = (TextBox)PhPreguntas.FindControl("14");
                        TextBox txtTADiastolica = (TextBox)PhPreguntas.FindControl("15");
                        CheckBox ChkTensionArterial = (CheckBox)PhPreguntas.FindControl("TADesconocido");
                        #endregion
                        ValidarCampos(txtEstatura, txtPeso, txtIMC, RdbLstFuma, txtEjercicioModerado, txtEjercicioVigoroso, ChkEjercicio,
                                    DdlTazasVerdura, DdlTazasFruta, DdlPescado, DdlCereales, DdlBebidasAzucar, ChkLstSodio, txtColesterol, ChkColesterol,
                                    txtGlucosa, ChkGlucosa, txtTASistolica, txtTADiastolica, ChkTensionArterial);
                        #region ObtenerValores
                        string Estatura = txtEstatura.Text;
                        string Peso = txtPeso.Text;
                        string IMC = txtIMC.Text;
                        string Fuma = RdbLstFuma.SelectedItem.Value.Split('-')[0];
                        string EjercicioModerado = txtEjercicioModerado.Text;
                        string EjercicioVigoroso = txtEjercicioVigoroso.Text;
                        string TazasVerdura = DdlTazasVerdura.SelectedItem.Value.Split('-')[0];
                        string TazasFruta = DdlTazasFruta.SelectedItem.Value.Split('-')[0];
                        string Pescado = DdlPescado.SelectedItem.Value.Split('-')[0];
                        string Cereales = DdlCereales.SelectedItem.Value.Split('-')[0];
                        string BebidasAzucar = DdlBebidasAzucar.SelectedItem.Value.Split('-')[0];
                        string Sodio = (ValidarItemsSodio(ChkLstSodio) ? ChkLstSodio.SelectedItem.Value.Split('-')[0] : string.Empty);
                        string PreguntasSodio = hfSodio.Value.TrimEnd(',');
                        string Colesterol = txtColesterol.Text;
                        string Glucosa = txtGlucosa.Text;
                        string TASistolica = txtTASistolica.Text;
                        string TADiastolica = txtTADiastolica.Text;
                        #endregion
                        new BusEstiloDeVida().VerificarFechaRegistro(Empleado.IdEmpleado);
                        EntEncuestaEstiloDeVida EncuestaEstiloDeVida = GenerarEntidadEstiloDeVida();
                        int IdEstiloDeVida = new BusEstiloDeVida().InsertarEstiloDeVida(EncuestaEstiloDeVida);
                        Session["IdEncuestaBusqueda"] = IdEstiloDeVida;
                        List<EntRespuestasEstiloDeVida> LstRespuestas = GenerarEntidadEstiloDeVidaDetalle(Estatura, Peso, IMC, Fuma, EjercicioModerado, EjercicioVigoroso,
                            TazasVerdura, TazasFruta, Pescado, Cereales, BebidasAzucar, Sodio, PreguntasSodio, Colesterol,
                            Glucosa, TASistolica, TADiastolica, IdEstiloDeVida);
                        new BusEstiloDeVida().InsertarEstiloDeVidaDetalle(LstRespuestas, Empleado.IdEmpleado);
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.RegistroAgregado);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeAlerta, ImgNotificacion);
                        PhPreguntas.Controls.Clear();
                        CargarPreguntasEstiloDeVida();
                        LimpiarHiddenField();
                        break; 
                    #endregion
                    case Acciones.Modificaciones:
                        //#region Obtener campos
                        //txtEstatura = (TextBox)PhPreguntas.FindControl("1");
                        //txtPeso = (TextBox)PhPreguntas.FindControl("2");
                        //txtIMC = (TextBox)PhPreguntas.FindControl("3");
                        //RdbLstFuma = (RadioButtonList)PhPreguntas.FindControl("4");
                        //txtEjercicioModerado = (TextBox)PhPreguntas.FindControl("5-7");
                        //txtEjercicioVigoroso = (TextBox)PhPreguntas.FindControl("5-8");
                        //ChkEjercicio = (CheckBox)PhPreguntas.FindControl("NoRealiza");
                        //DdlTazasVerdura = (DropDownList)PhPreguntas.FindControl("6");
                        //DdlTazasFruta = (DropDownList)PhPreguntas.FindControl("7");
                        //DdlPescado = (DropDownList)PhPreguntas.FindControl("8");
                        //DdlCereales = (DropDownList)PhPreguntas.FindControl("9");
                        //DdlBebidasAzucar = (DropDownList)PhPreguntas.FindControl("10");
                        //ChkLstSodio = (CheckBoxList)PhPreguntas.FindControl("11");
                        //txtColesterol = (TextBox)PhPreguntas.FindControl("12");
                        //ChkColesterol = (CheckBox)PhPreguntas.FindControl("12-Desconocido");
                        //txtGlucosa = (TextBox)PhPreguntas.FindControl("13");
                        //ChkGlucosa = (CheckBox)PhPreguntas.FindControl("13-Desconocido");
                        //txtTASistolica = (TextBox)PhPreguntas.FindControl("14");
                        //txtTADiastolica = (TextBox)PhPreguntas.FindControl("15");
                        //ChkTensionArterial = (CheckBox)PhPreguntas.FindControl("TADesconocido");
                        //#endregion
                        //ValidarCampos(txtEstatura, txtPeso, txtIMC, RdbLstFuma, txtEjercicioModerado, txtEjercicioVigoroso, ChkEjercicio,
                        //            DdlTazasVerdura, DdlTazasFruta, DdlPescado, DdlCereales, DdlBebidasAzucar, ChkLstSodio, txtColesterol, ChkColesterol,
                        //            txtGlucosa, ChkGlucosa, txtTASistolica, txtTADiastolica, ChkTensionArterial);
                        Alertas = DiccionarioMensajes.getValueMensaje(Mensaje.PreguntaConfirmacionModificar);
                        MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                        Alertas.Message, TipoMensaje.MensajeConfirmacion, ImgNotificacion);
                        MostrarPaneles(true, true, false, false, true);
                        MostrarBotones(true, true);
                        break;
                }

            }
            catch (Exception ex)
            {
                message = UtExcepciones.GetExceptionMessageByType(ex);
                MostrarMensaje(PnlMensaje, lblTextoMensaje, BtnAceptarMensaje, BtnCancelarMensaje, BtnConfirmarMensaje,
                message.Replace("Validacion: ", ""), TipoMensaje.MensajeExcepcion, ImgNotificacion);
                if (message.IndexOf("Validacion: ") < 0)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                }
               
                //throw new ApplicationException(ex.Message);
            }
        }

        public void LimpiarHiddenField()
        {
            hfIMC.Value = "0";
            hfFuma.Value = "0";
            hfEjercicio.Value = "0";
            hfDieta.Value = "0";
            hfMedidas.Value = "0";
            hfSodio.Value = "0";
        }

        public bool ValidarItemsSodio(CheckBoxList ChkLstSodio)
        {
            bool Existe = false;
            foreach (ListItem Lst in ChkLstSodio.Items)
            {
                if (Lst.Selected)
                    Existe = true;
            }
            return Existe;
        }

        public void GenerarResultados()
        {
            try {
                int Idencuesta = Convert.ToInt32(Session["IdEncuestaBusqueda"]);
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                DataTable Resultados = new BusEstiloDeVida().ObtenerResultados(Empleado.IdEmpleado, Idencuesta);
                string Calificacion = Resultados.Rows[0]["Calificacion"].ToString();
                string TipoRiesgoEncuesta = Resultados.Rows[0]["TipoRiesgoEncuesta"].ToString();
                string TipoRiesgoPesoCorporal = Resultados.Rows[0]["TipoRiesgoPesoCorporal"].ToString();
                string TipoRiesgoTabaquismo = Resultados.Rows[0]["TipoRiesgoTabaquismo"].ToString();
                string TipoRiesgoEjercicio = Resultados.Rows[0]["TipoRiesgoEjercicio"].ToString();
                string TipoRiesgoDieta = ObtenerPuntuacionDieta(Convert.ToInt32(Resultados.Rows[0]["TipoRiesgoDieta"])).ToString();
                string TipoRiesgoColesterol = Resultados.Rows[0]["TipoRiesgoColesterol"].ToString();
                string TipoRiesgoGlucosa = Resultados.Rows[0]["TipoRiesgoGlucosa"].ToString();
                string TipoRiesgoTensionArterial = Resultados.Rows[0]["TipoRiesgoTensionArterial"].ToString();

                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-11 c-ext'>";
                LtHtml.Text += "<div class='row vida-resultado'>";
                LtHtml.Text += "<div class='col-md-12 text-center'>";
                LtHtml.Text += "<h4 class='titulo'>Resultado de la encuesta de Estilo de Vida</h4>";

                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                #region Resultado general
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-4 text-center vida-resultado-conteiner'>";
                LtHtml.Text += "<p class='sub'>Del 1 al 10, la calificación de la <b>salud de tu corazón</b> es:</p>";
                switch (TipoRiesgoEncuesta)
                {
                    case "0":
                        LtHtml.Text += "<img src='AppTema/images/alto.png' />";
                        LtHtml.Text += "<h2>" + Calificacion + "</h2>";
                        LtHtml.Text += "<span class='alta'>Riesgo alto</span>";
                        break;
                    case "1":
                        LtHtml.Text += "<img src='AppTema/images/intermedio.png' />";
                        LtHtml.Text += "<h2>" + Calificacion + "</h2>";
                        LtHtml.Text += "<span class='intermedio'>Riesgo medio</span>";
                        break;
                    case "2":
                        LtHtml.Text += "<img src='AppTema/images/baja.png' />";
                        LtHtml.Text += "<h2>" + Calificacion + "</h2>";
                        LtHtml.Text += "<span class='bajo'>Riesgo bajo</span>";
                        break;
                }
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);
                #endregion

                #region Resultados por pregunta
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-4 text-center vida-resultado-conteiner'>";
                LtHtml.Text += "<p class='sub'>Tu nivel de riesgo por cada área de estilo de vida es:</p>";
                PhResultados.Controls.Add(LtHtml);

                #region Primer columna de resultados por pregunta
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='vida-resultado-conteiner-item'>";
                LtHtml.Text += "<span>Dieta</span>";
                LtHtml.Text += ObtenerClaseRiesgo(TipoRiesgoDieta);
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='vida-resultado-conteiner-item'>";
                LtHtml.Text += "<span>Colesterol</span>";
                LtHtml.Text += ObtenerClaseRiesgo(TipoRiesgoColesterol);
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='vida-resultado-conteiner-item'>";
                LtHtml.Text += "<span>Tensión Arterial</span>";
                LtHtml.Text += ObtenerClaseRiesgo(TipoRiesgoTensionArterial);
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='vida-resultado-conteiner-item'>";
                LtHtml.Text += "<span>Glucosa</span>";
                LtHtml.Text += ObtenerClaseRiesgo(TipoRiesgoGlucosa);
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);
                #endregion

                #region Segunda columna de resultados por pregunta
                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-6'>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='vida-resultado-conteiner-item'>";
                LtHtml.Text += "<span>Peso corporal</span>";
                LtHtml.Text += ObtenerClaseRiesgo(TipoRiesgoPesoCorporal);
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='vida-resultado-conteiner-item'>";
                LtHtml.Text += "<span>Tabaquismo</span>";
                LtHtml.Text += ObtenerClaseRiesgo(TipoRiesgoTabaquismo);
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='vida-resultado-conteiner-item'>";
                LtHtml.Text += "<span>Ejercicio</span>";
                LtHtml.Text += ObtenerClaseRiesgo(TipoRiesgoEjercicio);
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "<div class='col-md-12'>";
                LtHtml.Text += "<p>Puedes estar orgulloso de los aspectos de tu estilo de vida que están con riesgo <span style='color: #8ACC45'>bajo</span> y debes enfocarte en mejorar aquellos componentes con riesgo <span style='color: #F9BE48;'>intermedio</span> o <span style='color: #CB2228;'>alto</span>.</p>";
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);
                #endregion

                LtHtml = new LiteralControl();
                LtHtml.Text += "</div>";
                LtHtml.Text += "</div>";
                PhResultados.Controls.Add(LtHtml);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public string ObtenerClaseRiesgo(string ParametroRiesgo)
        {
            try {
                switch (ParametroRiesgo)
                {
                    case "0":
                        return "<span class='alta'>Alto</span>";
                    case "1":
                        return "<span class='intermedio'>Intermedio</span>";
                    case "2":
                        return "<span class='bajo'>Bajo</span>";
                    default:
                        return string.Empty;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ValidarCampos(TextBox txtEstatura, TextBox txtPeso, TextBox txtIMC, RadioButtonList RdbLstFuma, TextBox txtEjercicioModerado, TextBox txtEjercicioVigoroso,
            CheckBox ChkEjercicio, DropDownList DdlTazasVerdura, DropDownList DdlTazasFruta, DropDownList DdlPescado, DropDownList DdlCereales, DropDownList DdlBebidasAzucar,
            CheckBoxList ChkLstSodio, TextBox txtColesterol, CheckBox ChkColesterol, TextBox txtGlucosa, CheckBox ChkGlucosa, TextBox txtTASistolica, TextBox txtTADiastolica,
            CheckBox ChkTensionArterial)
        {
            try {
                if (string.IsNullOrEmpty(txtEstatura.Text))
                {
                    throw new ApplicationException("Validacion: El campo de estatura es obligatorio");
                }

                if (string.IsNullOrEmpty(txtPeso.Text))
                {
                    throw new ApplicationException("Validacion: El campo de peso es obligatorio");
                }

                if (RdbLstFuma.SelectedItem == null)
                {
                    throw new ApplicationException("Validacion: El campo de tabaquismo es obligatorio");
                }


                if (string.IsNullOrEmpty(txtEjercicioVigoroso.Text) || string.IsNullOrEmpty(txtEjercicioModerado.Text))
                {
                    if (!ChkEjercicio.Checked)
                    {
                        throw new ApplicationException("Validacion: Los campos de actividad física son obligatorios");
                    }
                }

                if (string.IsNullOrEmpty(DdlTazasVerdura.SelectedItem.Value))
                {
                    throw new ApplicationException("Validacion: El campo de tazas de verdura al día es obligatorio");
                }

                if (string.IsNullOrEmpty(DdlTazasFruta.SelectedItem.Value))
                {
                    throw new ApplicationException("Validacion: El campo de tazas de fruta al día es obligatorio");
                }

                if (string.IsNullOrEmpty(DdlPescado.SelectedItem.Value))
                {
                    throw new ApplicationException("Validacion: El campo de consumo de pescado a la semana es obligatorio");
                }

                if (string.IsNullOrEmpty(DdlCereales.SelectedItem.Value))
                {
                    throw new ApplicationException("Validacion: El campo de porciones de cereales al día es obligatorio");
                }

                if (string.IsNullOrEmpty(DdlBebidasAzucar.SelectedItem.Value))
                {
                    throw new ApplicationException("Validacion: El campo de bebidas con azúcar a la semana es obligatorio");
                }



                //if (ChkLstSodio.SelectedItem == null)
                //{
                //    throw new ApplicationException("Todos los campos son obligatorios");
                //}

                if (string.IsNullOrEmpty(txtColesterol.Text))
                {
                    if (!ChkColesterol.Checked)
                    {
                        throw new ApplicationException("Validacion: El campo de colesterol es obligatorio");
                    }
                }

                if (string.IsNullOrEmpty(txtGlucosa.Text))
                {
                    if (!ChkGlucosa.Checked)
                    {
                        throw new ApplicationException("Validacion: El campo de glucosa es obligatorio");
                    }
                }

                if (string.IsNullOrEmpty(txtTASistolica.Text) || string.IsNullOrEmpty(txtTADiastolica.Text))
                {
                    if (!ChkTensionArterial.Checked)
                    {
                        throw new ApplicationException("Validacion: Los campos de tensión arterial son obligatorios");
                    }
                }
            }
            catch (Exception ex)
            {
                if ((ex.Message).IndexOf("Validacion: ") < 0)
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntEncuestaEstiloDeVida GenerarEntidadEstiloDeVida()
        {
            try {
                AccesoUsuario = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                TextBox txtCalificacion = (TextBox)PhPreguntas.FindControl("txtCalificacion");
                decimal Calificacion = Convert.ToDecimal(txtCalificacion.Text);
                int TipoRiesgo = ObtenerTipoRiesgo(Calificacion);
                int IdEstiloVida = (Session["IdEncuestaBusqueda"] == null ? 0 : Convert.ToInt32(Session["IdEncuestaBusqueda"]));
                EntEncuestaEstiloDeVida EncuestaEstiloDeVida = new EntEncuestaEstiloDeVida();
                EncuestaEstiloDeVida.Empleado = new EntEmpleado();
                EncuestaEstiloDeVida.Empleado.IdEmpleado = Empleado.IdEmpleado;
                EncuestaEstiloDeVida.IdEstiloDeVida = IdEstiloVida;
                EncuestaEstiloDeVida.TipoRiesgoEstiloDeVida = TipoRiesgo;
                EncuestaEstiloDeVida.Calificacion = Calificacion;
                EncuestaEstiloDeVida.Medico = new EntEmpleado();
                EncuestaEstiloDeVida.Medico.IdEmpleado = AccesoUsuario.Empleado.IdEmpleado;
                return EncuestaEstiloDeVida;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntRespuestasEstiloDeVida> GenerarEntidadEstiloDeVidaDetalle(string Estatura, string Peso, string IMC, string Fuma, string EjercicioModerado,
            string EjercicioVigoroso, string TazasVerdura, string TazasFruta, string Pescado, string Cereales,
            string BebidasAzucar, string Sodio, string PreguntasSodio, string Colesterol, string Glucosa, string TASistolica, string TADiastolica,
            int IdEstiloVida)
        {
            try {
                List<EntRespuestasEstiloDeVida> LstRespuestas = new List<EntRespuestasEstiloDeVida>();
                List<EntCatPreguntasEstiloDeVida> LstPreguntas = new BusEstiloDeVida().ObtenerPreguntasEstiloDeVida();
                foreach (EntCatPreguntasEstiloDeVida Pregunta in LstPreguntas)
                {
                    switch (Pregunta.IdCatPregunta)
                    {
                        #region Estatura
                        case 1:
                            List<EntCatRespuestasEstiloDeVida> LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(1);
                            EntRespuestasEstiloDeVida Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = LstCatRespuestas[0].ValorRespuesta;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = Estatura;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Peso
                        case 2:
                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(2);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = LstCatRespuestas[0].ValorRespuesta;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = Peso;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region IMC
                        case 3:
                            int TipoRiesgoIMC = 0;
                            if (Convert.ToDouble(IMC) >= 30)
                            {
                                TipoRiesgoIMC = 0;
                            }
                            if (Convert.ToDouble(IMC) >= 25 && Convert.ToDouble(IMC) < 30)
                            {
                                TipoRiesgoIMC = 1;
                            }
                            if (Convert.ToDouble(IMC) < 25)
                            {
                                TipoRiesgoIMC = 2;
                            }
                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(3);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoIMC;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = IMC;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Fuma
                        case 4:
                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(Fuma));
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = LstCatRespuestas[0].ValorRespuesta;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = string.Empty;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Minutos de ejercicio
                        case 5:
                            int TipoRiesgoActividadFisica = 0;

                            if (string.IsNullOrEmpty(EjercicioModerado) && string.IsNullOrEmpty(EjercicioVigoroso))
                            {
                                TipoRiesgoActividadFisica = 0;
                            }
                            else
                            {
                                if ((Convert.ToInt32(EjercicioModerado) + Convert.ToInt32(EjercicioVigoroso) == 0))
                                {
                                    TipoRiesgoActividadFisica = 0;
                                }
                                if ((Convert.ToInt32(EjercicioModerado) >= 1 && Convert.ToInt32(EjercicioModerado) <= 149)
                                    || (Convert.ToInt32(EjercicioVigoroso) >= 1 && Convert.ToInt32(EjercicioVigoroso) <= 74))
                                {
                                    TipoRiesgoActividadFisica = 1;
                                }
                                if (Convert.ToInt32(EjercicioModerado) >= 150 || Convert.ToInt32(EjercicioVigoroso) >= 75)
                                {
                                    TipoRiesgoActividadFisica = 2;
                                }
                            }

                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(7);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoActividadFisica;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = EjercicioModerado;
                            LstRespuestas.Add(Respuesta);


                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(8);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoActividadFisica;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = EjercicioVigoroso;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Tazas de verdura
                        case 6:
                            List<EntCatRespuestasEstiloDeVida> LstCatRespuestasTazasVerdura = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(TazasVerdura));
                            List<EntCatRespuestasEstiloDeVida> LstCatRespuestasTazasFruta = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(TazasFruta));
                            int TipoRiesgoTazasFrutaVerdura = 0;

                            if (LstCatRespuestasTazasVerdura[0].ValorRespuesta + LstCatRespuestasTazasFruta[0].ValorRespuesta >= 5)
                            {
                                TipoRiesgoTazasFrutaVerdura = 1;
                            }

                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestasTazasVerdura[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoTazasFrutaVerdura;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = string.Empty;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Tazas de fruta
                        case 7:
                            LstCatRespuestasTazasVerdura = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(TazasVerdura));
                            LstCatRespuestasTazasFruta = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(TazasFruta));
                            TipoRiesgoTazasFrutaVerdura = 0;

                            if (LstCatRespuestasTazasVerdura[0].ValorRespuesta + LstCatRespuestasTazasFruta[0].ValorRespuesta >= 5)
                            {
                                TipoRiesgoTazasFrutaVerdura = 1;
                            }

                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestasTazasFruta[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoTazasFrutaVerdura;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = string.Empty;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Pescado
                        case 8:
                            int TipoRiesgoPescado = 0;
                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(Pescado));
                            if (LstCatRespuestas[0].ValorRespuesta >= 2)
                            {
                                TipoRiesgoPescado = 1;
                            }

                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoPescado;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = string.Empty;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Cereales
                        case 9:
                            int TipoRiesgoCereales = 0;
                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(Cereales));
                            if (LstCatRespuestas[0].ValorRespuesta >= 3)
                            {
                                TipoRiesgoCereales = 1;
                            }

                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoCereales;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = string.Empty;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Bebidas con azucar
                        case 10:
                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(Convert.ToInt32(BebidasAzucar));
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = LstCatRespuestas[0].ValorRespuesta;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = string.Empty;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Sodio
                        case 11:
                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasSodioPorId(Sodio);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = LstCatRespuestas[0].ValorRespuesta;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = (string.IsNullOrEmpty(PreguntasSodio) ? "43" : PreguntasSodio);
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Colesterol
                        case 12:
                            int TipoRiesgoColesterol = 0;
                            if (string.IsNullOrEmpty(Colesterol))
                            {
                                TipoRiesgoColesterol = 0;
                            }
                            else
                            {
                                if (Convert.ToInt32(Colesterol) >= 240)
                                {
                                    TipoRiesgoColesterol = 0;
                                }
                                if (Convert.ToInt32(Colesterol) >= 200 && Convert.ToInt32(Colesterol) < 240)
                                {
                                    TipoRiesgoColesterol = 1;
                                }
                                if (Convert.ToInt32(Colesterol) < 200)
                                {
                                    TipoRiesgoColesterol = 2;
                                }
                            }

                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(39);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoColesterol;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = Colesterol;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Glucosa
                        case 13:
                            int TipoRiesgoGlucosa = 0;
                            if (string.IsNullOrEmpty(Glucosa))
                            {
                                TipoRiesgoGlucosa = 0;
                            }
                            else
                            {
                                if (Convert.ToInt32(Glucosa) >= 126)
                                {
                                    TipoRiesgoGlucosa = 0;
                                }
                                if (Convert.ToInt32(Glucosa) >= 100 && Convert.ToInt32(Glucosa) < 126)
                                {
                                    TipoRiesgoGlucosa = 1;
                                }
                                if (Convert.ToInt32(Glucosa) < 100)
                                {
                                    TipoRiesgoGlucosa = 2;
                                }
                            }

                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(40);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoGlucosa;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = Glucosa;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Tensión arterial sistólica
                        case 14:
                            int TipoRiesgoTAS = 0;
                            if (string.IsNullOrEmpty(TASistolica) && string.IsNullOrEmpty(TADiastolica))
                            {
                                TipoRiesgoTAS = 0;
                            }
                            else
                            {
                                if (Convert.ToInt32(TASistolica) >= 130 || Convert.ToInt32(TADiastolica) > 80)
                                {
                                    TipoRiesgoTAS = 0;
                                }
                                if ((Convert.ToInt32(TASistolica) >= 120 && Convert.ToInt32(TASistolica) < 130) || Convert.ToInt32(TADiastolica) == 80)
                                {
                                    TipoRiesgoTAS = 1;
                                }
                                if (Convert.ToInt32(TASistolica) < 120 || Convert.ToInt32(TADiastolica) < 80)
                                {
                                    TipoRiesgoTAS = 2;
                                }
                            }

                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(41);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoTAS;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = TASistolica;
                            LstRespuestas.Add(Respuesta);
                            break;
                        #endregion
                        #region Tensión arterial diastólica
                        case 15:
                            int TipoRiesgoTAD = 0;
                            if (string.IsNullOrEmpty(TASistolica) && string.IsNullOrEmpty(TADiastolica))
                            {
                                TipoRiesgoTAD = 0;
                            }
                            else
                            {
                                if (Convert.ToInt32(TASistolica) >= 130 || Convert.ToInt32(TADiastolica) > 80)
                                {
                                    TipoRiesgoTAD = 0;
                                }
                                if ((Convert.ToInt32(TASistolica) >= 120 && Convert.ToInt32(TASistolica) < 130) || Convert.ToInt32(TADiastolica) == 80)
                                {
                                    TipoRiesgoTAD = 1;
                                }
                                if (Convert.ToInt32(TASistolica) < 120 || Convert.ToInt32(TADiastolica) < 80)
                                {
                                    TipoRiesgoTAD = 2;
                                }
                            }

                            LstCatRespuestas = new BusEstiloDeVida().ObtenerRespuestasPorId(42);
                            Respuesta = new EntRespuestasEstiloDeVida();
                            Respuesta.Pregunta = new EntCatPreguntasEstiloDeVida();
                            Respuesta.Pregunta.IdCatPregunta = Pregunta.IdCatPregunta;
                            Respuesta.Respuesta = new EntCatRespuestasEstiloDeVida();
                            Respuesta.Respuesta.IdCatRespuesta = LstCatRespuestas[0].IdCatRespuesta;
                            Respuesta.TipoRiesgo = TipoRiesgoTAD;
                            Respuesta.EstiloVida = new EntEncuestaEstiloDeVida();
                            Respuesta.EstiloVida.IdEstiloDeVida = IdEstiloVida;
                            Respuesta.DescRespuesta = TADiastolica;
                            LstRespuestas.Add(Respuesta);
                            break;
                            #endregion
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

        public int ObtenerTipoRiesgo(decimal Calificacion)
        {
            try {
                int TipoRiesgo = 0;
                if (Calificacion > 7 && Calificacion <= 10)
                {
                    TipoRiesgo = 2;
                }
                if (Calificacion > 5 && Calificacion <= 7)
                {
                    TipoRiesgo = 1;
                }
                if (Calificacion <= 5)
                {
                    TipoRiesgo = 0;
                }
                return TipoRiesgo;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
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
                HiddenField HfIdEncuesta = (HiddenField)GvEncuesta.Rows[e.NewSelectedIndex].FindControl("hfIdEstiloVida");
                int IdEncuestaBusqueda = Convert.ToInt32(HfIdEncuesta.Value);
                Session["IdEncuestaBusqueda"] = IdEncuestaBusqueda;
                switch ((Acciones)Enum.Parse(typeof(Acciones), Accion))
                {
                    case Acciones.Baja:
                        break;
                    case Acciones.Consulta:
                        //Response.Redirect("WfEstiloVidaPdf.aspx?IdEncuesta=" + IdEncuestaBusqueda);
                        string _open = "window.open('WfEstiloVidaPdf.aspx?IdEncuesta=" + IdEncuestaBusqueda + "', '_blank');";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), _open, true);
                        break;
                    case Acciones.Modificaciones:
                        PhPreguntas.Controls.Clear();
                        CargarPreguntasModificacion();
                        CargarInfoPreguntas(IdEncuestaBusqueda);
                        CargarInfoResultados(IdEncuestaBusqueda);
                        MostrarPaneles(true, true, false, false,true);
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

        public void LlenarGridEncuestas()
        {
            try {
                EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                List<EntRespuestasEstiloDeVida> LstEncuestas = new BusEstiloDeVida().ObtenerEncuestasEstiloDevidaPorIdEmpleado(Empleado.IdEmpleado);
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
                List<EntRespuestasEstiloDeVida> LstRespuestas = new BusEstiloDeVida().ObtenerRespuestasEncuestaEstiloDeVidaPorId(IdEncuesta);
                #region Obtener campos
                TextBox txtEstatura = (TextBox)PhPreguntas.FindControl("1");
                TextBox txtPeso = (TextBox)PhPreguntas.FindControl("2");
                TextBox txtIMC = (TextBox)PhPreguntas.FindControl("3");
                RadioButtonList RdbLstFuma = (RadioButtonList)PhPreguntas.FindControl("4");
                TextBox txtEjercicioModerado = (TextBox)PhPreguntas.FindControl("5-7");
                TextBox txtEjercicioVigoroso = (TextBox)PhPreguntas.FindControl("5-8");
                CheckBox ChkEjercicio = (CheckBox)PhPreguntas.FindControl("NoRealiza");
                DropDownList DdlTazasVerdura = (DropDownList)PhPreguntas.FindControl("6");
                DropDownList DdlTazasFruta = (DropDownList)PhPreguntas.FindControl("7");
                DropDownList DdlPescado = (DropDownList)PhPreguntas.FindControl("8");
                DropDownList DdlCereales = (DropDownList)PhPreguntas.FindControl("9");
                DropDownList DdlBebidasAzucar = (DropDownList)PhPreguntas.FindControl("10");
                CheckBoxList ChkLstSodio = (CheckBoxList)PhPreguntas.FindControl("11");
                TextBox txtColesterol = (TextBox)PhPreguntas.FindControl("12");
                CheckBox ChkColesterol = (CheckBox)PhPreguntas.FindControl("12-Desconocido");
                TextBox txtGlucosa = (TextBox)PhPreguntas.FindControl("13");
                CheckBox ChkGlucosa = (CheckBox)PhPreguntas.FindControl("13-Desconocido");
                TextBox txtTASistolica = (TextBox)PhPreguntas.FindControl("14");
                TextBox txtTADiastolica = (TextBox)PhPreguntas.FindControl("15");
                CheckBox ChkTensionArterial = (CheckBox)PhPreguntas.FindControl("TADesconocido");
                #endregion
                int Codificacion = 0;
                foreach (EntRespuestasEstiloDeVida Respuesta in LstRespuestas)
                {
                    switch (Respuesta.Pregunta.IdCatPregunta)
                    {
                        #region Pregunta 1
                        case 1:
                            txtEstatura.Text = Respuesta.DescRespuesta;
                            break;
                        #endregion
                        #region Pregunta 2
                        case 2:
                            txtPeso.Text = Respuesta.DescRespuesta;
                            break;
                        #endregion
                        #region Pregunta 3
                        case 3:
                            txtIMC.Text = Respuesta.DescRespuesta;
                            decimal IMC = Convert.ToDecimal(txtIMC.Text);
                            if (IMC >= 30)
                            {
                                Codificacion = 0;

                            }
                            if (IMC >= 25 && IMC < 30)
                            {
                                Codificacion = 1;
                            }
                            if (IMC < 25)
                            {
                                Codificacion = 2;
                            }
                            ObtenerPuntuacionPorPregunta(Codificacion, hfIMC);
                            break;
                        #endregion
                        #region Pregunta 4
                        case 4:
                            RdbLstFuma.SelectedValue = Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;
                            Codificacion = Respuesta.Respuesta.ValorRespuesta;
                            ObtenerPuntuacionPorPregunta(Codificacion, hfFuma);
                            break;
                        #endregion
                        #region Pregunta 5
                        case 5:
                            switch (Respuesta.Respuesta.IdCatRespuesta)
                            {
                                case 7:
                                    txtEjercicioModerado.Text = Respuesta.DescRespuesta;
                                    break;
                                case 8:
                                    txtEjercicioVigoroso.Text = Respuesta.DescRespuesta;
                                    break;
                            }

                            if (string.IsNullOrEmpty(txtEjercicioModerado.Text) && string.IsNullOrEmpty(txtEjercicioVigoroso.Text))
                            {
                                ChkEjercicio.Checked = true;
                                txtEjercicioModerado.Enabled = false;
                                txtEjercicioVigoroso.Enabled = false;
                                Codificacion = 0;
                                ObtenerPuntuacionPorPregunta(Codificacion, hfEjercicio);
                            }
                            else
                            {
                                ChkEjercicio.Checked = false;
                                txtEjercicioModerado.Enabled = true;
                                txtEjercicioVigoroso.Enabled = true;
                                int ActividadModerada = string.IsNullOrEmpty(txtEjercicioModerado.Text) ? 0 : Convert.ToInt32(txtEjercicioModerado.Text);
                                int ActividadVigorosa = string.IsNullOrEmpty(txtEjercicioVigoroso.Text) ? 0 : Convert.ToInt32(txtEjercicioVigoroso.Text);
                                int ActividadTotal = ActividadModerada + ActividadVigorosa;
                                if ((ActividadModerada > 0 && ActividadModerada <= 149) || (ActividadVigorosa > 0 && ActividadVigorosa <= 74) ||
                                    (ActividadTotal > 0 && ActividadTotal <= 149))
                                {
                                    Codificacion = 1;
                                }
                                if (ActividadModerada >= 150 || ActividadVigorosa >= 75 || ActividadTotal >= 150)
                                {
                                    Codificacion = 2;
                                }
                                ObtenerPuntuacionPorPregunta(Codificacion, hfEjercicio);
                            }
                            break;
                        #endregion
                        #region Pregunta 6
                        case 6:
                            DdlTazasVerdura.SelectedValue = Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;
                            break;
                        #endregion
                        #region Pregunta 7
                        case 7:
                            DdlTazasFruta.SelectedValue = Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;
                            break;
                        #endregion
                        #region Pregunta 8
                        case 8:
                            DdlPescado.SelectedValue = Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;
                            break;
                        #endregion
                        #region Pregunta 9
                        case 9:
                            DdlCereales.SelectedValue = Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;
                            break;
                        #endregion
                        #region Pregunta 10
                        case 10:
                            DdlBebidasAzucar.SelectedValue = Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;
                            break;
                        #endregion
                        #region Pregunta 11
                        case 11:
                            string[] RespuestasSodio = Respuesta.DescRespuesta.Split(',');
                            hfSodio.Value = string.Empty;
                            foreach (ListItem ChkItem in ChkLstSodio.Items)
                            {
                                foreach (string respuesta in RespuestasSodio)
                                {
                                    if (ChkItem.Value == (respuesta + "-" + Respuesta.Respuesta.ValorRespuesta))
                                    {
                                        ChkItem.Selected = true;
                                        hfSodio.Value += respuesta;
                                    }
                                }
                            }
                            //ChkLstSodio.SelectedValue = Respuesta.Respuesta.IdCatRespuesta + "-" + Respuesta.Respuesta.ValorRespuesta;

                            int TazasVerdura = Convert.ToInt32(DdlTazasVerdura.SelectedValue.Split('-')[1]);
                            int TazasFruta = Convert.ToInt32(DdlTazasFruta.SelectedValue.Split('-')[1]);
                            int Pescado = Convert.ToInt32(DdlPescado.SelectedValue.Split('-')[1]);
                            int Cereales = Convert.ToInt32(DdlCereales.SelectedValue.Split('-')[1]);
                            int BebidasAzucar = Convert.ToInt32(DdlBebidasAzucar.SelectedValue.Split('-')[1]);
                            int Sodio = (ValidarItemsSodio(ChkLstSodio) ? Convert.ToInt32(ChkLstSodio.SelectedValue.Split('-')[1]) : 0);
                            ObtenerPuntuacionDieta(TazasVerdura, TazasFruta, Pescado, Cereales, BebidasAzucar, Sodio);
                            break;
                        #endregion
                        #region Pregunta 12
                        case 12:
                            txtColesterol.Text = Respuesta.DescRespuesta;
                            if (string.IsNullOrEmpty(txtColesterol.Text))
                            {
                                ChkColesterol.Checked = true;
                                txtColesterol.Enabled = false;
                            }
                            else
                            {
                                ChkColesterol.Checked = false;
                                txtColesterol.Enabled = true;
                            }
                            break;
                        #endregion
                        #region Pregunta 13
                        case 13:
                            txtGlucosa.Text = Respuesta.DescRespuesta;
                            if (string.IsNullOrEmpty(txtGlucosa.Text))
                            {
                                ChkGlucosa.Checked = true;
                                txtGlucosa.Enabled = false;
                            }
                            else
                            {
                                ChkGlucosa.Checked = false;
                                txtGlucosa.Enabled = true;
                            }
                            break;
                        #endregion
                        #region Pregunta 14
                        case 14:
                            txtTASistolica.Text = Respuesta.DescRespuesta;
                            if (string.IsNullOrEmpty(txtTASistolica.Text))
                            {
                                ChkTensionArterial.Checked = true;
                                txtTASistolica.Enabled = false;
                            }
                            else
                            {
                                ChkTensionArterial.Checked = false;
                                txtTASistolica.Enabled = true;
                            }
                            break;
                        #endregion
                        #region Pregunta 15
                        case 15:
                            txtTADiastolica.Text = Respuesta.DescRespuesta;
                            if (string.IsNullOrEmpty(txtTADiastolica.Text))
                            {
                                ChkTensionArterial.Checked = true;
                                txtTADiastolica.Enabled = false;
                            }
                            else
                            {
                                ChkTensionArterial.Checked = false;
                                txtTADiastolica.Enabled = true;
                            }

                            int Colesterol = string.IsNullOrEmpty(txtColesterol.Text) ? 0 : Convert.ToInt32(txtColesterol.Text);
                            int CodificacionColesterol = 0;

                            if (Colesterol >= 240 || Colesterol == 0)
                            {
                                CodificacionColesterol = 0;
                            }
                            if (Colesterol >= 200 && Colesterol < 240)
                            {
                                CodificacionColesterol = 1;
                            }
                            if (Colesterol >= 1 && Colesterol < 200)
                            {
                                CodificacionColesterol = 2;
                            }

                            int Glucosa = string.IsNullOrEmpty(txtGlucosa.Text) ? 0 : Convert.ToInt32(txtGlucosa.Text);
                            int CodificacionGlucosa = 0;

                            if (Glucosa >= 126 || Glucosa == 0)
                            {
                                CodificacionGlucosa = 0;
                            }
                            if (Glucosa >= 100 && Glucosa < 126)
                            {
                                CodificacionGlucosa = 1;
                            }
                            if (Glucosa >= 1 && Glucosa < 100)
                            {
                                CodificacionGlucosa = 2;
                            }

                            int TASistolica = string.IsNullOrEmpty(txtTASistolica.Text) ? 0 : Convert.ToInt32(txtTASistolica.Text);
                            int TADiastolica = string.IsNullOrEmpty(txtTADiastolica.Text) ? 0 : Convert.ToInt32(txtTADiastolica.Text);
                            int CodificacionTensionArterial = 0;

                            if (TADiastolica > 0 && TASistolica > 0)
                            {
                                if (TASistolica >= 130 || TADiastolica > 80)
                                {
                                    CodificacionTensionArterial = 0;
                                }
                                if ((TASistolica >= 120 && TASistolica < 130) || TADiastolica == 80)
                                {
                                    CodificacionTensionArterial = 1;
                                }
                                if (TASistolica < 120 && TADiastolica < 80)
                                {
                                    CodificacionTensionArterial = 2;
                                }
                            }
                            else {
                                CodificacionTensionArterial = 0;
                            }

                            int CodificacionTotal = CodificacionColesterol + CodificacionGlucosa + CodificacionTensionArterial;

                            ObtenerPuntuacionPorPregunta(CodificacionTotal, hfMedidas);
                            break;
                            #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ObtenerPuntuacionPorPregunta(int Codificacion, HiddenField HfCampo)
        {
            try {
                decimal calculo = (Codificacion / Convert.ToDecimal(14)) * 10;
                HfCampo.Value = (Math.Round(calculo, 3)).ToString();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void ObtenerPuntuacionDieta(int TazasVerdura, int TazasFruta, int Pescado, int Cereales, int BebidasAzucar, int Sodio)
        {
            try {
                int Codificacion = 0;
                int Total = TazasVerdura + TazasFruta + Pescado + Cereales + BebidasAzucar + Sodio;
                Codificacion = ObtenerPuntuacionDieta(Total);
                ObtenerPuntuacionPorPregunta(Codificacion, hfDieta);
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ObtenerPuntuacionDieta(int Total)
        {
            try {
                int Codificacion = 0;
                if (Total <= 1)
                {
                    Codificacion = 0;
                }
                if (Total >= 2 && Total <= 3)
                {
                    Codificacion = 1;
                }
                if (Total >= 4)
                {
                    Codificacion = 2;
                }

                return Codificacion;
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }

        public void CargarInfoResultados(int IdEncuesta)
        {
            try {
                EntEncuestaEstiloDeVida Encuesta = new BusEstiloDeVida().ObtenerEncuestaEstiloDeVidaPorId(IdEncuesta);
                TextBox txtResultado = (TextBox)PhPreguntas.FindControl("txtCalificacion");
                txtResultado.Text = Encuesta.Calificacion.ToString();
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}