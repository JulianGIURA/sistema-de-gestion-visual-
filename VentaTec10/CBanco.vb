Public Class CBanco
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
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtBanco As System.Windows.Forms.Label
    Friend WithEvents CmbBanco As System.Windows.Forms.ComboBox
    Friend WithEvents DisBanco As System.Windows.Forms.GroupBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtTipo As System.Windows.Forms.Label
    Friend WithEvents TexTipo As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtBanco = New System.Windows.Forms.Label()
        Me.CmbBanco = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisBanco = New System.Windows.Forms.GroupBox()
        Me.EqtTipo = New System.Windows.Forms.Label()
        Me.TexTipo = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.DisBanco.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtBanco
        '
        Me.EqtBanco.AutoSize = True
        Me.EqtBanco.Location = New System.Drawing.Point(16, 16)
        Me.EqtBanco.Name = "EqtBanco"
        Me.EqtBanco.Size = New System.Drawing.Size(93, 13)
        Me.EqtBanco.TabIndex = 182
        Me.EqtBanco.Text = "Selección banco :"
        '
        'CmbBanco
        '
        Me.CmbBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbBanco.Location = New System.Drawing.Point(115, 16)
        Me.CmbBanco.Name = "CmbBanco"
        Me.CmbBanco.Size = New System.Drawing.Size(352, 21)
        Me.CmbBanco.Sorted = True
        Me.CmbBanco.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 336)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 180
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(168, 336)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(232, 20)
        Me.TexUsuario.TabIndex = 179
        '
        'DisBanco
        '
        Me.DisBanco.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisBanco.Controls.Add(Me.EqtTipo)
        Me.DisBanco.Controls.Add(Me.TexTipo)
        Me.DisBanco.Controls.Add(Me.EqtNombre)
        Me.DisBanco.Controls.Add(Me.TexNombre)
        Me.DisBanco.Controls.Add(Me.EqtObervacion)
        Me.DisBanco.Controls.Add(Me.TexObservacion)
        Me.DisBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisBanco.Location = New System.Drawing.Point(16, 48)
        Me.DisBanco.Name = "DisBanco"
        Me.DisBanco.Size = New System.Drawing.Size(451, 272)
        Me.DisBanco.TabIndex = 184
        Me.DisBanco.TabStop = False
        Me.DisBanco.Text = "Banco activo"
        '
        'EqtTipo
        '
        Me.EqtTipo.AutoSize = True
        Me.EqtTipo.Location = New System.Drawing.Point(24, 104)
        Me.EqtTipo.Name = "EqtTipo"
        Me.EqtTipo.Size = New System.Drawing.Size(85, 13)
        Me.EqtTipo.TabIndex = 105
        Me.EqtTipo.Text = "Tipo de cuenta :"
        '
        'TexTipo
        '
        Me.TexTipo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTipo.Location = New System.Drawing.Point(168, 104)
        Me.TexTipo.MaxLength = 50
        Me.TexTipo.Name = "TexTipo"
        Me.TexTipo.ReadOnly = True
        Me.TexTipo.Size = New System.Drawing.Size(259, 20)
        Me.TexTipo.TabIndex = 2
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(24, 56)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(132, 13)
        Me.EqtNombre.TabIndex = 103
        Me.EqtNombre.Text = "Nombre banco o caja (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(168, 56)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(259, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(32, 152)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 101
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(24, 168)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(403, 20)
        Me.TexObservacion.TabIndex = 3
        '
        'CBanco
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(479, 374)
        Me.Controls.Add(Me.DisBanco)
        Me.Controls.Add(Me.EqtBanco)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbBanco)
        Me.Name = "CBanco"
        Me.Text = "Consultar banco y caja"
        Me.DisBanco.ResumeLayout(False)
        Me.DisBanco.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionBanco As String

    Private Sub CBanco_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(12).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CBanco_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "house")
        ' datos combinada
        SeleccionBanco = ""
    End Sub

    Private Sub CBanco_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VBanco")
            SubLimpiarTex()
            CmbBanco.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbBanco.Items.Add(FTbl("NombreBanco").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbBanco_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbBanco.SelectedIndexChanged
        Try
            If CmbBanco.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VBanco WHERE NombreBanco = '" & CmbBanco.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreBanco").ToString
                TexTipo.Text = FTbl("TipoCuenta").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
                SeleccionBanco = CmbBanco.Text
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisBanco.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CBanco_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CmbBanco_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbBanco.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

End Class
