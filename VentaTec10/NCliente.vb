Public Class NCliente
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
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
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
    Public WithEvents CmbProvincia As System.Windows.Forms.ComboBox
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
    Friend WithEvents CmbTransporte As System.Windows.Forms.ComboBox
    Public WithEvents CmbImpositiva As System.Windows.Forms.ComboBox
    Public WithEvents CmbVendedor As System.Windows.Forms.ComboBox
    Friend WithEvents CmbListaPrecio As System.Windows.Forms.ComboBox
    Friend WithEvents EtiqetaEmail As System.Windows.Forms.Label
    Friend WithEvents TexEmail As System.Windows.Forms.TextBox
    Friend WithEvents EqtTelefono As System.Windows.Forms.Label
    Friend WithEvents TexTelefono As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtContacto As System.Windows.Forms.Label
    Friend WithEvents TexContacto As System.Windows.Forms.TextBox
    Public WithEvents EqtWeb As System.Windows.Forms.Label
    Friend WithEvents EqtCuenta As System.Windows.Forms.Label
    Friend WithEvents CmbCuenta As System.Windows.Forms.ComboBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents TexPortal As System.Windows.Forms.TextBox
    Public WithEvents CmbCalificacion As System.Windows.Forms.ComboBox
    Friend WithEvents CheckClienteBloqueado As System.Windows.Forms.CheckBox
    Friend WithEvents CheckActivoSinCredito As System.Windows.Forms.CheckBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents BtnTransproteRapido As System.Windows.Forms.Button
    Friend WithEvents BtnListaPrecioRapido As System.Windows.Forms.Button
    Friend WithEvents BtnVendedorRapido As System.Windows.Forms.Button
    Friend WithEvents BtnImpositivaRapido As System.Windows.Forms.Button
    Friend WithEvents DisDatoVariable As System.Windows.Forms.GroupBox
    Friend WithEvents EqtDatoVariable As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.BtnEliminar = New System.Windows.Forms.Button()
    Me.BtnNuevo = New System.Windows.Forms.Button()
    Me.BtnModificar = New System.Windows.Forms.Button()
    Me.Imagen4 = New System.Windows.Forms.PictureBox()
    Me.Imagen3 = New System.Windows.Forms.PictureBox()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.EqtCliente = New System.Windows.Forms.Label()
    Me.CmbCliente = New System.Windows.Forms.ComboBox()
    Me.EqtUsuario = New System.Windows.Forms.Label()
    Me.TexUsuario = New System.Windows.Forms.TextBox()
    Me.OrejaCliente = New System.Windows.Forms.TabControl()
    Me.OrejaClienteParticular = New System.Windows.Forms.TabPage()
    Me.DisDatoVariable = New System.Windows.Forms.GroupBox()
    Me.EqtDatoVariable = New System.Windows.Forms.Label()
    Me.TexPortal = New System.Windows.Forms.TextBox()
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
    Me.CmbProvincia = New System.Windows.Forms.ComboBox()
    Me.OrejaClienteConfiguracion = New System.Windows.Forms.TabPage()
    Me.BtnImpositivaRapido = New System.Windows.Forms.Button()
    Me.BtnVendedorRapido = New System.Windows.Forms.Button()
    Me.BtnListaPrecioRapido = New System.Windows.Forms.Button()
    Me.BtnTransproteRapido = New System.Windows.Forms.Button()
    Me.EqtCuenta = New System.Windows.Forms.Label()
    Me.CmbCuenta = New System.Windows.Forms.ComboBox()
    Me.EqtObervacion = New System.Windows.Forms.Label()
    Me.TexObservacion = New System.Windows.Forms.TextBox()
    Me.EqtCalificacion = New System.Windows.Forms.Label()
    Me.EqtCredito = New System.Windows.Forms.Label()
    Me.TexCredito = New System.Windows.Forms.TextBox()
    Me.EqtTransporte = New System.Windows.Forms.Label()
    Me.EqtImpositiva = New System.Windows.Forms.Label()
    Me.EqtVendedor = New System.Windows.Forms.Label()
    Me.EqtListaPrecio = New System.Windows.Forms.Label()
    Me.CheckActivoSinCredito = New System.Windows.Forms.CheckBox()
    Me.CmbCalificacion = New System.Windows.Forms.ComboBox()
    Me.CmbTransporte = New System.Windows.Forms.ComboBox()
    Me.CmbImpositiva = New System.Windows.Forms.ComboBox()
    Me.CmbVendedor = New System.Windows.Forms.ComboBox()
    Me.CheckClienteBloqueado = New System.Windows.Forms.CheckBox()
    Me.CmbListaPrecio = New System.Windows.Forms.ComboBox()
    Me.EqtCodigo = New System.Windows.Forms.Label()
    Me.TexCodigo = New System.Windows.Forms.TextBox()
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.OrejaCliente.SuspendLayout()
    Me.OrejaClienteParticular.SuspendLayout()
    Me.DisDatoVariable.SuspendLayout()
    Me.OrejaClienteConfiguracion.SuspendLayout()
    Me.SuspendLayout()
    '
    'BtnEliminar
    '
    Me.BtnEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnEliminar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnEliminar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnEliminar.Enabled = False
    Me.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnEliminar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnEliminar.Location = New System.Drawing.Point(536, 256)
    Me.BtnEliminar.Name = "BtnEliminar"
    Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnEliminar.Size = New System.Drawing.Size(104, 24)
    Me.BtnEliminar.TabIndex = 25
    Me.BtnEliminar.Text = "&Eliminar datos"
    Me.BtnEliminar.UseVisualStyleBackColor = False
    '
    'BtnNuevo
    '
    Me.BtnNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnNuevo.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNuevo.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNuevo.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNuevo.Location = New System.Drawing.Point(536, 176)
    Me.BtnNuevo.Name = "BtnNuevo"
    Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNuevo.Size = New System.Drawing.Size(104, 24)
    Me.BtnNuevo.TabIndex = 24
    Me.BtnNuevo.Text = "&Alta de datos"
    Me.BtnNuevo.UseVisualStyleBackColor = False
    '
    'BtnModificar
    '
    Me.BtnModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnModificar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnModificar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnModificar.Enabled = False
    Me.BtnModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnModificar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnModificar.Location = New System.Drawing.Point(536, 56)
    Me.BtnModificar.Name = "BtnModificar"
    Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
    Me.BtnModificar.TabIndex = 23
    Me.BtnModificar.Text = "&Modificar datos"
    Me.BtnModificar.UseVisualStyleBackColor = False
    '
    'Imagen4
    '
    Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen4.Location = New System.Drawing.Point(576, 216)
    Me.Imagen4.Name = "Imagen4"
    Me.Imagen4.Size = New System.Drawing.Size(32, 32)
    Me.Imagen4.TabIndex = 80
    Me.Imagen4.TabStop = False
    '
    'Imagen3
    '
    Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen3.Location = New System.Drawing.Point(576, 136)
    Me.Imagen3.Name = "Imagen3"
    Me.Imagen3.Size = New System.Drawing.Size(32, 32)
    Me.Imagen3.TabIndex = 81
    Me.Imagen3.TabStop = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(576, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 82
    Me.Imagen1.TabStop = False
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
    Me.CmbCliente.Size = New System.Drawing.Size(384, 21)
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
    Me.OrejaCliente.Size = New System.Drawing.Size(504, 368)
    Me.OrejaCliente.TabIndex = 161
    '
    'OrejaClienteParticular
    '
    Me.OrejaClienteParticular.Controls.Add(Me.DisDatoVariable)
    Me.OrejaClienteParticular.Controls.Add(Me.TexPortal)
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
    Me.OrejaClienteParticular.Controls.Add(Me.CmbProvincia)
    Me.OrejaClienteParticular.Location = New System.Drawing.Point(4, 22)
    Me.OrejaClienteParticular.Name = "OrejaClienteParticular"
    Me.OrejaClienteParticular.Size = New System.Drawing.Size(496, 342)
    Me.OrejaClienteParticular.TabIndex = 0
    Me.OrejaClienteParticular.Text = "Datos particulares"
    '
    'DisDatoVariable
    '
    Me.DisDatoVariable.Controls.Add(Me.EqtDatoVariable)
    Me.DisDatoVariable.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisDatoVariable.Location = New System.Drawing.Point(384, 168)
    Me.DisDatoVariable.Name = "DisDatoVariable"
    Me.DisDatoVariable.Size = New System.Drawing.Size(96, 120)
    Me.DisDatoVariable.TabIndex = 192
    Me.DisDatoVariable.TabStop = False
    '
    'EqtDatoVariable
    '
    Me.EqtDatoVariable.Location = New System.Drawing.Point(8, 16)
    Me.EqtDatoVariable.Name = "EqtDatoVariable"
    Me.EqtDatoVariable.Size = New System.Drawing.Size(80, 96)
    Me.EqtDatoVariable.TabIndex = 0
    Me.EqtDatoVariable.Text = "Los datos con (V) pueden cambiar su nombre. Los datos con (R) son requeridos."
    '
    'TexPortal
    '
    Me.TexPortal.AcceptsReturn = True
    Me.TexPortal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexPortal.BackColor = System.Drawing.SystemColors.Window
    Me.TexPortal.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexPortal.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexPortal.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexPortal.Location = New System.Drawing.Point(152, 240)
    Me.TexPortal.MaxLength = 50
    Me.TexPortal.Name = "TexPortal"
    Me.TexPortal.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexPortal.Size = New System.Drawing.Size(224, 20)
    Me.TexPortal.TabIndex = 8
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
    Me.TexTelefono.Size = New System.Drawing.Size(224, 20)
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
    Me.TexEmail.Size = New System.Drawing.Size(224, 20)
    Me.TexEmail.TabIndex = 7
    '
    'BtnValidar
    '
    Me.BtnValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnValidar.Location = New System.Drawing.Point(384, 304)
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
    Me.TexDocumento1.Size = New System.Drawing.Size(224, 20)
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
    Me.TexContacto.Size = New System.Drawing.Size(224, 20)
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
    Me.TexLocalidad.Size = New System.Drawing.Size(224, 20)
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
    Me.TexCodigoPostal.Size = New System.Drawing.Size(96, 20)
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
    Me.TexDomicilio.Size = New System.Drawing.Size(224, 20)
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
    Me.TexNombre.Size = New System.Drawing.Size(224, 20)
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
    'CmbProvincia
    '
    Me.CmbProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbProvincia.BackColor = System.Drawing.SystemColors.Window
    Me.CmbProvincia.Cursor = System.Windows.Forms.Cursors.Default
    Me.CmbProvincia.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.CmbProvincia.ForeColor = System.Drawing.SystemColors.WindowText
    Me.CmbProvincia.ItemHeight = 14
    Me.CmbProvincia.Location = New System.Drawing.Point(152, 112)
    Me.CmbProvincia.Name = "CmbProvincia"
    Me.CmbProvincia.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.CmbProvincia.Size = New System.Drawing.Size(225, 22)
    Me.CmbProvincia.Sorted = True
    Me.CmbProvincia.TabIndex = 4
    '
    'OrejaClienteConfiguracion
    '
    Me.OrejaClienteConfiguracion.Controls.Add(Me.BtnImpositivaRapido)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.BtnVendedorRapido)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.BtnListaPrecioRapido)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.BtnTransproteRapido)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCuenta)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CmbCuenta)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtObervacion)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.TexObservacion)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCalificacion)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCredito)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.TexCredito)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtTransporte)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtImpositiva)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtVendedor)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtListaPrecio)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CheckActivoSinCredito)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CmbCalificacion)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CmbTransporte)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CmbImpositiva)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CmbVendedor)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CheckClienteBloqueado)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.CmbListaPrecio)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.EqtCodigo)
    Me.OrejaClienteConfiguracion.Controls.Add(Me.TexCodigo)
    Me.OrejaClienteConfiguracion.Location = New System.Drawing.Point(4, 22)
    Me.OrejaClienteConfiguracion.Name = "OrejaClienteConfiguracion"
    Me.OrejaClienteConfiguracion.Size = New System.Drawing.Size(496, 342)
    Me.OrejaClienteConfiguracion.TabIndex = 1
    Me.OrejaClienteConfiguracion.Text = "Datos de configuración"
    '
    'BtnImpositivaRapido
    '
    Me.BtnImpositivaRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnImpositivaRapido.Location = New System.Drawing.Point(176, 247)
    Me.BtnImpositivaRapido.Name = "BtnImpositivaRapido"
    Me.BtnImpositivaRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnImpositivaRapido.TabIndex = 185
    Me.BtnImpositivaRapido.Text = ">"
    '
    'BtnVendedorRapido
    '
    Me.BtnVendedorRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnVendedorRapido.Location = New System.Drawing.Point(176, 215)
    Me.BtnVendedorRapido.Name = "BtnVendedorRapido"
    Me.BtnVendedorRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnVendedorRapido.TabIndex = 184
    Me.BtnVendedorRapido.Text = ">"
    '
    'BtnListaPrecioRapido
    '
    Me.BtnListaPrecioRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnListaPrecioRapido.Location = New System.Drawing.Point(176, 183)
    Me.BtnListaPrecioRapido.Name = "BtnListaPrecioRapido"
    Me.BtnListaPrecioRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnListaPrecioRapido.TabIndex = 183
    Me.BtnListaPrecioRapido.Text = ">"
    '
    'BtnTransproteRapido
    '
    Me.BtnTransproteRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnTransproteRapido.Location = New System.Drawing.Point(176, 151)
    Me.BtnTransproteRapido.Name = "BtnTransproteRapido"
    Me.BtnTransproteRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnTransproteRapido.TabIndex = 182
    Me.BtnTransproteRapido.Text = ">"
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
    'CmbCuenta
    '
    Me.CmbCuenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbCuenta.Items.AddRange(New Object() {"Anticipo", "Anticipo, 30 días", "Contado", "Tarjeta de crédito", "7 días", "10 días", "15 días", "30 días", "30 60 días", "30 60 90 días", "30 60 90 120 días", "60 días", "60 90 días", "60 90 120 días", "90 días", "90 120 días", "120 días"})
    Me.CmbCuenta.Location = New System.Drawing.Point(208, 120)
    Me.CmbCuenta.Name = "CmbCuenta"
    Me.CmbCuenta.Size = New System.Drawing.Size(272, 21)
    Me.CmbCuenta.TabIndex = 15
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
    Me.TexCredito.Size = New System.Drawing.Size(272, 20)
    Me.TexCredito.TabIndex = 13
    '
    'EqtTransporte
    '
    Me.EqtTransporte.AutoSize = True
    Me.EqtTransporte.Location = New System.Drawing.Point(24, 152)
    Me.EqtTransporte.Name = "EqtTransporte"
    Me.EqtTransporte.Size = New System.Drawing.Size(117, 13)
    Me.EqtTransporte.TabIndex = 172
    Me.EqtTransporte.Text = "Transporte predet. (R) :"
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
    Me.EqtVendedor.Size = New System.Drawing.Size(112, 13)
    Me.EqtVendedor.TabIndex = 165
    Me.EqtVendedor.Text = "Vendedor predet. (R) :"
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
    'CheckActivoSinCredito
    '
    Me.CheckActivoSinCredito.Checked = True
    Me.CheckActivoSinCredito.CheckState = System.Windows.Forms.CheckState.Checked
    Me.CheckActivoSinCredito.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.CheckActivoSinCredito.Location = New System.Drawing.Point(32, 312)
    Me.CheckActivoSinCredito.Name = "CheckActivoSinCredito"
    Me.CheckActivoSinCredito.Size = New System.Drawing.Size(128, 16)
    Me.CheckActivoSinCredito.TabIndex = 21
    Me.CheckActivoSinCredito.Text = "&Activo sin crédito"
    '
    'CmbCalificacion
    '
    Me.CmbCalificacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbCalificacion.BackColor = System.Drawing.SystemColors.Window
    Me.CmbCalificacion.Cursor = System.Windows.Forms.Cursors.Default
    Me.CmbCalificacion.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.CmbCalificacion.ForeColor = System.Drawing.SystemColors.WindowText
    Me.CmbCalificacion.Items.AddRange(New Object() {"Bueno", "Excelente", "Muy bueno", "Regular", "Problemático", "Malo"})
    Me.CmbCalificacion.Location = New System.Drawing.Point(208, 88)
    Me.CmbCalificacion.Name = "CmbCalificacion"
    Me.CmbCalificacion.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.CmbCalificacion.Size = New System.Drawing.Size(272, 22)
    Me.CmbCalificacion.TabIndex = 14
    '
    'CmbTransporte
    '
    Me.CmbTransporte.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbTransporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbTransporte.Location = New System.Drawing.Point(208, 152)
    Me.CmbTransporte.Name = "CmbTransporte"
    Me.CmbTransporte.Size = New System.Drawing.Size(272, 21)
    Me.CmbTransporte.Sorted = True
    Me.CmbTransporte.TabIndex = 16
    '
    'CmbImpositiva
    '
    Me.CmbImpositiva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbImpositiva.BackColor = System.Drawing.SystemColors.Window
    Me.CmbImpositiva.Cursor = System.Windows.Forms.Cursors.Default
    Me.CmbImpositiva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbImpositiva.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.CmbImpositiva.ForeColor = System.Drawing.SystemColors.WindowText
    Me.CmbImpositiva.Location = New System.Drawing.Point(208, 248)
    Me.CmbImpositiva.Name = "CmbImpositiva"
    Me.CmbImpositiva.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.CmbImpositiva.Size = New System.Drawing.Size(272, 22)
    Me.CmbImpositiva.Sorted = True
    Me.CmbImpositiva.TabIndex = 19
    '
    'CmbVendedor
    '
    Me.CmbVendedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbVendedor.BackColor = System.Drawing.SystemColors.Window
    Me.CmbVendedor.Cursor = System.Windows.Forms.Cursors.Default
    Me.CmbVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbVendedor.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.CmbVendedor.ForeColor = System.Drawing.SystemColors.WindowText
    Me.CmbVendedor.Location = New System.Drawing.Point(208, 216)
    Me.CmbVendedor.Name = "CmbVendedor"
    Me.CmbVendedor.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.CmbVendedor.Size = New System.Drawing.Size(272, 22)
    Me.CmbVendedor.Sorted = True
    Me.CmbVendedor.TabIndex = 18
    '
    'CheckClienteBloqueado
    '
    Me.CheckClienteBloqueado.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.CheckClienteBloqueado.Location = New System.Drawing.Point(200, 312)
    Me.CheckClienteBloqueado.Name = "CheckClienteBloqueado"
    Me.CheckClienteBloqueado.Size = New System.Drawing.Size(128, 16)
    Me.CheckClienteBloqueado.TabIndex = 22
    Me.CheckClienteBloqueado.Text = "Cliente &bloqueado"
    '
    'CmbListaPrecio
    '
    Me.CmbListaPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbListaPrecio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbListaPrecio.Location = New System.Drawing.Point(208, 184)
    Me.CmbListaPrecio.Name = "CmbListaPrecio"
    Me.CmbListaPrecio.Size = New System.Drawing.Size(272, 21)
    Me.CmbListaPrecio.Sorted = True
    Me.CmbListaPrecio.TabIndex = 17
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
    Me.TexCodigo.Size = New System.Drawing.Size(272, 20)
    Me.TexCodigo.TabIndex = 12
    '
    'NCliente
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(656, 454)
    Me.Controls.Add(Me.OrejaCliente)
    Me.Controls.Add(Me.EqtUsuario)
    Me.Controls.Add(Me.TexUsuario)
    Me.Controls.Add(Me.EqtCliente)
    Me.Controls.Add(Me.CmbCliente)
    Me.Controls.Add(Me.BtnEliminar)
    Me.Controls.Add(Me.BtnNuevo)
    Me.Controls.Add(Me.BtnModificar)
    Me.Controls.Add(Me.Imagen4)
    Me.Controls.Add(Me.Imagen3)
    Me.Controls.Add(Me.Imagen1)
    Me.MaximizeBox = False
    Me.Name = "NCliente"
    Me.Text = "Nuevo/Modificar/Eliminar cliente"
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NCliente_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = True
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                Exit Sub
            End If
        End If
        Me.Visible = False
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(0).MenuItems(1).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnNCliente.Enabled = True
        SubLimpiarTex()
    End Sub

    Private Sub NCliente_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' combinada de provincias
        SubCargaCmb("Provincia", CmbProvincia)
        ' Icono ventana
        SubIconVentana(Me, "user")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionCliente = ""
    End Sub

    Private Sub TexCredito_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexCredito.KeyPress
        SubCondicionNumeroReal(TexCredito, e.KeyChar)
    End Sub

    Private Sub NCliente_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VCliente")
            SubAbrirTblBD2("SELECT * FROM VTransporte")
            SubAbrirTblBD3("SELECT * FROM VVendedor")
            SubAbrirTblBD4("SELECT * FROM VListaPrecio")
            SubAbrirTblBD5("SELECT * FROM VCondicionImpositiva")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada cliente
            CmbCliente.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbCliente.Items.Add(FTbl("NombreCliente").ToString)
            Next
            ' combinada transportista
            CmbTransporte.Items.Clear()
            ' ATENCION: EL DATO SE INGRESA DESDE LA BASE DE DATOS
            'CmbTransporte.Items.Add("Sin transporte")
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbTransporte.Items.Add(FTbl2("NombreTransporte").ToString)
            Next
            ' combinada vendedor
            CmbVendedor.Items.Clear()
            ' ATENCION: EL DATO SE INGRESA DESDE LA BASE DE DATOS
            'CmbVendedor.Items.Add("Sin vendedor")
            For Ciclo = 0 To TTbl3.Rows.Count - 1
                Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                CmbVendedor.Items.Add(FTbl3("NombreVendedor").ToString)
            Next
            ' combinada de lista de precios
            CmbListaPrecio.Items.Clear()
            ' ATENCION: EL DATO SE INGRESA DESDE LA BASE DE DATOS
            'CmbListaPrecio.Items.Add("Lista de precios por cliente")
            For Ciclo = 0 To TTbl4.Rows.Count - 1
                Dim FTbl4 As DataRow = TTbl4.Rows(Ciclo)
                CmbListaPrecio.Items.Add(FTbl4("NombreListaPrecio").ToString)
            Next
            ' combinada impositiva
            CmbImpositiva.Items.Clear()
            For Ciclo = 0 To TTbl5.Rows.Count - 1
                Dim FTbl5 As DataRow = TTbl5.Rows(Ciclo)
                CmbImpositiva.Items.Add(FTbl5("NombreCondicionImpositiva").ToString & Separador & FTbl5("NombreCorto").ToString)
            Next
            ' documento
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            EqtDocumento1.Text = FTblGral("NombreDocumento").ToString
            If SeleccionCliente <> "" Then
                CambioInterno = True
                CmbCliente.Text = SeleccionCliente
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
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
        CmbCliente.SelectedIndex = -1
        CmbTransporte.SelectedIndex = -1
        CmbVendedor.SelectedIndex = -1
        CmbCuenta.SelectedIndex = -1
        CmbProvincia.SelectedIndex = -1
        CmbListaPrecio.SelectedIndex = -1
        CmbCalificacion.SelectedIndex = -1
        CmbImpositiva.SelectedIndex = -1
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbCliente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCliente.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            If CmbCliente.Text <> "" And Not CambioInterno Then
                ' Verifcar que no haya datos sin registrar
                If DatosNoGuardados Then
                    If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                        Continuar = False
                    Else
                        Continuar = True
                    End If
                End If
                If Continuar Then
                    ' Al no querer salvar los cambios, traemos la nueva informacion
                    Cursor = Cursors.WaitCursor
                    ' Abrir tabla
                    SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & CmbCliente.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    TexNombre.Text = FTbl("NombreCliente").ToString
                    TexCodigo.Text = FTbl("CodigoCliente").ToString
                    TexDomicilio.Text = FTbl("Domicilio").ToString
                    TexLocalidad.Text = FTbl("Localidad").ToString
                    CmbProvincia.Text = FTbl("Provincia").ToString
                    TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
                    TexTelefono.Text = FTbl("Telefono").ToString
                    TexEmail.Text = FTbl("Email").ToString
                    TexPortal.Text = FTbl("Portal").ToString
                    TexContacto.Text = FTbl("Contacto").ToString
                    TexDocumento1.Text = FTbl("ValorDocumento1").ToString
                    CmbCalificacion.Text = FTbl("Calificacion").ToString
                    TexCredito.Text = FTbl("CreditoMaximo").ToString
                    CmbTransporte.Text = FTbl("NombreTransporte").ToString
                    CmbListaPrecio.Text = FTbl("NombreListaPrecio").ToString
                    CmbVendedor.Text = FTbl("NombreVendedor").ToString
                    CmbImpositiva.Text = FTbl("NombreCondicionImpositiva").ToString & Separador & FTbl("NombreCortoImpositiva").ToString

                    'If CBool(FTbl("ActivoSinCredito").ToString) Then
                    'CheckActivoSinCredito.Checked = True
                    'Else
                    'CheckActivoSinCredito.Checked = False
                    'End If
                    CheckActivoSinCredito.Checked = CBool(FTbl("ActivoSinCredito").ToString)

                    'If CBool(FTbl("ClienteBloqueado").ToString) Then
                    'CheckClienteBloqueado.Checked = True
                    'Else
                    'CheckClienteBloqueado.Checked = False
                    'End If
                    CheckClienteBloqueado.Checked = CBool(FTbl("ClienteBloqueado").ToString)

                    CmbCuenta.Text = FTbl("CuentaCorriente").ToString
                    TexObservacion.Text = FTbl("Observacion").ToString
                    TexUsuario.Text = FTbl("Usuario").ToString
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                    ' Llevar foco a caja de texto
                    TexNombre.Focus()
                    Cursor = Cursors.Default
                End If
            End If
            ' Activar botón modificar en caso de haber algo seleccionado
            If CmbCliente.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionCliente = CmbCliente.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub TexLocalidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexLocalidad.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexTelefono_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexTelefono.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexContacto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexContacto.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbProvincia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProvincia.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexWeb_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexPortal.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDocumento1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDocumento1.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexEmail.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexCodigoPostal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigoPostal.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDomicilio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDomicilio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbListaPrecio_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbListaPrecio.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbVendedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbVendedor.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbImpositiva_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpositiva.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbCuenta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbCuenta.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbCalificación_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbCalificacion.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

  Private Sub ChcBloquear_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckClienteBloqueado.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub ChcCreditoSuperado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckActivoSinCredito.CheckedChanged
    DatosNoGuardados = True
  End Sub

    Private Sub CmbTransporte_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbTransporte.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexCredito_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCredito.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigo.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
            If CmbCliente.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del cliente " & StrConv(CmbCliente.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & CmbCliente.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' ATENCION: ANTES DE BORRAR EL REGISTRO, VERIFICAR SI FUE USADO PARA EMISION COMPROBANTES, EN EL CASO DE SER USADO NO BORRAR
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & CmbCliente.Text & "'")
                    SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProducto WHERE ClienteProveedor = '" & CmbCliente.Text & "'")
                    If TTblRgt.Rows.Count = 0 And TTblRgt2.Rows.Count = 0 Then
                        ' Eliminar registro ya que no tiene comprobantes emitidos
                        FTbl.Delete()
                        BDTbl.Update(TTbl)
                        TTbl.AcceptChanges()
                        ' Borrar registro en pantalla
                        SubLimpiarTex()
                        ' Borrar el cliente en la combinada
                        CmbCliente.Items.Remove(CmbCliente.Text)
                        ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
                        '' Indicar que fue con éxito
                        'MessageBox.Show(CmtEliminado, CmtTituloMensaje, _
                        '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        ' Deshabilitar la funcion no guardados
                        DatosNoGuardados = False
                    End If
                Else
                    MessageBox.Show(CmtNoPosibleBorrar, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

  Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
    Dim Continuar As Boolean = True
    Try
      ' Si la combinada de seleccion de cliente no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      ' Saber también si está configurado preguntar
      If CmbCliente.Text <> "" And PreguntarCrearModificar Then
        ' La combinada no está vacía y configurado para preguntar
        If MessageBox.Show(CmtPreguntaCrear, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          Continuar = True
        Else
          Continuar = False
        End If
      End If
      ' Si el usuario decidió continuar, se sigue con el proceso
      If Continuar Then
        Cursor = Cursors.WaitCursor
        ' Abrir tabla
        SubAbrirTblBD("SELECT * FROM VCliente")
        Dim FNTbl As DataRow = TTbl.NewRow()
        ' ATENCION: 06/04/2010 VERIFICAR QUE NO SE REPITA CODIGO POR VB Y NO BD YA QUE NO PERMITE VALOR VACIO
        SubAbrirTblBD2("SELECT * FROM VCliente WHERE CodigoCliente = '" & TexCodigo.Text & "' AND NombreCliente <> '" & TexNombre.Text & "'")
        'Dim FTbl2 As DataRow = TTbl2.Rows(0)
        If TTbl2.Rows.Count = 0 Then
          'If CBool(Err.Number) Then
          Err.Clear()
          FNTbl("NombreCliente") = TexNombre.Text
          FNTbl("CodigoCliente") = TexCodigo.Text
          FNTbl("Domicilio") = TexDomicilio.Text
          FNTbl("Localidad") = TexLocalidad.Text
          FNTbl("Provincia") = CmbProvincia.Text
          FNTbl("CodigoPostal") = TexCodigoPostal.Text
          FNTbl("Telefono") = TexTelefono.Text
          FNTbl("Email") = TexEmail.Text
          FNTbl("Portal") = TexPortal.Text
          FNTbl("Contacto") = TexContacto.Text
          FNTbl("ValorDocumento1") = TexDocumento1.Text
          FNTbl("Calificacion") = CmbCalificacion.Text
          If TexCredito.Text <> "" Then
            FNTbl("CreditoMaximo") = Val(FnFormulaNumeroComaPorPunto(TexCredito.Text))
          Else
            FNTbl("CreditoMaximo") = 0
          End If
          FNTbl("NombreTransporte") = CmbTransporte.Text
          FNTbl("NombreListaPrecio") = CmbListaPrecio.Text
          FNTbl("NombreVendedor") = CmbVendedor.Text
          FNTbl("NombreCondicionImpositiva") = CmbImpositiva.Text.Substring(0, CmbImpositiva.Text.LastIndexOf(Separador))
          FNTbl("NombreCortoImpositiva") = CmbImpositiva.Text.Substring(CmbImpositiva.Text.LastIndexOf(Separador) + 3, CmbImpositiva.Text.Length - CmbImpositiva.Text.LastIndexOf(Separador) - 3)
          'If CheckActivoSinCredito.Checked Then
          'FNTbl("ActivoSinCredito") = True
          'Else
          'FNTbl("ActivoSinCredito") = False
          'End If
          FNTbl("ActivoSinCredito") = CheckActivoSinCredito.Checked
          'If CheckClienteBloqueado.Checked Then
          'FNTbl("ClienteBloqueado") = True
          'Else
          'FNTbl("ClienteBloqueado") = False
          'End If
          FNTbl("ClienteBloqueado") = CheckClienteBloqueado.Checked
          FNTbl("CuentaCorriente") = CmbCuenta.Text
          FNTbl("Observacion") = TexObservacion.Text
          FNTbl("Usuario") = UsuarioActual
          ' nueva fila a la tabla
          TTbl.Rows.Add(FNTbl)
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Ingresar valor a combinada
          CmbCliente.Items.Add(TexNombre.Text)
          ' Cambiar el nombre
          CambioInterno = True
          CmbCliente.Text = TexNombre.Text
          CambioInterno = False
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
        Else
          Dim FTbl2 As DataRow = TTbl2.Rows(0)
          MessageBox.Show(CmtCodigoRepetido & FTbl2("NombreCliente").ToString.ToUpper, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificar.Click
    Dim Continuar As Boolean = True
    Try
      ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
      If CmbCliente.Text = "" Then
        ' La combinada está vacía, no es posible modificar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' confirmar modificación, si indica configuración
        If PreguntarCrearModificar Then
          If MessageBox.Show(CmtPreguntaModificar, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
            Continuar = True
          Else
            Continuar = False
          End If
        End If
        ' Si el usuario decidió continuar, se sigue con el proceso
        If Continuar Then
          Cursor = Cursors.WaitCursor
          ' Abrir tabla
          SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & CmbCliente.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' ATENCION: 06/04/2010 VERIFICAR QUE NO SE REPITA CODIGO POR VB Y NO BD YA QUE NO PERMITE VALOR VACIO
          SubAbrirTblBD2("SELECT * FROM VCliente WHERE CodigoCliente = '" & TexCodigo.Text & "' AND NombreCliente <> '" & TexNombre.Text & "'")
          Dim FTbl2 As DataRow = TTbl2.Rows(0)
          If TTbl2.Rows.Count = 0 Then
            'If CBool(Err.Number) Then
            'Err.Clear()
            ' Registrar las modificaciones
            FTbl("NombreCliente") = TexNombre.Text
            FTbl("CodigoCliente") = TexCodigo.Text
            FTbl("Domicilio") = TexDomicilio.Text
            FTbl("Localidad") = TexLocalidad.Text
            FTbl("Provincia") = CmbProvincia.Text
            FTbl("CodigoPostal") = TexCodigoPostal.Text
            FTbl("Telefono") = TexTelefono.Text
            FTbl("Email") = TexEmail.Text
            FTbl("Portal") = TexPortal.Text
            FTbl("Contacto") = TexContacto.Text
            FTbl("ValorDocumento1") = TexDocumento1.Text
            FTbl("Calificacion") = CmbCalificacion.Text
            If TexCredito.Text <> "" Then
              FTbl("CreditoMaximo") = Val(FnFormulaNumeroComaPorPunto(TexCredito.Text))
            Else
              FTbl("CreditoMaximo") = 0
            End If
            FTbl("NombreTransporte") = CmbTransporte.Text
            FTbl("NombreListaPrecio") = CmbListaPrecio.Text
            FTbl("NombreVendedor") = CmbVendedor.Text
            FTbl("NombreCondicionImpositiva") = CmbImpositiva.Text.Substring(0, CmbImpositiva.Text.LastIndexOf(Separador))
            FTbl("NombreCortoImpositiva") = CmbImpositiva.Text.Substring(CmbImpositiva.Text.LastIndexOf(Separador) + 3, CmbImpositiva.Text.Length - CmbImpositiva.Text.LastIndexOf(Separador) - 3)
            'If CheckActivoSinCredito.Checked Then
            'FTbl("ActivoSinCredito") = True
            'Else
            'FTbl("ActivoSinCredito") = False
            'End If
            FTbl("ActivoSinCredito") = CheckActivoSinCredito.Checked
            'If CheckClienteBloqueado.Checked Then
            'FTbl("ClienteBloqueado") = True
            'Else
            'FTbl("ClienteBloqueado") = False
            'End If
            FTbl("ClienteBloqueado") = CheckClienteBloqueado.Checked
            FTbl("CuentaCorriente") = CmbCuenta.Text
            FTbl("Observacion") = TexObservacion.Text
            FTbl("Usuario") = UsuarioActual
            ' datos a base
            BDTbl.Update(TTbl)
            TTbl.AcceptChanges()
            ' Indicar éxito
            MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ' Saber si se modificó la clave primaria
            If TexNombre.Text <> CmbCliente.Text Then
              ' Cambió el nombre
              ' Modificar la lista y seleccionar el nuevo
              CambioInterno = True
              With CmbCliente
                .Items.Add(TexNombre.Text)
                .Items.Remove(.Text)
                .Text = TexNombre.Text
              End With
              CambioInterno = False
            End If
            ' Deshabilitar la funcion no guardados
            DatosNoGuardados = False
          Else
            MessageBox.Show(CmtCodigoRepetido & FTbl2("NombreCliente").ToString.ToUpper, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
          End If
          Cursor = Cursors.Default
        End If
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

    Private Sub BtnModificar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnModificar.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtModificarRegistro
    End Sub

    Private Sub BtnNuevo_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNuevo.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtNuevoRegistro
    End Sub

    Private Sub BtnEliminar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnEliminar.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtEliminarRegistro
    End Sub

    Private Sub CmbCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbCliente.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub BtnTransproteRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnTransproteRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NTransporte") Then
            Dim FrmNTransporte As New NTransporte
            FrmNTransporte.MdiParent = CType(MdiParent, VentaTec)
            FrmNTransporte.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(2).MenuItems(1).Enabled = False
            BtnTransproteRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnListaPrecioRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnListaPrecioRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NListaPrecio") Then
            Dim FrmNListaPrecio As New NListaPrecio
            FrmNListaPrecio.MdiParent = CType(MdiParent, VentaTec)
            FrmNListaPrecio.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(1).Enabled = False
            BtnListaPrecioRapido.Enabled = True
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnVendedorRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnVendedorRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NVendedor") Then
            Dim FrmNVendedor As New NVendedor
            FrmNVendedor.MdiParent = CType(MdiParent, VentaTec)
            FrmNVendedor.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(1).MenuItems(1).Enabled = False
            BtnVendedorRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnImpositivaRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImpositivaRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NImpositiva") Then
            Dim FrmNImpositiva As New NImpositiva
            FrmNImpositiva.MdiParent = CType(MdiParent, VentaTec)
            FrmNImpositiva.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(11).MenuItems(1).Enabled = False
            BtnImpositivaRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub CmbCliente_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbCliente.KeyUp
        Dim Ciclo As Int32
        Try
            If CmbCliente.Text <> "" Then
                ' clientes con selección
                SubAbrirTblBD2("SELECT * FROM VCliente WHERE NombreCliente LIKE '%" & CmbCliente.Text & "%'")
            Else
                ' todos los clientes
                SubAbrirTblBD2("SELECT * FROM VCliente")
            End If
            ' combinada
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

    Private Sub TexNombre_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNombre.KeyPress
        SubNombresEnMayuscula(e)
    End Sub

    Private Sub BtnValidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnValidar.Click
        SubCUITValido(TexDocumento1.Text)
    End Sub

    Private Sub NCliente_VisibleChanged(sender As Object, e As System.EventArgs) Handles Me.VisibleChanged
        SubLimpiarTex()
        'CmbCliente.Items.Clear()
        CmbCuenta.Items.Clear()
        'CmbImpositiva.Items.Clear()
        'CmbListaPrecio.Items.Clear()
        CmbProvincia.Items.Clear()
        'CmbTransporte.Items.Clear()
        'CmbVendedor.Items.Clear()
    End Sub

End Class
