Public Class CRubroProducto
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
    Friend WithEvents EqtRubro As System.Windows.Forms.Label
    Friend WithEvents CmbRubro As System.Windows.Forms.ComboBox
    Friend WithEvents DisRubro As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObservacion As System.Windows.Forms.Label
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtRubro = New System.Windows.Forms.Label()
        Me.CmbRubro = New System.Windows.Forms.ComboBox()
        Me.DisRubro = New System.Windows.Forms.GroupBox()
        Me.EqtObservacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisRubro.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtRubro
        '
        Me.EqtRubro.AutoSize = True
        Me.EqtRubro.Location = New System.Drawing.Point(16, 16)
        Me.EqtRubro.Name = "EqtRubro"
        Me.EqtRubro.Size = New System.Drawing.Size(87, 13)
        Me.EqtRubro.TabIndex = 121
        Me.EqtRubro.Text = "Selección rubro :"
        '
        'CmbRubro
        '
        Me.CmbRubro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbRubro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbRubro.Location = New System.Drawing.Point(152, 16)
        Me.CmbRubro.Name = "CmbRubro"
        Me.CmbRubro.Size = New System.Drawing.Size(323, 21)
        Me.CmbRubro.Sorted = True
        Me.CmbRubro.TabIndex = 0
        '
        'DisRubro
        '
        Me.DisRubro.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisRubro.Controls.Add(Me.EqtObservacion)
        Me.DisRubro.Controls.Add(Me.TexObservacion)
        Me.DisRubro.Controls.Add(Me.EqtNombre)
        Me.DisRubro.Controls.Add(Me.TexNombre)
        Me.DisRubro.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisRubro.Location = New System.Drawing.Point(16, 64)
        Me.DisRubro.Name = "DisRubro"
        Me.DisRubro.Size = New System.Drawing.Size(459, 232)
        Me.DisRubro.TabIndex = 122
        Me.DisRubro.TabStop = False
        Me.DisRubro.Text = "Rubro activo"
        '
        'EqtObservacion
        '
        Me.EqtObservacion.AutoSize = True
        Me.EqtObservacion.Location = New System.Drawing.Point(20, 96)
        Me.EqtObservacion.Name = "EqtObservacion"
        Me.EqtObservacion.Size = New System.Drawing.Size(73, 13)
        Me.EqtObservacion.TabIndex = 122
        Me.EqtObservacion.Text = "Observación :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(12, 112)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(435, 20)
        Me.TexObservacion.TabIndex = 2
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(12, 56)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(94, 13)
        Me.EqtNombre.TabIndex = 120
        Me.EqtNombre.Text = "Nombre rubro (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(136, 56)
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(307, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 312)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 128
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(152, 312)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(264, 20)
        Me.TexUsuario.TabIndex = 127
        '
        'CRubroProducto
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(487, 350)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.DisRubro)
        Me.Controls.Add(Me.EqtRubro)
        Me.Controls.Add(Me.CmbRubro)
        Me.Name = "CRubroProducto"
        Me.Text = "Consultar rubro de productos"
        Me.DisRubro.ResumeLayout(False)
        Me.DisRubro.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionRubroProducto As String

    Private Sub CRubroProducto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "PENS01")
        ' Manejo de datos combinada
        SeleccionRubroProducto = ""
    End Sub

    Private Sub CRubroProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VRubro")
            ' Limpiar controles
            SubLimpiarTex()
            ' combinada rubro
            CmbRubro.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbRubro.Items.Add(FTbl("NombreRubro").ToString)
            Next
            If SeleccionRubroProducto <> "" Then CmbRubro.Text = SeleccionRubroProducto
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbRubro_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbRubro.SelectedIndexChanged
        Try
            If CmbRubro.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VRubro WHERE NombreRubro = '" & CmbRubro.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreRubro").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionRubroProducto = CmbRubro.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            SubLimpiarTex()
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisRubro.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbRubro_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbRubro.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CRubroProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CRubroProducto_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(3).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
