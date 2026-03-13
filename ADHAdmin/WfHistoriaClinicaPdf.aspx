<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WfHistoriaClinicaPdf.aspx.cs" Inherits="ADHAdmin.WfHistoriaClinicaPdf" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body class="marginPDF">
    <style>
        @media screen {
            .marginPDF {
                max-width: 85vw;
                margin: 20px auto;
                background: #f3f3f3;
            }

            #form1 {
                background: white;
                border: 10px solid white;
            }

            .Btn {
                display: flex !important;
                justify-content: center;
            }

                .Btn button {
                    background-color: #CB2228;
                    border-color: #CB2228;
                    color: #FFFFFF;
                    font-size: 18px;
                    max-height: 42px;
                    padding: .375rem .75rem;
                    line-height: 1.5;
                    border-radius: .25rem;
                    font-weight: bold;
                    margin-bottom: 2rem;
                }

                .Btn svg {
                    margin: 0 0 -4px 8px;
                }
        }
    </style>
    <form id="form1" runat="server">
        <asp:HiddenField ID="hiddenHtmlReporte" runat="server"  />

        <div runat="server" id="IdDivHistoriaPdf">
        </div>
        <div class="Btn" style="display: none;">
            <%--<asp:HyperLink ID="HyperLink1" ImageUrl="AppTema/images/descargapdf.png"  runat="server">Descargar</asp:HyperLink>
         --%>
            <asp:ImageButton ID="btnExportPDF" ImageUrl="AppTema/images/descargapdf.png"  runat="server" Text="Button"  OnClick="btnExportPDF_Click"></asp:ImageButton>
            <asp:Label ID="generraPDF" runat="server"></asp:Label>
        </div>
    </form>
</body>
</html>



