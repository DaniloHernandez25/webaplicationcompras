<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="webaplicationcompras._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <table>
            <tr>
                <td>Nombre</td>
                <td>
                    <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>Descripcion: </td>
                <td>
                    <asp:TextBox ID="txtDescripcion" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>Valor: </td>
                <td>
                    <asp:TextBox ID="txtValor" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click"  />
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:Button ID="btnListar" runat="server" 
                        Text="Listar Productos" 
                        OnClick="btnListar_Click" />
                </td>
            </tr>
            <asp:GridView ID="gvProductos" runat="server" 
                AutoGenerateColumns="true"
                BorderWidth="1"
                GridLines="Both">
            </asp:GridView>

        </table>
    </main>

</asp:Content>
