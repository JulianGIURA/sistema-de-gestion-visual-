Public Class CComprobanteDinero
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
    Friend WithEvents EqtSeleccionComprobante As System.Windows.Forms.Label
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents OrejaComprobanteDinero As System.Windows.Forms.TabControl
    Friend WithEvents OrejaComprobanteDineroDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaComprobanteDineroCuenta As System.Windows.Forms.TabPage
    Friend WithEvents DisCartera As System.Windows.Forms.GroupBox
    Friend WithEvents DisMovimiento As System.Windows.Forms.GroupBox
    Friend WithEvents DisImpresión As System.Windows.Forms.GroupBox
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtImpresora As System.Windows.Forms.Label
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Friend WithEvents TexCopia As System.Windows.Forms.TextBox
    Friend WithEvents EqtCopia As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents ETiquetaComentarioImpresion As System.Windows.Forms.Label
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents TexOperacionCartera As System.Windows.Forms.TextBox
    Friend WithEvents TexConfiguracionImpresora As System.Windows.Forms.TextBox
    Friend WithEvents TexImpresora As System.Windows.Forms.TextBox
    Friend WithEvents TexPrevisualizar As System.Windows.Forms.TextBox
    Friend WithEvents TexMovimientoCartera As System.Windows.Forms.TextBox
    Friend WithEvents TexLetra As System.Windows.Forms.TextBox
    Friend WithEvents TexConEntradaSalidaValores As System.Windows.Forms.TextBox
    Friend WithEvents TexConCalculoPromedio As System.Windows.Forms.TextBox
    Friend WithEvents TexConImputarProducto As System.Windows.Forms.TextBox
    Friend WithEvents TexRepetido As System.Windows.Forms.TextBox
    Friend WithEvents TexTitulo As System.Windows.Forms.TextBox
    Friend WithEvents EqtTitulo As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CComprobanteDinero))
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.EqtSeleccionComprobante = New System.Windows.Forms.Label()
        Me.CmbComprobante = New System.Windows.Forms.ComboBox()
        Me.OrejaComprobanteDinero = New System.Windows.Forms.TabControl()
        Me.OrejaComprobanteDineroDato = New System.Windows.Forms.TabPage()
        Me.TexTitulo = New System.Windows.Forms.TextBox()
        Me.EqtTitulo = New System.Windows.Forms.Label()
        Me.TexRepetido = New System.Windows.Forms.TextBox()
        Me.TexConImputarProducto = New System.Windows.Forms.TextBox()
        Me.TexConCalculoPromedio = New System.Windows.Forms.TextBox()
        Me.TexConEntradaSalidaValores = New System.Windows.Forms.TextBox()
        Me.TexLetra = New System.Windows.Forms.TextBox()
        Me.EqtLetra = New System.Windows.Forms.Label()
        Me.ETiquetaComentarioImpresion = New System.Windows.Forms.Label()
        Me.TexCopia = New System.Windows.Forms.TextBox()
        Me.EqtCopia = New System.Windows.Forms.Label()
        Me.TexReferencia = New System.Windows.Forms.TextBox()
        Me.EqtReferencia = New System.Windows.Forms.Label()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.OrejaComprobanteDineroCuenta = New System.Windows.Forms.TabPage()
        Me.TexPrevisualizar = New System.Windows.Forms.TextBox()
        Me.TexImpresora = New System.Windows.Forms.TextBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.EqtImpresora = New System.Windows.Forms.Label()
        Me.DisCartera = New System.Windows.Forms.GroupBox()
        Me.TexOperacionCartera = New System.Windows.Forms.TextBox()
        Me.DisMovimiento = New System.Windows.Forms.GroupBox()
        Me.TexMovimientoCartera = New System.Windows.Forms.TextBox()
        Me.DisImpresión = New System.Windows.Forms.GroupBox()
        Me.TexConfiguracionImpresora = New System.Windows.Forms.TextBox()
        Me.OrejaComprobanteDinero.SuspendLayout()
        Me.OrejaComprobanteDineroDato.SuspendLayout()
        Me.OrejaComprobanteDineroCuenta.SuspendLayout()
        Me.DisCartera.SuspendLayout()
        Me.DisMovimiento.SuspendLayout()
        Me.DisImpresión.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 400)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 122
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(208, 400)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(208, 20)
        Me.TexUsuario.TabIndex = 121
        '
        'EqtSeleccionComprobante
        '
        Me.EqtSeleccionComprobante.AutoSize = True
        Me.EqtSeleccionComprobante.Location = New System.Drawing.Point(16, 24)
        Me.EqtSeleccionComprobante.Name = "EqtSeleccionComprobante"
        Me.EqtSeleccionComprobante.Size = New System.Drawing.Size(123, 13)
        Me.EqtSeleccionComprobante.TabIndex = 126
        Me.EqtSeleccionComprobante.Text = "Comprobante de dinero :"
        '
        'CmbComprobante
        '
        Me.CmbComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobante.Location = New System.Drawing.Point(152, 24)
        Me.CmbComprobante.Name = "CmbComprobante"
        Me.CmbComprobante.Size = New System.Drawing.Size(337, 21)
        Me.CmbComprobante.Sorted = True
        Me.CmbComprobante.TabIndex = 0
        '
        'OrejaComprobanteDinero
        '
        Me.OrejaComprobanteDinero.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaComprobanteDinero.Controls.Add(Me.OrejaComprobanteDineroDato)
        Me.OrejaComprobanteDinero.Controls.Add(Me.OrejaComprobanteDineroCuenta)
        Me.OrejaComprobanteDinero.Location = New System.Drawing.Point(16, 64)
        Me.OrejaComprobanteDinero.Name = "OrejaComprobanteDinero"
        Me.OrejaComprobanteDinero.SelectedIndex = 0
        Me.OrejaComprobanteDinero.Size = New System.Drawing.Size(473, 328)
        Me.OrejaComprobanteDinero.TabIndex = 136
        '
        'OrejaComprobanteDineroDato
        '
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexTitulo)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtTitulo)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexRepetido)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexConImputarProducto)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexConCalculoPromedio)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexConEntradaSalidaValores)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexLetra)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtLetra)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.ETiquetaComentarioImpresion)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexCopia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtCopia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexReferencia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtReferencia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtObervacion)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexObservacion)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexNombre)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtNombre)
        Me.OrejaComprobanteDineroDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaComprobanteDineroDato.Name = "OrejaComprobanteDineroDato"
        Me.OrejaComprobanteDineroDato.Size = New System.Drawing.Size(465, 302)
        Me.OrejaComprobanteDineroDato.TabIndex = 0
        Me.OrejaComprobanteDineroDato.Text = "Datos del comprobante"
        '
        'TexTitulo
        '
        Me.TexTitulo.Location = New System.Drawing.Point(184, 48)
        Me.TexTitulo.MaxLength = 20
        Me.TexTitulo.Name = "TexTitulo"
        Me.TexTitulo.ReadOnly = True
        Me.TexTitulo.Size = New System.Drawing.Size(208, 20)
        Me.TexTitulo.TabIndex = 168
        '
        'EqtTitulo
        '
        Me.EqtTitulo.AutoSize = True
        Me.EqtTitulo.Location = New System.Drawing.Point(16, 48)
        Me.EqtTitulo.Name = "EqtTitulo"
        Me.EqtTitulo.Size = New System.Drawing.Size(160, 13)
        Me.EqtTitulo.TabIndex = 169
        Me.EqtTitulo.Text = "Título del comprobante en imp. :"
        '
        'TexRepetido
        '
        Me.TexRepetido.Location = New System.Drawing.Point(256, 152)
        Me.TexRepetido.Name = "TexRepetido"
        Me.TexRepetido.ReadOnly = True
        Me.TexRepetido.Size = New System.Drawing.Size(136, 20)
        Me.TexRepetido.TabIndex = 167
        '
        'TexConImputarProducto
        '
        Me.TexConImputarProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexConImputarProducto.Location = New System.Drawing.Point(73, 264)
        Me.TexConImputarProducto.MaxLength = 50
        Me.TexConImputarProducto.Name = "TexConImputarProducto"
        Me.TexConImputarProducto.ReadOnly = True
        Me.TexConImputarProducto.Size = New System.Drawing.Size(176, 20)
        Me.TexConImputarProducto.TabIndex = 166
        '
        'TexConCalculoPromedio
        '
        Me.TexConCalculoPromedio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexConCalculoPromedio.Location = New System.Drawing.Point(89, 240)
        Me.TexConCalculoPromedio.MaxLength = 50
        Me.TexConCalculoPromedio.Name = "TexConCalculoPromedio"
        Me.TexConCalculoPromedio.ReadOnly = True
        Me.TexConCalculoPromedio.Size = New System.Drawing.Size(176, 20)
        Me.TexConCalculoPromedio.TabIndex = 165
        '
        'TexConEntradaSalidaValores
        '
        Me.TexConEntradaSalidaValores.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexConEntradaSalidaValores.Location = New System.Drawing.Point(73, 216)
        Me.TexConEntradaSalidaValores.MaxLength = 50
        Me.TexConEntradaSalidaValores.Name = "TexConEntradaSalidaValores"
        Me.TexConEntradaSalidaValores.ReadOnly = True
        Me.TexConEntradaSalidaValores.Size = New System.Drawing.Size(176, 20)
        Me.TexConEntradaSalidaValores.TabIndex = 164
        '
        'TexLetra
        '
        Me.TexLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLetra.Location = New System.Drawing.Point(401, 88)
        Me.TexLetra.MaxLength = 50
        Me.TexLetra.Name = "TexLetra"
        Me.TexLetra.ReadOnly = True
        Me.TexLetra.Size = New System.Drawing.Size(48, 20)
        Me.TexLetra.TabIndex = 163
        '
        'EqtLetra
        '
        Me.EqtLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtLetra.AutoSize = True
        Me.EqtLetra.Location = New System.Drawing.Point(353, 88)
        Me.EqtLetra.Name = "EqtLetra"
        Me.EqtLetra.Size = New System.Drawing.Size(37, 13)
        Me.EqtLetra.TabIndex = 157
        Me.EqtLetra.Text = "Letra :"
        '
        'ETiquetaComentarioImpresion
        '
        Me.ETiquetaComentarioImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ETiquetaComentarioImpresion.AutoSize = True
        Me.ETiquetaComentarioImpresion.Location = New System.Drawing.Point(305, 120)
        Me.ETiquetaComentarioImpresion.Name = "ETiquetaComentarioImpresion"
        Me.ETiquetaComentarioImpresion.Size = New System.Drawing.Size(138, 13)
        Me.ETiquetaComentarioImpresion.TabIndex = 155
        Me.ETiquetaComentarioImpresion.Text = "Si está configurado imprimir."
        '
        'TexCopia
        '
        Me.TexCopia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCopia.Location = New System.Drawing.Point(241, 120)
        Me.TexCopia.Name = "TexCopia"
        Me.TexCopia.ReadOnly = True
        Me.TexCopia.Size = New System.Drawing.Size(56, 20)
        Me.TexCopia.TabIndex = 3
        '
        'EqtCopia
        '
        Me.EqtCopia.AutoSize = True
        Me.EqtCopia.Location = New System.Drawing.Point(16, 120)
        Me.EqtCopia.Name = "EqtCopia"
        Me.EqtCopia.Size = New System.Drawing.Size(146, 13)
        Me.EqtCopia.TabIndex = 154
        Me.EqtCopia.Text = "Número de copias impresión :"
        '
        'TexReferencia
        '
        Me.TexReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexReferencia.Location = New System.Drawing.Point(241, 88)
        Me.TexReferencia.MaxLength = 3
        Me.TexReferencia.Name = "TexReferencia"
        Me.TexReferencia.ReadOnly = True
        Me.TexReferencia.Size = New System.Drawing.Size(56, 20)
        Me.TexReferencia.TabIndex = 2
        '
        'EqtReferencia
        '
        Me.EqtReferencia.AutoSize = True
        Me.EqtReferencia.Location = New System.Drawing.Point(16, 88)
        Me.EqtReferencia.Name = "EqtReferencia"
        Me.EqtReferencia.Size = New System.Drawing.Size(82, 13)
        Me.EqtReferencia.TabIndex = 152
        Me.EqtReferencia.Text = "Referencia (R) :"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 160)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 138
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 176)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(433, 20)
        Me.TexObservacion.TabIndex = 4
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(241, 16)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(208, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 16)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(162, 13)
        Me.EqtNombre.TabIndex = 132
        Me.EqtNombre.Text = "Nombre comprobante de dinero :"
        '
        'OrejaComprobanteDineroCuenta
        '
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.TexPrevisualizar)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.TexImpresora)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.EqtComentario)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.EqtImpresora)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.DisCartera)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.DisMovimiento)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.DisImpresión)
        Me.OrejaComprobanteDineroCuenta.Location = New System.Drawing.Point(4, 22)
        Me.OrejaComprobanteDineroCuenta.Name = "OrejaComprobanteDineroCuenta"
        Me.OrejaComprobanteDineroCuenta.Size = New System.Drawing.Size(408, 302)
        Me.OrejaComprobanteDineroCuenta.TabIndex = 1
        Me.OrejaComprobanteDineroCuenta.Text = "Datos de cuenta"
        '
        'TexPrevisualizar
        '
        Me.TexPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrevisualizar.Location = New System.Drawing.Point(216, 224)
        Me.TexPrevisualizar.MaxLength = 50
        Me.TexPrevisualizar.Name = "TexPrevisualizar"
        Me.TexPrevisualizar.ReadOnly = True
        Me.TexPrevisualizar.Size = New System.Drawing.Size(176, 20)
        Me.TexPrevisualizar.TabIndex = 163
        '
        'TexImpresora
        '
        Me.TexImpresora.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImpresora.Location = New System.Drawing.Point(216, 264)
        Me.TexImpresora.MaxLength = 50
        Me.TexImpresora.Name = "TexImpresora"
        Me.TexImpresora.ReadOnly = True
        Me.TexImpresora.Size = New System.Drawing.Size(176, 20)
        Me.TexImpresora.TabIndex = 162
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(216, 96)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(176, 120)
        Me.EqtComentario.TabIndex = 139
        Me.EqtComentario.Text = resources.GetString("EqtComentario.Text")
        '
        'EqtImpresora
        '
        Me.EqtImpresora.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImpresora.AutoSize = True
        Me.EqtImpresora.Location = New System.Drawing.Point(224, 248)
        Me.EqtImpresora.Name = "EqtImpresora"
        Me.EqtImpresora.Size = New System.Drawing.Size(108, 13)
        Me.EqtImpresora.TabIndex = 138
        Me.EqtImpresora.Text = "Selección impresora :"
        '
        'DisCartera
        '
        Me.DisCartera.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisCartera.Controls.Add(Me.TexOperacionCartera)
        Me.DisCartera.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisCartera.Location = New System.Drawing.Point(208, 24)
        Me.DisCartera.Name = "DisCartera"
        Me.DisCartera.Size = New System.Drawing.Size(184, 48)
        Me.DisCartera.TabIndex = 136
        Me.DisCartera.TabStop = False
        Me.DisCartera.Text = "Operación cartera"
        '
        'TexOperacionCartera
        '
        Me.TexOperacionCartera.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexOperacionCartera.Location = New System.Drawing.Point(48, 16)
        Me.TexOperacionCartera.MaxLength = 50
        Me.TexOperacionCartera.Name = "TexOperacionCartera"
        Me.TexOperacionCartera.ReadOnly = True
        Me.TexOperacionCartera.Size = New System.Drawing.Size(96, 20)
        Me.TexOperacionCartera.TabIndex = 2
        '
        'DisMovimiento
        '
        Me.DisMovimiento.Controls.Add(Me.TexMovimientoCartera)
        Me.DisMovimiento.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisMovimiento.Location = New System.Drawing.Point(24, 24)
        Me.DisMovimiento.Name = "DisMovimiento"
        Me.DisMovimiento.Size = New System.Drawing.Size(176, 128)
        Me.DisMovimiento.TabIndex = 135
        Me.DisMovimiento.TabStop = False
        Me.DisMovimiento.Text = "Movimiento de cartera con"
        '
        'TexMovimientoCartera
        '
        Me.TexMovimientoCartera.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexMovimientoCartera.Location = New System.Drawing.Point(16, 54)
        Me.TexMovimientoCartera.MaxLength = 50
        Me.TexMovimientoCartera.Name = "TexMovimientoCartera"
        Me.TexMovimientoCartera.ReadOnly = True
        Me.TexMovimientoCartera.Size = New System.Drawing.Size(144, 20)
        Me.TexMovimientoCartera.TabIndex = 163
        '
        'DisImpresión
        '
        Me.DisImpresión.Controls.Add(Me.TexConfiguracionImpresora)
        Me.DisImpresión.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpresión.Location = New System.Drawing.Point(24, 168)
        Me.DisImpresión.Name = "DisImpresión"
        Me.DisImpresión.Size = New System.Drawing.Size(176, 104)
        Me.DisImpresión.TabIndex = 134
        Me.DisImpresión.TabStop = False
        Me.DisImpresión.Text = "Configuración impresión"
        '
        'TexConfiguracionImpresora
        '
        Me.TexConfiguracionImpresora.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexConfiguracionImpresora.Location = New System.Drawing.Point(24, 48)
        Me.TexConfiguracionImpresora.MaxLength = 50
        Me.TexConfiguracionImpresora.Name = "TexConfiguracionImpresora"
        Me.TexConfiguracionImpresora.ReadOnly = True
        Me.TexConfiguracionImpresora.Size = New System.Drawing.Size(112, 20)
        Me.TexConfiguracionImpresora.TabIndex = 2
        '
        'CComprobanteDinero
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(501, 430)
        Me.Controls.Add(Me.OrejaComprobanteDinero)
        Me.Controls.Add(Me.EqtSeleccionComprobante)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbComprobante)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "CComprobanteDinero"
        Me.Text = "Consultar configuración comprobante de dinero"
        Me.OrejaComprobanteDinero.ResumeLayout(False)
        Me.OrejaComprobanteDineroDato.ResumeLayout(False)
        Me.OrejaComprobanteDineroDato.PerformLayout()
        Me.OrejaComprobanteDineroCuenta.ResumeLayout(False)
        Me.OrejaComprobanteDineroCuenta.PerformLayout()
        Me.DisCartera.ResumeLayout(False)
        Me.DisCartera.PerformLayout()
        Me.DisMovimiento.ResumeLayout(False)
        Me.DisMovimiento.PerformLayout()
        Me.DisImpresión.ResumeLayout(False)
        Me.DisImpresión.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionComprobanteDinero As String

    Private Sub CComprobanteDinero_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(12).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CComprobanteDinero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' iconos
        SubIconVentana(Me, "money")
        ' Manejo de datos combinada
        SeleccionComprobanteDinero = ""
    End Sub

    Private Sub CComprobanteDinero_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero")
            ' Limpiar controles
            SubLimpiarTex()
            ' combinada comprobante de dinero
            CmbComprobante.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbComprobante.Items.Add(FTbl("NombreComprobanteDinero").ToString)
            Next
            If SeleccionComprobanteDinero <> "" Then CmbComprobante.Text = SeleccionComprobanteDinero
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
        Try
            If CmbComprobante.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' visualizar datos
                TexNombre.Text = FTbl("NombreComprobanteDinero").ToString
                TexReferencia.Text = FTbl("Referencia").ToString
                TexTitulo.Text = FTbl("Titulo").ToString
                TexCopia.Text = FTbl("Copias").ToString
                TexLetra.Text = FTbl("Letra").ToString
                If CBool(FTbl("ConRecepciónValores").ToString) Then
                    TexConEntradaSalidaValores.Text = "Recepción valores Sí"
                Else
                    TexConEntradaSalidaValores.Text = "Recepción valores No"
                End If
                If CBool(FTbl("ConCalculoPromedio").ToString) Then
                    TexConCalculoPromedio.Text = "Fecha promedio Sí"
                Else
                    TexConCalculoPromedio.Text = "Fecha promedio No"
                End If
                If CBool(FTbl("ConImputarProducto").ToString) Then
                    TexConImputarProducto.Text = "Imputar CP Sí"
                Else
                    TexConImputarProducto.Text = "Imputar CP No"
                End If
                If CBool(FTbl("ConNumeracionRepetida").ToString) Then
                    TexRepetido.Text = "Nº repetido Sí"
                Else
                    TexRepetido.Text = "Nº repetido No"
                End If
                TexMovimientoCartera.Text = FTbl("MovimientoConCartera").ToString
                TexOperacionCartera.Text = FTbl("OperacionEnCartera").ToString
                TexConfiguracionImpresora.Text = FTbl("ConfiguracionImpresion").ToString
                TexImpresora.Text = FTbl("TipoImpresora").ToString
                If CBool(FTbl("ConPrevisualizar").ToString) Then
                    TexPrevisualizar.Text = "Previsualizar Sí"
                Else
                    TexPrevisualizar.Text = "Previsualizar No"
                End If
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionComprobanteDinero = CmbComprobante.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbComprobante_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbComprobante.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CComprobanteDinero_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
