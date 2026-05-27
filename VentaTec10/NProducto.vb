Public Class NProducto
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
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents CmbProducto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents OrejaProducto As System.Windows.Forms.TabControl
    Friend WithEvents OrejaProductoDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaProductoImpuesto As System.Windows.Forms.TabPage
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents TexValorTipo As System.Windows.Forms.TextBox
    Friend WithEvents TexValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtValor As System.Windows.Forms.Label
    Friend WithEvents EqtValorImpuesto As System.Windows.Forms.Label
    Friend WithEvents CmbImpuesto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents EqtPtoPedido As System.Windows.Forms.Label
    Friend WithEvents TexPtoPedido As System.Windows.Forms.TextBox
    Friend WithEvents CheckExistencia As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TexMedidaVenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtMedidaVenta As System.Windows.Forms.Label
    Friend WithEvents EqtRubro As System.Windows.Forms.Label
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents CmbRubro As System.Windows.Forms.ComboBox
    Friend WithEvents CmbProveedor As System.Windows.Forms.ComboBox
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
    Friend WithEvents CmbDeposito As System.Windows.Forms.ComboBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexMedidaCompra As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents BtnProveedorRapido As System.Windows.Forms.Button
    Friend WithEvents BtnDepositoRapido As System.Windows.Forms.Button
    Friend WithEvents BtnRubroRapido As System.Windows.Forms.Button
    Friend WithEvents BtnImpuestoRapido As System.Windows.Forms.Button
    Friend WithEvents BtnEliminarImpuesto As System.Windows.Forms.Button
    Friend WithEvents TblImpuesto As System.Windows.Forms.ListView
    Friend WithEvents BtnModificarImpuesto As System.Windows.Forms.Button
    Friend WithEvents BtnEnlazarImpuesto As System.Windows.Forms.Button
    Friend WithEvents EqtCoeficienteCompra As System.Windows.Forms.Label
    Friend WithEvents DisCoeficienteCompra As System.Windows.Forms.GroupBox
    Friend WithEvents EqtCoeficienteCompraComentario As System.Windows.Forms.Label
    Friend WithEvents TexCoeficienteCompra As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.BtnEliminar = New System.Windows.Forms.Button()
    Me.BtnNuevo = New System.Windows.Forms.Button()
    Me.BtnModificar = New System.Windows.Forms.Button()
    Me.Imagen4 = New System.Windows.Forms.PictureBox()
    Me.Imagen3 = New System.Windows.Forms.PictureBox()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.EqtProducto = New System.Windows.Forms.Label()
    Me.CmbProducto = New System.Windows.Forms.ComboBox()
    Me.EqtUsuario = New System.Windows.Forms.Label()
    Me.TexUsuario = New System.Windows.Forms.TextBox()
    Me.OrejaProducto = New System.Windows.Forms.TabControl()
    Me.OrejaProductoDato = New System.Windows.Forms.TabPage()
    Me.DisCoeficienteCompra = New System.Windows.Forms.GroupBox()
    Me.EqtCoeficienteCompraComentario = New System.Windows.Forms.Label()
    Me.TexCoeficienteCompra = New System.Windows.Forms.TextBox()
    Me.EqtCoeficienteCompra = New System.Windows.Forms.Label()
    Me.BtnRubroRapido = New System.Windows.Forms.Button()
    Me.BtnDepositoRapido = New System.Windows.Forms.Button()
    Me.BtnProveedorRapido = New System.Windows.Forms.Button()
    Me.EqtDeposito = New System.Windows.Forms.Label()
    Me.CmbDeposito = New System.Windows.Forms.ComboBox()
    Me.EqtPtoPedido = New System.Windows.Forms.Label()
    Me.TexPtoPedido = New System.Windows.Forms.TextBox()
    Me.CheckExistencia = New System.Windows.Forms.CheckBox()
    Me.TexMedidaCompra = New System.Windows.Forms.TextBox()
    Me.Label1 = New System.Windows.Forms.Label()
    Me.TexMedidaVenta = New System.Windows.Forms.TextBox()
    Me.EqtMedidaVenta = New System.Windows.Forms.Label()
    Me.EqtRubro = New System.Windows.Forms.Label()
    Me.EqtProveedor = New System.Windows.Forms.Label()
    Me.CmbRubro = New System.Windows.Forms.ComboBox()
    Me.CmbProveedor = New System.Windows.Forms.ComboBox()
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
    Me.BtnModificarImpuesto = New System.Windows.Forms.Button()
    Me.BtnEnlazarImpuesto = New System.Windows.Forms.Button()
    Me.BtnEliminarImpuesto = New System.Windows.Forms.Button()
    Me.BtnImpuestoRapido = New System.Windows.Forms.Button()
    Me.EqtUsuarioImpuesto = New System.Windows.Forms.Label()
    Me.TexUsuarioImpuesto = New System.Windows.Forms.TextBox()
    Me.TexValorTipo = New System.Windows.Forms.TextBox()
    Me.TexValor = New System.Windows.Forms.TextBox()
    Me.EqtValor = New System.Windows.Forms.Label()
    Me.EqtValorImpuesto = New System.Windows.Forms.Label()
    Me.CmbImpuesto = New System.Windows.Forms.ComboBox()
    Me.EqtImpuesto = New System.Windows.Forms.Label()
    Me.TblImpuesto = New System.Windows.Forms.ListView()
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.OrejaProducto.SuspendLayout()
    Me.OrejaProductoDato.SuspendLayout()
    Me.DisCoeficienteCompra.SuspendLayout()
    Me.OrejaProductoImpuesto.SuspendLayout()
    Me.DisValorImpuesto.SuspendLayout()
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
    Me.BtnEliminar.Location = New System.Drawing.Point(528, 256)
    Me.BtnEliminar.Name = "BtnEliminar"
    Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnEliminar.Size = New System.Drawing.Size(104, 24)
    Me.BtnEliminar.TabIndex = 23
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
    Me.BtnNuevo.Location = New System.Drawing.Point(528, 176)
    Me.BtnNuevo.Name = "BtnNuevo"
    Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNuevo.Size = New System.Drawing.Size(104, 24)
    Me.BtnNuevo.TabIndex = 22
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
    Me.BtnModificar.Location = New System.Drawing.Point(528, 56)
    Me.BtnModificar.Name = "BtnModificar"
    Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
    Me.BtnModificar.TabIndex = 21
    Me.BtnModificar.Text = "&Modificar datos"
    Me.BtnModificar.UseVisualStyleBackColor = False
    '
    'Imagen4
    '
    Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen4.Location = New System.Drawing.Point(568, 216)
    Me.Imagen4.Name = "Imagen4"
    Me.Imagen4.Size = New System.Drawing.Size(32, 32)
    Me.Imagen4.TabIndex = 72
    Me.Imagen4.TabStop = False
    '
    'Imagen3
    '
    Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen3.Location = New System.Drawing.Point(568, 136)
    Me.Imagen3.Name = "Imagen3"
    Me.Imagen3.Size = New System.Drawing.Size(32, 32)
    Me.Imagen3.TabIndex = 73
    Me.Imagen3.TabStop = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(568, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 74
    Me.Imagen1.TabStop = False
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
    Me.CmbProducto.Location = New System.Drawing.Point(192, 8)
    Me.CmbProducto.Name = "CmbProducto"
    Me.CmbProducto.Size = New System.Drawing.Size(320, 21)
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
    Me.OrejaProducto.Size = New System.Drawing.Size(496, 344)
    Me.OrejaProducto.TabIndex = 13
    '
    'OrejaProductoDato
    '
    Me.OrejaProductoDato.Controls.Add(Me.DisCoeficienteCompra)
    Me.OrejaProductoDato.Controls.Add(Me.TexCoeficienteCompra)
    Me.OrejaProductoDato.Controls.Add(Me.EqtCoeficienteCompra)
    Me.OrejaProductoDato.Controls.Add(Me.BtnRubroRapido)
    Me.OrejaProductoDato.Controls.Add(Me.BtnDepositoRapido)
    Me.OrejaProductoDato.Controls.Add(Me.BtnProveedorRapido)
    Me.OrejaProductoDato.Controls.Add(Me.EqtDeposito)
    Me.OrejaProductoDato.Controls.Add(Me.CmbDeposito)
    Me.OrejaProductoDato.Controls.Add(Me.EqtPtoPedido)
    Me.OrejaProductoDato.Controls.Add(Me.TexPtoPedido)
    Me.OrejaProductoDato.Controls.Add(Me.CheckExistencia)
    Me.OrejaProductoDato.Controls.Add(Me.TexMedidaCompra)
    Me.OrejaProductoDato.Controls.Add(Me.Label1)
    Me.OrejaProductoDato.Controls.Add(Me.TexMedidaVenta)
    Me.OrejaProductoDato.Controls.Add(Me.EqtMedidaVenta)
    Me.OrejaProductoDato.Controls.Add(Me.EqtRubro)
    Me.OrejaProductoDato.Controls.Add(Me.EqtProveedor)
    Me.OrejaProductoDato.Controls.Add(Me.CmbRubro)
    Me.OrejaProductoDato.Controls.Add(Me.CmbProveedor)
    Me.OrejaProductoDato.Controls.Add(Me.TexBarras)
    Me.OrejaProductoDato.Controls.Add(Me.EqtBarras)
    Me.OrejaProductoDato.Controls.Add(Me.TexNombre)
    Me.OrejaProductoDato.Controls.Add(Me.EqtNombre)
    Me.OrejaProductoDato.Controls.Add(Me.TexCodigo)
    Me.OrejaProductoDato.Controls.Add(Me.EqtCodigo)
    Me.OrejaProductoDato.Location = New System.Drawing.Point(4, 22)
    Me.OrejaProductoDato.Name = "OrejaProductoDato"
    Me.OrejaProductoDato.Size = New System.Drawing.Size(488, 318)
    Me.OrejaProductoDato.TabIndex = 0
    Me.OrejaProductoDato.Text = "Datos del producto"
    '
    'DisCoeficienteCompra
    '
    Me.DisCoeficienteCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisCoeficienteCompra.Controls.Add(Me.EqtCoeficienteCompraComentario)
    Me.DisCoeficienteCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisCoeficienteCompra.Location = New System.Drawing.Point(344, 240)
    Me.DisCoeficienteCompra.Name = "DisCoeficienteCompra"
    Me.DisCoeficienteCompra.Size = New System.Drawing.Size(128, 72)
    Me.DisCoeficienteCompra.TabIndex = 146
    Me.DisCoeficienteCompra.TabStop = False
    Me.DisCoeficienteCompra.Text = "Coeficiente Compra"
    '
    'EqtCoeficienteCompraComentario
    '
    Me.EqtCoeficienteCompraComentario.Location = New System.Drawing.Point(8, 16)
    Me.EqtCoeficienteCompraComentario.Name = "EqtCoeficienteCompraComentario"
    Me.EqtCoeficienteCompraComentario.Size = New System.Drawing.Size(112, 49)
    Me.EqtCoeficienteCompraComentario.TabIndex = 0
    Me.EqtCoeficienteCompraComentario.Text = "Cantidad unidades de compra para obtener una unidad de venta."
    '
    'TexCoeficienteCompra
    '
    Me.TexCoeficienteCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexCoeficienteCompra.Location = New System.Drawing.Point(344, 216)
    Me.TexCoeficienteCompra.MaxLength = 10
    Me.TexCoeficienteCompra.Name = "TexCoeficienteCompra"
    Me.TexCoeficienteCompra.Size = New System.Drawing.Size(128, 20)
    Me.TexCoeficienteCompra.TabIndex = 144
    Me.TexCoeficienteCompra.Text = "1"
    Me.TexCoeficienteCompra.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
    '
    'EqtCoeficienteCompra
    '
    Me.EqtCoeficienteCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtCoeficienteCompra.AutoSize = True
    Me.EqtCoeficienteCompra.Location = New System.Drawing.Point(344, 200)
    Me.EqtCoeficienteCompra.Name = "EqtCoeficienteCompra"
    Me.EqtCoeficienteCompra.Size = New System.Drawing.Size(122, 13)
    Me.EqtCoeficienteCompra.TabIndex = 145
    Me.EqtCoeficienteCompra.Text = "Coeficiente Compra (R) :"
    '
    'BtnRubroRapido
    '
    Me.BtnRubroRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnRubroRapido.Location = New System.Drawing.Point(176, 175)
    Me.BtnRubroRapido.Name = "BtnRubroRapido"
    Me.BtnRubroRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnRubroRapido.TabIndex = 8
    Me.BtnRubroRapido.Text = ">"
    '
    'BtnDepositoRapido
    '
    Me.BtnDepositoRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnDepositoRapido.Location = New System.Drawing.Point(176, 143)
    Me.BtnDepositoRapido.Name = "BtnDepositoRapido"
    Me.BtnDepositoRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnDepositoRapido.TabIndex = 6
    Me.BtnDepositoRapido.Text = ">"
    '
    'BtnProveedorRapido
    '
    Me.BtnProveedorRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnProveedorRapido.Location = New System.Drawing.Point(176, 111)
    Me.BtnProveedorRapido.Name = "BtnProveedorRapido"
    Me.BtnProveedorRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnProveedorRapido.TabIndex = 5
    Me.BtnProveedorRapido.Text = ">"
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
    'CmbDeposito
    '
    Me.CmbDeposito.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbDeposito.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbDeposito.Location = New System.Drawing.Point(208, 144)
    Me.CmbDeposito.Name = "CmbDeposito"
    Me.CmbDeposito.Size = New System.Drawing.Size(264, 21)
    Me.CmbDeposito.Sorted = True
    Me.CmbDeposito.TabIndex = 7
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
    Me.TexPtoPedido.Size = New System.Drawing.Size(160, 20)
    Me.TexPtoPedido.TabIndex = 12
    Me.TexPtoPedido.Text = "0"
    Me.TexPtoPedido.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
    '
    'CheckExistencia
    '
    Me.CheckExistencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CheckExistencia.Checked = True
    Me.CheckExistencia.CheckState = System.Windows.Forms.CheckState.Checked
    Me.CheckExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.CheckExistencia.Location = New System.Drawing.Point(344, 48)
    Me.CheckExistencia.Name = "CheckExistencia"
    Me.CheckExistencia.Size = New System.Drawing.Size(128, 16)
    Me.CheckExistencia.TabIndex = 3
    Me.CheckExistencia.Text = "&Llevar existencia"
    '
    'TexMedidaCompra
    '
    Me.TexMedidaCompra.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexMedidaCompra.Location = New System.Drawing.Point(176, 208)
    Me.TexMedidaCompra.MaxLength = 10
    Me.TexMedidaCompra.Name = "TexMedidaCompra"
    Me.TexMedidaCompra.Size = New System.Drawing.Size(160, 20)
    Me.TexMedidaCompra.TabIndex = 11
    '
    'Label1
    '
    Me.Label1.AutoSize = True
    Me.Label1.Location = New System.Drawing.Point(16, 208)
    Me.Label1.Name = "Label1"
    Me.Label1.Size = New System.Drawing.Size(139, 13)
    Me.Label1.TabIndex = 137
    Me.Label1.Text = "Unidad medida compra (R) :"
    '
    'TexMedidaVenta
    '
    Me.TexMedidaVenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexMedidaVenta.Location = New System.Drawing.Point(176, 240)
    Me.TexMedidaVenta.MaxLength = 10
    Me.TexMedidaVenta.Name = "TexMedidaVenta"
    Me.TexMedidaVenta.Size = New System.Drawing.Size(160, 20)
    Me.TexMedidaVenta.TabIndex = 10
    '
    'EqtMedidaVenta
    '
    Me.EqtMedidaVenta.AutoSize = True
    Me.EqtMedidaVenta.Location = New System.Drawing.Point(16, 240)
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
    'CmbRubro
    '
    Me.CmbRubro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbRubro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbRubro.Location = New System.Drawing.Point(208, 176)
    Me.CmbRubro.Name = "CmbRubro"
    Me.CmbRubro.Size = New System.Drawing.Size(264, 21)
    Me.CmbRubro.Sorted = True
    Me.CmbRubro.TabIndex = 9
    '
    'CmbProveedor
    '
    Me.CmbProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbProveedor.Location = New System.Drawing.Point(208, 112)
    Me.CmbProveedor.Name = "CmbProveedor"
    Me.CmbProveedor.Size = New System.Drawing.Size(264, 21)
    Me.CmbProveedor.Sorted = True
    Me.CmbProveedor.TabIndex = 6
    '
    'TexBarras
    '
    Me.TexBarras.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexBarras.Location = New System.Drawing.Point(176, 80)
    Me.TexBarras.Name = "TexBarras"
    Me.TexBarras.Size = New System.Drawing.Size(160, 20)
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
    Me.TexNombre.Size = New System.Drawing.Size(296, 20)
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
    Me.TexCodigo.Size = New System.Drawing.Size(160, 20)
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
    Me.TexObservacion.Size = New System.Drawing.Size(320, 20)
    Me.TexObservacion.TabIndex = 20
    '
    'DisValorImpuesto
    '
    Me.DisValorImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisValorImpuesto.Controls.Add(Me.BtnModificarImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.BtnEnlazarImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.BtnEliminarImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.BtnImpuestoRapido)
    Me.DisValorImpuesto.Controls.Add(Me.EqtUsuarioImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.TexUsuarioImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.TexValorTipo)
    Me.DisValorImpuesto.Controls.Add(Me.TexValor)
    Me.DisValorImpuesto.Controls.Add(Me.EqtValor)
    Me.DisValorImpuesto.Controls.Add(Me.EqtValorImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.CmbImpuesto)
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
    'BtnModificarImpuesto
    '
    Me.BtnModificarImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnModificarImpuesto.Enabled = False
    Me.BtnModificarImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnModificarImpuesto.Location = New System.Drawing.Point(352, 48)
    Me.BtnModificarImpuesto.Name = "BtnModificarImpuesto"
    Me.BtnModificarImpuesto.Size = New System.Drawing.Size(96, 24)
    Me.BtnModificarImpuesto.TabIndex = 127
    Me.BtnModificarImpuesto.Text = "&Modificar impuesto"
    '
    'BtnEnlazarImpuesto
    '
    Me.BtnEnlazarImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnEnlazarImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnEnlazarImpuesto.Location = New System.Drawing.Point(352, 16)
    Me.BtnEnlazarImpuesto.Name = "BtnEnlazarImpuesto"
    Me.BtnEnlazarImpuesto.Size = New System.Drawing.Size(96, 24)
    Me.BtnEnlazarImpuesto.TabIndex = 17
    Me.BtnEnlazarImpuesto.Text = "&Enlazar impuesto"
    '
    'BtnEliminarImpuesto
    '
    Me.BtnEliminarImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnEliminarImpuesto.Enabled = False
    Me.BtnEliminarImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnEliminarImpuesto.Location = New System.Drawing.Point(352, 80)
    Me.BtnEliminarImpuesto.Name = "BtnEliminarImpuesto"
    Me.BtnEliminarImpuesto.Size = New System.Drawing.Size(96, 24)
    Me.BtnEliminarImpuesto.TabIndex = 18
    Me.BtnEliminarImpuesto.Text = "&Eliminar impuesto"
    '
    'BtnImpuestoRapido
    '
    Me.BtnImpuestoRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnImpuestoRapido.Location = New System.Drawing.Point(120, 24)
    Me.BtnImpuestoRapido.Name = "BtnImpuestoRapido"
    Me.BtnImpuestoRapido.Size = New System.Drawing.Size(24, 24)
    Me.BtnImpuestoRapido.TabIndex = 14
    Me.BtnImpuestoRapido.Text = ">"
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
    Me.TexUsuarioImpuesto.Location = New System.Drawing.Point(216, 216)
    Me.TexUsuarioImpuesto.Name = "TexUsuarioImpuesto"
    Me.TexUsuarioImpuesto.Size = New System.Drawing.Size(232, 20)
    Me.TexUsuarioImpuesto.TabIndex = 125
    '
    'TexValorTipo
    '
    Me.TexValorTipo.BackColor = System.Drawing.SystemColors.Control
    Me.TexValorTipo.Location = New System.Drawing.Point(288, 56)
    Me.TexValorTipo.Name = "TexValorTipo"
    Me.TexValorTipo.ReadOnly = True
    Me.TexValorTipo.Size = New System.Drawing.Size(48, 20)
    Me.TexValorTipo.TabIndex = 122
    '
    'TexValor
    '
    Me.TexValor.Location = New System.Drawing.Point(152, 56)
    Me.TexValor.Name = "TexValor"
    Me.TexValor.Size = New System.Drawing.Size(128, 20)
    Me.TexValor.TabIndex = 16
    Me.TexValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
    '
    'EqtValor
    '
    Me.EqtValor.AutoSize = True
    Me.EqtValor.Location = New System.Drawing.Point(8, 56)
    Me.EqtValor.Name = "EqtValor"
    Me.EqtValor.Size = New System.Drawing.Size(86, 13)
    Me.EqtValor.TabIndex = 81
    Me.EqtValor.Text = "Valor a registrar :"
    '
    'EqtValorImpuesto
    '
    Me.EqtValorImpuesto.AutoSize = True
    Me.EqtValorImpuesto.Location = New System.Drawing.Point(8, 24)
    Me.EqtValorImpuesto.Name = "EqtValorImpuesto"
    Me.EqtValorImpuesto.Size = New System.Drawing.Size(105, 13)
    Me.EqtValorImpuesto.TabIndex = 70
    Me.EqtValorImpuesto.Text = "Selección impuesto :"
    '
    'CmbImpuesto
    '
    Me.CmbImpuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbImpuesto.Location = New System.Drawing.Point(152, 24)
    Me.CmbImpuesto.Name = "CmbImpuesto"
    Me.CmbImpuesto.Size = New System.Drawing.Size(184, 21)
    Me.CmbImpuesto.TabIndex = 15
    '
    'EqtImpuesto
    '
    Me.EqtImpuesto.AutoSize = True
    Me.EqtImpuesto.Location = New System.Drawing.Point(16, 96)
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
    Me.TblImpuesto.Location = New System.Drawing.Point(8, 112)
    Me.TblImpuesto.Name = "TblImpuesto"
    Me.TblImpuesto.Size = New System.Drawing.Size(440, 96)
    Me.TblImpuesto.TabIndex = 19
    Me.TblImpuesto.UseCompatibleStateImageBehavior = False
    Me.TblImpuesto.View = System.Windows.Forms.View.Details
    '
    'NProducto
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(648, 430)
    Me.Controls.Add(Me.OrejaProducto)
    Me.Controls.Add(Me.EqtUsuario)
    Me.Controls.Add(Me.TexUsuario)
    Me.Controls.Add(Me.EqtProducto)
    Me.Controls.Add(Me.CmbProducto)
    Me.Controls.Add(Me.BtnEliminar)
    Me.Controls.Add(Me.BtnNuevo)
    Me.Controls.Add(Me.BtnModificar)
    Me.Controls.Add(Me.Imagen4)
    Me.Controls.Add(Me.Imagen3)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "NProducto"
    Me.Text = "Nuevo/Modificar/Eliminar Producto"
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.OrejaProducto.ResumeLayout(False)
    Me.OrejaProductoDato.ResumeLayout(False)
    Me.OrejaProductoDato.PerformLayout()
    Me.DisCoeficienteCompra.ResumeLayout(False)
    Me.OrejaProductoImpuesto.ResumeLayout(False)
    Me.OrejaProductoImpuesto.PerformLayout()
    Me.DisValorImpuesto.ResumeLayout(False)
    Me.DisValorImpuesto.PerformLayout()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

    Dim SeleccionProducto As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean
    Dim DatosNoGuardadosImpuestos As Boolean

    Const Porcentaje As String = "%"
    Const Absoluto As String = "Abs"

    Private Sub NProducto_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        e.Cancel = True
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                Exit Sub
            End If
        End If
        Me.Visible = False
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(1).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnNProducto.Enabled = True
        frmMExistencia.BtnProductoRapido.Enabled = True
        frmAExistencia.Enabled = True
        SubLimpiarTex()
    End Sub

    Private Sub NProducto_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "PEN07")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionProducto = ""
        ' Inicializar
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

    Private Sub NProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            ' bloqueo de pc
            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If
            SubAbrirTblBD("SELECT * FROM VProducto")
            SubAbrirTblBD2("SELECT * FROM VProveedor ORDER BY NombreProveedor")
            SubAbrirTblBD3("SELECT * FROM VDeposito ORDER BY NombreDeposito")
            SubAbrirTblBD4("SELECT * FROM VRubro ORDER BY NombreRubro")
            SubAbrirTblBD5("SELECT * FROM VImpuesto ORDER BY NombreImpuesto")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada producto
            CmbProducto.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbProducto.Items.Add(FTbl("NombreProducto").ToString)
            Next
            ' combinada proveedor
            CmbProveedor.Items.Clear()
            ' ATENCION: SE CARGA DE BD
            'CmbProveedor.Items.Add(UsualmenteProducido)
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
            Next
            ' combinada depósito
            CmbDeposito.Items.Clear()
            For Ciclo = 0 To TTbl3.Rows.Count - 1
                Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                CmbDeposito.Items.Add(FTbl3("NombreDeposito").ToString)
            Next
            ' combinada rubro
            CmbRubro.Items.Clear()
            For Ciclo = 0 To TTbl4.Rows.Count - 1
                Dim FTbl4 As DataRow = TTbl4.Rows(Ciclo)
                CmbRubro.Items.Add(FTbl4("NombreRubro").ToString)
            Next
            ' combinada impuesto
            CmbImpuesto.Items.Clear()
            For Ciclo = 0 To TTbl5.Rows.Count - 1
                Dim FTbl5 As DataRow = TTbl5.Rows(Ciclo)
                If CBool(FTbl5("EsPorcentualNoAbsoluto").ToString) Then CmbImpuesto.Items.Add(FTbl5("NombreImpuesto").ToString)
            Next
            If SeleccionProducto <> "" Then
                CambioInterno = True
                CmbProducto.Text = SeleccionProducto
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
            DatosNoGuardadosImpuestos = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProducto.SelectedIndexChanged
        Dim Ciclo As Int32
        Dim Fila As Int32
        Dim Continuar As Boolean = True
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbProducto.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto = '" & CmbProducto.Text & "'")
                    SubAbrirTblBD2("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & CmbProducto.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    TexNombre.Text = FTbl("NombreProducto").ToString
                    TexCodigo.Text = FTbl("CodigoProducto").ToString
                    TexBarras.Text = FTbl("CodigoBarras").ToString
                    CmbProveedor.Text = FTbl("ProveedorProducido").ToString
                    CmbDeposito.Text = FTbl("Deposito").ToString
                    CmbRubro.Text = FTbl("NombreRubro").ToString
                    TexMedidaVenta.Text = FTbl("MedidaVenta").ToString
                    TexMedidaCompra.Text = FTbl("MedidaCompra").ToString
                    TexCoeficienteCompra.Text = FTbl("CoeficienteCompra").ToString
                    TexPtoPedido.Text = FTbl("PuntoPedido").ToString
                    If CBool(FTbl("LlevarExistencia").ToString) Then
                        CheckExistencia.CheckState = System.Windows.Forms.CheckState.Checked
                    Else
                        CheckExistencia.CheckState = System.Windows.Forms.CheckState.Unchecked
                    End If
                    TexObservacion.Text = FTbl("Observacion").ToString
                    TexUsuario.Text = FTbl("Usuario").ToString
                    ' Borrar tabla impuestos
                    TblImpuesto.Clear()
                    ' Inicializar lista
                    SubColumnasTblImpuesto()
                    ' Ingresar impuestos del producto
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
                            .Items(Fila + 1).SubItems.Add(FTbl2("Valor").ToString)
                        End With
                    Next
                    ' Inicializar controles
                    SubControlesImpuesto()
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                    ' Deshabilitar la funcion no guardados en impuestos
                    DatosNoGuardadosImpuestos = False
                    ' Llevar foco a caja de texto
                    TexNombre.Focus()
                    Cursor = Cursors.Default
                End If
            End If
            ' Activar botón modificar en caso de haber algo seleccionado
            If CmbProducto.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionProducto = CmbProducto.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubControlesImpuesto()
        ' Inicializar controles
        BtnEnlazarImpuesto.Enabled = True
        BtnEnlazarImpuesto.Text = "&Enlazar impuesto"
        BtnModificarImpuesto.Enabled = False
        BtnEliminarImpuesto.Enabled = False
        CmbImpuesto.Enabled = True
        CmbImpuesto.SelectedIndex = -1
        TexValor.Text = ""
        TexValorTipo.Text = ""
        TexUsuarioImpuesto.Text = ""
        DatosNoGuardadosImpuestos = False
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaProducto.TabPages.Item(0).Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TblImpuesto.Items.Clear()
        CmbProveedor.SelectedIndex = -1
        CmbDeposito.SelectedIndex = -1
        CmbRubro.SelectedIndex = -1
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbProveedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProveedor.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexBarras_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexBarras.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbDeposito_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbDeposito.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexPtoPedido_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexPtoPedido.TextChanged
        DatosNoGuardados = True
        If TexPtoPedido.Text = "" Then TexPtoPedido.Text = "0"
    End Sub

  Private Sub ChcExistencia_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckExistencia.CheckedChanged
    DatosNoGuardados = True
    If CheckExistencia.Checked Then
      TexPtoPedido.ReadOnly = False
    Else
      TexPtoPedido.Text = "0"
      TexPtoPedido.ReadOnly = True
    End If
  End Sub

    Private Sub TexCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigo.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexMedidaCompra.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexMedidaVenta_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexMedidaVenta.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbRubro_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbRubro.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
            If CmbProducto.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del producto " & StrConv(CmbProducto.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto = '" & CmbProducto.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Eliminar registro
                    FTbl.Delete()
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Borrar registro en pantalla
                    SubLimpiarTex()
                    ' Borrar el banco en la combinada
                    CmbProducto.Items.Remove(CmbProducto.Text)
                    ' Borrar tabla impuestos
                    TblImpuesto.Clear()
                    ' Inicializar lista
                    SubColumnasTblImpuesto()
                    ' Inicializar controles
                    SubControlesImpuesto()
                    ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
                    '' Indicar que fue con éxito
                    'MessageBox.Show(CmtEliminado, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                    DatosNoGuardadosImpuestos = False
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

  Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
    Dim Continuar As Boolean = True
    Try
      ' Si está en versión Demo, no es posible crear un nuevo producto
      If EstadoPrograma = Demo Then
        MessageBox.Show(CmtEstadoDemoCrear, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
      Else
        ' Si la combinada de seleccion de producto no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
        ' Saber también si está configurado preguntar
        If CmbProducto.Text <> "" And PreguntarCrearModificar Then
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
          SubAbrirTblBD("SELECT * FROM VProducto")
          Dim FNTbl As DataRow = TTbl.NewRow()
          FNTbl("NombreProducto") = TexNombre.Text
          FNTbl("CodigoProducto") = TexCodigo.Text
          FNTbl("CodigoBarras") = TexBarras.Text
          FNTbl("ProveedorProducido") = CmbProveedor.Text
          FNTbl("Deposito") = CmbDeposito.Text
          FNTbl("NombreRubro") = CmbRubro.Text
          FNTbl("MedidaVenta") = TexMedidaVenta.Text
          FNTbl("MedidaCompra") = TexMedidaCompra.Text
          FNTbl("CoeficienteCompra") = TexCoeficienteCompra.Text
          FNTbl("PuntoPedido") = TexPtoPedido.Text
          'If CheckExistencia.Checked Then
          'FNTbl("LlevarExistencia") = True
          'Else
          'FNTbl("LlevarExistencia") = False
          'End If
          FNTbl("LlevarExistencia") = CheckExistencia.Checked
          FNTbl("Observacion") = TexObservacion.Text
          FNTbl("Usuario") = UsuarioActual
          ' nueva fila a la tabla
          TTbl.Rows.Add(FNTbl)
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Ingresar valor a combinada
          CmbProducto.Items.Add(TexNombre.Text)
          ' Cambiar el nombre
          CambioInterno = True
          CmbProducto.Text = TexNombre.Text
          CambioInterno = False
          ' Inicializar controles
          SubControlesImpuesto()
          ' Borrar tabla impuestos
          TblImpuesto.Clear()
          ' Inicializar lista
          SubColumnasTblImpuesto()
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
          DatosNoGuardadosImpuestos = False
          Cursor = Cursors.Default
        End If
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
            If CmbProducto.Text = "" Then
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
                    SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto = '" & CmbProducto.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Registrar las modificaciones
                    FTbl("NombreProducto") = TexNombre.Text
                    FTbl("CodigoProducto") = TexCodigo.Text
                    FTbl("CodigoBarras") = TexBarras.Text
                    FTbl("ProveedorProducido") = CmbProveedor.Text
                    FTbl("Deposito") = CmbDeposito.Text
                    FTbl("NombreRubro") = CmbRubro.Text
                    FTbl("MedidaVenta") = TexMedidaVenta.Text
                    FTbl("MedidaCompra") = TexMedidaCompra.Text
                    FTbl("CoeficienteCompra") = TexCoeficienteCompra.Text
                    FTbl("PuntoPedido") = TexPtoPedido.Text
                    'If CheckExistencia.Checked Then
                    'FTbl("LlevarExistencia") = True
                    'Else
                    'FTbl("LlevarExistencia") = False
                    'End If
                    FTbl("LlevarExistencia") = CheckExistencia.Checked
                    FTbl("Observacion") = TexObservacion.Text
                    FTbl("Usuario") = UsuarioActual
                    ' datos a base
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Indicar que fue con éxito
                    MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Saber si se modificó la clave primaria
                    If TexNombre.Text <> CmbProducto.Text Then
                        ' Cambió el nombre
                        ' Modificar la lista y seleccionar el nuevo
                        CambioInterno = True
                        CmbProducto.Items.Add(TexNombre.Text)
                        CmbProducto.Items.Remove(CmbProducto.Text)
                        CmbProducto.Text = TexNombre.Text
                        CambioInterno = False
                    End If
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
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

    Private Sub CmbProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbProducto.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub BtnProveedorRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnProveedorRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NProveedor") Then
            'Dim FrmNProveedor As New NProveedor
            frmNProveedor.MdiParent = CType(MdiParent, VentaTec)
            frmNProveedor.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(3).MenuItems(1).Enabled = False
            BtnProveedorRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnDepositoRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnDepositoRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NDeposito") Then
            'Dim FrmNDeposito As New NDeposito
            frmNDeposito.MdiParent = CType(MdiParent, VentaTec)
            frmNDeposito.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(9).MenuItems(1).Enabled = False
            BtnDepositoRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnRubroRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRubroRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NRubroProducto") Then
            Dim FrmNRubroProducto As New NRubroProducto
            FrmNRubroProducto.MdiParent = CType(MdiParent, VentaTec)
            FrmNRubroProducto.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(4).Enabled = False
            BtnRubroRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnImpuestoRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImpuestoRapido.Click
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NImpuesto") Then
            'Dim FrmNImpuesto As New NImpuesto
            frmNImpuesto.MdiParent = CType(MdiParent, VentaTec)
            frmNImpuesto.Visible = True
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(8).MenuItems(1).Enabled = False
            BtnImpuestoRapido.Enabled = False
        Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub CmbImpuesto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpuesto.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            If CmbImpuesto.Text <> "" Then
                ' Verifcar que no haya datos sin registrar
                If DatosNoGuardadosImpuestos Then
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
                    SubAbrirTblBD("SELECT * FROM VImpuesto WHERE NombreImpuesto = '" & CmbImpuesto.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    If CBool(FTbl("EsPorcentualNoAbsoluto").ToString) Then
                        TexValorTipo.Text = Porcentaje
                    Else
                        TexValorTipo.Text = Absoluto
                    End If
                    TexValor.Text = FTbl("Valor").ToString
                    ' Deshabilitar la funcion no guardados y manejar controles
                    DatosNoGuardadosImpuestos = False
                    BtnEnlazarImpuesto.Enabled = True
                    BtnEnlazarImpuesto.Text = "&Enlazar impuesto"
                    Cursor = Cursors.Default
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexValor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexValor.TextChanged
        DatosNoGuardadosImpuestos = True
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
            ' Traer el registro y habilitar controles
            If TblImpuesto.SelectedItems.Count > 0 Then
                ' Hay selección
                ' datos seleccionados a las caja de texto
                Cursor = Cursors.WaitCursor
                ' base registro
                SubAbrirTblBD("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexValor.Text = FTbl("Valor").ToString
                If CBool(FTbl("EsPorcentualNoAbsoluto").ToString) Then
                    TexValorTipo.Text = Porcentaje
                Else
                    TexValorTipo.Text = Absoluto
                End If
                TexUsuarioImpuesto.Text = FTbl("Usuario").ToString
                ' Activar y desactivar controles
                BtnEnlazarImpuesto.Enabled = True
                BtnEliminarImpuesto.Enabled = True
                BtnModificarImpuesto.Enabled = True
                CmbImpuesto.Enabled = False
                BtnEnlazarImpuesto.Text = "&Habilitar enlace"
                ' Deshabilitar la funcion no guardados
                DatosNoGuardadosImpuestos = False
                Cursor = Cursors.Default
            Else
                ' No hay selección
                SubControlesImpuesto()
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnEnlazarImpuesto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEnlazarImpuesto.Click
        Dim Fila As Int32
        Try
            ' Registrar en caso de haber seleccionado un registro
            If BtnEnlazarImpuesto.Text = "&Habilitar enlace" Then
                SubControlesImpuesto()
                CmbImpuesto.Focus()
            Else
                If CmbImpuesto.Text <> "" Then
                    Cursor = Cursors.WaitCursor
                    SubAbrirTblBD("SELECT * FROM VProductoImpuesto")
                    Dim FNTbl As DataRow = TTbl.NewRow()
                    FNTbl("NombreProducto") = TexNombre.Text
                    FNTbl("NombreImpuesto") = CmbImpuesto.Text
                    If TexValorTipo.Text = Porcentaje Then
                        FNTbl("EsPorcentualNoAbsoluto") = True
                    Else
                        FNTbl("EsPorcentualNoAbsoluto") = False
                    End If
                    FNTbl("Valor") = TexValor.Text
                    FNTbl("Usuario") = UsuarioActual
                    ' nueva fila a la tabla
                    TTbl.Rows.Add(FNTbl)
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Ingresar valor a tabla
                    With TblImpuesto
                        Fila = .Items.Count - 1
                        .Items.Add(CmbImpuesto.Text, Fila)
                        .Items(Fila + 1).SubItems.Add(TexValorTipo.Text)
                        .Items(Fila + 1).SubItems.Add(FormatNumber(TexValor.Text, 2))
                    End With
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardadosImpuestos = False
                    Cursor = Cursors.Default
                Else
                    MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnModificarImpuesto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificarImpuesto.Click
        Try
            If TblImpuesto.SelectedItems.Count > 0 Then
                Cursor = Cursors.WaitCursor
                ' base registro
                SubAbrirTblBD("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' Saber valor antiguo de importe
                FTbl("Valor") = TexValor.Text
                ' datos a base
                BDTbl.Update(TTbl)
                TTbl.AcceptChanges()
                ' ATENCION: CUANTO MENOS CLICK MEJOR, ASI QUE ANULAMOS EL MENSAJE Y SE NOTA EL CAMBIO POR EL CAMBIO EN CONTROL TABLA
                '' Indicar que fue con éxito
                'MessageBox.Show(CmtModificado, _
                '                CmtTituloMensaje, _
                '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                ' Cambiar el valor en la lista
                TblImpuesto.Items(TblImpuesto.FocusedItem.Index).SubItems(2).Text = TexValor.Text
                ' Deshabilitar la funcion no guardados
                DatosNoGuardadosImpuestos = False
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnEliminarImpuesto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminarImpuesto.Click
        Try
            ' Verificar que hay un valor seleccionado
            If TblImpuesto.SelectedItems.Count > 0 Then
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show("¿Desea eliminar en el producto " & StrConv(TexNombre.Text, VbStrConv.Uppercase) & " los datos del impuesto " & TblImpuesto.SelectedItems(0).Text & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    ' base registro
                    SubAbrirTblBD("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Eliminar registro
                    FTbl.Delete()
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Borrar valor en la lista
                    Dim Item As System.Windows.Forms.ListViewItem
                    For Each Item In TblImpuesto.SelectedItems
                        TblImpuesto.Items.Remove(Item)
                    Next
                    ' Inicializar controles
                    SubControlesImpuesto()
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardadosImpuestos = False
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexPtoPedido_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPtoPedido.KeyPress
        SubCondicionNumeroReal(TexPtoPedido, e.KeyChar)
    End Sub

    Private Sub TexValor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexValor.KeyPress
        SubCondicionNumeroReal(TexValor, e.KeyChar)
    End Sub

    Private Sub CmbProducto_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProducto.KeyUp
        ' En este sub se coloca la lista de productos que coinciden con las palabras ingresadas
        Dim Ciclo As Int32
        Try
            If CmbProducto.Text <> "" Then
                ' tabla con selección
                SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto LIKE '%" & CmbProducto.Text & "%'")
            Else
                ' tabla sin selección
                SubAbrirTblBD("SELECT * FROM VProducto")
            End If
            ' combinada producto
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

    Private Sub TexCoeficienteCompra_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexCoeficienteCompra.KeyPress
        SubCondicionNumeroReal(TexPtoPedido, e.KeyChar)
    End Sub

    Private Sub NProducto_VisibleChanged(sender As Object, e As System.EventArgs) Handles Me.VisibleChanged
        SubLimpiarTex()
        'CmbProducto.Items.Clear()
        CmbProducto.SelectedIndex = -1
        CmbDeposito.Items.Clear()
        CmbImpuesto.Items.Clear()
        CmbProveedor.Items.Clear()
        CmbRubro.Items.Clear()
        ' inicialización
        DatosNoGuardados = False
        DatosNoGuardadosImpuestos = False
    End Sub

End Class
