
using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfBusquedaSocio : System.Web.UI.UserControl
    {

        public Image colaborador;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                generarImagen();

            }
        }

        public void generarImagen()
        {
            EntTipoImagen TipoImagen = new EntTipoImagen();
            if (Session["UsuarioEmpleado"] != null)
            {
                EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

                int IdEmpresa = EntMedico.Empleado.Empresa.IdEmpresa;
                string nombre = "";
                string apPaterno = "";
                string apMaterno = "";
                if (!string.IsNullOrEmpty(txtBuquedaColaborador.Text))
                {
                    string[] BusColaborador = this.txtBuquedaColaborador.Text.Split('-');

                    string IdSocio = "";
                    string NombreSocio = "";

                    if (BusColaborador.Length > 1)
                    {
                        if (BusColaborador[0] == "CANDIDATO")
                        {
                            IdSocio = BusColaborador[0] + '-' + BusColaborador[1];
                            NombreSocio = BusColaborador[2];
                        }
                        else
                        {
                            IdSocio = BusColaborador[0];
                            NombreSocio = BusColaborador[1];
                        }

                    }

                    if (Session["AutoCompleteList"] != null)
                    {
                        List<EntEmpleado> result = (List<EntEmpleado>)Session["AutoCompleteList"];

                        foreach (EntEmpleado empleado in result)
                        {
                            if (IdSocio.Trim().Equals(empleado.NoColaborador.Trim()) && NombreSocio.Trim().Equals(empleado.NombreCompletoEmpleado.Trim()))
                            {
                                IdEmpresa = empleado.IdEmpresa;
                                nombre = empleado.Nombres;
                                apPaterno = empleado.ApellidoPaterno;
                                apMaterno = empleado.ApellidoMaterno;
                                break;
                            }
                        }

                    }

                    EntEmpleado Empleado = new BusEmpleado().BusquedaEmpleado(IdEmpresa, IdSocio, nombre, apPaterno, apMaterno);
                    AgregarTipoRiesgoColaborador(Empleado, TipoImagen);
                    Session["ListaColaborador"] = Empleado;
                    Session["DatosEmpresa"] = null;
                    Session["DatosAntecedentesLaborales"] = null;
                    Session["AntecedentesLaborales"] = null;
                    Session["ColaTabla"] = "1";
                    showAssociateInformation(Empleado, TipoImagen);
                    txtBuquedaColaborador.Text = string.Empty;
                }
                else
                {
                    if (Session["ListaColaborador"] == null)
                    {
                        associateContainer.Visible = false;
                    }
                    else
                    {
                        EntEmpleado Empleado = (EntEmpleado)Session["ListaColaborador"];
                        EntEmpleado EmpleadoActualizado = new BusEmpleado().BusquedaEmpleado(Empleado.IdEmpleado);
                        AgregarTipoRiesgoColaborador(EmpleadoActualizado, TipoImagen);
                        Session["ListaColaborador"] = EmpleadoActualizado;
                        //Session["ListaColaborador"] = Empleado;
                        Session["DatosEmpresa"] = null;
                        Session["DatosAntecedentesLaborales"] = null;
                        Session["AntecedentesLaborales"] = null;
                        Session["ColaTabla"] = "1";
                        showAssociateInformation(Empleado, TipoImagen);
                        txtBuquedaColaborador.Text = string.Empty;
                    }
                }
            }

        }



        protected void showAssociateInformation(EntEmpleado Empleado, EntTipoImagen TipoImagen)
        {
            if (Empleado.IdEmpleado > 0)
            {
                associateContainer.Visible = true;
                lblnombreCompleto.Text = Empleado.NombreCompleto;
                if (Empleado.Fotografia != null && Empleado.Fotografia.Length > 0)
                {
                    imagenColaborador.ImageUrl = "~/WfImagenes.aspx?Id=" + Empleado.IdEmpleado + "&TipoImagen=" + TipoImagen.ImagenEmpleado;
                }
                else
                {
                    imagenColaborador.ImageUrl = "~/AppTema/imagenes/menu/img-no-user.jpg";
                }
            }
            else {
                associateContainer.Visible = false;
            }

        }


        protected void txtBuquedaColaborador_TextChanged(object sender, EventArgs e)
        {
            //Session["IdSocio"] = null;
            generarImagen();
            //Response.Redirect("WfHistoriaClinica.aspx?accion=1", false);

        }

        protected void btnOtroColaborador_Click(object sender, EventArgs e)
        {
            BusquedaSocio.Visible = true;
            txtBuquedaColaborador.Text = string.Empty;
        }

        public void ObtenerImagen(byte[] bytesArr)
        {
            EntTipoImagen TipoImagen = new EntTipoImagen();
            if (bytesArr != null && bytesArr.Length > 0)
            {

                Image ImgUsuario = new Image();
                ImgUsuario.ID = "imagenColaborador";
                ImgUsuario.CssClass = "fa fa-user icono_user";
                ImgUsuario.ImageUrl = "data:image;base64" + Convert.ToBase64String(bytesArr);

            }
            else
            {
                LiteralControl LtHtml = new LiteralControl();
                LtHtml.Text += "<i class='fa fa-user icono_user'></i>";

            }
        }

        public void AgregarTipoRiesgoColaborador(EntEmpleado Empleado, EntTipoImagen TipoImagen)
        {
            if (Empleado.IdEmpleado != 0)
            {
                //Cambio de color el estilo
                switch (Empleado.Riesgo.IdRiesgo)
                {
                    case 1:
                        circularAssociateImg.Attributes.Add("class", "circular-associate-img-bajo col-auto p-0");
                        break;
                    case 2:
                        circularAssociateImg.Attributes.Add("class", "circular-associate-img-medio col-auto p-0");
                        break;
                    case 3:
                        circularAssociateImg.Attributes.Add("class", "circular-associate-img-alto col-auto p-0");
                        break;
                    default:
                        circularAssociateImg.Attributes.Add("class", "circular-associate-img col-auto p-0");
                        break;
                }
            }

        }

    }
}