Public Class CDeposito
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
    Friend WithEvents EqtDeposito As System.Windows.Forms.Label
    Friend WithEvents CmbDeposito As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents DisDeposito As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtDeposito = New System.Windows.Forms.Label()
        Me.CmbDeposito = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisDeposito = New System.Windows.Forms.GroupBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.DisDeposito.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtDeposito
        '
        Me.EqtDeposito.AutoSize = True
        Me.EqtDeposito.Location = New System.Drawing.Point(16, 16)
        Me.EqtDeposito.Name = "EqtDeposito"
        Me.EqtDeposito.Size = New System.Drawing.Size(103, 13)
        Me.EqtDeposito.TabIndex = 182
        Me.EqtDeposito.Text = "Selección depósito :"
        '
        'CmbDeposito
        '
        Me.CmbDeposito.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDeposito.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDeposito.Location = New System.Drawing.Point(160, 16)
        Me.CmbDeposito.Name = "CmbDeposito"
        Me.CmbDeposito.Size = New System.Drawing.Size(338, 21)
        Me.CmbDeposito.Sorted = True
        Me.CmbDeposito.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 336)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
        Me.EqtUsuario.TabIndex = 180
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(136, 336)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(288, 20)
        Me.TexUsuario.TabIndex = 179
        '
        'DisDeposito
        '
        Me.DisDeposito.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisDeposito.Controls.Add(Me.EqtNombre)
        Me.DisDeposito.Controls.Add(Me.TexNombre)
        Me.DisDeposito.Controls.Add(Me.EqtObervacion)
        Me.DisDeposito.Controls.Add(Me.TexObservacion)
        Me.DisDeposito.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisDeposito.Location = New System.Drawing.Point(16, 48)
        Me.DisDeposito.Name = "DisDeposito"
        Me.DisDeposito.Size = New System.Drawing.Size(482, 272)
        Me.DisDeposito.TabIndex = 183
        Me.DisDeposito.TabStop = False
        Me.DisDeposito.Text = "Depósito activo"
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(24, 80)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(110, 13)
        Me.EqtNombre.TabIndex = 103
        Me.EqtNombre.Text = "Nombre depósito (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(144, 80)
        Me.TexNombre.MaxLength = 150
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(322, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 144)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 101
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 160)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(450, 20)
        Me.TexObservacion.TabIndex = 2
        '
        'CDeposito
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(510, 382)
        Me.Controls.Add(Me.DisDeposito)
        Me.Controls.Add(Me.EqtDeposito)
        Me.Controls.Add(Me.CmbDeposito)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Name = "CDeposito"
        Me.Text = "Consultar depósito"
        Me.DisDeposito.ResumeLayout(False)
        Me.DisDeposito.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionDeposito As String

    Private Sub CDeposito_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(9).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CDeposito_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "compactar")
        ' Manejo de datos combinada
        SeleccionDeposito = ""
    End Sub

    Private Sub CDeposito_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VDeposito")
            SubLimpiarTex()
            CmbDeposito.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreDeposito").ToString = SinDeposito Then CmbDeposito.Items.Add(FTbl("NombreDeposito").ToString)
            Next
            If SeleccionDeposito <> "" Then CmbDeposito.Text = SeleccionDeposito
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub CmbDeposito_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbDeposito.SelectedIndexChanged
        Try
            If CmbDeposito.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VDeposito WHERE NombreDeposito = '" & CmbDeposito.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreDeposito").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionDeposito = CmbDeposito.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisDeposito.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbDeposito_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbDeposito.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CDeposito_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
