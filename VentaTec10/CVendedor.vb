Public Class CVendedor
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
    Friend WithEvents EqtVendedor As System.Windows.Forms.Label
    Friend WithEvents CmbVendedor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents DisVendedor As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComosion As System.Windows.Forms.Label
    Friend WithEvents TexComision As System.Windows.Forms.TextBox
    Friend WithEvents EtiqetaEmail As System.Windows.Forms.Label
    Friend WithEvents TexEmail As System.Windows.Forms.TextBox
    Friend WithEvents EqtLocalidad As System.Windows.Forms.Label
    Friend WithEvents EqtCodigo As System.Windows.Forms.Label
    Friend WithEvents TexCodigo As System.Windows.Forms.TextBox
    Friend WithEvents EqtProvincia As System.Windows.Forms.Label
    Friend WithEvents TexLocalidad As System.Windows.Forms.TextBox
    Friend WithEvents EqtCodigoPostal As System.Windows.Forms.Label
    Friend WithEvents TexCodigoPostal As System.Windows.Forms.TextBox
    Friend WithEvents EqtDomicilio As System.Windows.Forms.Label
    Friend WithEvents TexDomicilio As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtPorcentaje As System.Windows.Forms.Label
    Friend WithEvents EqtTelefono As System.Windows.Forms.Label
    Friend WithEvents TexTelefono As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexProvincia As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtVendedor = New System.Windows.Forms.Label()
        Me.CmbVendedor = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisVendedor = New System.Windows.Forms.GroupBox()
        Me.TexProvincia = New System.Windows.Forms.TextBox()
        Me.EqtTelefono = New System.Windows.Forms.Label()
        Me.TexTelefono = New System.Windows.Forms.TextBox()
        Me.EqtPorcentaje = New System.Windows.Forms.Label()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtComosion = New System.Windows.Forms.Label()
        Me.TexComision = New System.Windows.Forms.TextBox()
        Me.EtiqetaEmail = New System.Windows.Forms.Label()
        Me.TexEmail = New System.Windows.Forms.TextBox()
        Me.EqtLocalidad = New System.Windows.Forms.Label()
        Me.EqtCodigo = New System.Windows.Forms.Label()
        Me.TexCodigo = New System.Windows.Forms.TextBox()
        Me.EqtProvincia = New System.Windows.Forms.Label()
        Me.TexLocalidad = New System.Windows.Forms.TextBox()
        Me.EqtCodigoPostal = New System.Windows.Forms.Label()
        Me.TexCodigoPostal = New System.Windows.Forms.TextBox()
        Me.EqtDomicilio = New System.Windows.Forms.Label()
        Me.TexDomicilio = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.DisVendedor.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtVendedor
        '
        Me.EqtVendedor.AutoSize = True
        Me.EqtVendedor.Location = New System.Drawing.Point(24, 16)
        Me.EqtVendedor.Name = "EqtVendedor"
        Me.EqtVendedor.Size = New System.Drawing.Size(108, 13)
        Me.EqtVendedor.TabIndex = 137
        Me.EqtVendedor.Text = "Selección vendedor :"
        '
        'CmbVendedor
        '
        Me.CmbVendedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbVendedor.Location = New System.Drawing.Point(176, 16)
        Me.CmbVendedor.Name = "CmbVendedor"
        Me.CmbVendedor.Size = New System.Drawing.Size(366, 21)
        Me.CmbVendedor.Sorted = True
        Me.CmbVendedor.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 368)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
        Me.EqtUsuario.TabIndex = 135
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 368)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(296, 20)
        Me.TexUsuario.TabIndex = 134
        '
        'DisVendedor
        '
        Me.DisVendedor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisVendedor.Controls.Add(Me.TexProvincia)
        Me.DisVendedor.Controls.Add(Me.EqtTelefono)
        Me.DisVendedor.Controls.Add(Me.TexTelefono)
        Me.DisVendedor.Controls.Add(Me.EqtPorcentaje)
        Me.DisVendedor.Controls.Add(Me.EqtObervacion)
        Me.DisVendedor.Controls.Add(Me.TexObservacion)
        Me.DisVendedor.Controls.Add(Me.EqtComosion)
        Me.DisVendedor.Controls.Add(Me.TexComision)
        Me.DisVendedor.Controls.Add(Me.EtiqetaEmail)
        Me.DisVendedor.Controls.Add(Me.TexEmail)
        Me.DisVendedor.Controls.Add(Me.EqtLocalidad)
        Me.DisVendedor.Controls.Add(Me.EqtCodigo)
        Me.DisVendedor.Controls.Add(Me.TexCodigo)
        Me.DisVendedor.Controls.Add(Me.EqtProvincia)
        Me.DisVendedor.Controls.Add(Me.TexLocalidad)
        Me.DisVendedor.Controls.Add(Me.EqtCodigoPostal)
        Me.DisVendedor.Controls.Add(Me.TexCodigoPostal)
        Me.DisVendedor.Controls.Add(Me.EqtDomicilio)
        Me.DisVendedor.Controls.Add(Me.TexDomicilio)
        Me.DisVendedor.Controls.Add(Me.EqtNombre)
        Me.DisVendedor.Controls.Add(Me.TexNombre)
        Me.DisVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisVendedor.Location = New System.Drawing.Point(16, 48)
        Me.DisVendedor.Name = "DisVendedor"
        Me.DisVendedor.Size = New System.Drawing.Size(526, 312)
        Me.DisVendedor.TabIndex = 138
        Me.DisVendedor.TabStop = False
        Me.DisVendedor.Text = "Vendedor activo"
        '
        'TexProvincia
        '
        Me.TexProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProvincia.Location = New System.Drawing.Point(160, 152)
        Me.TexProvincia.MaxLength = 50
        Me.TexProvincia.Name = "TexProvincia"
        Me.TexProvincia.ReadOnly = True
        Me.TexProvincia.Size = New System.Drawing.Size(350, 20)
        Me.TexProvincia.TabIndex = 183
        '
        'EqtTelefono
        '
        Me.EqtTelefono.AutoSize = True
        Me.EqtTelefono.Location = New System.Drawing.Point(16, 184)
        Me.EqtTelefono.Name = "EqtTelefono"
        Me.EqtTelefono.Size = New System.Drawing.Size(55, 13)
        Me.EqtTelefono.TabIndex = 182
        Me.EqtTelefono.Text = "Teléfono :"
        '
        'TexTelefono
        '
        Me.TexTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTelefono.Location = New System.Drawing.Point(160, 184)
        Me.TexTelefono.MaxLength = 50
        Me.TexTelefono.Name = "TexTelefono"
        Me.TexTelefono.ReadOnly = True
        Me.TexTelefono.Size = New System.Drawing.Size(350, 20)
        Me.TexTelefono.TabIndex = 7
        '
        'EqtPorcentaje
        '
        Me.EqtPorcentaje.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtPorcentaje.AutoSize = True
        Me.EqtPorcentaje.Location = New System.Drawing.Point(310, 248)
        Me.EqtPorcentaje.Name = "EqtPorcentaje"
        Me.EqtPorcentaje.Size = New System.Drawing.Size(15, 13)
        Me.EqtPorcentaje.TabIndex = 180
        Me.EqtPorcentaje.Text = "%"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 280)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 178
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(160, 280)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(350, 20)
        Me.TexObservacion.TabIndex = 10
        '
        'EqtComosion
        '
        Me.EqtComosion.AutoSize = True
        Me.EqtComosion.Location = New System.Drawing.Point(16, 248)
        Me.EqtComosion.Name = "EqtComosion"
        Me.EqtComosion.Size = New System.Drawing.Size(125, 13)
        Me.EqtComosion.TabIndex = 177
        Me.EqtComosion.Text = "Comisión porcentual (R) :"
        '
        'TexComision
        '
        Me.TexComision.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexComision.Location = New System.Drawing.Point(160, 248)
        Me.TexComision.Name = "TexComision"
        Me.TexComision.ReadOnly = True
        Me.TexComision.Size = New System.Drawing.Size(142, 20)
        Me.TexComision.TabIndex = 9
        '
        'EtiqetaEmail
        '
        Me.EtiqetaEmail.AutoSize = True
        Me.EtiqetaEmail.Location = New System.Drawing.Point(16, 216)
        Me.EtiqetaEmail.Name = "EtiqetaEmail"
        Me.EtiqetaEmail.Size = New System.Drawing.Size(41, 13)
        Me.EtiqetaEmail.TabIndex = 175
        Me.EtiqetaEmail.Text = "E-mail :"
        '
        'TexEmail
        '
        Me.TexEmail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexEmail.Location = New System.Drawing.Point(160, 216)
        Me.TexEmail.MaxLength = 50
        Me.TexEmail.Name = "TexEmail"
        Me.TexEmail.ReadOnly = True
        Me.TexEmail.Size = New System.Drawing.Size(350, 20)
        Me.TexEmail.TabIndex = 8
        '
        'EqtLocalidad
        '
        Me.EqtLocalidad.AutoSize = True
        Me.EqtLocalidad.Location = New System.Drawing.Point(16, 120)
        Me.EqtLocalidad.Name = "EqtLocalidad"
        Me.EqtLocalidad.Size = New System.Drawing.Size(59, 13)
        Me.EqtLocalidad.TabIndex = 173
        Me.EqtLocalidad.Text = "Localidad :"
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 56)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(109, 13)
        Me.EqtCodigo.TabIndex = 171
        Me.EqtCodigo.Text = "Código alfanumérico :"
        '
        'TexCodigo
        '
        Me.TexCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigo.Location = New System.Drawing.Point(160, 56)
        Me.TexCodigo.MaxLength = 20
        Me.TexCodigo.Name = "TexCodigo"
        Me.TexCodigo.ReadOnly = True
        Me.TexCodigo.Size = New System.Drawing.Size(158, 20)
        Me.TexCodigo.TabIndex = 2
        '
        'EqtProvincia
        '
        Me.EqtProvincia.AutoSize = True
        Me.EqtProvincia.Location = New System.Drawing.Point(16, 152)
        Me.EqtProvincia.Name = "EqtProvincia"
        Me.EqtProvincia.Size = New System.Drawing.Size(57, 13)
        Me.EqtProvincia.TabIndex = 168
        Me.EqtProvincia.Text = "Provincia :"
        '
        'TexLocalidad
        '
        Me.TexLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLocalidad.Location = New System.Drawing.Point(160, 120)
        Me.TexLocalidad.MaxLength = 50
        Me.TexLocalidad.Name = "TexLocalidad"
        Me.TexLocalidad.ReadOnly = True
        Me.TexLocalidad.Size = New System.Drawing.Size(350, 20)
        Me.TexLocalidad.TabIndex = 5
        '
        'EqtCodigoPostal
        '
        Me.EqtCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCodigoPostal.AutoSize = True
        Me.EqtCodigoPostal.Location = New System.Drawing.Point(334, 56)
        Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
        Me.EqtCodigoPostal.Size = New System.Drawing.Size(77, 13)
        Me.EqtCodigoPostal.TabIndex = 166
        Me.EqtCodigoPostal.Text = "Código postal :"
        '
        'TexCodigoPostal
        '
        Me.TexCodigoPostal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigoPostal.Location = New System.Drawing.Point(352, 56)
        Me.TexCodigoPostal.MaxLength = 10
        Me.TexCodigoPostal.Name = "TexCodigoPostal"
        Me.TexCodigoPostal.ReadOnly = True
        Me.TexCodigoPostal.Size = New System.Drawing.Size(158, 20)
        Me.TexCodigoPostal.TabIndex = 3
        '
        'EqtDomicilio
        '
        Me.EqtDomicilio.AutoSize = True
        Me.EqtDomicilio.Location = New System.Drawing.Point(16, 88)
        Me.EqtDomicilio.Name = "EqtDomicilio"
        Me.EqtDomicilio.Size = New System.Drawing.Size(55, 13)
        Me.EqtDomicilio.TabIndex = 164
        Me.EqtDomicilio.Text = "Domicilio :"
        '
        'TexDomicilio
        '
        Me.TexDomicilio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDomicilio.Location = New System.Drawing.Point(160, 88)
        Me.TexDomicilio.MaxLength = 50
        Me.TexDomicilio.Name = "TexDomicilio"
        Me.TexDomicilio.ReadOnly = True
        Me.TexDomicilio.Size = New System.Drawing.Size(350, 20)
        Me.TexDomicilio.TabIndex = 4
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 24)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(67, 13)
        Me.EqtNombre.TabIndex = 162
        Me.EqtNombre.Text = "Nombre (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(160, 24)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(350, 20)
        Me.TexNombre.TabIndex = 1
        '
        'CVendedor
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(554, 398)
        Me.Controls.Add(Me.DisVendedor)
        Me.Controls.Add(Me.EqtVendedor)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbVendedor)
        Me.Name = "CVendedor"
        Me.Text = "Consultar vendedor"
        Me.DisVendedor.ResumeLayout(False)
        Me.DisVendedor.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionVendedor As String

    Private Sub CVendedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "Argentina")
        ' Manejo de datos combinada
        SeleccionVendedor = ""
    End Sub

    Private Sub CVendedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VVendedor")
            SubLimpiarTex()
            CmbVendedor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreVendedor").ToString = SinVendedor Then CmbVendedor.Items.Add(FTbl("NombreVendedor").ToString)
            Next
            If SeleccionVendedor <> "" Then CmbVendedor.Text = SeleccionVendedor
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub CmbVendedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbVendedor.SelectedIndexChanged
        Try
            If CmbVendedor.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & CmbVendedor.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreVendedor").ToString
                TexCodigo.Text = FTbl("CodigoVendedor").ToString
                TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
                TexDomicilio.Text = FTbl("Domicilio").ToString
                TexLocalidad.Text = FTbl("Localidad").ToString
                TexProvincia.Text = FTbl("Provincia").ToString
                TexEmail.Text = FTbl("Email").ToString
                TexTelefono.Text = FTbl("Telefono").ToString
                TexComision.Text = FTbl("Comision").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                ' Indicar selección
                SeleccionVendedor = CmbVendedor.Text
                ' Borrar los posibles datos en pantalla
                SubLimpiarTex()
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            SubLimpiarTex()
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisVendedor.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbVendedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbVendedor.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CVendedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CVendedor_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(1).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
