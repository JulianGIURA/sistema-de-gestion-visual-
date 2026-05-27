Public Class CEComprobanteProducto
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

        ' Crear una instancia de una ordenación de columna ListView y asignarla 
        ' al control ListView. 
        lvwColumnSorter = New ListViewColumnSorter
        Me.TblCuentaImputar.ListViewItemSorter = lvwColumnSorter

        ' Crear una instancia de una ordenación de columna ListView y asignarla 
        ' al control ListView. 
        lvwColumnSorter = New ListViewColumnSorter
        Me.TblImputarCP.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents CmbClienteProveedor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtClienteProveedor As System.Windows.Forms.Label
    Friend WithEvents CmbNumero As System.Windows.Forms.ComboBox
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtDescuento As System.Windows.Forms.Label
    Friend WithEvents EqtListaPrecio As System.Windows.Forms.Label
    Friend WithEvents EqtVendedor As System.Windows.Forms.Label
    Friend WithEvents EqtCuentaCorriente As System.Windows.Forms.Label
    Friend WithEvents EqtSeleccionTransportista As System.Windows.Forms.Label
    Friend WithEvents TexLetra As System.Windows.Forms.TextBox
    Friend WithEvents TexTransportista As System.Windows.Forms.TextBox
    Friend WithEvents TexListaPrecio As System.Windows.Forms.TextBox
    Friend WithEvents TexCuenta As System.Windows.Forms.TextBox
    Friend WithEvents TexVendedor As System.Windows.Forms.TextBox
    Friend WithEvents TexCopia As System.Windows.Forms.TextBox
    Friend WithEvents EqtCopia As System.Windows.Forms.Label
    Friend WithEvents TexValorizable As System.Windows.Forms.TextBox
    Friend WithEvents EqtValorizable As System.Windows.Forms.Label
    Friend WithEvents TexDescriminado As System.Windows.Forms.TextBox
    Friend WithEvents EqtDescriminado As System.Windows.Forms.Label
    Friend WithEvents TexMedida As System.Windows.Forms.TextBox
    Friend WithEvents EqtMedida As System.Windows.Forms.Label
    Friend WithEvents TexPrevisualizar As System.Windows.Forms.TextBox
    Friend WithEvents EqtPrevisualizar As System.Windows.Forms.Label
    Friend WithEvents TexConfigImpresion As System.Windows.Forms.TextBox
    Friend WithEvents EqtConfigImpresion As System.Windows.Forms.Label
    Friend WithEvents TexConfigExistencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtConfigExistencia As System.Windows.Forms.Label
    Friend WithEvents TexConfigDeduccion As System.Windows.Forms.TextBox
    Friend WithEvents EqtConfigDeduccion As System.Windows.Forms.Label
    Friend WithEvents TexDomicilio As System.Windows.Forms.TextBox
    Friend WithEvents EqtDomicilio As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TblProducto As System.Windows.Forms.ListView
    Friend WithEvents TblCuentaImputar As System.Windows.Forms.ListView
    Friend WithEvents TexTipoImpresora As System.Windows.Forms.TextBox
    Friend WithEvents EqtTipoImpresora As System.Windows.Forms.Label
    Friend WithEvents OrejaCPDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCPProducto As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCPCCompra As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCP As System.Windows.Forms.TabControl
    Friend WithEvents OrejaCPImputarCP As System.Windows.Forms.TabPage
    Friend WithEvents EqtTotal As System.Windows.Forms.Label
    Friend WithEvents TexTotal As System.Windows.Forms.TextBox
    Friend WithEvents EqtTotalImpuesto As System.Windows.Forms.Label
    Friend WithEvents TexTotalImpuesto As System.Windows.Forms.TextBox
    Friend WithEvents EqtSubTotal As System.Windows.Forms.Label
    Friend WithEvents TexSubTotal As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents EqtBruto As System.Windows.Forms.Label
    Friend WithEvents TexBruto As System.Windows.Forms.TextBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexCPLocalidadProvincia As System.Windows.Forms.TextBox
    Friend WithEvents TexDescuentoGlb As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacionGral As System.Windows.Forms.TextBox
    Friend WithEvents TexDescuento As System.Windows.Forms.TextBox
    Friend WithEvents TblImputarCP As System.Windows.Forms.ListView
    Friend WithEvents TexConCuentaCompra As System.Windows.Forms.TextBox
    Friend WithEvents EqtConCtaCompra As System.Windows.Forms.Label
    Friend WithEvents TexImputarCP As System.Windows.Forms.TextBox
    Friend WithEvents EqtImputarCP As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbClienteProveedor = New System.Windows.Forms.ComboBox
        Me.EqtClienteProveedor = New System.Windows.Forms.Label
        Me.CmbNumero = New System.Windows.Forms.ComboBox
        Me.EqtNumero = New System.Windows.Forms.Label
        Me.CmbComprobante = New System.Windows.Forms.ComboBox
        Me.EqtComprobante = New System.Windows.Forms.Label
        Me.OrejaCP = New System.Windows.Forms.TabControl
        Me.OrejaCPDato = New System.Windows.Forms.TabPage
        Me.TexTipoImpresora = New System.Windows.Forms.TextBox
        Me.EqtTipoImpresora = New System.Windows.Forms.Label
        Me.TexCPLocalidadProvincia = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.TexDomicilio = New System.Windows.Forms.TextBox
        Me.EqtDomicilio = New System.Windows.Forms.Label
        Me.TexConfigDeduccion = New System.Windows.Forms.TextBox
        Me.EqtConfigDeduccion = New System.Windows.Forms.Label
        Me.TexConfigExistencia = New System.Windows.Forms.TextBox
        Me.EqtConfigExistencia = New System.Windows.Forms.Label
        Me.TexConfigImpresion = New System.Windows.Forms.TextBox
        Me.EqtConfigImpresion = New System.Windows.Forms.Label
        Me.TexPrevisualizar = New System.Windows.Forms.TextBox
        Me.EqtPrevisualizar = New System.Windows.Forms.Label
        Me.TexDescriminado = New System.Windows.Forms.TextBox
        Me.EqtDescriminado = New System.Windows.Forms.Label
        Me.TexMedida = New System.Windows.Forms.TextBox
        Me.EqtMedida = New System.Windows.Forms.Label
        Me.TexValorizable = New System.Windows.Forms.TextBox
        Me.EqtValorizable = New System.Windows.Forms.Label
        Me.TexCopia = New System.Windows.Forms.TextBox
        Me.EqtCopia = New System.Windows.Forms.Label
        Me.TexVendedor = New System.Windows.Forms.TextBox
        Me.TexCuenta = New System.Windows.Forms.TextBox
        Me.TexListaPrecio = New System.Windows.Forms.TextBox
        Me.TexTransportista = New System.Windows.Forms.TextBox
        Me.TexLetra = New System.Windows.Forms.TextBox
        Me.EqtListaPrecio = New System.Windows.Forms.Label
        Me.EqtVendedor = New System.Windows.Forms.Label
        Me.EqtCuentaCorriente = New System.Windows.Forms.Label
        Me.EqtSeleccionTransportista = New System.Windows.Forms.Label
        Me.TexReferencia = New System.Windows.Forms.TextBox
        Me.EqtReferencia = New System.Windows.Forms.Label
        Me.EqtLetra = New System.Windows.Forms.Label
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacionGral = New System.Windows.Forms.TextBox
        Me.EqtDescuento = New System.Windows.Forms.Label
        Me.TexDescuentoGlb = New System.Windows.Forms.TextBox
        Me.OrejaCPProducto = New System.Windows.Forms.TabPage
        Me.EqtTotal = New System.Windows.Forms.Label
        Me.TexTotal = New System.Windows.Forms.TextBox
        Me.EqtTotalImpuesto = New System.Windows.Forms.Label
        Me.TexTotalImpuesto = New System.Windows.Forms.TextBox
        Me.EqtSubTotal = New System.Windows.Forms.Label
        Me.TexSubTotal = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.TexDescuento = New System.Windows.Forms.TextBox
        Me.EqtBruto = New System.Windows.Forms.Label
        Me.TexBruto = New System.Windows.Forms.TextBox
        Me.TblProducto = New System.Windows.Forms.ListView
        Me.OrejaCPCCompra = New System.Windows.Forms.TabPage
        Me.TexConCuentaCompra = New System.Windows.Forms.TextBox
        Me.EqtConCtaCompra = New System.Windows.Forms.Label
        Me.TblCuentaImputar = New System.Windows.Forms.ListView
        Me.OrejaCPImputarCP = New System.Windows.Forms.TabPage
        Me.TexImputarCP = New System.Windows.Forms.TextBox
        Me.EqtImputarCP = New System.Windows.Forms.Label
        Me.TblImputarCP = New System.Windows.Forms.ListView
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.OrejaCP.SuspendLayout()
        Me.OrejaCPDato.SuspendLayout()
        Me.OrejaCPProducto.SuspendLayout()
        Me.OrejaCPCCompra.SuspendLayout()
        Me.OrejaCPImputarCP.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmbClienteProveedor
        '
        Me.CmbClienteProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbClienteProveedor.Enabled = False
        Me.CmbClienteProveedor.Location = New System.Drawing.Point(200, 48)
        Me.CmbClienteProveedor.Name = "CmbClienteProveedor"
        Me.CmbClienteProveedor.Size = New System.Drawing.Size(288, 21)
        Me.CmbClienteProveedor.Sorted = True
        Me.CmbClienteProveedor.TabIndex = 43
        '
        'EqtClienteProveedor
        '
        Me.EqtClienteProveedor.AutoSize = True
        Me.EqtClienteProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtClienteProveedor.Location = New System.Drawing.Point(16, 48)
        Me.EqtClienteProveedor.Name = "EqtClienteProveedor"
        Me.EqtClienteProveedor.Size = New System.Drawing.Size(0, 16)
        Me.EqtClienteProveedor.TabIndex = 42
        '
        'CmbNumero
        '
        Me.CmbNumero.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbNumero.Enabled = False
        Me.CmbNumero.Location = New System.Drawing.Point(200, 80)
        Me.CmbNumero.Name = "CmbNumero"
        Me.CmbNumero.Size = New System.Drawing.Size(288, 21)
        Me.CmbNumero.TabIndex = 41
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtNumero.Location = New System.Drawing.Point(16, 80)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(177, 16)
        Me.EqtNumero.TabIndex = 40
        Me.EqtNumero.Text = "Fecha y número de comprobante :"
        '
        'CmbComprobante
        '
        Me.CmbComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobante.Location = New System.Drawing.Point(200, 16)
        Me.CmbComprobante.Name = "CmbComprobante"
        Me.CmbComprobante.Size = New System.Drawing.Size(288, 21)
        Me.CmbComprobante.Sorted = True
        Me.CmbComprobante.TabIndex = 39
        '
        'EqtComprobante
        '
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobante.Location = New System.Drawing.Point(16, 16)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(164, 16)
        Me.EqtComprobante.TabIndex = 38
        Me.EqtComprobante.Text = "Tipo comprobante de producto :"
        '
        'OrejaCP
        '
        Me.OrejaCP.Controls.Add(Me.OrejaCPDato)
        Me.OrejaCP.Controls.Add(Me.OrejaCPProducto)
        Me.OrejaCP.Controls.Add(Me.OrejaCPCCompra)
        Me.OrejaCP.Controls.Add(Me.OrejaCPImputarCP)
        Me.OrejaCP.Location = New System.Drawing.Point(16, 112)
        Me.OrejaCP.Name = "OrejaCP"
        Me.OrejaCP.SelectedIndex = 0
        Me.OrejaCP.Size = New System.Drawing.Size(656, 304)
        Me.OrejaCP.TabIndex = 44
        '
        'OrejaCPDato
        '
        Me.OrejaCPDato.Controls.Add(Me.TexTipoImpresora)
        Me.OrejaCPDato.Controls.Add(Me.EqtTipoImpresora)
        Me.OrejaCPDato.Controls.Add(Me.TexCPLocalidadProvincia)
        Me.OrejaCPDato.Controls.Add(Me.Label1)
        Me.OrejaCPDato.Controls.Add(Me.TexDomicilio)
        Me.OrejaCPDato.Controls.Add(Me.EqtDomicilio)
        Me.OrejaCPDato.Controls.Add(Me.TexConfigDeduccion)
        Me.OrejaCPDato.Controls.Add(Me.EqtConfigDeduccion)
        Me.OrejaCPDato.Controls.Add(Me.TexConfigExistencia)
        Me.OrejaCPDato.Controls.Add(Me.EqtConfigExistencia)
        Me.OrejaCPDato.Controls.Add(Me.TexConfigImpresion)
        Me.OrejaCPDato.Controls.Add(Me.EqtConfigImpresion)
        Me.OrejaCPDato.Controls.Add(Me.TexPrevisualizar)
        Me.OrejaCPDato.Controls.Add(Me.EqtPrevisualizar)
        Me.OrejaCPDato.Controls.Add(Me.TexDescriminado)
        Me.OrejaCPDato.Controls.Add(Me.EqtDescriminado)
        Me.OrejaCPDato.Controls.Add(Me.TexMedida)
        Me.OrejaCPDato.Controls.Add(Me.EqtMedida)
        Me.OrejaCPDato.Controls.Add(Me.TexValorizable)
        Me.OrejaCPDato.Controls.Add(Me.EqtValorizable)
        Me.OrejaCPDato.Controls.Add(Me.TexCopia)
        Me.OrejaCPDato.Controls.Add(Me.EqtCopia)
        Me.OrejaCPDato.Controls.Add(Me.TexVendedor)
        Me.OrejaCPDato.Controls.Add(Me.TexCuenta)
        Me.OrejaCPDato.Controls.Add(Me.TexListaPrecio)
        Me.OrejaCPDato.Controls.Add(Me.TexTransportista)
        Me.OrejaCPDato.Controls.Add(Me.TexLetra)
        Me.OrejaCPDato.Controls.Add(Me.EqtListaPrecio)
        Me.OrejaCPDato.Controls.Add(Me.EqtVendedor)
        Me.OrejaCPDato.Controls.Add(Me.EqtCuentaCorriente)
        Me.OrejaCPDato.Controls.Add(Me.EqtSeleccionTransportista)
        Me.OrejaCPDato.Controls.Add(Me.TexReferencia)
        Me.OrejaCPDato.Controls.Add(Me.EqtReferencia)
        Me.OrejaCPDato.Controls.Add(Me.EqtLetra)
        Me.OrejaCPDato.Controls.Add(Me.EqtObervacion)
        Me.OrejaCPDato.Controls.Add(Me.TexObservacionGral)
        Me.OrejaCPDato.Controls.Add(Me.EqtDescuento)
        Me.OrejaCPDato.Controls.Add(Me.TexDescuentoGlb)
        Me.OrejaCPDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCPDato.Name = "OrejaCPDato"
        Me.OrejaCPDato.Size = New System.Drawing.Size(648, 278)
        Me.OrejaCPDato.TabIndex = 0
        Me.OrejaCPDato.Text = "Datos generales"
        '
        'TexTipoImpresora
        '
        Me.TexTipoImpresora.Location = New System.Drawing.Point(8, 184)
        Me.TexTipoImpresora.Name = "TexTipoImpresora"
        Me.TexTipoImpresora.ReadOnly = True
        Me.TexTipoImpresora.Size = New System.Drawing.Size(240, 20)
        Me.TexTipoImpresora.TabIndex = 306
        Me.TexTipoImpresora.Text = ""
        '
        'EqtTipoImpresora
        '
        Me.EqtTipoImpresora.AutoSize = True
        Me.EqtTipoImpresora.Location = New System.Drawing.Point(16, 168)
        Me.EqtTipoImpresora.Name = "EqtTipoImpresora"
        Me.EqtTipoImpresora.Size = New System.Drawing.Size(86, 16)
        Me.EqtTipoImpresora.TabIndex = 305
        Me.EqtTipoImpresora.Text = "Tipo impresora :"
        '
        'TexCPLocalidadProvincia
        '
        Me.TexCPLocalidadProvincia.Location = New System.Drawing.Point(400, 184)
        Me.TexCPLocalidadProvincia.Name = "TexCPLocalidadProvincia"
        Me.TexCPLocalidadProvincia.ReadOnly = True
        Me.TexCPLocalidadProvincia.Size = New System.Drawing.Size(240, 20)
        Me.TexCPLocalidadProvincia.TabIndex = 304
        Me.TexCPLocalidadProvincia.Text = ""
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(408, 168)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(179, 16)
        Me.Label1.TabIndex = 303
        Me.Label1.Text = "CP - Localidad - Provincia Cliente :"
        '
        'TexDomicilio
        '
        Me.TexDomicilio.Location = New System.Drawing.Point(400, 144)
        Me.TexDomicilio.Name = "TexDomicilio"
        Me.TexDomicilio.ReadOnly = True
        Me.TexDomicilio.Size = New System.Drawing.Size(240, 20)
        Me.TexDomicilio.TabIndex = 302
        Me.TexDomicilio.Text = ""
        '
        'EqtDomicilio
        '
        Me.EqtDomicilio.AutoSize = True
        Me.EqtDomicilio.Location = New System.Drawing.Point(408, 128)
        Me.EqtDomicilio.Name = "EqtDomicilio"
        Me.EqtDomicilio.Size = New System.Drawing.Size(150, 16)
        Me.EqtDomicilio.TabIndex = 301
        Me.EqtDomicilio.Text = "Domicilio Cliente/Proveedor :"
        '
        'TexConfigDeduccion
        '
        Me.TexConfigDeduccion.Location = New System.Drawing.Point(400, 104)
        Me.TexConfigDeduccion.Name = "TexConfigDeduccion"
        Me.TexConfigDeduccion.ReadOnly = True
        Me.TexConfigDeduccion.Size = New System.Drawing.Size(240, 20)
        Me.TexConfigDeduccion.TabIndex = 300
        Me.TexConfigDeduccion.Text = ""
        '
        'EqtConfigDeduccion
        '
        Me.EqtConfigDeduccion.AutoSize = True
        Me.EqtConfigDeduccion.Location = New System.Drawing.Point(408, 88)
        Me.EqtConfigDeduccion.Name = "EqtConfigDeduccion"
        Me.EqtConfigDeduccion.Size = New System.Drawing.Size(135, 16)
        Me.EqtConfigDeduccion.TabIndex = 299
        Me.EqtConfigDeduccion.Text = "Configuración deducción :"
        '
        'TexConfigExistencia
        '
        Me.TexConfigExistencia.Location = New System.Drawing.Point(400, 64)
        Me.TexConfigExistencia.Name = "TexConfigExistencia"
        Me.TexConfigExistencia.ReadOnly = True
        Me.TexConfigExistencia.Size = New System.Drawing.Size(240, 20)
        Me.TexConfigExistencia.TabIndex = 298
        Me.TexConfigExistencia.Text = ""
        '
        'EqtConfigExistencia
        '
        Me.EqtConfigExistencia.AutoSize = True
        Me.EqtConfigExistencia.Location = New System.Drawing.Point(408, 48)
        Me.EqtConfigExistencia.Name = "EqtConfigExistencia"
        Me.EqtConfigExistencia.Size = New System.Drawing.Size(134, 16)
        Me.EqtConfigExistencia.TabIndex = 297
        Me.EqtConfigExistencia.Text = "Configuración existencia :"
        '
        'TexConfigImpresion
        '
        Me.TexConfigImpresion.Location = New System.Drawing.Point(400, 24)
        Me.TexConfigImpresion.Name = "TexConfigImpresion"
        Me.TexConfigImpresion.ReadOnly = True
        Me.TexConfigImpresion.Size = New System.Drawing.Size(240, 20)
        Me.TexConfigImpresion.TabIndex = 296
        Me.TexConfigImpresion.Text = ""
        '
        'EqtConfigImpresion
        '
        Me.EqtConfigImpresion.AutoSize = True
        Me.EqtConfigImpresion.Location = New System.Drawing.Point(408, 8)
        Me.EqtConfigImpresion.Name = "EqtConfigImpresion"
        Me.EqtConfigImpresion.Size = New System.Drawing.Size(133, 16)
        Me.EqtConfigImpresion.TabIndex = 295
        Me.EqtConfigImpresion.Text = "Configuración impresión :"
        '
        'TexPrevisualizar
        '
        Me.TexPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrevisualizar.Location = New System.Drawing.Point(328, 120)
        Me.TexPrevisualizar.MaxLength = 5
        Me.TexPrevisualizar.Name = "TexPrevisualizar"
        Me.TexPrevisualizar.ReadOnly = True
        Me.TexPrevisualizar.Size = New System.Drawing.Size(48, 20)
        Me.TexPrevisualizar.TabIndex = 292
        Me.TexPrevisualizar.Text = ""
        '
        'EqtPrevisualizar
        '
        Me.EqtPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtPrevisualizar.AutoSize = True
        Me.EqtPrevisualizar.Location = New System.Drawing.Point(256, 120)
        Me.EqtPrevisualizar.Name = "EqtPrevisualizar"
        Me.EqtPrevisualizar.Size = New System.Drawing.Size(64, 16)
        Me.EqtPrevisualizar.TabIndex = 291
        Me.EqtPrevisualizar.Text = "¿Previsu.? :"
        '
        'TexDescriminado
        '
        Me.TexDescriminado.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDescriminado.Location = New System.Drawing.Point(328, 152)
        Me.TexDescriminado.MaxLength = 5
        Me.TexDescriminado.Name = "TexDescriminado"
        Me.TexDescriminado.ReadOnly = True
        Me.TexDescriminado.Size = New System.Drawing.Size(48, 20)
        Me.TexDescriminado.TabIndex = 290
        Me.TexDescriminado.Text = ""
        '
        'EqtDescriminado
        '
        Me.EqtDescriminado.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtDescriminado.AutoSize = True
        Me.EqtDescriminado.Location = New System.Drawing.Point(256, 152)
        Me.EqtDescriminado.Name = "EqtDescriminado"
        Me.EqtDescriminado.Size = New System.Drawing.Size(68, 16)
        Me.EqtDescriminado.TabIndex = 289
        Me.EqtDescriminado.Text = "¿Descrim.? :"
        '
        'TexMedida
        '
        Me.TexMedida.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexMedida.Location = New System.Drawing.Point(544, 216)
        Me.TexMedida.MaxLength = 10
        Me.TexMedida.Name = "TexMedida"
        Me.TexMedida.ReadOnly = True
        Me.TexMedida.Size = New System.Drawing.Size(96, 20)
        Me.TexMedida.TabIndex = 288
        Me.TexMedida.Text = ""
        '
        'EqtMedida
        '
        Me.EqtMedida.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtMedida.AutoSize = True
        Me.EqtMedida.Location = New System.Drawing.Point(472, 216)
        Me.EqtMedida.Name = "EqtMedida"
        Me.EqtMedida.Size = New System.Drawing.Size(62, 16)
        Me.EqtMedida.TabIndex = 287
        Me.EqtMedida.Text = "U. medida :"
        '
        'TexValorizable
        '
        Me.TexValorizable.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValorizable.Location = New System.Drawing.Point(328, 184)
        Me.TexValorizable.MaxLength = 5
        Me.TexValorizable.Name = "TexValorizable"
        Me.TexValorizable.ReadOnly = True
        Me.TexValorizable.Size = New System.Drawing.Size(48, 20)
        Me.TexValorizable.TabIndex = 286
        Me.TexValorizable.Text = ""
        '
        'EqtValorizable
        '
        Me.EqtValorizable.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtValorizable.AutoSize = True
        Me.EqtValorizable.Location = New System.Drawing.Point(256, 184)
        Me.EqtValorizable.Name = "EqtValorizable"
        Me.EqtValorizable.Size = New System.Drawing.Size(61, 16)
        Me.EqtValorizable.TabIndex = 285
        Me.EqtValorizable.Text = "¿Valoriz.? :"
        '
        'TexCopia
        '
        Me.TexCopia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCopia.Location = New System.Drawing.Point(328, 88)
        Me.TexCopia.MaxLength = 3
        Me.TexCopia.Name = "TexCopia"
        Me.TexCopia.ReadOnly = True
        Me.TexCopia.Size = New System.Drawing.Size(48, 20)
        Me.TexCopia.TabIndex = 284
        Me.TexCopia.Text = ""
        '
        'EqtCopia
        '
        Me.EqtCopia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCopia.AutoSize = True
        Me.EqtCopia.Location = New System.Drawing.Point(280, 88)
        Me.EqtCopia.Name = "EqtCopia"
        Me.EqtCopia.Size = New System.Drawing.Size(46, 16)
        Me.EqtCopia.TabIndex = 283
        Me.EqtCopia.Text = "Copias :"
        '
        'TexVendedor
        '
        Me.TexVendedor.Location = New System.Drawing.Point(8, 144)
        Me.TexVendedor.Name = "TexVendedor"
        Me.TexVendedor.ReadOnly = True
        Me.TexVendedor.Size = New System.Drawing.Size(240, 20)
        Me.TexVendedor.TabIndex = 282
        Me.TexVendedor.Text = ""
        '
        'TexCuenta
        '
        Me.TexCuenta.Location = New System.Drawing.Point(8, 104)
        Me.TexCuenta.Name = "TexCuenta"
        Me.TexCuenta.ReadOnly = True
        Me.TexCuenta.Size = New System.Drawing.Size(240, 20)
        Me.TexCuenta.TabIndex = 281
        Me.TexCuenta.Text = ""
        '
        'TexListaPrecio
        '
        Me.TexListaPrecio.Location = New System.Drawing.Point(8, 64)
        Me.TexListaPrecio.Name = "TexListaPrecio"
        Me.TexListaPrecio.ReadOnly = True
        Me.TexListaPrecio.Size = New System.Drawing.Size(240, 20)
        Me.TexListaPrecio.TabIndex = 280
        Me.TexListaPrecio.Text = ""
        '
        'TexTransportista
        '
        Me.TexTransportista.Location = New System.Drawing.Point(8, 24)
        Me.TexTransportista.Name = "TexTransportista"
        Me.TexTransportista.ReadOnly = True
        Me.TexTransportista.Size = New System.Drawing.Size(240, 20)
        Me.TexTransportista.TabIndex = 279
        Me.TexTransportista.Text = ""
        '
        'TexLetra
        '
        Me.TexLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLetra.Location = New System.Drawing.Point(328, 24)
        Me.TexLetra.MaxLength = 3
        Me.TexLetra.Name = "TexLetra"
        Me.TexLetra.ReadOnly = True
        Me.TexLetra.Size = New System.Drawing.Size(48, 20)
        Me.TexLetra.TabIndex = 278
        Me.TexLetra.Text = ""
        '
        'EqtListaPrecio
        '
        Me.EqtListaPrecio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtListaPrecio.AutoSize = True
        Me.EqtListaPrecio.Location = New System.Drawing.Point(16, 48)
        Me.EqtListaPrecio.Name = "EqtListaPrecio"
        Me.EqtListaPrecio.Size = New System.Drawing.Size(174, 16)
        Me.EqtListaPrecio.TabIndex = 277
        Me.EqtListaPrecio.Text = "Lista de precio/Precio por cliente :"
        '
        'EqtVendedor
        '
        Me.EqtVendedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtVendedor.AutoSize = True
        Me.EqtVendedor.Location = New System.Drawing.Point(16, 128)
        Me.EqtVendedor.Name = "EqtVendedor"
        Me.EqtVendedor.Size = New System.Drawing.Size(59, 16)
        Me.EqtVendedor.TabIndex = 276
        Me.EqtVendedor.Text = "Vendedor :"
        '
        'EqtCuentaCorriente
        '
        Me.EqtCuentaCorriente.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCuentaCorriente.AutoSize = True
        Me.EqtCuentaCorriente.Location = New System.Drawing.Point(16, 88)
        Me.EqtCuentaCorriente.Name = "EqtCuentaCorriente"
        Me.EqtCuentaCorriente.Size = New System.Drawing.Size(123, 16)
        Me.EqtCuentaCorriente.TabIndex = 275
        Me.EqtCuentaCorriente.Text = "Plazo cuenta corriente :"
        '
        'EqtSeleccionTransportista
        '
        Me.EqtSeleccionTransportista.AutoSize = True
        Me.EqtSeleccionTransportista.Location = New System.Drawing.Point(16, 8)
        Me.EqtSeleccionTransportista.Name = "EqtSeleccionTransportista"
        Me.EqtSeleccionTransportista.Size = New System.Drawing.Size(76, 16)
        Me.EqtSeleccionTransportista.TabIndex = 274
        Me.EqtSeleccionTransportista.Text = "Transportista :"
        '
        'TexReferencia
        '
        Me.TexReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexReferencia.Location = New System.Drawing.Point(328, 56)
        Me.TexReferencia.MaxLength = 3
        Me.TexReferencia.Name = "TexReferencia"
        Me.TexReferencia.ReadOnly = True
        Me.TexReferencia.Size = New System.Drawing.Size(48, 20)
        Me.TexReferencia.TabIndex = 268
        Me.TexReferencia.Text = ""
        '
        'EqtReferencia
        '
        Me.EqtReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtReferencia.AutoSize = True
        Me.EqtReferencia.Location = New System.Drawing.Point(256, 56)
        Me.EqtReferencia.Name = "EqtReferencia"
        Me.EqtReferencia.Size = New System.Drawing.Size(65, 16)
        Me.EqtReferencia.TabIndex = 269
        Me.EqtReferencia.Text = "Referencia :"
        '
        'EqtLetra
        '
        Me.EqtLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtLetra.AutoSize = True
        Me.EqtLetra.Location = New System.Drawing.Point(288, 24)
        Me.EqtLetra.Name = "EqtLetra"
        Me.EqtLetra.Size = New System.Drawing.Size(36, 16)
        Me.EqtLetra.TabIndex = 267
        Me.EqtLetra.Text = "Letra :"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 208)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(173, 16)
        Me.EqtObervacion.TabIndex = 266
        Me.EqtObervacion.Text = "Observaciones del comprobante :"
        '
        'TexObservacionGral
        '
        Me.TexObservacionGral.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacionGral.Location = New System.Drawing.Point(8, 224)
        Me.TexObservacionGral.MaxLength = 255
        Me.TexObservacionGral.Multiline = True
        Me.TexObservacionGral.Name = "TexObservacionGral"
        Me.TexObservacionGral.ReadOnly = True
        Me.TexObservacionGral.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TexObservacionGral.Size = New System.Drawing.Size(352, 40)
        Me.TexObservacionGral.TabIndex = 261
        Me.TexObservacionGral.Text = ""
        '
        'EqtDescuento
        '
        Me.EqtDescuento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtDescuento.AutoSize = True
        Me.EqtDescuento.Location = New System.Drawing.Point(376, 248)
        Me.EqtDescuento.Name = "EqtDescuento"
        Me.EqtDescuento.Size = New System.Drawing.Size(167, 16)
        Me.EqtDescuento.TabIndex = 265
        Me.EqtDescuento.Text = "Descuento porcentual global % :"
        '
        'TexDescuentoGlb
        '
        Me.TexDescuentoGlb.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDescuentoGlb.Location = New System.Drawing.Point(544, 248)
        Me.TexDescuentoGlb.MaxLength = 11
        Me.TexDescuentoGlb.Name = "TexDescuentoGlb"
        Me.TexDescuentoGlb.ReadOnly = True
        Me.TexDescuentoGlb.Size = New System.Drawing.Size(96, 20)
        Me.TexDescuentoGlb.TabIndex = 260
        Me.TexDescuentoGlb.Text = "0"
        Me.TexDescuentoGlb.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OrejaCPProducto
        '
        Me.OrejaCPProducto.Controls.Add(Me.EqtTotal)
        Me.OrejaCPProducto.Controls.Add(Me.TexTotal)
        Me.OrejaCPProducto.Controls.Add(Me.EqtTotalImpuesto)
        Me.OrejaCPProducto.Controls.Add(Me.TexTotalImpuesto)
        Me.OrejaCPProducto.Controls.Add(Me.EqtSubTotal)
        Me.OrejaCPProducto.Controls.Add(Me.TexSubTotal)
        Me.OrejaCPProducto.Controls.Add(Me.Label2)
        Me.OrejaCPProducto.Controls.Add(Me.TexDescuento)
        Me.OrejaCPProducto.Controls.Add(Me.EqtBruto)
        Me.OrejaCPProducto.Controls.Add(Me.TexBruto)
        Me.OrejaCPProducto.Controls.Add(Me.TblProducto)
        Me.OrejaCPProducto.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCPProducto.Name = "OrejaCPProducto"
        Me.OrejaCPProducto.Size = New System.Drawing.Size(648, 278)
        Me.OrejaCPProducto.TabIndex = 1
        Me.OrejaCPProducto.Text = "Productos ingresados"
        '
        'EqtTotal
        '
        Me.EqtTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtTotal.AutoSize = True
        Me.EqtTotal.Location = New System.Drawing.Point(528, 201)
        Me.EqtTotal.Name = "EqtTotal"
        Me.EqtTotal.Size = New System.Drawing.Size(56, 16)
        Me.EqtTotal.TabIndex = 259
        Me.EqtTotal.Text = "TOTAL $ :"
        '
        'TexTotal
        '
        Me.TexTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTotal.Location = New System.Drawing.Point(520, 217)
        Me.TexTotal.MaxLength = 11
        Me.TexTotal.Name = "TexTotal"
        Me.TexTotal.ReadOnly = True
        Me.TexTotal.Size = New System.Drawing.Size(112, 20)
        Me.TexTotal.TabIndex = 258
        Me.TexTotal.Text = "0"
        Me.TexTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtTotalImpuesto
        '
        Me.EqtTotalImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtTotalImpuesto.AutoSize = True
        Me.EqtTotalImpuesto.Location = New System.Drawing.Point(528, 161)
        Me.EqtTotalImpuesto.Name = "EqtTotalImpuesto"
        Me.EqtTotalImpuesto.Size = New System.Drawing.Size(72, 16)
        Me.EqtTotalImpuesto.TabIndex = 257
        Me.EqtTotalImpuesto.Text = "Impuestos $ :"
        '
        'TexTotalImpuesto
        '
        Me.TexTotalImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTotalImpuesto.Location = New System.Drawing.Point(520, 177)
        Me.TexTotalImpuesto.MaxLength = 11
        Me.TexTotalImpuesto.Name = "TexTotalImpuesto"
        Me.TexTotalImpuesto.ReadOnly = True
        Me.TexTotalImpuesto.Size = New System.Drawing.Size(112, 20)
        Me.TexTotalImpuesto.TabIndex = 256
        Me.TexTotalImpuesto.Text = "0"
        Me.TexTotalImpuesto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtSubTotal
        '
        Me.EqtSubTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtSubTotal.AutoSize = True
        Me.EqtSubTotal.Location = New System.Drawing.Point(528, 121)
        Me.EqtSubTotal.Name = "EqtSubTotal"
        Me.EqtSubTotal.Size = New System.Drawing.Size(65, 16)
        Me.EqtSubTotal.TabIndex = 255
        Me.EqtSubTotal.Text = "SubTotal $ :"
        '
        'TexSubTotal
        '
        Me.TexSubTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexSubTotal.Location = New System.Drawing.Point(520, 137)
        Me.TexSubTotal.MaxLength = 11
        Me.TexSubTotal.Name = "TexSubTotal"
        Me.TexSubTotal.ReadOnly = True
        Me.TexSubTotal.Size = New System.Drawing.Size(112, 20)
        Me.TexSubTotal.TabIndex = 254
        Me.TexSubTotal.Text = "0"
        Me.TexSubTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(528, 81)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 16)
        Me.Label2.TabIndex = 253
        Me.Label2.Text = "Descuento $ :"
        '
        'TexDescuento
        '
        Me.TexDescuento.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDescuento.Location = New System.Drawing.Point(520, 97)
        Me.TexDescuento.MaxLength = 11
        Me.TexDescuento.Name = "TexDescuento"
        Me.TexDescuento.ReadOnly = True
        Me.TexDescuento.Size = New System.Drawing.Size(112, 20)
        Me.TexDescuento.TabIndex = 252
        Me.TexDescuento.Text = "0"
        Me.TexDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtBruto
        '
        Me.EqtBruto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtBruto.AutoSize = True
        Me.EqtBruto.Location = New System.Drawing.Point(528, 41)
        Me.EqtBruto.Name = "EqtBruto"
        Me.EqtBruto.Size = New System.Drawing.Size(47, 16)
        Me.EqtBruto.TabIndex = 251
        Me.EqtBruto.Text = "Bruto $ :"
        '
        'TexBruto
        '
        Me.TexBruto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexBruto.Location = New System.Drawing.Point(520, 57)
        Me.TexBruto.MaxLength = 11
        Me.TexBruto.Name = "TexBruto"
        Me.TexBruto.ReadOnly = True
        Me.TexBruto.Size = New System.Drawing.Size(112, 20)
        Me.TexBruto.TabIndex = 250
        Me.TexBruto.Text = "0"
        Me.TexBruto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TblProducto
        '
        Me.TblProducto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblProducto.Location = New System.Drawing.Point(16, 24)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.Size = New System.Drawing.Size(480, 232)
        Me.TblProducto.TabIndex = 212
        Me.TblProducto.View = System.Windows.Forms.View.Details
        '
        'OrejaCPCCompra
        '
        Me.OrejaCPCCompra.Controls.Add(Me.TexConCuentaCompra)
        Me.OrejaCPCCompra.Controls.Add(Me.EqtConCtaCompra)
        Me.OrejaCPCCompra.Controls.Add(Me.TblCuentaImputar)
        Me.OrejaCPCCompra.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCPCCompra.Name = "OrejaCPCCompra"
        Me.OrejaCPCCompra.Size = New System.Drawing.Size(648, 278)
        Me.OrejaCPCCompra.TabIndex = 2
        Me.OrejaCPCCompra.Text = "Cuentas de compras"
        '
        'TexConCuentaCompra
        '
        Me.TexConCuentaCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexConCuentaCompra.Location = New System.Drawing.Point(216, 16)
        Me.TexConCuentaCompra.MaxLength = 3
        Me.TexConCuentaCompra.Name = "TexConCuentaCompra"
        Me.TexConCuentaCompra.ReadOnly = True
        Me.TexConCuentaCompra.Size = New System.Drawing.Size(48, 20)
        Me.TexConCuentaCompra.TabIndex = 280
        Me.TexConCuentaCompra.Text = ""
        '
        'EqtConCtaCompra
        '
        Me.EqtConCtaCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtConCtaCompra.AutoSize = True
        Me.EqtConCtaCompra.Location = New System.Drawing.Point(80, 16)
        Me.EqtConCtaCompra.Name = "EqtConCtaCompra"
        Me.EqtConCtaCompra.Size = New System.Drawing.Size(122, 16)
        Me.EqtConCtaCompra.TabIndex = 279
        Me.EqtConCtaCompra.Text = "¿Con cuenta compra? :"
        '
        'TblCuentaImputar
        '
        Me.TblCuentaImputar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblCuentaImputar.Location = New System.Drawing.Point(80, 48)
        Me.TblCuentaImputar.MultiSelect = False
        Me.TblCuentaImputar.Name = "TblCuentaImputar"
        Me.TblCuentaImputar.Size = New System.Drawing.Size(472, 160)
        Me.TblCuentaImputar.TabIndex = 234
        Me.TblCuentaImputar.View = System.Windows.Forms.View.Details
        '
        'OrejaCPImputarCP
        '
        Me.OrejaCPImputarCP.Controls.Add(Me.TexImputarCP)
        Me.OrejaCPImputarCP.Controls.Add(Me.EqtImputarCP)
        Me.OrejaCPImputarCP.Controls.Add(Me.TblImputarCP)
        Me.OrejaCPImputarCP.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCPImputarCP.Name = "OrejaCPImputarCP"
        Me.OrejaCPImputarCP.Size = New System.Drawing.Size(648, 278)
        Me.OrejaCPImputarCP.TabIndex = 3
        Me.OrejaCPImputarCP.Text = "Imputaciones Comp. productos"
        '
        'TexImputarCP
        '
        Me.TexImputarCP.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImputarCP.Location = New System.Drawing.Point(216, 16)
        Me.TexImputarCP.MaxLength = 5
        Me.TexImputarCP.Name = "TexImputarCP"
        Me.TexImputarCP.ReadOnly = True
        Me.TexImputarCP.Size = New System.Drawing.Size(48, 20)
        Me.TexImputarCP.TabIndex = 296
        Me.TexImputarCP.Text = ""
        '
        'EqtImputarCP
        '
        Me.EqtImputarCP.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImputarCP.AutoSize = True
        Me.EqtImputarCP.Location = New System.Drawing.Point(104, 16)
        Me.EqtImputarCP.Name = "EqtImputarCP"
        Me.EqtImputarCP.Size = New System.Drawing.Size(103, 16)
        Me.EqtImputarCP.TabIndex = 295
        Me.EqtImputarCP.Text = "¿Con imputar CP? :"
        '
        'TblImputarCP
        '
        Me.TblImputarCP.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblImputarCP.Location = New System.Drawing.Point(104, 48)
        Me.TblImputarCP.Name = "TblImputarCP"
        Me.TblImputarCP.Size = New System.Drawing.Size(440, 176)
        Me.TblImputarCP.TabIndex = 226
        Me.TblImputarCP.View = System.Windows.Forms.View.Details
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 424)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 198
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(200, 424)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(288, 20)
        Me.TexUsuario.TabIndex = 197
        Me.TexUsuario.Text = ""
        '
        'CEComprobanteProducto
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(688, 454)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.OrejaCP)
        Me.Controls.Add(Me.CmbClienteProveedor)
        Me.Controls.Add(Me.EqtClienteProveedor)
        Me.Controls.Add(Me.CmbNumero)
        Me.Controls.Add(Me.EqtNumero)
        Me.Controls.Add(Me.CmbComprobante)
        Me.Controls.Add(Me.EqtComprobante)
        Me.Name = "CEComprobanteProducto"
        Me.Text = "Consultar comprobante de producto emitidos"
        Me.OrejaCP.ResumeLayout(False)
        Me.OrejaCPDato.ResumeLayout(False)
        Me.OrejaCPProducto.ResumeLayout(False)
        Me.OrejaCPCCompra.ResumeLayout(False)
        Me.OrejaCPImputarCP.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionComprobanteProducto As String
    Dim CambioInterno As Boolean

    Private Sub CEComprobanteProducto_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(2).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub RComprobanteProducto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "023cdr")
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionComprobanteProducto = ""
        With TblProducto
            .FullRowSelect = True
            With .Columns
                .Add("Nombre producto", 160, HorizontalAlignment.Left)
                .Add("Cantidad", 60, HorizontalAlignment.Right)
                .Add("Unidad", 70, HorizontalAlignment.Left)
                .Add("Precio sin imp.", 60, HorizontalAlignment.Right)
                .Add("Precio con imp. %", 80, HorizontalAlignment.Right)
                .Add("Total sin imp.", 80, HorizontalAlignment.Right)
                .Add("Depósito", 160, HorizontalAlignment.Left)
                .Add("Observaciones", 170, HorizontalAlignment.Left)
            End With
        End With
        With TblCuentaImputar
            .FullRowSelect = True
            With .Columns
                .Add("Nombre cuenta", 160, HorizontalAlignment.Left)
                .Add("Valor", 80, HorizontalAlignment.Right)
            End With
        End With
        ' Inicializar lista
        With TblImputarCP
            .FullRowSelect = True
            With .Columns
                .Add("Tipo comprobante", 160, HorizontalAlignment.Left)
                .Add("Fecha y número", 95, HorizontalAlignment.Left)
                .Add("Importe", 100, HorizontalAlignment.Right)
            End With
        End With
    End Sub

    Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
        Dim Ciclo As Int32
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbComprobante.Text <> "" And Not CambioInterno Then
                ' combinada de clientes o proveedores
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' Manejar controles
                SubLimpiarTex()
                CmbNumero.Items.Clear()
                CmbNumero.Enabled = False
                CmbClienteProveedor.Enabled = True
                If FTbl("ConfiguracionDeduccion").ToString = "Cliente" Then
                    EqtClienteProveedor.Text = "Cliente :"
                    ' clientes
                    SubAbrirTblBD2("SELECT * FROM VCliente ORDER BY NombreCliente")
                    ' combinada
                    CmbClienteProveedor.Items.Clear()
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        CmbClienteProveedor.Items.Add(FTbl2("NombreCliente").ToString)
                    Next
                ElseIf FTbl("ConfiguracionDeduccion").ToString = "Proveedor" Then
                    EqtClienteProveedor.Text = "Proveedor :"
                    ' proveedores
                    SubAbrirTblBD2("SELECT * FROM VProveedor ORDER BY NombreProveedor")
                    ' combinada
                    CmbClienteProveedor.Items.Clear()
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbClienteProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
                    Next
                End If
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionComprobanteProducto = CmbComprobante.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub CmbClienteProveedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbClienteProveedor.SelectedIndexChanged
        Dim Ciclo As Int32
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbClienteProveedor.Text <> "" Then
                ' combinada de clientes o proveedores
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND ClienteProveedor = '" & CmbClienteProveedor.Text & "' ORDER BY Fecha DESC, PtoVtaComprobante DESC, NumeroComprobante DESC")
                ' Activar combinada
                CmbNumero.Enabled = True
                CmbNumero.Items.Clear()
                For Ciclo = 0 To TTblRgt.Rows.Count - 1
                    Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                    Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
                    Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
                    CmbNumero.Items.Add(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
                Next
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub CmbNumero_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbNumero.SelectedIndexChanged
        Dim Ciclo As Int32
        Dim Fila As Int32
        Try
            ' valores a pantalla
            If CmbComprobante.Text <> "" And CmbClienteProveedor.Text <> "" And CmbNumero.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND ClienteProveedor = '" & CmbClienteProveedor.Text & "' AND PtoVtaComprobante = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobante = " & CmbNumero.Text.Substring(18, 8))
                SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobante = " & CmbNumero.Text.Substring(18, 8) & " AND ClienteProveedor = '" & CmbClienteProveedor.Text & "'")
                SubAbrirTblBDRgt3("SELECT * FROM VComprobanteProductoCuentaCompra WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobante = " & CmbNumero.Text.Substring(18, 8) & " AND ClienteProveedor = '" & CmbClienteProveedor.Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                TexTransportista.Text = FTblRgt("NombreTransporte").ToString
                TexListaPrecio.Text = FTblRgt("ListaPrecioClientePrecio").ToString
                TexCuenta.Text = FTblRgt("CuentaCorriente").ToString
                TexVendedor.Text = FTblRgt("NombreVendedor").ToString
                TexTipoImpresora.Text = FTblRgt("TipoImpresora").ToString
                TexConfigImpresion.Text = FTblRgt("ConfiguracionImpresion").ToString
                TexConfigDeduccion.Text = FTblRgt("ConfiguracionDeduccion").ToString
                TexConfigExistencia.Text = FTblRgt("ConfiguracionExistencia").ToString
                TexDomicilio.Text = FTblRgt("Domicilio").ToString
                TexCPLocalidadProvincia.Text = FTblRgt("CodigoPostal").ToString & Separador & FTblRgt("Localidad").ToString & Separador & FTblRgt("Provincia").ToString
                TexLetra.Text = FTblRgt("Letra").ToString
                TexReferencia.Text = FTblRgt("Referencia").ToString
                TexCopia.Text = FTblRgt("Copias").ToString
                TexDescuentoGlb.Text = FTblRgt("DescuentoValorGlobal").ToString
                TexObservacionGral.Text = FTblRgt("ObservacionGral").ToString
                TexUsuario.Text = FTblRgt("Usuario").ToString
                If CBool(FTblRgt("ConPrevisualizar").ToString) Then
                    TexPrevisualizar.Text = "Sí"
                Else
                    TexPrevisualizar.Text = "No"
                End If
                If CBool(FTblRgt("Descriminado").ToString) Then
                    TexDescriminado.Text = "Sí"
                Else
                    TexDescriminado.Text = "No"
                End If
                If CBool(FTblRgt("ConCtaCompra").ToString) Then
                    TexConCuentaCompra.Text = "Sí"
                    ' Ingresar cuentas de compras
                    With TblCuentaImputar
                        .Enabled = True
                        .Items.Clear()
                        For Ciclo = 0 To TTblRgt3.Rows.Count - 1
                            Dim FTblRgt3 As DataRow = TTblRgt3.Rows(Ciclo)
                            With .Items
                                Fila = .Count - 1
                                .Add(FTblRgt3("NombreCuentaCompra").ToString, Fila)
                            End With
                            .Items(Fila + 1).SubItems.Add(FTblRgt3("Valor").ToString)
                        Next
                    End With
                Else
                    TexConCuentaCompra.Text = "No"
                    TblCuentaImputar.Enabled = False
                End If
                If CBool(FTblRgt("ConImputarProducto").ToString) Then
                    TexImputarCP.Text = "Sí"
                    ' Ingresar comprobantes imputados
                    ' Abrir cta cte segun cliente o proveedor
                    If FTblRgt("ConfiguracionDeduccion").ToString = "Cliente" Then
                        ' Con clientes
                        ' base registro para cuenta corriente
                        SubAbrirTblBDRgt4("SELECT * FROM VCtaCteCliente WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobanteDineroProducto = " & CmbNumero.Text.Substring(18, 8) & " AND NombreClienteDineroProducto = '" & CmbClienteProveedor.Text & "' AND ReferenciaImputar <> 'SIM'")
                    ElseIf FTblRgt("ConfiguracionDeduccion").ToString = "Proveedor" Then
                        ' Con proveedores
                        ' base registro para cuenta corriente
                        SubAbrirTblBDRgt4("SELECT * FROM VCtaCteProveedor WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobanteDineroProducto = " & CmbNumero.Text.Substring(18, 8) & " AND NombreProveedorDineroProducto = '" & CmbClienteProveedor.Text & "' AND ReferenciaImputar <> 'SIM'")
                    End If
                    With TblImputarCP
                        .Enabled = True
                        .Items.Clear()
                        For Ciclo = 0 To TTblRgt4.Rows.Count - 1
                            Dim FTblRgt4 As DataRow = TTblRgt4.Rows(Ciclo)
                            With .Items
                                Fila = .Count - 1
                                .Add(FTblRgt4("NombreComprobanteProductoImputar").ToString, Fila)
                            End With
                            Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt4("PtoVtaComprobanteImputar").ToString.Length)
                            Dim CeroNumero As New String(Chr(48), 8 - FTblRgt4("NumeroComprobanteImputar").ToString.Length)
                            .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & Separador & CeroPtoVta & FTblRgt4("PtoVtaComprobanteImputar").ToString & CeroNumero & FTblRgt4("NumeroComprobanteImputar").ToString)
                            If Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Credito").ToString)) <> 0 Then
                                .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt4("Credito").ToString, 2))
                            Else
                                .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt4("Debito").ToString, 2))
                            End If
                        Next
                    End With
                Else
                    TexImputarCP.Text = "No"
                    TblImputarCP.Enabled = False
                End If
                If CBool(FTblRgt("Valorizable").ToString) Then
                    TexValorizable.Text = "Sí"
                    ' Ingresar totales
                    TexBruto.Text = FormatNumber(FTblRgt("Bruto").ToString, 2)
                    TexDescuento.Text = FormatNumber(FTblRgt("DescuentoValorGlobal").ToString, 2)
                    TexSubTotal.Text = FormatNumber(FTblRgt("Subtotal").ToString, 2)
                    TexTotalImpuesto.Text = FormatNumber(FTblRgt("Impuestos").ToString, 2)
                    TexTotal.Text = FormatNumber(FTblRgt("Total").ToString, 2)
                Else
                    TexValorizable.Text = "No"
                End If
                If CBool(FTblRgt("MedidaVenta").ToString) Then
                    TexMedida.Text = "Venta"
                Else
                    TexMedida.Text = "Compra"
                End If
                ' Ingresar productos
                With TblProducto
                    .Items.Clear()
                    For Ciclo = 0 To TTblRgt2.Rows.Count - 1
                        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(Ciclo)
                        Fila = .Items.Count - 1
                        .Items.Add(FTblRgt2("NombreProducto").ToString, Fila)
                        .Items(Fila + 1).SubItems.Add(FTblRgt2("Cantidad").ToString)
                        .Items(Fila + 1).SubItems.Add(FTblRgt2("Medida").ToString)
                        .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt2("PrecioSinImpuestos").ToString, CantidadDecimalPrecio))
                        .Items(Fila + 1).SubItems.Add(FTblRgt2("PrecioConImpuesto").ToString)
                        .Items(Fila + 1).SubItems.Add(FormatNumber(Val(FnFormulaNumeroComaPorPunto(FTblRgt2("PrecioSinImpuestos").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt2("Cantidad").ToString)), 2))
                        .Items(Fila + 1).SubItems.Add(FTblRgt2("Deposito").ToString)
                        .Items(Fila + 1).SubItems.Add(FTblRgt2("Observacion").ToString)
                    Next
                End With
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaCP.TabPages.Item(0).Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        For Each c As Control In Me.OrejaCP.TabPages.Item(1).Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TblProducto.Items.Clear()
        TblImputarCP.Items.Clear()
        TblCuentaImputar.Items.Clear()
        TexUsuario.Text = ""
    End Sub

    Private Sub TblProducto_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblProducto.ColumnClick
        Dim TipoVariable As String
        If e.Column = 1 Or e.Column > 3 And e.Column < 5 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblProducto, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub TblCuentaImputar_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblCuentaImputar.ColumnClick
        Dim TipoVariable As String
        If e.Column = 1 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblCuentaImputar, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub TblImputarCP_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblImputarCP.ColumnClick
        Dim TipoVariable As String
        If e.Column = 2 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblImputarCP, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub CEComprobanteProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto")
            ' combinada comprobante
            CmbComprobante.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbComprobante.Items.Add(FTbl("NombreComprobanteProducto").ToString)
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

End Class
