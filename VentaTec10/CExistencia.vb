Public Class CExistencia
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents EqtExistenciaActual As System.Windows.Forms.Label
    Friend WithEvents TexExistenciaActual As System.Windows.Forms.TextBox
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents CmbProducto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtBanco As System.Windows.Forms.Label
    Friend WithEvents CmbDeposito As System.Windows.Forms.ComboBox
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtExistenciaActual = New System.Windows.Forms.Label()
        Me.TexExistenciaActual = New System.Windows.Forms.TextBox()
        Me.EqtProducto = New System.Windows.Forms.Label()
        Me.CmbProducto = New System.Windows.Forms.ComboBox()
        Me.EqtBanco = New System.Windows.Forms.Label()
        Me.CmbDeposito = New System.Windows.Forms.ComboBox()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'EqtExistenciaActual
        '
        Me.EqtExistenciaActual.AutoSize = True
        Me.EqtExistenciaActual.Location = New System.Drawing.Point(16, 96)
        Me.EqtExistenciaActual.Name = "EqtExistenciaActual"
        Me.EqtExistenciaActual.Size = New System.Drawing.Size(93, 13)
        Me.EqtExistenciaActual.TabIndex = 199
        Me.EqtExistenciaActual.Text = "Existencia actual :"
        '
        'TexExistenciaActual
        '
        Me.TexExistenciaActual.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexExistenciaActual.BackColor = System.Drawing.SystemColors.Control
        Me.TexExistenciaActual.Location = New System.Drawing.Point(136, 96)
        Me.TexExistenciaActual.MaxLength = 150
        Me.TexExistenciaActual.Name = "TexExistenciaActual"
        Me.TexExistenciaActual.ReadOnly = True
        Me.TexExistenciaActual.Size = New System.Drawing.Size(82, 20)
        Me.TexExistenciaActual.TabIndex = 200
        Me.TexExistenciaActual.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(16, 48)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(105, 13)
        Me.EqtProducto.TabIndex = 198
        Me.EqtProducto.Text = "Selección producto :"
        '
        'CmbProducto
        '
        Me.CmbProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProducto.Enabled = False
        Me.CmbProducto.Location = New System.Drawing.Point(136, 48)
        Me.CmbProducto.Name = "CmbProducto"
        Me.CmbProducto.Size = New System.Drawing.Size(361, 21)
        Me.CmbProducto.TabIndex = 1
        '
        'EqtBanco
        '
        Me.EqtBanco.AutoSize = True
        Me.EqtBanco.Location = New System.Drawing.Point(16, 16)
        Me.EqtBanco.Name = "EqtBanco"
        Me.EqtBanco.Size = New System.Drawing.Size(103, 13)
        Me.EqtBanco.TabIndex = 196
        Me.EqtBanco.Text = "Selección depósito :"
        '
        'CmbDeposito
        '
        Me.CmbDeposito.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDeposito.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDeposito.Location = New System.Drawing.Point(136, 16)
        Me.CmbDeposito.Name = "CmbDeposito"
        Me.CmbDeposito.Size = New System.Drawing.Size(361, 21)
        Me.CmbDeposito.TabIndex = 0
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(136, 128)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(301, 20)
        Me.TexUsuario.TabIndex = 201
        '
        'EqtUsuario
        '
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 128)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
        Me.EqtUsuario.TabIndex = 202
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(224, 96)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(168, 16)
        Me.EqtComentario.TabIndex = 214
        Me.EqtComentario.Text = "Unidades de venta del producto"
        '
        'CExistencia
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(509, 166)
        Me.Controls.Add(Me.EqtComentario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.EqtExistenciaActual)
        Me.Controls.Add(Me.TexExistenciaActual)
        Me.Controls.Add(Me.EqtProducto)
        Me.Controls.Add(Me.CmbProducto)
        Me.Controls.Add(Me.EqtBanco)
        Me.Controls.Add(Me.CmbDeposito)
        Me.MaximizeBox = False
        Me.Name = "CExistencia"
        Me.Text = "Consulta existencias de productos"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Private Sub CExistencia_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(5).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CExistencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "Compactar")
    End Sub

    Private Sub CExistencia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CExistencia_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VDeposito")
            SubAbrirTblBD2("SELECT * FROM VProducto")
            TexExistenciaActual.Text = ""
            TexUsuario.Text = ""
            CmbDeposito.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreDeposito").ToString = SinDeposito Then CmbDeposito.Items.Add(FTbl("NombreDeposito").ToString)
            Next
            CmbProducto.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                If CBool(FTbl2("LlevarExistencia").ToString) Then CmbProducto.Items.Add(FTbl2("NombreProducto").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubExsitenciaActual()
        Try
            SubAbrirTblBDRgt("SELECT * FROM VExistencias WHERE NombreProducto = '" & CmbProducto.Text & "' AND NombreDeposito = '" & CmbDeposito.Text & "'")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            TexExistenciaActual.Text = ""
            TexUsuario.Text = ""
            TexExistenciaActual.Text = FormatNumber(FTblRgt("Existencia").ToString, 2)
            TexUsuario.Text = FTblRgt("Usuario").ToString
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbDeposito_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbDeposito.SelectedIndexChanged
        CmbProducto.Enabled = True
        CmbProducto.SelectedIndex = -1
        CmbProducto.Focus()
        TexExistenciaActual.Text = ""
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProducto.SelectedIndexChanged
        If CmbProducto.Text <> "" And CmbDeposito.Text <> "" Then SubExsitenciaActual()
    End Sub

End Class
