Public Class CProveedor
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
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents OrejaProveedor As System.Windows.Forms.TabControl
    Friend WithEvents OrejaProveedorDomicilio As System.Windows.Forms.TabPage
    Friend WithEvents OrejaProveedorDato As System.Windows.Forms.TabPage
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Public WithEvents EqtVariable2 As System.Windows.Forms.Label
    Friend WithEvents BtnValidar As System.Windows.Forms.Button
    Friend WithEvents EqtDocumento1 As System.Windows.Forms.Label
    Friend WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    Friend WithEvents EqtImpositiva As System.Windows.Forms.Label
    Friend WithEvents EtiqetaContacto As System.Windows.Forms.Label
    Friend WithEvents EqtCodigo As System.Windows.Forms.Label
    Friend WithEvents TexCodigo As System.Windows.Forms.TextBox
    Friend WithEvents EqtRazonSocial As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtTelefono As System.Windows.Forms.Label
    Friend WithEvents TexTelefono As System.Windows.Forms.TextBox
    Friend WithEvents EtiqetaEmail As System.Windows.Forms.Label
    Friend WithEvents TexEmail As System.Windows.Forms.TextBox
    Friend WithEvents EqtLocalidad As System.Windows.Forms.Label
    Friend WithEvents EqtProvincia As System.Windows.Forms.Label
    Friend WithEvents TexLocalidad As System.Windows.Forms.TextBox
    Friend WithEvents EqtCodigoPostal As System.Windows.Forms.Label
    Friend WithEvents TexCodigoPostal As System.Windows.Forms.TextBox
    Friend WithEvents EqtDomicilio As System.Windows.Forms.Label
    Friend WithEvents TexDomicilio As System.Windows.Forms.TextBox
    Public WithEvents EqtWeb As System.Windows.Forms.Label
    Friend WithEvents CmbProveedor As System.Windows.Forms.ComboBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexContacto As System.Windows.Forms.TextBox
    Friend WithEvents EqtCuenta As System.Windows.Forms.Label
    Friend WithEvents EqtListaPrecio As System.Windows.Forms.Label
    Friend WithEvents EqtTransporte As System.Windows.Forms.Label
    Friend WithEvents TexProveedorBloqueado As System.Windows.Forms.TextBox
    Friend WithEvents TexImpositiva As System.Windows.Forms.TextBox
    Friend WithEvents TexCtaCte As System.Windows.Forms.TextBox
    Friend WithEvents TexListaPrecio As System.Windows.Forms.TextBox
    Friend WithEvents TexTransporte As System.Windows.Forms.TextBox
    Friend WithEvents TexProvincia As System.Windows.Forms.TextBox
    Friend WithEvents TexPortal As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.EqtProveedor = New System.Windows.Forms.Label()
        Me.CmbProveedor = New System.Windows.Forms.ComboBox()
        Me.OrejaProveedor = New System.Windows.Forms.TabControl()
        Me.OrejaProveedorDato = New System.Windows.Forms.TabPage()
        Me.TexTransporte = New System.Windows.Forms.TextBox()
        Me.TexListaPrecio = New System.Windows.Forms.TextBox()
        Me.TexCtaCte = New System.Windows.Forms.TextBox()
        Me.TexImpositiva = New System.Windows.Forms.TextBox()
        Me.TexProveedorBloqueado = New System.Windows.Forms.TextBox()
        Me.EqtTransporte = New System.Windows.Forms.Label()
        Me.EqtListaPrecio = New System.Windows.Forms.Label()
        Me.EqtCuenta = New System.Windows.Forms.Label()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtVariable2 = New System.Windows.Forms.Label()
        Me.BtnValidar = New System.Windows.Forms.Button()
        Me.EqtDocumento1 = New System.Windows.Forms.Label()
        Me.TexDocumento1 = New System.Windows.Forms.TextBox()
        Me.EqtImpositiva = New System.Windows.Forms.Label()
        Me.EtiqetaContacto = New System.Windows.Forms.Label()
        Me.TexContacto = New System.Windows.Forms.TextBox()
        Me.EqtCodigo = New System.Windows.Forms.Label()
        Me.TexCodigo = New System.Windows.Forms.TextBox()
        Me.EqtRazonSocial = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.OrejaProveedorDomicilio = New System.Windows.Forms.TabPage()
        Me.TexPortal = New System.Windows.Forms.TextBox()
        Me.TexProvincia = New System.Windows.Forms.TextBox()
        Me.EqtWeb = New System.Windows.Forms.Label()
        Me.EqtTelefono = New System.Windows.Forms.Label()
        Me.TexTelefono = New System.Windows.Forms.TextBox()
        Me.EtiqetaEmail = New System.Windows.Forms.Label()
        Me.TexEmail = New System.Windows.Forms.TextBox()
        Me.EqtLocalidad = New System.Windows.Forms.Label()
        Me.EqtProvincia = New System.Windows.Forms.Label()
        Me.TexLocalidad = New System.Windows.Forms.TextBox()
        Me.EqtCodigoPostal = New System.Windows.Forms.Label()
        Me.TexCodigoPostal = New System.Windows.Forms.TextBox()
        Me.EqtDomicilio = New System.Windows.Forms.Label()
        Me.TexDomicilio = New System.Windows.Forms.TextBox()
        Me.OrejaProveedor.SuspendLayout()
        Me.OrejaProveedorDato.SuspendLayout()
        Me.OrejaProveedorDomicilio.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 408)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 122
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(168, 408)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(216, 20)
        Me.TexUsuario.TabIndex = 121
        '
        'EqtProveedor
        '
        Me.EqtProveedor.AutoSize = True
        Me.EqtProveedor.Location = New System.Drawing.Point(16, 24)
        Me.EqtProveedor.Name = "EqtProveedor"
        Me.EqtProveedor.Size = New System.Drawing.Size(128, 13)
        Me.EqtProveedor.TabIndex = 125
        Me.EqtProveedor.Text = "Selección del proveedor :"
        '
        'CmbProveedor
        '
        Me.CmbProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProveedor.Location = New System.Drawing.Point(168, 24)
        Me.CmbProveedor.Name = "CmbProveedor"
        Me.CmbProveedor.Size = New System.Drawing.Size(396, 21)
        Me.CmbProveedor.Sorted = True
        Me.CmbProveedor.TabIndex = 0
        '
        'OrejaProveedor
        '
        Me.OrejaProveedor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaProveedor.Controls.Add(Me.OrejaProveedorDato)
        Me.OrejaProveedor.Controls.Add(Me.OrejaProveedorDomicilio)
        Me.OrejaProveedor.Location = New System.Drawing.Point(16, 64)
        Me.OrejaProveedor.Name = "OrejaProveedor"
        Me.OrejaProveedor.SelectedIndex = 0
        Me.OrejaProveedor.Size = New System.Drawing.Size(548, 336)
        Me.OrejaProveedor.TabIndex = 174
        '
        'OrejaProveedorDato
        '
        Me.OrejaProveedorDato.Controls.Add(Me.TexTransporte)
        Me.OrejaProveedorDato.Controls.Add(Me.TexListaPrecio)
        Me.OrejaProveedorDato.Controls.Add(Me.TexCtaCte)
        Me.OrejaProveedorDato.Controls.Add(Me.TexImpositiva)
        Me.OrejaProveedorDato.Controls.Add(Me.TexProveedorBloqueado)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtTransporte)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtListaPrecio)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtCuenta)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtObervacion)
        Me.OrejaProveedorDato.Controls.Add(Me.TexObservacion)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtVariable2)
        Me.OrejaProveedorDato.Controls.Add(Me.BtnValidar)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtDocumento1)
        Me.OrejaProveedorDato.Controls.Add(Me.TexDocumento1)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtImpositiva)
        Me.OrejaProveedorDato.Controls.Add(Me.EtiqetaContacto)
        Me.OrejaProveedorDato.Controls.Add(Me.TexContacto)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtCodigo)
        Me.OrejaProveedorDato.Controls.Add(Me.TexCodigo)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtRazonSocial)
        Me.OrejaProveedorDato.Controls.Add(Me.TexNombre)
        Me.OrejaProveedorDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaProveedorDato.Name = "OrejaProveedorDato"
        Me.OrejaProveedorDato.Size = New System.Drawing.Size(540, 310)
        Me.OrejaProveedorDato.TabIndex = 1
        Me.OrejaProveedorDato.Text = "Datos del proveedor"
        '
        'TexTransporte
        '
        Me.TexTransporte.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTransporte.Location = New System.Drawing.Point(168, 208)
        Me.TexTransporte.MaxLength = 50
        Me.TexTransporte.Name = "TexTransporte"
        Me.TexTransporte.ReadOnly = True
        Me.TexTransporte.Size = New System.Drawing.Size(324, 20)
        Me.TexTransporte.TabIndex = 199
        '
        'TexListaPrecio
        '
        Me.TexListaPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexListaPrecio.Location = New System.Drawing.Point(168, 176)
        Me.TexListaPrecio.MaxLength = 50
        Me.TexListaPrecio.Name = "TexListaPrecio"
        Me.TexListaPrecio.ReadOnly = True
        Me.TexListaPrecio.Size = New System.Drawing.Size(324, 20)
        Me.TexListaPrecio.TabIndex = 198
        '
        'TexCtaCte
        '
        Me.TexCtaCte.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCtaCte.Location = New System.Drawing.Point(168, 145)
        Me.TexCtaCte.MaxLength = 50
        Me.TexCtaCte.Name = "TexCtaCte"
        Me.TexCtaCte.ReadOnly = True
        Me.TexCtaCte.Size = New System.Drawing.Size(324, 20)
        Me.TexCtaCte.TabIndex = 197
        '
        'TexImpositiva
        '
        Me.TexImpositiva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImpositiva.Location = New System.Drawing.Point(168, 112)
        Me.TexImpositiva.MaxLength = 50
        Me.TexImpositiva.Name = "TexImpositiva"
        Me.TexImpositiva.ReadOnly = True
        Me.TexImpositiva.Size = New System.Drawing.Size(324, 20)
        Me.TexImpositiva.TabIndex = 196
        '
        'TexProveedorBloqueado
        '
        Me.TexProveedorBloqueado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProveedorBloqueado.Location = New System.Drawing.Point(344, 48)
        Me.TexProveedorBloqueado.MaxLength = 20
        Me.TexProveedorBloqueado.Name = "TexProveedorBloqueado"
        Me.TexProveedorBloqueado.ReadOnly = True
        Me.TexProveedorBloqueado.Size = New System.Drawing.Size(188, 20)
        Me.TexProveedorBloqueado.TabIndex = 195
        '
        'EqtTransporte
        '
        Me.EqtTransporte.AutoSize = True
        Me.EqtTransporte.Location = New System.Drawing.Point(16, 208)
        Me.EqtTransporte.Name = "EqtTransporte"
        Me.EqtTransporte.Size = New System.Drawing.Size(117, 13)
        Me.EqtTransporte.TabIndex = 194
        Me.EqtTransporte.Text = "Transporte predet. (R) :"
        '
        'EqtListaPrecio
        '
        Me.EqtListaPrecio.AutoSize = True
        Me.EqtListaPrecio.Location = New System.Drawing.Point(16, 176)
        Me.EqtListaPrecio.Name = "EqtListaPrecio"
        Me.EqtListaPrecio.Size = New System.Drawing.Size(140, 13)
        Me.EqtListaPrecio.TabIndex = 192
        Me.EqtListaPrecio.Text = "Lista de precios predet. (R) :"
        '
        'EqtCuenta
        '
        Me.EqtCuenta.AutoSize = True
        Me.EqtCuenta.Location = New System.Drawing.Point(16, 144)
        Me.EqtCuenta.Name = "EqtCuenta"
        Me.EqtCuenta.Size = New System.Drawing.Size(132, 13)
        Me.EqtCuenta.TabIndex = 190
        Me.EqtCuenta.Text = "Condición cta cte predet. :"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 272)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 184
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(104, 272)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(420, 20)
        Me.TexObservacion.TabIndex = 12
        '
        'EqtVariable2
        '
        Me.EqtVariable2.AutoSize = True
        Me.EqtVariable2.BackColor = System.Drawing.SystemColors.Control
        Me.EqtVariable2.Cursor = System.Windows.Forms.Cursors.Default
        Me.EqtVariable2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtVariable2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtVariable2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtVariable2.Location = New System.Drawing.Point(112, 240)
        Me.EqtVariable2.Name = "EqtVariable2"
        Me.EqtVariable2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtVariable2.Size = New System.Drawing.Size(47, 14)
        Me.EqtVariable2.TabIndex = 183
        Me.EqtVariable2.Text = "(V) (R) :"
        '
        'BtnValidar
        '
        Me.BtnValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnValidar.Location = New System.Drawing.Point(436, 240)
        Me.BtnValidar.Name = "BtnValidar"
        Me.BtnValidar.Size = New System.Drawing.Size(88, 24)
        Me.BtnValidar.TabIndex = 11
        Me.BtnValidar.Text = "&Validar C.U.I.T."
        '
        'EqtDocumento1
        '
        Me.EqtDocumento1.AutoSize = True
        Me.EqtDocumento1.Location = New System.Drawing.Point(16, 240)
        Me.EqtDocumento1.Name = "EqtDocumento1"
        Me.EqtDocumento1.Size = New System.Drawing.Size(0, 13)
        Me.EqtDocumento1.TabIndex = 181
        '
        'TexDocumento1
        '
        Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento1.Location = New System.Drawing.Point(168, 240)
        Me.TexDocumento1.MaxLength = 50
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.ReadOnly = True
        Me.TexDocumento1.Size = New System.Drawing.Size(252, 20)
        Me.TexDocumento1.TabIndex = 10
        '
        'EqtImpositiva
        '
        Me.EqtImpositiva.AutoSize = True
        Me.EqtImpositiva.Location = New System.Drawing.Point(16, 112)
        Me.EqtImpositiva.Name = "EqtImpositiva"
        Me.EqtImpositiva.Size = New System.Drawing.Size(126, 13)
        Me.EqtImpositiva.TabIndex = 179
        Me.EqtImpositiva.Text = "Condición impositiva (R) :"
        '
        'EtiqetaContacto
        '
        Me.EtiqetaContacto.AutoSize = True
        Me.EtiqetaContacto.Location = New System.Drawing.Point(16, 80)
        Me.EtiqetaContacto.Name = "EtiqetaContacto"
        Me.EtiqetaContacto.Size = New System.Drawing.Size(56, 13)
        Me.EtiqetaContacto.TabIndex = 178
        Me.EtiqetaContacto.Text = "Contacto :"
        '
        'TexContacto
        '
        Me.TexContacto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexContacto.Location = New System.Drawing.Point(168, 80)
        Me.TexContacto.MaxLength = 50
        Me.TexContacto.Name = "TexContacto"
        Me.TexContacto.ReadOnly = True
        Me.TexContacto.Size = New System.Drawing.Size(324, 20)
        Me.TexContacto.TabIndex = 4
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 48)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(109, 13)
        Me.EqtCodigo.TabIndex = 176
        Me.EqtCodigo.Text = "Código alfanumérico :"
        '
        'TexCodigo
        '
        Me.TexCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigo.Location = New System.Drawing.Point(168, 48)
        Me.TexCodigo.MaxLength = 20
        Me.TexCodigo.Name = "TexCodigo"
        Me.TexCodigo.ReadOnly = True
        Me.TexCodigo.Size = New System.Drawing.Size(212, 20)
        Me.TexCodigo.TabIndex = 2
        '
        'EqtRazonSocial
        '
        Me.EqtRazonSocial.AutoSize = True
        Me.EqtRazonSocial.Location = New System.Drawing.Point(16, 16)
        Me.EqtRazonSocial.Name = "EqtRazonSocial"
        Me.EqtRazonSocial.Size = New System.Drawing.Size(91, 13)
        Me.EqtRazonSocial.TabIndex = 173
        Me.EqtRazonSocial.Text = "Razón social (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(168, 16)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(324, 20)
        Me.TexNombre.TabIndex = 1
        '
        'OrejaProveedorDomicilio
        '
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexPortal)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexProvincia)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtWeb)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtTelefono)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexTelefono)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EtiqetaEmail)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexEmail)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtLocalidad)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtProvincia)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexLocalidad)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtCodigoPostal)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexCodigoPostal)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtDomicilio)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexDomicilio)
        Me.OrejaProveedorDomicilio.Location = New System.Drawing.Point(4, 22)
        Me.OrejaProveedorDomicilio.Name = "OrejaProveedorDomicilio"
        Me.OrejaProveedorDomicilio.Size = New System.Drawing.Size(540, 310)
        Me.OrejaProveedorDomicilio.TabIndex = 0
        Me.OrejaProveedorDomicilio.Text = "Domicilio"
        '
        'TexPortal
        '
        Me.TexPortal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPortal.Location = New System.Drawing.Point(160, 216)
        Me.TexPortal.MaxLength = 50
        Me.TexPortal.Name = "TexPortal"
        Me.TexPortal.ReadOnly = True
        Me.TexPortal.Size = New System.Drawing.Size(292, 20)
        Me.TexPortal.TabIndex = 189
        '
        'TexProvincia
        '
        Me.TexProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProvincia.Location = New System.Drawing.Point(160, 88)
        Me.TexProvincia.MaxLength = 50
        Me.TexProvincia.Name = "TexProvincia"
        Me.TexProvincia.ReadOnly = True
        Me.TexProvincia.Size = New System.Drawing.Size(292, 20)
        Me.TexProvincia.TabIndex = 188
        '
        'EqtWeb
        '
        Me.EqtWeb.AutoSize = True
        Me.EqtWeb.BackColor = System.Drawing.SystemColors.Control
        Me.EqtWeb.Cursor = System.Windows.Forms.Cursors.Default
        Me.EqtWeb.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtWeb.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtWeb.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtWeb.Location = New System.Drawing.Point(16, 216)
        Me.EqtWeb.Name = "EqtWeb"
        Me.EqtWeb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtWeb.Size = New System.Drawing.Size(40, 14)
        Me.EqtWeb.TabIndex = 187
        Me.EqtWeb.Text = "Portal :"
        '
        'EqtTelefono
        '
        Me.EqtTelefono.AutoSize = True
        Me.EqtTelefono.Location = New System.Drawing.Point(16, 152)
        Me.EqtTelefono.Name = "EqtTelefono"
        Me.EqtTelefono.Size = New System.Drawing.Size(55, 13)
        Me.EqtTelefono.TabIndex = 185
        Me.EqtTelefono.Text = "Teléfono :"
        '
        'TexTelefono
        '
        Me.TexTelefono.Location = New System.Drawing.Point(160, 152)
        Me.TexTelefono.MaxLength = 50
        Me.TexTelefono.Name = "TexTelefono"
        Me.TexTelefono.ReadOnly = True
        Me.TexTelefono.Size = New System.Drawing.Size(240, 20)
        Me.TexTelefono.TabIndex = 17
        '
        'EtiqetaEmail
        '
        Me.EtiqetaEmail.AutoSize = True
        Me.EtiqetaEmail.Location = New System.Drawing.Point(16, 184)
        Me.EtiqetaEmail.Name = "EtiqetaEmail"
        Me.EtiqetaEmail.Size = New System.Drawing.Size(41, 13)
        Me.EtiqetaEmail.TabIndex = 183
        Me.EtiqetaEmail.Text = "E-mail :"
        '
        'TexEmail
        '
        Me.TexEmail.Location = New System.Drawing.Point(160, 184)
        Me.TexEmail.MaxLength = 50
        Me.TexEmail.Name = "TexEmail"
        Me.TexEmail.ReadOnly = True
        Me.TexEmail.Size = New System.Drawing.Size(240, 20)
        Me.TexEmail.TabIndex = 18
        '
        'EqtLocalidad
        '
        Me.EqtLocalidad.AutoSize = True
        Me.EqtLocalidad.Location = New System.Drawing.Point(16, 56)
        Me.EqtLocalidad.Name = "EqtLocalidad"
        Me.EqtLocalidad.Size = New System.Drawing.Size(76, 13)
        Me.EqtLocalidad.TabIndex = 181
        Me.EqtLocalidad.Text = "Localidad (R) :"
        '
        'EqtProvincia
        '
        Me.EqtProvincia.AutoSize = True
        Me.EqtProvincia.Location = New System.Drawing.Point(16, 88)
        Me.EqtProvincia.Name = "EqtProvincia"
        Me.EqtProvincia.Size = New System.Drawing.Size(74, 13)
        Me.EqtProvincia.TabIndex = 179
        Me.EqtProvincia.Text = "Provincia (R) :"
        '
        'TexLocalidad
        '
        Me.TexLocalidad.Location = New System.Drawing.Point(160, 56)
        Me.TexLocalidad.MaxLength = 50
        Me.TexLocalidad.Name = "TexLocalidad"
        Me.TexLocalidad.ReadOnly = True
        Me.TexLocalidad.Size = New System.Drawing.Size(240, 20)
        Me.TexLocalidad.TabIndex = 14
        '
        'EqtCodigoPostal
        '
        Me.EqtCodigoPostal.AutoSize = True
        Me.EqtCodigoPostal.Location = New System.Drawing.Point(16, 120)
        Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
        Me.EqtCodigoPostal.Size = New System.Drawing.Size(77, 13)
        Me.EqtCodigoPostal.TabIndex = 177
        Me.EqtCodigoPostal.Text = "Código postal :"
        '
        'TexCodigoPostal
        '
        Me.TexCodigoPostal.Location = New System.Drawing.Point(160, 120)
        Me.TexCodigoPostal.MaxLength = 10
        Me.TexCodigoPostal.Name = "TexCodigoPostal"
        Me.TexCodigoPostal.ReadOnly = True
        Me.TexCodigoPostal.Size = New System.Drawing.Size(136, 20)
        Me.TexCodigoPostal.TabIndex = 16
        '
        'EqtDomicilio
        '
        Me.EqtDomicilio.AutoSize = True
        Me.EqtDomicilio.Location = New System.Drawing.Point(16, 24)
        Me.EqtDomicilio.Name = "EqtDomicilio"
        Me.EqtDomicilio.Size = New System.Drawing.Size(72, 13)
        Me.EqtDomicilio.TabIndex = 175
        Me.EqtDomicilio.Text = "Domicilio (R) :"
        '
        'TexDomicilio
        '
        Me.TexDomicilio.Location = New System.Drawing.Point(160, 24)
        Me.TexDomicilio.MaxLength = 50
        Me.TexDomicilio.Name = "TexDomicilio"
        Me.TexDomicilio.ReadOnly = True
        Me.TexDomicilio.Size = New System.Drawing.Size(240, 20)
        Me.TexDomicilio.TabIndex = 13
        '
        'CProveedor
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(576, 438)
        Me.Controls.Add(Me.OrejaProveedor)
        Me.Controls.Add(Me.EqtProveedor)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbProveedor)
        Me.Name = "CProveedor"
        Me.Text = "Consultar proveedor"
        Me.OrejaProveedor.ResumeLayout(False)
        Me.OrejaProveedorDato.ResumeLayout(False)
        Me.OrejaProveedorDato.PerformLayout()
        Me.OrejaProveedorDomicilio.ResumeLayout(False)
        Me.OrejaProveedorDomicilio.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

  Dim SeleccionProveedor As String

  Private Sub CProveedor_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "BeBox Watcher")
    ' Manejo de datos combinada
    SeleccionProveedor = ""
  End Sub

  Private Sub CProveedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try

      If VentaTec.TmrBloqueo.Enabled Then
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Start()
      End If

      SubAbrirTblBD("SELECT * FROM VProveedor")
      SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
      SubLimpiarTex()
      CmbProveedor.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        If Not (FTbl("NombreProveedor").ToString = SinProveedor Or FTbl("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl("NombreProveedor").ToString)
      Next
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      EqtDocumento1.Text = FTblGral("NombreDocumento").ToString
      If SeleccionProveedor <> "" Then CmbProveedor.Text = SeleccionProveedor
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbProveedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProveedor.SelectedIndexChanged
    Try
      If CmbProveedor.Text <> "" Then
        Cursor = Cursors.WaitCursor
        SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & CmbProveedor.Text & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        TexNombre.Text = FTbl("NombreProveedor").ToString
        TexCodigo.Text = FTbl("CodigoProveedor").ToString
        TexDomicilio.Text = FTbl("Domicilio").ToString
        TexLocalidad.Text = FTbl("Localidad").ToString
        TexProvincia.Text = FTbl("Provincia").ToString
        TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
        TexTelefono.Text = FTbl("Telefono").ToString
        TexEmail.Text = FTbl("Email").ToString
        TexPortal.Text = FTbl("Portal").ToString
        TexContacto.Text = FTbl("Contacto").ToString
        TexDocumento1.Text = FTbl("ValorDocumento1").ToString
        TexImpositiva.Text = FTbl("NombreCondicionImpositiva").ToString & Separador & FTbl("NombreCortoImpositiva").ToString
        TexCtaCte.Text = FTbl("CuentaCorriente").ToString
        TexListaPrecio.Text = FTbl("NombreListaPrecio").ToString
        TexTransporte.Text = FTbl("NombreTransporte").ToString
        If CBool(FTbl("Bloqueado").ToString) Then
          TexProveedorBloqueado.Text = "Proveedor bloqueado"
        Else
          TexProveedorBloqueado.Text = "Proveedor no bloqueado"
        End If
        TexObservacion.Text = FTbl("Observacion").ToString
        TexUsuario.Text = FTbl("Usuario").ToString
        Cursor = Cursors.Default
      End If
      ' Indicar selección
      SeleccionProveedor = CmbProveedor.Text
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.OrejaProveedor.TabPages.Item(0).Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    For Each c As Control In Me.OrejaProveedor.TabPages.Item(1).Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    TexUsuario.Text = ""
  End Sub

  Private Sub CmbProveedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbProveedor.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub CProveedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub CmbProveedor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProveedor.KeyUp
    Dim Ciclo As Int32
    Try
      If CmbProveedor.Text <> "" Then
        ' proveedores selección
        SubAbrirTblBD2("SELECT * FROM VProveedor WHERE NombreProveedor LIKE '%" & CmbProveedor.Text & "%'")
      Else
        ' todos los proveedores
        SubAbrirTblBD2("SELECT * FROM VProveedor")
      End If
      CmbProveedor.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
      Next
      CmbProveedor.SelectionStart = CmbProveedor.Text.Length
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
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

  Private Sub CProveedor_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(3).MenuItems(0).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

End Class
