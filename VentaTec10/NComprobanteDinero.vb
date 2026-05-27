Public Class NComprobanteDinero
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
    Friend WithEvents EqtSeleccionComprobante As System.Windows.Forms.Label
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents OrejaComprobanteDinero As System.Windows.Forms.TabControl
    Friend WithEvents OrejaComprobanteDineroDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaComprobanteDineroCuenta As System.Windows.Forms.TabPage
    Friend WithEvents DisCartera As System.Windows.Forms.GroupBox
    Friend WithEvents OpnSuma As System.Windows.Forms.RadioButton
    Friend WithEvents OpnResta As System.Windows.Forms.RadioButton
    Friend WithEvents DisMovimiento As System.Windows.Forms.GroupBox
    Friend WithEvents DisImpresión As System.Windows.Forms.GroupBox
    Friend WithEvents OpnPregunta As System.Windows.Forms.RadioButton
    Friend WithEvents OpnImprime As System.Windows.Forms.RadioButton
    Friend WithEvents OpnNoImprime As System.Windows.Forms.RadioButton
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents CmbImpresora As System.Windows.Forms.ComboBox
    Friend WithEvents EqtImpresora As System.Windows.Forms.Label
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Friend WithEvents TexCopia As System.Windows.Forms.TextBox
    Friend WithEvents EqtCopia As System.Windows.Forms.Label
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents CheckConImputarProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckConCalculoPromedio As System.Windows.Forms.CheckBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents OpnProveedor As System.Windows.Forms.RadioButton
    Friend WithEvents OpnBanco As System.Windows.Forms.RadioButton
    Friend WithEvents OpnCliente As System.Windows.Forms.RadioButton
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents OpnEntradaSalida As System.Windows.Forms.RadioButton
    Friend WithEvents CheckConEntradaSalidaValores As System.Windows.Forms.CheckBox
    Friend WithEvents ETiquetaComentarioImpresion As System.Windows.Forms.Label
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents CmbLetra As System.Windows.Forms.ComboBox
    Friend WithEvents PrintDocument As System.Drawing.Printing.PrintDocument
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    Friend WithEvents CheckConNumeracionRepetida As System.Windows.Forms.CheckBox
    Friend WithEvents TexTitulo As System.Windows.Forms.TextBox
    Friend WithEvents EqtTitulo As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(NComprobanteDinero))
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.EqtSeleccionComprobante = New System.Windows.Forms.Label
        Me.CmbComprobante = New System.Windows.Forms.ComboBox
        Me.OrejaComprobanteDinero = New System.Windows.Forms.TabControl
        Me.OrejaComprobanteDineroDato = New System.Windows.Forms.TabPage
        Me.TexTitulo = New System.Windows.Forms.TextBox
        Me.EqtTitulo = New System.Windows.Forms.Label
        Me.CheckConNumeracionRepetida = New System.Windows.Forms.CheckBox
        Me.EqtLetra = New System.Windows.Forms.Label
        Me.CmbLetra = New System.Windows.Forms.ComboBox
        Me.ETiquetaComentarioImpresion = New System.Windows.Forms.Label
        Me.TexCopia = New System.Windows.Forms.TextBox
        Me.EqtCopia = New System.Windows.Forms.Label
        Me.TexReferencia = New System.Windows.Forms.TextBox
        Me.EqtReferencia = New System.Windows.Forms.Label
        Me.CheckConImputarProducto = New System.Windows.Forms.CheckBox
        Me.CheckConCalculoPromedio = New System.Windows.Forms.CheckBox
        Me.CheckConEntradaSalidaValores = New System.Windows.Forms.CheckBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.TexNombre = New System.Windows.Forms.TextBox
        Me.EqtNombre = New System.Windows.Forms.Label
        Me.OrejaComprobanteDineroCuenta = New System.Windows.Forms.TabPage
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.EqtImpresora = New System.Windows.Forms.Label
        Me.CmbImpresora = New System.Windows.Forms.ComboBox
        Me.DisCartera = New System.Windows.Forms.GroupBox
        Me.OpnSuma = New System.Windows.Forms.RadioButton
        Me.OpnResta = New System.Windows.Forms.RadioButton
        Me.DisMovimiento = New System.Windows.Forms.GroupBox
        Me.OpnEntradaSalida = New System.Windows.Forms.RadioButton
        Me.OpnBanco = New System.Windows.Forms.RadioButton
        Me.OpnProveedor = New System.Windows.Forms.RadioButton
        Me.OpnCliente = New System.Windows.Forms.RadioButton
        Me.DisImpresión = New System.Windows.Forms.GroupBox
        Me.OpnPregunta = New System.Windows.Forms.RadioButton
        Me.OpnImprime = New System.Windows.Forms.RadioButton
        Me.OpnNoImprime = New System.Windows.Forms.RadioButton
        Me.PrintDocument = New System.Drawing.Printing.PrintDocument
        Me.OrejaComprobanteDinero.SuspendLayout()
        Me.OrejaComprobanteDineroDato.SuspendLayout()
        Me.OrejaComprobanteDineroCuenta.SuspendLayout()
        Me.DisCartera.SuspendLayout()
        Me.DisMovimiento.SuspendLayout()
        Me.DisImpresión.SuspendLayout()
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
        Me.BtnEliminar.Location = New System.Drawing.Point(448, 256)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(120, 25)
        Me.BtnEliminar.TabIndex = 23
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
        Me.BtnNuevo.Location = New System.Drawing.Point(448, 176)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(120, 25)
        Me.BtnNuevo.TabIndex = 22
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
        Me.BtnModificar.Location = New System.Drawing.Point(448, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(120, 32)
        Me.BtnModificar.TabIndex = 21
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(496, 216)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(33, 33)
        Me.Imagen4.TabIndex = 64
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(496, 136)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 65
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(496, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 66
        Me.Imagen1.TabStop = False
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 400)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 122
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 400)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(200, 20)
        Me.TexUsuario.TabIndex = 121
        Me.TexUsuario.Text = ""
        '
        'EqtSeleccionComprobante
        '
        Me.EqtSeleccionComprobante.AutoSize = True
        Me.EqtSeleccionComprobante.Location = New System.Drawing.Point(16, 24)
        Me.EqtSeleccionComprobante.Name = "EqtSeleccionComprobante"
        Me.EqtSeleccionComprobante.Size = New System.Drawing.Size(129, 16)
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
        Me.CmbComprobante.Size = New System.Drawing.Size(280, 21)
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
        Me.OrejaComprobanteDinero.Size = New System.Drawing.Size(416, 328)
        Me.OrejaComprobanteDinero.TabIndex = 1
        '
        'OrejaComprobanteDineroDato
        '
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexTitulo)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtTitulo)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.CheckConNumeracionRepetida)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtLetra)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.CmbLetra)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.ETiquetaComentarioImpresion)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexCopia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtCopia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexReferencia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtReferencia)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.CheckConImputarProducto)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.CheckConCalculoPromedio)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.CheckConEntradaSalidaValores)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtObervacion)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexObservacion)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.TexNombre)
        Me.OrejaComprobanteDineroDato.Controls.Add(Me.EqtNombre)
        Me.OrejaComprobanteDineroDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaComprobanteDineroDato.Name = "OrejaComprobanteDineroDato"
        Me.OrejaComprobanteDineroDato.Size = New System.Drawing.Size(408, 302)
        Me.OrejaComprobanteDineroDato.TabIndex = 0
        Me.OrejaComprobanteDineroDato.Text = "Datos del comprobante"
        '
        'TexTitulo
        '
        Me.TexTitulo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTitulo.Location = New System.Drawing.Point(184, 48)
        Me.TexTitulo.MaxLength = 20
        Me.TexTitulo.Name = "TexTitulo"
        Me.TexTitulo.Size = New System.Drawing.Size(208, 20)
        Me.TexTitulo.TabIndex = 2
        Me.TexTitulo.Text = ""
        '
        'EqtTitulo
        '
        Me.EqtTitulo.AutoSize = True
        Me.EqtTitulo.Location = New System.Drawing.Point(16, 48)
        Me.EqtTitulo.Name = "EqtTitulo"
        Me.EqtTitulo.Size = New System.Drawing.Size(166, 16)
        Me.EqtTitulo.TabIndex = 163
        Me.EqtTitulo.Text = "Título del comprobante en imp. :"
        '
        'CheckConNumeracionRepetida
        '
        Me.CheckConNumeracionRepetida.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConNumeracionRepetida.Location = New System.Drawing.Point(184, 152)
        Me.CheckConNumeracionRepetida.Name = "CheckConNumeracionRepetida"
        Me.CheckConNumeracionRepetida.Size = New System.Drawing.Size(200, 16)
        Me.CheckConNumeracionRepetida.TabIndex = 5
        Me.CheckConNumeracionRepetida.Text = "&Numeración repetida distinto sujeto"
        '
        'EqtLetra
        '
        Me.EqtLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtLetra.AutoSize = True
        Me.EqtLetra.Location = New System.Drawing.Point(296, 88)
        Me.EqtLetra.Name = "EqtLetra"
        Me.EqtLetra.Size = New System.Drawing.Size(36, 16)
        Me.EqtLetra.TabIndex = 157
        Me.EqtLetra.Text = "Letra :"
        '
        'CmbLetra
        '
        Me.CmbLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbLetra.Items.AddRange(New Object() {"Sin", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"})
        Me.CmbLetra.Location = New System.Drawing.Point(344, 88)
        Me.CmbLetra.Name = "CmbLetra"
        Me.CmbLetra.Size = New System.Drawing.Size(48, 21)
        Me.CmbLetra.TabIndex = 3
        '
        'ETiquetaComentarioImpresion
        '
        Me.ETiquetaComentarioImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ETiquetaComentarioImpresion.AutoSize = True
        Me.ETiquetaComentarioImpresion.Location = New System.Drawing.Point(248, 120)
        Me.ETiquetaComentarioImpresion.Name = "ETiquetaComentarioImpresion"
        Me.ETiquetaComentarioImpresion.Size = New System.Drawing.Size(148, 16)
        Me.ETiquetaComentarioImpresion.TabIndex = 155
        Me.ETiquetaComentarioImpresion.Text = "Si está configurado imprimir."
        '
        'TexCopia
        '
        Me.TexCopia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCopia.Location = New System.Drawing.Point(184, 120)
        Me.TexCopia.Name = "TexCopia"
        Me.TexCopia.Size = New System.Drawing.Size(56, 20)
        Me.TexCopia.TabIndex = 4
        Me.TexCopia.Text = "1"
        Me.TexCopia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtCopia
        '
        Me.EqtCopia.AutoSize = True
        Me.EqtCopia.Location = New System.Drawing.Point(16, 120)
        Me.EqtCopia.Name = "EqtCopia"
        Me.EqtCopia.Size = New System.Drawing.Size(154, 16)
        Me.EqtCopia.TabIndex = 154
        Me.EqtCopia.Text = "Número de copias impresión :"
        '
        'TexReferencia
        '
        Me.TexReferencia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexReferencia.Location = New System.Drawing.Point(184, 88)
        Me.TexReferencia.MaxLength = 3
        Me.TexReferencia.Name = "TexReferencia"
        Me.TexReferencia.Size = New System.Drawing.Size(56, 20)
        Me.TexReferencia.TabIndex = 2
        Me.TexReferencia.Text = ""
        '
        'EqtReferencia
        '
        Me.EqtReferencia.AutoSize = True
        Me.EqtReferencia.Location = New System.Drawing.Point(16, 88)
        Me.EqtReferencia.Name = "EqtReferencia"
        Me.EqtReferencia.Size = New System.Drawing.Size(84, 16)
        Me.EqtReferencia.TabIndex = 152
        Me.EqtReferencia.Text = "Referencia (R) :"
        '
        'CheckConImputarProducto
        '
        Me.CheckConImputarProducto.Enabled = False
        Me.CheckConImputarProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConImputarProducto.Location = New System.Drawing.Point(32, 264)
        Me.CheckConImputarProducto.Name = "CheckConImputarProducto"
        Me.CheckConImputarProducto.Size = New System.Drawing.Size(216, 16)
        Me.CheckConImputarProducto.TabIndex = 9
        Me.CheckConImputarProducto.Text = "I&mputar a comprobantes de productos"
        '
        'CheckConCalculoPromedio
        '
        Me.CheckConCalculoPromedio.Enabled = False
        Me.CheckConCalculoPromedio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConCalculoPromedio.Location = New System.Drawing.Point(48, 240)
        Me.CheckConCalculoPromedio.Name = "CheckConCalculoPromedio"
        Me.CheckConCalculoPromedio.Size = New System.Drawing.Size(160, 16)
        Me.CheckConCalculoPromedio.TabIndex = 8
        Me.CheckConCalculoPromedio.Text = "&Fecha promedio"
        '
        'CheckConEntradaSalidaValores
        '
        Me.CheckConEntradaSalidaValores.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConEntradaSalidaValores.Location = New System.Drawing.Point(32, 216)
        Me.CheckConEntradaSalidaValores.Name = "CheckConEntradaSalidaValores"
        Me.CheckConEntradaSalidaValores.Size = New System.Drawing.Size(176, 16)
        Me.CheckConEntradaSalidaValores.TabIndex = 7
        Me.CheckConEntradaSalidaValores.Text = "&Ingreso/Egreso de valores"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 160)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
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
        Me.TexObservacion.Size = New System.Drawing.Size(376, 20)
        Me.TexObservacion.TabIndex = 6
        Me.TexObservacion.Text = ""
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(184, 16)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.Size = New System.Drawing.Size(208, 20)
        Me.TexNombre.TabIndex = 1
        Me.TexNombre.Text = ""
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 16)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(170, 16)
        Me.EqtNombre.TabIndex = 132
        Me.EqtNombre.Text = "Nombre comprobante de dinero :"
        '
        'OrejaComprobanteDineroCuenta
        '
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.CheckPrevisualizar)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.EqtComentario)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.EqtImpresora)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.CmbImpresora)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.DisCartera)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.DisMovimiento)
        Me.OrejaComprobanteDineroCuenta.Controls.Add(Me.DisImpresión)
        Me.OrejaComprobanteDineroCuenta.Location = New System.Drawing.Point(4, 22)
        Me.OrejaComprobanteDineroCuenta.Name = "OrejaComprobanteDineroCuenta"
        Me.OrejaComprobanteDineroCuenta.Size = New System.Drawing.Size(408, 302)
        Me.OrejaComprobanteDineroCuenta.TabIndex = 1
        Me.OrejaComprobanteDineroCuenta.Text = "Datos de cuenta"
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(232, 224)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(80, 16)
        Me.CheckPrevisualizar.TabIndex = 19
        Me.CheckPrevisualizar.Text = "&Previsualizar"
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(216, 96)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(176, 120)
        Me.EqtComentario.TabIndex = 139
        Me.EqtComentario.Text = "El Movimiento indica con quién se realiza el movimiento a o desde la cartera. La Ope" & _
        "ración indica si los valores se restan o suman en cartera y en la contraparte se" & _
        "leccionada en Movimiento se realiza la operación inversa en saldo de cta cte, excep" & _
        "to Entrada/Salida."
        '
        'EqtImpresora
        '
        Me.EqtImpresora.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImpresora.AutoSize = True
        Me.EqtImpresora.Location = New System.Drawing.Point(224, 248)
        Me.EqtImpresora.Name = "EqtImpresora"
        Me.EqtImpresora.Size = New System.Drawing.Size(113, 16)
        Me.EqtImpresora.TabIndex = 138
        Me.EqtImpresora.Text = "Selección impresora :"
        '
        'CmbImpresora
        '
        Me.CmbImpresora.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpresora.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpresora.Items.AddRange(New Object() {"Seleccionar impresora"})
        Me.CmbImpresora.Location = New System.Drawing.Point(216, 264)
        Me.CmbImpresora.Name = "CmbImpresora"
        Me.CmbImpresora.Size = New System.Drawing.Size(176, 20)
        Me.CmbImpresora.TabIndex = 20
        '
        'DisCartera
        '
        Me.DisCartera.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisCartera.Controls.Add(Me.OpnSuma)
        Me.DisCartera.Controls.Add(Me.OpnResta)
        Me.DisCartera.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisCartera.Location = New System.Drawing.Point(208, 24)
        Me.DisCartera.Name = "DisCartera"
        Me.DisCartera.Size = New System.Drawing.Size(184, 48)
        Me.DisCartera.TabIndex = 136
        Me.DisCartera.TabStop = False
        Me.DisCartera.Text = "Operación cartera (R)"
        '
        'OpnSuma
        '
        Me.OpnSuma.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpnSuma.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnSuma.Location = New System.Drawing.Point(104, 24)
        Me.OpnSuma.Name = "OpnSuma"
        Me.OpnSuma.Size = New System.Drawing.Size(56, 16)
        Me.OpnSuma.TabIndex = 15
        Me.OpnSuma.Text = "Sum&a"
        '
        'OpnResta
        '
        Me.OpnResta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpnResta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnResta.Location = New System.Drawing.Point(16, 24)
        Me.OpnResta.Name = "OpnResta"
        Me.OpnResta.Size = New System.Drawing.Size(64, 16)
        Me.OpnResta.TabIndex = 14
        Me.OpnResta.Text = "&Resta"
        '
        'DisMovimiento
        '
        Me.DisMovimiento.Controls.Add(Me.OpnEntradaSalida)
        Me.DisMovimiento.Controls.Add(Me.OpnBanco)
        Me.DisMovimiento.Controls.Add(Me.OpnProveedor)
        Me.DisMovimiento.Controls.Add(Me.OpnCliente)
        Me.DisMovimiento.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisMovimiento.Location = New System.Drawing.Point(24, 24)
        Me.DisMovimiento.Name = "DisMovimiento"
        Me.DisMovimiento.Size = New System.Drawing.Size(176, 128)
        Me.DisMovimiento.TabIndex = 135
        Me.DisMovimiento.TabStop = False
        Me.DisMovimiento.Text = "Movimiento de cartera con (R)"
        '
        'OpnEntradaSalida
        '
        Me.OpnEntradaSalida.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnEntradaSalida.Location = New System.Drawing.Point(24, 96)
        Me.OpnEntradaSalida.Name = "OpnEntradaSalida"
        Me.OpnEntradaSalida.Size = New System.Drawing.Size(128, 16)
        Me.OpnEntradaSalida.TabIndex = 13
        Me.OpnEntradaSalida.Text = "&Entrada/Salida"
        '
        'OpnBanco
        '
        Me.OpnBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnBanco.Location = New System.Drawing.Point(24, 72)
        Me.OpnBanco.Name = "OpnBanco"
        Me.OpnBanco.Size = New System.Drawing.Size(128, 16)
        Me.OpnBanco.TabIndex = 12
        Me.OpnBanco.Text = "&Banco o Caja"
        '
        'OpnProveedor
        '
        Me.OpnProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnProveedor.Location = New System.Drawing.Point(24, 48)
        Me.OpnProveedor.Name = "OpnProveedor"
        Me.OpnProveedor.Size = New System.Drawing.Size(128, 16)
        Me.OpnProveedor.TabIndex = 11
        Me.OpnProveedor.Text = "Pro&veedor"
        '
        'OpnCliente
        '
        Me.OpnCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnCliente.Location = New System.Drawing.Point(24, 24)
        Me.OpnCliente.Name = "OpnCliente"
        Me.OpnCliente.Size = New System.Drawing.Size(128, 16)
        Me.OpnCliente.TabIndex = 10
        Me.OpnCliente.Text = "Clie&nte"
        '
        'DisImpresión
        '
        Me.DisImpresión.Controls.Add(Me.OpnPregunta)
        Me.DisImpresión.Controls.Add(Me.OpnImprime)
        Me.DisImpresión.Controls.Add(Me.OpnNoImprime)
        Me.DisImpresión.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpresión.Location = New System.Drawing.Point(24, 168)
        Me.DisImpresión.Name = "DisImpresión"
        Me.DisImpresión.Size = New System.Drawing.Size(176, 104)
        Me.DisImpresión.TabIndex = 134
        Me.DisImpresión.TabStop = False
        Me.DisImpresión.Text = "Configuración impresión (R)"
        '
        'OpnPregunta
        '
        Me.OpnPregunta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnPregunta.Location = New System.Drawing.Point(24, 72)
        Me.OpnPregunta.Name = "OpnPregunta"
        Me.OpnPregunta.Size = New System.Drawing.Size(120, 16)
        Me.OpnPregunta.TabIndex = 18
        Me.OpnPregunta.Text = "&Pregunta"
        '
        'OpnImprime
        '
        Me.OpnImprime.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnImprime.Location = New System.Drawing.Point(24, 48)
        Me.OpnImprime.Name = "OpnImprime"
        Me.OpnImprime.Size = New System.Drawing.Size(120, 16)
        Me.OpnImprime.TabIndex = 17
        Me.OpnImprime.Text = "&Imprime"
        '
        'OpnNoImprime
        '
        Me.OpnNoImprime.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnNoImprime.Location = New System.Drawing.Point(24, 24)
        Me.OpnNoImprime.Name = "OpnNoImprime"
        Me.OpnNoImprime.Size = New System.Drawing.Size(120, 16)
        Me.OpnNoImprime.TabIndex = 16
        Me.OpnNoImprime.Text = "N&o imprime"
        '
        'NComprobanteDinero
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(584, 430)
        Me.Controls.Add(Me.OrejaComprobanteDinero)
        Me.Controls.Add(Me.EqtSeleccionComprobante)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbComprobante)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "NComprobanteDinero"
        Me.Text = "Nuevo/Modificar/Eliminar configuración comprobante de dinero"
        Me.OrejaComprobanteDinero.ResumeLayout(False)
        Me.OrejaComprobanteDineroDato.ResumeLayout(False)
        Me.OrejaComprobanteDineroCuenta.ResumeLayout(False)
        Me.DisCartera.ResumeLayout(False)
        Me.DisMovimiento.ResumeLayout(False)
        Me.DisImpresión.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionComprobanteDinero As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NComprobanteDinero_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        frmMaestro.BtnNComprobanteDinero.Enabled = True
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(13).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub NComprobanteDinero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "money")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionComprobanteDinero = ""
    End Sub

    Private Sub NComprobanteDinero_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada comprobante de dinero
            CmbComprobante.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreComprobanteDinero").ToString = CmtCDCompensacion Then CmbComprobante.Items.Add(FTbl("NombreComprobanteDinero").ToString)
            Next
            ' impresoras instaladas
            'For Ciclo = 0 To PrintDocument.PrinterSettings.InstalledPrinters.Count - 1
            'CmbImpresora.Items.Add(PrintDocument.PrinterSettings.InstalledPrinters.Item(Ciclo).ToString)
            'Next
            For Ciclo = 0 To Printing.PrinterSettings.InstalledPrinters.Count - 1
                CmbImpresora.Items.Add(Printing.PrinterSettings.InstalledPrinters.Item(Ciclo).ToString)
            Next
            If SeleccionComprobanteDinero <> "" Then
                CambioInterno = True
                CmbComprobante.Text = SeleccionComprobanteDinero
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbComprobante.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    TexNombre.Text = FTbl("NombreComprobanteDinero").ToString
                    TexReferencia.Text = FTbl("Referencia").ToString
                    TexTitulo.Text = FTbl("Titulo").ToString
                    TexCopia.Text = FTbl("Copias").ToString
                    CmbLetra.Text = FTbl("Letra").ToString
                    If CBool(FTbl("ConRecepciónValores").ToString) Then
                        CheckConEntradaSalidaValores.Checked = True
                    Else
                        CheckConEntradaSalidaValores.Checked = False
                    End If
                    If CBool(FTbl("ConCalculoPromedio").ToString) Then
                        CheckConCalculoPromedio.Checked = True
                    Else
                        CheckConCalculoPromedio.Checked = False
                    End If
                    If CBool(FTbl("ConImputarProducto").ToString) Then
                        CheckConImputarProducto.Checked = True
                    Else
                        CheckConImputarProducto.Checked = False
                    End If
                    If CBool(FTbl("ConNumeracionRepetida").ToString) Then
                        CheckConNumeracionRepetida.Checked = True
                    Else
                        CheckConNumeracionRepetida.Checked = False
                    End If
                    If FTbl("MovimientoConCartera").ToString = "Cliente" Then
                        OpnCliente.Checked = True
                    ElseIf FTbl("MovimientoConCartera").ToString = "Proveedor" Then
                        OpnProveedor.Checked = True
                    ElseIf FTbl("MovimientoConCartera").ToString = "Banco" Then
                        OpnBanco.Checked = True
                    ElseIf FTbl("MovimientoConCartera").ToString = "Salida/Entrada" Then
                        OpnEntradaSalida.Checked = True
                    End If
                    If FTbl("OperacionEnCartera").ToString = "Suma" Then
                        OpnSuma.Checked = True
                    ElseIf FTbl("OperacionEnCartera").ToString = "Resta" Then
                        OpnResta.Checked = True
                    End If
                    If FTbl("ConfiguracionImpresion").ToString = "No imprime" Then
                        OpnNoImprime.Checked = True
                    ElseIf FTbl("ConfiguracionImpresion").ToString = "Imprime" Then
                        OpnImprime.Checked = True
                    ElseIf FTbl("ConfiguracionImpresion").ToString = "Pregunta" Then
                        OpnPregunta.Checked = True
                    End If
                    CmbImpresora.Text = FTbl("TipoImpresora").ToString
                    CheckPrevisualizar.Checked = CBool(FTbl("ConPrevisualizar").ToString)
                    TexObservacion.Text = FTbl("Observacion").ToString
                    TexUsuario.Text = FTbl("Usuario").ToString
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                    ' Llevar foco a caja de texto
                    TexNombre.Focus()
                End If
                Cursor = Cursors.Default
            End If
            ' Activar botón modificar en caso de haber algo seleccionado
            If CmbComprobante.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionComprobanteDinero = CmbComprobante.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaComprobanteDineroDato.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        For Each c As RadioButton In Me.DisMovimiento.Controls
            If TypeOf c Is RadioButton Then c.Checked = False
        Next
        For Each c As RadioButton In Me.DisImpresión.Controls
            If TypeOf c Is RadioButton Then c.Checked = False
        Next
        OpnSuma.Checked = False
        OpnResta.Checked = False
        CheckConEntradaSalidaValores.Checked = False
        CheckConCalculoPromedio.Checked = False
        CheckConImputarProducto.Checked = False
        CheckPrevisualizar.Checked = False
        CheckConNumeracionRepetida.Checked = False
        CmbImpresora.Text = ""
        TexUsuario.Text = ""
    End Sub

    Private Sub TexCopia_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCopia.TextChanged
        DatosNoGuardados = True
        If TexCopia.Text = "" Or TexCopia.Text = "0" Then TexCopia.Text = "1"
    End Sub

    Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

  Private Sub ChcConEntradaSalidaValores_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckConEntradaSalidaValores.CheckedChanged
    DatosNoGuardados = True
    If CheckConEntradaSalidaValores.Checked Then
      CheckConCalculoPromedio.Enabled = True
    Else
      CheckConCalculoPromedio.Enabled = False
      CheckConCalculoPromedio.Checked = False
    End If
  End Sub

  Private Sub ChcConCalculoPromedio_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckConCalculoPromedio.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub ChcConImputarProducto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckConImputarProducto.CheckedChanged
    DatosNoGuardados = True
    'If CheckConImputarProducto.Enabled Then
    'CheckConImputarProducto.Checked = True
    'Else
    'CheckConImputarProducto.Checked = False
    'End If
    CheckConImputarProducto.Checked = CheckConImputarProducto.Enabled
  End Sub

  Private Sub TexReferencia_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexReferencia.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnResta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnResta.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnSuma_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnSuma.CheckedChanged
    DatosNoGuardados = True
  End Sub
  Private Sub CmbImpresora_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpresora.SelectedIndexChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnNoImprime_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnNoImprime.CheckedChanged
    DatosNoGuardados = True
    If OpnNoImprime.Checked Then
      CheckPrevisualizar.Enabled = False
      CheckPrevisualizar.Checked = False
      CmbImpresora.Enabled = False
      TexCopia.Enabled = False
    Else
      CheckPrevisualizar.Enabled = True
      CmbImpresora.Enabled = True
      TexCopia.Enabled = True
    End If
  End Sub

  Private Sub OpnImprime_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnImprime.CheckedChanged
    SunManejoControlTipoImpresora(OpnImprime)
  End Sub

  Private Sub OpnPregunta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnPregunta.CheckedChanged
    SunManejoControlTipoImpresora(OpnPregunta)
  End Sub

  Private Sub SunManejoControlTipoImpresora(ByVal ControlOpn As RadioButton)
    DatosNoGuardados = True
    'If ControlOpn.Checked Then
    'CheckPrevisualizar.Enabled = True
    'CmbImpresora.Enabled = True
    'TexCopia.Enabled = True
    'Else
    'CheckPrevisualizar.Enabled = False
    'CmbImpresora.Enabled = False
    'TexCopia.Enabled = False
    'End If
    CheckPrevisualizar.Enabled = ControlOpn.Checked
    CmbImpresora.Enabled = ControlOpn.Checked
    TexCopia.Enabled = ControlOpn.Checked
  End Sub

  Private Sub OpnCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnCliente.CheckedChanged
    DatosNoGuardados = True
    'If OpnCliente.Checked Then
    'CheckConImputarProducto.Enabled = True
    'CheckConImputarProducto.Checked = True
    'Else
    'CheckConImputarProducto.Enabled = False
    'CheckConImputarProducto.Checked = False
    'End If
    CheckConImputarProducto.Enabled = Not OpnCliente.Checked
    CheckConImputarProducto.Checked = Not OpnCliente.Checked
  End Sub

  Private Sub OpnProveedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnProveedor.CheckedChanged
    DatosNoGuardados = True
    'If OpnProveedor.Checked Then
    'CheckConImputarProducto.Enabled = True
    'CheckConImputarProducto.Checked = True
    'Else
    'CheckConImputarProducto.Enabled = False
    'CheckConImputarProducto.Checked = False
    'End If
    CheckConImputarProducto.Enabled = Not OpnProveedor.Checked
    CheckConImputarProducto.Checked = Not OpnProveedor.Checked
  End Sub

  Private Sub OpnBanco_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnBanco.CheckedChanged
    DatosNoGuardados = True
    'If Not OpnBanco.Checked Then
    'CheckConImputarProducto.Enabled = True
    'CheckConImputarProducto.Checked = True
    'Else
    'CheckConImputarProducto.Enabled = False
    'CheckConImputarProducto.Checked = False
    'End If
    CheckConImputarProducto.Enabled = Not OpnBanco.Checked
    CheckConImputarProducto.Checked = Not OpnBanco.Checked
  End Sub

  Private Sub OpnEntradaSalida_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnEntradaSalida.CheckedChanged
    DatosNoGuardados = True
    'If Not OpnEntradaSalida.Checked Then
    'CheckConImputarProducto.Enabled = True
    'CheckConImputarProducto.Checked = True
    'Else
    'CheckConImputarProducto.Enabled = False
    'CheckConImputarProducto.Checked = False
    'End If
    CheckConImputarProducto.Enabled = Not OpnEntradaSalida.Checked
    CheckConImputarProducto.Checked = Not OpnEntradaSalida.Checked
  End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
      If CmbComprobante.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "del comprobante de dinero " & StrConv(CmbComprobante.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar registro en pantalla
          SubLimpiarTex()
          ' Borrar el banco en la combinada
          CmbComprobante.Items.Remove(CmbComprobante.Text)
          ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
          '' Indicar que fue con éxito
          'MessageBox.Show(CmtEliminado, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
    Dim Continuar As Boolean = True
    Try
      ' Si la combinada de seleccion de comprobante no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      ' Saber también si está configurado preguntar
      If CmbComprobante.Text <> "" And PreguntarCrearModificar Then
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
        SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero")
        Dim FNTbl As DataRow = TTbl.NewRow()
        ' Si se imprime y no hay una impresora seleccionada no continuar
        If (OpnImprime.Checked Or OpnPregunta.Checked) And (CmbImpresora.Text = "" Or CmbImpresora.Text = "Seleccionar impresora") Then
          MessageBox.Show(CmtNoImpresoraSeleccion, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
          ' Si el nombre es igual a extracción de valores del banco no permitir registración
        ElseIf TexNombre.Text.ToLower = CmtCDExtraccion Or TexReferencia.Text.ToUpper = EXT Then
          MessageBox.Show(CmtNoRefNombreComprobante, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
          ' Crear datos del registro
          FNTbl("NombreComprobanteDinero") = TexNombre.Text
          FNTbl("Referencia") = TexReferencia.Text
          FNTbl("Titulo") = TexTitulo.Text
          FNTbl("Letra") = CmbLetra.Text
          'If CheckConEntradaSalidaValores.Checked Then
          'FNTbl("ConRecepciónValores") = True
          'Else
          'FNTbl("ConRecepciónValores") = False
          'End If
          FNTbl("ConRecepciónValores") = CheckConEntradaSalidaValores.Checked
          'If CheckConCalculoPromedio.Checked Then
          'FNTbl("ConCalculoPromedio") = True
          'Else
          'FNTbl("ConCalculoPromedio") = False
          'End If
          FNTbl("ConCalculoPromedio") = CheckConCalculoPromedio.Checked
          'If CheckConImputarProducto.Checked Then
          'FNTbl("ConImputarProducto") = True
          'Else
          'FNTbl("ConImputarProducto") = False
          'End If
          FNTbl("ConImputarProducto") = CheckConImputarProducto.Checked
          'If CheckConNumeracionRepetida.Checked Then
          'FNTbl("ConNumeracionRepetida") = True
          'Else
          'FNTbl("ConNumeracionRepetida") = False
          'End If
          FNTbl("ConNumeracionRepetida") = CheckConNumeracionRepetida.Checked
          If OpnCliente.Checked Then
            FNTbl("MovimientoConCartera") = "Cliente"
          ElseIf OpnProveedor.Checked Then
            FNTbl("MovimientoConCartera") = "Proveedor"
          ElseIf OpnBanco.Checked Then
            FNTbl("MovimientoConCartera") = "Banco"
          ElseIf OpnEntradaSalida.Checked Then
            FNTbl("MovimientoConCartera") = "Entrada/Salida"
          End If
          If OpnSuma.Checked Then
            FNTbl("OperacionEnCartera") = "Suma"
          ElseIf OpnResta.Checked Then
            FNTbl("OperacionEnCartera") = "Resta"
          End If
          If OpnNoImprime.Checked Then
            FNTbl("ConfiguracionImpresion") = "No imprime"
            FNTbl("TipoImpresora") = ""
            FNTbl("ConPrevisualizar") = False
          ElseIf OpnImprime.Checked Then
            FNTbl("ConfiguracionImpresion") = "Imprime"
            FNTbl("TipoImpresora") = CmbImpresora.Text
            FNTbl("ConPrevisualizar") = CheckPrevisualizar.Checked
          ElseIf OpnPregunta.Checked Then
            FNTbl("ConfiguracionImpresion") = "Pregunta"
            FNTbl("TipoImpresora") = CmbImpresora.Text
            FNTbl("ConPrevisualizar") = CheckPrevisualizar.Checked
          End If
          If Not TexCopia.ReadOnly Then
            FNTbl("Copias") = CInt(TexCopia.Text)
          Else
            FNTbl("Copias") = 1
          End If
          FNTbl("Observacion") = TexObservacion.Text
          FNTbl("Usuario") = UsuarioActual
          ' nueva fila a la tabla
          TTbl.Rows.Add(FNTbl)
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Ingresar valor a combinada
          CmbComprobante.Items.Add(TexNombre.Text)
          ' Cambiar el nombre
          CambioInterno = True
          CmbComprobante.Text = TexNombre.Text
          CambioInterno = False
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
        End If
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      MessageBox.Show(CmtNoRepetirDatoComprobante & vbCrLf & vbCrLf & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificar.Click
    Dim Continuar As Boolean = True
    Try
      ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
      If CmbComprobante.Text = "" Then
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
          ' Si se imprime y no hay una impresora seleccionada no continuar
          If (OpnImprime.Checked Or OpnPregunta.Checked) And (CmbImpresora.Text = "" Or CmbImpresora.Text = "Seleccionar impresora") Then
            MessageBox.Show(CmtNoImpresoraSeleccion, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
          Else
            Cursor = Cursors.WaitCursor
            ' Abrir tabla
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
            Dim FTbl As DataRow = TTbl.Rows(0)
            ' Si el nombre es igual a extracción de valores del banco no permitir registración
            If TexNombre.Text.ToLower = CmtCDExtraccion Or TexReferencia.Text.ToUpper = EXT Then
              MessageBox.Show(CmtNoRefNombreComprobante, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
              ' Registrar las modificaciones
              FTbl("NombreComprobanteDinero") = TexNombre.Text
              FTbl("Referencia") = TexReferencia.Text
              FTbl("Titulo") = TexTitulo.Text
              FTbl("Letra") = CmbLetra.Text

              'If CheckConEntradaSalidaValores.Checked Then
              'FTbl("ConRecepciónValores") = True
              'Else
              'FTbl("ConRecepciónValores") = False
              'End If
              FTbl("ConRecepciónValores") = CheckConEntradaSalidaValores.Checked

              'If CheckConCalculoPromedio.Checked Then
              'FTbl("ConCalculoPromedio") = True
              'Else
              'FTbl("ConCalculoPromedio") = False
              'End If
              FTbl("ConCalculoPromedio") = CheckConCalculoPromedio.Checked

              'If CheckConImputarProducto.Checked Then
              'FTbl("ConImputarProducto") = True
              'Else
              'FTbl("ConImputarProducto") = False
              'End If
              FTbl("ConImputarProducto") = CheckConImputarProducto.Checked

              'If CheckConNumeracionRepetida.Checked Then
              'FTbl("ConNumeracionRepetida") = True
              'Else
              'FTbl("ConNumeracionRepetida") = False
              'End If
              FTbl("ConNumeracionRepetida") = CheckConNumeracionRepetida.Checked

              If OpnCliente.Checked Then
                FTbl("MovimientoConCartera") = "Cliente"
              ElseIf OpnProveedor.Checked Then
                FTbl("MovimientoConCartera") = "Proveedor"
              ElseIf OpnBanco.Checked Then
                FTbl("MovimientoConCartera") = "Banco"
              ElseIf OpnEntradaSalida.Checked Then
                FTbl("MovimientoConCartera") = "Entrada/Salida"
              End If
              If OpnSuma.Checked Then
                FTbl("OperacionEnCartera") = "Suma"
              ElseIf OpnResta.Checked Then
                FTbl("OperacionEnCartera") = "Resta"
              End If
              If OpnNoImprime.Checked Then
                FTbl("ConfiguracionImpresion") = "No imprime"
                FTbl("TipoImpresora") = ""
                FTbl("ConPrevisualizar") = False
              ElseIf OpnImprime.Checked Then
                FTbl("ConfiguracionImpresion") = "Imprime"
                FTbl("TipoImpresora") = CmbImpresora.Text
                FTbl("ConPrevisualizar") = CheckPrevisualizar.Checked
              ElseIf OpnPregunta.Checked Then
                FTbl("ConfiguracionImpresion") = "Pregunta"
                FTbl("TipoImpresora") = CmbImpresora.Text
                FTbl("ConPrevisualizar") = CheckPrevisualizar.Checked
              End If
              If Not TexCopia.ReadOnly Then
                FTbl("Copias") = CInt(TexCopia.Text)
              Else
                FTbl("Copias") = 1
              End If
              FTbl("Observacion") = TexObservacion.Text
              FTbl("Usuario") = UsuarioActual
              ' datos a base
              BDTbl.Update(TTbl)
              TTbl.AcceptChanges()
              ' Indicar que fue con éxito
              MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                              MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
              ' Saber si se modificó la clave primaria
              If TexNombre.Text <> CmbComprobante.Text Then
                ' Cambió el nombre
                ' Modificar la lista y seleccionar el nuevo
                CambioInterno = True
                With CmbComprobante
                  .Items.Add(TexNombre.Text)
                  .Items.Remove(.Text)
                  .Text = TexNombre.Text
                End With
                CambioInterno = False
                ' Deshabilitar la funcion no guardados
                DatosNoGuardados = False
              End If
            End If
            Cursor = Cursors.Default
          End If
        End If
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(CmtNoRepetirDatoComprobante & vbCrLf & vbCrLf & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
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

  Private Sub CmbComprobante_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbComprobante.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub NComprobanteDinero_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcPrevisualizar_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckPrevisualizar.CheckedChanged
    DatosNoGuardados = True
  End Sub

    Private Sub TexReferencia_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexReferencia.KeyPress
        If e.KeyChar >= "a"c And e.KeyChar <= "z"c Then
            ' si no ignoramos esta pulsación, tendremos dos
            e.Handled = True
            ' enviar la nueva tecla
            SendKeys.Send(StrConv(e.KeyChar.ToString, VbStrConv.UpperCase))
        End If
    End Sub

    Private Sub NComprobanteDinero_VisibleChanged(sender As Object, e As System.EventArgs) Handles Me.VisibleChanged
        SubLimpiarTex()
        'CmbComprobante.Items.Clear()
        ' inicialización
        DatosNoGuardados = False
    End Sub

End Class
