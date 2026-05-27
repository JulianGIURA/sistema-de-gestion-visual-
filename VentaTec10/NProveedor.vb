Public Class NProveedor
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
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents OrejaProveedor As System.Windows.Forms.TabControl
    Friend WithEvents OrejaProveedorDomicilio As System.Windows.Forms.TabPage
    Friend WithEvents OrejaProveedorDato As System.Windows.Forms.TabPage
    Public WithEvents CmbImpositiva As System.Windows.Forms.ComboBox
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
    Public WithEvents CmbProvincia As System.Windows.Forms.ComboBox
    Friend WithEvents EqtProvincia As System.Windows.Forms.Label
    Friend WithEvents TexLocalidad As System.Windows.Forms.TextBox
    Friend WithEvents EqtCodigoPostal As System.Windows.Forms.Label
    Friend WithEvents TexCodigoPostal As System.Windows.Forms.TextBox
    Friend WithEvents EqtDomicilio As System.Windows.Forms.Label
    Friend WithEvents TexDomicilio As System.Windows.Forms.TextBox
    Public WithEvents EqtWeb As System.Windows.Forms.Label
    Friend WithEvents CmbProveedor As System.Windows.Forms.ComboBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents TexPortal As System.Windows.Forms.TextBox
    Friend WithEvents TexContacto As System.Windows.Forms.TextBox
    Friend WithEvents CheckBloqueado As System.Windows.Forms.CheckBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents BtnImpositivaRapido As System.Windows.Forms.Button
    Friend WithEvents EqtCuenta As System.Windows.Forms.Label
    Friend WithEvents CmbCuenta As System.Windows.Forms.ComboBox
    Friend WithEvents BtnListaPrecioRapido As System.Windows.Forms.Button
    Friend WithEvents EqtListaPrecio As System.Windows.Forms.Label
    Friend WithEvents CmbListaPrecio As System.Windows.Forms.ComboBox
    Friend WithEvents BtnTransproteRapido As System.Windows.Forms.Button
    Friend WithEvents EqtTransporte As System.Windows.Forms.Label
    Friend WithEvents CmbTransporte As System.Windows.Forms.ComboBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.EqtProveedor = New System.Windows.Forms.Label
        Me.CmbProveedor = New System.Windows.Forms.ComboBox
        Me.OrejaProveedor = New System.Windows.Forms.TabControl
        Me.OrejaProveedorDato = New System.Windows.Forms.TabPage
        Me.BtnTransproteRapido = New System.Windows.Forms.Button
        Me.EqtTransporte = New System.Windows.Forms.Label
        Me.CmbTransporte = New System.Windows.Forms.ComboBox
        Me.BtnListaPrecioRapido = New System.Windows.Forms.Button
        Me.EqtListaPrecio = New System.Windows.Forms.Label
        Me.CmbListaPrecio = New System.Windows.Forms.ComboBox
        Me.EqtCuenta = New System.Windows.Forms.Label
        Me.CmbCuenta = New System.Windows.Forms.ComboBox
        Me.BtnImpositivaRapido = New System.Windows.Forms.Button
        Me.CmbImpositiva = New System.Windows.Forms.ComboBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtVariable2 = New System.Windows.Forms.Label
        Me.BtnValidar = New System.Windows.Forms.Button
        Me.EqtDocumento1 = New System.Windows.Forms.Label
        Me.TexDocumento1 = New System.Windows.Forms.TextBox
        Me.EqtImpositiva = New System.Windows.Forms.Label
        Me.EtiqetaContacto = New System.Windows.Forms.Label
        Me.TexContacto = New System.Windows.Forms.TextBox
        Me.EqtCodigo = New System.Windows.Forms.Label
        Me.TexCodigo = New System.Windows.Forms.TextBox
        Me.CheckBloqueado = New System.Windows.Forms.CheckBox
        Me.EqtRazonSocial = New System.Windows.Forms.Label
        Me.TexNombre = New System.Windows.Forms.TextBox
        Me.OrejaProveedorDomicilio = New System.Windows.Forms.TabPage
        Me.TexPortal = New System.Windows.Forms.TextBox
        Me.EqtWeb = New System.Windows.Forms.Label
        Me.EqtTelefono = New System.Windows.Forms.Label
        Me.TexTelefono = New System.Windows.Forms.TextBox
        Me.EtiqetaEmail = New System.Windows.Forms.Label
        Me.TexEmail = New System.Windows.Forms.TextBox
        Me.EqtLocalidad = New System.Windows.Forms.Label
        Me.CmbProvincia = New System.Windows.Forms.ComboBox
        Me.EqtProvincia = New System.Windows.Forms.Label
        Me.TexLocalidad = New System.Windows.Forms.TextBox
        Me.EqtCodigoPostal = New System.Windows.Forms.Label
        Me.TexCodigoPostal = New System.Windows.Forms.TextBox
        Me.EqtDomicilio = New System.Windows.Forms.Label
        Me.TexDomicilio = New System.Windows.Forms.TextBox
        Me.OrejaProveedor.SuspendLayout()
        Me.OrejaProveedorDato.SuspendLayout()
        Me.OrejaProveedorDomicilio.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnEliminar
        '
        Me.BtnEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnEliminar.Cursor = Cursors.Default
        Me.BtnEliminar.Enabled = False
        Me.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnEliminar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnEliminar.Location = New System.Drawing.Point(536, 256)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(104, 24)
        Me.BtnEliminar.TabIndex = 22
        Me.BtnEliminar.Text = "&Eliminar datos"
        '
        'BtnNuevo
        '
        Me.BtnNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNuevo.BackColor = System.Drawing.SystemColors.Control
        Me.BtnNuevo.Cursor = Cursors.Default
        Me.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnNuevo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnNuevo.Location = New System.Drawing.Point(536, 176)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(104, 24)
        Me.BtnNuevo.TabIndex = 21
        Me.BtnNuevo.Text = "&Alta de datos"
        '
        'BtnModificar
        '
        Me.BtnModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnModificar.Cursor = Cursors.Default
        Me.BtnModificar.Enabled = False
        Me.BtnModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnModificar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnModificar.Location = New System.Drawing.Point(536, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
        Me.BtnModificar.TabIndex = 20
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(576, 216)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 80
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(576, 136)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 81
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(576, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 82
        Me.Imagen1.TabStop = False
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 408)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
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
        Me.TexUsuario.Text = ""
        '
        'EqtProveedor
        '
        Me.EqtProveedor.AutoSize = True
        Me.EqtProveedor.Location = New System.Drawing.Point(16, 24)
        Me.EqtProveedor.Name = "EqtProveedor"
        Me.EqtProveedor.Size = New System.Drawing.Size(132, 16)
        Me.EqtProveedor.TabIndex = 125
        Me.EqtProveedor.Text = "Selección del proveedor :"
        '
        'CmbProveedor
        '
        Me.CmbProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProveedor.Location = New System.Drawing.Point(168, 24)
        Me.CmbProveedor.Name = "CmbProveedor"
        Me.CmbProveedor.Size = New System.Drawing.Size(344, 21)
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
        Me.OrejaProveedor.Size = New System.Drawing.Size(496, 336)
        Me.OrejaProveedor.TabIndex = 174
        '
        'OrejaProveedorDato
        '
        Me.OrejaProveedorDato.Controls.Add(Me.BtnTransproteRapido)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtTransporte)
        Me.OrejaProveedorDato.Controls.Add(Me.CmbTransporte)
        Me.OrejaProveedorDato.Controls.Add(Me.BtnListaPrecioRapido)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtListaPrecio)
        Me.OrejaProveedorDato.Controls.Add(Me.CmbListaPrecio)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtCuenta)
        Me.OrejaProveedorDato.Controls.Add(Me.CmbCuenta)
        Me.OrejaProveedorDato.Controls.Add(Me.BtnImpositivaRapido)
        Me.OrejaProveedorDato.Controls.Add(Me.CmbImpositiva)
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
        Me.OrejaProveedorDato.Controls.Add(Me.CheckBloqueado)
        Me.OrejaProveedorDato.Controls.Add(Me.EqtRazonSocial)
        Me.OrejaProveedorDato.Controls.Add(Me.TexNombre)
        Me.OrejaProveedorDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaProveedorDato.Name = "OrejaProveedorDato"
        Me.OrejaProveedorDato.Size = New System.Drawing.Size(488, 310)
        Me.OrejaProveedorDato.TabIndex = 1
        Me.OrejaProveedorDato.Text = "Datos del proveedor"
        '
        'BtnTransproteRapido
        '
        Me.BtnTransproteRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnTransproteRapido.Location = New System.Drawing.Point(448, 208)
        Me.BtnTransproteRapido.Name = "BtnTransproteRapido"
        Me.BtnTransproteRapido.Size = New System.Drawing.Size(24, 24)
        Me.BtnTransproteRapido.TabIndex = 195
        Me.BtnTransproteRapido.Text = ">"
        '
        'EqtTransporte
        '
        Me.EqtTransporte.AutoSize = True
        Me.EqtTransporte.Location = New System.Drawing.Point(16, 208)
        Me.EqtTransporte.Name = "EqtTransporte"
        Me.EqtTransporte.Size = New System.Drawing.Size(122, 16)
        Me.EqtTransporte.TabIndex = 194
        Me.EqtTransporte.Text = "Transporte predet. (R) :"
        '
        'CmbTransporte
        '
        Me.CmbTransporte.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbTransporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTransporte.Location = New System.Drawing.Point(168, 208)
        Me.CmbTransporte.Name = "CmbTransporte"
        Me.CmbTransporte.Size = New System.Drawing.Size(272, 21)
        Me.CmbTransporte.Sorted = True
        Me.CmbTransporte.TabIndex = 193
        '
        'BtnListaPrecioRapido
        '
        Me.BtnListaPrecioRapido.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnListaPrecioRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnListaPrecioRapido.Location = New System.Drawing.Point(448, 176)
        Me.BtnListaPrecioRapido.Name = "BtnListaPrecioRapido"
        Me.BtnListaPrecioRapido.Size = New System.Drawing.Size(24, 24)
        Me.BtnListaPrecioRapido.TabIndex = 9
        Me.BtnListaPrecioRapido.Text = ">"
        '
        'EqtListaPrecio
        '
        Me.EqtListaPrecio.AutoSize = True
        Me.EqtListaPrecio.Location = New System.Drawing.Point(16, 176)
        Me.EqtListaPrecio.Name = "EqtListaPrecio"
        Me.EqtListaPrecio.Size = New System.Drawing.Size(147, 16)
        Me.EqtListaPrecio.TabIndex = 192
        Me.EqtListaPrecio.Text = "Lista de precios predet. (R) :"
        '
        'CmbListaPrecio
        '
        Me.CmbListaPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbListaPrecio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbListaPrecio.Location = New System.Drawing.Point(168, 176)
        Me.CmbListaPrecio.Name = "CmbListaPrecio"
        Me.CmbListaPrecio.Size = New System.Drawing.Size(272, 21)
        Me.CmbListaPrecio.Sorted = True
        Me.CmbListaPrecio.TabIndex = 8
        '
        'EqtCuenta
        '
        Me.EqtCuenta.AutoSize = True
        Me.EqtCuenta.Location = New System.Drawing.Point(16, 144)
        Me.EqtCuenta.Name = "EqtCuenta"
        Me.EqtCuenta.Size = New System.Drawing.Size(142, 16)
        Me.EqtCuenta.TabIndex = 190
        Me.EqtCuenta.Text = "Condición cta. cte. predet. :"
        '
        'CmbCuenta
        '
        Me.CmbCuenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbCuenta.Items.AddRange(New Object() {"Anticipo", "Anticipo, 30 días", "Contado", "Tarjeta de crédito", "7 días", "10 días", "15 días", "30 días", "30 60 días", "30 60 90 días", "30 60 90 120 días", "60 días", "60 90 días", "60 90 120 días", "90 días", "90 120 días", "120 días"})
        Me.CmbCuenta.Location = New System.Drawing.Point(168, 144)
        Me.CmbCuenta.Name = "CmbCuenta"
        Me.CmbCuenta.Size = New System.Drawing.Size(272, 21)
        Me.CmbCuenta.TabIndex = 7
        '
        'BtnImpositivaRapido
        '
        Me.BtnImpositivaRapido.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnImpositivaRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImpositivaRapido.Location = New System.Drawing.Point(448, 112)
        Me.BtnImpositivaRapido.Name = "BtnImpositivaRapido"
        Me.BtnImpositivaRapido.Size = New System.Drawing.Size(24, 24)
        Me.BtnImpositivaRapido.TabIndex = 6
        Me.BtnImpositivaRapido.Text = ">"
        '
        'CmbImpositiva
        '
        Me.CmbImpositiva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpositiva.BackColor = System.Drawing.SystemColors.Window
        Me.CmbImpositiva.Cursor = Cursors.Default
        Me.CmbImpositiva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpositiva.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbImpositiva.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CmbImpositiva.Location = New System.Drawing.Point(168, 112)
        Me.CmbImpositiva.Name = "CmbImpositiva"
        Me.CmbImpositiva.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmbImpositiva.Size = New System.Drawing.Size(272, 22)
        Me.CmbImpositiva.Sorted = True
        Me.CmbImpositiva.TabIndex = 5
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 272)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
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
        Me.TexObservacion.Size = New System.Drawing.Size(368, 20)
        Me.TexObservacion.TabIndex = 12
        Me.TexObservacion.Text = ""
        '
        'EqtVariable2
        '
        Me.EqtVariable2.AutoSize = True
        Me.EqtVariable2.BackColor = System.Drawing.SystemColors.Control
        Me.EqtVariable2.Cursor = Cursors.Default
        Me.EqtVariable2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtVariable2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtVariable2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtVariable2.Location = New System.Drawing.Point(112, 240)
        Me.EqtVariable2.Name = "EqtVariable2"
        Me.EqtVariable2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtVariable2.Size = New System.Drawing.Size(43, 16)
        Me.EqtVariable2.TabIndex = 183
        Me.EqtVariable2.Text = "(V) (R) :"
        '
        'BtnValidar
        '
        Me.BtnValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnValidar.Location = New System.Drawing.Point(384, 240)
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
        Me.EqtDocumento1.Size = New System.Drawing.Size(0, 16)
        Me.EqtDocumento1.TabIndex = 181
        '
        'TexDocumento1
        '
        Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento1.Location = New System.Drawing.Point(168, 240)
        Me.TexDocumento1.MaxLength = 50
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.Size = New System.Drawing.Size(200, 20)
        Me.TexDocumento1.TabIndex = 10
        Me.TexDocumento1.Text = ""
        '
        'EqtImpositiva
        '
        Me.EqtImpositiva.AutoSize = True
        Me.EqtImpositiva.Location = New System.Drawing.Point(16, 112)
        Me.EqtImpositiva.Name = "EqtImpositiva"
        Me.EqtImpositiva.Size = New System.Drawing.Size(133, 16)
        Me.EqtImpositiva.TabIndex = 179
        Me.EqtImpositiva.Text = "Condición impositiva (R) :"
        '
        'EtiqetaContacto
        '
        Me.EtiqetaContacto.AutoSize = True
        Me.EtiqetaContacto.Location = New System.Drawing.Point(16, 80)
        Me.EtiqetaContacto.Name = "EtiqetaContacto"
        Me.EtiqetaContacto.Size = New System.Drawing.Size(56, 16)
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
        Me.TexContacto.Size = New System.Drawing.Size(272, 20)
        Me.TexContacto.TabIndex = 4
        Me.TexContacto.Text = ""
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 48)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(114, 16)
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
        Me.TexCodigo.Size = New System.Drawing.Size(160, 20)
        Me.TexCodigo.TabIndex = 2
        Me.TexCodigo.Text = ""
        '
        'CheckBloqueado
        '
        Me.CheckBloqueado.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBloqueado.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckBloqueado.Location = New System.Drawing.Point(344, 48)
        Me.CheckBloqueado.Name = "CheckBloqueado"
        Me.CheckBloqueado.Size = New System.Drawing.Size(136, 16)
        Me.CheckBloqueado.TabIndex = 3
        Me.CheckBloqueado.Text = "Proveedor &bloqueado"
        '
        'EqtRazonSocial
        '
        Me.EqtRazonSocial.AutoSize = True
        Me.EqtRazonSocial.Location = New System.Drawing.Point(16, 16)
        Me.EqtRazonSocial.Name = "EqtRazonSocial"
        Me.EqtRazonSocial.Size = New System.Drawing.Size(94, 16)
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
        Me.TexNombre.Size = New System.Drawing.Size(272, 20)
        Me.TexNombre.TabIndex = 1
        Me.TexNombre.Text = ""
        '
        'OrejaProveedorDomicilio
        '
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexPortal)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtWeb)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtTelefono)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexTelefono)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EtiqetaEmail)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexEmail)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtLocalidad)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.CmbProvincia)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtProvincia)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexLocalidad)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtCodigoPostal)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexCodigoPostal)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.EqtDomicilio)
        Me.OrejaProveedorDomicilio.Controls.Add(Me.TexDomicilio)
        Me.OrejaProveedorDomicilio.Location = New System.Drawing.Point(4, 22)
        Me.OrejaProveedorDomicilio.Name = "OrejaProveedorDomicilio"
        Me.OrejaProveedorDomicilio.Size = New System.Drawing.Size(488, 310)
        Me.OrejaProveedorDomicilio.TabIndex = 0
        Me.OrejaProveedorDomicilio.Text = "Domicilio"
        '
        'TexPortal
        '
        Me.TexPortal.AcceptsReturn = True
        Me.TexPortal.AutoSize = False
        Me.TexPortal.BackColor = System.Drawing.SystemColors.Window
        Me.TexPortal.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TexPortal.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TexPortal.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TexPortal.Location = New System.Drawing.Point(160, 216)
        Me.TexPortal.MaxLength = 50
        Me.TexPortal.Name = "TexPortal"
        Me.TexPortal.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TexPortal.Size = New System.Drawing.Size(240, 19)
        Me.TexPortal.TabIndex = 19
        Me.TexPortal.Text = ""
        '
        'EqtWeb
        '
        Me.EqtWeb.AutoSize = True
        Me.EqtWeb.BackColor = System.Drawing.SystemColors.Control
        Me.EqtWeb.Cursor = Cursors.Default
        Me.EqtWeb.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtWeb.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtWeb.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtWeb.Location = New System.Drawing.Point(16, 216)
        Me.EqtWeb.Name = "EqtWeb"
        Me.EqtWeb.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtWeb.Size = New System.Drawing.Size(39, 16)
        Me.EqtWeb.TabIndex = 187
        Me.EqtWeb.Text = "Portal :"
        '
        'EqtTelefono
        '
        Me.EqtTelefono.AutoSize = True
        Me.EqtTelefono.Location = New System.Drawing.Point(16, 152)
        Me.EqtTelefono.Name = "EqtTelefono"
        Me.EqtTelefono.Size = New System.Drawing.Size(54, 16)
        Me.EqtTelefono.TabIndex = 185
        Me.EqtTelefono.Text = "Teléfono :"
        '
        'TexTelefono
        '
        Me.TexTelefono.Location = New System.Drawing.Point(160, 152)
        Me.TexTelefono.MaxLength = 50
        Me.TexTelefono.Name = "TexTelefono"
        Me.TexTelefono.Size = New System.Drawing.Size(240, 20)
        Me.TexTelefono.TabIndex = 17
        Me.TexTelefono.Text = ""
        '
        'EtiqetaEmail
        '
        Me.EtiqetaEmail.AutoSize = True
        Me.EtiqetaEmail.Location = New System.Drawing.Point(16, 184)
        Me.EtiqetaEmail.Name = "EtiqetaEmail"
        Me.EtiqetaEmail.Size = New System.Drawing.Size(43, 16)
        Me.EtiqetaEmail.TabIndex = 183
        Me.EtiqetaEmail.Text = "E-mail :"
        '
        'TexEmail
        '
        Me.TexEmail.Location = New System.Drawing.Point(160, 184)
        Me.TexEmail.MaxLength = 50
        Me.TexEmail.Name = "TexEmail"
        Me.TexEmail.Size = New System.Drawing.Size(240, 20)
        Me.TexEmail.TabIndex = 18
        Me.TexEmail.Text = ""
        '
        'EqtLocalidad
        '
        Me.EqtLocalidad.AutoSize = True
        Me.EqtLocalidad.Location = New System.Drawing.Point(16, 56)
        Me.EqtLocalidad.Name = "EqtLocalidad"
        Me.EqtLocalidad.Size = New System.Drawing.Size(78, 16)
        Me.EqtLocalidad.TabIndex = 181
        Me.EqtLocalidad.Text = "Localidad (R) :"
        '
        'CmbProvincia
        '
        Me.CmbProvincia.BackColor = System.Drawing.SystemColors.Window
        Me.CmbProvincia.Cursor = Cursors.Default
        Me.CmbProvincia.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbProvincia.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CmbProvincia.Location = New System.Drawing.Point(160, 88)
        Me.CmbProvincia.Name = "CmbProvincia"
        Me.CmbProvincia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmbProvincia.Size = New System.Drawing.Size(240, 22)
        Me.CmbProvincia.Sorted = True
        Me.CmbProvincia.TabIndex = 15
        '
        'EqtProvincia
        '
        Me.EqtProvincia.AutoSize = True
        Me.EqtProvincia.Location = New System.Drawing.Point(16, 88)
        Me.EqtProvincia.Name = "EqtProvincia"
        Me.EqtProvincia.Size = New System.Drawing.Size(76, 16)
        Me.EqtProvincia.TabIndex = 179
        Me.EqtProvincia.Text = "Provincia (R) :"
        '
        'TexLocalidad
        '
        Me.TexLocalidad.Location = New System.Drawing.Point(160, 56)
        Me.TexLocalidad.MaxLength = 50
        Me.TexLocalidad.Name = "TexLocalidad"
        Me.TexLocalidad.Size = New System.Drawing.Size(240, 20)
        Me.TexLocalidad.TabIndex = 14
        Me.TexLocalidad.Text = ""
        '
        'EqtCodigoPostal
        '
        Me.EqtCodigoPostal.AutoSize = True
        Me.EqtCodigoPostal.Location = New System.Drawing.Point(16, 120)
        Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
        Me.EqtCodigoPostal.Size = New System.Drawing.Size(80, 16)
        Me.EqtCodigoPostal.TabIndex = 177
        Me.EqtCodigoPostal.Text = "Código postal :"
        '
        'TexCodigoPostal
        '
        Me.TexCodigoPostal.Location = New System.Drawing.Point(160, 120)
        Me.TexCodigoPostal.MaxLength = 10
        Me.TexCodigoPostal.Name = "TexCodigoPostal"
        Me.TexCodigoPostal.Size = New System.Drawing.Size(136, 20)
        Me.TexCodigoPostal.TabIndex = 16
        Me.TexCodigoPostal.Text = ""
        '
        'EqtDomicilio
        '
        Me.EqtDomicilio.AutoSize = True
        Me.EqtDomicilio.Location = New System.Drawing.Point(16, 24)
        Me.EqtDomicilio.Name = "EqtDomicilio"
        Me.EqtDomicilio.Size = New System.Drawing.Size(75, 16)
        Me.EqtDomicilio.TabIndex = 175
        Me.EqtDomicilio.Text = "Domicilio (R) :"
        '
        'TexDomicilio
        '
        Me.TexDomicilio.Location = New System.Drawing.Point(160, 24)
        Me.TexDomicilio.MaxLength = 50
        Me.TexDomicilio.Name = "TexDomicilio"
        Me.TexDomicilio.Size = New System.Drawing.Size(240, 20)
        Me.TexDomicilio.TabIndex = 13
        Me.TexDomicilio.Text = ""
        '
        'NProveedor
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(656, 438)
        Me.Controls.Add(Me.OrejaProveedor)
        Me.Controls.Add(Me.EqtProveedor)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbProveedor)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NProveedor"
        Me.Text = "Nuevo/Modificar/Eliminar proveedor"
        Me.OrejaProveedor.ResumeLayout(False)
        Me.OrejaProveedorDato.ResumeLayout(False)
        Me.OrejaProveedorDomicilio.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionProveedor As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NProveedor_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = True
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                ' Anular la salida
                Exit Sub
            End If
        End If
        Me.Visible = False
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(3).MenuItems(1).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnNProveedor.Enabled = True
        frmNProducto.BtnDepositoRapido.Enabled = True
        SubLimpiarTex()
    End Sub

    Private Sub NProveedor_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' inicializacion
        SubCargaCmb("Provincia", CmbProvincia)
        SubIconVentana(Me, "BeBox Watcher")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        CambioInterno = False
        SeleccionProveedor = ""
    End Sub

    Private Sub NProveedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            ' bloqueo pc
            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If
            SubAbrirTblBD("SELECT * FROM VProveedor")
            SubAbrirTblBD2("SELECT * FROM VListaPrecio")
            SubAbrirTblBD3("SELECT * FROM VTransporte")
            SubAbrirTblBD5("SELECT * FROM VCondicionImpositiva")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada proveedor
            CmbProveedor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not (FTbl("NombreProveedor").ToString = SinProveedor Or FTbl("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl("NombreProveedor").ToString)
            Next
            ' combinada impositiva
            CmbImpositiva.Items.Clear()
            For Ciclo = 0 To TTbl5.Rows.Count - 1
                Dim FTbl5 As DataRow = TTbl5.Rows(Ciclo)
                CmbImpositiva.Items.Add(FTbl5("NombreCondicionImpositiva").ToString & Separador & FTbl5("NombreCorto").ToString)
            Next
            ' combinada transportista
            CmbTransporte.Items.Clear()
            ' ATENCION: EL DATO SE INGRESA DESDE LA BASE DE DATOS
            'CmbTransporte.Items.Add("Sin transporte")
            For Ciclo = 0 To TTbl3.Rows.Count - 1
                Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                CmbTransporte.Items.Add(FTbl3("NombreTransporte").ToString)
            Next
            ' combinada de lista de precios
            CmbListaPrecio.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbListaPrecio.Items.Add(FTbl2("NombreListaPrecio").ToString)
            Next
            ' documento
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            EqtDocumento1.Text = FTblGral("NombreDocumento").ToString
            If SeleccionProveedor <> "" Then
                CambioInterno = True
                CmbProveedor.Text = SeleccionProveedor
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbProveedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProveedor.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            If CmbProveedor.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & CmbProveedor.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    TexNombre.Text = FTbl("NombreProveedor").ToString
                    TexCodigo.Text = FTbl("CodigoProveedor").ToString
                    TexDomicilio.Text = FTbl("Domicilio").ToString
                    TexLocalidad.Text = FTbl("Localidad").ToString
                    CmbProvincia.Text = FTbl("Provincia").ToString
                    TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
                    TexTelefono.Text = FTbl("Telefono").ToString
                    TexEmail.Text = FTbl("Email").ToString
                    TexPortal.Text = FTbl("Portal").ToString
                    TexContacto.Text = FTbl("Contacto").ToString
                    TexDocumento1.Text = FTbl("ValorDocumento1").ToString
                    CmbImpositiva.Text = FTbl("NombreCondicionImpositiva").ToString & Separador & FTbl("NombreCortoImpositiva").ToString
                    CmbCuenta.Text = FTbl("CuentaCorriente").ToString
                    CmbListaPrecio.Text = FTbl("NombreListaPrecio").ToString
                    CmbTransporte.Text = FTbl("NombreTransporte").ToString
                    If CBool(FTbl("Bloqueado").ToString) Then
                        CheckBloqueado.Checked = True
                    Else
                        CheckBloqueado.Checked = False
                    End If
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
            If CmbProveedor.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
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
        CmbImpositiva.SelectedIndex = -1
        CmbProvincia.SelectedIndex = -1
        TexUsuario.Text = ""
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexContacto.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigo.TextChanged
        DatosNoGuardados = True
    End Sub

  Private Sub ChcBloquear_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBloqueado.CheckedChanged
    DatosNoGuardados = True
  End Sub

    Private Sub CmbImpositiva_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpositiva.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDocumento1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDocumento1.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexTelefono_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexTelefono.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDomicilio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDomicilio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexWeb_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexPortal.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexCodigoPostal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigoPostal.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexLocalidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexLocalidad.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbProvincia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProvincia.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexEmail.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
        Try
            If CmbProveedor.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del proveedor " & StrConv(CmbProveedor.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & CmbProveedor.Text & "'")
                    ' Saber existencia de registro
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' ATENCION: ANTES DE BORRAR EL REGISTRO, VERIFICAR SI FUE USADO PARA EMISION COMPROBANTES, EN EL CASO DE SER USADO NO BORRAR
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & CmbProveedor.Text & "'")
                    SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProducto WHERE ClienteProveedor = '" & CmbProveedor.Text & "'")
                    If TTblRgt.Rows.Count = 0 And TTblRgt2.Rows.Count = 0 Then
                        ' Eliminar registro
                        FTbl.Delete()
                        BDTbl.Update(TTbl)
                        TTbl.AcceptChanges()
                        ' Borrar registro en pantalla
                        SubLimpiarTex()
                        ' Borrar el banco en la combinada
                        CmbProveedor.Items.Remove(CmbProveedor.Text)
                        ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
                        '' Indicar que fue con éxito
                        'MessageBox.Show(CmtEliminado, _
                        '                CmtTituloMensaje, _
                        '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        ' Deshabilitar la funcion no guardados
                        DatosNoGuardados = False
                    Else
                        MessageBox.Show(CmtNoPosibleBorrar, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
        Dim Continuar As Boolean = True
        Try
            ' Si la combinada de seleccion de proveedor no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
            ' Saber también si está configurado preguntar
            If CmbProveedor.Text <> "" And PreguntarCrearModificar Then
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
                SubAbrirTblBD("SELECT * FROM VProveedor")
                Dim FNTbl As DataRow = TTbl.NewRow()
                ' ATENCION: 06/04/2010 VERIFICAR QUE NO SE REPITA CODIGO POR VB Y NO BD YA QUE NO PERMITE VALOR VACIO
                SubAbrirTblBD2("SELECT * FROM VProveedor WHERE CodigoProveedor = '" & TexCodigo.Text & "' AND NombreProveedor <> '" & TexNombre.Text & "'")
                If TTbl2.Rows.Count = 0 Then
                    'Dim FTbl2 As DataRow = TTbl2.Rows(0)
                    'If CBool(Err.Number) Then
                    'Err.Clear()
                    FNTbl("NombreProveedor") = TexNombre.Text
                    FNTbl("CodigoProveedor") = TexCodigo.Text
                    FNTbl("Domicilio") = TexDomicilio.Text
                    FNTbl("Localidad") = TexLocalidad.Text
                    FNTbl("Provincia") = CmbProvincia.Text
                    FNTbl("CodigoPostal") = TexCodigoPostal.Text
                    FNTbl("Telefono") = TexTelefono.Text
                    FNTbl("Email") = TexEmail.Text
                    FNTbl("Portal") = TexPortal.Text
                    FNTbl("Contacto") = TexContacto.Text
                    FNTbl("ValorDocumento1") = TexDocumento1.Text
                    FNTbl("NombreCondicionImpositiva") = CmbImpositiva.Text.Substring(0, CmbImpositiva.Text.LastIndexOf(Separador))
                    FNTbl("NombreCortoImpositiva") = CmbImpositiva.Text.Substring(CmbImpositiva.Text.LastIndexOf(Separador) + 3, CmbImpositiva.Text.Length - CmbImpositiva.Text.LastIndexOf(Separador) - 3)
                    FNTbl("CuentaCorriente") = CmbCuenta.Text
                    FNTbl("NombreListaPrecio") = CmbListaPrecio.Text
                    FNTbl("NombreTransporte") = CmbTransporte.Text
                    'If CheckBloqueado.Checked Then
                    'FNTbl("Bloqueado") = True
                    'Else
                    'FNTbl("Bloqueado") = False
                    'End If
                    FNTbl("Bloqueado") = CheckBloqueado.Checked
                    FNTbl("Observacion") = TexObservacion.Text
                    FNTbl("Usuario") = UsuarioActual
                    ' nueva fila a la tabla
                    TTbl.Rows.Add(FNTbl)
                    ' datos en la base
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Ingresar valor a combinada
                    CmbProveedor.Items.Add(TexNombre.Text)
                    ' Cambiar el nombre
                    CambioInterno = True
                    CmbProveedor.Text = TexNombre.Text
                    CambioInterno = False
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                Else
                    Dim FTbl2 As DataRow = TTbl2.Rows(0)
                    MessageBox.Show(CmtCodigoRepetido & FTbl2("NombreProveedor").ToString.ToUpper, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If CmbProveedor.Text = "" Then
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
                    SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & CmbProveedor.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' ATENCION: 06/04/2010 VERIFICAR QUE NO SE REPITA CODIGO POR VB Y NO BD YA QUE NO PERMITE VALOR VACIO
                    SubAbrirTblBD2("SELECT * FROM VProveedor WHERE CodigoProveedor = '" & TexCodigo.Text & "' AND NombreProveedor <> '" & TexNombre.Text & "'")
                    Dim FTbl2 As DataRow = TTbl2.Rows(0)
                    If TTbl2.Rows.Count = 0 Then
                        'If CBool(Err.Number) Then
                        'Err.Clear()
                        ' Registrar las modificaciones
                        FTbl("NombreProveedor") = TexNombre.Text
                        FTbl("CodigoProveedor") = TexCodigo.Text
                        FTbl("Domicilio") = TexDomicilio.Text
                        FTbl("Localidad") = TexLocalidad.Text
                        FTbl("Provincia") = CmbProvincia.Text
                        FTbl("CodigoPostal") = TexCodigoPostal.Text
                        FTbl("Telefono") = TexTelefono.Text
                        FTbl("Email") = TexEmail.Text
                        FTbl("Portal") = TexPortal.Text
                        FTbl("Contacto") = TexContacto.Text
                        FTbl("ValorDocumento1") = TexDocumento1.Text
                        FTbl("NombreCondicionImpositiva") = CmbImpositiva.Text.Substring(0, CmbImpositiva.Text.LastIndexOf(Separador))
                        FTbl("NombreCortoImpositiva") = CmbImpositiva.Text.Substring(CmbImpositiva.Text.LastIndexOf(Separador) + 3, CmbImpositiva.Text.Length - CmbImpositiva.Text.LastIndexOf(Separador) - 3)
                        FTbl("CuentaCorriente") = CmbCuenta.Text
                        FTbl("NombreListaPrecio") = CmbListaPrecio.Text
                        FTbl("NombreTransporte") = CmbTransporte.Text
                        If CheckBloqueado.Checked Then ' datos
                            FTbl("Bloqueado") = True
                        Else
                            FTbl("Bloqueado") = False
                        End If
                        FTbl("Observacion") = TexObservacion.Text
                        FTbl("Usuario") = UsuarioActual
                        ' datos a base
                        BDTbl.Update(TTbl)
                        TTbl.AcceptChanges()
                        ' Indicar que fue con éxito
                        MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        ' Saber si se modificó la clave primaria
                        If TexNombre.Text <> CmbProveedor.Text Then
                            ' Cambió el nombre
                            ' Modificar la lista y seleccionar el nuevo
                            CambioInterno = True
                            CmbProveedor.Items.Add(TexNombre.Text)
                            CmbProveedor.Items.Remove(CmbProveedor.Text)
                            CmbProveedor.Text = TexNombre.Text
                            CambioInterno = False
                        End If
                        ' Deshabilitar la funcion no guardados
                        DatosNoGuardados = False
                    Else
                        MessageBox.Show(CmtCodigoRepetido & FTbl2("NombreProveedor").ToString.ToUpper, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    Private Sub CmbProveedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbProveedor.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NProveedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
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

    Private Sub CmbProveedor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProveedor.KeyUp
        Dim Ciclo As Int32
        Try
            If CmbProveedor.Text <> "" Then
                ' proveedores con selección
                SubAbrirTblBD2("SELECT * FROM VProveedor WHERE NombreProveedor LIKE '%" & CmbProveedor.Text & "%'")
            Else
                ' todos los proveedores 
                SubAbrirTblBD2("SELECT * FROM VProveedor")
            End If
            ' combinada
            CmbProveedor.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
            Next
            CmbProveedor.SelectionStart = CmbProveedor.Text.Length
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
            BtnListaPrecioRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub NProveedor_VisibleChanged(sender As Object, e As System.EventArgs) Handles Me.VisibleChanged
        SubLimpiarTex()
        'CmbProveedor.Items.Clear()
        CmbProveedor.SelectedIndex = -1
        CmbImpositiva.Items.Clear()
        CmbListaPrecio.Items.Clear()
        CmbProvincia.Items.Clear()
        CmbTransporte.Items.Clear()
    End Sub

End Class
