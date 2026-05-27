Public Class CCliente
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
    Friend WithEvents EqtCliente As System.Windows.Forms.Label
    Friend WithEvents CmbCliente As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents OrejaCliente As System.Windows.Forms.TabControl
    Friend WithEvents OrejaClienteParticular As System.Windows.Forms.TabPage
    Friend WithEvents OrejaClienteConfiguracion As System.Windows.Forms.TabPage
    Public WithEvents EqtVariable2 As System.Windows.Forms.Label
    Friend WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    Friend WithEvents EqtProvincia As System.Windows.Forms.Label
    Friend WithEvents EqtLocalidad As System.Windows.Forms.Label
    Friend WithEvents TexLocalidad As System.Windows.Forms.TextBox
    Friend WithEvents EqtCodigoPostal As System.Windows.Forms.Label
    Friend WithEvents TexCodigoPostal As System.Windows.Forms.TextBox
    Friend WithEvents EqtDomicilio As System.Windows.Forms.Label
    Friend WithEvents TexDomicilio As System.Windows.Forms.TextBox
    Friend WithEvents EqtRazonSocial As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtDocumento1 As System.Windows.Forms.Label
    Friend WithEvents BtnValidar As System.Windows.Forms.Button
    Friend WithEvents EqtCodigo As System.Windows.Forms.Label
    Friend WithEvents TexCodigo As System.Windows.Forms.TextBox
    Friend WithEvents EqtCalificacion As System.Windows.Forms.Label
    Friend WithEvents EqtCredito As System.Windows.Forms.Label
    Friend WithEvents TexCredito As System.Windows.Forms.TextBox
    Friend WithEvents EqtTransporte As System.Windows.Forms.Label
    Friend WithEvents EqtImpositiva As System.Windows.Forms.Label
    Friend WithEvents EqtVendedor As System.Windows.Forms.Label
    Friend WithEvents EqtListaPrecio As System.Windows.Forms.Label
    Friend WithEvents EtiqetaEmail As System.Windows.Forms.Label
    Friend WithEvents TexEmail As System.Windows.Forms.TextBox
    Friend WithEvents EqtTelefono As System.Windows.Forms.Label
    Friend WithEvents TexTelefono As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtContacto As System.Windows.Forms.Label
    Friend WithEvents TexContacto As System.Windows.Forms.TextBox
    Public WithEvents EqtWeb As System.Windows.Forms.Label
    Friend WithEvents EqtCuenta As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents DisDatoVariable As System.Windows.Forms.GroupBox
    Friend WithEvents EqtDatoVariable As System.Windows.Forms.Label
    Friend WithEvents TexProvincia As System.Windows.Forms.TextBox
    Friend WithEvents TexCalificacion As System.Windows.Forms.TextBox
    Friend WithEvents TexTransporte As System.Windows.Forms.TextBox
    Friend WithEvents TexListaPrecio As System.Windows.Forms.TextBox
    Friend WithEvents TexVendedor As System.Windows.Forms.TextBox
    Friend WithEvents TexImpositiva As System.Windows.Forms.TextBox
    Friend WithEvents TexPortal As System.Windows.Forms.TextBox
    Friend WithEvents TexCtaCte As System.Windows.Forms.TextBox
    Friend WithEvents TexBloqueo As System.Windows.Forms.TextBox
    Friend WithEvents TexActivoSinCredito As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtCliente = New System.Windows.Forms.Label()
        Me.CmbCliente = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.OrejaCliente = New System.Windows.Forms.TabControl()
        Me.OrejaClienteParticular = New System.Windows.Forms.TabPage()
        Me.TexPortal = New System.Windows.Forms.TextBox()
        Me.TexProvincia = New System.Windows.Forms.TextBox()
        Me.DisDatoVariable = New System.Windows.Forms.GroupBox()
        Me.EqtDatoVariable = New System.Windows.Forms.Label()
        Me.EqtWeb = New System.Windows.Forms.Label()
        Me.EqtTelefono = New System.Windows.Forms.Label()
        Me.TexTelefono = New System.Windows.Forms.TextBox()
        Me.EtiqetaEmail = New System.Windows.Forms.Label()
        Me.TexEmail = New System.Windows.Forms.TextBox()
        Me.BtnValidar = New System.Windows.Forms.Button()
        Me.EqtVariable2 = New System.Windows.Forms.Label()
        Me.TexDocumento1 = New System.Windows.Forms.TextBox()
        Me.EqtContacto = New System.Windows.Forms.Label()
        Me.TexContacto = New System.Windows.Forms.TextBox()
        Me.EqtProvincia = New System.Windows.Forms.Label()
        Me.EqtLocalidad = New System.Windows.Forms.Label()
        Me.TexLocalidad = New System.Windows.Forms.TextBox()
        Me.EqtCodigoPostal = New System.Windows.Forms.Label()
        Me.TexCodigoPostal = New System.Windows.Forms.TextBox()
        Me.EqtDomicilio = New System.Windows.Forms.Label()
        Me.TexDomicilio = New System.Windows.Forms.TextBox()
        Me.EqtRazonSocial = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtDocumento1 = New System.Windows.Forms.Label()
        Me.OrejaClienteConfiguracion = New System.Windows.Forms.TabPage()
        Me.TexBloqueo = New System.Windows.Forms.TextBox()
        Me.TexActivoSinCredito = New System.Windows.Forms.TextBox()
        Me.TexImpositiva = New System.Windows.Forms.TextBox()
        Me.TexVendedor = New System.Windows.Forms.TextBox()
        Me.TexListaPrecio = New System.Windows.Forms.TextBox()
        Me.TexTransporte = New System.Windows.Forms.TextBox()
        Me.TexCtaCte = New System.Windows.Forms.TextBox()
        Me.TexCalificacion = New System.Windows.Forms.TextBox()
        Me.EqtCuenta = New System.Windows.Forms.Label()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtCalificacion = New System.Windows.Forms.Label()
        Me.EqtCredito = New System.Windows.Forms.Label()
        Me.TexCredito = New System.Windows.Forms.TextBox()
        Me.EqtTransporte = New System.Windows.Forms.Label()
        Me.EqtImpositiva = New System.Windows.Forms.Label()
        Me.EqtVendedor = New System.Windows.Forms.Label()
        Me.EqtListaPrecio = New System.Windows.Forms.Label()
        Me.EqtCodigo = New System.Windows.Forms.Label()
        Me.TexCodigo = New System.Windows.Forms.TextBox()
        Me.OrejaCliente.SuspendLayout()
        Me.OrejaClienteParticular.SuspendLayout()
        Me.DisDatoVariable.SuspendLayout()
        Me.OrejaClienteConfiguracion.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtCliente
        '
        Me.EqtCliente.AutoSize = True
        Me.EqtCliente.Location = New System.Drawing.Point(16, 16)
        Me.EqtCliente.Name = "EqtCliente"
        Me.EqtCliente.Size = New System.Drawing.Size(94, 13)
        Me.EqtCliente.TabIndex = 84
        Me.EqtCliente.Text = "Selección cliente :"
        '
        'CmbCliente
        '
        Me.CmbCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbCliente.Location = New System.Drawing.Point(136, 16)
        Me.CmbCliente.Name = "CmbCliente"
        Me.CmbCliente.Size = New System.Drawing.Size(405, 21)
        Me.CmbCliente.Sorted = True
        Me.CmbCliente.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 424)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 118
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 424)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(224, 20)
        Me.TexUsuario.TabIndex = 117
        '
        'OrejaCliente
        '
        Me.OrejaCliente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaCliente.Controls.Add(Me.OrejaClienteParticular)
        Me.OrejaCliente.Controls.Add(Me.OrejaClienteConfiguracion)
        Me.OrejaCliente.Location = New System.Drawing.Point(16, 48)
        Me.OrejaCliente.Name = "OrejaCliente"
        Me.OrejaCliente.SelectedIndex = 0
        Me.OrejaCliente.Size = New System.Drawing.Size(525, 368)
        Me.OrejaCliente.TabIndex = 161
        '
        'OrejaClienteParticular
        '
        Me.OrejaClienteParticular.Controls.Add(Me.TexPortal)
        Me.OrejaClienteParticular.Controls.Add(Me.TexProvincia)
        Me.OrejaClienteParticular.Controls.Add(Me.DisDatoVariable)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtWeb)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtTelefono)
        Me.OrejaClienteParticular.Controls.Add(Me.TexTelefono)
        Me.OrejaClienteParticular.Controls.Add(Me.EtiqetaEmail)
        Me.OrejaClienteParticular.Controls.Add(Me.TexEmail)
        Me.OrejaClienteParticular.Controls.Add(Me.BtnValidar)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtVariable2)
        Me.OrejaClienteParticular.Controls.Add(Me.TexDocumento1)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtContacto)
        Me.OrejaClienteParticular.Controls.Add(Me.TexContacto)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtProvincia)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtLocalidad)
        Me.OrejaClienteParticular.Controls.Add(Me.TexLocalidad)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtCodigoPostal)
        Me.OrejaClienteParticular.Controls.Add(Me.TexCodigoPostal)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtDomicilio)
        Me.OrejaClienteParticular.Controls.Add(Me.TexDomicilio)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtRazonSocial)
        Me.OrejaClienteParticular.Controls.Add(Me.TexNombre)
        Me.OrejaClienteParticular.Controls.Add(Me.EqtDocumento1)
        Me.OrejaClienteParticular.Location = New System.Drawing.Point(4, 22)
        Me.OrejaClienteParticular.Name = "OrejaClienteParticular"
        Me.OrejaClienteParticular.Size = New System.Drawing.Size(517, 342)
        Me.OrejaClienteParticular.TabIndex = 0
        Me.OrejaClienteParticular.Text = "Datos particulares"
        '
        'TexPortal
        '
        Me.TexPortal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPortal.Location = New System.Drawing.Point(152, 240)
        Me.TexPortal.Name = "TexPortal"
        Me.TexPortal.ReadOnly = True
        Me.TexPortal.Size = New System.Drawing.Size(245, 20)
        Me.TexPortal.TabIndex = 194
        '
        'TexProvincia
        '
        Me.TexProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProvincia.Location = New System.Drawing.Point(152, 112)
        Me.TexProvincia.Name = "TexProvincia"
        Me.TexProvincia.ReadOnly = True
        Me.TexProvincia.Size = New System.Drawing.Size(245, 20)
        Me.TexProvincia.TabIndex = 193
        '
        'DisDatoVariable
        '
        Me.DisDatoVariable.Controls.Add(Me.EqtDatoVariable)
        Me.DisDatoVariable.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisDatoVariable.Location = New System.Drawing.Point(405, 212)
        Me.DisDatoVariable.Name = "DisDatoVariable"
        Me.DisDatoVariable.Size = New System.Drawing.Size(96, 80)
        Me.DisDatoVariable.TabIndex = 192
        Me.DisDatoVariable.TabStop = False
        '
        'EqtDatoVariable
        '
        Me.EqtDatoVariable.Location = New System.Drawing.Point(8, 16)
        Me.EqtDatoVariable.Name = "EqtDatoVariable"
        Me.EqtDatoVariable.Size = New System.Drawing.Size(80, 56)
        Me.EqtDatoVariable.TabIndex = 0
        Me.EqtDatoVariable.Text = "Los datos con (V) pueden cambiar su nombre."
        '
        'EqtWeb
        '
        Me.EqtWeb.AutoSize = True
        Me.EqtWeb.BackColor = System.Drawing.SystemColors.Control
        Me.EqtWeb.Cursor = System.Windows.Forms.Cursors.Default
        Me.EqtWeb.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtWeb.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtWeb.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtWeb.Location = New System.Drawing.Point(8, 240)
        Me.EqtWeb.Name = "EqtWeb"
        Me.EqtWeb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtWeb.Size = New System.Drawing.Size(40, 14)
        Me.EqtWeb.TabIndex = 175
        Me.EqtWeb.Text = "Portal :"
        '
        'EqtTelefono
        '
        Me.EqtTelefono.AutoSize = True
        Me.EqtTelefono.Location = New System.Drawing.Point(8, 176)
        Me.EqtTelefono.Name = "EqtTelefono"
        Me.EqtTelefono.Size = New System.Drawing.Size(55, 13)
        Me.EqtTelefono.TabIndex = 173
        Me.EqtTelefono.Text = "Teléfono :"
        '
        'TexTelefono
        '
        Me.TexTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTelefono.Location = New System.Drawing.Point(152, 176)
        Me.TexTelefono.MaxLength = 50
        Me.TexTelefono.Name = "TexTelefono"
        Me.TexTelefono.ReadOnly = True
        Me.TexTelefono.Size = New System.Drawing.Size(245, 20)
        Me.TexTelefono.TabIndex = 6
        '
        'EtiqetaEmail
        '
        Me.EtiqetaEmail.AutoSize = True
        Me.EtiqetaEmail.Location = New System.Drawing.Point(8, 208)
        Me.EtiqetaEmail.Name = "EtiqetaEmail"
        Me.EtiqetaEmail.Size = New System.Drawing.Size(41, 13)
        Me.EtiqetaEmail.TabIndex = 171
        Me.EtiqetaEmail.Text = "E-mail :"
        '
        'TexEmail
        '
        Me.TexEmail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexEmail.Location = New System.Drawing.Point(152, 208)
        Me.TexEmail.MaxLength = 50
        Me.TexEmail.Name = "TexEmail"
        Me.TexEmail.ReadOnly = True
        Me.TexEmail.Size = New System.Drawing.Size(245, 20)
        Me.TexEmail.TabIndex = 7
        '
        'BtnValidar
        '
        Me.BtnValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnValidar.Location = New System.Drawing.Point(405, 304)
        Me.BtnValidar.Name = "BtnValidar"
        Me.BtnValidar.Size = New System.Drawing.Size(96, 24)
        Me.BtnValidar.TabIndex = 11
        Me.BtnValidar.Text = "&Validar C.U.I.T."
        '
        'EqtVariable2
        '
        Me.EqtVariable2.AutoSize = True
        Me.EqtVariable2.BackColor = System.Drawing.SystemColors.Control
        Me.EqtVariable2.Cursor = System.Windows.Forms.Cursors.Default
        Me.EqtVariable2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtVariable2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtVariable2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtVariable2.Location = New System.Drawing.Point(96, 304)
        Me.EqtVariable2.Name = "EqtVariable2"
        Me.EqtVariable2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtVariable2.Size = New System.Drawing.Size(47, 14)
        Me.EqtVariable2.TabIndex = 168
        Me.EqtVariable2.Text = "(V) (R) :"
        '
        'TexDocumento1
        '
        Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento1.Location = New System.Drawing.Point(152, 304)
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.ReadOnly = True
        Me.TexDocumento1.Size = New System.Drawing.Size(245, 20)
        Me.TexDocumento1.TabIndex = 10
        '
        'EqtContacto
        '
        Me.EqtContacto.AutoSize = True
        Me.EqtContacto.Location = New System.Drawing.Point(8, 272)
        Me.EqtContacto.Name = "EqtContacto"
        Me.EqtContacto.Size = New System.Drawing.Size(56, 13)
        Me.EqtContacto.TabIndex = 165
        Me.EqtContacto.Text = "Contacto :"
        '
        'TexContacto
        '
        Me.TexContacto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexContacto.Location = New System.Drawing.Point(152, 272)
        Me.TexContacto.MaxLength = 50
        Me.TexContacto.Name = "TexContacto"
        Me.TexContacto.ReadOnly = True
        Me.TexContacto.Size = New System.Drawing.Size(245, 20)
        Me.TexContacto.TabIndex = 9
        '
        'EqtProvincia
        '
        Me.EqtProvincia.AutoSize = True
        Me.EqtProvincia.Location = New System.Drawing.Point(8, 112)
        Me.EqtProvincia.Name = "EqtProvincia"
        Me.EqtProvincia.Size = New System.Drawing.Size(74, 13)
        Me.EqtProvincia.TabIndex = 162
        Me.EqtProvincia.Text = "Provincia (R) :"
        '
        'EqtLocalidad
        '
        Me.EqtLocalidad.AutoSize = True
        Me.EqtLocalidad.Location = New System.Drawing.Point(8, 80)
        Me.EqtLocalidad.Name = "EqtLocalidad"
        Me.EqtLocalidad.Size = New System.Drawing.Size(76, 13)
        Me.EqtLocalidad.TabIndex = 161
        Me.EqtLocalidad.Text = "Localidad (R) :"
        '
        'TexLocalidad
        '
        Me.TexLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLocalidad.Location = New System.Drawing.Point(152, 80)
        Me.TexLocalidad.Name = "TexLocalidad"
        Me.TexLocalidad.ReadOnly = True
        Me.TexLocalidad.Size = New System.Drawing.Size(245, 20)
        Me.TexLocalidad.TabIndex = 3
        '
        'EqtCodigoPostal
        '
        Me.EqtCodigoPostal.AutoSize = True
        Me.EqtCodigoPostal.Location = New System.Drawing.Point(8, 144)
        Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
        Me.EqtCodigoPostal.Size = New System.Drawing.Size(77, 13)
        Me.EqtCodigoPostal.TabIndex = 159
        Me.EqtCodigoPostal.Text = "Código postal :"
        '
        'TexCodigoPostal
        '
        Me.TexCodigoPostal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigoPostal.Location = New System.Drawing.Point(152, 144)
        Me.TexCodigoPostal.MaxLength = 10
        Me.TexCodigoPostal.Name = "TexCodigoPostal"
        Me.TexCodigoPostal.ReadOnly = True
        Me.TexCodigoPostal.Size = New System.Drawing.Size(117, 20)
        Me.TexCodigoPostal.TabIndex = 5
        '
        'EqtDomicilio
        '
        Me.EqtDomicilio.AutoSize = True
        Me.EqtDomicilio.Location = New System.Drawing.Point(8, 48)
        Me.EqtDomicilio.Name = "EqtDomicilio"
        Me.EqtDomicilio.Size = New System.Drawing.Size(72, 13)
        Me.EqtDomicilio.TabIndex = 157
        Me.EqtDomicilio.Text = "Domicilio (R) :"
        '
        'TexDomicilio
        '
        Me.TexDomicilio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDomicilio.Location = New System.Drawing.Point(152, 48)
        Me.TexDomicilio.Name = "TexDomicilio"
        Me.TexDomicilio.ReadOnly = True
        Me.TexDomicilio.Size = New System.Drawing.Size(245, 20)
        Me.TexDomicilio.TabIndex = 2
        '
        'EqtRazonSocial
        '
        Me.EqtRazonSocial.AutoSize = True
        Me.EqtRazonSocial.Location = New System.Drawing.Point(8, 16)
        Me.EqtRazonSocial.Name = "EqtRazonSocial"
        Me.EqtRazonSocial.Size = New System.Drawing.Size(91, 13)
        Me.EqtRazonSocial.TabIndex = 155
        Me.EqtRazonSocial.Text = "Razón social (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(152, 16)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(245, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtDocumento1
        '
        Me.EqtDocumento1.AutoSize = True
        Me.EqtDocumento1.Location = New System.Drawing.Point(8, 304)
        Me.EqtDocumento1.Name = "EqtDocumento1"
        Me.EqtDocumento1.Size = New System.Drawing.Size(0, 13)
        Me.EqtDocumento1.TabIndex = 167
        '
        'OrejaClienteConfiguracion
        '
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexBloqueo)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexActivoSinCredito)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexImpositiva)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexVendedor)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexListaPrecio)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexTransporte)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexCtaCte)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexCalificacion)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCuenta)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtObervacion)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexObservacion)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCalificacion)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCredito)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexCredito)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtTransporte)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtImpositiva)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtVendedor)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtListaPrecio)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCodigo)
        Me.OrejaClienteConfiguracion.Controls.Add(Me.TexCodigo)
        Me.OrejaClienteConfiguracion.Location = New System.Drawing.Point(4, 22)
        Me.OrejaClienteConfiguracion.Name = "OrejaClienteConfiguracion"
        Me.OrejaClienteConfiguracion.Size = New System.Drawing.Size(496, 342)
        Me.OrejaClienteConfiguracion.TabIndex = 1
        Me.OrejaClienteConfiguracion.Text = "Datos de configuración"
        '
        'TexBloqueo
        '
        Me.TexBloqueo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexBloqueo.Location = New System.Drawing.Point(304, 312)
        Me.TexBloqueo.Name = "TexBloqueo"
        Me.TexBloqueo.ReadOnly = True
        Me.TexBloqueo.Size = New System.Drawing.Size(176, 20)
        Me.TexBloqueo.TabIndex = 189
        '
        'TexActivoSinCredito
        '
        Me.TexActivoSinCredito.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexActivoSinCredito.Location = New System.Drawing.Point(24, 312)
        Me.TexActivoSinCredito.Name = "TexActivoSinCredito"
        Me.TexActivoSinCredito.ReadOnly = True
        Me.TexActivoSinCredito.Size = New System.Drawing.Size(176, 20)
        Me.TexActivoSinCredito.TabIndex = 188
        '
        'TexImpositiva
        '
        Me.TexImpositiva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImpositiva.Location = New System.Drawing.Point(208, 248)
        Me.TexImpositiva.Name = "TexImpositiva"
        Me.TexImpositiva.ReadOnly = True
        Me.TexImpositiva.Size = New System.Drawing.Size(272, 20)
        Me.TexImpositiva.TabIndex = 187
        '
        'TexVendedor
        '
        Me.TexVendedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexVendedor.Location = New System.Drawing.Point(208, 216)
        Me.TexVendedor.Name = "TexVendedor"
        Me.TexVendedor.ReadOnly = True
        Me.TexVendedor.Size = New System.Drawing.Size(272, 20)
        Me.TexVendedor.TabIndex = 186
        '
        'TexListaPrecio
        '
        Me.TexListaPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexListaPrecio.Location = New System.Drawing.Point(208, 184)
        Me.TexListaPrecio.Name = "TexListaPrecio"
        Me.TexListaPrecio.ReadOnly = True
        Me.TexListaPrecio.Size = New System.Drawing.Size(272, 20)
        Me.TexListaPrecio.TabIndex = 185
        '
        'TexTransporte
        '
        Me.TexTransporte.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTransporte.Location = New System.Drawing.Point(208, 152)
        Me.TexTransporte.Name = "TexTransporte"
        Me.TexTransporte.ReadOnly = True
        Me.TexTransporte.Size = New System.Drawing.Size(272, 20)
        Me.TexTransporte.TabIndex = 184
        '
        'TexCtaCte
        '
        Me.TexCtaCte.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCtaCte.Location = New System.Drawing.Point(208, 120)
        Me.TexCtaCte.Name = "TexCtaCte"
        Me.TexCtaCte.ReadOnly = True
        Me.TexCtaCte.Size = New System.Drawing.Size(272, 20)
        Me.TexCtaCte.TabIndex = 183
        '
        'TexCalificacion
        '
        Me.TexCalificacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCalificacion.Location = New System.Drawing.Point(208, 88)
        Me.TexCalificacion.Name = "TexCalificacion"
        Me.TexCalificacion.ReadOnly = True
        Me.TexCalificacion.Size = New System.Drawing.Size(272, 20)
        Me.TexCalificacion.TabIndex = 182
        '
        'EqtCuenta
        '
        Me.EqtCuenta.AutoSize = True
        Me.EqtCuenta.Location = New System.Drawing.Point(24, 120)
        Me.EqtCuenta.Name = "EqtCuenta"
        Me.EqtCuenta.Size = New System.Drawing.Size(140, 13)
        Me.EqtCuenta.TabIndex = 181
        Me.EqtCuenta.Text = "Condición cuenta corriente :"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 280)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 178
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(152, 280)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(328, 20)
        Me.TexObservacion.TabIndex = 20
        '
        'EqtCalificacion
        '
        Me.EqtCalificacion.AutoSize = True
        Me.EqtCalificacion.Location = New System.Drawing.Point(24, 88)
        Me.EqtCalificacion.Name = "EqtCalificacion"
        Me.EqtCalificacion.Size = New System.Drawing.Size(67, 13)
        Me.EqtCalificacion.TabIndex = 175
        Me.EqtCalificacion.Text = "Calificación :"
        '
        'EqtCredito
        '
        Me.EqtCredito.AutoSize = True
        Me.EqtCredito.Location = New System.Drawing.Point(24, 56)
        Me.EqtCredito.Name = "EqtCredito"
        Me.EqtCredito.Size = New System.Drawing.Size(84, 13)
        Me.EqtCredito.TabIndex = 174
        Me.EqtCredito.Text = "Crédito máximo :"
        '
        'TexCredito
        '
        Me.TexCredito.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCredito.Location = New System.Drawing.Point(208, 56)
        Me.TexCredito.Name = "TexCredito"
        Me.TexCredito.ReadOnly = True
        Me.TexCredito.Size = New System.Drawing.Size(272, 20)
        Me.TexCredito.TabIndex = 13
        '
        'EqtTransporte
        '
        Me.EqtTransporte.AutoSize = True
        Me.EqtTransporte.Location = New System.Drawing.Point(24, 152)
        Me.EqtTransporte.Name = "EqtTransporte"
        Me.EqtTransporte.Size = New System.Drawing.Size(157, 13)
        Me.EqtTransporte.TabIndex = 172
        Me.EqtTransporte.Text = "Transporte predeterminado (R) :"
        '
        'EqtImpositiva
        '
        Me.EqtImpositiva.AutoSize = True
        Me.EqtImpositiva.Location = New System.Drawing.Point(24, 248)
        Me.EqtImpositiva.Name = "EqtImpositiva"
        Me.EqtImpositiva.Size = New System.Drawing.Size(126, 13)
        Me.EqtImpositiva.TabIndex = 169
        Me.EqtImpositiva.Text = "Condición impositiva (R) :"
        '
        'EqtVendedor
        '
        Me.EqtVendedor.AutoSize = True
        Me.EqtVendedor.Location = New System.Drawing.Point(24, 216)
        Me.EqtVendedor.Name = "EqtVendedor"
        Me.EqtVendedor.Size = New System.Drawing.Size(152, 13)
        Me.EqtVendedor.TabIndex = 165
        Me.EqtVendedor.Text = "Vendedor predeterminado (R) :"
        '
        'EqtListaPrecio
        '
        Me.EqtListaPrecio.AutoSize = True
        Me.EqtListaPrecio.Location = New System.Drawing.Point(24, 184)
        Me.EqtListaPrecio.Name = "EqtListaPrecio"
        Me.EqtListaPrecio.Size = New System.Drawing.Size(140, 13)
        Me.EqtListaPrecio.TabIndex = 162
        Me.EqtListaPrecio.Text = "Lista de precios predet. (R) :"
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(24, 24)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(109, 13)
        Me.EqtCodigo.TabIndex = 122
        Me.EqtCodigo.Text = "Código alfanumérico :"
        '
        'TexCodigo
        '
        Me.TexCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigo.Location = New System.Drawing.Point(208, 24)
        Me.TexCodigo.MaxLength = 20
        Me.TexCodigo.Name = "TexCodigo"
        Me.TexCodigo.ReadOnly = True
        Me.TexCodigo.Size = New System.Drawing.Size(272, 20)
        Me.TexCodigo.TabIndex = 12
        '
        'CCliente
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(553, 454)
        Me.Controls.Add(Me.OrejaCliente)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtCliente)
        Me.Controls.Add(Me.CmbCliente)
        Me.Name = "CCliente"
        Me.Text = "Consultar cliente"
        Me.OrejaCliente.ResumeLayout(False)
        Me.OrejaClienteParticular.ResumeLayout(False)
        Me.OrejaClienteParticular.PerformLayout()
        Me.DisDatoVariable.ResumeLayout(False)
        Me.OrejaClienteConfiguracion.ResumeLayout(False)
        Me.OrejaClienteConfiguracion.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionCliente As String

    Private Sub CCliente_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(0).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CCliente_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "user")
        ' Manejo de datos combinada
        SeleccionCliente = ""
    End Sub

    Private Sub CCliente_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VCliente")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            SubLimpiarTex()
            CmbCliente.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbCliente.Items.Add(FTbl("NombreCliente").ToString)
            Next
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            EqtDocumento1.Text = FTblGral("NombreDocumento").ToString
            If SeleccionCliente <> "" Then CmbCliente.Text = SeleccionCliente
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaCliente.TabPages.Item(0).Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        For Each c As Control In Me.OrejaCliente.TabPages.Item(1).Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbCliente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCliente.SelectedIndexChanged
        Try
            If CmbCliente.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & CmbCliente.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreCliente").ToString
                TexCodigo.Text = FTbl("CodigoCliente").ToString
                TexDomicilio.Text = FTbl("Domicilio").ToString
                TexLocalidad.Text = FTbl("Localidad").ToString
                TexProvincia.Text = FTbl("Provincia").ToString
                TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
                TexTelefono.Text = FTbl("Telefono").ToString
                TexEmail.Text = FTbl("Email").ToString
                TexPortal.Text = FTbl("Portal").ToString
                TexContacto.Text = FTbl("Contacto").ToString
                TexDocumento1.Text = FTbl("ValorDocumento1").ToString
                TexCalificacion.Text = FTbl("Calificacion").ToString
                TexCredito.Text = FTbl("CreditoMaximo").ToString
                TexTransporte.Text = FTbl("NombreTransporte").ToString
                TexListaPrecio.Text = FTbl("NombreListaPrecio").ToString
                TexVendedor.Text = FTbl("NombreVendedor").ToString
                TexImpositiva.Text = FTbl("NombreCondicionImpositiva").ToString & Separador & FTbl("NombreCortoImpositiva").ToString
                If CBool(FTbl("ActivoSinCredito").ToString) Then
                    TexActivoSinCredito.Text = "Activo sin crédito"
                Else
                    TexActivoSinCredito.Text = "No activo sin crédito"
                End If
                If CBool(FTbl("ClienteBloqueado").ToString) Then
                    TexBloqueo.Text = "Cliente bloqueado"
                Else
                    TexBloqueo.Text = "Cliente no bloqueado"
                End If
                TexCtaCte.Text = FTbl("CuentaCorriente").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionCliente = CmbCliente.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub CmbCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbCliente.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CmbCliente_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbCliente.KeyUp
        Dim Ciclo As Int32
        Try
            If CmbCliente.Text <> "" Then
                ' clientes seleccionados
                SubAbrirTblBD2("SELECT * FROM VCliente WHERE NombreCliente LIKE '%" & CmbCliente.Text & "%'")
            Else
                ' todos los clientes
                SubAbrirTblBD2("SELECT * FROM VCliente")
            End If
            CmbCliente.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbCliente.Items.Add(FTbl2("NombreCliente").ToString)
            Next
            CmbCliente.SelectionStart = CmbCliente.Text.Length
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnValidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnValidar.Click
        SubCUITValido(TexDocumento1.Text)
        'If FnCUITValido(TexDocumento1.Text) Then
        'MessageBox.Show(CmtCUITValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        'Else
        'MessageBox.Show(CmtCUITNoValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End If
    End Sub

End Class
