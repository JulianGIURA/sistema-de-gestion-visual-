Public Class CProducto
    Inherits System.Windows.Forms.Form
    Private lvwColumnSorter As ListViewColumnSorter

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

        ' Crear una instancia de una ordenación de columna ListView y asignarla 
        ' al control ListView. 
        lvwColumnSorter = New ListViewColumnSorter
        Me.TblImpuesto.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents CmbProducto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents OrejaProducto As System.Windows.Forms.TabControl
    Friend WithEvents OrejaProductoDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaProductoImpuesto As System.Windows.Forms.TabPage
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents EqtPtoPedido As System.Windows.Forms.Label
    Friend WithEvents TexPtoPedido As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TexMedidaVenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtMedidaVenta As System.Windows.Forms.Label
    Friend WithEvents EqtRubro As System.Windows.Forms.Label
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents TexBarras As System.Windows.Forms.TextBox
    Friend WithEvents EqtBarras As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexCodigo As System.Windows.Forms.TextBox
    Friend WithEvents EqtCodigo As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtUsuarioImpuesto As System.Windows.Forms.Label
    Friend WithEvents TexUsuarioImpuesto As System.Windows.Forms.TextBox
    Friend WithEvents EqtDeposito As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexMedidaCompra As System.Windows.Forms.TextBox
    Friend WithEvents TblImpuesto As System.Windows.Forms.ListView
    Friend WithEvents TexProveedor As System.Windows.Forms.TextBox
    Friend WithEvents TexDeposito As System.Windows.Forms.TextBox
    Friend WithEvents TexRubro As System.Windows.Forms.TextBox
    Friend WithEvents TexExistencia As System.Windows.Forms.TextBox
    Friend WithEvents TexCoeficienteCompra As System.Windows.Forms.TextBox
    Friend WithEvents EqtCoeficienteCompra As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtProducto = New System.Windows.Forms.Label()
        Me.CmbProducto = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.OrejaProducto = New System.Windows.Forms.TabControl()
        Me.OrejaProductoDato = New System.Windows.Forms.TabPage()
        Me.TexCoeficienteCompra = New System.Windows.Forms.TextBox()
        Me.EqtCoeficienteCompra = New System.Windows.Forms.Label()
        Me.TexExistencia = New System.Windows.Forms.TextBox()
        Me.TexRubro = New System.Windows.Forms.TextBox()
        Me.TexDeposito = New System.Windows.Forms.TextBox()
        Me.TexProveedor = New System.Windows.Forms.TextBox()
        Me.EqtDeposito = New System.Windows.Forms.Label()
        Me.EqtPtoPedido = New System.Windows.Forms.Label()
        Me.TexPtoPedido = New System.Windows.Forms.TextBox()
        Me.TexMedidaCompra = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TexMedidaVenta = New System.Windows.Forms.TextBox()
        Me.EqtMedidaVenta = New System.Windows.Forms.Label()
        Me.EqtRubro = New System.Windows.Forms.Label()
        Me.EqtProveedor = New System.Windows.Forms.Label()
        Me.TexBarras = New System.Windows.Forms.TextBox()
        Me.EqtBarras = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexCodigo = New System.Windows.Forms.TextBox()
        Me.EqtCodigo = New System.Windows.Forms.Label()
        Me.OrejaProductoImpuesto = New System.Windows.Forms.TabPage()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.DisValorImpuesto = New System.Windows.Forms.GroupBox()
        Me.EqtUsuarioImpuesto = New System.Windows.Forms.Label()
        Me.TexUsuarioImpuesto = New System.Windows.Forms.TextBox()
        Me.EqtImpuesto = New System.Windows.Forms.Label()
        Me.TblImpuesto = New System.Windows.Forms.ListView()
        Me.OrejaProducto.SuspendLayout()
        Me.OrejaProductoDato.SuspendLayout()
        Me.OrejaProductoImpuesto.SuspendLayout()
        Me.DisValorImpuesto.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(24, 8)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(125, 13)
        Me.EqtProducto.TabIndex = 105
        Me.EqtProducto.Text = "Selección de productos :"
        '
        'CmbProducto
        '
        Me.CmbProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProducto.Location = New System.Drawing.Point(192, 8)
        Me.CmbProducto.Name = "CmbProducto"
        Me.CmbProducto.Size = New System.Drawing.Size(361, 21)
        Me.CmbProducto.Sorted = True
        Me.CmbProducto.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 400)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 122
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(192, 400)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(296, 20)
        Me.TexUsuario.TabIndex = 121
        '
        'OrejaProducto
        '
        Me.OrejaProducto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaProducto.Controls.Add(Me.OrejaProductoDato)
        Me.OrejaProducto.Controls.Add(Me.OrejaProductoImpuesto)
        Me.OrejaProducto.Location = New System.Drawing.Point(16, 48)
        Me.OrejaProducto.Name = "OrejaProducto"
        Me.OrejaProducto.SelectedIndex = 0
        Me.OrejaProducto.Size = New System.Drawing.Size(541, 344)
        Me.OrejaProducto.TabIndex = 13
        '
        'OrejaProductoDato
        '
        Me.OrejaProductoDato.Controls.Add(Me.TexCoeficienteCompra)
        Me.OrejaProductoDato.Controls.Add(Me.EqtCoeficienteCompra)
        Me.OrejaProductoDato.Controls.Add(Me.TexExistencia)
        Me.OrejaProductoDato.Controls.Add(Me.TexRubro)
        Me.OrejaProductoDato.Controls.Add(Me.TexDeposito)
        Me.OrejaProductoDato.Controls.Add(Me.TexProveedor)
        Me.OrejaProductoDato.Controls.Add(Me.EqtDeposito)
        Me.OrejaProductoDato.Controls.Add(Me.EqtPtoPedido)
        Me.OrejaProductoDato.Controls.Add(Me.TexPtoPedido)
        Me.OrejaProductoDato.Controls.Add(Me.TexMedidaCompra)
        Me.OrejaProductoDato.Controls.Add(Me.Label1)
        Me.OrejaProductoDato.Controls.Add(Me.TexMedidaVenta)
        Me.OrejaProductoDato.Controls.Add(Me.EqtMedidaVenta)
        Me.OrejaProductoDato.Controls.Add(Me.EqtRubro)
        Me.OrejaProductoDato.Controls.Add(Me.EqtProveedor)
        Me.OrejaProductoDato.Controls.Add(Me.TexBarras)
        Me.OrejaProductoDato.Controls.Add(Me.EqtBarras)
        Me.OrejaProductoDato.Controls.Add(Me.TexNombre)
        Me.OrejaProductoDato.Controls.Add(Me.EqtNombre)
        Me.OrejaProductoDato.Controls.Add(Me.TexCodigo)
        Me.OrejaProductoDato.Controls.Add(Me.EqtCodigo)
        Me.OrejaProductoDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaProductoDato.Name = "OrejaProductoDato"
        Me.OrejaProductoDato.Size = New System.Drawing.Size(533, 318)
        Me.OrejaProductoDato.TabIndex = 0
        Me.OrejaProductoDato.Text = "Datos del producto"
        '
        'TexCoeficienteCompra
        '
        Me.TexCoeficienteCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCoeficienteCompra.Location = New System.Drawing.Point(389, 224)
        Me.TexCoeficienteCompra.MaxLength = 10
        Me.TexCoeficienteCompra.Name = "TexCoeficienteCompra"
        Me.TexCoeficienteCompra.ReadOnly = True
        Me.TexCoeficienteCompra.Size = New System.Drawing.Size(128, 20)
        Me.TexCoeficienteCompra.TabIndex = 148
        Me.TexCoeficienteCompra.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtCoeficienteCompra
        '
        Me.EqtCoeficienteCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCoeficienteCompra.AutoSize = True
        Me.EqtCoeficienteCompra.Location = New System.Drawing.Point(389, 208)
        Me.EqtCoeficienteCompra.Name = "EqtCoeficienteCompra"
        Me.EqtCoeficienteCompra.Size = New System.Drawing.Size(122, 13)
        Me.EqtCoeficienteCompra.TabIndex = 149
        Me.EqtCoeficienteCompra.Text = "Coeficiente Compra (R) :"
        '
        'TexExistencia
        '
        Me.TexExistencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexExistencia.Location = New System.Drawing.Point(397, 48)
        Me.TexExistencia.MaxLength = 50
        Me.TexExistencia.Name = "TexExistencia"
        Me.TexExistencia.ReadOnly = True
        Me.TexExistencia.Size = New System.Drawing.Size(120, 20)
        Me.TexExistencia.TabIndex = 147
        '
        'TexRubro
        '
        Me.TexRubro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexRubro.Location = New System.Drawing.Point(176, 176)
        Me.TexRubro.MaxLength = 50
        Me.TexRubro.Name = "TexRubro"
        Me.TexRubro.ReadOnly = True
        Me.TexRubro.Size = New System.Drawing.Size(341, 20)
        Me.TexRubro.TabIndex = 146
        '
        'TexDeposito
        '
        Me.TexDeposito.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDeposito.Location = New System.Drawing.Point(176, 144)
        Me.TexDeposito.MaxLength = 50
        Me.TexDeposito.Name = "TexDeposito"
        Me.TexDeposito.ReadOnly = True
        Me.TexDeposito.Size = New System.Drawing.Size(341, 20)
        Me.TexDeposito.TabIndex = 145
        '
        'TexProveedor
        '
        Me.TexProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProveedor.Location = New System.Drawing.Point(176, 112)
        Me.TexProveedor.MaxLength = 50
        Me.TexProveedor.Name = "TexProveedor"
        Me.TexProveedor.ReadOnly = True
        Me.TexProveedor.Size = New System.Drawing.Size(341, 20)
        Me.TexProveedor.TabIndex = 144
        '
        'EqtDeposito
        '
        Me.EqtDeposito.AutoSize = True
        Me.EqtDeposito.Location = New System.Drawing.Point(16, 144)
        Me.EqtDeposito.Name = "EqtDeposito"
        Me.EqtDeposito.Size = New System.Drawing.Size(100, 13)
        Me.EqtDeposito.TabIndex = 143
        Me.EqtDeposito.Text = "Depósito usual (R) :"
        '
        'EqtPtoPedido
        '
        Me.EqtPtoPedido.AutoSize = True
        Me.EqtPtoPedido.Location = New System.Drawing.Point(16, 272)
        Me.EqtPtoPedido.Name = "EqtPtoPedido"
        Me.EqtPtoPedido.Size = New System.Drawing.Size(108, 13)
        Me.EqtPtoPedido.TabIndex = 141
        Me.EqtPtoPedido.Text = "Punto de pedido (R) :"
        '
        'TexPtoPedido
        '
        Me.TexPtoPedido.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPtoPedido.Location = New System.Drawing.Point(176, 272)
        Me.TexPtoPedido.MaxLength = 20
        Me.TexPtoPedido.Name = "TexPtoPedido"
        Me.TexPtoPedido.ReadOnly = True
        Me.TexPtoPedido.Size = New System.Drawing.Size(205, 20)
        Me.TexPtoPedido.TabIndex = 12
        '
        'TexMedidaCompra
        '
        Me.TexMedidaCompra.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexMedidaCompra.Location = New System.Drawing.Point(176, 240)
        Me.TexMedidaCompra.MaxLength = 20
        Me.TexMedidaCompra.Name = "TexMedidaCompra"
        Me.TexMedidaCompra.ReadOnly = True
        Me.TexMedidaCompra.Size = New System.Drawing.Size(205, 20)
        Me.TexMedidaCompra.TabIndex = 11
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 240)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(139, 13)
        Me.Label1.TabIndex = 137
        Me.Label1.Text = "Unidad medida compra (R) :"
        '
        'TexMedidaVenta
        '
        Me.TexMedidaVenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexMedidaVenta.Location = New System.Drawing.Point(176, 208)
        Me.TexMedidaVenta.MaxLength = 20
        Me.TexMedidaVenta.Name = "TexMedidaVenta"
        Me.TexMedidaVenta.ReadOnly = True
        Me.TexMedidaVenta.Size = New System.Drawing.Size(205, 20)
        Me.TexMedidaVenta.TabIndex = 10
        '
        'EqtMedidaVenta
        '
        Me.EqtMedidaVenta.AutoSize = True
        Me.EqtMedidaVenta.Location = New System.Drawing.Point(16, 208)
        Me.EqtMedidaVenta.Name = "EqtMedidaVenta"
        Me.EqtMedidaVenta.Size = New System.Drawing.Size(131, 13)
        Me.EqtMedidaVenta.TabIndex = 135
        Me.EqtMedidaVenta.Text = "Unidad medida venta (R) :"
        '
        'EqtRubro
        '
        Me.EqtRubro.AutoSize = True
        Me.EqtRubro.Location = New System.Drawing.Point(16, 176)
        Me.EqtRubro.Name = "EqtRubro"
        Me.EqtRubro.Size = New System.Drawing.Size(119, 13)
        Me.EqtRubro.TabIndex = 134
        Me.EqtRubro.Text = "Rubro de producto (R) :"
        '
        'EqtProveedor
        '
        Me.EqtProveedor.AutoSize = True
        Me.EqtProveedor.Location = New System.Drawing.Point(16, 112)
        Me.EqtProveedor.Name = "EqtProveedor"
        Me.EqtProveedor.Size = New System.Drawing.Size(154, 13)
        Me.EqtProveedor.TabIndex = 133
        Me.EqtProveedor.Text = "Provee. usual o producido (R) :"
        '
        'TexBarras
        '
        Me.TexBarras.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexBarras.Location = New System.Drawing.Point(176, 80)
        Me.TexBarras.Name = "TexBarras"
        Me.TexBarras.ReadOnly = True
        Me.TexBarras.Size = New System.Drawing.Size(205, 20)
        Me.TexBarras.TabIndex = 4
        '
        'EqtBarras
        '
        Me.EqtBarras.AutoSize = True
        Me.EqtBarras.Location = New System.Drawing.Point(16, 80)
        Me.EqtBarras.Name = "EqtBarras"
        Me.EqtBarras.Size = New System.Drawing.Size(93, 13)
        Me.EqtBarras.TabIndex = 129
        Me.EqtBarras.Text = "Código de barras :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(176, 16)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(341, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 16)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(67, 13)
        Me.EqtNombre.TabIndex = 127
        Me.EqtNombre.Text = "Nombre (R) :"
        '
        'TexCodigo
        '
        Me.TexCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigo.Location = New System.Drawing.Point(176, 48)
        Me.TexCodigo.MaxLength = 20
        Me.TexCodigo.Name = "TexCodigo"
        Me.TexCodigo.ReadOnly = True
        Me.TexCodigo.Size = New System.Drawing.Size(205, 20)
        Me.TexCodigo.TabIndex = 2
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 48)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(108, 13)
        Me.EqtCodigo.TabIndex = 125
        Me.EqtCodigo.Text = "Código del producto :"
        '
        'OrejaProductoImpuesto
        '
        Me.OrejaProductoImpuesto.Controls.Add(Me.EqtObervacion)
        Me.OrejaProductoImpuesto.Controls.Add(Me.TexObservacion)
        Me.OrejaProductoImpuesto.Controls.Add(Me.DisValorImpuesto)
        Me.OrejaProductoImpuesto.Location = New System.Drawing.Point(4, 22)
        Me.OrejaProductoImpuesto.Name = "OrejaProductoImpuesto"
        Me.OrejaProductoImpuesto.Size = New System.Drawing.Size(488, 318)
        Me.OrejaProductoImpuesto.TabIndex = 1
        Me.OrejaProductoImpuesto.Text = "Condición de impuestos"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 288)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(115, 13)
        Me.EqtObervacion.TabIndex = 105
        Me.EqtObervacion.Text = "Observaciones grales :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(152, 288)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(320, 20)
        Me.TexObservacion.TabIndex = 20
        '
        'DisValorImpuesto
        '
        Me.DisValorImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValorImpuesto.Controls.Add(Me.EqtUsuarioImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.TexUsuarioImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.EqtImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.TblImpuesto)
        Me.DisValorImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValorImpuesto.Location = New System.Drawing.Point(16, 24)
        Me.DisValorImpuesto.Name = "DisValorImpuesto"
        Me.DisValorImpuesto.Size = New System.Drawing.Size(456, 248)
        Me.DisValorImpuesto.TabIndex = 104
        Me.DisValorImpuesto.TabStop = False
        Me.DisValorImpuesto.Text = "Configuración de valores predeterminados de impuestos"
        '
        'EqtUsuarioImpuesto
        '
        Me.EqtUsuarioImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuarioImpuesto.AutoSize = True
        Me.EqtUsuarioImpuesto.Location = New System.Drawing.Point(16, 216)
        Me.EqtUsuarioImpuesto.Name = "EqtUsuarioImpuesto"
        Me.EqtUsuarioImpuesto.Size = New System.Drawing.Size(166, 13)
        Me.EqtUsuarioImpuesto.TabIndex = 126
        Me.EqtUsuarioImpuesto.Text = "Ultimo usuario modificó impuesto :"
        '
        'TexUsuarioImpuesto
        '
        Me.TexUsuarioImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuarioImpuesto.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuarioImpuesto.Location = New System.Drawing.Point(208, 216)
        Me.TexUsuarioImpuesto.Name = "TexUsuarioImpuesto"
        Me.TexUsuarioImpuesto.Size = New System.Drawing.Size(232, 20)
        Me.TexUsuarioImpuesto.TabIndex = 125
        '
        'EqtImpuesto
        '
        Me.EqtImpuesto.AutoSize = True
        Me.EqtImpuesto.Location = New System.Drawing.Point(24, 24)
        Me.EqtImpuesto.Name = "EqtImpuesto"
        Me.EqtImpuesto.Size = New System.Drawing.Size(168, 13)
        Me.EqtImpuesto.TabIndex = 68
        Me.EqtImpuesto.Text = "Impuestos enlazados al producto :"
        '
        'TblImpuesto
        '
        Me.TblImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblImpuesto.Location = New System.Drawing.Point(16, 40)
        Me.TblImpuesto.Name = "TblImpuesto"
        Me.TblImpuesto.Size = New System.Drawing.Size(424, 168)
        Me.TblImpuesto.TabIndex = 19
        Me.TblImpuesto.UseCompatibleStateImageBehavior = False
        Me.TblImpuesto.View = System.Windows.Forms.View.Details
        '
        'CProducto
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(569, 430)
        Me.Controls.Add(Me.OrejaProducto)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtProducto)
        Me.Controls.Add(Me.CmbProducto)
        Me.Name = "CProducto"
        Me.Text = "Consultar Producto"
        Me.OrejaProducto.ResumeLayout(False)
        Me.OrejaProductoDato.ResumeLayout(False)
        Me.OrejaProductoDato.PerformLayout()
        Me.OrejaProductoImpuesto.ResumeLayout(False)
        Me.OrejaProductoImpuesto.PerformLayout()
        Me.DisValorImpuesto.ResumeLayout(False)
        Me.DisValorImpuesto.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

  Const Porcentaje As String = "%"
  Const Absoluto As String = "Abs"
  Dim SeleccionProducto As String

  Private Sub CProducto_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Iconos
    SubIconVentana(Me, "PEN07")
    ' Manejo de datos combinada
    SeleccionProducto = ""
    ' Inicializar lista
    SubColumnasTblImpuesto()
  End Sub

  Private Sub SubColumnasTblImpuesto()
    ' Inicializar lista
    With TblImpuesto
      .FullRowSelect = True
      With .Columns
        .Add("Nombre impuesto", 180, HorizontalAlignment.Left)
        .Add("Tipo valor", 100, HorizontalAlignment.Right)
        .Add("Valor", 100, HorizontalAlignment.Right)
      End With
    End With
  End Sub

  Private Sub CProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try

      If VentaTec.TmrBloqueo.Enabled Then
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Start()
      End If

      SubAbrirTblBD("SELECT * FROM VProducto")
      SubLimpiarTex()
      CmbProducto.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbProducto.Items.Add(FTbl("NombreProducto").ToString)
      Next
      If SeleccionProducto <> "" Then CmbProducto.Text = SeleccionProducto
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub CmbProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProducto.SelectedIndexChanged
    Dim Ciclo As Int32
    Dim Fila As Int32
    Try
      If CmbProducto.Text <> "" Then
        Cursor = Cursors.WaitCursor
        SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto = '" & CmbProducto.Text & "'")
        SubAbrirTblBD2("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & CmbProducto.Text & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        TexNombre.Text = FTbl("NombreProducto").ToString
        TexCodigo.Text = FTbl("CodigoProducto").ToString
        TexBarras.Text = FTbl("CodigoBarras").ToString
        TexProveedor.Text = FTbl("ProveedorProducido").ToString
        TexDeposito.Text = FTbl("Deposito").ToString
        TexRubro.Text = FTbl("NombreRubro").ToString
        TexMedidaVenta.Text = FTbl("MedidaVenta").ToString
        TexMedidaCompra.Text = FTbl("MedidaCompra").ToString
        TexCoeficienteCompra.Text = FTbl("CoeficienteCompra").ToString
        TexPtoPedido.Text = FTbl("PuntoPedido").ToString
        If CBool(FTbl("LlevarExistencia").ToString) Then
          TexExistencia.Text = "Existencia Sí"
        Else
          TexExistencia.Text = "Existencia No"
        End If
        TexObservacion.Text = FTbl("Observacion").ToString
        TexUsuario.Text = FTbl("Usuario").ToString
        ' Borrar tabla impuestos
        TblImpuesto.Clear()
        ' Inicializar lista
        SubColumnasTblImpuesto()
        For Ciclo = 0 To TTbl.Rows.Count - 1
          Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
          With TblImpuesto
            Fila = .Items.Count - 1
            .Items.Add(FTbl2("NombreImpuesto").ToString, Fila)
            If CBool(FTbl2("EsPorcentualNoAbsoluto").ToString) Then
              .Items(Fila + 1).SubItems.Add(Porcentaje)
            Else
              .Items(Fila + 1).SubItems.Add(Absoluto)
            End If
            .Items(Fila + 1).SubItems.Add(FormatNumber(FTbl2("Valor").ToString))
          End With
        Next
        ' Inicializar controles
        SubControlesImpuesto()
        Cursor = Cursors.Default
      End If
      ' Indicar selección
      SeleccionProducto = CmbProducto.Text
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub SubControlesImpuesto()
    ' Inicializar controles
    TexUsuarioImpuesto.Text = ""
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.OrejaProducto.TabPages.Item(0).Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    For Each c As Control In Me.OrejaProducto.TabPages.Item(1).Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    TblImpuesto.Items.Clear()
    TexUsuario.Text = ""
  End Sub

  Private Sub CmbProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbProducto.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub CProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub TblImpuesto_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblImpuesto.ColumnClick
    Dim TipoVariable As String
    If e.Column = 2 Then
      TipoVariable = Numerics
    Else
      TipoVariable = Strings
    End If
    SubTablaOrdenarDatos(TblImpuesto, e, TipoVariable, lvwColumnSorter)
  End Sub

  Private Sub TblImpuesto_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblImpuesto.SelectedIndexChanged
    Try
      If TblImpuesto.SelectedItems.Count > 0 Then
        ' datos seleccionados a las caja de texto
        Cursor = Cursors.WaitCursor
        SubAbrirTblBD("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        TexUsuarioImpuesto.Text = FTbl("Usuario").ToString
        Cursor = Cursors.Default
      Else
        ' No hay selección
        SubControlesImpuesto()
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbProducto_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProducto.KeyUp
    ' En este sub se coloca la lista de productos que coinciden con las palabras ingresadas
    Dim Ciclo As Int32
    Try
      If CmbProducto.Text <> "" Then
        ' tabla seleccionados
        SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto LIKE '%" & CmbProducto.Text & "%'")
      Else
        ' tabla todos los productos
        SubAbrirTblBD("SELECT * FROM VProducto")
      End If
      CmbProducto.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbProducto.Items.Add(FTbl("NombreProducto").ToString)
      Next
      CmbProducto.SelectionStart = CmbProducto.Text.Length
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub TexNombre_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNombre.KeyPress
    SubNombresEnMayuscula(e)
  End Sub

  Private Sub CProducto_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(0).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

End Class
