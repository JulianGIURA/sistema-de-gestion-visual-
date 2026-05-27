Public Class CTransporte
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
    Friend WithEvents DisTransporte As System.Windows.Forms.GroupBox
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
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtTransportista As System.Windows.Forms.Label
    Friend WithEvents CmbTransportista As System.Windows.Forms.ComboBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtTelefono As System.Windows.Forms.Label
    Friend WithEvents TexTelefono As System.Windows.Forms.TextBox
    Friend WithEvents EqtContacto As System.Windows.Forms.Label
    Friend WithEvents TexContacto As System.Windows.Forms.TextBox
    Public WithEvents EqtVariable1 As System.Windows.Forms.Label
    Public WithEvents EqtDocumento1 As System.Windows.Forms.Label
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents BtnValidar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexProvincia As System.Windows.Forms.TextBox
    Friend WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CTransporte))
        Me.EqtTransportista = New System.Windows.Forms.Label()
        Me.CmbTransportista = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisTransporte = New System.Windows.Forms.GroupBox()
        Me.TexDocumento1 = New System.Windows.Forms.TextBox()
        Me.TexProvincia = New System.Windows.Forms.TextBox()
        Me.BtnValidar = New System.Windows.Forms.Button()
        Me.EqtVariable1 = New System.Windows.Forms.Label()
        Me.EqtDocumento1 = New System.Windows.Forms.Label()
        Me.EqtContacto = New System.Windows.Forms.Label()
        Me.TexContacto = New System.Windows.Forms.TextBox()
        Me.EqtTelefono = New System.Windows.Forms.Label()
        Me.TexTelefono = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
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
        Me.DisTransporte.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtTransportista
        '
        Me.EqtTransportista.AutoSize = True
        Me.EqtTransportista.Location = New System.Drawing.Point(16, 16)
        Me.EqtTransportista.Name = "EqtTransportista"
        Me.EqtTransportista.Size = New System.Drawing.Size(120, 13)
        Me.EqtTransportista.TabIndex = 170
        Me.EqtTransportista.Text = "Selección transportista :"
        '
        'CmbTransportista
        '
        Me.CmbTransportista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbTransportista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTransportista.Location = New System.Drawing.Point(168, 16)
        Me.CmbTransportista.Name = "CmbTransportista"
        Me.CmbTransportista.Size = New System.Drawing.Size(356, 21)
        Me.CmbTransportista.Sorted = True
        Me.CmbTransportista.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 400)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
        Me.EqtUsuario.TabIndex = 168
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 400)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TexUsuario.TabIndex = 167
        '
        'DisTransporte
        '
        Me.DisTransporte.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisTransporte.Controls.Add(Me.TexDocumento1)
        Me.DisTransporte.Controls.Add(Me.TexProvincia)
        Me.DisTransporte.Controls.Add(Me.BtnValidar)
        Me.DisTransporte.Controls.Add(Me.EqtVariable1)
        Me.DisTransporte.Controls.Add(Me.EqtDocumento1)
        Me.DisTransporte.Controls.Add(Me.EqtContacto)
        Me.DisTransporte.Controls.Add(Me.TexContacto)
        Me.DisTransporte.Controls.Add(Me.EqtTelefono)
        Me.DisTransporte.Controls.Add(Me.TexTelefono)
        Me.DisTransporte.Controls.Add(Me.EqtObervacion)
        Me.DisTransporte.Controls.Add(Me.TexObservacion)
        Me.DisTransporte.Controls.Add(Me.EtiqetaEmail)
        Me.DisTransporte.Controls.Add(Me.TexEmail)
        Me.DisTransporte.Controls.Add(Me.EqtLocalidad)
        Me.DisTransporte.Controls.Add(Me.EqtCodigo)
        Me.DisTransporte.Controls.Add(Me.TexCodigo)
        Me.DisTransporte.Controls.Add(Me.EqtProvincia)
        Me.DisTransporte.Controls.Add(Me.TexLocalidad)
        Me.DisTransporte.Controls.Add(Me.EqtCodigoPostal)
        Me.DisTransporte.Controls.Add(Me.TexCodigoPostal)
        Me.DisTransporte.Controls.Add(Me.EqtDomicilio)
        Me.DisTransporte.Controls.Add(Me.TexDomicilio)
        Me.DisTransporte.Controls.Add(Me.EqtNombre)
        Me.DisTransporte.Controls.Add(Me.TexNombre)
        Me.DisTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisTransporte.Location = New System.Drawing.Point(8, 48)
        Me.DisTransporte.Name = "DisTransporte"
        Me.DisTransporte.Size = New System.Drawing.Size(516, 344)
        Me.DisTransporte.TabIndex = 171
        Me.DisTransporte.TabStop = False
        Me.DisTransporte.Text = "Transportista activo"
        '
        'TexDocumento1
        '
        Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento1.Location = New System.Drawing.Point(160, 280)
        Me.TexDocumento1.MaxLength = 50
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.ReadOnly = True
        Me.TexDocumento1.Size = New System.Drawing.Size(236, 20)
        Me.TexDocumento1.TabIndex = 211
        '
        'TexProvincia
        '
        Me.TexProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProvincia.Location = New System.Drawing.Point(160, 184)
        Me.TexProvincia.MaxLength = 50
        Me.TexProvincia.Name = "TexProvincia"
        Me.TexProvincia.ReadOnly = True
        Me.TexProvincia.Size = New System.Drawing.Size(340, 20)
        Me.TexProvincia.TabIndex = 210
        '
        'BtnValidar
        '
        Me.BtnValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnValidar.Location = New System.Drawing.Point(412, 280)
        Me.BtnValidar.Name = "BtnValidar"
        Me.BtnValidar.Size = New System.Drawing.Size(88, 24)
        Me.BtnValidar.TabIndex = 209
        Me.BtnValidar.Text = "&Validar C.U.I.T."
        '
        'EqtVariable1
        '
        Me.EqtVariable1.AutoSize = True
        Me.EqtVariable1.BackColor = System.Drawing.SystemColors.Control
        Me.EqtVariable1.Cursor = System.Windows.Forms.Cursors.Default
        Me.EqtVariable1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtVariable1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtVariable1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtVariable1.Location = New System.Drawing.Point(112, 280)
        Me.EqtVariable1.Name = "EqtVariable1"
        Me.EqtVariable1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtVariable1.Size = New System.Drawing.Size(41, 14)
        Me.EqtVariable1.TabIndex = 208
        Me.EqtVariable1.Text = "(V) (R)"
        '
        'EqtDocumento1
        '
        Me.EqtDocumento1.AutoSize = True
        Me.EqtDocumento1.BackColor = System.Drawing.SystemColors.Control
        Me.EqtDocumento1.Cursor = System.Windows.Forms.Cursors.Default
        Me.EqtDocumento1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtDocumento1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtDocumento1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtDocumento1.Location = New System.Drawing.Point(16, 280)
        Me.EqtDocumento1.Name = "EqtDocumento1"
        Me.EqtDocumento1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtDocumento1.Size = New System.Drawing.Size(0, 14)
        Me.EqtDocumento1.TabIndex = 207
        '
        'EqtContacto
        '
        Me.EqtContacto.AutoSize = True
        Me.EqtContacto.Location = New System.Drawing.Point(16, 120)
        Me.EqtContacto.Name = "EqtContacto"
        Me.EqtContacto.Size = New System.Drawing.Size(56, 13)
        Me.EqtContacto.TabIndex = 205
        Me.EqtContacto.Text = "Contacto :"
        '
        'TexContacto
        '
        Me.TexContacto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexContacto.Location = New System.Drawing.Point(160, 120)
        Me.TexContacto.MaxLength = 50
        Me.TexContacto.Name = "TexContacto"
        Me.TexContacto.ReadOnly = True
        Me.TexContacto.Size = New System.Drawing.Size(340, 20)
        Me.TexContacto.TabIndex = 5
        '
        'EqtTelefono
        '
        Me.EqtTelefono.AutoSize = True
        Me.EqtTelefono.Location = New System.Drawing.Point(16, 248)
        Me.EqtTelefono.Name = "EqtTelefono"
        Me.EqtTelefono.Size = New System.Drawing.Size(55, 13)
        Me.EqtTelefono.TabIndex = 203
        Me.EqtTelefono.Text = "Teléfono :"
        '
        'TexTelefono
        '
        Me.TexTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTelefono.Location = New System.Drawing.Point(160, 248)
        Me.TexTelefono.MaxLength = 50
        Me.TexTelefono.Name = "TexTelefono"
        Me.TexTelefono.ReadOnly = True
        Me.TexTelefono.Size = New System.Drawing.Size(340, 20)
        Me.TexTelefono.TabIndex = 9
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 312)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 200
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(112, 312)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(388, 20)
        Me.TexObservacion.TabIndex = 11
        '
        'EtiqetaEmail
        '
        Me.EtiqetaEmail.AutoSize = True
        Me.EtiqetaEmail.Location = New System.Drawing.Point(16, 216)
        Me.EtiqetaEmail.Name = "EtiqetaEmail"
        Me.EtiqetaEmail.Size = New System.Drawing.Size(41, 13)
        Me.EtiqetaEmail.TabIndex = 198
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
        Me.TexEmail.Size = New System.Drawing.Size(340, 20)
        Me.TexEmail.TabIndex = 8
        '
        'EqtLocalidad
        '
        Me.EqtLocalidad.AutoSize = True
        Me.EqtLocalidad.Location = New System.Drawing.Point(16, 152)
        Me.EqtLocalidad.Name = "EqtLocalidad"
        Me.EqtLocalidad.Size = New System.Drawing.Size(59, 13)
        Me.EqtLocalidad.TabIndex = 196
        Me.EqtLocalidad.Text = "Localidad :"
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 56)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(109, 13)
        Me.EqtCodigo.TabIndex = 195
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
        Me.TexCodigo.Size = New System.Drawing.Size(148, 20)
        Me.TexCodigo.TabIndex = 2
        '
        'EqtProvincia
        '
        Me.EqtProvincia.AutoSize = True
        Me.EqtProvincia.Location = New System.Drawing.Point(16, 184)
        Me.EqtProvincia.Name = "EqtProvincia"
        Me.EqtProvincia.Size = New System.Drawing.Size(57, 13)
        Me.EqtProvincia.TabIndex = 192
        Me.EqtProvincia.Text = "Provincia :"
        '
        'TexLocalidad
        '
        Me.TexLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLocalidad.Location = New System.Drawing.Point(160, 152)
        Me.TexLocalidad.MaxLength = 50
        Me.TexLocalidad.Name = "TexLocalidad"
        Me.TexLocalidad.ReadOnly = True
        Me.TexLocalidad.Size = New System.Drawing.Size(340, 20)
        Me.TexLocalidad.TabIndex = 6
        '
        'EqtCodigoPostal
        '
        Me.EqtCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCodigoPostal.AutoSize = True
        Me.EqtCodigoPostal.Location = New System.Drawing.Point(324, 56)
        Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
        Me.EqtCodigoPostal.Size = New System.Drawing.Size(77, 13)
        Me.EqtCodigoPostal.TabIndex = 190
        Me.EqtCodigoPostal.Text = "Código postal :"
        '
        'TexCodigoPostal
        '
        Me.TexCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigoPostal.Location = New System.Drawing.Point(412, 56)
        Me.TexCodigoPostal.MaxLength = 10
        Me.TexCodigoPostal.Name = "TexCodigoPostal"
        Me.TexCodigoPostal.ReadOnly = True
        Me.TexCodigoPostal.Size = New System.Drawing.Size(88, 20)
        Me.TexCodigoPostal.TabIndex = 3
        '
        'EqtDomicilio
        '
        Me.EqtDomicilio.AutoSize = True
        Me.EqtDomicilio.Location = New System.Drawing.Point(16, 88)
        Me.EqtDomicilio.Name = "EqtDomicilio"
        Me.EqtDomicilio.Size = New System.Drawing.Size(55, 13)
        Me.EqtDomicilio.TabIndex = 188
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
        Me.TexDomicilio.Size = New System.Drawing.Size(340, 20)
        Me.TexDomicilio.TabIndex = 4
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 24)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(67, 13)
        Me.EqtNombre.TabIndex = 186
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
        Me.TexNombre.Size = New System.Drawing.Size(340, 20)
        Me.TexNombre.TabIndex = 1
        '
        'CTransporte
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(536, 430)
        Me.Controls.Add(Me.DisTransporte)
        Me.Controls.Add(Me.EqtTransportista)
        Me.Controls.Add(Me.CmbTransportista)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CTransporte"
        Me.Text = "Consultar transportista"
        Me.DisTransporte.ResumeLayout(False)
        Me.DisTransporte.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionTransporte As String

    Private Sub CTransporte_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "colectiv")
        ' Manejo de datos
        SeleccionTransporte = ""
    End Sub

    Private Sub CTransporte_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTransporte")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            SubLimpiarTex()
            CmbTransportista.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreTransporte").ToString = SinTransporte Then CmbTransportista.Items.Add(FTbl("NombreTransporte").ToString)
            Next
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            EqtDocumento1.Text = FTblGral("NombreDocumento").ToString
            If SeleccionTransporte <> "" Then CmbTransportista.Text = SeleccionTransporte
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbTransportista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbTransportista.SelectedIndexChanged
        Try
            If CmbTransportista.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & CmbTransportista.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' visualizar datos
                TexNombre.Text = FTbl("NombreTransporte").ToString
                TexCodigo.Text = FTbl("CodigoTransporte").ToString
                TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
                TexDomicilio.Text = FTbl("Domicilio").ToString
                TexContacto.Text = FTbl("Contacto").ToString
                TexLocalidad.Text = FTbl("Localidad").ToString
                TexProvincia.Text = FTbl("Provincia").ToString
                TexEmail.Text = FTbl("Email").ToString
                TexTelefono.Text = FTbl("Telefono").ToString
                TexDocumento1.Text = FTbl("ValorDocumento1").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionTransporte = CmbTransportista.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisTransporte.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbTransportista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbTransportista.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CTransporte_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub BtnValidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnValidar.Click
        SubCUITValido(TexDocumento1.Text)
        'If FnCUITValido(TexDocumento1.Text) Then
        'MessageBox.Show(CmtCUITValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        'Else
        'MessageBox.Show(CmtCUITNoValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End If
    End Sub

    Private Sub CTransporte_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(2).MenuItems(1).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
