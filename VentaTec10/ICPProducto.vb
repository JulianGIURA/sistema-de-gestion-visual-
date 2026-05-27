Imports System.Drawing.Printing

Public Class ICPProducto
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
        Me.TblProducto.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents BtnSiguienteTerminar As System.Windows.Forms.Button
    Friend WithEvents OrejaProducto As System.Windows.Forms.TabPage
    Friend WithEvents TexPrecioConImp As System.Windows.Forms.TextBox
    Friend WithEvents EqtUnidad As System.Windows.Forms.Label
    Friend WithEvents TexUnidad As System.Windows.Forms.TextBox
    Friend WithEvents EqtCodigo As System.Windows.Forms.Label
    Friend WithEvents TexCodigo As System.Windows.Forms.TextBox
    Friend WithEvents EqtObservacionProducto As System.Windows.Forms.Label
    Friend WithEvents TexObservacionProducto As System.Windows.Forms.TextBox
    Friend WithEvents EqtDescuentoProducto As System.Windows.Forms.Label
    Friend WithEvents TexDescuentoProducto As System.Windows.Forms.TextBox
    Friend WithEvents EqtPrecioSinImp As System.Windows.Forms.Label
    Friend WithEvents TexPrecioSinImp As System.Windows.Forms.TextBox
    Friend WithEvents EqtCantidad As System.Windows.Forms.Label
    Friend WithEvents TexCantidad As System.Windows.Forms.TextBox
    Friend WithEvents TblProducto As System.Windows.Forms.ListView
    Friend WithEvents EqtHerencia As System.Windows.Forms.Label
    Friend WithEvents CmbHerencia As System.Windows.Forms.ComboBox
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents CmbProducto As System.Windows.Forms.ComboBox
    Friend WithEvents OrejaImpuesto As System.Windows.Forms.TabPage
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtValor As System.Windows.Forms.Label
    Friend WithEvents TexValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtTipoImpuesto As System.Windows.Forms.Label
    Friend WithEvents TexTipoImpuesto As System.Windows.Forms.TextBox
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents ListaImpuesto As System.Windows.Forms.ListBox
    Friend WithEvents EqtProductoIngresado As System.Windows.Forms.Label
    Friend WithEvents ListaProductoIngresado As System.Windows.Forms.ListBox
    Friend WithEvents OrejaEComprobanteProducto As System.Windows.Forms.TabControl
    Friend WithEvents EqtBruto As System.Windows.Forms.Label
    Friend WithEvents TexBruto As System.Windows.Forms.TextBox
    Friend WithEvents EqtDescuento As System.Windows.Forms.Label
    Friend WithEvents TexDescuento As System.Windows.Forms.TextBox
    Friend WithEvents EqtSubTotal As System.Windows.Forms.Label
    Friend WithEvents TexSubTotal As System.Windows.Forms.TextBox
    Friend WithEvents EqtTotalImpuesto As System.Windows.Forms.Label
    Friend WithEvents TexTotalImpuesto As System.Windows.Forms.TextBox
    Friend WithEvents EqtTotal As System.Windows.Forms.Label
    Friend WithEvents TexTotal As System.Windows.Forms.TextBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtDeposito As System.Windows.Forms.Label
    Friend WithEvents CmbDeposito As System.Windows.Forms.ComboBox
    Friend WithEvents CheckExistencia As System.Windows.Forms.CheckBox
    Friend WithEvents BtnModificarProducto As System.Windows.Forms.Button
    Friend WithEvents BtnNuevoProducto As System.Windows.Forms.Button
    Friend WithEvents EqtPrecioConImp As System.Windows.Forms.Label
    Friend WithEvents EqtDescuentoTotalProducto As System.Windows.Forms.Label
    Friend WithEvents TexDescuentoTotalProducto As System.Windows.Forms.TextBox
    Friend WithEvents EqtTotalProducto As System.Windows.Forms.Label
    Friend WithEvents TexTotalProducto As System.Windows.Forms.TextBox
    Friend WithEvents EqtSubtotalProducto As System.Windows.Forms.Label
    Friend WithEvents TexSubtotalProducto As System.Windows.Forms.TextBox
    Friend WithEvents BtnCancelar As System.Windows.Forms.Button
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents BtnEliminarProducto As System.Windows.Forms.Button
    Friend WithEvents BtnCB As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.BtnSiguienteTerminar = New System.Windows.Forms.Button
        Me.OrejaProducto = New System.Windows.Forms.TabPage
        Me.BtnCB = New System.Windows.Forms.Button
        Me.BtnEliminarProducto = New System.Windows.Forms.Button
        Me.EqtSubtotalProducto = New System.Windows.Forms.Label
        Me.TexSubtotalProducto = New System.Windows.Forms.TextBox
        Me.EqtTotalProducto = New System.Windows.Forms.Label
        Me.TexTotalProducto = New System.Windows.Forms.TextBox
        Me.EqtDescuentoTotalProducto = New System.Windows.Forms.Label
        Me.TexDescuentoTotalProducto = New System.Windows.Forms.TextBox
        Me.BtnModificarProducto = New System.Windows.Forms.Button
        Me.CheckExistencia = New System.Windows.Forms.CheckBox
        Me.EqtDeposito = New System.Windows.Forms.Label
        Me.CmbDeposito = New System.Windows.Forms.ComboBox
        Me.EqtPrecioConImp = New System.Windows.Forms.Label
        Me.TexPrecioConImp = New System.Windows.Forms.TextBox
        Me.EqtUnidad = New System.Windows.Forms.Label
        Me.TexUnidad = New System.Windows.Forms.TextBox
        Me.BtnNuevoProducto = New System.Windows.Forms.Button
        Me.EqtCodigo = New System.Windows.Forms.Label
        Me.TexCodigo = New System.Windows.Forms.TextBox
        Me.EqtObservacionProducto = New System.Windows.Forms.Label
        Me.TexObservacionProducto = New System.Windows.Forms.TextBox
        Me.EqtDescuentoProducto = New System.Windows.Forms.Label
        Me.TexDescuentoProducto = New System.Windows.Forms.TextBox
        Me.EqtPrecioSinImp = New System.Windows.Forms.Label
        Me.TexPrecioSinImp = New System.Windows.Forms.TextBox
        Me.EqtCantidad = New System.Windows.Forms.Label
        Me.TexCantidad = New System.Windows.Forms.TextBox
        Me.TblProducto = New System.Windows.Forms.ListView
        Me.EqtHerencia = New System.Windows.Forms.Label
        Me.CmbHerencia = New System.Windows.Forms.ComboBox
        Me.EqtProducto = New System.Windows.Forms.Label
        Me.CmbProducto = New System.Windows.Forms.ComboBox
        Me.OrejaImpuesto = New System.Windows.Forms.TabPage
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.EqtValor = New System.Windows.Forms.Label
        Me.TexValor = New System.Windows.Forms.TextBox
        Me.EqtTipoImpuesto = New System.Windows.Forms.Label
        Me.TexTipoImpuesto = New System.Windows.Forms.TextBox
        Me.EqtImpuesto = New System.Windows.Forms.Label
        Me.ListaImpuesto = New System.Windows.Forms.ListBox
        Me.EqtProductoIngresado = New System.Windows.Forms.Label
        Me.ListaProductoIngresado = New System.Windows.Forms.ListBox
        Me.OrejaEComprobanteProducto = New System.Windows.Forms.TabControl
        Me.EqtBruto = New System.Windows.Forms.Label
        Me.TexBruto = New System.Windows.Forms.TextBox
        Me.EqtDescuento = New System.Windows.Forms.Label
        Me.TexDescuento = New System.Windows.Forms.TextBox
        Me.EqtSubTotal = New System.Windows.Forms.Label
        Me.TexSubTotal = New System.Windows.Forms.TextBox
        Me.EqtTotalImpuesto = New System.Windows.Forms.Label
        Me.TexTotalImpuesto = New System.Windows.Forms.TextBox
        Me.EqtTotal = New System.Windows.Forms.Label
        Me.TexTotal = New System.Windows.Forms.TextBox
        Me.Imagen2 = New System.Windows.Forms.PictureBox
        Me.BtnCancelar = New System.Windows.Forms.Button
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument
        Me.OrejaProducto.SuspendLayout()
        Me.OrejaImpuesto.SuspendLayout()
        Me.DisComentario.SuspendLayout()
        Me.OrejaEComprobanteProducto.SuspendLayout()
        Me.SuspendLayout()
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(608, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 208
        Me.Imagen1.TabStop = False
        '
        'BtnSiguienteTerminar
        '
        Me.BtnSiguienteTerminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSiguienteTerminar.Enabled = False
        Me.BtnSiguienteTerminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnSiguienteTerminar.Location = New System.Drawing.Point(568, 56)
        Me.BtnSiguienteTerminar.Name = "BtnSiguienteTerminar"
        Me.BtnSiguienteTerminar.Size = New System.Drawing.Size(112, 32)
        Me.BtnSiguienteTerminar.TabIndex = 15
        Me.BtnSiguienteTerminar.Text = "&Siguiente/Terminar"
        '
        'OrejaProducto
        '
        Me.OrejaProducto.Controls.Add(Me.BtnCB)
        Me.OrejaProducto.Controls.Add(Me.BtnEliminarProducto)
        Me.OrejaProducto.Controls.Add(Me.EqtSubtotalProducto)
        Me.OrejaProducto.Controls.Add(Me.TexSubtotalProducto)
        Me.OrejaProducto.Controls.Add(Me.EqtTotalProducto)
        Me.OrejaProducto.Controls.Add(Me.TexTotalProducto)
        Me.OrejaProducto.Controls.Add(Me.EqtDescuentoTotalProducto)
        Me.OrejaProducto.Controls.Add(Me.TexDescuentoTotalProducto)
        Me.OrejaProducto.Controls.Add(Me.BtnModificarProducto)
        Me.OrejaProducto.Controls.Add(Me.CheckExistencia)
        Me.OrejaProducto.Controls.Add(Me.EqtDeposito)
        Me.OrejaProducto.Controls.Add(Me.CmbDeposito)
        Me.OrejaProducto.Controls.Add(Me.EqtPrecioConImp)
        Me.OrejaProducto.Controls.Add(Me.TexPrecioConImp)
        Me.OrejaProducto.Controls.Add(Me.EqtUnidad)
        Me.OrejaProducto.Controls.Add(Me.TexUnidad)
        Me.OrejaProducto.Controls.Add(Me.BtnNuevoProducto)
        Me.OrejaProducto.Controls.Add(Me.EqtCodigo)
        Me.OrejaProducto.Controls.Add(Me.TexCodigo)
        Me.OrejaProducto.Controls.Add(Me.EqtObservacionProducto)
        Me.OrejaProducto.Controls.Add(Me.TexObservacionProducto)
        Me.OrejaProducto.Controls.Add(Me.EqtDescuentoProducto)
        Me.OrejaProducto.Controls.Add(Me.TexDescuentoProducto)
        Me.OrejaProducto.Controls.Add(Me.EqtPrecioSinImp)
        Me.OrejaProducto.Controls.Add(Me.TexPrecioSinImp)
        Me.OrejaProducto.Controls.Add(Me.EqtCantidad)
        Me.OrejaProducto.Controls.Add(Me.TexCantidad)
        Me.OrejaProducto.Controls.Add(Me.TblProducto)
        Me.OrejaProducto.Controls.Add(Me.EqtHerencia)
        Me.OrejaProducto.Controls.Add(Me.CmbHerencia)
        Me.OrejaProducto.Controls.Add(Me.EqtProducto)
        Me.OrejaProducto.Controls.Add(Me.CmbProducto)
        Me.OrejaProducto.Location = New System.Drawing.Point(4, 22)
        Me.OrejaProducto.Name = "OrejaProducto"
        Me.OrejaProducto.Size = New System.Drawing.Size(536, 382)
        Me.OrejaProducto.TabIndex = 1
        Me.OrejaProducto.Text = "Productos"
        Me.OrejaProducto.Visible = False
        '
        'BtnCB
        '
        Me.BtnCB.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCB.Location = New System.Drawing.Point(240, 54)
        Me.BtnCB.Name = "BtnCB"
        Me.BtnCB.Size = New System.Drawing.Size(24, 24)
        Me.BtnCB.TabIndex = 3
        Me.BtnCB.Text = "&Ir"
        '
        'BtnEliminarProducto
        '
        Me.BtnEliminarProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminarProducto.Enabled = False
        Me.BtnEliminarProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminarProducto.Location = New System.Drawing.Point(416, 312)
        Me.BtnEliminarProducto.Name = "BtnEliminarProducto"
        Me.BtnEliminarProducto.Size = New System.Drawing.Size(104, 24)
        Me.BtnEliminarProducto.TabIndex = 14
        Me.BtnEliminarProducto.Text = "&Eliminar datos"
        '
        'EqtSubtotalProducto
        '
        Me.EqtSubtotalProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtSubtotalProducto.AutoSize = True
        Me.EqtSubtotalProducto.Location = New System.Drawing.Point(200, 280)
        Me.EqtSubtotalProducto.Name = "EqtSubtotalProducto"
        Me.EqtSubtotalProducto.Size = New System.Drawing.Size(108, 16)
        Me.EqtSubtotalProducto.TabIndex = 249
        Me.EqtSubtotalProducto.Text = "Subtotal producto $ :"
        '
        'TexSubtotalProducto
        '
        Me.TexSubtotalProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexSubtotalProducto.Location = New System.Drawing.Point(312, 280)
        Me.TexSubtotalProducto.MaxLength = 11
        Me.TexSubtotalProducto.Name = "TexSubtotalProducto"
        Me.TexSubtotalProducto.ReadOnly = True
        Me.TexSubtotalProducto.Size = New System.Drawing.Size(88, 20)
        Me.TexSubtotalProducto.TabIndex = 248
        Me.TexSubtotalProducto.Text = ""
        Me.TexSubtotalProducto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtTotalProducto
        '
        Me.EqtTotalProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtTotalProducto.AutoSize = True
        Me.EqtTotalProducto.Location = New System.Drawing.Point(200, 344)
        Me.EqtTotalProducto.Name = "EqtTotalProducto"
        Me.EqtTotalProducto.Size = New System.Drawing.Size(92, 16)
        Me.EqtTotalProducto.TabIndex = 247
        Me.EqtTotalProducto.Text = "Total producto $ :"
        '
        'TexTotalProducto
        '
        Me.TexTotalProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexTotalProducto.Location = New System.Drawing.Point(312, 344)
        Me.TexTotalProducto.MaxLength = 11
        Me.TexTotalProducto.Name = "TexTotalProducto"
        Me.TexTotalProducto.ReadOnly = True
        Me.TexTotalProducto.Size = New System.Drawing.Size(88, 20)
        Me.TexTotalProducto.TabIndex = 246
        Me.TexTotalProducto.Text = ""
        Me.TexTotalProducto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtDescuentoTotalProducto
        '
        Me.EqtDescuentoTotalProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtDescuentoTotalProducto.AutoSize = True
        Me.EqtDescuentoTotalProducto.Location = New System.Drawing.Point(200, 312)
        Me.EqtDescuentoTotalProducto.Name = "EqtDescuentoTotalProducto"
        Me.EqtDescuentoTotalProducto.Size = New System.Drawing.Size(103, 16)
        Me.EqtDescuentoTotalProducto.TabIndex = 245
        Me.EqtDescuentoTotalProducto.Text = "Descuento prod. $ :"
        '
        'TexDescuentoTotalProducto
        '
        Me.TexDescuentoTotalProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexDescuentoTotalProducto.Location = New System.Drawing.Point(312, 312)
        Me.TexDescuentoTotalProducto.MaxLength = 11
        Me.TexDescuentoTotalProducto.Name = "TexDescuentoTotalProducto"
        Me.TexDescuentoTotalProducto.ReadOnly = True
        Me.TexDescuentoTotalProducto.Size = New System.Drawing.Size(88, 20)
        Me.TexDescuentoTotalProducto.TabIndex = 244
        Me.TexDescuentoTotalProducto.Text = "0"
        Me.TexDescuentoTotalProducto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BtnModificarProducto
        '
        Me.BtnModificarProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnModificarProducto.Enabled = False
        Me.BtnModificarProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificarProducto.Location = New System.Drawing.Point(416, 280)
        Me.BtnModificarProducto.Name = "BtnModificarProducto"
        Me.BtnModificarProducto.Size = New System.Drawing.Size(104, 24)
        Me.BtnModificarProducto.TabIndex = 13
        Me.BtnModificarProducto.Text = "&Modificar datos"
        '
        'CheckExistencia
        '
        Me.CheckExistencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CheckExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckExistencia.Location = New System.Drawing.Point(416, 344)
        Me.CheckExistencia.Name = "CheckExistencia"
        Me.CheckExistencia.Size = New System.Drawing.Size(104, 16)
        Me.CheckExistencia.TabIndex = 10
        Me.CheckExistencia.Text = "&Llevar existencia"
        '
        'EqtDeposito
        '
        Me.EqtDeposito.AutoSize = True
        Me.EqtDeposito.Location = New System.Drawing.Point(288, 48)
        Me.EqtDeposito.Name = "EqtDeposito"
        Me.EqtDeposito.Size = New System.Drawing.Size(132, 16)
        Me.EqtDeposito.TabIndex = 241
        Me.EqtDeposito.Text = "Movimiento del depósito :"
        '
        'CmbDeposito
        '
        Me.CmbDeposito.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDeposito.Location = New System.Drawing.Point(280, 64)
        Me.CmbDeposito.Name = "CmbDeposito"
        Me.CmbDeposito.Size = New System.Drawing.Size(240, 21)
        Me.CmbDeposito.Sorted = True
        Me.CmbDeposito.TabIndex = 4
        '
        'EqtPrecioConImp
        '
        Me.EqtPrecioConImp.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtPrecioConImp.AutoSize = True
        Me.EqtPrecioConImp.Location = New System.Drawing.Point(16, 248)
        Me.EqtPrecioConImp.Name = "EqtPrecioConImp"
        Me.EqtPrecioConImp.Size = New System.Drawing.Size(98, 16)
        Me.EqtPrecioConImp.TabIndex = 239
        Me.EqtPrecioConImp.Text = "Precio con imp. $ :"
        '
        'TexPrecioConImp
        '
        Me.TexPrecioConImp.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexPrecioConImp.Location = New System.Drawing.Point(120, 248)
        Me.TexPrecioConImp.MaxLength = 11
        Me.TexPrecioConImp.Name = "TexPrecioConImp"
        Me.TexPrecioConImp.ReadOnly = True
        Me.TexPrecioConImp.Size = New System.Drawing.Size(80, 20)
        Me.TexPrecioConImp.TabIndex = 238
        Me.TexPrecioConImp.Text = "0"
        Me.TexPrecioConImp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtUnidad
        '
        Me.EqtUnidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUnidad.AutoSize = True
        Me.EqtUnidad.Location = New System.Drawing.Point(168, 216)
        Me.EqtUnidad.Name = "EqtUnidad"
        Me.EqtUnidad.Size = New System.Drawing.Size(46, 16)
        Me.EqtUnidad.TabIndex = 237
        Me.EqtUnidad.Text = "Unidad :"
        '
        'TexUnidad
        '
        Me.TexUnidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUnidad.Location = New System.Drawing.Point(224, 216)
        Me.TexUnidad.MaxLength = 11
        Me.TexUnidad.Name = "TexUnidad"
        Me.TexUnidad.ReadOnly = True
        Me.TexUnidad.Size = New System.Drawing.Size(88, 20)
        Me.TexUnidad.TabIndex = 6
        Me.TexUnidad.Text = ""
        '
        'BtnNuevoProducto
        '
        Me.BtnNuevoProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.BtnNuevoProducto.Enabled = False
        Me.BtnNuevoProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnNuevoProducto.Location = New System.Drawing.Point(416, 248)
        Me.BtnNuevoProducto.Name = "BtnNuevoProducto"
        Me.BtnNuevoProducto.Size = New System.Drawing.Size(104, 24)
        Me.BtnNuevoProducto.TabIndex = 11
        Me.BtnNuevoProducto.Text = "&Alta de producto"
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 56)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(123, 16)
        Me.EqtCodigo.TabIndex = 229
        Me.EqtCodigo.Text = "Ingresar código barras :"
        '
        'TexCodigo
        '
        Me.TexCodigo.Location = New System.Drawing.Point(144, 56)
        Me.TexCodigo.MaxLength = 50
        Me.TexCodigo.Name = "TexCodigo"
        Me.TexCodigo.Size = New System.Drawing.Size(96, 20)
        Me.TexCodigo.TabIndex = 2
        Me.TexCodigo.Text = ""
        '
        'EqtObservacionProducto
        '
        Me.EqtObservacionProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtObservacionProducto.AutoSize = True
        Me.EqtObservacionProducto.Location = New System.Drawing.Point(32, 280)
        Me.EqtObservacionProducto.Name = "EqtObservacionProducto"
        Me.EqtObservacionProducto.Size = New System.Drawing.Size(151, 16)
        Me.EqtObservacionProducto.TabIndex = 227
        Me.EqtObservacionProducto.Text = "Observaciones del producto :"
        '
        'TexObservacionProducto
        '
        Me.TexObservacionProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexObservacionProducto.Location = New System.Drawing.Point(16, 296)
        Me.TexObservacionProducto.MaxLength = 110
        Me.TexObservacionProducto.Multiline = True
        Me.TexObservacionProducto.Name = "TexObservacionProducto"
        Me.TexObservacionProducto.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TexObservacionProducto.Size = New System.Drawing.Size(176, 72)
        Me.TexObservacionProducto.TabIndex = 9
        Me.TexObservacionProducto.Text = ""
        '
        'EqtDescuentoProducto
        '
        Me.EqtDescuentoProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtDescuentoProducto.AutoSize = True
        Me.EqtDescuentoProducto.Location = New System.Drawing.Point(320, 216)
        Me.EqtDescuentoProducto.Name = "EqtDescuentoProducto"
        Me.EqtDescuentoProducto.Size = New System.Drawing.Size(125, 16)
        Me.EqtDescuentoProducto.TabIndex = 217
        Me.EqtDescuentoProducto.Text = "Descuento producto % :"
        '
        'TexDescuentoProducto
        '
        Me.TexDescuentoProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexDescuentoProducto.Location = New System.Drawing.Point(448, 216)
        Me.TexDescuentoProducto.MaxLength = 11
        Me.TexDescuentoProducto.Name = "TexDescuentoProducto"
        Me.TexDescuentoProducto.Size = New System.Drawing.Size(72, 20)
        Me.TexDescuentoProducto.TabIndex = 7
        Me.TexDescuentoProducto.Text = "0"
        Me.TexDescuentoProducto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtPrecioSinImp
        '
        Me.EqtPrecioSinImp.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtPrecioSinImp.AutoSize = True
        Me.EqtPrecioSinImp.Location = New System.Drawing.Point(208, 248)
        Me.EqtPrecioSinImp.Name = "EqtPrecioSinImp"
        Me.EqtPrecioSinImp.Size = New System.Drawing.Size(94, 16)
        Me.EqtPrecioSinImp.TabIndex = 215
        Me.EqtPrecioSinImp.Text = "Precio sin imp. $ :"
        '
        'TexPrecioSinImp
        '
        Me.TexPrecioSinImp.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexPrecioSinImp.Location = New System.Drawing.Point(312, 248)
        Me.TexPrecioSinImp.MaxLength = 11
        Me.TexPrecioSinImp.Name = "TexPrecioSinImp"
        Me.TexPrecioSinImp.Size = New System.Drawing.Size(88, 20)
        Me.TexPrecioSinImp.TabIndex = 8
        Me.TexPrecioSinImp.Text = "0"
        Me.TexPrecioSinImp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtCantidad
        '
        Me.EqtCantidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtCantidad.AutoSize = True
        Me.EqtCantidad.Location = New System.Drawing.Point(16, 216)
        Me.EqtCantidad.Name = "EqtCantidad"
        Me.EqtCantidad.Size = New System.Drawing.Size(56, 16)
        Me.EqtCantidad.TabIndex = 213
        Me.EqtCantidad.Text = "Cantidad :"
        '
        'TexCantidad
        '
        Me.TexCantidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexCantidad.Location = New System.Drawing.Point(72, 216)
        Me.TexCantidad.MaxLength = 11
        Me.TexCantidad.Name = "TexCantidad"
        Me.TexCantidad.Size = New System.Drawing.Size(88, 20)
        Me.TexCantidad.TabIndex = 5
        Me.TexCantidad.Text = "0"
        Me.TexCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TblProducto
        '
        Me.TblProducto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblProducto.Location = New System.Drawing.Point(16, 88)
        Me.TblProducto.MultiSelect = False
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.Size = New System.Drawing.Size(504, 120)
        Me.TblProducto.TabIndex = 12
        Me.TblProducto.View = System.Windows.Forms.View.Details
        '
        'EqtHerencia
        '
        Me.EqtHerencia.AutoSize = True
        Me.EqtHerencia.Location = New System.Drawing.Point(288, 8)
        Me.EqtHerencia.Name = "EqtHerencia"
        Me.EqtHerencia.Size = New System.Drawing.Size(223, 16)
        Me.EqtHerencia.TabIndex = 210
        Me.EqtHerencia.Text = "Herencia de información de comprobantes :"
        '
        'CmbHerencia
        '
        Me.CmbHerencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbHerencia.ItemHeight = 13
        Me.CmbHerencia.Location = New System.Drawing.Point(280, 24)
        Me.CmbHerencia.Name = "CmbHerencia"
        Me.CmbHerencia.Size = New System.Drawing.Size(240, 21)
        Me.CmbHerencia.Sorted = True
        Me.CmbHerencia.TabIndex = 1
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(16, 8)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(149, 16)
        Me.EqtProducto.TabIndex = 206
        Me.EqtProducto.Text = "Selección producto a incluir :"
        '
        'CmbProducto
        '
        Me.CmbProducto.ItemHeight = 13
        Me.CmbProducto.Location = New System.Drawing.Point(16, 24)
        Me.CmbProducto.Name = "CmbProducto"
        Me.CmbProducto.Size = New System.Drawing.Size(248, 21)
        Me.CmbProducto.Sorted = True
        Me.CmbProducto.TabIndex = 0
        '
        'OrejaImpuesto
        '
        Me.OrejaImpuesto.Controls.Add(Me.DisComentario)
        Me.OrejaImpuesto.Controls.Add(Me.EqtValor)
        Me.OrejaImpuesto.Controls.Add(Me.TexValor)
        Me.OrejaImpuesto.Controls.Add(Me.EqtTipoImpuesto)
        Me.OrejaImpuesto.Controls.Add(Me.TexTipoImpuesto)
        Me.OrejaImpuesto.Controls.Add(Me.EqtImpuesto)
        Me.OrejaImpuesto.Controls.Add(Me.ListaImpuesto)
        Me.OrejaImpuesto.Controls.Add(Me.EqtProductoIngresado)
        Me.OrejaImpuesto.Controls.Add(Me.ListaProductoIngresado)
        Me.OrejaImpuesto.Location = New System.Drawing.Point(4, 22)
        Me.OrejaImpuesto.Name = "OrejaImpuesto"
        Me.OrejaImpuesto.Size = New System.Drawing.Size(536, 382)
        Me.OrejaImpuesto.TabIndex = 2
        Me.OrejaImpuesto.Text = "Impuestos"
        Me.OrejaImpuesto.Visible = False
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(72, 264)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(376, 80)
        Me.DisComentario.TabIndex = 231
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(360, 56)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Los impuestos imputados son aquellos configurados en el comprobante de producto s" & _
        "eleccionado. Los valores de cada impuesto son aquellos configurados en cada prod" & _
        "ucto. En caso de su ausencia, se toma el del comprobante."
        '
        'EqtValor
        '
        Me.EqtValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtValor.AutoSize = True
        Me.EqtValor.Location = New System.Drawing.Point(320, 216)
        Me.EqtValor.Name = "EqtValor"
        Me.EqtValor.Size = New System.Drawing.Size(37, 16)
        Me.EqtValor.TabIndex = 221
        Me.EqtValor.Text = "Valor :"
        '
        'TexValor
        '
        Me.TexValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexValor.Location = New System.Drawing.Point(416, 216)
        Me.TexValor.MaxLength = 11
        Me.TexValor.Name = "TexValor"
        Me.TexValor.ReadOnly = True
        Me.TexValor.Size = New System.Drawing.Size(104, 20)
        Me.TexValor.TabIndex = 220
        Me.TexValor.Text = ""
        '
        'EqtTipoImpuesto
        '
        Me.EqtTipoImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtTipoImpuesto.AutoSize = True
        Me.EqtTipoImpuesto.Location = New System.Drawing.Point(40, 216)
        Me.EqtTipoImpuesto.Name = "EqtTipoImpuesto"
        Me.EqtTipoImpuesto.Size = New System.Drawing.Size(109, 16)
        Me.EqtTipoImpuesto.TabIndex = 219
        Me.EqtTipoImpuesto.Text = "Tipo valor impuesto :"
        '
        'TexTipoImpuesto
        '
        Me.TexTipoImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexTipoImpuesto.Location = New System.Drawing.Point(160, 216)
        Me.TexTipoImpuesto.MaxLength = 11
        Me.TexTipoImpuesto.Name = "TexTipoImpuesto"
        Me.TexTipoImpuesto.ReadOnly = True
        Me.TexTipoImpuesto.Size = New System.Drawing.Size(104, 20)
        Me.TexTipoImpuesto.TabIndex = 218
        Me.TexTipoImpuesto.Text = ""
        '
        'EqtImpuesto
        '
        Me.EqtImpuesto.AutoSize = True
        Me.EqtImpuesto.Location = New System.Drawing.Point(296, 24)
        Me.EqtImpuesto.Name = "EqtImpuesto"
        Me.EqtImpuesto.Size = New System.Drawing.Size(196, 16)
        Me.EqtImpuesto.TabIndex = 3
        Me.EqtImpuesto.Text = "Impuestos del producto :"
        '
        'ListaImpuesto
        '
        Me.ListaImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaImpuesto.HorizontalScrollbar = True
        Me.ListaImpuesto.Location = New System.Drawing.Point(288, 40)
        Me.ListaImpuesto.Name = "ListaImpuesto"
        Me.ListaImpuesto.Size = New System.Drawing.Size(232, 160)
        Me.ListaImpuesto.TabIndex = 2
        '
        'EqtProductoIngresado
        '
        Me.EqtProductoIngresado.AutoSize = True
        Me.EqtProductoIngresado.Location = New System.Drawing.Point(24, 24)
        Me.EqtProductoIngresado.Name = "EqtProductoIngresado"
        Me.EqtProductoIngresado.Size = New System.Drawing.Size(120, 16)
        Me.EqtProductoIngresado.TabIndex = 1
        Me.EqtProductoIngresado.Text = "Productos ingresados :"
        '
        'ListaProductoIngresado
        '
        Me.ListaProductoIngresado.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaProductoIngresado.HorizontalScrollbar = True
        Me.ListaProductoIngresado.Location = New System.Drawing.Point(16, 40)
        Me.ListaProductoIngresado.Name = "ListaProductoIngresado"
        Me.ListaProductoIngresado.Size = New System.Drawing.Size(248, 160)
        Me.ListaProductoIngresado.TabIndex = 0
        '
        'OrejaEComprobanteProducto
        '
        Me.OrejaEComprobanteProducto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaEComprobanteProducto.Controls.Add(Me.OrejaProducto)
        Me.OrejaEComprobanteProducto.Controls.Add(Me.OrejaImpuesto)
        Me.OrejaEComprobanteProducto.ItemSize = New System.Drawing.Size(106, 18)
        Me.OrejaEComprobanteProducto.Location = New System.Drawing.Point(8, 16)
        Me.OrejaEComprobanteProducto.Name = "OrejaEComprobanteProducto"
        Me.OrejaEComprobanteProducto.SelectedIndex = 0
        Me.OrejaEComprobanteProducto.Size = New System.Drawing.Size(544, 408)
        Me.OrejaEComprobanteProducto.TabIndex = 212
        '
        'EqtBruto
        '
        Me.EqtBruto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtBruto.AutoSize = True
        Me.EqtBruto.Location = New System.Drawing.Point(576, 184)
        Me.EqtBruto.Name = "EqtBruto"
        Me.EqtBruto.Size = New System.Drawing.Size(61, 16)
        Me.EqtBruto.TabIndex = 241
        Me.EqtBruto.Text = "Subtotal $ :"
        '
        'TexBruto
        '
        Me.TexBruto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexBruto.Location = New System.Drawing.Point(568, 200)
        Me.TexBruto.MaxLength = 11
        Me.TexBruto.Name = "TexBruto"
        Me.TexBruto.ReadOnly = True
        Me.TexBruto.Size = New System.Drawing.Size(112, 20)
        Me.TexBruto.TabIndex = 240
        Me.TexBruto.Text = "0"
        Me.TexBruto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtDescuento
        '
        Me.EqtDescuento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtDescuento.AutoSize = True
        Me.EqtDescuento.Location = New System.Drawing.Point(576, 224)
        Me.EqtDescuento.Name = "EqtDescuento"
        Me.EqtDescuento.Size = New System.Drawing.Size(74, 16)
        Me.EqtDescuento.TabIndex = 243
        Me.EqtDescuento.Text = "Descuento $ :"
        '
        'TexDescuento
        '
        Me.TexDescuento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDescuento.Location = New System.Drawing.Point(568, 240)
        Me.TexDescuento.MaxLength = 11
        Me.TexDescuento.Name = "TexDescuento"
        Me.TexDescuento.ReadOnly = True
        Me.TexDescuento.Size = New System.Drawing.Size(112, 20)
        Me.TexDescuento.TabIndex = 242
        Me.TexDescuento.Text = "0"
        Me.TexDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtSubTotal
        '
        Me.EqtSubTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtSubTotal.AutoSize = True
        Me.EqtSubTotal.Location = New System.Drawing.Point(576, 264)
        Me.EqtSubTotal.Name = "EqtSubTotal"
        Me.EqtSubTotal.Size = New System.Drawing.Size(72, 16)
        Me.EqtSubTotal.TabIndex = 245
        Me.EqtSubTotal.Text = "Total Neto $ :"
        '
        'TexSubTotal
        '
        Me.TexSubTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexSubTotal.Location = New System.Drawing.Point(568, 280)
        Me.TexSubTotal.MaxLength = 11
        Me.TexSubTotal.Name = "TexSubTotal"
        Me.TexSubTotal.ReadOnly = True
        Me.TexSubTotal.Size = New System.Drawing.Size(112, 20)
        Me.TexSubTotal.TabIndex = 244
        Me.TexSubTotal.Text = "0"
        Me.TexSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtTotalImpuesto
        '
        Me.EqtTotalImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtTotalImpuesto.AutoSize = True
        Me.EqtTotalImpuesto.Location = New System.Drawing.Point(576, 304)
        Me.EqtTotalImpuesto.Name = "EqtTotalImpuesto"
        Me.EqtTotalImpuesto.Size = New System.Drawing.Size(72, 16)
        Me.EqtTotalImpuesto.TabIndex = 247
        Me.EqtTotalImpuesto.Text = "Impuestos $ :"
        '
        'TexTotalImpuesto
        '
        Me.TexTotalImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTotalImpuesto.Location = New System.Drawing.Point(568, 320)
        Me.TexTotalImpuesto.MaxLength = 11
        Me.TexTotalImpuesto.Name = "TexTotalImpuesto"
        Me.TexTotalImpuesto.ReadOnly = True
        Me.TexTotalImpuesto.Size = New System.Drawing.Size(112, 20)
        Me.TexTotalImpuesto.TabIndex = 246
        Me.TexTotalImpuesto.Text = "0"
        Me.TexTotalImpuesto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtTotal
        '
        Me.EqtTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtTotal.AutoSize = True
        Me.EqtTotal.Location = New System.Drawing.Point(576, 344)
        Me.EqtTotal.Name = "EqtTotal"
        Me.EqtTotal.Size = New System.Drawing.Size(56, 16)
        Me.EqtTotal.TabIndex = 249
        Me.EqtTotal.Text = "TOTAL $ :"
        '
        'TexTotal
        '
        Me.TexTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTotal.Location = New System.Drawing.Point(568, 360)
        Me.TexTotal.MaxLength = 11
        Me.TexTotal.Name = "TexTotal"
        Me.TexTotal.ReadOnly = True
        Me.TexTotal.Size = New System.Drawing.Size(112, 20)
        Me.TexTotal.TabIndex = 248
        Me.TexTotal.Text = "0"
        Me.TexTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Imagen2
        '
        Me.Imagen2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen2.Cursor = Cursors.Default
        Me.Imagen2.Location = New System.Drawing.Point(608, 96)
        Me.Imagen2.Name = "Imagen2"
        Me.Imagen2.Size = New System.Drawing.Size(32, 32)
        Me.Imagen2.TabIndex = 251
        Me.Imagen2.TabStop = False
        '
        'BtnCancelar
        '
        Me.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCancelar.Location = New System.Drawing.Point(568, 136)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(112, 24)
        Me.BtnCancelar.TabIndex = 16
        Me.BtnCancelar.Text = "&Cancelar"
        '
        'PrintDocumento
        '
        '
        'ICPProducto
        '
        Me.AcceptButton = Me.BtnNuevoProducto
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(696, 438)
        Me.ControlBox = False
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.Imagen2)
        Me.Controls.Add(Me.EqtTotal)
        Me.Controls.Add(Me.TexTotal)
        Me.Controls.Add(Me.EqtTotalImpuesto)
        Me.Controls.Add(Me.TexTotalImpuesto)
        Me.Controls.Add(Me.EqtSubTotal)
        Me.Controls.Add(Me.TexSubTotal)
        Me.Controls.Add(Me.EqtDescuento)
        Me.Controls.Add(Me.TexDescuento)
        Me.Controls.Add(Me.EqtBruto)
        Me.Controls.Add(Me.TexBruto)
        Me.Controls.Add(Me.OrejaEComprobanteProducto)
        Me.Controls.Add(Me.BtnSiguienteTerminar)
        Me.Controls.Add(Me.Imagen1)
        Me.Name = "ICPProducto"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ingreso/Egreso de productos en comprobante"
        Me.OrejaProducto.ResumeLayout(False)
        Me.OrejaImpuesto.ResumeLayout(False)
        Me.DisComentario.ResumeLayout(False)
        Me.OrejaEComprobanteProducto.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim InformacionImpresion As String

    Private Sub BtnSiguienteTerminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSiguienteTerminar.Click
        ' ATENCION: NO COINCIDEN LOS NOMBRES DE TOTALES EN PANTALLA Y NOMBRES VARIABLES INTERNAS
        ' ES PORQUE HAY UNA NOMENCLATURA DE FACTURA USADA EN MERCADO Y YO USE OTROS NOMBRES DE VARIABLES
        ' EN PANTALLA "SUBTOTAL": EN VARIABLE "BRUTO"
        ' EN PANTALLA "TOTAL NETO": EN VARIABLE "SUBTOTAL"
        Dim Continuar As Boolean = True
        Dim FrmICPCtaCompra As New ICPCtaCompra
        Dim FrmICPComprobanteProducto As New ICPComprobanteProducto
        Try
            ' Evaluar los datos requeridos
            If CmbProducto.Text <> "" Or CmbHerencia.Text <> "" Then
                ' Inicializar error y mouse
                Cursor = Cursors.WaitCursor
                ' ATENCION: DIFERENCIAR ENTRE VALORIZABLE Y NO VALORIZABLE: HECHO
                If Not TexPrecioSinImp.ReadOnly Then
                    ' Es valorizable
                    ' Hacer todo el proceso de registración
                    ' Abrir tabla
                    SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    'If CBool(Err.Number) Then
                    '' La base de datos no pudo ser abierta. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos ver si tiene o no compras
                    'MessageBox.Show(CmtRegistroNoExiste & Err.Description, _
                    '                               CmtTituloMensaje, _
                    '                               MessageBoxButtons.OK, MessageBoxIcon.Error)
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                    'SubCancelarComprobanteProducto()
                    'Else
                    ' Registrar totales en comprobante en creación
                    SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
                    Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                    '' Saber si hubo error
                    'If CBool(Err.Number) Then
                    '' La base de datos no pudo ser abierta. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar los totales
                    'MessageBox.Show(CmtRegistroNoExiste & Err.Description, _
                    '                                  CmtTituloMensaje, _
                    '                                  MessageBoxButtons.OK, MessageBoxIcon.Error)
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                    'On Error GoTo 0
                    'SubCancelarComprobanteProducto()
                    'On Error Resume Next
                    'Else
                    ' Registrar totales
                    FTblRgt4("Bruto") = TexBruto.Text
                    FTblRgt4("DescuentoValorGlobal") = TexDescuento.Text
                    FTblRgt4("Subtotal") = TexSubTotal.Text
                    FTblRgt4("Impuestos") = TexTotalImpuesto.Text
                    FTblRgt4("Total") = TexTotal.Text
                    If Not CBool(FTbl("ConImputarProducto").ToString) Then FTblRgt4("TotalAPagar") = TexTotal.Text
                    ' datos a base
                    BDTblRgt4.Update(TTblRgt4)
                    TTblRgt4.AcceptChanges()
                    '' Saber si hubo error
                    'If CBool(Err.Number) Then
                    '' El registro no fue creado. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar los totales
                    'MessageBox.Show(CmtFalloCreado & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                    'On Error GoTo 0
                    'SubCancelarComprobanteProducto()
                    'On Error Resume Next
                    'Else
                    ' No hubo error. Seguimos con el proceso de registración
                    ' Registrar en cuenta corriente en caso de no haber imputación de comprobantes
                    If Not CBool(FTblRgt4("ConImputarProducto").ToString) And _
                       FTblRgt4("CuentaCorriente").ToString <> "Contado" And _
                       FTblRgt4("DeduccionCtaCte").ToString <> "No cuenta" Then
                        GlbConImputarComprobanteProducto = CBool(FTblRgt4("ConImputarProducto").ToString)
                        SubRegistrarCPCtaCteSinCP(FTbl, Val(FnFormulaNumeroComaPorPunto(TexTotal.Text)), Continuar)
                    End If
                    'Err.Clear()
                    If Continuar Then
                        ' Continuar con el comprobante ya que no hay error
                        ' Inicializar
                        GlbCancelar = False
                        '' Desactivamos error, ya que se manejan en sus respectivas ventanas y precedimientos
                        'On Error GoTo 0
                        ' ATENCION: IMPUTAR COMPROBANTE DE PRODUCTO ANTERIORES SEGUN CONFIGURACION: HECHO
                        ' Imputar comprobantes en caso necesario
                        If CBool(FTbl("ConImputarProducto").ToString) And _
                           FTblRgt4("CuentaCorriente").ToString <> "Contado" And _
                           FTblRgt4("DeduccionCtaCte").ToString <> "No cuenta" Then
                            GlbConImputarComprobanteProducto = CBool(FTblRgt4("ConImputarProducto").ToString)
                            ' valores a pantalla siguiente
                            ' ATENCION: LOS VALORES GENERALES ESTAN PASADOS POR VENTANA ECOMPROBANTEPRODUCTO
                            ' a ventana cuentas de compras
                            FrmICPComprobanteProducto.ShowDialog()
                        End If
                        If GlbCancelar Then
                            ' Hubo error en la ventana llamada FrmICPComprobanteProducto
                            ' ATENCION: EL MENSAJE SE MUESTRA FrmICPComprobanteProducto 
                            'MessageBox.Show(CmtFalloCreado & Err.Description, _
                            '                    CmtTituloMensaje, _
                            '                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                            ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                            SubCancelarComprobanteProducto()
                        Else
                            ' Imputar en cuentas de compras en caso necesario
                            If CBool(FTbl("ConCtaCompra").ToString) Then
                                ' valores a pantalla siguiente
                                ' ATENCION: EL IMPORTE ES SIN IMPUESTOS
                                GlbTotalComprobanteProducto = Val(FnFormulaNumeroComaPorPunto(TexSubTotal.Text))
                                GlbDeduccionCtaCte = FTblRgt4("DeduccionCtaCte").ToString
                                ' a ventana cuentas de compras
                                FrmICPCtaCompra.ShowDialog()
                            End If
                            ' Si hay error en FrmICCtaCompra no importa ya que se puede generar el CP sin imputar Cta Compra
                            ' Manejar existencia de los productos imputados en caso de estár configurado
                            ' Recorrer cada uno de los productos seleccionados en el comprobante
                            SubExistencia(FTbl, Continuar)
                            ' Saber si hubo error en existencia
                            If Continuar Then
                                ' No hubo errores resto de procesos se cambia numeración como último cambio y luego se imprime
                                ' Ver numeración e imprimir comprobante en caso necesario si no hubo error
                                ' En caso de tener numeración automática cambiar por un número mas
                                SubNumeracion(FTbl, Continuar)
                                ' Imprimir según configuración en caso de no haber error en numeración
                                If Continuar Then
                                    ' No hubo error se imprime
                                    SubControlImpresion(FTbl)
                                End If
                            Else
                                ' No salio el movimiento de almacén
                                ' Anular el comprobante
                                ' Los carteles ya salieron
                                SubCancelarComprobanteProducto()
                            End If
                        End If
                    Else
                        ' Hubo error en el sub SubRegistrarCPCtaCteSinCP
                        ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                        ' ATENCION: EL MENSAJE DE ERROR SE MUESTRA EN SubRegistrarCPCtaCteSinCP
                        'On Error GoTo 0
                        SubCancelarComprobanteProducto()
                    End If
                    ' Finalizar comprobante
                    Close()
                End If
                'End If
                'End If
                'End If
            Else
                ' No es valorizable
                ' Solo hacer los movimiento que corresponden para no valorizable
                ' Los movimientos son: Existencia, Numeración, Impresión
                ' ATENCION: Estos movimientos se hacen tanto valorizable como no, podria ser un SUB: HECHO
                ' Abrir tabla
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "'")
                ' Si no hubo error se sigue
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' Movimiento de existenicas
                If Continuar Then
                    SubExistencia(FTbl, Continuar)
                    ' Numeración
                    If Continuar Then
                        SubNumeracion(FTbl, Continuar)
                        ' Imprimir según configuración en caso de no haber error en numeración
                        If Continuar Then
                            ' No hubo error se imprime
                            SubControlImpresion(FTbl)
                        End If
                    End If
                Else
                    ' No salio el movimiento de almacén
                    ' Anular el comprobante
                    ' Los carteles ya salieron
                    SubCancelarComprobanteProducto()
                End If
                ' Finalizar comprobante
                Close()
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubCancelarComprobanteProducto()
        End Try
    End Sub

    Private Sub SubExistencia(ByVal FTbl As DataRow, ByRef Continuar As Boolean)
        Dim Ciclo As Int32
        Dim CicloFamilia As Int32
        Try
            ' Manejar existencia de los productos imputados en caso de estár configurado
            ' Recorrer cada uno de los productos seleccionados en el comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                ' Saber si se lleva existencia
                If CBool(FTblRgt("LlevarExistencia").ToString) Then
                    ' Registrar y generar el movimiento ya que está configurado
                    SubMovimientoExistencia(FTbl, FTblRgt, Continuar, Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString)))
                    ' ATENCION: VER TEMA FAMILIA DE PRODUCTOS
                    SubAbrirTblBD2("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & FTblRgt("NombreProducto").ToString & "'")
                    ' De los productos encontrados descontar según coeficiente del depósito por defecto
                    For CicloFamilia = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(CicloFamilia)
                        ' Determinar el depósito en donde descontar y si el producto lleva existencia
                        SubAbrirTblBD4("SELECT * FROM VProducto WHERE NombreProducto = '" & FTbl2("NombreProductoHijo").ToString & "'")
                        Dim FTbl4 As DataRow = TTbl4.Rows(0)
                        If CBool(FTbl4("LlevarExistencia").ToString) Then
                            ' Registrar y generar el movimiento ya que está configurado
                            SubMovimientoExistencia(FTbl, FTbl4, Continuar, Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl2("Coeficiente").ToString)))
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubNumeracion(ByVal FTbl As DataRow, ByRef Continuar As Boolean)
        Dim NumeracionAntigua As Long
        ' No hubo errores resto de procesos se cambia numeración como último cambio y luego se imprime
        ' Ver numeración e imprimir comprobante en caso necesario si no hubo error
        ' En caso de tener numeración automática cambiar por un número mas
        ' tabla numeración
        Try
            SubAbrirTblBD3("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & GlbNombreComprobanteProducto & "'")
            '' Si no hubo error se sigue
            'Dim FTbl3 As DataRow = TTbl3.Rows(0)
            '' Si no hubo error se sigue
            If TTbl3.Rows.Count <> 0 Then
                Dim FTbl3 As DataRow = TTbl3.Rows(0)
                'If Not CBool(Err.Number) Then
                ' La numeración automática del comprobante existe
                ' ATENCION: TOMA NUMERACION DE TABLA Y NO TEXTBOX
                NumeracionAntigua = CLng(FTbl3("NumeroComprobante").ToString)
                FTbl3("NumeroComprobante") = NumeracionAntigua + 1
                ' datos a base
                BDTbl3.Update(TTbl3)
                TTbl3.AcceptChanges()
                '' Saber si hubo error
                'If CBool(Err.Number) Then
                '' La numeración no fue modficada. Estamos en problemas
                '' Está registrado el comprobante pero no podemos registrar la numeración
                'MessageBox.Show(CmtFalloCreado & Err.Description, _
                '                CmtTituloMensaje, _
                '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                'SubCancelarComprobanteProducto()
                '' ATENCION: FALTA DESHACER EXISTENCIA: HECHO
                'SubCancelarExistencia(FTbl)
                'Continuar = False
                'End If
            Else
                '' Inicilaziar error
                'Err.Clear()
                ' Saber si es añadido de algun comprobante
                ' tabla numeración añadido
                SubAbrirTblBD4("SELECT * FROM VNumeracionAnadidoCP WHERE ComprobanteAnadido = '" & GlbNombreComprobanteProducto & "'")
                Dim FTbl4 As DataRow = TTbl4.Rows(0)
                '' Si no hubo error se sigue
                'If Not CBool(Err.Number) Then
                ' Es añadido saber de cúal
                ' tabla numeración
                SubAbrirTblBD5("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & FTbl4("ComprobantePrincipal").ToString & "'")
                ' Si no hubo error se sigue
                Dim FTbl5 As DataRow = TTbl5.Rows(0)
                '' Si no hubo error se sigue
                'If Not CBool(Err.Number) Then
                ' La numeración automática del comprobante existe
                ' ATENCION: TOMA NUMERACION DE TABLA Y NO TEXTBOX
                NumeracionAntigua = CLng(FTbl5("NumeroComprobante").ToString)
                FTbl5("NumeroComprobante") = NumeracionAntigua + 1
                ' datos a base
                BDTbl5.Update(TTbl5)
                TTbl5.AcceptChanges()
                '' Saber si hubo error
                'If CBool(Err.Number) Then
                '' La numeración no fue modficada. Estamos en problemas
                '' Está registrado el comprobante pero no podemos registrar la numeración
                'MessageBox.Show(CmtFalloCreado & Err.Description, _
                '                CmtTituloMensaje, _
                '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                ''On Error GoTo 0
                'SubCancelarComprobanteProducto()
                '' ATENCION: FALTA DESHACER EXISTENCIA: HECHO
                'SubCancelarExistencia(FTbl)
                ''On Error Resume Next
                'Continuar = False
                'End If
                'Else
                '' Hubo error en los datos de cuentas corrientes. Estamos en problemas
                '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
                'MessageBox.Show(CmtFalloCreado & Err.Description, _
                '                CmtTituloMensaje, _
                '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                ''On Error GoTo 0
                'SubCancelarComprobanteProducto()
                '' ATENCION: FALTA DESHACER EXISTENCIA: HECHO
                'SubCancelarExistencia(FTbl)
                ''On Error Resume Next
                'Continuar = False
                'End If
                'Else
                '' Inicializar error
                'Err.Clear()
                'End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubCancelarComprobanteProducto()
            SubCancelarExistencia(FTbl)
            Continuar = False
        End Try
    End Sub

    Private Sub SubControlImpresion(ByVal FTbl As DataRow)
        ' No hubo error se imprime
        If FTbl("ConfiguracionImpresion").ToString = "Imprime" Then
            ' Configurar impresión
            'On Error GoTo 0
            SubConfigurarImpresionCP(InformacionImpresion)
            ' Imprimir en caso de no haber error
            If Not GlbCancelar Then
                SubImprimirComprobante()
            Else
                ' Hubo error en la ventana llamada FrmICPComprobanteProducto
                MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                SubCancelarComprobanteProducto()
            End If
        ElseIf FTbl("ConfiguracionImpresion").ToString = "Pregunta" Then
            ' Preguntar
            If MessageBox.Show(CmtImprimirComprobante, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                ' Configurar impresión
                SubConfigurarImpresionCP(InformacionImpresion)
                ' Imprimir en caso de no haber error
                If Not GlbCancelar Then
                    SubImprimirComprobante()
                Else
                    ' Hubo error en la ventana llamada FrmICPComprobanteProducto
                    MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                    ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                    SubCancelarComprobanteProducto()
                End If
            End If
        End If
        ' En tal caso de No imprime no se imprime el comprobante
    End Sub

    Private Sub SubImprimirComprobante()
        Try
            ' Abrir comprobante
            SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            ' Generar registro
            Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
            ' impresora configurada
            PrintDocumento.PrinterSettings.PrinterName = FTblRgt4("TipoImpresora").ToString
            ' Saber si hay o no previsualización
            If CBool(FTblRgt4("ConPrevisualizar").ToString) Then
                ' Con previsualización
                Dim ppd As New PrintPreviewDialog
                With ppd
                    .Document = PrintDocumento
                    .Text = CmtTituloMensaje
                    .Icon = New System.Drawing.Icon(Application.StartupPath & "\MundoTec.ico")
                    .ShowDialog()
                End With
            Else
                ' Sin previsualización
                Dim pd As New PrintDialog
                With pd
                    .Document = PrintDocumento
                    .AllowSomePages = True
                    If .ShowDialog = DialogResult.OK Then PrintDocumento.Print()
                End With
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCancelarExistencia(ByVal FTbl As DataRow)
        Dim Ciclo As Int32
        Dim CicloFamilia As Int32
        Dim Continuar As Boolean = True
        Try
            ' Manejar existencia de los productos imputados en caso de estár configurado
            ' Recorrer cada uno de los productos seleccionados en el comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                ' Saber si se lleva existencia
                If CBool(FTblRgt("LlevarExistencia").ToString) Then
                    ' Registrar y generar el movimiento inverso ya que está configurado
                    SubMovimientoExistencia(FTbl, FTblRgt, Continuar, -Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString)))
                    ' ATENCION: VER TEMA FAMILIA DE PRODUCTOS
                    SubAbrirTblBD2("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & FTblRgt("NombreProducto").ToString & "'")
                    ' De los productos encontrados descontar según coeficiente del depósito por defecto
                    For CicloFamilia = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(CicloFamilia)
                        ' Determinar el depósito en donde descontar y si el producto lleva existencia
                        SubAbrirTblBD4("SELECT * FROM VProducto WHERE NombreProducto = '" & FTbl2("NombreProductoHijo").ToString & "'")
                        Dim FTbl4 As DataRow = TTbl3.Rows(0)
                        If CBool(FTbl4("LlevarExistencia").ToString) Then
                            ' Registrar y generar el movimiento inverso ya que está configurado
                            SubMovimientoExistencia(FTbl, FTbl4, Continuar, -Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl2("Coeficiente").ToString)))
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCancelarComprobanteProducto()
        ' ATENCION: QUEDA PENDIENTE EXISTENCIAS QUE COMO LO QUE HAY QUE HACER ES RESTAR VALOR Y SABER FAMILIA DE PRODUCTOS NO SE HARIA
        ' RESPUESTA: ACA NO SE DESHACE EXISTENCIA, ES LO ANTEULTIMO QUE SE HACE ANTES DE NUMERACION, EN CASO DE SALIR MAL NUMERACION, LA EXISTECIA SE DESHACE AHI
        ' Borrar los impuestos de productos del comprobante
        Try
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
            ' Borrar los productos del comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
            ' Borrar las cuentas de compras de productos del comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoCuentaCompra WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
            ' Borrar impuestos del comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoImpuestos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
            ' Saber si el movimiento es con cliente, o proveedor
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            If FTblRgt("ConfiguracionDeduccion").ToString = "Cliente" Then
                ' Con clientes
                ' base registro para cuenta corriente
                SubAbrirTblBDRgt3("SELECT * FROM VCtaCteCliente WHERE NombreComprobanteDineroProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobanteDineroProducto = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobanteDineroProducto = " & GlbNumeroComprobanteProducto & " AND NombreClienteDineroProducto = '" & GlbClienteProveedor & "'")
            ElseIf FTblRgt("ConfiguracionDeduccion").ToString = "Proveedor" Then
                ' Con proveedores
                ' base registro para cuenta corriente
                SubAbrirTblBDRgt3("SELECT * FROM VCtaCteProveedor WHERE NombreComprobanteDineroProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobanteDineroProducto = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobanteDineroProducto = " & GlbNumeroComprobanteProducto & " AND NombreProveedorDineroProducto = '" & GlbClienteProveedor & "'")
            End If
            SubEliminarRegistrosTbl(TTblRgt3, BDTblRgt3)
            ' Borrar el comprobante
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubMovimientoExistencia(ByVal FTblTipoCP As DataRow, ByVal FTblRgtProducto As DataRow, ByRef Continuar As Boolean, ByVal CantidadExistencia As Double)
        ' Registrar y generar el movimiento ya que está configurado
        Try
            SubAbrirTblBDRgt3("SELECT * FROM VExistencias WHERE NombreProducto = '" & FTblRgtProducto("NombreProducto").ToString & "' AND NombreDeposito = '" & FTblRgtProducto("Deposito").ToString & "'")
            ' Saber si el registro existe
            If TTblRgt3.Rows.Count = 0 Then
                'If CBool(Err.Number) Then
                ' Hubo error
                ' No existe el registro
                'Err.Clear()
                ' Sabiendo si se resta o suma de existencia se hacer movimiento
                Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
                FNTblRgt3("NombreProducto") = FTblRgtProducto("NombreProducto").ToString
                FNTblRgt3("NombreDeposito") = FTblRgtProducto("Deposito").ToString
                ' Saber si se trabaja con unidad de compra o venta
                If Not CBool(FTblTipoCP("MedidaVenta").ToString) Then
                    ' Es con unidad de compra, aplicar coeficiente
                    If FTblTipoCP("ConfiguracionExistencia").ToString = "Suma" Then
                        FNTblRgt3("Existencia") = CantidadExistencia * Val(FnFormulaNumeroComaPorPunto(FTblRgtProducto("CoeficienteCompra").ToString))
                    ElseIf FTblTipoCP("ConfiguracionExistencia").ToString = "Resta" Then
                        FNTblRgt3("Existencia") = CantidadExistencia * -1 * Val(FnFormulaNumeroComaPorPunto(FTblRgtProducto("CoeficienteCompra").ToString))
                    End If
                Else
                    ' Es con unidad de venta
                    If FTblTipoCP("ConfiguracionExistencia").ToString = "Suma" Then
                        FNTblRgt3("Existencia") = CantidadExistencia
                    ElseIf FTblTipoCP("ConfiguracionExistencia").ToString = "Resta" Then
                        FNTblRgt3("Existencia") = CantidadExistencia * -1
                    End If
                End If
                FNTblRgt3("Usuario") = UsuarioActual
                ' nueva fila a la tabla
                TTblRgt3.Rows.Add(FNTblRgt3)
                ' datos en la base
                BDTblRgt3.Update(TTblRgt3)
                TTblRgt3.AcceptChanges()
                'End If
            Else
                Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
                ' Existe el registro
                ' Saber si se trabaja con unidad de compra o venta
                If Not CBool(FTblTipoCP("MedidaVenta").ToString) Then
                    ' Es con unidad de compra, aplicar coeficiente
                    ' Sabiendo si se resta o suma de existencia se hacer movimiento
                    If FTblTipoCP("ConfiguracionExistencia").ToString = "Suma" Then
                        FTblRgt3("Existencia") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Existencia").ToString)) + CantidadExistencia * Val(FnFormulaNumeroComaPorPunto(FTblRgtProducto("CoeficienteCompra").ToString))
                    ElseIf FTblTipoCP("ConfiguracionExistencia").ToString = "Resta" Then
                        FTblRgt3("Existencia") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Existencia").ToString)) - CantidadExistencia * Val(FnFormulaNumeroComaPorPunto(FTblRgtProducto("CoeficienteCompra").ToString))
                    End If
                Else
                    ' Es con Unidad de venta
                    ' Sabiendo si se resta o suma de existencia se hacer movimiento
                    If FTblTipoCP("ConfiguracionExistencia").ToString = "Suma" Then
                        FTblRgt3("Existencia") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Existencia").ToString)) + CantidadExistencia
                    ElseIf FTblTipoCP("ConfiguracionExistencia").ToString = "Resta" Then
                        FTblRgt3("Existencia") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Existencia").ToString)) - CantidadExistencia
                    End If
                End If
                ' datos a base
                BDTblRgt3.Update(TTblRgt3)
                TTblRgt3.AcceptChanges()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Continuar = False
        End Try
    End Sub

    Private Sub CmbHerencia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbHerencia.SelectedIndexChanged
        Dim Ciclo As Int32
        Dim Fila As Int32
        Dim TotalProducto As Double
        Dim TotalImpuestoProductoHeredado As String
        Dim FrmICPHerencia As New ICPHerencia
        ' Si no hay selección no seguir
        If CmbHerencia.Text <> "" Then
            ' Llamar ventana herencia y presentar los tipo de comprobantes selecionados
            GlbNombreComprobanteProductoHerencia = CmbHerencia.Text
            FrmICPHerencia.ShowDialog()
            ' ATENCION: SABER QUE PRODUCTOS FUERON TRASLADADOS
            ' De acuerdo a lo ingresado en la tabla de productos trasladados pasar los datos a pantalla
            With TblProducto
                For Ciclo = 0 To FrmICPHerencia.TblProductoTrasladado.Items.Count - 1
                    Fila = .Items.Count - 1
                    .Items.Add(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(0).Text, Fila)
                    .Items(Fila + 1).SubItems.Add(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(1).Text)
                    .Items(Fila + 1).SubItems.Add(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(2).Text)
                    .Items(Fila + 1).SubItems.Add(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(3).Text)
                    .Items(Fila + 1).SubItems.Add(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(4).Text)
                    .Items(Fila + 1).SubItems.Add(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(5).Text)
                    ' Agregar valores del producto en totales generales
                    ' ATENCION: AQUI SOLO SE AGREGAN LOS IMPUESTOS PORCENTUALES
                    '  LOS IMPUESTOS ABSOLUTOS SE AGREGAN EN EL MOMENTO DE SELECCIONAR EL COMPROBANTE
                    TotalProducto = Val(FnFormulaNumeroComaPorPunto(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(6).Text))
                    TexBruto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) + TotalProducto, 2)
                    TexDescuento.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) * (GlbDescuentoGlobalProducto / 100), 2)
                    TexSubTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) - Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text)), 2)
                    ' ATENCION: EN ESTE DESCUENTO VAN LOS GLOBALES Y NO LOCALES DEL PRODUCTO
                    ' Calcular los impuestos antiguos y nuevos del producto
                    TotalImpuestoProductoHeredado = FormatNumber((Val(FnFormulaNumeroComaPorPunto(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(1).Text)) * Val(FnFormulaNumeroComaPorPunto(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(4).Text)) _
                                            * (1 - Val(FnFormulaNumeroComaPorPunto(FrmICPHerencia.TblProductoTrasladado.Items(Ciclo).SubItems(5).Text)) / 100) _
                                            - TotalProducto) * (1 - GlbDescuentoGlobalProducto / 100), 2)
                    TexTotalImpuesto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)) + Val(FnFormulaNumeroComaPorPunto(TotalImpuestoProductoHeredado)), 2)
                    ' Total del comprobante
                    TexTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexSubTotal.Text)) + Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)), 2)
                Next
            End With
        End If
    End Sub

    Private Sub ICPProducto_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Ciclo As Int32
        Try
            ' Icons
            SubIcon(Imagen1, "023cdr")
            SubIconSalir(Imagen2)
            ' Inicializar
            With TblProducto
                .FullRowSelect = True
                With .Columns
                    .Add("Nombre producto", 160, HorizontalAlignment.Left)
                    .Add("Cantidad", 60, HorizontalAlignment.Right)
                    .Add("Unidad", 70, HorizontalAlignment.Left)
                    .Add("Precio sin imp.", 60, HorizontalAlignment.Right)
                    .Add("Precio con imp. %", 80, HorizontalAlignment.Right)
                    .Add("Descuento prod.", 80, HorizontalAlignment.Right)
                    .Add("Total sin imp.", 80, HorizontalAlignment.Right)
                End With
            End With
            ' ATENCION: DEBERIA REGISTRAR TODA LA TRANSACCION DE UN SAQUE SIN TARDAR MUCHO TIEMPO, PARA EVITAR TRANSACCIONES INCONCLUSAS Y PODER CANCELAR
            ' SOLUCION: SI NO SE TERMINA LA TRANSACCION SE ANULA EL PROCESO
            ' ATENCION: Cargar los impuestos absolutos en caso de que existan : HECHO
            'On Error Resume Next
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = False")
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                TexDescuento.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text)) + Val(FnFormulaNumeroComaPorPunto(FTbl("Valor").ToString)), 2)
            Next
            '' Reinicializar errores
            ' ATENCION: DIFERENCIAR ENTRE VALORIZABLE Y NO: HECHO
            ' DESACTIVAR LOS CONTROLES DE PRECIO EN CASO DE NO SER VALORIZABLE
            SubAbrirTblBD4("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "'")
            Dim FTbl4 As DataRow = TTbl4.Rows(0)
            ' En caso de no ser valorizable desactivar los controles de precio
            ' Tampoco es posible heredar ya que habría problemas con pasar o no precios
            If Not CBool(FTbl4("Valorizable").ToString) Then
                TexDescuentoProducto.ReadOnly = True
                TexPrecioSinImp.ReadOnly = True
                CmbHerencia.Enabled = False
            End If
            SubAbrirTblBD6("SELECT * FROM VProducto")
            ' combinada producto
            CmbProducto.Items.Clear()
            For Ciclo = 0 To TTbl6.Rows.Count - 1
                Dim FTbl6 As DataRow = TTbl6.Rows(Ciclo)
                CmbProducto.Items.Add(FTbl6("NombreProducto").ToString)
            Next
            SubAbrirTblBD2("SELECT * FROM VDeposito")
            ' combinada depósito
            CmbDeposito.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                If Not FTbl2("NombreDeposito").ToString = SinDeposito Then CmbDeposito.Items.Add(FTbl2("NombreDeposito").ToString)
            Next
            ' herencia en caso de estar activado
            If CmbHerencia.Enabled Then
                Err.Clear()
                SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProducto")
                ' combinada comprobante de producto
                CmbHerencia.Items.Clear()
                For Ciclo = 0 To TTbl3.Rows.Count - 1
                    Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                    CmbHerencia.Items.Add(FTbl3("NombreComprobanteProducto").ToString)
                Next
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProducto.SelectedIndexChanged
        Try
            If CmbProducto.Text <> "" Then
                ' el producto seleccionado, con la respectiva lista de precios seleccionada
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto = '" & CmbProducto.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' El producto fue abierto con éxito
                ' Saber el precio, según selección en comprobante en caso de ser valorizable
                If Not TexPrecioSinImp.ReadOnly Then
                    ' Difernciar entre precio por cliente o lista
                    If GlbListaPrecio = "Lista de precios por cliente" Then
                        ' Es por cliente
                        ' Abrir tabla
                        SubAbrirTblBD2("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & GlbClienteProveedor & "' AND NombreProducto = '" & CmbProducto.Text & "'")
                        ' ATENCION: 25/05/2008 PARECE ESTAR DE MAS: 26/05/2008 ERROR ESTO DEBE ESTAR
                        '           ESTA TABLA SE USA EN SubCalculoPrecioConImp DENTRO SubDatosProductoPantalla
                        SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
                        Dim FTbl2 As DataRow = TTbl2.Rows(0)
                        If CBool(Err.Number) Then
                            MessageBox.Show(CmtPrecioClienteNoExiste & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            ' Tenemos precio y producto definido e impuestos
                            ' cajas de texto del producto en pantalla
                            SubDatosProductoPantalla(FTbl, FTbl2)
                        End If
                    Else
                        ' Es por lista
                        ' Abrir tabla
                        SubAbrirTblBD2("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & GlbListaPrecio & "' AND NombreProducto = '" & CmbProducto.Text & "'")
                        ' ATENCION: 26/05/2008 ESTA SENTENCIA LA COLOQUE DESPUES, TODO INDICA QUE FALTABA
                        '           ESTA TABLA SE USA EN SubCalculoPrecioConImp DENTRO SubDatosProductoPantalla
                        SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
                        Dim FTbl2 As DataRow = TTbl2.Rows(0)
                        If CBool(Err.Number) Then
                            MessageBox.Show(CmtPrecioListaNoExiste & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            ' Tenemos precio y producto definido
                            ' caja de texto del producto en pantalla
                            SubDatosProductoPantalla(FTbl, FTbl2)
                        End If
                    End If
                Else
                    ' Indicar depósito
                    CmbDeposito.Text = FTbl("Deposito").ToString
                    If CBool(FTbl("LlevarExistencia").ToString) Then
                        CheckExistencia.Checked = True
                    Else
                        CheckExistencia.Checked = False
                    End If
                    ' Indicar unidad de medida y código de barras
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
                    Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                    TexCodigo.Text = FTbl("CodigoBarras").ToString
                    If CBool(FTblRgt("MedidaVenta").ToString) Then
                        TexUnidad.Text = FTbl("MedidaVenta").ToString
                    Else
                        TexUnidad.Text = FTbl("MedidaCompra").ToString
                    End If
                    GlbCoeficienteCompra = CSng(FTbl("CoeficienteCompra").ToString)
                    ' Activar botón registrar
                    BtnNuevoProducto.Enabled = True
                    TexCantidad.Text = "0"
                    TexCantidad.Focus()
                End If
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubDatosProductoPantalla(ByVal FTbl As DataRow, ByVal FTbl2 As DataRow)
        Try
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            TexCodigo.Text = FTbl("CodigoBarras").ToString
            If CBool(FTblRgt("MedidaVenta").ToString) Then
                TexUnidad.Text = FTbl("MedidaVenta").ToString
            Else
                TexUnidad.Text = FTbl("MedidaCompra").ToString
            End If
            GlbCoeficienteCompra = CSng(FTbl("CoeficienteCompra").ToString)
            ' ATENCION: FALTA EN TAL CASO MULTIPLICAR POR COEFICIENTE DE LISTA DE PRECIOS
            If GlbListaPrecio = "Lista de precios por cliente" Then
                TexPrecioSinImp.Text = FormatNumber(FTbl2("Precio").ToString, CantidadDecimalPrecio)
            Else
                ' Es por lista de precios
                ' Abrir lista y multiplicar precio, por coefiente
                SubAbrirTblBD4("SELECT * FROM VListaPrecio WHERE NombreListaPrecio = '" & GlbListaPrecio & "'")
                Dim FTbl4 As DataRow = TTbl4.Rows(0)
                If Val(FnFormulaNumeroComaPorPunto(FTbl4("Coeficiente").ToString)) <> 0 Then
                    TexPrecioSinImp.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(FTbl2("Precio").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl4("Coeficiente").ToString)), CantidadDecimalPrecio)
                Else
                    TexPrecioSinImp.Text = FormatNumber(FTbl2("Precio").ToString, CantidadDecimalPrecio)
                End If
            End If
            CmbDeposito.Text = FTbl("Deposito").ToString
            If CBool(FTbl("LlevarExistencia").ToString) Then
                CheckExistencia.Checked = True
            Else
                CheckExistencia.Checked = False
            End If
            ' ATENCION: FALTARIA EL TEMA DEL PRECIO CON IMPUESTO: HECHO
            ' Recorremos cada uno de los impuestos del comprobante
            SubCalculoPrecioConImp()
            ' Activar botón registrar
            BtnNuevoProducto.Enabled = True
            TexCantidad.Text = "0"
            TexCantidad.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCalculoPrecioConImp()
        ' ATENCION: ESTE SUB ESTA REPETIDO EN ICPHerencia
        Dim Ciclo As Int32
        Dim PrecioConImpuesto As Double
        Try
            ' ATENCION: FALTARIA EL TEMA DEL PRECIO CON IMPUESTO: HECHO
            ' Recorremos cada uno de los impuestos del comprobante
            For Ciclo = 0 To TTbl3.Rows.Count - 1
                Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                ' Buscamos el valor del impuesto en el producto
                SubAbrirTblBD4("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & CmbProducto.Text & "' AND NombreImpuesto = '" & FTbl3("NombreImpuesto").ToString & "'")
                ' Puede suceder que no exista el registro
                If TTbl4.Rows.Count <> 0 Then
                    Dim FTbl4 As DataRow = TTbl4.Rows(0)
                    'If Not CBool(Err.Number) Then
                    ' El registro existe
                    ' Sacar del valor del producto
                    ' Saber si es porcentual o absoluto
                    ' ATENCION: LOS IMPUESTOS ABSOLUTOS NO PUEDEN IR POR PRECIO UNITARIO YA QUE NO SE SABE LA CANTIDAD DE COMPRA
                    '  AQUI SOLO LLEGAN LOS IMPUESTOS PORCENTUALES
                    PrecioConImpuesto += Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)) * ((Val(FnFormulaNumeroComaPorPunto(FTbl4("Valor").ToString)) / 100) + 1)
                Else
                    ' El registro no existe
                    ' Regirse por el valor del comprobante
                    ' ATENCION: LOS IMPUESTOS ABSOLUTOS NO PUEDEN IR POR PRECIO UNITARIO YA QUE NO SE SABE LA CANTIDAD DE COMPRA
                    '  AQUI SOLO LLEGAN LOS IMPUESTOS PORCENTUALES
                    PrecioConImpuesto += Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)) * ((Val(FnFormulaNumeroComaPorPunto(FTbl3("Valor").ToString)) / 100) + 1)
                End If
            Next
            If TTbl3.Rows.Count = 0 Then PrecioConImpuesto = Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text))
            ' el valor con impuesto
            TexPrecioConImp.Text = FormatNumber(PrecioConImpuesto, CantidadDecimalPrecio + 5)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblProducto_ColumnClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblProducto.ColumnClick
        Dim TipoVariable As String
        If e.Column = 1 Or e.Column >= 3 And e.Column <= 6 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblProducto, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub TexCantidad_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexCantidad.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexCantidad, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub TexDescuentoProducto_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexDescuentoProducto.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexDescuentoProducto, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub TexPrecioSinImp_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPrecioSinImp.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexPrecioSinImp, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub BtnNuevoProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevoProducto.Click
        Dim Ciclo As Int32
        Dim Fila As Int32
        Dim TotalProducto As Double
        Try
            ' Difernciar entre habilitar y registrar
            If BtnNuevoProducto.Text = "&Habilitar nuevo" Then
                BtnNuevoProducto.Text = "&Alta de producto"
                CmbProducto.Enabled = True
                BtnModificarProducto.Enabled = False
                BtnEliminarProducto.Enabled = False
            Else
                ' Verificar que no es cero el total del producto si no es valorizable
                If Val(FnFormulaNumeroComaPorPunto(TexTotalProducto.Text)) = 0 And Not TexPrecioSinImp.ReadOnly Then
                    MessageBox.Show(CmtNoValorProducto, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                    ' Si los productos a ingresar son mas de 9, indicar que debe hacer un nuevo comprobante ya que no hay mas espacio
                ElseIf TblProducto.Items.Count >= 8 Then
                    ' Este sería el 10, no permitir
                    MessageBox.Show("Teniendo presente el espacio en el comprobante, no se puede imprimir mas de 9 productos en el comprobante. Finalice este comprobante sin agregar productos, y en tal caso, comience uno nuevo.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    Cursor = Cursors.WaitCursor
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos")
                    Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                    ' Crear registro
                    FNTblRgt("NombreComprobanteProducto") = GlbNombreComprobanteProducto
                    FNTblRgt("PtoVtaComprobante") = GlbPtoVtaComprobanteProducto
                    FNTblRgt("NumeroComprobante") = GlbNumeroComprobanteProducto
                    FNTblRgt("ClienteProveedor") = GlbClienteProveedor
                    FNTblRgt("Referencia") = GlbReferenciaComprobanteProducto
                    FNTblRgt("Fecha") = GlbFechaComprobanteProducto
                    FNTblRgt("NombreProducto") = CmbProducto.Text
                    FNTblRgt("CodigoBarras") = TexCodigo.Text
                    FNTblRgt("Deposito") = CmbDeposito.Text
                    'If CheckExistencia.Checked Then
                    'FNTblRgt("LlevarExistencia") = True
                    'Else
                    'FNTblRgt("LlevarExistencia") = False
                    'End If
                    FNTblRgt("LlevarExistencia") = CheckExistencia.Checked
                    FNTblRgt("Cantidad") = Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text))
                    FNTblRgt("Medida") = TexUnidad.Text
                    FNTblRgt("CoeficienteCompra") = GlbCoeficienteCompra
                    ' ATENCION: SI ES CP NO VALORIZABLE NO REGISTRAR PRECIOS: HECHO
                    If Not TexPrecioSinImp.ReadOnly Then
                        FNTblRgt("PrecioSinImpuestos") = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)), CantidadDecimalPrecio)
                        FNTblRgt("PrecioConImpuesto") = Val(FnFormulaNumeroComaPorPunto(TexPrecioConImp.Text))
                        If TexDescuentoProducto.Text = "" Then
                            FNTblRgt("DescuentoProducto") = 0
                        Else
                            FNTblRgt("DescuentoProducto") = Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text))
                        End If
                    End If
                    FNTblRgt("Observacion") = TexObservacionProducto.Text
                    ' nueva fila a la tabla
                    TTblRgt.Rows.Add(FNTblRgt)
                    ' datos en la base
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    ' El registro fue creado
                    ' ATENCION: PASAR VALORES DE IMPUESTOS CONFIGURADOS: HECHO
                    ' ATENCION: LOS IMPUESTOS SE PASAN SI EL CP ES VALORIZABLE
                    If Not TexPrecioSinImp.ReadOnly Then
                        SubAbrirTblBD2("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & CmbProducto.Text & "'")
                        SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoProductosImpuestos")
                        For Ciclo = 0 To TTbl2.Rows.Count - 1
                            Dim FNTblRgt2 As DataRow = TTblRgt2.NewRow()
                            Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                            FNTblRgt2("NombreComprobanteProducto") = GlbNombreComprobanteProducto
                            FNTblRgt2("PtoVtaComprobante") = GlbPtoVtaComprobanteProducto
                            FNTblRgt2("NumeroComprobante") = GlbNumeroComprobanteProducto
                            FNTblRgt2("ClienteProveedor") = GlbClienteProveedor
                            FNTblRgt2("NombreProducto") = FTbl2("NombreProducto").ToString
                            FNTblRgt2("NombreImpuesto") = FTbl2("NombreImpuesto").ToString
                            FNTblRgt2("EsPorcentualNoAbsoluto") = FTbl2("EsPorcentualNoAbsoluto").ToString
                            FNTblRgt2("Valor") = FTbl2("Valor").ToString
                            ' nueva fila a la tabla
                            TTblRgt2.Rows.Add(FNTblRgt2)
                            BDTblRgt2.Update(TTblRgt2)
                            TTblRgt2.AcceptChanges()
                        Next
                        ' Fue con éxito los dos registros
                        ' Agregarlo al control tabla
                        With TblProducto
                            Fila = .Items.Count - 1
                            .Items.Add(CmbProducto.Text, Fila)
                            .Items(Fila + 1).SubItems.Add(TexCantidad.Text)
                            .Items(Fila + 1).SubItems.Add(TexUnidad.Text)
                            .Items(Fila + 1).SubItems.Add(TexPrecioSinImp.Text)
                            .Items(Fila + 1).SubItems.Add(TexPrecioConImp.Text)
                            .Items(Fila + 1).SubItems.Add(TexDescuentoTotalProducto.Text)
                            .Items(Fila + 1).SubItems.Add(TexTotalProducto.Text)
                        End With
                        ' Agregarlo al control lista
                        ListaProductoIngresado.Items.Add(CmbProducto.Text)
                        ' Agregar valores del producto en totales generales
                        ' ATENCION: AQUI SOLO SE AGREGAN LOS IMPUESTOS PORCENTUALES
                        '  LOS IMPUESTOS ABSOLUTOS SE AGREGAN EN EL MOMENTO DE SELECCIONAR EL COMPROBANTE
                        ' ATENCION: NO COINCIDEN LOS NOMBRES DE TOTALES EN PANTALLA Y NOMBRES VARIABLES INTERNAS
                        ' ES PORQUE HAY UNA NOMENCLATURA DE FACTURA USADA EN MERCADO Y YO USE OTROS NOMBRES DE VARIABLES
                        ' EN PANTALLA "SUBTOTAL": EN VARIABLE "BRUTO"
                        ' EN PANTALLA "TOTAL NETO": EN VARIABLE "SUBTOTAL"
                        TotalProducto = Val(FnFormulaNumeroComaPorPunto(TexTotalProducto.Text))
                        TexBruto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) + TotalProducto, 2)
                        ' ATENCION: EN ESTE DESCUENTO VAN LOS GLOBALES Y NO LOCALES DEL PRODUCTO
                        TexDescuento.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) * (GlbDescuentoGlobalProducto / 100), 2)
                        TexSubTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) - Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text)), 2)
                        TexTotalImpuesto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)) _
                                                + (Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) * Val(FnFormulaNumeroComaPorPunto(TexPrecioConImp.Text)) _
                                                * (1 - Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text)) / 100) _
                                                - TotalProducto) * (1 - GlbDescuentoGlobalProducto / 100), 2)
                        TexTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexSubTotal.Text)) + Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)), 2)
                    Else
                        ' El producto sin valorizar fue registrado
                        ' valores a pantalla sin totales
                        ' Agregarlo al control tabla
                        With TblProducto
                            Fila = .Items.Count - 1
                            .Items.Add(CmbProducto.Text, Fila)
                            .Items(Fila + 1).SubItems.Add(TexCantidad.Text)
                            .Items(Fila + 1).SubItems.Add(TexUnidad.Text)
                        End With
                        ' Activar BtnSiguienteTerminar
                        BtnSiguienteTerminar.Enabled = True
                    End If
                    Cursor = Cursors.Default
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubCancelarProducto()
        End Try
    End Sub

    Private Sub TblProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblProducto.SelectedIndexChanged
        Try
            ' Traer el registro y habilitar controles
            If TblProducto.SelectedItems.Count > 0 Then
                ' ATENCION: DIFERENCIAR ENTRE VALORIZABLE Y NO: HECHO
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND ClienteProveedor = '" & GlbClienteProveedor & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND NombreProducto = '" & TblProducto.Items(TblProducto.FocusedItem.Index).SubItems(0).Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                ' datos a los TextBox
                If CBool(FTblRgt("LlevarExistencia").ToString) Then
                    CheckExistencia.Checked = True
                Else
                    CheckExistencia.Checked = False
                End If
                CmbProducto.Text = FTblRgt("NombreProducto").ToString
                CmbDeposito.Text = FTblRgt("Deposito").ToString
                TexCantidad.Text = FTblRgt("Cantidad").ToString
                ' ATENCION: DIFERENCIAR ENTRE MEDIDA DE VENTA Y COMPRA: HECHO
                '           AQUI SE INGRESA LA MEDIA UNIFICADA
                TexUnidad.Text = FTblRgt("Medida").ToString
                GlbCoeficienteCompra = CSng(FTblRgt("CoeficienteCompra").ToString)
                ' Si no es valorizable no indicar precios y descuento
                If Not TexPrecioSinImp.ReadOnly Then
                    TexPrecioConImp.Text = FTblRgt("PrecioConImpuesto").ToString
                    TexPrecioSinImp.Text = FTblRgt("PrecioSinImpuestos").ToString
                    TexDescuentoProducto.Text = FTblRgt("DescuentoProducto").ToString
                End If
                TexObservacionProducto.Text = FTblRgt("Observacion").ToString
                BtnModificarProducto.Enabled = True
                BtnEliminarProducto.Enabled = True
                CmbProducto.Enabled = False
                BtnNuevoProducto.Text = "&Habilitar nuevo"
                BtnNuevoProducto.Enabled = True
            Else
                BtnModificarProducto.Enabled = False
                BtnEliminarProducto.Enabled = False
                CmbProducto.Enabled = True
                BtnNuevoProducto.Text = "&Alta de producto"
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaProducto.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CmbDeposito.Text = ""
    End Sub

    Private Sub ListaProductoIngresado_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListaProductoIngresado.SelectedIndexChanged
        Dim Ciclo As Int32
        Try
            Cursor = Cursors.WaitCursor
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND ClienteProveedor = '" & GlbClienteProveedor & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND NombreProducto = '" & ListaProductoIngresado.SelectedItem.ToString & "'")
            ' impuestos
            ListaImpuesto.Items.Clear()
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                ListaImpuesto.Items.Add(FTblRgt("NombreImpuesto").ToString)
            Next
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ListaImpuesto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListaImpuesto.SelectedIndexChanged
        Try
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND ClienteProveedor = '" & GlbClienteProveedor & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND NombreProducto = '" & ListaProductoIngresado.SelectedItem.ToString & "' AND NombreImpuesto = '" & ListaImpuesto.SelectedItem.ToString & "'")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            ' impuestos
            If CBool(FTblRgt("EsPorcentualNoAbsoluto").ToString) Then
                TexTipoImpuesto.Text = "Porcentual"
            Else
                TexTipoImpuesto.Text = "Absoluto"
            End If
            TexValor.Text = FTblRgt("Valor").ToString
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexTotal_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexTotal.TextChanged
        If Val(FnFormulaNumeroComaPorPunto(TexTotal.Text)) = 0 Then
            BtnSiguienteTerminar.Enabled = False
        Else
            BtnSiguienteTerminar.Enabled = True
        End If
    End Sub

    Private Sub BtnModificarProducto_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnModificarProducto.Click
        Dim TotalProducto As Double
        Dim ValorDescuentoAntiguo As Double
        Dim TotalImpuestoProductoAntiguo As String
        Dim TotalImpuestoProductoNuevo As String
        Try
            If TblProducto.SelectedItems.Count > 0 Then
                ' ATENCION: DIFERENCIAR ENTRE VALORIZABLE O NO
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "' AND NombreProducto = '" & TblProducto.SelectedItems(0).Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                FTblRgt("Deposito") = CmbDeposito.Text
                'If CheckExistencia.Checked Then
                'FTblRgt("LlevarExistencia") = True
                'Else
                'FTblRgt("LlevarExistencia") = False
                'End If
                FTblRgt("LlevarExistencia") = CheckExistencia.Checked
                FTblRgt("Cantidad") = Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text))
                FTblRgt("Medida") = TexUnidad.Text
                FTblRgt("CoeficienteCompra") = GlbCoeficienteCompra
                ' Si es valorizable registrar precios y descuento
                If Not TexPrecioSinImp.ReadOnly Then
                    FTblRgt("PrecioSinImpuestos") = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)), CantidadDecimalPrecio)
                    FTblRgt("PrecioConImpuesto") = Val(FnFormulaNumeroComaPorPunto(TexPrecioConImp.Text))
                    ValorDescuentoAntiguo = Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoProducto").ToString))
                    If TexDescuentoProducto.Text = "" Then
                        FTblRgt("DescuentoProducto") = 0
                    Else
                        FTblRgt("DescuentoProducto") = Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text))
                    End If
                End If
                FTblRgt("Observacion") = TexObservacionProducto.Text
                ' datos en la base
                BDTblRgt.Update(TTblRgt)
                TTblRgt.AcceptChanges()
                ' El registro fue modificado
                With TblProducto
                    ' Modificar totales en caso de ser valorizable el comprobante
                    If Not TexPrecioSinImp.ReadOnly Then
                        ' Es valorizable
                        ' Agregar valores del producto en totales generales
                        ' ATENCION: AQUI SOLO SE AGREGAN LOS IMPUESTOS PORCENTUALES
                        '  LOS IMPUESTOS ABSOLUTOS SE AGREGAN EN EL MOMENTO DE SELECCIONAR EL COMPROBANTE
                        ' ATENCION: NO COINCIDEN LOS NOMBRES DE TOTALES EN PANTALLA Y NOMBRES VARIABLES INTERNAS
                        ' ES PORQUE HAY UNA NOMENCLATURA DE FACTURA USADA EN MERCADO Y YO USE OTROS NOMBRES DE VARIABLES
                        ' EN PANTALLA "SUBTOTAL": EN VARIABLE "BRUTO"
                        ' EN PANTALLA "TOTAL NETO": EN VARIABLE "SUBTOTAL"
                        TotalProducto = Val(FnFormulaNumeroComaPorPunto(TexTotalProducto.Text))
                        TexBruto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) - Val(FnFormulaNumeroComaPorPunto(.SelectedItems(0).SubItems(6).Text)) + TotalProducto, 2)
                        TexDescuento.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text)) - Val(FnFormulaNumeroComaPorPunto(.SelectedItems(0).SubItems(5).Text)) + Val(FnFormulaNumeroComaPorPunto(TexDescuentoTotalProducto.Text)), 2)
                        TexSubTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) - Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text)), 2)
                        ' Calcular los impuestos antiguos y nuevos del producto
                        TotalImpuestoProductoAntiguo = FormatNumber((Val(FnFormulaNumeroComaPorPunto(.SelectedItems(0).SubItems(1).Text)) * Val(FnFormulaNumeroComaPorPunto(.SelectedItems(0).SubItems(4).Text)) _
                                                * (1 - Val(FnFormulaNumeroComaPorPunto(.SelectedItems(0).SubItems(5).Text)) / 100) _
                                                - Val(FnFormulaNumeroComaPorPunto(.SelectedItems(0).SubItems(6).Text))) * (1 - GlbDescuentoGlobalProducto / 100), 2)
                        TotalImpuestoProductoNuevo = FormatNumber((Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) * Val(FnFormulaNumeroComaPorPunto(TexPrecioConImp.Text)) _
                                                * (1 - Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text)) / 100) _
                                                - TotalProducto) * (1 - GlbDescuentoGlobalProducto / 100), 2)
                        TexTotalImpuesto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)) - Val(FnFormulaNumeroComaPorPunto(TotalImpuestoProductoAntiguo)) + Val(FnFormulaNumeroComaPorPunto(TotalImpuestoProductoNuevo)), 2)
                        ' Calcular total comprobante
                        TexTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexSubTotal.Text)) + Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)), 2)
                    End If
                    ' Modificar datos en control tabla
                    .Items(.FocusedItem.Index).Text = CmbProducto.Text
                    .Items(.FocusedItem.Index).SubItems(1).Text = TexCantidad.Text
                    .Items(.FocusedItem.Index).SubItems(2).Text = TexUnidad.Text
                    ' Indicar precios y descuento en caso de ser valorizable
                    If Not TexPrecioSinImp.ReadOnly Then
                        .Items(.FocusedItem.Index).SubItems(3).Text = TexPrecioSinImp.Text
                        .Items(.FocusedItem.Index).SubItems(4).Text = TexPrecioConImp.Text
                        .Items(.FocusedItem.Index).SubItems(5).Text = TexDescuentoTotalProducto.Text
                        .Items(.FocusedItem.Index).SubItems(6).Text = TexTotalProducto.Text
                    End If
                End With
                ' Inicializar controles
                BtnModificarProducto.Enabled = False
                BtnEliminarProducto.Enabled = False
                CmbProducto.Enabled = True
                CmbProducto.Focus()
                BtnNuevoProducto.Text = "&Alta de producto"
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCalculoTotalProducto()
        TexSubtotalProducto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) * Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)), 2)
        TexTotalProducto.Text = FormatNumber((Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) * Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text))) - Val(FnFormulaNumeroComaPorPunto(TexDescuentoTotalProducto.Text)), 2)
    End Sub

    Private Sub TexDescuentoProducto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDescuentoProducto.TextChanged
        If TexDescuentoProducto.Text = "" Then TexDescuentoProducto.Text = "0"
        TexDescuentoTotalProducto.Text = FormatNumber((Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) * Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text))) * (Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text)) / 100), 2)
        SubCalculoTotalProducto()
    End Sub

    Private Sub TexCantidad_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexCantidad.TextChanged
        If TexCantidad.Text = "" Then TexCantidad.Text = "0"
        SubCalculoTotalProducto()
    End Sub

    Private Sub TexPrecioSinImp_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexPrecioSinImp.TextChanged
        If TexPrecioSinImp.Text = "" Then TexPrecioSinImp.Text = "0"
        ' Calculo precio con impuestos
        SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
        SubCalculoPrecioConImp()
        ' Calculo del total del producto
        SubCalculoTotalProducto()
    End Sub

    Private Sub CmbProducto_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProducto.KeyUp
        ' En este sub se coloca la lista de productos que coinciden con las palabras ingresadas
        Dim Ciclo As Int32
        Try
            If CmbProducto.Text <> "" Then
                SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto LIKE '%" & CmbProducto.Text & "%'")
            Else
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

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        If MessageBox.Show(CmtCancelarComprobante, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
            ' Borrar los registros creados con anterioridad del comprobante
            SubCancelarComprobanteProducto()
            Close()
        End If
    End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32
        ' Declare a variable to hold the position of the last printed char. Declare
        ' as static so that subsequent PrintPage events can reference it.
        Static intCurrentChar As Int32
        ' Initialize the font to be used for printing.
        Dim font8 As New Font("Courier New", 8)
        Dim font25 As New Font("Times New Roman", 25, FontStyle.Bold)
        Dim intPrintAreaHeight, intPrintAreaWidth, marginLeft, marginTop As Int32

        With PrintDocumento.DefaultPageSettings
            .Margins.Left = 35
            .Margins.Right = 5
            .Margins.Top = 70
            ' Initialize local variables that contain the bounds of the printing 
            ' area rectangle.
            intPrintAreaHeight = .PaperSize.Height - .Margins.Top - .Margins.Bottom
            intPrintAreaWidth = .PaperSize.Width - .Margins.Left - .Margins.Right

            ' Initialize local variables to hold margin values that will serve
            ' as the X and Y coordinates for the upper left corner of the printing 
            ' area rectangle.
            marginLeft = .Margins.Left ' X coordinate
            marginTop = .Margins.Top ' Y coordinate
        End With

        ' If the user selected Landscape mode, swap the printing area height 
        ' and width.
        If PrintDocumento.DefaultPageSettings.Landscape Then
            Dim intTemp As Int32
            intTemp = intPrintAreaHeight
            intPrintAreaHeight = intPrintAreaWidth
            intPrintAreaWidth = intTemp
        End If

        ' Calculate the total number of lines in the document based on the height of
        ' the printing area and the height of the font.
        Dim intLineCount As Int32 = CInt(intPrintAreaHeight / Font.Height)
        ' Initialize the rectangle structure that defines the printing area.
        Dim rectPrintingArea As New RectangleF(marginLeft, marginTop, intPrintAreaWidth, intPrintAreaHeight)

        Dim fmt As New StringFormat(StringFormatFlags.LineLimit)
        Dim intLinesFilled, intCharsFitted As Int32

        ' ATENCION: SE AGREGA EL 3 POR SALTO DE PAGINA
        Do While intCurrentChar + 3 < InformacionImpresion.Length

            Pagina += 1

            ' ATENCION: MODIFICAMOS PARA SALTO DE PAGINA
            'e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1), font8, _
            '                   New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
            '                   intCharsFitted, intLinesFilled)
            e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1, InStr(intCurrentChar + 2, InformacionImpresion, "_________________*") - intCurrentChar + 17), font8, _
                        New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
                        intCharsFitted, intLinesFilled)

            If (Pagina >= PrintDocumento.PrinterSettings.FromPage And Pagina <= PrintDocumento.PrinterSettings.ToPage) Or PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then

                ' Print the text to the page.
                ' ATENCION: MODIFICAMOS PARA SALTO DE PAGINA
                'e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)
                e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1, InStr(intCurrentChar + 2, InformacionImpresion, "_________________*") - intCurrentChar + 17), font8, Brushes.Black, rectPrintingArea, fmt)

                intCurrentChar += intCharsFitted

                Exit Do

            End If
            intCurrentChar += intCharsFitted

        Loop
        ' HasMorePages tells the printing module whether another PrintPage event
        ' should be fired.
        ' ATENCION: SE AGREGA EL 3 POR SALTO DE PAGINA
        If PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
            If intCurrentChar + 3 < InformacionImpresion.Length Then
                e.HasMorePages = True
            Else
                e.HasMorePages = False
                ' You must explicitly reset intCurrentChar as it is static.
                intCurrentChar = 0
                Pagina = 0
                Cursor = Cursors.Default
            End If
        Else
            If intCurrentChar + 3 < InformacionImpresion.Length And Pagina < PrintDocumento.PrinterSettings.ToPage Then
                e.HasMorePages = True
            Else
                e.HasMorePages = False
                ' You must explicitly reset intCurrentChar as it is static.
                intCurrentChar = 0
                Pagina = 0
                Cursor = Cursors.Default
            End If
        End If
    End Sub

    Private Sub BtnEliminarProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminarProducto.Click
        Dim TotalProducto As Double
        Dim TotalImpuestoProductoAntiguo As String
        Try
            ' Verificar que hay un valor seleccionado
            If TblProducto.SelectedItems.Count > 0 Then
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del producto " & CmbProducto.Text & " de este comprobante" & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    Cursor = Cursors.WaitCursor
                    With TblProducto
                        ' base registro
                        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND ClienteProveedor = '" & GlbClienteProveedor & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND NombreProducto = '" & .SelectedItems(0).SubItems(0).Text & "'")
                        ' Saber existencia de registro
                        Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                        ' Eliminar registro
                        FTblRgt.Delete()
                        BDTblRgt.Update(TTblRgt)
                        TTblRgt.AcceptChanges()
                        ' El registro fue eliminado con éxito
                        ' Cambiar totales en caso de ser valorizable
                        If Not TexPrecioSinImp.ReadOnly Then
                            ' Es valorizable
                            ' Agregar valores del producto en totales generales
                            ' ATENCION: AQUI SOLO SE AGREGAN LOS IMPUESTOS PORCENTUALES
                            '  LOS IMPUESTOS ABSOLUTOS SE AGREGAN EN EL MOMENTO DE SELECCIONAR EL COMPROBANTE
                            ' ATENCION: NO COINCIDEN LOS NOMBRES DE TOTALES EN PANTALLA Y NOMBRES VARIABLES INTERNAS
                            ' ES PORQUE HAY UNA NOMENCLATURA DE FACTURA USADA EN MERCADO Y YO USE OTROS NOMBRES DE VARIABLES
                            ' EN PANTALLA "SUBTOTAL": EN VARIABLE "BRUTO"
                            ' EN PANTALLA "TOTAL NETO": EN VARIABLE "SUBTOTAL"
                            TotalProducto = Val(FnFormulaNumeroComaPorPunto(TexTotalProducto.Text))
                            TexBruto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) - TotalProducto, 2)
                            TexDescuento.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text)) - Val(FnFormulaNumeroComaPorPunto(TexDescuentoTotalProducto.Text)), 2)
                            TexSubTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexBruto.Text)) - Val(FnFormulaNumeroComaPorPunto(TexDescuento.Text)), 2)
                            ' Calcular los impuestos antiguos y nuevos del producto
                            TotalImpuestoProductoAntiguo = FormatNumber((Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) * Val(FnFormulaNumeroComaPorPunto(TexPrecioConImp.Text)) _
                                                    * (1 - Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text)) / 100) _
                                                    - TotalProducto) * (1 - GlbDescuentoGlobalProducto / 100), 2)
                            TexTotalImpuesto.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)) - Val(FnFormulaNumeroComaPorPunto(TotalImpuestoProductoAntiguo)), 2)
                            ' Calcular total comprobante
                            TexTotal.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexSubTotal.Text)) + Val(FnFormulaNumeroComaPorPunto(TexTotalImpuesto.Text)), 2)
                        End If
                        ' Borrar registro en pantalla
                        SubLimpiarTex()
                        ' Borrar en lista de impuestos antes de borrar dato en tabla
                        ListaProductoIngresado.Items.Remove(.SelectedItems(0).SubItems(0).Text)
                        ' Borrar valor en la tabla
                        Dim Item As System.Windows.Forms.ListViewItem
                        For Each Item In .SelectedItems
                            .Items.Remove(Item)
                        Next
                        ' Deshabilitar Btnes
                        BtnModificarProducto.Enabled = False
                        BtnEliminarProducto.Enabled = False
                        CmbProducto.Enabled = True
                        CmbProducto.Focus()
                        BtnNuevoProducto.Text = "&Alta de producto"
                    End With
                    Cursor = Cursors.Default
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnCB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCB.Click
        ' el producto seleccionado, con la respectiva lista de precios seleccionada
        Try
            Cursor = Cursors.WaitCursor
            SubAbrirTblBD("SELECT * FROM VProducto WHERE CodigoBarras = '" & TexCodigo.Text & "' AND CodigoBarras <> ''")
            Dim FTbl As DataRow = TTbl.Rows(0)
            ' El producto fue abierto con éxito
            ' Saber el precio, según selección en comprobante en caso de ser valorizable
            If Not TexPrecioSinImp.ReadOnly Then
                ' Difernciar entre precio por cliente o lista
                If GlbListaPrecio = "Lista de precios por cliente" Then
                    ' Es por cliente
                    SubAbrirTblBD2("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & GlbClienteProveedor & "' AND NombreProducto = '" & FTbl("NombreProducto").ToString & "'")
                    ' ATENCION: 25/05/2008 PARECE ESTAR DE MAS: 26/05/2008 ERROR ESTO DEBE ESTAR
                    '           ESTA TABLA SE USA EN SubCalculoPrecioConImp DENTRO SubDatosProductoPantalla
                    SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
                    Dim FTbl2 As DataRow = TTbl2.Rows(0)
                    'If CBool(Err.Number) Then
                    'MessageBox.Show(CmtPrecioClienteNoExiste & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'Else
                    ' Tenemos precio y producto definido e impuestos
                    ' en cajas de texto del producto en pantalla
                    CmbProducto.Text = FTbl("NombreProducto").ToString
                    SubDatosProductoPantalla(FTbl, FTbl2)
                    'End If
                Else
                    ' Es por lista
                    SubAbrirTblBD2("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & GlbListaPrecio & "' AND NombreProducto = '" & FTbl("NombreProducto").ToString & "'")
                    ' ATENCION: 26/05/2008 ESTA SENTENCIA LA COLOQUE DESPUES, TODO INDICA QUE FALTABA
                    '           ESTA TABLA SE USA EN SubCalculoPrecioConImp DENTRO SubDatosProductoPantalla
                    SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
                    Dim FTbl2 As DataRow = TTbl2.Rows(0)
                    'If CBool(Err.Number) Then
                    'MessageBox.Show(CmtPrecioListaNoExiste & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'Else
                    ' Tenemos precio y producto definido
                    ' en caja de texto del producto en pantalla
                    CmbProducto.Text = FTbl("NombreProducto").ToString
                    SubDatosProductoPantalla(FTbl, FTbl2)
                    'End If
                End If
            Else
                ' Indicar depósito
                CmbProducto.Text = FTbl("NombreProducto").ToString
                CmbDeposito.Text = FTbl("Deposito").ToString
                If CBool(FTbl("LlevarExistencia").ToString) Then
                    CheckExistencia.Checked = True
                Else
                    CheckExistencia.Checked = False
                End If
                ' Indicar unidad de medida y código de barras
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                TexCodigo.Text = FTbl("CodigoBarras").ToString
                If CBool(FTblRgt("MedidaVenta").ToString) Then
                    TexUnidad.Text = FTbl("MedidaVenta").ToString
                Else
                    TexUnidad.Text = FTbl("MedidaCompra").ToString
                End If
                ' Activar botón registrar
                BtnNuevoProducto.Enabled = True
                TexCantidad.Text = "0"
                TexCantidad.Focus()
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
