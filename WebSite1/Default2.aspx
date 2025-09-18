<%@ Page Title="Default" Language="VB" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default2.aspx.vb" Inherits="Default2" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">

        <h2><%: Title %></h2>
        <h3>Your Default page.</h3>

        <div class="card p-3 mb-4 shadow-sm">
            <h5>Filtrar Grupos</h5>
            <div class="row align-items-end">
                <div class="col-md-6">
                    <asp:DropDownList ID="lstProject" runat="server" SelectionMode="Multiple" Rows="5" CssClass="form-control mt-2" />
                    <asp:ListBox ID="lstGroup" runat="server" SelectionMode="Multiple" Rows="5" CssClass="form-control" />
                    <asp:ListBox ID="lstCampaign" runat="server" SelectionMode="Multiple" Rows="5" CssClass="form-control mt-2" />
                </div>
                <div class="col-md-2">
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-primary w-100" />
                </div>
            </div>
        </div>

        <hr />

        <asp:PlaceHolder ID="Grid" runat="server" />

    </div>
</asp:Content>

