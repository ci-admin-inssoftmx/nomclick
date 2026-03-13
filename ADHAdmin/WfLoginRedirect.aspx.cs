using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADHAdmin
{
    public partial class WfLoginRedirect : System.Web.UI.Page
    {
        private static readonly log4net.ILog LOG = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        protected void Page_Load(object sender, EventArgs e)
        {

            string originalPath = Request.Url.ToString();
            string[] urlParts = originalPath.Split(':');

            if (urlParts.Length == 3) {

                string part1 = urlParts[0];
                string part2 = urlParts[1];
                string part3 = urlParts[2];

                string[] urlPart2 = part3.Split('/');

                if (urlPart2.Length == 3) {

                    string name = urlPart2[1];
                    string asp = urlPart2[2];

                    StringBuilder url = new StringBuilder();
                    url.Append(part1);
                    url.Append(":");
                    url.Append(part2);
                    url.Append("/");
                    url.Append(name);
                    url.Append("/");

                    string urlString = url.ToString();

                    string patron = urlString + "WfLogin.aspx";
                    string trabajador = urlString + "WfLoginSocios.aspx";
                    //lblPatron.Text = "<a class='persona float-lg-left float-md-left float-sm-none mr-md-4  mr-lg-4  mr-sm-0 mt-4' href=" + patron + " target=_self></a>";
                    //lblTrabajador.Text = "<a class='grupales float-lg-right float-md-right float-sm-none ml-md-4 ml-md-4 mr-sm-0 mt-4' href=" + trabajador + " target=_self></a>";
                }
            }
        }



        protected static Uri RemovePortIfDefault(Uri uri)
        {
            if (uri.IsDefaultPort && uri.Port != -1)
            {
                UriBuilder builder = new UriBuilder(uri);
                builder.Port = -1;
                return builder.Uri;
            }
            else return uri;
        }

        protected void redirectPatron(object sender, EventArgs e)
        {
            Response.Redirect("WfLoginSocios.aspx", false);

        }

        protected void redirectTrabajador(object sender, EventArgs e)
        {
            Response.Redirect("WfLoginSocios.aspx", false);

        }
    }
}