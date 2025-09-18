
Imports System.Data
Imports System.Data.SqlClient

Partial Class Default2
    Inherits Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CarregarFiltros()
            CarregarGrids()
        End If
    End Sub

    Private Sub CarregarFiltros()
        lstGroup.Items.Clear()
        lstGroup.Items.Add(New ListItem("Grupo A", "Grupo A"))
        lstGroup.Items.Add(New ListItem("Grupo B", "Grupo B"))
        lstGroup.Items.Add(New ListItem("Grupo C", "Grupo C"))

        lstProject.Items.Clear()
        lstProject.Items.Add(New ListItem(1532, 1532))
        lstProject.Items.Add(New ListItem(979, 979))
        lstProject.Items.Add(New ListItem(1010, 1010))

        lstCampaign.Items.Clear()
        lstCampaign.Items.Add(New ListItem(1, 1))
        lstCampaign.Items.Add(New ListItem(2, 2))
        lstCampaign.Items.Add(New ListItem(3, 3))
    End Sub

    Protected Sub btnFiltrar_Click(sender As Object, e As EventArgs) Handles btnFiltrar.Click
        CarregarGrids()
    End Sub

    Private Sub CarregarGrids()
        Grid.Controls.Clear()

        Dim projetoSelecionado As Integer = Convert.ToInt32(lstProject.SelectedValue)
        Dim gruposSelecionados = lstGroup.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Value).ToList()
        Dim campaignsSelecionados = lstCampaign.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) Convert.ToInt32(i.Value)).ToList()

        Dim dt As DataTable = ObterDadosDoBanco(gruposSelecionados, projetoSelecionado, campaignsSelecionados)

        Dim grupos = dt.DefaultView.ToTable(True, "Grupo")

        Grid.Controls.Add(New LiteralControl("<div class='row'>"))

        For Each row As DataRow In grupos.Rows
            Dim grupo As String = row("Grupo").ToString()

            Dim view As New DataView(dt)
            view.RowFilter = $"Grupo = '{grupo}'"

            Dim gv As New GridView()
            gv.ID = "gv_" & grupo
            gv.CssClass = "table table-bordered table-striped"
            gv.DataSource = view
            gv.DataBind()

            Grid.Controls.Add(New LiteralControl("<div class='col-md-4'>"))
            Grid.Controls.Add(New LiteralControl($"<h5>{grupo}</h5>"))
            Grid.Controls.Add(gv)
            Grid.Controls.Add(New LiteralControl("</div>"))
        Next

        Grid.Controls.Add(New LiteralControl("</div>"))
    End Sub


    Private Function ObterDadosDoBanco(grupos As List(Of String), projetos As Integer, campaigns As List(Of Integer)) As DataTable
        Dim dt As New DataTable()

        dt.Columns.Add("Id", GetType(Integer))
        dt.Columns.Add("Nome", GetType(String))
        dt.Columns.Add("Id_Project", GetType(Integer))
        dt.Columns.Add("Grupo", GetType(String))
        dt.Columns.Add("Id_Campaign", GetType(Integer))
        dt.Columns.Add("Status", GetType(String))

        ' Exemplo de dados

        dt.Rows.Add(1, "Atendimento João", 1532, "Grupo A", 1, "Aberto")
        dt.Rows.Add(2, "Atendimento Maria", 1532, "Grupo A", 2, "Fechado")
        dt.Rows.Add(3, "Atendimento José", 979, "Grupo B", 1, "Aberto")
        dt.Rows.Add(4, "Atendimento Ana", 979, "Grupo B", 2, "Fechado")
        dt.Rows.Add(4, "Atendimento Ana", 979, "Grupo A", 2, "Fechado")
        dt.Rows.Add(5, "Atendimento Pedro", 1532, "Grupo C", 1, "Aberto")

        ' Filtro dinâmico
        Dim filters As New List(Of String)

        If grupos IsNot Nothing AndAlso grupos.Count > 0 Then
            filters.Add("(" & String.Join(" OR ", grupos.Select(Function(g) $"Grupo = '{g}'")) & ")")
        End If

        filters.Add($"Id_Project = {projetos}")

        If campaigns IsNot Nothing AndAlso campaigns.Count > 0 Then
            filters.Add("(" & String.Join(" OR ", campaigns.Select(Function(c) $"Id_Campaign = {c}")) & ")")
        End If

        If filters.Count = 0 Then Return dt

        Dim view As New DataView(dt)
        view.RowFilter = String.Join(" AND ", filters)

        Return view.ToTable()
    End Function


End Class
