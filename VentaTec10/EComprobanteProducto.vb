Public Class EComprobanteProducto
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
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents CmbLetra As System.Windows.Forms.ComboBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents EqtListaPrecio As System.Windows.Forms.Label
    Friend WithEvents EqtVendedor As System.Windows.Forms.Label
    Friend WithEvents EqtCuentaCorriente As System.Windows.Forms.Label
    Friend WithEvents EqtDescuento As System.Windows.Forms.Label
    Friend WithEvents TexDescuento As System.Windows.Forms.TextBox
    Friend WithEvents EqtGuion As System.Windows.Forms.Label
    Friend WithEvents TexPuntoVenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents TexNumero As System.Windows.Forms.TextBox
    Friend WithEvents EqtFecha As System.Windows.Forms.Label
    Friend WithEvents TexFecha As System.Windows.Forms.TextBox
    Friend WithEvents EqtSeleccionTransportista As System.Windows.Forms.Label
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Public WithEvents CmbListaPrecio As System.Windows.Forms.ComboBox
    Public WithEvents CmbVendedor As System.Windows.Forms.ComboBox
    Friend WithEvents CmbTransportista As System.Windows.Forms.ComboBox
    Friend WithEvents EqtClienteProveedor As System.Windows.Forms.Label
    Friend WithEvents CmbClienteProveedor As System.Windows.Forms.ComboBox
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents BtnSiguiente As System.Windows.Forms.Button
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Friend WithEvents CmbCuentaCorriente As System.Windows.Forms.ComboBox
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Imagen1 = New System.Windows.Forms.PictureBox()
        Me.BtnSiguiente = New System.Windows.Forms.Button()
        Me.EqtLetra = New System.Windows.Forms.Label()
        Me.CmbLetra = New System.Windows.Forms.ComboBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtListaPrecio = New System.Windows.Forms.Label()
        Me.EqtVendedor = New System.Windows.Forms.Label()
        Me.EqtCuentaCorriente = New System.Windows.Forms.Label()
        Me.EqtDescuento = New System.Windows.Forms.Label()
        Me.TexDescuento = New System.Windows.Forms.TextBox()
        Me.EqtGuion = New System.Windows.Forms.Label()
        Me.TexPuntoVenta = New System.Windows.Forms.TextBox()
        Me.EqtNumero = New System.Windows.Forms.Label()
        Me.TexNumero = New System.Windows.Forms.TextBox()
        Me.EqtFecha = New System.Windows.Forms.Label()
        Me.TexFecha = New System.Windows.Forms.TextBox()
        Me.EqtSeleccionTransportista = New System.Windows.Forms.Label()
        Me.EqtComprobante = New System.Windows.Forms.Label()
        Me.CmbListaPrecio = New System.Windows.Forms.ComboBox()
        Me.CmbVendedor = New System.Windows.Forms.ComboBox()
        Me.CmbTransportista = New System.Windows.Forms.ComboBox()
        Me.EqtClienteProveedor = New System.Windows.Forms.Label()
        Me.CmbClienteProveedor = New System.Windows.Forms.ComboBox()
        Me.CmbComprobante = New System.Windows.Forms.ComboBox()
        Me.TexReferencia = New System.Windows.Forms.TextBox()
        Me.EqtReferencia = New System.Windows.Forms.Label()
        Me.CmbCuentaCorriente = New System.Windows.Forms.ComboBox()
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(584, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 171
        Me.Imagen1.TabStop = False
        '
        'BtnSiguiente
        '
        Me.BtnSiguiente.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSiguiente.Enabled = False
        Me.BtnSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnSiguiente.Location = New System.Drawing.Point(544, 56)
        Me.BtnSiguiente.Name = "BtnSiguiente"
        Me.BtnSiguiente.Size = New System.Drawing.Size(112, 32)
        Me.BtnSiguiente.TabIndex = 12
        Me.BtnSiguiente.Text = "&Siguiente"
        '
        'EqtLetra
        '
        Me.EqtLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtLetra.AutoSize = True
        Me.EqtLetra.Location = New System.Drawing.Point(344, 168)
        Me.EqtLetra.Name = "EqtLetra"
        Me.EqtLetra.Size = New System.Drawing.Size(37, 13)
        Me.EqtLetra.TabIndex = 253
        Me.EqtLetra.Text = "Letra :"
        '
        'CmbLetra
        '
        Me.CmbLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbLetra.Items.AddRange(New Object() {"Sin", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"})
        Me.CmbLetra.Location = New System.Drawing.Point(384, 168)
        Me.CmbLetra.Name = "CmbLetra"
        Me.CmbLetra.Size = New System.Drawing.Size(48, 21)
        Me.CmbLetra.TabIndex = 8
        '
        'EqtObervacion
        '
        Me.EqtObervacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 240)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(166, 13)
        Me.EqtObervacion.TabIndex = 251
        Me.EqtObervacion.Text = "Observaciones del comprobante :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 256)
        Me.TexObservacion.MaxLength = 255
        Me.TexObservacion.Multiline = True
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TexObservacion.Size = New System.Drawing.Size(512, 48)
        Me.TexObservacion.TabIndex = 11
        '
        'EqtListaPrecio
        '
        Me.EqtListaPrecio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtListaPrecio.AutoSize = True
        Me.EqtListaPrecio.Location = New System.Drawing.Point(296, 112)
        Me.EqtListaPrecio.Name = "EqtListaPrecio"
        Me.EqtListaPrecio.Size = New System.Drawing.Size(169, 13)
        Me.EqtListaPrecio.TabIndex = 248
        Me.EqtListaPrecio.Text = "Lista de precio/Precio por cliente :"
        '
        'EqtVendedor
        '
        Me.EqtVendedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtVendedor.AutoSize = True
        Me.EqtVendedor.Location = New System.Drawing.Point(296, 64)
        Me.EqtVendedor.Name = "EqtVendedor"
        Me.EqtVendedor.Size = New System.Drawing.Size(59, 13)
        Me.EqtVendedor.TabIndex = 246
        Me.EqtVendedor.Text = "Vendedor :"
        '
        'EqtCuentaCorriente
        '
        Me.EqtCuentaCorriente.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCuentaCorriente.AutoSize = True
        Me.EqtCuentaCorriente.Location = New System.Drawing.Point(296, 16)
        Me.EqtCuentaCorriente.Name = "EqtCuentaCorriente"
        Me.EqtCuentaCorriente.Size = New System.Drawing.Size(119, 13)
        Me.EqtCuentaCorriente.TabIndex = 245
        Me.EqtCuentaCorriente.Text = "Plazo cuenta corriente :"
        '
        'EqtDescuento
        '
        Me.EqtDescuento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtDescuento.AutoSize = True
        Me.EqtDescuento.Location = New System.Drawing.Point(264, 208)
        Me.EqtDescuento.Name = "EqtDescuento"
        Me.EqtDescuento.Size = New System.Drawing.Size(160, 13)
        Me.EqtDescuento.TabIndex = 241
        Me.EqtDescuento.Text = "Descuento porcentual global % :"
        '
        'TexDescuento
        '
        Me.TexDescuento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDescuento.Location = New System.Drawing.Point(432, 208)
        Me.TexDescuento.MaxLength = 11
        Me.TexDescuento.Name = "TexDescuento"
        Me.TexDescuento.Size = New System.Drawing.Size(96, 20)
        Me.TexDescuento.TabIndex = 10
        Me.TexDescuento.Text = "0"
        Me.TexDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtGuion
        '
        Me.EqtGuion.AutoSize = True
        Me.EqtGuion.Location = New System.Drawing.Point(165, 171)
        Me.EqtGuion.Name = "EqtGuion"
        Me.EqtGuion.Size = New System.Drawing.Size(10, 13)
        Me.EqtGuion.TabIndex = 239
        Me.EqtGuion.Text = "-"
        '
        'TexPuntoVenta
        '
        Me.TexPuntoVenta.Location = New System.Drawing.Point(80, 168)
        Me.TexPuntoVenta.MaxLength = 4
        Me.TexPuntoVenta.Name = "TexPuntoVenta"
        Me.TexPuntoVenta.Size = New System.Drawing.Size(80, 20)
        Me.TexPuntoVenta.TabIndex = 6
        Me.TexPuntoVenta.Text = "0"
        Me.TexPuntoVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.Location = New System.Drawing.Point(16, 168)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(50, 13)
        Me.EqtNumero.TabIndex = 236
        Me.EqtNumero.Text = "Número :"
        '
        'TexNumero
        '
        Me.TexNumero.Location = New System.Drawing.Point(180, 168)
        Me.TexNumero.MaxLength = 8
        Me.TexNumero.Name = "TexNumero"
        Me.TexNumero.Size = New System.Drawing.Size(148, 20)
        Me.TexNumero.TabIndex = 7
        Me.TexNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtFecha
        '
        Me.EqtFecha.AutoSize = True
        Me.EqtFecha.Location = New System.Drawing.Point(16, 208)
        Me.EqtFecha.Name = "EqtFecha"
        Me.EqtFecha.Size = New System.Drawing.Size(43, 13)
        Me.EqtFecha.TabIndex = 235
        Me.EqtFecha.Text = "Fecha :"
        '
        'TexFecha
        '
        Me.TexFecha.Location = New System.Drawing.Point(104, 208)
        Me.TexFecha.MaxLength = 11
        Me.TexFecha.Name = "TexFecha"
        Me.TexFecha.Size = New System.Drawing.Size(152, 20)
        Me.TexFecha.TabIndex = 9
        Me.TexFecha.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtSeleccionTransportista
        '
        Me.EqtSeleccionTransportista.AutoSize = True
        Me.EqtSeleccionTransportista.Location = New System.Drawing.Point(24, 112)
        Me.EqtSeleccionTransportista.Name = "EqtSeleccionTransportista"
        Me.EqtSeleccionTransportista.Size = New System.Drawing.Size(74, 13)
        Me.EqtSeleccionTransportista.TabIndex = 233
        Me.EqtSeleccionTransportista.Text = "Transportista :"
        '
        'EqtComprobante
        '
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.Location = New System.Drawing.Point(24, 16)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(125, 13)
        Me.EqtComprobante.TabIndex = 229
        Me.EqtComprobante.Text = "Selección comprobante :"
        '
        'CmbListaPrecio
        '
        Me.CmbListaPrecio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbListaPrecio.BackColor = System.Drawing.SystemColors.Window
        Me.CmbListaPrecio.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmbListaPrecio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbListaPrecio.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbListaPrecio.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CmbListaPrecio.Location = New System.Drawing.Point(288, 128)
        Me.CmbListaPrecio.Name = "CmbListaPrecio"
        Me.CmbListaPrecio.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmbListaPrecio.Size = New System.Drawing.Size(240, 22)
        Me.CmbListaPrecio.Sorted = True
        Me.CmbListaPrecio.TabIndex = 5
        '
        'CmbVendedor
        '
        Me.CmbVendedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbVendedor.BackColor = System.Drawing.SystemColors.Window
        Me.CmbVendedor.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmbVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbVendedor.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbVendedor.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CmbVendedor.Items.AddRange(New Object() {"Sin vendedor"})
        Me.CmbVendedor.Location = New System.Drawing.Point(288, 80)
        Me.CmbVendedor.Name = "CmbVendedor"
        Me.CmbVendedor.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmbVendedor.Size = New System.Drawing.Size(240, 22)
        Me.CmbVendedor.Sorted = True
        Me.CmbVendedor.TabIndex = 4
        '
        'CmbTransportista
        '
        Me.CmbTransportista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTransportista.Location = New System.Drawing.Point(16, 128)
        Me.CmbTransportista.Name = "CmbTransportista"
        Me.CmbTransportista.Size = New System.Drawing.Size(240, 21)
        Me.CmbTransportista.Sorted = True
        Me.CmbTransportista.TabIndex = 2
        '
        'EqtClienteProveedor
        '
        Me.EqtClienteProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtClienteProveedor.AutoSize = True
        Me.EqtClienteProveedor.Location = New System.Drawing.Point(32, 64)
        Me.EqtClienteProveedor.Name = "EqtClienteProveedor"
        Me.EqtClienteProveedor.Size = New System.Drawing.Size(0, 13)
        Me.EqtClienteProveedor.TabIndex = 231
        '
        'CmbClienteProveedor
        '
        Me.CmbClienteProveedor.Location = New System.Drawing.Point(16, 80)
        Me.CmbClienteProveedor.Name = "CmbClienteProveedor"
        Me.CmbClienteProveedor.Size = New System.Drawing.Size(240, 21)
        Me.CmbClienteProveedor.Sorted = True
        Me.CmbClienteProveedor.TabIndex = 1
        '
        'CmbComprobante
        '
        Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobante.Location = New System.Drawing.Point(16, 32)
        Me.CmbComprobante.Name = "CmbComprobante"
        Me.CmbComprobante.Size = New System.Drawing.Size(240, 21)
        Me.CmbComprobante.Sorted = True
        Me.CmbComprobante.TabIndex = 0
        '
        'TexReferencia
        '
        Me.TexReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexReferencia.Location = New System.Drawing.Point(480, 168)
        Me.TexReferencia.MaxLength = 3
        Me.TexReferencia.Name = "TexReferencia"
        Me.TexReferencia.ReadOnly = True
        Me.TexReferencia.Size = New System.Drawing.Size(48, 20)
        Me.TexReferencia.TabIndex = 254
        '
        'EqtReferencia
        '
        Me.EqtReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtReferencia.AutoSize = True
        Me.EqtReferencia.Location = New System.Drawing.Point(440, 168)
        Me.EqtReferencia.Name = "EqtReferencia"
        Me.EqtReferencia.Size = New System.Drawing.Size(33, 13)
        Me.EqtReferencia.TabIndex = 255
        Me.EqtReferencia.Text = "Ref. :"
        '
        'CmbCuentaCorriente
        '
        Me.CmbCuentaCorriente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbCuentaCorriente.Items.AddRange(New Object() {"Anticipo", "Anticipo, 30 días", "Contado", "Tarjeta de crédito", "7 días", "10 días", "15 días", "30 días", "30 60 días", "30 60 90 días", "30 60 90 120 días", "60 días", "60 90 días", "60 90 120 días", "90 días", "90 120 días", "120 días"})
        Me.CmbCuentaCorriente.Location = New System.Drawing.Point(288, 32)
        Me.CmbCuentaCorriente.Name = "CmbCuentaCorriente"
        Me.CmbCuentaCorriente.Size = New System.Drawing.Size(240, 21)
        Me.CmbCuentaCorriente.TabIndex = 3
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(544, 112)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(112, 120)
        Me.DisComentario.TabIndex = 256
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(96, 96)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "La disposición de impresión del comprobante puede adaptarse a su formulario preim" & _
    "preso de facturas de venta."
        '
        'EComprobanteProducto
        '
        Me.AcceptButton = Me.BtnSiguiente
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(672, 318)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.CmbCuentaCorriente)
        Me.Controls.Add(Me.TexReferencia)
        Me.Controls.Add(Me.EqtReferencia)
        Me.Controls.Add(Me.EqtLetra)
        Me.Controls.Add(Me.EqtObervacion)
        Me.Controls.Add(Me.TexObservacion)
        Me.Controls.Add(Me.EqtListaPrecio)
        Me.Controls.Add(Me.EqtVendedor)
        Me.Controls.Add(Me.EqtCuentaCorriente)
        Me.Controls.Add(Me.EqtDescuento)
        Me.Controls.Add(Me.TexDescuento)
        Me.Controls.Add(Me.EqtGuion)
        Me.Controls.Add(Me.TexPuntoVenta)
        Me.Controls.Add(Me.EqtNumero)
        Me.Controls.Add(Me.TexNumero)
        Me.Controls.Add(Me.EqtFecha)
        Me.Controls.Add(Me.TexFecha)
        Me.Controls.Add(Me.EqtSeleccionTransportista)
        Me.Controls.Add(Me.EqtComprobante)
        Me.Controls.Add(Me.CmbLetra)
        Me.Controls.Add(Me.CmbListaPrecio)
        Me.Controls.Add(Me.CmbVendedor)
        Me.Controls.Add(Me.CmbTransportista)
        Me.Controls.Add(Me.EqtClienteProveedor)
        Me.Controls.Add(Me.CmbClienteProveedor)
        Me.Controls.Add(Me.CmbComprobante)
        Me.Controls.Add(Me.BtnSiguiente)
        Me.Controls.Add(Me.Imagen1)
        Me.Name = "EComprobanteProducto"
        Me.Text = "Emitir comprobante de producto"
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionComprobanteProducto As String
    Dim CambioInterno As Boolean

    Private Sub EComprobanteProducto_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnEComprobanteProducto.Enabled = True
    End Sub

    Private Sub EComprobanteProducto_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Icons
        SubIconVentana(Me, "023cdr")
        SubIconRegistrar(Imagen1)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionComprobanteProducto = ""
    End Sub

    Private Sub EComprobanteProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub EComprobanteProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto ORDER BY NombreComprobanteProducto")
            SubAbrirTblBD2("SELECT * FROM VTransporte ORDER BY NombreTransporte")
            SubAbrirTblBD3("SELECT * FROM VVendedor ORDER BY NombreVendedor")
            SubAbrirTblBD5("SELECT * FROM VListaPrecio ORDER BY NombreListaPrecio")
            SubAbrirTblBD6("SELECT * FROM VProducto ORDER BY NombreProducto")
            ' combinada comprobante
            CmbComprobante.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbComprobante.Items.Add(FTbl("NombreComprobanteProducto").ToString)
            Next
            ' combinada transportista
            CmbTransportista.Items.Clear()
            ' ATENCION: EL DATO SE INGRESA DESDE LA BASE DE DATOS
            'CmbTransportista.Items.Add("Sin transporte")
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbTransportista.Items.Add(FTbl2("NombreTransporte").ToString)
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
            CmbListaPrecio.Items.Add("Lista de precios por cliente")
            For Ciclo = 0 To TTbl5.Rows.Count - 1
                Dim FTbl5 As DataRow = TTbl5.Rows(Ciclo)
                CmbListaPrecio.Items.Add(FTbl5("NombreListaPrecio").ToString)
            Next
            If SeleccionComprobanteProducto <> "" Then
                CambioInterno = True
                CmbComprobante.Text = SeleccionComprobanteProducto
                CambioInterno = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
        Dim Fecha As DateTime = Now
        Dim Ciclo As Int32
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbComprobante.Text <> "" And Not CambioInterno Then
                ' De acuerdo al comprobante seleccionado configurar clientes, proveedores, bancos, entradas/salidas
                ' Borramos los posibles datos anteriores
                SubLimpiarTexCmbComprobante()
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' Diferenciar entre valorizable y resto de CP
                If CBool(FTbl("Valorizable").ToString) Then
                    ' Es valorizable
                    ' Va con precios
                    CmbListaPrecio.Enabled = True
                Else
                    ' No es valorizable
                    ' Va sin precios
                    CmbListaPrecio.SelectedIndex = -1
                    CmbListaPrecio.Enabled = False
                End If
                ' referencia
                TexReferencia.Text = FTbl("Referencia").ToString
                CmbLetra.Text = FTbl("Letra").ToString
                CmbClienteProveedor.Text = ""
                ' De acuerdo al movimiento en cartera llenar combinada y activar o no controles según selección
                If FTbl("ConfiguracionDeduccion").ToString = "Cliente" Then
                    EqtClienteProveedor.Text = "Cliente :"
                    ' clientes
                    SubAbrirTblBD2("SELECT * FROM VCliente")
                    ' combinada
                    CmbClienteProveedor.Items.Clear()
                    CmbClienteProveedor.Items.Add("Consumidor final")
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        CmbClienteProveedor.Items.Add(FTbl2("NombreCliente").ToString)
                    Next
                    ' Desactivar Cuenta compra, y activar el resto
                    CmbVendedor.Enabled = True
                ElseIf FTbl("ConfiguracionDeduccion").ToString = "Proveedor" Then
                    EqtClienteProveedor.Text = "Proveedor :"
                    ' proveedores
                    SubAbrirTblBD2("SELECT * FROM VProveedor")
                    ' combinada
                    CmbClienteProveedor.Items.Clear()
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbClienteProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
                    Next
                    ' Desactivar Vendedor, Transportista, y activar las demás
                    CmbVendedor.Enabled = False
                End If
                ' Ver tema numeración
                TexPuntoVenta.Text = FnNumeroTexPuntoVenta(CmbComprobante.Text, CP)
                TexNumero.Text = FnNumeroTexNumero(CmbComprobante.Text, CP)
                ' Activar el botón siguiente en caso de estár seleccionado el comprobante
                BtnSiguiente.Enabled = True
                CmbClienteProveedor.Focus()
                ' Colocar fecha
                TexFecha.Text = Fecha.ToString("d")
                ' Indicar selección
                SeleccionComprobanteProducto = CmbComprobante.Text
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTexCmbComprobante()
        For Each c As Control In Me.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CmbClienteProveedor.SelectedIndex = -1
        CmbTransportista.SelectedIndex = -1
        CmbVendedor.SelectedIndex = -1
        CmbCuentaCorriente.SelectedIndex = -1
        CmbLetra.SelectedIndex = -1
        CmbListaPrecio.SelectedIndex = -1
    End Sub

    Private Sub SubLimpiarTexCmbClienteProveedor()
        CmbTransportista.SelectedIndex = -1
        CmbVendedor.SelectedIndex = -1
        CmbCuentaCorriente.SelectedIndex = -1
        CmbListaPrecio.SelectedIndex = -1
    End Sub

    Private Sub CmbClienteProveedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbClienteProveedor.SelectedIndexChanged
        ' En el caso de haber seleccionado cliente o proveedor, cargar datos por defecto
        Try
            If CmbClienteProveedor.Text <> "" Then
                ' Hubo selección, saber si es cliente o proveedor
                If EqtClienteProveedor.Text = "Cliente :" And CmbClienteProveedor.Text = "Consumidor final" Then
                    CmbCuentaCorriente.Text = "Contado"
                Else
                    SubClienteProveedorBloqueo(CmbClienteProveedor, EqtClienteProveedor, Me)
                    If CmbClienteProveedor.SelectedIndex <> -1 Then
                        ' Inicializar datos en pantalla
                        SubLimpiarTexCmbClienteProveedor()
                        ' Diferenciamos entre cliente y proveedor
                        If EqtClienteProveedor.Text = "Cliente :" Then
                            ' Es cliente
                            ' Verificar que tenga crédito
                            SubClienteSinCredito(CmbClienteProveedor, Me)
                            If CmbClienteProveedor.SelectedIndex <> -1 Then
                                ' valores por defecto de vendedor, transportista, cta cte, y lista de precio
                                SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & CmbClienteProveedor.Text & "'")
                                Dim FTbl As DataRow = TTbl.Rows(0)
                                ' Extraer datos por defecto
                                CmbVendedor.Text = FTbl("NombreVendedor").ToString
                                CmbTransportista.Text = FTbl("NombreTransporte").ToString
                                CmbCuentaCorriente.Text = FTbl("CuentaCorriente").ToString
                                If CmbListaPrecio.Enabled Then CmbListaPrecio.Text = FTbl("NombreListaPrecio").ToString
                            End If
                        Else
                            ' Es proveedor
                            ' valores por defecto de cta cte, y lista de precio
                            SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & CmbClienteProveedor.Text & "'")
                            Dim FTbl As DataRow = TTbl.Rows(0)
                            ' Extraer datos por defecto
                            If CmbListaPrecio.Enabled Then CmbListaPrecio.Text = FTbl("NombreListaPrecio").ToString
                            CmbCuentaCorriente.Text = FTbl("CuentaCorriente").ToString
                            CmbTransportista.Text = FTbl("NombreTransporte").ToString
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnSiguiente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSiguiente.Click
        Dim Ciclo As Int32
        Try
            ' En caso de no haber seleccionado comprobante o cliente/proveedor no seguir
            If CmbComprobante.Text = "" Or CmbClienteProveedor.Text = "" Or TexNumero.Text = "" Or CmbListaPrecio.Text = "" Then
                MessageBox.Show(CmtFaltaDatoRequerido, _
                                CmtTituloMensaje, _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' comprobante de producto
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto")
                SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text)
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
                Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' Verificar que pueda o no repetir numeración
                If Not CBool(FTbl("ConNumeracionRepetida").ToString) And TTblRgt4.Rows.Count > 0 Then
                    ' No permite numeración repetida y hay un comprobante con ese número
                    MessageBox.Show(CmtNumeroRepetido, _
                                    CmtTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                    ' Si es Demo no permitir fechas de comprobantes fuera de ese rango
                ElseIf Evaluacion Then
                    ' ATENCION: 10/02/2009 SI NO ESTA EN DEMO EL ARCHIVO NO ESTA Y DA ERROR, DEBE HABER DOS IF
                    If FnDiasPrueba(CDate(TexFecha.Text)) <= 0 Or FnDiasPrueba(CDate(TexFecha.Text)) > 32 Then
                        ' Está en Demo
                        ' La fecha está fuera de rango
                        MessageBox.Show(CmtFueraFechaCDCP, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    ' tabla de clientes o proveedores
                    If EqtClienteProveedor.Text = "Cliente :" Then
                        SubAbrirTblBD3("SELECT * FROM VCliente WHERE NombreCliente = '" & CmbClienteProveedor.Text & "'")
                    Else
                        SubAbrirTblBD3("SELECT * FROM VProveedor WHERE NombreProveedor = '" & CmbClienteProveedor.Text & "'")
                    End If
                    Dim FTbl3 As DataRow = TTbl2.Rows(0)
                    FNTblRgt("NombreComprobanteProducto") = CmbComprobante.Text
                    FNTblRgt("Titulo") = FTbl("Titulo").ToString
                    FNTblRgt("PtoVtaComprobante") = CInt(TexPuntoVenta.Text)
                    FNTblRgt("NumeroComprobante") = CLng(TexNumero.Text)
                    FNTblRgt("ClienteProveedor") = CmbClienteProveedor.Text
                    FNTblRgt("Domicilio") = FTbl3("Domicilio").ToString
                    FNTblRgt("Localidad") = FTbl3("Localidad").ToString
                    FNTblRgt("CodigoPostal") = FTbl3("CodigoPostal").ToString
                    FNTblRgt("Provincia") = FTbl3("Provincia").ToString
                    FNTblRgt("ValorDocumento1") = FTbl3("ValorDocumento1").ToString
                    FNTblRgt("NombreCondicionImpositiva") = FTbl3("NombreCondicionImpositiva").ToString
                    FNTblRgt("NombreCortoImpositiva") = FTbl3("NombreCortoImpositiva").ToString
                    FNTblRgt("CuentaCorriente") = CmbCuentaCorriente.Text
                    FNTblRgt("Referencia") = TexReferencia.Text
                    FNTblRgt("Letra") = CmbLetra.Text
                    FNTblRgt("Copias") = FTbl("Copias").ToString
                    FNTblRgt("DeduccionCtaCte") = FTbl("DeduccionCtaCte").ToString
                    FNTblRgt("DescuentoPorcentajeGlobal") = TexDescuento.Text
                    FNTblRgt("MedidaVenta") = FTbl("MedidaVenta").ToString
                    FNTblRgt("ConImputarProducto") = FTbl("ConImputarProducto").ToString
                    FNTblRgt("ConCtaCompra") = FTbl("ConCtaCompra").ToString
                    FNTblRgt("ConfiguracionDeduccion") = FTbl("ConfiguracionDeduccion").ToString
                    FNTblRgt("ConfiguracionExistencia") = FTbl("ConfiguracionExistencia").ToString
                    FNTblRgt("Fecha") = TexFecha.Text
                    If CBool(FTbl("Valorizable").ToString) Then
                        FNTblRgt("Valorizable") = True
                        FNTblRgt("ListaPrecioClientePrecio") = CmbListaPrecio.Text
                    Else
                        FNTblRgt("Valorizable") = False
                    End If
                    If CBool(FTbl("Descriminado").ToString) Then
                        FNTblRgt("Descriminado") = True
                    Else
                        FNTblRgt("Descriminado") = False
                    End If
                    FNTblRgt("ConfiguracionImpresion") = FTbl("ConfiguracionImpresion").ToString
                    FNTblRgt("ConPrevisualizar") = FTbl("ConPrevisualizar").ToString
                    FNTblRgt("TipoImpresora") = FTbl("TipoImpresora").ToString
                    FNTblRgt("ConTransporte") = FTbl("ConTransporte").ToString
                    FNTblRgt("NombreTransporte") = CmbTransportista.Text
                    FNTblRgt("NombreVendedor") = CmbVendedor.Text
                    FNTblRgt("Usuario") = UsuarioActual
                    FNTblRgt("ObservacionGral") = TexObservacion.Text
                    ' nueva fila a la tabla
                    TTblRgt.Rows.Add(FNTblRgt)
                    ' datos en la base
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    ' Ingresar impuestos de ventatec.mdb en registro.mdb del comprobante de producto ingresado
                    SubAbrirTblBD2("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
                    SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoImpuestos")
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FNTblRgt2 As DataRow = TTblRgt2.NewRow()
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        FNTblRgt2("NombreComprobanteProducto") = FTbl2("NombreComprobanteProducto").ToString
                        FNTblRgt2("PtoVtaComprobante") = CInt(TexPuntoVenta.Text)
                        FNTblRgt2("NumeroComprobante") = CLng(TexNumero.Text)
                        FNTblRgt2("ClienteProveedor") = CmbClienteProveedor.Text
                        FNTblRgt2("NombreImpuesto") = FTbl2("NombreImpuesto").ToString
                        FNTblRgt2("EsPorcentualNoAbsoluto") = FTbl2("EsPorcentualNoAbsoluto").ToString
                        FNTblRgt2("Valor") = FTbl2("Valor").ToString
                        ' nueva fila a la tabla
                        TTblRgt2.Rows.Add(FNTblRgt2)
                        ' datos en la base
                        BDTblRgt2.Update(TTblRgt2)
                        TTblRgt2.AcceptChanges()
                    Next
                    ' selección de productos
                    GlbNombreComprobanteProducto = CmbComprobante.Text
                    GlbClienteProveedor = CmbClienteProveedor.Text
                    GlbListaPrecio = CmbListaPrecio.Text
                    ' ATENCION: AL SER ENTEROS NO NECESITAN PUNTO POR COMA
                    GlbPtoVtaComprobanteProducto = CInt(TexPuntoVenta.Text)
                    GlbNumeroComprobanteProducto = CLng(TexNumero.Text)
                    GlbFechaComprobanteProducto = TexFecha.Text
                    GlbReferenciaComprobanteProducto = TexReferencia.Text
                    GlbLetraComprobanteProducto = CmbLetra.Text
                    GlbDescuentoGlobalProducto = Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text))
                    Dim FrmICPProducto As New ICPProducto
                    FrmICPProducto.ShowDialog()
                    ' Cerrar ventana
                    Close()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubCancelarComprobanteProducto()
        End Try
    End Sub

    Private Sub SubCancelarComprobanteProducto()
        Try
            ' impuestos del comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoImpuestos WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND ClienteProveedor = '" & CmbClienteProveedor.Text & "'")
            SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
            ' comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND ClienteProveedor = '" & CmbClienteProveedor.Text & "'")
            SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexPuntoVenta_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPuntoVenta.KeyPress
        SubCondicionNumeroEntero(TexPuntoVenta, e.KeyChar)
    End Sub

    Private Sub TexNumero_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNumero.KeyPress
        SubCondicionNumeroEntero(TexNumero, e.KeyChar)
    End Sub

    Private Sub TexFecha_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFecha.KeyUp
        SubCondicionFecha(TexFecha, e.KeyCode)
    End Sub

    Private Sub TexDescuento_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDescuento.TextChanged
        If TexDescuento.Text = "" Then TexDescuento.Text = "0"
    End Sub

    Private Sub CmbClienteProveedor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbClienteProveedor.KeyUp
        Dim Ciclo As Int32
        Try
            If EqtClienteProveedor.Text = "Cliente :" Then
                ' clientes
                If CmbClienteProveedor.Text <> "" Then
                    ' Según selección
                    SubAbrirTblBD2("SELECT * FROM VCliente WHERE NombreCliente LIKE '%" & CmbClienteProveedor.Text & "%'")
                Else
                    ' Todos
                    SubAbrirTblBD2("SELECT * FROM VCliente")
                End If
                ' combinada
                CmbClienteProveedor.Items.Clear()
                CmbClienteProveedor.Items.Add("Consumidor final")
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    CmbClienteProveedor.Items.Add(FTbl2("NombreCliente").ToString)
                Next
                CmbClienteProveedor.SelectionStart = CmbClienteProveedor.Text.Length
            ElseIf EqtClienteProveedor.Text = "Proveedor :" Then
                ' proveedores
                If CmbClienteProveedor.Text <> "" Then
                    ' Según selección
                    SubAbrirTblBD2("SELECT * FROM VProveedor WHERE NombreProveedor LIKE '%" & CmbClienteProveedor.Text & "%'")
                Else
                    ' Todos
                    SubAbrirTblBD2("SELECT * FROM VProveedor")
                End If
                ' combinada
                CmbClienteProveedor.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbClienteProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
                Next
                CmbClienteProveedor.SelectionStart = CmbClienteProveedor.Text.Length
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Private Sub TexPuntoVenta_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexPuntoVenta.KeyUp
    'If TexPuntoVenta.Text = "" Then
    'TexPuntoVenta.Text = ""
    'End If
    'End Sub

    Private Sub TexDescuento_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexDescuento.KeyPress
        SubCondicionNumeroReal(TexDescuento, e.KeyChar)
    End Sub

    Private Sub CmbCuentaCorriente_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbCuentaCorriente.SelectedIndexChanged
        If CmbClienteProveedor.Text = "Consumidor final" Then CmbCuentaCorriente.Text = "Contado"
    End Sub

    Private Sub EComprobanteProducto_VisibleChanged(sender As Object, e As System.EventArgs) Handles Me.VisibleChanged
        SubLimpiarTexCmbClienteProveedor()
        SubLimpiarTexCmbComprobante()
    End Sub

End Class
