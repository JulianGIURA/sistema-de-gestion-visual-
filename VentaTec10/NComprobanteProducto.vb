Public Class NComprobanteProducto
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
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents EqtSeleccionComprobante As System.Windows.Forms.Label
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents CmbLetra As System.Windows.Forms.ComboBox
    Friend WithEvents CheckValorizable As System.Windows.Forms.CheckBox
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents DisImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents OpnIncluido As System.Windows.Forms.RadioButton
    Friend WithEvents OpnDescriminado As System.Windows.Forms.RadioButton
    Friend WithEvents DisDeduccion As System.Windows.Forms.GroupBox
    Friend WithEvents DisImpresión As System.Windows.Forms.GroupBox
    Friend WithEvents OpnPregunta As System.Windows.Forms.RadioButton
    Friend WithEvents OpnImprime As System.Windows.Forms.RadioButton
    Friend WithEvents OpnNoImprime As System.Windows.Forms.RadioButton
    Friend WithEvents DisExistencia As System.Windows.Forms.GroupBox
    Friend WithEvents OpnExistenciaSuma As System.Windows.Forms.RadioButton
    Friend WithEvents OpnExistenciaResta As System.Windows.Forms.RadioButton
    Friend WithEvents OpnExistenciaNo As System.Windows.Forms.RadioButton
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents TexValorTipo As System.Windows.Forms.TextBox
    Friend WithEvents TexValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtValor As System.Windows.Forms.Label
    Friend WithEvents EqtValorImpuesto As System.Windows.Forms.Label
    Friend WithEvents CmbImpuesto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexCopia As System.Windows.Forms.TextBox
    Friend WithEvents EqtCopia As System.Windows.Forms.Label
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents CheckConTransporte As System.Windows.Forms.CheckBox
    Friend WithEvents CheckConCtaCompra As System.Windows.Forms.CheckBox
    Friend WithEvents DisDeducible As System.Windows.Forms.GroupBox
    Friend WithEvents OpnProveedor As System.Windows.Forms.RadioButton
    Friend WithEvents OpnCliente As System.Windows.Forms.RadioButton
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents PrintDocument As System.Drawing.Printing.PrintDocument
    Friend WithEvents CmbImpresora As System.Windows.Forms.ComboBox
    Friend WithEvents OpnCtaCteNo As System.Windows.Forms.RadioButton
    Friend WithEvents ETiquetaComentarioImpresion As System.Windows.Forms.Label
    Friend WithEvents BtnImpuestoRapido As System.Windows.Forms.Button
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtUsuarioImpuesto As System.Windows.Forms.Label
    Friend WithEvents TexUsuarioImpuesto As System.Windows.Forms.TextBox
    Friend WithEvents OpnCtaCteCredito As System.Windows.Forms.RadioButton
    Friend WithEvents OpnCtaCteDebito As System.Windows.Forms.RadioButton
    Friend WithEvents TblImpuesto As System.Windows.Forms.ListView
    Friend WithEvents BtnModificarImpuesto As System.Windows.Forms.Button
    Friend WithEvents BtnEliminarImpuesto As System.Windows.Forms.Button
    Friend WithEvents DisMedida As System.Windows.Forms.GroupBox
    Friend WithEvents OpnMedidaCompra As System.Windows.Forms.RadioButton
    Friend WithEvents OpnMedidaVenta As System.Windows.Forms.RadioButton
    Friend WithEvents CheckConImputarProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    Friend WithEvents DisImpresoras As System.Windows.Forms.GroupBox
    Friend WithEvents OpnFiscal As System.Windows.Forms.RadioButton
    Friend WithEvents OpnImpresora As System.Windows.Forms.RadioButton
    Friend WithEvents CmbPuertoCOM As System.Windows.Forms.ComboBox
    Friend WithEvents EqtPuertoCOM As System.Windows.Forms.Label
    Friend WithEvents OrejaCP As System.Windows.Forms.TabControl
    Friend WithEvents OrejaCPDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCPCuenta As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCPImpuesto As System.Windows.Forms.TabPage
    Friend WithEvents BtnEnlazarImpuesto As System.Windows.Forms.Button
    Friend WithEvents CheckConNumeracionRepetida As System.Windows.Forms.CheckBox
    Friend WithEvents EqtTitulo As System.Windows.Forms.Label
    Friend WithEvents TexTitulo As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbComprobante = New System.Windows.Forms.ComboBox
        Me.EqtSeleccionComprobante = New System.Windows.Forms.Label
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.OrejaCP = New System.Windows.Forms.TabControl
        Me.OrejaCPDato = New System.Windows.Forms.TabPage
        Me.TexTitulo = New System.Windows.Forms.TextBox
        Me.EqtTitulo = New System.Windows.Forms.Label
        Me.CheckConNumeracionRepetida = New System.Windows.Forms.CheckBox
        Me.CheckConImputarProducto = New System.Windows.Forms.CheckBox
        Me.DisMedida = New System.Windows.Forms.GroupBox
        Me.OpnMedidaCompra = New System.Windows.Forms.RadioButton
        Me.OpnMedidaVenta = New System.Windows.Forms.RadioButton
        Me.ETiquetaComentarioImpresion = New System.Windows.Forms.Label
        Me.TexReferencia = New System.Windows.Forms.TextBox
        Me.EqtReferencia = New System.Windows.Forms.Label
        Me.TexCopia = New System.Windows.Forms.TextBox
        Me.EqtCopia = New System.Windows.Forms.Label
        Me.DisImpuesto = New System.Windows.Forms.GroupBox
        Me.OpnIncluido = New System.Windows.Forms.RadioButton
        Me.OpnDescriminado = New System.Windows.Forms.RadioButton
        Me.CheckConTransporte = New System.Windows.Forms.CheckBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.CheckConCtaCompra = New System.Windows.Forms.CheckBox
        Me.EqtLetra = New System.Windows.Forms.Label
        Me.CmbLetra = New System.Windows.Forms.ComboBox
        Me.CheckValorizable = New System.Windows.Forms.CheckBox
        Me.TexNombre = New System.Windows.Forms.TextBox
        Me.EqtNombre = New System.Windows.Forms.Label
        Me.OrejaCPCuenta = New System.Windows.Forms.TabPage
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.DisImpresoras = New System.Windows.Forms.GroupBox
        Me.CmbPuertoCOM = New System.Windows.Forms.ComboBox
        Me.EqtPuertoCOM = New System.Windows.Forms.Label
        Me.OpnImpresora = New System.Windows.Forms.RadioButton
        Me.OpnFiscal = New System.Windows.Forms.RadioButton
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox
        Me.CmbImpresora = New System.Windows.Forms.ComboBox
        Me.DisDeduccion = New System.Windows.Forms.GroupBox
        Me.OpnCtaCteNo = New System.Windows.Forms.RadioButton
        Me.OpnCtaCteCredito = New System.Windows.Forms.RadioButton
        Me.OpnCtaCteDebito = New System.Windows.Forms.RadioButton
        Me.DisImpresión = New System.Windows.Forms.GroupBox
        Me.OpnPregunta = New System.Windows.Forms.RadioButton
        Me.OpnImprime = New System.Windows.Forms.RadioButton
        Me.OpnNoImprime = New System.Windows.Forms.RadioButton
        Me.DisExistencia = New System.Windows.Forms.GroupBox
        Me.OpnExistenciaSuma = New System.Windows.Forms.RadioButton
        Me.OpnExistenciaResta = New System.Windows.Forms.RadioButton
        Me.OpnExistenciaNo = New System.Windows.Forms.RadioButton
        Me.DisDeducible = New System.Windows.Forms.GroupBox
        Me.OpnProveedor = New System.Windows.Forms.RadioButton
        Me.OpnCliente = New System.Windows.Forms.RadioButton
        Me.OrejaCPImpuesto = New System.Windows.Forms.TabPage
        Me.DisValorImpuesto = New System.Windows.Forms.GroupBox
        Me.BtnModificarImpuesto = New System.Windows.Forms.Button
        Me.BtnEnlazarImpuesto = New System.Windows.Forms.Button
        Me.BtnEliminarImpuesto = New System.Windows.Forms.Button
        Me.EqtUsuarioImpuesto = New System.Windows.Forms.Label
        Me.TexUsuarioImpuesto = New System.Windows.Forms.TextBox
        Me.BtnImpuestoRapido = New System.Windows.Forms.Button
        Me.TexValorTipo = New System.Windows.Forms.TextBox
        Me.TexValor = New System.Windows.Forms.TextBox
        Me.EqtValor = New System.Windows.Forms.Label
        Me.EqtValorImpuesto = New System.Windows.Forms.Label
        Me.CmbImpuesto = New System.Windows.Forms.ComboBox
        Me.EqtImpuesto = New System.Windows.Forms.Label
        Me.TblImpuesto = New System.Windows.Forms.ListView
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.PrintDocument = New System.Drawing.Printing.PrintDocument
        Me.OrejaCP.SuspendLayout()
        Me.OrejaCPDato.SuspendLayout()
        Me.DisMedida.SuspendLayout()
        Me.DisImpuesto.SuspendLayout()
        Me.OrejaCPCuenta.SuspendLayout()
        Me.DisComentario.SuspendLayout()
        Me.DisImpresoras.SuspendLayout()
        Me.DisDeduccion.SuspendLayout()
        Me.DisImpresión.SuspendLayout()
        Me.DisExistencia.SuspendLayout()
        Me.DisDeducible.SuspendLayout()
        Me.OrejaCPImpuesto.SuspendLayout()
        Me.DisValorImpuesto.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmbComprobante
        '
        Me.CmbComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobante.Location = New System.Drawing.Point(200, 16)
        Me.CmbComprobante.Name = "CmbComprobante"
        Me.CmbComprobante.Size = New System.Drawing.Size(312, 21)
        Me.CmbComprobante.Sorted = True
        Me.CmbComprobante.TabIndex = 0
        '
        'EqtSeleccionComprobante
        '
        Me.EqtSeleccionComprobante.AutoSize = True
        Me.EqtSeleccionComprobante.Location = New System.Drawing.Point(8, 16)
        Me.EqtSeleccionComprobante.Name = "EqtSeleccionComprobante"
        Me.EqtSeleccionComprobante.Size = New System.Drawing.Size(191, 16)
        Me.EqtSeleccionComprobante.TabIndex = 35
        Me.EqtSeleccionComprobante.Text = "Selección comprobante de producto :"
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
        Me.BtnEliminar.Location = New System.Drawing.Point(520, 256)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(120, 25)
        Me.BtnEliminar.TabIndex = 36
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
        Me.BtnNuevo.Location = New System.Drawing.Point(520, 176)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(120, 25)
        Me.BtnNuevo.TabIndex = 35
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
        Me.BtnModificar.Location = New System.Drawing.Point(520, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(120, 32)
        Me.BtnModificar.TabIndex = 34
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(568, 216)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(33, 33)
        Me.Imagen4.TabIndex = 56
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(568, 136)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 57
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(568, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 58
        Me.Imagen1.TabStop = False
        '
        'OrejaCP
        '
        Me.OrejaCP.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaCP.Controls.Add(Me.OrejaCPDato)
        Me.OrejaCP.Controls.Add(Me.OrejaCPCuenta)
        Me.OrejaCP.Controls.Add(Me.OrejaCPImpuesto)
        Me.OrejaCP.Location = New System.Drawing.Point(8, 48)
        Me.OrejaCP.Name = "OrejaCP"
        Me.OrejaCP.SelectedIndex = 0
        Me.OrejaCP.Size = New System.Drawing.Size(504, 320)
        Me.OrejaCP.TabIndex = 11
        '
        'OrejaCPDato
        '
        Me.OrejaCPDato.Controls.Add(Me.TexTitulo)
        Me.OrejaCPDato.Controls.Add(Me.EqtTitulo)
        Me.OrejaCPDato.Controls.Add(Me.CheckConNumeracionRepetida)
        Me.OrejaCPDato.Controls.Add(Me.CheckConImputarProducto)
        Me.OrejaCPDato.Controls.Add(Me.DisMedida)
        Me.OrejaCPDato.Controls.Add(Me.ETiquetaComentarioImpresion)
        Me.OrejaCPDato.Controls.Add(Me.TexReferencia)
        Me.OrejaCPDato.Controls.Add(Me.EqtReferencia)
        Me.OrejaCPDato.Controls.Add(Me.TexCopia)
        Me.OrejaCPDato.Controls.Add(Me.EqtCopia)
        Me.OrejaCPDato.Controls.Add(Me.DisImpuesto)
        Me.OrejaCPDato.Controls.Add(Me.CheckConTransporte)
        Me.OrejaCPDato.Controls.Add(Me.EqtObervacion)
        Me.OrejaCPDato.Controls.Add(Me.TexObservacion)
        Me.OrejaCPDato.Controls.Add(Me.CheckConCtaCompra)
        Me.OrejaCPDato.Controls.Add(Me.EqtLetra)
        Me.OrejaCPDato.Controls.Add(Me.CmbLetra)
        Me.OrejaCPDato.Controls.Add(Me.CheckValorizable)
        Me.OrejaCPDato.Controls.Add(Me.TexNombre)
        Me.OrejaCPDato.Controls.Add(Me.EqtNombre)
        Me.OrejaCPDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCPDato.Name = "OrejaCPDato"
        Me.OrejaCPDato.Size = New System.Drawing.Size(496, 294)
        Me.OrejaCPDato.TabIndex = 3
        Me.OrejaCPDato.Text = "Datos de comprobante"
        '
        'TexTitulo
        '
        Me.TexTitulo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTitulo.Location = New System.Drawing.Point(224, 40)
        Me.TexTitulo.MaxLength = 20
        Me.TexTitulo.Name = "TexTitulo"
        Me.TexTitulo.Size = New System.Drawing.Size(248, 20)
        Me.TexTitulo.TabIndex = 2
        Me.TexTitulo.Text = ""
        '
        'EqtTitulo
        '
        Me.EqtTitulo.AutoSize = True
        Me.EqtTitulo.Location = New System.Drawing.Point(16, 40)
        Me.EqtTitulo.Name = "EqtTitulo"
        Me.EqtTitulo.Size = New System.Drawing.Size(193, 16)
        Me.EqtTitulo.TabIndex = 161
        Me.EqtTitulo.Text = "Título del comprobante en impresión :"
        '
        'CheckConNumeracionRepetida
        '
        Me.CheckConNumeracionRepetida.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConNumeracionRepetida.Location = New System.Drawing.Point(200, 240)
        Me.CheckConNumeracionRepetida.Name = "CheckConNumeracionRepetida"
        Me.CheckConNumeracionRepetida.Size = New System.Drawing.Size(200, 16)
        Me.CheckConNumeracionRepetida.TabIndex = 159
        Me.CheckConNumeracionRepetida.Text = "&Numeración repetida distinto sujeto"
        '
        'CheckConImputarProducto
        '
        Me.CheckConImputarProducto.Enabled = False
        Me.CheckConImputarProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConImputarProducto.Location = New System.Drawing.Point(200, 216)
        Me.CheckConImputarProducto.Name = "CheckConImputarProducto"
        Me.CheckConImputarProducto.Size = New System.Drawing.Size(216, 16)
        Me.CheckConImputarProducto.TabIndex = 158
        Me.CheckConImputarProducto.Text = "I&mputar a comprobantes de productos"
        '
        'DisMedida
        '
        Me.DisMedida.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisMedida.Controls.Add(Me.OpnMedidaCompra)
        Me.DisMedida.Controls.Add(Me.OpnMedidaVenta)
        Me.DisMedida.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisMedida.Location = New System.Drawing.Point(336, 136)
        Me.DisMedida.Name = "DisMedida"
        Me.DisMedida.Size = New System.Drawing.Size(136, 72)
        Me.DisMedida.TabIndex = 157
        Me.DisMedida.TabStop = False
        Me.DisMedida.Text = "Configuración u. medida"
        '
        'OpnMedidaCompra
        '
        Me.OpnMedidaCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnMedidaCompra.Location = New System.Drawing.Point(8, 48)
        Me.OpnMedidaCompra.Name = "OpnMedidaCompra"
        Me.OpnMedidaCompra.Size = New System.Drawing.Size(120, 16)
        Me.OpnMedidaCompra.TabIndex = 7
        Me.OpnMedidaCompra.Text = "U. medida c&ompra"
        '
        'OpnMedidaVenta
        '
        Me.OpnMedidaVenta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnMedidaVenta.Location = New System.Drawing.Point(8, 24)
        Me.OpnMedidaVenta.Name = "OpnMedidaVenta"
        Me.OpnMedidaVenta.Size = New System.Drawing.Size(120, 16)
        Me.OpnMedidaVenta.TabIndex = 6
        Me.OpnMedidaVenta.Text = "U. medida &venta"
        '
        'ETiquetaComentarioImpresion
        '
        Me.ETiquetaComentarioImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ETiquetaComentarioImpresion.AutoSize = True
        Me.ETiquetaComentarioImpresion.Location = New System.Drawing.Point(328, 72)
        Me.ETiquetaComentarioImpresion.Name = "ETiquetaComentarioImpresion"
        Me.ETiquetaComentarioImpresion.Size = New System.Drawing.Size(148, 16)
        Me.ETiquetaComentarioImpresion.TabIndex = 156
        Me.ETiquetaComentarioImpresion.Text = "Si está configurado imprimir."
        '
        'TexReferencia
        '
        Me.TexReferencia.Location = New System.Drawing.Point(256, 184)
        Me.TexReferencia.MaxLength = 3
        Me.TexReferencia.Name = "TexReferencia"
        Me.TexReferencia.Size = New System.Drawing.Size(48, 20)
        Me.TexReferencia.TabIndex = 9
        Me.TexReferencia.Text = ""
        '
        'EqtReferencia
        '
        Me.EqtReferencia.AutoSize = True
        Me.EqtReferencia.Location = New System.Drawing.Point(168, 184)
        Me.EqtReferencia.Name = "EqtReferencia"
        Me.EqtReferencia.Size = New System.Drawing.Size(84, 16)
        Me.EqtReferencia.TabIndex = 150
        Me.EqtReferencia.Text = "Referencia (R) :"
        '
        'TexCopia
        '
        Me.TexCopia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCopia.Location = New System.Drawing.Point(224, 72)
        Me.TexCopia.Name = "TexCopia"
        Me.TexCopia.Size = New System.Drawing.Size(96, 20)
        Me.TexCopia.TabIndex = 3
        Me.TexCopia.Text = "1"
        Me.TexCopia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtCopia
        '
        Me.EqtCopia.AutoSize = True
        Me.EqtCopia.Location = New System.Drawing.Point(16, 72)
        Me.EqtCopia.Name = "EqtCopia"
        Me.EqtCopia.Size = New System.Drawing.Size(102, 16)
        Me.EqtCopia.TabIndex = 148
        Me.EqtCopia.Text = "Número de copias :"
        '
        'DisImpuesto
        '
        Me.DisImpuesto.Controls.Add(Me.OpnIncluido)
        Me.DisImpuesto.Controls.Add(Me.OpnDescriminado)
        Me.DisImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpuesto.Location = New System.Drawing.Point(16, 136)
        Me.DisImpuesto.Name = "DisImpuesto"
        Me.DisImpuesto.Size = New System.Drawing.Size(136, 72)
        Me.DisImpuesto.TabIndex = 147
        Me.DisImpuesto.TabStop = False
        Me.DisImpuesto.Text = "Configuración impositiva"
        '
        'OpnIncluido
        '
        Me.OpnIncluido.Enabled = False
        Me.OpnIncluido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnIncluido.Location = New System.Drawing.Point(8, 48)
        Me.OpnIncluido.Name = "OpnIncluido"
        Me.OpnIncluido.Size = New System.Drawing.Size(120, 16)
        Me.OpnIncluido.TabIndex = 7
        Me.OpnIncluido.Text = "&Incluido"
        '
        'OpnDescriminado
        '
        Me.OpnDescriminado.Enabled = False
        Me.OpnDescriminado.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnDescriminado.Location = New System.Drawing.Point(8, 24)
        Me.OpnDescriminado.Name = "OpnDescriminado"
        Me.OpnDescriminado.Size = New System.Drawing.Size(120, 16)
        Me.OpnDescriminado.TabIndex = 6
        Me.OpnDescriminado.Text = "&Discriminado"
        '
        'CheckConTransporte
        '
        Me.CheckConTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConTransporte.Location = New System.Drawing.Point(200, 104)
        Me.CheckConTransporte.Name = "CheckConTransporte"
        Me.CheckConTransporte.Size = New System.Drawing.Size(120, 16)
        Me.CheckConTransporte.TabIndex = 4
        Me.CheckConTransporte.Text = "In&dicar transporte"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 248)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 145
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 264)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(456, 20)
        Me.TexObservacion.TabIndex = 10
        Me.TexObservacion.Text = ""
        '
        'CheckConCtaCompra
        '
        Me.CheckConCtaCompra.Enabled = False
        Me.CheckConCtaCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConCtaCompra.Location = New System.Drawing.Point(344, 104)
        Me.CheckConCtaCompra.Name = "CheckConCtaCompra"
        Me.CheckConCtaCompra.Size = New System.Drawing.Size(128, 16)
        Me.CheckConCtaCompra.TabIndex = 5
        Me.CheckConCtaCompra.Text = "Co&n Cta. compras"
        '
        'EqtLetra
        '
        Me.EqtLetra.AutoSize = True
        Me.EqtLetra.Location = New System.Drawing.Point(184, 144)
        Me.EqtLetra.Name = "EqtLetra"
        Me.EqtLetra.Size = New System.Drawing.Size(36, 16)
        Me.EqtLetra.TabIndex = 140
        Me.EqtLetra.Text = "Letra :"
        '
        'CmbLetra
        '
        Me.CmbLetra.Items.AddRange(New Object() {"Sin", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"})
        Me.CmbLetra.Location = New System.Drawing.Point(256, 144)
        Me.CmbLetra.Name = "CmbLetra"
        Me.CmbLetra.Size = New System.Drawing.Size(48, 21)
        Me.CmbLetra.TabIndex = 8
        '
        'CheckValorizable
        '
        Me.CheckValorizable.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckValorizable.Location = New System.Drawing.Point(16, 104)
        Me.CheckValorizable.Name = "CheckValorizable"
        Me.CheckValorizable.Size = New System.Drawing.Size(80, 16)
        Me.CheckValorizable.TabIndex = 3
        Me.CheckValorizable.Text = "&Valorizable"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(224, 8)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.Size = New System.Drawing.Size(248, 20)
        Me.TexNombre.TabIndex = 1
        Me.TexNombre.Text = ""
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 8)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(201, 16)
        Me.EqtNombre.TabIndex = 136
        Me.EqtNombre.Text = "Nombre comprobante de producto (R) :"
        '
        'OrejaCPCuenta
        '
        Me.OrejaCPCuenta.Controls.Add(Me.DisComentario)
        Me.OrejaCPCuenta.Controls.Add(Me.DisImpresoras)
        Me.OrejaCPCuenta.Controls.Add(Me.DisDeduccion)
        Me.OrejaCPCuenta.Controls.Add(Me.DisImpresión)
        Me.OrejaCPCuenta.Controls.Add(Me.DisExistencia)
        Me.OrejaCPCuenta.Controls.Add(Me.DisDeducible)
        Me.OrejaCPCuenta.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCPCuenta.Name = "OrejaCPCuenta"
        Me.OrejaCPCuenta.Size = New System.Drawing.Size(496, 294)
        Me.OrejaCPCuenta.TabIndex = 1
        Me.OrejaCPCuenta.Text = "Datos de cuenta"
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(16, 112)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(472, 64)
        Me.DisComentario.TabIndex = 232
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(456, 40)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Deducción de Cta. Cte. establece si es un crédito, débito, o no se imputa en cuen" & _
        "ta corriente. Configuración deducción indica si los movimientos de cta cte y/o e" & _
        "xistencia se realizan sobre los clientes o proveedores."
        '
        'DisImpresoras
        '
        Me.DisImpresoras.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisImpresoras.Controls.Add(Me.CmbPuertoCOM)
        Me.DisImpresoras.Controls.Add(Me.EqtPuertoCOM)
        Me.DisImpresoras.Controls.Add(Me.OpnImpresora)
        Me.DisImpresoras.Controls.Add(Me.OpnFiscal)
        Me.DisImpresoras.Controls.Add(Me.CheckPrevisualizar)
        Me.DisImpresoras.Controls.Add(Me.CmbImpresora)
        Me.DisImpresoras.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpresoras.Location = New System.Drawing.Point(160, 184)
        Me.DisImpresoras.Name = "DisImpresoras"
        Me.DisImpresoras.Size = New System.Drawing.Size(328, 96)
        Me.DisImpresoras.TabIndex = 139
        Me.DisImpresoras.TabStop = False
        Me.DisImpresoras.Text = "Configuración tipo impresoras"
        '
        'CmbPuertoCOM
        '
        Me.CmbPuertoCOM.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbPuertoCOM.Enabled = False
        Me.CmbPuertoCOM.ItemHeight = 13
        Me.CmbPuertoCOM.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.CmbPuertoCOM.Location = New System.Drawing.Point(216, 64)
        Me.CmbPuertoCOM.Name = "CmbPuertoCOM"
        Me.CmbPuertoCOM.Size = New System.Drawing.Size(56, 20)
        Me.CmbPuertoCOM.TabIndex = 237
        '
        'EqtPuertoCOM
        '
        Me.EqtPuertoCOM.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtPuertoCOM.AutoSize = True
        Me.EqtPuertoCOM.Location = New System.Drawing.Point(216, 40)
        Me.EqtPuertoCOM.Name = "EqtPuertoCOM"
        Me.EqtPuertoCOM.Size = New System.Drawing.Size(101, 16)
        Me.EqtPuertoCOM.TabIndex = 236
        Me.EqtPuertoCOM.Text = "Puerto serie COM :"
        '
        'OpnImpresora
        '
        Me.OpnImpresora.Checked = True
        Me.OpnImpresora.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnImpresora.Location = New System.Drawing.Point(20, 16)
        Me.OpnImpresora.Name = "OpnImpresora"
        Me.OpnImpresora.Size = New System.Drawing.Size(136, 16)
        Me.OpnImpresora.TabIndex = 235
        Me.OpnImpresora.TabStop = True
        Me.OpnImpresora.Text = "&Impresora &convencional"
        '
        'OpnFiscal
        '
        Me.OpnFiscal.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnFiscal.Location = New System.Drawing.Point(200, 16)
        Me.OpnFiscal.Name = "OpnFiscal"
        Me.OpnFiscal.Size = New System.Drawing.Size(96, 16)
        Me.OpnFiscal.TabIndex = 234
        Me.OpnFiscal.Text = "Impresora &fiscal"
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(32, 40)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(144, 16)
        Me.CheckPrevisualizar.TabIndex = 162
        Me.CheckPrevisualizar.Text = "&Previsualizar impresión"
        '
        'CmbImpresora
        '
        Me.CmbImpresora.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpresora.Location = New System.Drawing.Point(16, 64)
        Me.CmbImpresora.Name = "CmbImpresora"
        Me.CmbImpresora.Size = New System.Drawing.Size(184, 21)
        Me.CmbImpresora.TabIndex = 25
        '
        'DisDeduccion
        '
        Me.DisDeduccion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisDeduccion.Controls.Add(Me.OpnCtaCteNo)
        Me.DisDeduccion.Controls.Add(Me.OpnCtaCteCredito)
        Me.DisDeduccion.Controls.Add(Me.OpnCtaCteDebito)
        Me.DisDeduccion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisDeduccion.Location = New System.Drawing.Point(184, 8)
        Me.DisDeduccion.Name = "DisDeduccion"
        Me.DisDeduccion.Size = New System.Drawing.Size(144, 96)
        Me.DisDeduccion.TabIndex = 138
        Me.DisDeduccion.TabStop = False
        Me.DisDeduccion.Text = "Deducción de Cta. Cte."
        '
        'OpnCtaCteNo
        '
        Me.OpnCtaCteNo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnCtaCteNo.Location = New System.Drawing.Point(16, 24)
        Me.OpnCtaCteNo.Name = "OpnCtaCteNo"
        Me.OpnCtaCteNo.Size = New System.Drawing.Size(112, 16)
        Me.OpnCtaCteNo.TabIndex = 14
        Me.OpnCtaCteNo.Text = "&No cuenta"
        '
        'OpnCtaCteCredito
        '
        Me.OpnCtaCteCredito.Enabled = False
        Me.OpnCtaCteCredito.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnCtaCteCredito.Location = New System.Drawing.Point(16, 72)
        Me.OpnCtaCteCredito.Name = "OpnCtaCteCredito"
        Me.OpnCtaCteCredito.Size = New System.Drawing.Size(112, 16)
        Me.OpnCtaCteCredito.TabIndex = 16
        Me.OpnCtaCteCredito.Text = "&Crédito"
        '
        'OpnCtaCteDebito
        '
        Me.OpnCtaCteDebito.Enabled = False
        Me.OpnCtaCteDebito.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnCtaCteDebito.Location = New System.Drawing.Point(16, 48)
        Me.OpnCtaCteDebito.Name = "OpnCtaCteDebito"
        Me.OpnCtaCteDebito.Size = New System.Drawing.Size(112, 16)
        Me.OpnCtaCteDebito.TabIndex = 15
        Me.OpnCtaCteDebito.Text = "&Débito"
        '
        'DisImpresión
        '
        Me.DisImpresión.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DisImpresión.Controls.Add(Me.OpnPregunta)
        Me.DisImpresión.Controls.Add(Me.OpnImprime)
        Me.DisImpresión.Controls.Add(Me.OpnNoImprime)
        Me.DisImpresión.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpresión.Location = New System.Drawing.Point(16, 184)
        Me.DisImpresión.Name = "DisImpresión"
        Me.DisImpresión.Size = New System.Drawing.Size(136, 96)
        Me.DisImpresión.TabIndex = 137
        Me.DisImpresión.TabStop = False
        Me.DisImpresión.Text = "Configuración impresión"
        '
        'OpnPregunta
        '
        Me.OpnPregunta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnPregunta.Location = New System.Drawing.Point(16, 72)
        Me.OpnPregunta.Name = "OpnPregunta"
        Me.OpnPregunta.Size = New System.Drawing.Size(112, 16)
        Me.OpnPregunta.TabIndex = 22
        Me.OpnPregunta.Text = "&Pregunta"
        '
        'OpnImprime
        '
        Me.OpnImprime.Checked = True
        Me.OpnImprime.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnImprime.Location = New System.Drawing.Point(16, 48)
        Me.OpnImprime.Name = "OpnImprime"
        Me.OpnImprime.Size = New System.Drawing.Size(112, 16)
        Me.OpnImprime.TabIndex = 21
        Me.OpnImprime.TabStop = True
        Me.OpnImprime.Text = "I&mprime"
        '
        'OpnNoImprime
        '
        Me.OpnNoImprime.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnNoImprime.Location = New System.Drawing.Point(16, 24)
        Me.OpnNoImprime.Name = "OpnNoImprime"
        Me.OpnNoImprime.Size = New System.Drawing.Size(112, 16)
        Me.OpnNoImprime.TabIndex = 20
        Me.OpnNoImprime.Text = "&No imprime"
        '
        'DisExistencia
        '
        Me.DisExistencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisExistencia.Controls.Add(Me.OpnExistenciaSuma)
        Me.DisExistencia.Controls.Add(Me.OpnExistenciaResta)
        Me.DisExistencia.Controls.Add(Me.OpnExistenciaNo)
        Me.DisExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisExistencia.Location = New System.Drawing.Point(344, 8)
        Me.DisExistencia.Name = "DisExistencia"
        Me.DisExistencia.Size = New System.Drawing.Size(144, 96)
        Me.DisExistencia.TabIndex = 136
        Me.DisExistencia.TabStop = False
        Me.DisExistencia.Text = "Configuración existencia"
        '
        'OpnExistenciaSuma
        '
        Me.OpnExistenciaSuma.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpnExistenciaSuma.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnExistenciaSuma.Location = New System.Drawing.Point(16, 72)
        Me.OpnExistenciaSuma.Name = "OpnExistenciaSuma"
        Me.OpnExistenciaSuma.Size = New System.Drawing.Size(120, 16)
        Me.OpnExistenciaSuma.TabIndex = 19
        Me.OpnExistenciaSuma.Text = "Sum&a"
        '
        'OpnExistenciaResta
        '
        Me.OpnExistenciaResta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpnExistenciaResta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnExistenciaResta.Location = New System.Drawing.Point(16, 48)
        Me.OpnExistenciaResta.Name = "OpnExistenciaResta"
        Me.OpnExistenciaResta.Size = New System.Drawing.Size(120, 16)
        Me.OpnExistenciaResta.TabIndex = 18
        Me.OpnExistenciaResta.Text = "&Resta"
        '
        'OpnExistenciaNo
        '
        Me.OpnExistenciaNo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpnExistenciaNo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnExistenciaNo.Location = New System.Drawing.Point(16, 24)
        Me.OpnExistenciaNo.Name = "OpnExistenciaNo"
        Me.OpnExistenciaNo.Size = New System.Drawing.Size(120, 16)
        Me.OpnExistenciaNo.TabIndex = 17
        Me.OpnExistenciaNo.Text = "&No cuenta"
        '
        'DisDeducible
        '
        Me.DisDeducible.Controls.Add(Me.OpnProveedor)
        Me.DisDeducible.Controls.Add(Me.OpnCliente)
        Me.DisDeducible.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisDeducible.Location = New System.Drawing.Point(16, 8)
        Me.DisDeducible.Name = "DisDeducible"
        Me.DisDeducible.Size = New System.Drawing.Size(152, 96)
        Me.DisDeducible.TabIndex = 135
        Me.DisDeducible.TabStop = False
        Me.DisDeducible.Text = "Configuración deducción (R)"
        '
        'OpnProveedor
        '
        Me.OpnProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnProveedor.Location = New System.Drawing.Point(16, 56)
        Me.OpnProveedor.Name = "OpnProveedor"
        Me.OpnProveedor.Size = New System.Drawing.Size(112, 16)
        Me.OpnProveedor.TabIndex = 13
        Me.OpnProveedor.Text = "Pro&veedor"
        '
        'OpnCliente
        '
        Me.OpnCliente.Checked = True
        Me.OpnCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnCliente.Location = New System.Drawing.Point(16, 32)
        Me.OpnCliente.Name = "OpnCliente"
        Me.OpnCliente.Size = New System.Drawing.Size(112, 16)
        Me.OpnCliente.TabIndex = 12
        Me.OpnCliente.TabStop = True
        Me.OpnCliente.Text = "Clie&nte"
        '
        'OrejaCPImpuesto
        '
        Me.OrejaCPImpuesto.Controls.Add(Me.DisValorImpuesto)
        Me.OrejaCPImpuesto.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCPImpuesto.Name = "OrejaCPImpuesto"
        Me.OrejaCPImpuesto.Size = New System.Drawing.Size(496, 294)
        Me.OrejaCPImpuesto.TabIndex = 2
        Me.OrejaCPImpuesto.Text = "Condición de impuestos"
        '
        'DisValorImpuesto
        '
        Me.DisValorImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValorImpuesto.Controls.Add(Me.BtnModificarImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.BtnEnlazarImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.BtnEliminarImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.EqtUsuarioImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.TexUsuarioImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.BtnImpuestoRapido)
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
        Me.DisValorImpuesto.Size = New System.Drawing.Size(456, 256)
        Me.DisValorImpuesto.TabIndex = 122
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
        Me.BtnModificarImpuesto.TabIndex = 31
        Me.BtnModificarImpuesto.Text = "&Modificar impuesto"
        '
        'BtnEnlazarImpuesto
        '
        Me.BtnEnlazarImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEnlazarImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEnlazarImpuesto.Location = New System.Drawing.Point(352, 16)
        Me.BtnEnlazarImpuesto.Name = "BtnEnlazarImpuesto"
        Me.BtnEnlazarImpuesto.Size = New System.Drawing.Size(96, 24)
        Me.BtnEnlazarImpuesto.TabIndex = 30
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
        Me.BtnEliminarImpuesto.TabIndex = 32
        Me.BtnEliminarImpuesto.Text = "&Eliminar impuesto"
        '
        'EqtUsuarioImpuesto
        '
        Me.EqtUsuarioImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuarioImpuesto.AutoSize = True
        Me.EqtUsuarioImpuesto.Location = New System.Drawing.Point(16, 224)
        Me.EqtUsuarioImpuesto.Name = "EqtUsuarioImpuesto"
        Me.EqtUsuarioImpuesto.Size = New System.Drawing.Size(177, 16)
        Me.EqtUsuarioImpuesto.TabIndex = 186
        Me.EqtUsuarioImpuesto.Text = "Ultimo usuario modificó impuesto :"
        '
        'TexUsuarioImpuesto
        '
        Me.TexUsuarioImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuarioImpuesto.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuarioImpuesto.Location = New System.Drawing.Point(216, 224)
        Me.TexUsuarioImpuesto.Name = "TexUsuarioImpuesto"
        Me.TexUsuarioImpuesto.Size = New System.Drawing.Size(224, 20)
        Me.TexUsuarioImpuesto.TabIndex = 185
        Me.TexUsuarioImpuesto.Text = ""
        '
        'BtnImpuestoRapido
        '
        Me.BtnImpuestoRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImpuestoRapido.Location = New System.Drawing.Point(128, 24)
        Me.BtnImpuestoRapido.Name = "BtnImpuestoRapido"
        Me.BtnImpuestoRapido.Size = New System.Drawing.Size(24, 24)
        Me.BtnImpuestoRapido.TabIndex = 28
        Me.BtnImpuestoRapido.Text = ">"
        '
        'TexValorTipo
        '
        Me.TexValorTipo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValorTipo.BackColor = System.Drawing.SystemColors.Control
        Me.TexValorTipo.Location = New System.Drawing.Point(296, 56)
        Me.TexValorTipo.Name = "TexValorTipo"
        Me.TexValorTipo.Size = New System.Drawing.Size(48, 20)
        Me.TexValorTipo.TabIndex = 123
        Me.TexValorTipo.Text = ""
        '
        'TexValor
        '
        Me.TexValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValor.Location = New System.Drawing.Point(160, 56)
        Me.TexValor.Name = "TexValor"
        Me.TexValor.Size = New System.Drawing.Size(120, 20)
        Me.TexValor.TabIndex = 29
        Me.TexValor.Text = ""
        Me.TexValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtValor
        '
        Me.EqtValor.AutoSize = True
        Me.EqtValor.Location = New System.Drawing.Point(8, 56)
        Me.EqtValor.Name = "EqtValor"
        Me.EqtValor.Size = New System.Drawing.Size(91, 16)
        Me.EqtValor.TabIndex = 81
        Me.EqtValor.Text = "Valor a registrar :"
        '
        'EqtValorImpuesto
        '
        Me.EqtValorImpuesto.AutoSize = True
        Me.EqtValorImpuesto.Location = New System.Drawing.Point(8, 24)
        Me.EqtValorImpuesto.Name = "EqtValorImpuesto"
        Me.EqtValorImpuesto.Size = New System.Drawing.Size(109, 16)
        Me.EqtValorImpuesto.TabIndex = 70
        Me.EqtValorImpuesto.Text = "Selección impuesto :"
        '
        'CmbImpuesto
        '
        Me.CmbImpuesto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpuesto.Location = New System.Drawing.Point(160, 24)
        Me.CmbImpuesto.Name = "CmbImpuesto"
        Me.CmbImpuesto.Size = New System.Drawing.Size(184, 20)
        Me.CmbImpuesto.Sorted = True
        Me.CmbImpuesto.TabIndex = 27
        '
        'EqtImpuesto
        '
        Me.EqtImpuesto.AutoSize = True
        Me.EqtImpuesto.Location = New System.Drawing.Point(16, 96)
        Me.EqtImpuesto.Name = "EqtImpuesto"
        Me.EqtImpuesto.Size = New System.Drawing.Size(198, 16)
        Me.EqtImpuesto.TabIndex = 68
        Me.EqtImpuesto.Text = "Impuestos enlazados al comprobante :"
        '
        'TblImpuesto
        '
        Me.TblImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblImpuesto.Location = New System.Drawing.Point(8, 112)
        Me.TblImpuesto.Name = "TblImpuesto"
        Me.TblImpuesto.Size = New System.Drawing.Size(432, 96)
        Me.TblImpuesto.TabIndex = 33
        Me.TblImpuesto.View = System.Windows.Forms.View.Details
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 376)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 144
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(208, 376)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TexUsuario.TabIndex = 143
        Me.TexUsuario.Text = ""
        '
        'NComprobanteProducto
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(656, 406)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtSeleccionComprobante)
        Me.Controls.Add(Me.OrejaCP)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.CmbComprobante)
        Me.Name = "NComprobanteProducto"
        Me.Text = "Nuevo/Modificar/Eliminar configuración comprobante de producto"
        Me.OrejaCP.ResumeLayout(False)
        Me.OrejaCPDato.ResumeLayout(False)
        Me.DisMedida.ResumeLayout(False)
        Me.DisImpuesto.ResumeLayout(False)
        Me.OrejaCPCuenta.ResumeLayout(False)
        Me.DisComentario.ResumeLayout(False)
        Me.DisImpresoras.ResumeLayout(False)
        Me.DisDeduccion.ResumeLayout(False)
        Me.DisImpresión.ResumeLayout(False)
        Me.DisExistencia.ResumeLayout(False)
        Me.DisDeducible.ResumeLayout(False)
        Me.OrejaCPImpuesto.ResumeLayout(False)
        Me.DisValorImpuesto.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionComprobanteProducto As String
  Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean
  Dim DatosNoGuardadosImpuestos As Boolean

  Const Porcentaje As String = "%"
  Const Absoluto As String = "Abs"

  Private Sub NComprobanteProducto_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    e.Cancel = True
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron, evitar salida si guarda cambios
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then Exit Sub
    End If
    Me.Visible = False
    frmMaestro.BtnNComprobanteProducto.Enabled = True
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(10).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    SubLimpiarTex()
  End Sub

  Private Sub NComprobanteProducto_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "PENS03")
    SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
    ' Manejo de datos combinada
    CambioInterno = False
    SeleccionComprobanteProducto = ""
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

  Private Sub TexCopia_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexCopia.KeyPress
    SubCondicionNumeroEntero(TexCopia, e.KeyChar)
  End Sub

  Private Sub NComprobanteProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto")
      SubAbrirTblBD2("SELECT * FROM VImpuesto")
      ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
      '' Limpiar controles
      'SubLimpiarTex()
      ' combinada comprobante de producto
      CmbComprobante.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbComprobante.Items.Add(FTbl("NombreComprobanteProducto").ToString)
      Next
      ' combinada impuesto
      CmbImpuesto.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        CmbImpuesto.Items.Add(FTbl2("NombreImpuesto").ToString)
      Next
      If SeleccionComprobanteProducto <> "" Then
        CambioInterno = True
        CmbComprobante.Text = SeleccionComprobanteProducto
        CambioInterno = False
      End If
      ' inicialización
      DatosNoGuardados = False
      DatosNoGuardadosImpuestos = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
    Dim Ciclo As Int32
    Dim Fila As Int32
    Dim Continuar As Boolean = True
    Try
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
          SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
          SubAbrirTblBD2("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' visualizar datos
          TexNombre.Text = FTbl("NombreComprobanteProducto").ToString
          TexReferencia.Text = FTbl("Referencia").ToString
          TexTitulo.Text = FTbl("Titulo").ToString
          TexCopia.Text = FTbl("Copias").ToString
          If CBool(FTbl("Valorizable").ToString) Then
            CheckValorizable.Checked = True
          Else
            CheckValorizable.Checked = False
          End If
          If CBool(FTbl("ConTransporte").ToString) Then
            CheckConTransporte.Checked = True
          Else
            CheckConTransporte.Checked = False
          End If
          If CBool(FTbl("ConCtaCompra").ToString) Then
            CheckConCtaCompra.Checked = True
          Else
            CheckConCtaCompra.Checked = False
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
          CmbLetra.Text = FTbl("Letra").ToString
          If CBool(FTbl("Descriminado").ToString) Then
            OpnDescriminado.Checked = True
          Else
            OpnIncluido.Checked = True
          End If
          If CBool(FTbl("MedidaVenta").ToString) Then
            OpnMedidaVenta.Checked = True
          Else
            OpnMedidaCompra.Checked = True
          End If
          If FTbl("ConfiguracionDeduccion").ToString = "Cliente" Then
            OpnCliente.Checked = True
          ElseIf FTbl("ConfiguracionDeduccion").ToString = "Proveedor" Then
            OpnProveedor.Checked = True
          End If
          If FTbl("ConfiguracionExistencia").ToString = "Suma" Then
            OpnExistenciaSuma.Checked = True
          ElseIf FTbl("ConfiguracionExistencia").ToString = "Resta" Then
            OpnExistenciaResta.Checked = True
          ElseIf FTbl("ConfiguracionExistencia").ToString = "No cuenta" Then
            OpnExistenciaNo.Checked = True
          End If
          If FTbl("DeduccionCtaCte").ToString = "Credito" Then
            OpnCtaCteCredito.Checked = True
          ElseIf FTbl("DeduccionCtaCte").ToString = "Debito" Then
            OpnCtaCteDebito.Checked = True
          ElseIf FTbl("DeduccionCtaCte").ToString = "No cuenta" Then
            OpnCtaCteNo.Checked = True
          End If
          If FTbl("ConfiguracionImpresion").ToString = "No imprime" Then
            OpnNoImprime.Checked = True
          ElseIf FTbl("ConfiguracionImpresion").ToString = "Imprime" Then
            OpnImprime.Checked = True
          ElseIf FTbl("ConfiguracionImpresion").ToString = "Pregunta" Then
            OpnPregunta.Checked = True
          End If
          If FTbl("ConfiguracionImpresora").ToString = "Impresora convencional" Then
            OpnImpresora.Checked = True
          ElseIf FTbl("ConfiguracionImpresora").ToString = "Impresora fiscal" Then
            OpnFiscal.Checked = True
          End If
          CmbImpresora.Text = FTbl("TipoImpresora").ToString
          CmbPuertoCOM.Text = FTbl("ImpresoraFiscalCOM").ToString
          CheckPrevisualizar.Checked = CBool(FTbl("ConPrevisualizar").ToString)
          TexObservacion.Text = FTbl("Observacion").ToString
          TexUsuario.Text = FTbl("Usuario").ToString
          ' ATENCION: Ingresar impuestos incluidos: HECHO
          ' Borrar tabla impuestos
          TblImpuesto.Clear()
          ' Inicializar lista
          SubColumnasTblImpuesto()
          ' Ingresar impuestos del comprobante de producto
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
          DatosNoGuardadosImpuestos = False
          ' Llevar foco a caja de texto
          TexNombre.Focus()
          Cursor = Cursors.Default
        End If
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
      SeleccionComprobanteProducto = CmbComprobante.Text
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.OrejaCPDato.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    For Each c As RadioButton In Me.DisDeduccion.Controls
      If TypeOf c Is RadioButton Then c.Checked = False
    Next
    For Each c As RadioButton In Me.DisExistencia.Controls
      If TypeOf c Is RadioButton Then c.Checked = False
    Next
    For Each c As RadioButton In Me.DisImpresión.Controls
      If TypeOf c Is RadioButton Then c.Checked = False
    Next
    OpnCliente.Checked = False
    OpnProveedor.Checked = False
    OpnImpresora.Checked = False
    OpnFiscal.Checked = False
    TblImpuesto.Items.Clear()
    OpnMedidaVenta.Checked = False
    OpnMedidaCompra.Checked = False
    CheckValorizable.Checked = False
    CheckConCtaCompra.Checked = False
    CheckConTransporte.Checked = False
    CheckConNumeracionRepetida.Checked = False
    CmbLetra.Text = ""
    CmbImpresora.Text = ""
    CmbPuertoCOM.Text = ""
    CmbImpuesto.Text = ""
    TexUsuario.Text = ""
    TexUsuarioImpuesto.Text = ""
    TexValor.Text = ""
    TexValorTipo.Text = ""
  End Sub

  Private Sub TexCopia_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCopia.TextChanged
    DatosNoGuardados = True
    If TexCopia.Text = "" Or TexCopia.Text = "0" Then TexCopia.Text = "1"
  End Sub

  Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnIncluido_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnIncluido.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnDescriminado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnDescriminado.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub ChcTransporte_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckConTransporte.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub ChcCuentaCompra_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckConCtaCompra.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub ChcValorizable_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckValorizable.CheckedChanged
    DatosNoGuardados = True
    ' ATENCION: ESTOS CONTROLES SE DEBERIAN ACTIVAR SI CTA CTE NO ESTA NO CUENTA
    '           EL TEMA ES QUE SE GENERA UNA TRABA Y LUEGO DE UNA COMBINACION NO SE ACTIVAN MAS
    If CheckValorizable.Checked Then
      CheckConImputarProducto.Enabled = True
      OpnCtaCteCredito.Enabled = True
      OpnCtaCteDebito.Enabled = True
      OpnDescriminado.Enabled = True
      OpnIncluido.Enabled = True
      If OpnProveedor.Checked Then
        CheckConCtaCompra.Enabled = True
      Else
        CheckConCtaCompra.Enabled = False
        CheckConCtaCompra.Checked = False
      End If
    Else
      CheckConImputarProducto.Enabled = False
      OpnCtaCteCredito.Enabled = False
      OpnCtaCteDebito.Enabled = False
      CheckConImputarProducto.Checked = False
      OpnCtaCteCredito.Checked = False
      OpnCtaCteDebito.Checked = False
      OpnDescriminado.Enabled = False
      OpnIncluido.Enabled = False
      CheckConCtaCompra.Enabled = False
      OpnCliente.Checked = False
      OpnProveedor.Checked = False
      OpnDescriminado.Checked = False
      OpnIncluido.Checked = False
      CheckConCtaCompra.Checked = False
    End If
  End Sub

  Private Sub CmbLetra_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbLetra.SelectedIndexChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexReferencia_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexReferencia.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnNoImprime_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnNoImprime.CheckedChanged
    DatosNoGuardados = True
    If OpnNoImprime.Checked Then
      TexCopia.ReadOnly = True
      OpnImpresora.Enabled = False
      OpnFiscal.Enabled = False
      OpnImpresora.Checked = False
      OpnFiscal.Checked = False
      CmbImpresora.Enabled = False
      CmbImpresora.Items.Clear()
      CmbPuertoCOM.Enabled = False
      EqtPuertoCOM.Enabled = False
      CheckPrevisualizar.Enabled = False
    Else
      TexCopia.ReadOnly = False
      OpnImpresora.Enabled = True
      OpnImpresora.Checked = True
      OpnFiscal.Enabled = True
      CmbImpresora.Enabled = True
      CheckPrevisualizar.Enabled = True
    End If
  End Sub

  Private Sub OpnImprime_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnImprime.CheckedChanged
    SubManejoControlTipoImpresora(OpnImprime)
  End Sub

  Private Sub OpnPregunta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnPregunta.CheckedChanged
    SubManejoControlTipoImpresora(OpnPregunta)
  End Sub

  Private Sub SubManejoControlTipoImpresora(ByVal ControlOpn As RadioButton)
    DatosNoGuardados = True
    If ControlOpn.Checked Then
      TexCopia.ReadOnly = False
      OpnImpresora.Enabled = True
      OpnImpresora.Checked = True
      OpnFiscal.Enabled = True
      CmbImpresora.Enabled = True
      CheckPrevisualizar.Enabled = True
    Else
      TexCopia.ReadOnly = True
      OpnImpresora.Enabled = False
      OpnFiscal.Enabled = False
      OpnImpresora.Checked = False
      OpnFiscal.Checked = False
      CmbImpresora.Enabled = False
      CmbImpresora.Items.Clear()
      CmbPuertoCOM.Enabled = False
      EqtPuertoCOM.Enabled = False
      CheckPrevisualizar.Enabled = False
    End If
  End Sub

  Private Sub OpnCtaCteResta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnCtaCteDebito.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnCtaCteSuma_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnCtaCteCredito.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnCtaCteNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnCtaCteNo.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnDeducibleCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnCliente.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnProveedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnProveedor.CheckedChanged
    DatosNoGuardados = True
    ' Si está seleccionado, activar cuenta compras en caso de ser valorizable
    If OpnProveedor.Checked Then
      'If CheckValorizable.Checked Then
      'CheckConCtaCompra.Enabled = True
      'Else
      'CheckConCtaCompra.Enabled = False
      'End If
      CheckConCtaCompra.Enabled = CheckValorizable.Checked
    Else
      CheckConCtaCompra.Enabled = False
    End If
  End Sub

  Private Sub OpnExistenciaNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnExistenciaNo.CheckedChanged
    DatosNoGuardados = True
    ' ATENCION: QUE NO EXISTE SUJETO ES UN ERROR CONCEPTUAL
    'If OpnCtaCteNo.Checked And OpnExistenciaNo.Checked Then
    'OpnCliente.Enabled = False
    'OpnProveedor.Enabled = False
    'Else
    'OpnCliente.Enabled = True
    'OpnProveedor.Enabled = True
    'End If
  End Sub

  Private Sub OpnExistenciaResta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnExistenciaResta.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnExistenciaSuma_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnExistenciaSuma.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
      If CmbComprobante.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "del comprobante de producto " & StrConv(CmbComprobante.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar registro en pantalla
          SubLimpiarTex()
          ' Borrar el banco en la combinada
          CmbComprobante.Items.Remove(CmbComprobante.Text)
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
          DatosNoGuardadosImpuestos = True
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
        SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto")
        Dim FNTbl As DataRow = TTbl.NewRow()
        ' Si se imprime y no hay una impresora seleccionada no continuar
        If (OpnImprime.Checked Or OpnPregunta.Checked) And (CmbImpresora.Text = "" Or CmbImpresora.Text = "Seleccionar impresora") Then
          MessageBox.Show(CmtNoImpresoraSeleccion, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
          ' Si referencia es SIM no seguir como tampoco su nombre
        ElseIf TexReferencia.Text.ToUpper = SIM Or TexNombre.Text.ToLower = SinImputar Then
          MessageBox.Show(CmtNoRefNombreComprobante, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
          FNTbl("NombreComprobanteProducto") = TexNombre.Text
          FNTbl("Referencia") = TexReferencia.Text
          FNTbl("Titulo") = TexTitulo.Text
          If Not TexCopia.ReadOnly Then
            FNTbl("Copias") = CInt(TexCopia.Text)
          Else
            FNTbl("Copias") = 1
          End If
          'If CheckConTransporte.Checked Then
          'FNTbl("ConTransporte") = True
          'Else
          'FNTbl("ConTransporte") = False
          'End If
          FNTbl("ConTransporte") = CheckConTransporte.Checked
          'If CheckConCtaCompra.Checked Then
          'FNTbl("ConCtaCompra") = True
          'Else
          'FNTbl("ConCtaCompra") = False
          'End If
          FNTbl("ConCtaCompra") = CheckConCtaCompra.Checked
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
          FNTbl("Letra") = CmbLetra.Text
          'If CheckValorizable.Checked Then
          'FNTbl("Valorizable") = True
          'Else
          'FNTbl("Valorizable") = False
          'End If
          FNTbl("Valorizable") = CheckValorizable.Checked
          'If OpnDescriminado.Checked Then
          'FNTbl("Descriminado") = True
          'Else
          'FNTbl("Descriminado") = False
          'End If
          FNTbl("Descriminado") = OpnDescriminado.Checked
          'If OpnMedidaVenta.Checked Then
          'FNTbl("MedidaVenta") = True
          'Else
          'FNTbl("MedidaVenta") = False
          'End If
          FNTbl("MedidaVenta") = OpnMedidaVenta.Checked
          If OpnCliente.Checked Then
            FNTbl("ConfiguracionDeduccion") = "Cliente"
          Else
            FNTbl("ConfiguracionDeduccion") = "Proveedor"
          End If
          If OpnCtaCteCredito.Checked Then
            FNTbl("DeduccionCtaCte") = "Credito"
          ElseIf OpnCtaCteDebito.Checked Then
            FNTbl("DeduccionCtaCte") = "Debito"
          Else
            FNTbl("DeduccionCtaCte") = "No cuenta"
          End If
          If OpnExistenciaSuma.Checked Then
            FNTbl("ConfiguracionExistencia") = "Suma"
          ElseIf OpnExistenciaResta.Checked Then
            FNTbl("ConfiguracionExistencia") = "Resta"
          Else
            FNTbl("ConfiguracionExistencia") = "No cuenta"
          End If
          If OpnNoImprime.Checked Then
            FNTbl("ConfiguracionImpresion") = "No imprime"
            FNTbl("ConfiguracionImpresora") = ""
          ElseIf OpnImprime.Checked Then
            FNTbl("ConfiguracionImpresion") = "Imprime"
            If OpnImpresora.Checked Then
              FNTbl("ConfiguracionImpresora") = "Impresora convencional"
            Else
              FNTbl("ConfiguracionImpresora") = "Impresora fiscal"
            End If
          Else
            FNTbl("ConfiguracionImpresion") = "Pregunta"
            If OpnImpresora.Checked Then
              FNTbl("ConfiguracionImpresora") = "Impresora convencional"
            Else
              FNTbl("ConfiguracionImpresora") = "Impresora fiscal"
            End If
          End If
          FNTbl("TipoImpresora") = CmbImpresora.Text
          FNTbl("ConPrevisualizar") = CheckPrevisualizar.Checked
          FNTbl("ImpresoraFiscalCOM") = CmbPuertoCOM.Text
          FNTbl("Observacion") = TexObservacion.Text
          FNTbl("Usuario") = UsuarioActual

          ' ATENCION: Ver el tema de los impuestos
          ' RESPUESTA: Se hace aparte
          ' nueva fila a la tabla
          TTbl.Rows.Add(FNTbl)
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          MessageBox.Show(CmtCreado, CmtTituloMensaje, _
                              MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Ingresar valor a combinada
          CmbComprobante.Items.Add(TexNombre.Text)
          ' Cambiar el nombre
          CambioInterno = True
          CmbComprobante.Text = TexNombre.Text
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
          Cursor = Cursors.WaitCursor
          ' Abrir tabla
          SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          'If CBool(Err.Number) Then
          'MessageBox.Show(CmtRegistroNoExisteModificar & Err.Description, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Error)
          ' Si referencia es SIM no seguir como también su nombre
          If TexReferencia.Text.ToUpper = SIM Or TexNombre.Text.ToLower = SinImputar Then
            'ElseIf TexReferencia.Text.ToUpper = SIM Or TexNombre.Text.ToLower = SinImputar Then
            MessageBox.Show(CmtNoRefNombreComprobante, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Si se imprime y no hay una impresora seleccionada no continuar
          ElseIf (OpnImprime.Checked Or OpnPregunta.Checked) And (CmbImpresora.Text = "" Or CmbImpresora.Text = "Seleccionar impresora") Then
            MessageBox.Show(CmtNoImpresoraSeleccion, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
          Else
            ' Registrar las modificaciones
            FTbl("NombreComprobanteProducto") = TexNombre.Text
            FTbl("Referencia") = TexReferencia.Text
            FTbl("Titulo") = TexTitulo.Text
            If Not TexCopia.ReadOnly Then
              FTbl("Copias") = CInt(TexCopia.Text)
            Else
              FTbl("Copias") = 1
            End If
            'If CheckConTransporte.Checked Then
            'FTbl("ConTransporte") = True
            'Else
            'FTbl("ConTransporte") = False
            'End If
            FTbl("ConTransporte") = CheckConTransporte.Checked
            'If CheckConImputarProducto.Checked Then
            'FTbl("ConImputarProducto") = True
            'Else
            'FTbl("ConImputarProducto") = False
            'End If
            FTbl("ConImputarProducto") = CheckConImputarProducto.Checked
            'If CheckConCtaCompra.Checked Then
            'FTbl("ConCtaCompra") = True
            'Else
            'FTbl("ConCtaCompra") = False
            'End If
            FTbl("ConCtaCompra") = CheckConCtaCompra.Checked
            'If CheckConNumeracionRepetida.Checked Then
            'FTbl("ConNumeracionRepetida") = True
            'Else
            'FTbl("ConNumeracionRepetida") = False
            'End If
            FTbl("ConNumeracionRepetida") = CheckConNumeracionRepetida.Checked
            FTbl("Letra") = CmbLetra.Text
            'If CheckValorizable.Checked Then
            'FTbl("Valorizable") = True
            'Else
            'FTbl("Valorizable") = False
            'End If
            FTbl("Valorizable") = CheckValorizable.Checked
            'If OpnDescriminado.Checked Then
            'FTbl("Descriminado") = True
            'Else
            'FTbl("Descriminado") = False
            'End If
            FTbl("Descriminado") = OpnDescriminado.Checked
            'If OpnMedidaVenta.Checked Then
            'FTbl("MedidaVenta") = True
            'Else
            'FTbl("MedidaVenta") = False
            'End If
            FTbl("MedidaVenta") = OpnMedidaVenta.Checked
            If OpnCliente.Checked Then
              FTbl("ConfiguracionDeduccion") = "Cliente"
            Else
              FTbl("ConfiguracionDeduccion") = "Proveedor"
            End If
            If OpnExistenciaSuma.Checked Then
              FTbl("ConfiguracionExistencia") = "Suma"
            ElseIf OpnExistenciaResta.Checked Then
              FTbl("ConfiguracionExistencia") = "Resta"
            Else
              FTbl("ConfiguracionExistencia") = "No cuenta"
            End If
            If OpnCtaCteCredito.Checked Then
              FTbl("DeduccionCtaCte") = "Credito"
            ElseIf OpnCtaCteDebito.Checked Then
              FTbl("DeduccionCtaCte") = "Debito"
            Else
              FTbl("DeduccionCtaCte") = "No cuenta"
            End If
            If OpnNoImprime.Checked Then
              FTbl("ConfiguracionImpresion") = "No imprime"
              FTbl("ConfiguracionImpresora") = ""
            ElseIf OpnImprime.Checked Then
              FTbl("ConfiguracionImpresion") = "Imprime"
              If OpnImpresora.Checked Then
                FTbl("ConfiguracionImpresora") = "Impresora convencional"
              Else
                FTbl("ConfiguracionImpresora") = "Impresora fiscal"
              End If
            Else
              FTbl("ConfiguracionImpresion") = "Pregunta"
              If OpnImpresora.Checked Then
                FTbl("ConfiguracionImpresora") = "Impresora convencional"
              Else
                FTbl("ConfiguracionImpresora") = "Impresora fiscal"
              End If
            End If
            FTbl("TipoImpresora") = CmbImpresora.Text
            FTbl("ConPrevisualizar") = CheckPrevisualizar.Checked
            FTbl("ImpresoraFiscalCOM") = CmbPuertoCOM.Text
            FTbl("Observacion") = TexObservacion.Text
            FTbl("Usuario") = UsuarioActual

            ' ATENCION: Ver el tema de los impuestos
            ' RESPUESTA: Los impuestos se registran aparte

            ' datos a base
            BDTbl.Update(TTbl)
            TTbl.AcceptChanges()
            ' Indicar éxito
            MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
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
            End If
            ' Deshabilitar la funcion no guardados
            DatosNoGuardados = False
          End If
          Cursor = Cursors.Default
        End If
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(CmtNoRepetirDatoComprobante & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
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

  Private Sub NComprobanteProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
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

  Private Sub TblImpuesto_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblImpuesto.ColumnClick
    Dim TipoVariable As String
    If e.Column = 2 Then
      TipoVariable = Numerics
    Else
      TipoVariable = Strings
    End If
    SubTablaOrdenarDatos(TblImpuesto, e, TipoVariable, lvwColumnSorter)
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
        End If
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub TblImpuesto_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblImpuesto.SelectedIndexChanged
    Try
      ' Traer el registro y habilitar controles
      If TblImpuesto.SelectedItems.Count > 0 Then
        ' Hay selección
        Cursor = Cursors.WaitCursor
        SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        ' No hubo error, pasar datos a pantalla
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
          SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto")
          Dim FNTbl As DataRow = TTbl.NewRow()
          FNTbl("NombreComprobanteProducto") = TexNombre.Text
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
          MessageBox.Show(CmtCreado, CmtTituloMensaje, _
                              MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' valor a tabla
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
          MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, _
              MessageBoxButtons.OK, MessageBoxIcon.Error)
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
        SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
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
        If MessageBox.Show("¿Desea eliminar en el comprobante " & StrConv(TexNombre.Text, VbStrConv.Uppercase) & " los datos del impuesto " & TblImpuesto.SelectedItems(0).Text & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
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

  Private Sub TexValor_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexValor.TextChanged
    DatosNoGuardadosImpuestos = True
  End Sub

  Private Sub OpnImpresora_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnImpresora.CheckedChanged
    Dim Ciclo As Int32
    DatosNoGuardados = True
    If OpnImpresora.Checked Then
      CmbPuertoCOM.Enabled = False
      EqtPuertoCOM.Enabled = False
      CheckPrevisualizar.Enabled = True
      ' impresoras convencionales instaladas en combinada
      CmbImpresora.Items.Clear()
      CmbImpresora.Items.Add("Seleccionar impresora")
      'For Ciclo = 0 To PrintDocument.PrinterSettings.InstalledPrinters.Count - 1
      'CmbImpresora.Items.Add(PrintDocument.PrinterSettings.InstalledPrinters.Item(Ciclo).ToString)
      'Next
      For Ciclo = 0 To Printing.PrinterSettings.InstalledPrinters.Count - 1
        CmbImpresora.Items.Add(Printing.PrinterSettings.InstalledPrinters.Item(Ciclo).ToString)
      Next
      CmbImpresora.Text = "Seleccionar impresora"
    Else
      CmbPuertoCOM.Enabled = True
      EqtPuertoCOM.Enabled = True
      CheckPrevisualizar.Enabled = False
      ' fiscales en combinada
      CmbImpresora.Items.Clear()
      'CmbImpresora.Items.Add("Seleccionar impresora")
      'CmbImpresora.Text = "Seleccionar impresora"
      ' ATENCION: LA IMPRESORA FISCAL QUEDA PENDIENTE
    End If
  End Sub

  Private Sub CmbImpresora_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpresora.SelectedIndexChanged
    DatosNoGuardados = True
  End Sub

  Private Sub CmbPuertoCOM_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbPuertoCOM.SelectedIndexChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnFiscal_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles OpnFiscal.CheckedChanged
    DatosNoGuardados = True
    If OpnFiscal.Checked Then MessageBox.Show(CmtNoControlFiscal, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
  End Sub

  Private Sub ChcPrevisualizar_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckPrevisualizar.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexReferencia_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexReferencia.KeyPress
    If e.KeyChar >= "a"c And e.KeyChar <= "z"c Then
      ' si no ignoramos esta pulsación, tendremos dos
      e.Handled = True
      ' enviar la nueva tecla
      SendKeys.Send(StrConv(e.KeyChar.ToString, VbStrConv.Uppercase))
    End If
  End Sub

  Private Sub NComprobanteProducto_VisibleChanged(sender As Object, e As System.EventArgs) Handles Me.VisibleChanged
    'CmbImpuesto.Items.Clear()
    'CmbComprobante.Items.Clear()
    TblImpuesto.Items.Clear()
    SubLimpiarTex()
    ' inicialización
    DatosNoGuardados = False
    DatosNoGuardadosImpuestos = False
  End Sub

End Class
