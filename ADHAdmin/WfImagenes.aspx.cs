using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Linq;

namespace ADHAdmin
{
    public partial class WfImagenes : System.Web.UI.Page
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                EntTipoImagen EntTipoImagen = new EntTipoImagen();
                string id = Request.QueryString["id"].ToString();
                string TipoImagen = Request.QueryString["TipoImagen"].ToString();
                string IdTipoImagen = Request.QueryString["IdActividadImagen"] == null ? null : Request.QueryString["IdActividadImagen"].ToString();

                switch (TipoImagen)
                {
                    case "ImgEmpresa":
                        LlenarImagenEmpresa(id);
                        break;

                    case "ImgEmpleado":
                        LlenarImagenEmpleado(id);
                        break;

                    case "ImgActividadesDeportivas":
                        LlenarImagenActividadFisica(id, IdTipoImagen);
                        break;
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarImagenEmpleado(string idEmpleado)
        {
            try
            {
                int IdEmpleado = int.Parse(idEmpleado);
                BusEmpleado BusEmpleado = new BusEmpleado();
                byte[] byteImage = BusEmpleado.ObtenerImagenEmpleadoBYte(IdEmpleado);
                if (byteImage != null)
                {
                    if (byteImage.Length != 0)
                    {
                        Response.ContentType = "image/jpeg";
                        Response.Expires = 0;
                        Response.Buffer = true;
                        Response.Clear();
                        Response.BinaryWrite(byteImage);
                    }
                    else
                    {
                        Response.Clear();
                        Response.ContentType = "image/png";
                        Response.WriteFile("~/AppTema/imagenes/menu/img-no-user.jpg");
                    }
                }
                else
                {
                    Response.Clear();
                    Response.ContentType = "image/png";
                    Response.WriteFile("~/AppTema/imagenes/menu/img-no-user.jpg");
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }
        public void LlenarImagenEmpresa(string idEmpresa)
        {
            try {
                BusEmpresas BusEmpresas = new BusEmpresas();
                int IdEmpresa = int.Parse(idEmpresa);
                byte[] byteImage = BusEmpresas.ObtenerFotoEmpresasporByteId(IdEmpresa);
                if (byteImage != null)
                {
                    if (byteImage.Length != 0)
                    {
                        Response.ContentType = "image/jpeg";
                        Response.Expires = 0;
                        Response.Buffer = true;
                        Response.Clear();
                        Response.BinaryWrite(byteImage);
                        
                    }
                    else
                    {
                        Response.Clear();
                        Response.ContentType = "image/png";
                        Response.WriteFile("~/AppTema/images/ico-empresaDefault.png");
                        
                    }
                }
                else
                {
                    Response.Clear();
                    Response.ContentType = "image/png";
                    Response.WriteFile("~/AppTema/images/ico-empresaDefault.png");                   
                }
            }
            catch (Exception ex)
            {
                log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                throw new ApplicationException(ex.Message);
            }
        }


        public void LlenarImagenActividadFisica(string IdImage,string IdTipoImagen) {
            try {
                EntActividadesDeportivasImgDefault ImageDefault = new EntActividadesDeportivasImgDefault();
                int IdImageActividad = int.Parse(IdImage);
                int IdTipoImagenActividad = int.Parse(IdTipoImagen);
                byte[] byteImage = null;

                if (IdTipoImagen == "1")
                {
                    byteImage = new BusActividadesDeportivasImgDefault().GetImageActividadesDeportivasDefault(
                        ).FirstOrDefault(Actividad => Actividad.IdImageDefault == IdImageActividad).Fotografia;

                    if (byteImage != null)
                    {
                        if (byteImage.Length != 0)
                        {
                            Response.ContentType = "image/jpeg";
                            Response.Expires = 0;
                            Response.Buffer = true;
                            Response.Clear();
                            Response.BinaryWrite(byteImage);
                            Response.End();
                        }
                    }
                }
                else {
                    byteImage = new BusActividadesDeportivas().GetImageActividadesDeportivas(IdImageActividad);

                    if (byteImage != null)
                    {
                        Response.ContentType = "image/jpeg";
                        Response.Expires = 0;
                        Response.Buffer = true;
                        Response.Clear();
                        Response.BinaryWrite(byteImage);
                        Response.End();
                    }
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