Public Class PUsuario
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
    Friend WithEvents EqtSeleccionUsuario As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents OrejaPermiso As System.Windows.Forms.TabControl
    Friend WithEvents OrejaPermisoListado As System.Windows.Forms.TabPage
    Friend WithEvents OrejaPermisoComprobantes As System.Windows.Forms.TabPage
    Friend WithEvents OrejaPermisoDatos As System.Windows.Forms.TabPage
    Friend WithEvents CheckCierreXY As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCCliente As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNCliente As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNVendedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCVendedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCProveedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNProveedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNCuentaCompra As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCCuentaCompra As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNRubroProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCRubroProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNFamilia As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCFamilia As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCListaPrecio As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNListaPrecio As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNPrecioLista As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCPrecioLista As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCPrecioCliente As System.Windows.Forms.CheckBox
    Friend WithEvents OrejaPermisoTareas As System.Windows.Forms.TabPage
    Friend WithEvents CmbUsuario As System.Windows.Forms.ComboBox
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents CheckEValorBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCResumenBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckTableroControl As System.Windows.Forms.CheckBox
    Friend WithEvents CheckMPrecio As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCComisionVendedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLVendedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLDeposito As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLRubro As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLCtaCompra As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLTransporte As System.Windows.Forms.CheckBox
    Friend WithEvents OrejaPermisoDatos2 As System.Windows.Forms.TabPage
    Friend WithEvents CheckNEmpresa As System.Windows.Forms.CheckBox
    Friend WithEvents CheckMDocumento As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCompactarBD As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCImpositiva As System.Windows.Forms.CheckBox
    Friend WithEvents CheckMImpuesto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNDeposito As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCDeposito As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNImpuesto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCImpuesto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckAExistencia As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCSaldoProveedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCSaldoCliente As System.Windows.Forms.CheckBox
    Friend WithEvents CheckMExistencia As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCSaldoBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBValorEconomico As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCExistencia As System.Windows.Forms.CheckBox
    Friend WithEvents CheckRComprobanteProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckEComprobanteProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNTipoValor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCTipoValor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNComprobanteDinero As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCComprobanteDinero As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNComprobanteProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCComprobanteProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCEComprobanteDinero As System.Windows.Forms.CheckBox
    Friend WithEvents CheckRComprobanteDinero As System.Windows.Forms.CheckBox
    Friend WithEvents CheckEComprobanteDinero As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCEComprobanteProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLResumenDeudor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLDeudores As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLProveedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLCliente As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLCheque As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLLibroIVACompra As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLLibroIVAVenta As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLComprobanteDinero As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLResumenAcreedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLSaldoProveedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLAcreedores As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLSaldoCliente As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLResumenBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLComisionVendedor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLExistenciaProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLPtoPdoProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNTransporte As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCTransporte As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNPrecioCliente As System.Windows.Forms.CheckBox
    Friend WithEvents CheckLComprobanteProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNImpositiva As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNNumeracion As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCNumeracion As System.Windows.Forms.CheckBox
    Friend WithEvents CheckNActivacion As System.Windows.Forms.CheckBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.OrejaPermiso = New System.Windows.Forms.TabControl
        Me.OrejaPermisoTareas = New System.Windows.Forms.TabPage
        Me.CheckTableroControl = New System.Windows.Forms.CheckBox
        Me.CheckCComisionVendedor = New System.Windows.Forms.CheckBox
        Me.CheckMPrecio = New System.Windows.Forms.CheckBox
        Me.CheckCResumenBanco = New System.Windows.Forms.CheckBox
        Me.CheckEValorBanco = New System.Windows.Forms.CheckBox
        Me.CheckCSaldoBanco = New System.Windows.Forms.CheckBox
        Me.CheckBValorEconomico = New System.Windows.Forms.CheckBox
        Me.CheckCExistencia = New System.Windows.Forms.CheckBox
        Me.CheckAExistencia = New System.Windows.Forms.CheckBox
        Me.CheckMExistencia = New System.Windows.Forms.CheckBox
        Me.CheckCSaldoProveedor = New System.Windows.Forms.CheckBox
        Me.CheckCSaldoCliente = New System.Windows.Forms.CheckBox
        Me.OrejaPermisoComprobantes = New System.Windows.Forms.TabPage
        Me.CheckNNumeracion = New System.Windows.Forms.CheckBox
        Me.CheckCNumeracion = New System.Windows.Forms.CheckBox
        Me.CheckNTipoValor = New System.Windows.Forms.CheckBox
        Me.CheckCTipoValor = New System.Windows.Forms.CheckBox
        Me.CheckNComprobanteDinero = New System.Windows.Forms.CheckBox
        Me.CheckCComprobanteDinero = New System.Windows.Forms.CheckBox
        Me.CheckNComprobanteProducto = New System.Windows.Forms.CheckBox
        Me.CheckCComprobanteProducto = New System.Windows.Forms.CheckBox
        Me.CheckCEComprobanteDinero = New System.Windows.Forms.CheckBox
        Me.CheckRComprobanteDinero = New System.Windows.Forms.CheckBox
        Me.CheckEComprobanteDinero = New System.Windows.Forms.CheckBox
        Me.CheckCierreXY = New System.Windows.Forms.CheckBox
        Me.CheckCEComprobanteProducto = New System.Windows.Forms.CheckBox
        Me.CheckRComprobanteProducto = New System.Windows.Forms.CheckBox
        Me.CheckEComprobanteProducto = New System.Windows.Forms.CheckBox
        Me.OrejaPermisoListado = New System.Windows.Forms.TabPage
        Me.CheckLTransporte = New System.Windows.Forms.CheckBox
        Me.CheckLCtaCompra = New System.Windows.Forms.CheckBox
        Me.CheckLRubro = New System.Windows.Forms.CheckBox
        Me.CheckLPtoPdoProducto = New System.Windows.Forms.CheckBox
        Me.CheckLDeposito = New System.Windows.Forms.CheckBox
        Me.CheckLComisionVendedor = New System.Windows.Forms.CheckBox
        Me.CheckLVendedor = New System.Windows.Forms.CheckBox
        Me.CheckLBanco = New System.Windows.Forms.CheckBox
        Me.CheckLExistenciaProducto = New System.Windows.Forms.CheckBox
        Me.CheckLProducto = New System.Windows.Forms.CheckBox
        Me.CheckLProveedor = New System.Windows.Forms.CheckBox
        Me.CheckLCliente = New System.Windows.Forms.CheckBox
        Me.CheckLResumenBanco = New System.Windows.Forms.CheckBox
        Me.CheckLCheque = New System.Windows.Forms.CheckBox
        Me.CheckLLibroIVACompra = New System.Windows.Forms.CheckBox
        Me.CheckLLibroIVAVenta = New System.Windows.Forms.CheckBox
        Me.CheckLComprobanteDinero = New System.Windows.Forms.CheckBox
        Me.CheckLComprobanteProducto = New System.Windows.Forms.CheckBox
        Me.CheckLResumenAcreedor = New System.Windows.Forms.CheckBox
        Me.CheckLSaldoProveedor = New System.Windows.Forms.CheckBox
        Me.CheckLAcreedores = New System.Windows.Forms.CheckBox
        Me.CheckLResumenDeudor = New System.Windows.Forms.CheckBox
        Me.CheckLSaldoCliente = New System.Windows.Forms.CheckBox
        Me.CheckLDeudores = New System.Windows.Forms.CheckBox
        Me.OrejaPermisoDatos = New System.Windows.Forms.TabPage
        Me.CheckNPrecioCliente = New System.Windows.Forms.CheckBox
        Me.CheckCPrecioCliente = New System.Windows.Forms.CheckBox
        Me.CheckNProducto = New System.Windows.Forms.CheckBox
        Me.CheckCProducto = New System.Windows.Forms.CheckBox
        Me.CheckNCuentaCompra = New System.Windows.Forms.CheckBox
        Me.CheckCCuentaCompra = New System.Windows.Forms.CheckBox
        Me.CheckNPrecioLista = New System.Windows.Forms.CheckBox
        Me.CheckCPrecioLista = New System.Windows.Forms.CheckBox
        Me.CheckNListaPrecio = New System.Windows.Forms.CheckBox
        Me.CheckCListaPrecio = New System.Windows.Forms.CheckBox
        Me.CheckNFamilia = New System.Windows.Forms.CheckBox
        Me.CheckCFamilia = New System.Windows.Forms.CheckBox
        Me.CheckNRubroProducto = New System.Windows.Forms.CheckBox
        Me.CheckCRubroProducto = New System.Windows.Forms.CheckBox
        Me.CheckNProveedor = New System.Windows.Forms.CheckBox
        Me.CheckCProveedor = New System.Windows.Forms.CheckBox
        Me.CheckNTransporte = New System.Windows.Forms.CheckBox
        Me.CheckCTransporte = New System.Windows.Forms.CheckBox
        Me.CheckNVendedor = New System.Windows.Forms.CheckBox
        Me.CheckCVendedor = New System.Windows.Forms.CheckBox
        Me.CheckNCliente = New System.Windows.Forms.CheckBox
        Me.CheckCCliente = New System.Windows.Forms.CheckBox
        Me.OrejaPermisoDatos2 = New System.Windows.Forms.TabPage
        Me.CheckCImpuesto = New System.Windows.Forms.CheckBox
        Me.CheckNBanco = New System.Windows.Forms.CheckBox
        Me.CheckCBanco = New System.Windows.Forms.CheckBox
        Me.CheckNImpositiva = New System.Windows.Forms.CheckBox
        Me.CheckCImpositiva = New System.Windows.Forms.CheckBox
        Me.CheckMImpuesto = New System.Windows.Forms.CheckBox
        Me.CheckNDeposito = New System.Windows.Forms.CheckBox
        Me.CheckCDeposito = New System.Windows.Forms.CheckBox
        Me.CheckNImpuesto = New System.Windows.Forms.CheckBox
        Me.CheckNActivacion = New System.Windows.Forms.CheckBox
        Me.CheckCompactarBD = New System.Windows.Forms.CheckBox
        Me.CheckMDocumento = New System.Windows.Forms.CheckBox
        Me.CheckNEmpresa = New System.Windows.Forms.CheckBox
        Me.EqtSeleccionUsuario = New System.Windows.Forms.Label
        Me.CmbUsuario = New System.Windows.Forms.ComboBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.OrejaPermiso.SuspendLayout()
        Me.OrejaPermisoTareas.SuspendLayout()
        Me.OrejaPermisoComprobantes.SuspendLayout()
        Me.OrejaPermisoListado.SuspendLayout()
        Me.OrejaPermisoDatos.SuspendLayout()
        Me.OrejaPermisoDatos2.SuspendLayout()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'OrejaPermiso
        '
        Me.OrejaPermiso.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaPermiso.Controls.Add(Me.OrejaPermisoTareas)
        Me.OrejaPermiso.Controls.Add(Me.OrejaPermisoComprobantes)
        Me.OrejaPermiso.Controls.Add(Me.OrejaPermisoListado)
        Me.OrejaPermiso.Controls.Add(Me.OrejaPermisoDatos)
        Me.OrejaPermiso.Controls.Add(Me.OrejaPermisoDatos2)
        Me.OrejaPermiso.Location = New System.Drawing.Point(16, 48)
        Me.OrejaPermiso.Name = "OrejaPermiso"
        Me.OrejaPermiso.SelectedIndex = 0
        Me.OrejaPermiso.Size = New System.Drawing.Size(568, 344)
        Me.OrejaPermiso.TabIndex = 0
        '
        'OrejaPermisoTareas
        '
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckTableroControl)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckCComisionVendedor)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckMPrecio)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckCResumenBanco)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckEValorBanco)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckCSaldoBanco)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckBValorEconomico)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckCExistencia)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckAExistencia)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckMExistencia)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckCSaldoProveedor)
        Me.OrejaPermisoTareas.Controls.Add(Me.CheckCSaldoCliente)
        Me.OrejaPermisoTareas.Location = New System.Drawing.Point(4, 22)
        Me.OrejaPermisoTareas.Name = "OrejaPermisoTareas"
        Me.OrejaPermisoTareas.Size = New System.Drawing.Size(560, 318)
        Me.OrejaPermisoTareas.TabIndex = 1
        Me.OrejaPermisoTareas.Text = "Tareas"
        '
        'CheckTableroControl
        '
        Me.CheckTableroControl.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckTableroControl.Location = New System.Drawing.Point(296, 192)
        Me.CheckTableroControl.Name = "CheckTableroControl"
        Me.CheckTableroControl.Size = New System.Drawing.Size(232, 16)
        Me.CheckTableroControl.TabIndex = 13
        Me.CheckTableroControl.Text = "&Tablero de control"
        '
        'CheckCComisionVendedor
        '
        Me.CheckCComisionVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCComisionVendedor.Location = New System.Drawing.Point(296, 168)
        Me.CheckCComisionVendedor.Name = "CheckCComisionVendedor"
        Me.CheckCComisionVendedor.Size = New System.Drawing.Size(232, 16)
        Me.CheckCComisionVendedor.TabIndex = 12
        Me.CheckCComisionVendedor.Text = "Calcular comisiones de &vendedores"
        '
        'CheckMPrecio
        '
        Me.CheckMPrecio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckMPrecio.Location = New System.Drawing.Point(296, 144)
        Me.CheckMPrecio.Name = "CheckMPrecio"
        Me.CheckMPrecio.Size = New System.Drawing.Size(232, 16)
        Me.CheckMPrecio.TabIndex = 11
        Me.CheckMPrecio.Text = "Macro-modificar precios de &productos"
        '
        'CheckCResumenBanco
        '
        Me.CheckCResumenBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCResumenBanco.Location = New System.Drawing.Point(296, 120)
        Me.CheckCResumenBanco.Name = "CheckCResumenBanco"
        Me.CheckCResumenBanco.Size = New System.Drawing.Size(232, 16)
        Me.CheckCResumenBanco.TabIndex = 10
        Me.CheckCResumenBanco.Text = "Consulta &resumen de bancos"
        '
        'CheckEValorBanco
        '
        Me.CheckEValorBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckEValorBanco.Location = New System.Drawing.Point(32, 192)
        Me.CheckEValorBanco.Name = "CheckEValorBanco"
        Me.CheckEValorBanco.Size = New System.Drawing.Size(232, 16)
        Me.CheckEValorBanco.TabIndex = 9
        Me.CheckEValorBanco.Text = "&Extracción de valores económicos del banco"
        '
        'CheckCSaldoBanco
        '
        Me.CheckCSaldoBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCSaldoBanco.Location = New System.Drawing.Point(296, 96)
        Me.CheckCSaldoBanco.Name = "CheckCSaldoBanco"
        Me.CheckCSaldoBanco.Size = New System.Drawing.Size(232, 16)
        Me.CheckCSaldoBanco.TabIndex = 8
        Me.CheckCSaldoBanco.Text = "Consulta &saldos de bancos"
        '
        'CheckBValorEconomico
        '
        Me.CheckBValorEconomico.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckBValorEconomico.Location = New System.Drawing.Point(296, 72)
        Me.CheckBValorEconomico.Name = "CheckBValorEconomico"
        Me.CheckBValorEconomico.Size = New System.Drawing.Size(232, 16)
        Me.CheckBValorEconomico.TabIndex = 7
        Me.CheckBValorEconomico.Text = "Busqueda de &valores económicos"
        '
        'CheckCExistencia
        '
        Me.CheckCExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCExistencia.Location = New System.Drawing.Point(32, 168)
        Me.CheckCExistencia.Name = "CheckCExistencia"
        Me.CheckCExistencia.Size = New System.Drawing.Size(232, 16)
        Me.CheckCExistencia.TabIndex = 6
        Me.CheckCExistencia.Text = "Consulta &existencias de productos"
        '
        'CheckAExistencia
        '
        Me.CheckAExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckAExistencia.Location = New System.Drawing.Point(32, 144)
        Me.CheckAExistencia.Name = "CheckAExistencia"
        Me.CheckAExistencia.Size = New System.Drawing.Size(232, 16)
        Me.CheckAExistencia.TabIndex = 5
        Me.CheckAExistencia.Text = "&Ajustes de productos en existencia"
        '
        'CheckMExistencia
        '
        Me.CheckMExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckMExistencia.Location = New System.Drawing.Point(32, 120)
        Me.CheckMExistencia.Name = "CheckMExistencia"
        Me.CheckMExistencia.Size = New System.Drawing.Size(232, 16)
        Me.CheckMExistencia.TabIndex = 4
        Me.CheckMExistencia.Text = "&Movimiento de productos entre depósitos"
        '
        'CheckCSaldoProveedor
        '
        Me.CheckCSaldoProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCSaldoProveedor.Location = New System.Drawing.Point(32, 96)
        Me.CheckCSaldoProveedor.Name = "CheckCSaldoProveedor"
        Me.CheckCSaldoProveedor.Size = New System.Drawing.Size(232, 16)
        Me.CheckCSaldoProveedor.TabIndex = 3
        Me.CheckCSaldoProveedor.Text = "Consulta saldos acreedores &proveedores"
        '
        'CheckCSaldoCliente
        '
        Me.CheckCSaldoCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCSaldoCliente.Location = New System.Drawing.Point(32, 72)
        Me.CheckCSaldoCliente.Name = "CheckCSaldoCliente"
        Me.CheckCSaldoCliente.Size = New System.Drawing.Size(232, 16)
        Me.CheckCSaldoCliente.TabIndex = 2
        Me.CheckCSaldoCliente.Text = "Consulta saldos deudores &clientes"
        '
        'OrejaPermisoComprobantes
        '
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckNNumeracion)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckCNumeracion)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckNTipoValor)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckCTipoValor)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckNComprobanteDinero)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckCComprobanteDinero)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckNComprobanteProducto)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckCComprobanteProducto)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckCEComprobanteDinero)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckRComprobanteDinero)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckEComprobanteDinero)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckCierreXY)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckCEComprobanteProducto)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckRComprobanteProducto)
        Me.OrejaPermisoComprobantes.Controls.Add(Me.CheckEComprobanteProducto)
        Me.OrejaPermisoComprobantes.Location = New System.Drawing.Point(4, 22)
        Me.OrejaPermisoComprobantes.Name = "OrejaPermisoComprobantes"
        Me.OrejaPermisoComprobantes.Size = New System.Drawing.Size(560, 318)
        Me.OrejaPermisoComprobantes.TabIndex = 3
        Me.OrejaPermisoComprobantes.Text = "Comprobantes"
        '
        'CheckNNumeracion
        '
        Me.CheckNNumeracion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNNumeracion.Location = New System.Drawing.Point(272, 248)
        Me.CheckNNumeracion.Name = "CheckNNumeracion"
        Me.CheckNNumeracion.Size = New System.Drawing.Size(272, 16)
        Me.CheckNNumeracion.TabIndex = 42
        Me.CheckNNumeracion.Text = "Nuevo/Modificar/Eliminar numer. de comprobantes"
        '
        'CheckCNumeracion
        '
        Me.CheckCNumeracion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCNumeracion.Location = New System.Drawing.Point(272, 224)
        Me.CheckCNumeracion.Name = "CheckCNumeracion"
        Me.CheckCNumeracion.Size = New System.Drawing.Size(272, 16)
        Me.CheckCNumeracion.TabIndex = 41
        Me.CheckCNumeracion.Text = "Consultar numeración de comprobantes"
        '
        'CheckNTipoValor
        '
        Me.CheckNTipoValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNTipoValor.Location = New System.Drawing.Point(272, 184)
        Me.CheckNTipoValor.Name = "CheckNTipoValor"
        Me.CheckNTipoValor.Size = New System.Drawing.Size(272, 16)
        Me.CheckNTipoValor.TabIndex = 38
        Me.CheckNTipoValor.Text = "Nuevo/Modificar/Eliminar tipo de va&lores económicos"
        '
        'CheckCTipoValor
        '
        Me.CheckCTipoValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCTipoValor.Location = New System.Drawing.Point(272, 160)
        Me.CheckCTipoValor.Name = "CheckCTipoValor"
        Me.CheckCTipoValor.Size = New System.Drawing.Size(272, 16)
        Me.CheckCTipoValor.TabIndex = 37
        Me.CheckCTipoValor.Text = "Consultar &tipo de valores económicos"
        '
        'CheckNComprobanteDinero
        '
        Me.CheckNComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNComprobanteDinero.Location = New System.Drawing.Point(272, 120)
        Me.CheckNComprobanteDinero.Name = "CheckNComprobanteDinero"
        Me.CheckNComprobanteDinero.Size = New System.Drawing.Size(272, 16)
        Me.CheckNComprobanteDinero.TabIndex = 36
        Me.CheckNComprobanteDinero.Text = "Nuevo/Modificar/&Eliminar c. comprobante de dinero"
        '
        'CheckCComprobanteDinero
        '
        Me.CheckCComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCComprobanteDinero.Location = New System.Drawing.Point(272, 96)
        Me.CheckCComprobanteDinero.Name = "CheckCComprobanteDinero"
        Me.CheckCComprobanteDinero.Size = New System.Drawing.Size(272, 16)
        Me.CheckCComprobanteDinero.TabIndex = 35
        Me.CheckCComprobanteDinero.Text = "Consultar configuración comprobante de &dinero"
        '
        'CheckNComprobanteProducto
        '
        Me.CheckNComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNComprobanteProducto.Location = New System.Drawing.Point(272, 56)
        Me.CheckNComprobanteProducto.Name = "CheckNComprobanteProducto"
        Me.CheckNComprobanteProducto.Size = New System.Drawing.Size(272, 16)
        Me.CheckNComprobanteProducto.TabIndex = 34
        Me.CheckNComprobanteProducto.Text = "&Nuevo/Modificar/Eliminar c. comprobante de prod."
        '
        'CheckCComprobanteProducto
        '
        Me.CheckCComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCComprobanteProducto.Location = New System.Drawing.Point(272, 32)
        Me.CheckCComprobanteProducto.Name = "CheckCComprobanteProducto"
        Me.CheckCComprobanteProducto.Size = New System.Drawing.Size(272, 16)
        Me.CheckCComprobanteProducto.TabIndex = 33
        Me.CheckCComprobanteProducto.Text = "Consultar configuración comprobante de &producto"
        '
        'CheckCEComprobanteDinero
        '
        Me.CheckCEComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCEComprobanteDinero.Location = New System.Drawing.Point(16, 216)
        Me.CheckCEComprobanteDinero.Name = "CheckCEComprobanteDinero"
        Me.CheckCEComprobanteDinero.Size = New System.Drawing.Size(232, 16)
        Me.CheckCEComprobanteDinero.TabIndex = 32
        Me.CheckCEComprobanteDinero.Text = "Consultar compro&bante de dinero"
        '
        'CheckRComprobanteDinero
        '
        Me.CheckRComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckRComprobanteDinero.Location = New System.Drawing.Point(16, 192)
        Me.CheckRComprobanteDinero.Name = "CheckRComprobanteDinero"
        Me.CheckRComprobanteDinero.Size = New System.Drawing.Size(232, 16)
        Me.CheckRComprobanteDinero.TabIndex = 31
        Me.CheckRComprobanteDinero.Text = "Reimprimir comprobante de diner&o"
        '
        'CheckEComprobanteDinero
        '
        Me.CheckEComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckEComprobanteDinero.Location = New System.Drawing.Point(16, 168)
        Me.CheckEComprobanteDinero.Name = "CheckEComprobanteDinero"
        Me.CheckEComprobanteDinero.Size = New System.Drawing.Size(232, 16)
        Me.CheckEComprobanteDinero.TabIndex = 30
        Me.CheckEComprobanteDinero.Text = "Emitir co&mprobante de dinero"
        '
        'CheckCierreXY
        '
        Me.CheckCierreXY.Enabled = False
        Me.CheckCierreXY.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCierreXY.Location = New System.Drawing.Point(16, 120)
        Me.CheckCierreXY.Name = "CheckCierreXY"
        Me.CheckCierreXY.Size = New System.Drawing.Size(232, 16)
        Me.CheckCierreXY.TabIndex = 28
        Me.CheckCierreXY.Text = "&Generar cierre X y/o Z para controlador fiscal"
        '
        'CheckCEComprobanteProducto
        '
        Me.CheckCEComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCEComprobanteProducto.Location = New System.Drawing.Point(16, 96)
        Me.CheckCEComprobanteProducto.Name = "CheckCEComprobanteProducto"
        Me.CheckCEComprobanteProducto.Size = New System.Drawing.Size(232, 16)
        Me.CheckCEComprobanteProducto.TabIndex = 27
        Me.CheckCEComprobanteProducto.Text = "&Consultar comprobante de producto"
        '
        'CheckRComprobanteProducto
        '
        Me.CheckRComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckRComprobanteProducto.Location = New System.Drawing.Point(16, 72)
        Me.CheckRComprobanteProducto.Name = "CheckRComprobanteProducto"
        Me.CheckRComprobanteProducto.Size = New System.Drawing.Size(232, 16)
        Me.CheckRComprobanteProducto.TabIndex = 26
        Me.CheckRComprobanteProducto.Text = "&Reimprimir comprobante de producto"
        '
        'CheckEComprobanteProducto
        '
        Me.CheckEComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckEComprobanteProducto.Location = New System.Drawing.Point(16, 48)
        Me.CheckEComprobanteProducto.Name = "CheckEComprobanteProducto"
        Me.CheckEComprobanteProducto.Size = New System.Drawing.Size(232, 16)
        Me.CheckEComprobanteProducto.TabIndex = 25
        Me.CheckEComprobanteProducto.Text = "&Emitir comprobante de producto"
        '
        'OrejaPermisoListado
        '
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLTransporte)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLCtaCompra)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLRubro)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLPtoPdoProducto)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLDeposito)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLComisionVendedor)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLVendedor)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLBanco)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLExistenciaProducto)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLProducto)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLProveedor)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLCliente)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLResumenBanco)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLCheque)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLLibroIVACompra)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLLibroIVAVenta)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLComprobanteDinero)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLComprobanteProducto)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLResumenAcreedor)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLSaldoProveedor)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLAcreedores)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLResumenDeudor)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLSaldoCliente)
        Me.OrejaPermisoListado.Controls.Add(Me.CheckLDeudores)
        Me.OrejaPermisoListado.Location = New System.Drawing.Point(4, 22)
        Me.OrejaPermisoListado.Name = "OrejaPermisoListado"
        Me.OrejaPermisoListado.Size = New System.Drawing.Size(560, 318)
        Me.OrejaPermisoListado.TabIndex = 2
        Me.OrejaPermisoListado.Text = "Listado"
        '
        'CheckLTransporte
        '
        Me.CheckLTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLTransporte.Location = New System.Drawing.Point(272, 280)
        Me.CheckLTransporte.Name = "CheckLTransporte"
        Me.CheckLTransporte.Size = New System.Drawing.Size(232, 16)
        Me.CheckLTransporte.TabIndex = 32
        Me.CheckLTransporte.Text = "Listado de &transportistas"
        '
        'CheckLCtaCompra
        '
        Me.CheckLCtaCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLCtaCompra.Location = New System.Drawing.Point(272, 256)
        Me.CheckLCtaCompra.Name = "CheckLCtaCompra"
        Me.CheckLCtaCompra.Size = New System.Drawing.Size(232, 16)
        Me.CheckLCtaCompra.TabIndex = 31
        Me.CheckLCtaCompra.Text = "Listad&o de cuentas de compras"
        '
        'CheckLRubro
        '
        Me.CheckLRubro.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLRubro.Location = New System.Drawing.Point(288, 232)
        Me.CheckLRubro.Name = "CheckLRubro"
        Me.CheckLRubro.Size = New System.Drawing.Size(232, 16)
        Me.CheckLRubro.TabIndex = 30
        Me.CheckLRubro.Text = "Listado &por rubros"
        '
        'CheckLPtoPdoProducto
        '
        Me.CheckLPtoPdoProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLPtoPdoProducto.Location = New System.Drawing.Point(288, 208)
        Me.CheckLPtoPdoProducto.Name = "CheckLPtoPdoProducto"
        Me.CheckLPtoPdoProducto.Size = New System.Drawing.Size(232, 16)
        Me.CheckLPtoPdoProducto.TabIndex = 29
        Me.CheckLPtoPdoProducto.Text = "Listado de p&unto de pedido de productos"
        '
        'CheckLDeposito
        '
        Me.CheckLDeposito.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLDeposito.Location = New System.Drawing.Point(288, 160)
        Me.CheckLDeposito.Name = "CheckLDeposito"
        Me.CheckLDeposito.Size = New System.Drawing.Size(232, 16)
        Me.CheckLDeposito.TabIndex = 28
        Me.CheckLDeposito.Text = "Listado de depósi&tos"
        '
        'CheckLComisionVendedor
        '
        Me.CheckLComisionVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLComisionVendedor.Location = New System.Drawing.Point(272, 112)
        Me.CheckLComisionVendedor.Name = "CheckLComisionVendedor"
        Me.CheckLComisionVendedor.Size = New System.Drawing.Size(232, 16)
        Me.CheckLComisionVendedor.TabIndex = 27
        Me.CheckLComisionVendedor.Text = "Listado de comisiones de ve&ndedores"
        '
        'CheckLVendedor
        '
        Me.CheckLVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLVendedor.Location = New System.Drawing.Point(272, 88)
        Me.CheckLVendedor.Name = "CheckLVendedor"
        Me.CheckLVendedor.Size = New System.Drawing.Size(232, 16)
        Me.CheckLVendedor.TabIndex = 26
        Me.CheckLVendedor.Text = "Listado de &vendedores"
        '
        'CheckLBanco
        '
        Me.CheckLBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLBanco.Location = New System.Drawing.Point(16, 256)
        Me.CheckLBanco.Name = "CheckLBanco"
        Me.CheckLBanco.Size = New System.Drawing.Size(232, 16)
        Me.CheckLBanco.TabIndex = 25
        Me.CheckLBanco.Text = "Listado de &bancos"
        '
        'CheckLExistenciaProducto
        '
        Me.CheckLExistenciaProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLExistenciaProducto.Location = New System.Drawing.Point(288, 184)
        Me.CheckLExistenciaProducto.Name = "CheckLExistenciaProducto"
        Me.CheckLExistenciaProducto.Size = New System.Drawing.Size(232, 16)
        Me.CheckLExistenciaProducto.TabIndex = 24
        Me.CheckLExistenciaProducto.Text = "Listado de &existencia de productos"
        '
        'CheckLProducto
        '
        Me.CheckLProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLProducto.Location = New System.Drawing.Point(288, 136)
        Me.CheckLProducto.Name = "CheckLProducto"
        Me.CheckLProducto.Size = New System.Drawing.Size(232, 16)
        Me.CheckLProducto.TabIndex = 23
        Me.CheckLProducto.Text = "Lis&tado de productos"
        '
        'CheckLProveedor
        '
        Me.CheckLProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLProveedor.Location = New System.Drawing.Point(272, 64)
        Me.CheckLProveedor.Name = "CheckLProveedor"
        Me.CheckLProveedor.Size = New System.Drawing.Size(232, 16)
        Me.CheckLProveedor.TabIndex = 22
        Me.CheckLProveedor.Text = "Li&stado de proveedores"
        '
        'CheckLCliente
        '
        Me.CheckLCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLCliente.Location = New System.Drawing.Point(272, 40)
        Me.CheckLCliente.Name = "CheckLCliente"
        Me.CheckLCliente.Size = New System.Drawing.Size(232, 16)
        Me.CheckLCliente.TabIndex = 21
        Me.CheckLCliente.Text = "L&istado de clientes"
        '
        'CheckLResumenBanco
        '
        Me.CheckLResumenBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLResumenBanco.Location = New System.Drawing.Point(272, 16)
        Me.CheckLResumenBanco.Name = "CheckLResumenBanco"
        Me.CheckLResumenBanco.Size = New System.Drawing.Size(232, 16)
        Me.CheckLResumenBanco.TabIndex = 20
        Me.CheckLResumenBanco.Text = "Listado resúmen de &bancos"
        '
        'CheckLCheque
        '
        Me.CheckLCheque.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLCheque.Location = New System.Drawing.Point(16, 280)
        Me.CheckLCheque.Name = "CheckLCheque"
        Me.CheckLCheque.Size = New System.Drawing.Size(232, 16)
        Me.CheckLCheque.TabIndex = 19
        Me.CheckLCheque.Text = "Listado c&heques"
        '
        'CheckLLibroIVACompra
        '
        Me.CheckLLibroIVACompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLLibroIVACompra.Location = New System.Drawing.Point(16, 232)
        Me.CheckLLibroIVACompra.Name = "CheckLLibroIVACompra"
        Me.CheckLLibroIVACompra.Size = New System.Drawing.Size(232, 16)
        Me.CheckLLibroIVACompra.TabIndex = 18
        Me.CheckLLibroIVACompra.Text = "Listado IVA co&mpras"
        '
        'CheckLLibroIVAVenta
        '
        Me.CheckLLibroIVAVenta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLLibroIVAVenta.Location = New System.Drawing.Point(16, 208)
        Me.CheckLLibroIVAVenta.Name = "CheckLLibroIVAVenta"
        Me.CheckLLibroIVAVenta.Size = New System.Drawing.Size(232, 16)
        Me.CheckLLibroIVAVenta.TabIndex = 17
        Me.CheckLLibroIVAVenta.Text = "Listado IVA &ventas"
        '
        'CheckLComprobanteDinero
        '
        Me.CheckLComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLComprobanteDinero.Location = New System.Drawing.Point(16, 184)
        Me.CheckLComprobanteDinero.Name = "CheckLComprobanteDinero"
        Me.CheckLComprobanteDinero.Size = New System.Drawing.Size(232, 16)
        Me.CheckLComprobanteDinero.TabIndex = 16
        Me.CheckLComprobanteDinero.Text = "Listado de comprobantes de &dinero"
        '
        'CheckLComprobanteProducto
        '
        Me.CheckLComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLComprobanteProducto.Location = New System.Drawing.Point(16, 160)
        Me.CheckLComprobanteProducto.Name = "CheckLComprobanteProducto"
        Me.CheckLComprobanteProducto.Size = New System.Drawing.Size(232, 16)
        Me.CheckLComprobanteProducto.TabIndex = 15
        Me.CheckLComprobanteProducto.Text = "&Listado de comprobantes de productos"
        '
        'CheckLResumenAcreedor
        '
        Me.CheckLResumenAcreedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLResumenAcreedor.Location = New System.Drawing.Point(16, 136)
        Me.CheckLResumenAcreedor.Name = "CheckLResumenAcreedor"
        Me.CheckLResumenAcreedor.Size = New System.Drawing.Size(232, 16)
        Me.CheckLResumenAcreedor.TabIndex = 14
        Me.CheckLResumenAcreedor.Text = "Listado re&sumen acreedor"
        '
        'CheckLSaldoProveedor
        '
        Me.CheckLSaldoProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLSaldoProveedor.Location = New System.Drawing.Point(16, 112)
        Me.CheckLSaldoProveedor.Name = "CheckLSaldoProveedor"
        Me.CheckLSaldoProveedor.Size = New System.Drawing.Size(232, 16)
        Me.CheckLSaldoProveedor.TabIndex = 13
        Me.CheckLSaldoProveedor.Text = "Listado cuenta corriente &proveedor"
        '
        'CheckLAcreedores
        '
        Me.CheckLAcreedores.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLAcreedores.Location = New System.Drawing.Point(16, 88)
        Me.CheckLAcreedores.Name = "CheckLAcreedores"
        Me.CheckLAcreedores.Size = New System.Drawing.Size(232, 16)
        Me.CheckLAcreedores.TabIndex = 12
        Me.CheckLAcreedores.Text = "Listado &Acreedores"
        '
        'CheckLResumenDeudor
        '
        Me.CheckLResumenDeudor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLResumenDeudor.Location = New System.Drawing.Point(16, 64)
        Me.CheckLResumenDeudor.Name = "CheckLResumenDeudor"
        Me.CheckLResumenDeudor.Size = New System.Drawing.Size(232, 16)
        Me.CheckLResumenDeudor.TabIndex = 11
        Me.CheckLResumenDeudor.Text = "Listado &resumen deudores"
        '
        'CheckLSaldoCliente
        '
        Me.CheckLSaldoCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLSaldoCliente.Location = New System.Drawing.Point(16, 40)
        Me.CheckLSaldoCliente.Name = "CheckLSaldoCliente"
        Me.CheckLSaldoCliente.Size = New System.Drawing.Size(232, 16)
        Me.CheckLSaldoCliente.TabIndex = 10
        Me.CheckLSaldoCliente.Text = "Listado cuenta corriente &cliente"
        '
        'CheckLDeudores
        '
        Me.CheckLDeudores.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckLDeudores.Location = New System.Drawing.Point(16, 16)
        Me.CheckLDeudores.Name = "CheckLDeudores"
        Me.CheckLDeudores.Size = New System.Drawing.Size(232, 16)
        Me.CheckLDeudores.TabIndex = 9
        Me.CheckLDeudores.Text = "Listado &deudores"
        '
        'OrejaPermisoDatos
        '
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNPrecioCliente)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCPrecioCliente)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNProducto)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCProducto)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNCuentaCompra)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCCuentaCompra)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNPrecioLista)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCPrecioLista)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNListaPrecio)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCListaPrecio)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNFamilia)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCFamilia)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNRubroProducto)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCRubroProducto)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNProveedor)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCProveedor)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNTransporte)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCTransporte)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNVendedor)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCVendedor)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckNCliente)
        Me.OrejaPermisoDatos.Controls.Add(Me.CheckCCliente)
        Me.OrejaPermisoDatos.Location = New System.Drawing.Point(4, 22)
        Me.OrejaPermisoDatos.Name = "OrejaPermisoDatos"
        Me.OrejaPermisoDatos.Size = New System.Drawing.Size(560, 318)
        Me.OrejaPermisoDatos.TabIndex = 4
        Me.OrejaPermisoDatos.Text = "Datos parte 1"
        '
        'CheckNPrecioCliente
        '
        Me.CheckNPrecioCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNPrecioCliente.Location = New System.Drawing.Point(264, 256)
        Me.CheckNPrecioCliente.Name = "CheckNPrecioCliente"
        Me.CheckNPrecioCliente.Size = New System.Drawing.Size(248, 16)
        Me.CheckNPrecioCliente.TabIndex = 83
        Me.CheckNPrecioCliente.Text = "&Nuevo/Modificar/Eliminar precios por cliente"
        '
        'CheckCPrecioCliente
        '
        Me.CheckCPrecioCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCPrecioCliente.Location = New System.Drawing.Point(264, 232)
        Me.CheckCPrecioCliente.Name = "CheckCPrecioCliente"
        Me.CheckCPrecioCliente.Size = New System.Drawing.Size(248, 16)
        Me.CheckCPrecioCliente.TabIndex = 56
        Me.CheckCPrecioCliente.Text = "&Consultar precios por cliente"
        '
        'CheckNProducto
        '
        Me.CheckNProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNProducto.Location = New System.Drawing.Point(8, 280)
        Me.CheckNProducto.Name = "CheckNProducto"
        Me.CheckNProducto.Size = New System.Drawing.Size(248, 16)
        Me.CheckNProducto.TabIndex = 54
        Me.CheckNProducto.Text = "&Nuevo/Modificar/Eliminar producto"
        '
        'CheckCProducto
        '
        Me.CheckCProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCProducto.Location = New System.Drawing.Point(8, 256)
        Me.CheckCProducto.Name = "CheckCProducto"
        Me.CheckCProducto.Size = New System.Drawing.Size(248, 16)
        Me.CheckCProducto.TabIndex = 53
        Me.CheckCProducto.Text = "&Consultar producto"
        '
        'CheckNCuentaCompra
        '
        Me.CheckNCuentaCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNCuentaCompra.Location = New System.Drawing.Point(8, 232)
        Me.CheckNCuentaCompra.Name = "CheckNCuentaCompra"
        Me.CheckNCuentaCompra.Size = New System.Drawing.Size(248, 16)
        Me.CheckNCuentaCompra.TabIndex = 52
        Me.CheckNCuentaCompra.Text = "&Nuevo/Modificar/Eliminar cuentas de compras"
        '
        'CheckCCuentaCompra
        '
        Me.CheckCCuentaCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCCuentaCompra.Location = New System.Drawing.Point(8, 208)
        Me.CheckCCuentaCompra.Name = "CheckCCuentaCompra"
        Me.CheckCCuentaCompra.Size = New System.Drawing.Size(248, 16)
        Me.CheckCCuentaCompra.TabIndex = 51
        Me.CheckCCuentaCompra.Text = "&Consultar cuentas de compras"
        '
        'CheckNPrecioLista
        '
        Me.CheckNPrecioLista.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNPrecioLista.Location = New System.Drawing.Point(264, 208)
        Me.CheckNPrecioLista.Name = "CheckNPrecioLista"
        Me.CheckNPrecioLista.Size = New System.Drawing.Size(248, 16)
        Me.CheckNPrecioLista.TabIndex = 49
        Me.CheckNPrecioLista.Text = "&Nuevo/Modificar/Eliminar precios por lista"
        '
        'CheckCPrecioLista
        '
        Me.CheckCPrecioLista.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCPrecioLista.Location = New System.Drawing.Point(264, 184)
        Me.CheckCPrecioLista.Name = "CheckCPrecioLista"
        Me.CheckCPrecioLista.Size = New System.Drawing.Size(248, 16)
        Me.CheckCPrecioLista.TabIndex = 48
        Me.CheckCPrecioLista.Text = "&Consultar precios por lista"
        '
        'CheckNListaPrecio
        '
        Me.CheckNListaPrecio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNListaPrecio.Location = New System.Drawing.Point(264, 160)
        Me.CheckNListaPrecio.Name = "CheckNListaPrecio"
        Me.CheckNListaPrecio.Size = New System.Drawing.Size(248, 16)
        Me.CheckNListaPrecio.TabIndex = 47
        Me.CheckNListaPrecio.Text = "&Nuevo/Modificar/Eliminar lista de precios"
        '
        'CheckCListaPrecio
        '
        Me.CheckCListaPrecio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCListaPrecio.Location = New System.Drawing.Point(264, 136)
        Me.CheckCListaPrecio.Name = "CheckCListaPrecio"
        Me.CheckCListaPrecio.Size = New System.Drawing.Size(248, 16)
        Me.CheckCListaPrecio.TabIndex = 46
        Me.CheckCListaPrecio.Text = "&Consultar lista de precios"
        '
        'CheckNFamilia
        '
        Me.CheckNFamilia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNFamilia.Location = New System.Drawing.Point(264, 112)
        Me.CheckNFamilia.Name = "CheckNFamilia"
        Me.CheckNFamilia.Size = New System.Drawing.Size(248, 16)
        Me.CheckNFamilia.TabIndex = 45
        Me.CheckNFamilia.Text = "&Nuevo/Modificar/Eliminar familia de productos"
        '
        'CheckCFamilia
        '
        Me.CheckCFamilia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCFamilia.Location = New System.Drawing.Point(264, 88)
        Me.CheckCFamilia.Name = "CheckCFamilia"
        Me.CheckCFamilia.Size = New System.Drawing.Size(248, 16)
        Me.CheckCFamilia.TabIndex = 44
        Me.CheckCFamilia.Text = "&Consultar familia de productos"
        '
        'CheckNRubroProducto
        '
        Me.CheckNRubroProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNRubroProducto.Location = New System.Drawing.Point(264, 64)
        Me.CheckNRubroProducto.Name = "CheckNRubroProducto"
        Me.CheckNRubroProducto.Size = New System.Drawing.Size(248, 16)
        Me.CheckNRubroProducto.TabIndex = 43
        Me.CheckNRubroProducto.Text = "&Nuevo/Modificar/Eliminar rubro de productos"
        '
        'CheckCRubroProducto
        '
        Me.CheckCRubroProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCRubroProducto.Location = New System.Drawing.Point(264, 40)
        Me.CheckCRubroProducto.Name = "CheckCRubroProducto"
        Me.CheckCRubroProducto.Size = New System.Drawing.Size(248, 16)
        Me.CheckCRubroProducto.TabIndex = 42
        Me.CheckCRubroProducto.Text = "&Consultar rubro de productos"
        '
        'CheckNProveedor
        '
        Me.CheckNProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNProveedor.Location = New System.Drawing.Point(8, 184)
        Me.CheckNProveedor.Name = "CheckNProveedor"
        Me.CheckNProveedor.Size = New System.Drawing.Size(248, 16)
        Me.CheckNProveedor.TabIndex = 41
        Me.CheckNProveedor.Text = "&Nuevo/Modificar/Eliminar proveedor"
        '
        'CheckCProveedor
        '
        Me.CheckCProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCProveedor.Location = New System.Drawing.Point(8, 160)
        Me.CheckCProveedor.Name = "CheckCProveedor"
        Me.CheckCProveedor.Size = New System.Drawing.Size(248, 16)
        Me.CheckCProveedor.TabIndex = 40
        Me.CheckCProveedor.Text = "&Consultar proveedor"
        '
        'CheckNTransporte
        '
        Me.CheckNTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNTransporte.Location = New System.Drawing.Point(8, 136)
        Me.CheckNTransporte.Name = "CheckNTransporte"
        Me.CheckNTransporte.Size = New System.Drawing.Size(248, 16)
        Me.CheckNTransporte.TabIndex = 39
        Me.CheckNTransporte.Text = "&Nuevo/Modificar/Eliminar transportista"
        '
        'CheckCTransporte
        '
        Me.CheckCTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCTransporte.Location = New System.Drawing.Point(8, 112)
        Me.CheckCTransporte.Name = "CheckCTransporte"
        Me.CheckCTransporte.Size = New System.Drawing.Size(248, 16)
        Me.CheckCTransporte.TabIndex = 38
        Me.CheckCTransporte.Text = "&Consultar transportista"
        '
        'CheckNVendedor
        '
        Me.CheckNVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNVendedor.Location = New System.Drawing.Point(8, 88)
        Me.CheckNVendedor.Name = "CheckNVendedor"
        Me.CheckNVendedor.Size = New System.Drawing.Size(248, 16)
        Me.CheckNVendedor.TabIndex = 37
        Me.CheckNVendedor.Text = "&Nuevo/Modificar/Eliminar vendedor"
        '
        'CheckCVendedor
        '
        Me.CheckCVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCVendedor.Location = New System.Drawing.Point(8, 64)
        Me.CheckCVendedor.Name = "CheckCVendedor"
        Me.CheckCVendedor.Size = New System.Drawing.Size(248, 16)
        Me.CheckCVendedor.TabIndex = 36
        Me.CheckCVendedor.Text = "&Consultar vendedor"
        '
        'CheckNCliente
        '
        Me.CheckNCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNCliente.Location = New System.Drawing.Point(8, 40)
        Me.CheckNCliente.Name = "CheckNCliente"
        Me.CheckNCliente.Size = New System.Drawing.Size(248, 16)
        Me.CheckNCliente.TabIndex = 35
        Me.CheckNCliente.Text = "&Nuevo/Modificar/Eliminar cliente"
        '
        'CheckCCliente
        '
        Me.CheckCCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCCliente.Location = New System.Drawing.Point(8, 16)
        Me.CheckCCliente.Name = "CheckCCliente"
        Me.CheckCCliente.Size = New System.Drawing.Size(248, 16)
        Me.CheckCCliente.TabIndex = 34
        Me.CheckCCliente.Text = "&Consultar cliente"
        '
        'OrejaPermisoDatos2
        '
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckCImpuesto)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckNBanco)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckCBanco)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckNImpositiva)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckCImpositiva)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckMImpuesto)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckNDeposito)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckCDeposito)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckNImpuesto)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckNActivacion)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckCompactarBD)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckMDocumento)
        Me.OrejaPermisoDatos2.Controls.Add(Me.CheckNEmpresa)
        Me.OrejaPermisoDatos2.Location = New System.Drawing.Point(4, 22)
        Me.OrejaPermisoDatos2.Name = "OrejaPermisoDatos2"
        Me.OrejaPermisoDatos2.Size = New System.Drawing.Size(560, 318)
        Me.OrejaPermisoDatos2.TabIndex = 5
        Me.OrejaPermisoDatos2.Text = "Datos parte 2"
        '
        'CheckCImpuesto
        '
        Me.CheckCImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCImpuesto.Location = New System.Drawing.Point(32, 48)
        Me.CheckCImpuesto.Name = "CheckCImpuesto"
        Me.CheckCImpuesto.Size = New System.Drawing.Size(248, 16)
        Me.CheckCImpuesto.TabIndex = 83
        Me.CheckCImpuesto.Text = "&Consultar impuestos"
        '
        'CheckNBanco
        '
        Me.CheckNBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNBanco.Location = New System.Drawing.Point(304, 72)
        Me.CheckNBanco.Name = "CheckNBanco"
        Me.CheckNBanco.Size = New System.Drawing.Size(248, 16)
        Me.CheckNBanco.TabIndex = 79
        Me.CheckNBanco.Text = "&Nuevo/Modificar/Eliminar banco"
        '
        'CheckCBanco
        '
        Me.CheckCBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCBanco.Location = New System.Drawing.Point(304, 48)
        Me.CheckCBanco.Name = "CheckCBanco"
        Me.CheckCBanco.Size = New System.Drawing.Size(248, 16)
        Me.CheckCBanco.TabIndex = 78
        Me.CheckCBanco.Text = "&Consultar banco"
        '
        'CheckNImpositiva
        '
        Me.CheckNImpositiva.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNImpositiva.Location = New System.Drawing.Point(32, 192)
        Me.CheckNImpositiva.Name = "CheckNImpositiva"
        Me.CheckNImpositiva.Size = New System.Drawing.Size(248, 16)
        Me.CheckNImpositiva.TabIndex = 77
        Me.CheckNImpositiva.Text = "&Nuevo/Modificar/Eliminar condición impositiva"
        '
        'CheckCImpositiva
        '
        Me.CheckCImpositiva.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCImpositiva.Location = New System.Drawing.Point(32, 168)
        Me.CheckCImpositiva.Name = "CheckCImpositiva"
        Me.CheckCImpositiva.Size = New System.Drawing.Size(248, 16)
        Me.CheckCImpositiva.TabIndex = 76
        Me.CheckCImpositiva.Text = "&Consultar condición impositiva"
        '
        'CheckMImpuesto
        '
        Me.CheckMImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckMImpuesto.Location = New System.Drawing.Point(32, 96)
        Me.CheckMImpuesto.Name = "CheckMImpuesto"
        Me.CheckMImpuesto.Size = New System.Drawing.Size(248, 16)
        Me.CheckMImpuesto.TabIndex = 75
        Me.CheckMImpuesto.Text = "&Macro-modificar impuesto"
        '
        'CheckNDeposito
        '
        Me.CheckNDeposito.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNDeposito.Location = New System.Drawing.Point(32, 144)
        Me.CheckNDeposito.Name = "CheckNDeposito"
        Me.CheckNDeposito.Size = New System.Drawing.Size(248, 16)
        Me.CheckNDeposito.TabIndex = 74
        Me.CheckNDeposito.Text = "&Nuevo/Modificar/Eliminar depósito"
        '
        'CheckCDeposito
        '
        Me.CheckCDeposito.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCDeposito.Location = New System.Drawing.Point(32, 120)
        Me.CheckCDeposito.Name = "CheckCDeposito"
        Me.CheckCDeposito.Size = New System.Drawing.Size(248, 16)
        Me.CheckCDeposito.TabIndex = 73
        Me.CheckCDeposito.Text = "&Consultar depósito"
        '
        'CheckNImpuesto
        '
        Me.CheckNImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNImpuesto.Location = New System.Drawing.Point(32, 72)
        Me.CheckNImpuesto.Name = "CheckNImpuesto"
        Me.CheckNImpuesto.Size = New System.Drawing.Size(248, 16)
        Me.CheckNImpuesto.TabIndex = 72
        Me.CheckNImpuesto.Text = "&Nuevo/Modificar/Eliminar impuestos"
        '
        'CheckNActivacion
        '
        Me.CheckNActivacion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNActivacion.Location = New System.Drawing.Point(288, 184)
        Me.CheckNActivacion.Name = "CheckNActivacion"
        Me.CheckNActivacion.Size = New System.Drawing.Size(248, 16)
        Me.CheckNActivacion.TabIndex = 3
        Me.CheckNActivacion.Text = "Ac&tivacion"
        '
        'CheckCompactarBD
        '
        Me.CheckCompactarBD.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCompactarBD.Location = New System.Drawing.Point(288, 160)
        Me.CheckCompactarBD.Name = "CheckCompactarBD"
        Me.CheckCompactarBD.Size = New System.Drawing.Size(248, 16)
        Me.CheckCompactarBD.TabIndex = 2
        Me.CheckCompactarBD.Text = "&Compactar base de datos"
        '
        'CheckMDocumento
        '
        Me.CheckMDocumento.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckMDocumento.Location = New System.Drawing.Point(288, 136)
        Me.CheckMDocumento.Name = "CheckMDocumento"
        Me.CheckMDocumento.Size = New System.Drawing.Size(248, 16)
        Me.CheckMDocumento.TabIndex = 1
        Me.CheckMDocumento.Text = "&Modificar documentación"
        '
        'CheckNEmpresa
        '
        Me.CheckNEmpresa.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckNEmpresa.Location = New System.Drawing.Point(288, 112)
        Me.CheckNEmpresa.Name = "CheckNEmpresa"
        Me.CheckNEmpresa.Size = New System.Drawing.Size(248, 16)
        Me.CheckNEmpresa.TabIndex = 0
        Me.CheckNEmpresa.Text = "&Empresas"
        '
        'EqtSeleccionUsuario
        '
        Me.EqtSeleccionUsuario.AutoSize = True
        Me.EqtSeleccionUsuario.Location = New System.Drawing.Point(24, 16)
        Me.EqtSeleccionUsuario.Name = "EqtSeleccionUsuario"
        Me.EqtSeleccionUsuario.TabIndex = 218
        Me.EqtSeleccionUsuario.Text = "Selección usuario :"
        '
        'CmbUsuario
        '
        Me.CmbUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbUsuario.Location = New System.Drawing.Point(160, 16)
        Me.CmbUsuario.Name = "CmbUsuario"
        Me.CmbUsuario.Size = New System.Drawing.Size(312, 21)
        Me.CmbUsuario.Sorted = True
        Me.CmbUsuario.TabIndex = 217
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 400)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(117, 16)
        Me.EqtUsuario.TabIndex = 216
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(144, 400)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.Size = New System.Drawing.Size(168, 20)
        Me.TexUsuario.TabIndex = 215
        Me.TexUsuario.Text = ""
        '
        'DisComentario
        '
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(592, 88)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(112, 80)
        Me.DisComentario.TabIndex = 223
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(96, 56)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Sólo el usuario ""Admin"" puede ingresar a esta ventana."
        '
        'PUsuario
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(720, 430)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.EqtSeleccionUsuario)
        Me.Controls.Add(Me.CmbUsuario)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.OrejaPermiso)
        Me.MaximizeBox = False
        Me.Name = "PUsuario"
        Me.Text = "Permisos de usuarios"
        Me.OrejaPermiso.ResumeLayout(False)
        Me.OrejaPermisoTareas.ResumeLayout(False)
        Me.OrejaPermisoComprobantes.ResumeLayout(False)
        Me.OrejaPermisoListado.ResumeLayout(False)
        Me.OrejaPermisoDatos.ResumeLayout(False)
        Me.OrejaPermisoDatos2.ResumeLayout(False)
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionUsuario As String
    Dim CambioInterno As Boolean

    Private Sub PUsuario_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(16).MenuItems(2).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub PUsuario_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "ma_smile 011")
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionUsuario = ""
    End Sub

    Private Sub PUsuario_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub PUsuario_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VUsuarios")
            ' combinada usuario
            CmbUsuario.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbUsuario.Items.Add(FTbl("Usuario").ToString)
            Next
            If SeleccionUsuario <> "" Then
                CambioInterno = True
                CmbUsuario.Text = SeleccionUsuario
                CambioInterno = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbUsuario_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbUsuario.SelectedIndexChanged
        Try
            If CmbUsuario.Text <> "" And Not CambioInterno Then
                SubAbrirTblBD("SELECT * FROM VUsuariosPermisos WHERE Usuario = '" & CmbUsuario.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                CheckAExistencia.Checked = CBool(FTbl("AExistencia").ToString)
                CheckBValorEconomico.Checked = CBool(FTbl("BValorEconomico").ToString)
                CheckCComisionVendedor.Checked = CBool(FTbl("CComisionVendedor").ToString)
                CheckLComisionVendedor.Checked = CBool(FTbl("LComisionVendedor").ToString)
                CheckCEComprobanteDinero.Checked = CBool(FTbl("CEComprobanteDinero").ToString)
                CheckCEComprobanteProducto.Checked = CBool(FTbl("CEComprobanteProducto").ToString)
                CheckCExistencia.Checked = CBool(FTbl("CExistencia").ToString)
                CheckCompactarBD.Checked = CBool(FTbl("CompactarBD").ToString)
                CheckCResumenBanco.Checked = CBool(FTbl("CResumenBanco").ToString)
                CheckLResumenBanco.Checked = CBool(FTbl("LResumenBanco").ToString)
                CheckCSaldoBanco.Checked = CBool(FTbl("CSaldoBanco").ToString)
                CheckCSaldoCliente.Checked = CBool(FTbl("CSaldoCliente").ToString)
                CheckLSaldoCliente.Checked = CBool(FTbl("LSaldoCliente").ToString)
                CheckCSaldoProveedor.Checked = CBool(FTbl("CSaldoProveedor").ToString)
                CheckLSaldoProveedor.Checked = CBool(FTbl("LSaldoProveedor").ToString)
                CheckEComprobanteDinero.Checked = CBool(FTbl("EComprobanteDinero").ToString)
                CheckEComprobanteProducto.Checked = CBool(FTbl("EComprobanteProducto").ToString)
                CheckEValorBanco.Checked = CBool(FTbl("EValorBanco").ToString)
                CheckLAcreedores.Checked = CBool(FTbl("LAcreedores").ToString)
                CheckLBanco.Checked = CBool(FTbl("LBanco").ToString)
                CheckLCheque.Checked = CBool(FTbl("LCheque").ToString)
                CheckLCliente.Checked = CBool(FTbl("LCliente").ToString)
                CheckLComprobanteDinero.Checked = CBool(FTbl("LComprobanteDinero").ToString)
                CheckLComprobanteProducto.Checked = CBool(FTbl("LComprobanteProducto").ToString)
                CheckLCtaCompra.Checked = CBool(FTbl("LCtaCompra").ToString)
                CheckLDeposito.Checked = CBool(FTbl("LDeposito").ToString)
                CheckLDeudores.Checked = CBool(FTbl("LDeudores").ToString)
                CheckLExistenciaProducto.Checked = CBool(FTbl("LExistenciaProducto").ToString)
                CheckLPtoPdoProducto.Checked = CBool(FTbl("LPtoPdoProducto").ToString)
                CheckLLibroIVACompra.Checked = CBool(FTbl("LLibroIVACompra").ToString)
                CheckLLibroIVAVenta.Checked = CBool(FTbl("LLibroIVAVenta").ToString)
                CheckLProducto.Checked = CBool(FTbl("LProducto").ToString)
                CheckLProveedor.Checked = CBool(FTbl("LProveedor").ToString)
                CheckLResumenAcreedor.Checked = CBool(FTbl("LResumenAcreedor").ToString)
                CheckLResumenDeudor.Checked = CBool(FTbl("LResumenDeudor").ToString)
                CheckLRubro.Checked = CBool(FTbl("LRubro").ToString)
                CheckLTransporte.Checked = CBool(FTbl("LTransporte").ToString)
                CheckLVendedor.Checked = CBool(FTbl("LVendedor").ToString)
                CheckMDocumento.Checked = CBool(FTbl("MDocumento").ToString)
                CheckMExistencia.Checked = CBool(FTbl("MExistencia").ToString)
                CheckMImpuesto.Checked = CBool(FTbl("MImpuesto").ToString)
                CheckMPrecio.Checked = CBool(FTbl("MPrecio").ToString)
                CheckNActivacion.Checked = CBool(FTbl("NActivacion").ToString)
                CheckNBanco.Checked = CBool(FTbl("NBanco").ToString)
                CheckCBanco.Checked = CBool(FTbl("CBanco").ToString)
                CheckNCliente.Checked = CBool(FTbl("NCliente").ToString)
                CheckCCliente.Checked = CBool(FTbl("CCliente").ToString)
                CheckNComprobanteDinero.Checked = CBool(FTbl("NComprobanteDinero").ToString)
                CheckCComprobanteDinero.Checked = CBool(FTbl("CComprobanteDinero").ToString)
                CheckNComprobanteProducto.Checked = CBool(FTbl("NComprobanteProducto").ToString)
                CheckCComprobanteProducto.Checked = CBool(FTbl("CComprobanteProducto").ToString)
                CheckNCuentaCompra.Checked = CBool(FTbl("NCuentaCompra").ToString)
                CheckCCuentaCompra.Checked = CBool(FTbl("CCuentaCompra").ToString)
                CheckNDeposito.Checked = CBool(FTbl("NDeposito").ToString)
                CheckCDeposito.Checked = CBool(FTbl("CDeposito").ToString)
                CheckNEmpresa.Checked = CBool(FTbl("NEmpresa").ToString)
                CheckNFamilia.Checked = CBool(FTbl("NFamilia").ToString)
                CheckCFamilia.Checked = CBool(FTbl("CFamilia").ToString)
                CheckNImpositiva.Checked = CBool(FTbl("NImpositiva").ToString)
                CheckCImpositiva.Checked = CBool(FTbl("CImpositiva").ToString)
                CheckNImpuesto.Checked = CBool(FTbl("NImpuesto").ToString)
                CheckCImpuesto.Checked = CBool(FTbl("CImpuesto").ToString)
                CheckNListaPrecio.Checked = CBool(FTbl("NListaPrecio").ToString)
                CheckCListaPrecio.Checked = CBool(FTbl("CListaPrecio").ToString)
                CheckNNumeracion.Checked = CBool(FTbl("NNumeracion").ToString)
                CheckCNumeracion.Checked = CBool(FTbl("CNumeracion").ToString)
                CheckNPrecioCliente.Checked = CBool(FTbl("NPrecioCliente").ToString)
                CheckCPrecioCliente.Checked = CBool(FTbl("CPrecioCliente").ToString)
                CheckNPrecioLista.Checked = CBool(FTbl("NPrecioLista").ToString)
                CheckCPrecioLista.Checked = CBool(FTbl("CPrecioLista").ToString)
                CheckNProducto.Checked = CBool(FTbl("NProducto").ToString)
                CheckCProducto.Checked = CBool(FTbl("CProducto").ToString)
                CheckNProveedor.Checked = CBool(FTbl("NProveedor").ToString)
                CheckCProveedor.Checked = CBool(FTbl("CProveedor").ToString)
                CheckNRubroProducto.Checked = CBool(FTbl("NRubroProducto").ToString)
                CheckCRubroProducto.Checked = CBool(FTbl("CRubroProducto").ToString)
                CheckNTipoValor.Checked = CBool(FTbl("NTipoValor").ToString)
                CheckCTipoValor.Checked = CBool(FTbl("CTipoValor").ToString)
                CheckNTransporte.Checked = CBool(FTbl("NTransporte").ToString)
                CheckCTransporte.Checked = CBool(FTbl("CTransporte").ToString)
                CheckNVendedor.Checked = CBool(FTbl("NVendedor").ToString)
                CheckCVendedor.Checked = CBool(FTbl("CVendedor").ToString)
                CheckRComprobanteDinero.Checked = CBool(FTbl("RComprobanteDinero").ToString)
                CheckRComprobanteProducto.Checked = CBool(FTbl("RComprobanteProducto").ToString)
                CheckTableroControl.Checked = CBool(FTbl("TableroControl").ToString)
            End If
            ' Indicar selección
            SeleccionUsuario = CmbUsuario.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCambiarAcceso(ByVal ControlCheck As CheckBox, ByVal Ventana As String)
        Try
            ' tabla de permisos para ese usuario
            SubAbrirTblBD("SELECT * FROM VUsuariosPermisos WHERE Usuario = '" & CmbUsuario.Text & "'")
            Dim FTbl As DataRow = TTbl.Rows(0)
            FTbl(Ventana) = ControlCheck.Checked
            ' datos a base
            BDTbl.Update(TTbl)
            TTbl.AcceptChanges()
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

  Private Sub ChcCSaldoCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCSaldoCliente.Click
    SubCambiarAcceso(CheckCSaldoCliente, "CSaldoCliente")
  End Sub

  Private Sub ChcCSaldoProveedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCSaldoProveedor.Click
    SubCambiarAcceso(CheckCSaldoProveedor, "CSaldoProveedor")
  End Sub

  Private Sub ChcMExistencia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckMExistencia.Click
    SubCambiarAcceso(CheckMExistencia, "MExistencia")
  End Sub

  Private Sub ChcAExistencia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckAExistencia.Click
    SubCambiarAcceso(CheckAExistencia, "AExistencia")
  End Sub

  Private Sub ChcCExistencia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCExistencia.Click
    SubCambiarAcceso(CheckCExistencia, "CExistencia")
  End Sub

  Private Sub ChcEValorBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckEValorBanco.Click
    SubCambiarAcceso(CheckEValorBanco, "EValorBanco")
  End Sub

  Private Sub ChcBValorEconomico_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBValorEconomico.Click
    SubCambiarAcceso(CheckBValorEconomico, "BValorEconomico")
  End Sub

  Private Sub ChcCSaldoBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCSaldoBanco.Click
    SubCambiarAcceso(CheckCSaldoBanco, "CSaldoBanco")
  End Sub

  Private Sub ChcCResumenBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCResumenBanco.Click
    SubCambiarAcceso(CheckCResumenBanco, "CResumenBanco")
  End Sub

  Private Sub ChcMPrecio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckMPrecio.Click
    SubCambiarAcceso(CheckMPrecio, "MPrecio")
  End Sub

  Private Sub ChcCComisionVendedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCComisionVendedor.Click
    SubCambiarAcceso(CheckCComisionVendedor, "CComisionVendedor")
  End Sub

  Private Sub ChcTableroControl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckTableroControl.Click
    SubCambiarAcceso(CheckTableroControl, "TableroControl")
  End Sub

  Private Sub ChcEComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckEComprobanteProducto.Click
    SubCambiarAcceso(CheckEComprobanteProducto, "EComprobanteProducto")
  End Sub

  Private Sub ChcRComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckRComprobanteProducto.Click
    SubCambiarAcceso(CheckRComprobanteProducto, "RComprobanteProducto")
  End Sub

  Private Sub ChcCEComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCEComprobanteProducto.Click
    SubCambiarAcceso(CheckCEComprobanteProducto, "CEComprobanteProducto")
  End Sub

  Private Sub ChcEComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckEComprobanteDinero.Click
    SubCambiarAcceso(CheckEComprobanteDinero, "EComprobanteDinero")
  End Sub

  Private Sub ChcRComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckRComprobanteDinero.Click
    SubCambiarAcceso(CheckRComprobanteDinero, "RComprobanteDinero")
  End Sub

  Private Sub ChcCEComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCEComprobanteDinero.Click
    SubCambiarAcceso(CheckCEComprobanteDinero, "CEComprobanteDinero")
  End Sub

  Private Sub ChcCComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCComprobanteProducto.Click
    SubCambiarAcceso(CheckCComprobanteProducto, "CComprobanteProducto")
  End Sub

  Private Sub ChcNComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNComprobanteProducto.Click
    SubCambiarAcceso(CheckNComprobanteProducto, "NComprobanteProducto")
  End Sub

  Private Sub ChcCComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCComprobanteDinero.Click
    SubCambiarAcceso(CheckCComprobanteDinero, "CComprobanteDinero")
  End Sub

  Private Sub ChcNComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNComprobanteDinero.Click
    SubCambiarAcceso(CheckNComprobanteDinero, "NComprobanteDinero")
  End Sub

  Private Sub ChcCTipoValor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCTipoValor.Click
    SubCambiarAcceso(CheckCTipoValor, "CTipoValor")
  End Sub

  Private Sub ChcNTipoValor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNTipoValor.Click
    SubCambiarAcceso(CheckNTipoValor, "NTipoValor")
  End Sub

  Private Sub ChcCNumeracion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCNumeracion.Click
    SubCambiarAcceso(CheckCNumeracion, "CNumeracion")
  End Sub

  Private Sub ChcNNumeracion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNNumeracion.Click
    SubCambiarAcceso(CheckNNumeracion, "NNumeracion")
  End Sub

  Private Sub ChcLDeudores_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLDeudores.Click
    SubCambiarAcceso(CheckLDeudores, "LDeudores")
  End Sub

  Private Sub ChcLSaldoCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLSaldoCliente.Click
    SubCambiarAcceso(CheckLSaldoCliente, "LSaldoCliente")
  End Sub

  Private Sub ChcLResumenDeudor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLResumenDeudor.Click
    SubCambiarAcceso(CheckLResumenDeudor, "LResumenDeudor")
  End Sub

  Private Sub ChcLAcreedores_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLAcreedores.Click
    SubCambiarAcceso(CheckLAcreedores, "LAcreedores")
  End Sub

  Private Sub ChcLSaldoProveedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLSaldoProveedor.Click
    SubCambiarAcceso(CheckLSaldoProveedor, "LSaldoProveedor")
  End Sub

  Private Sub ChcLResumenAcreedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLResumenAcreedor.Click
    SubCambiarAcceso(CheckLResumenAcreedor, "LResumenAcreedor")
  End Sub

  Private Sub ChcLComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLComprobanteProducto.Click
    SubCambiarAcceso(CheckLComprobanteProducto, "LComprobanteProducto")
  End Sub

  Private Sub ChcLComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLComprobanteDinero.Click
    SubCambiarAcceso(CheckLComprobanteDinero, "LComprobanteDinero")
  End Sub

  Private Sub ChcLLibroIVAVenta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLLibroIVAVenta.Click
    SubCambiarAcceso(CheckLLibroIVAVenta, "LLibroIVAVenta")
  End Sub

  Private Sub ChcLLibroIVACompra_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLLibroIVACompra.Click
    SubCambiarAcceso(CheckLLibroIVACompra, "LLibroIVACompra")
  End Sub

  Private Sub ChcLBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLBanco.Click
    SubCambiarAcceso(CheckLBanco, "LBanco")
  End Sub

  Private Sub ChcLCheque_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLCheque.Click
    SubCambiarAcceso(CheckLCheque, "LCheque")
  End Sub

  Private Sub ChcLResumenBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLResumenBanco.Click
    SubCambiarAcceso(CheckLResumenBanco, "LResumenBanco")
  End Sub

  Private Sub ChcLCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLCliente.Click
    SubCambiarAcceso(CheckLCliente, "LCliente")
  End Sub

  Private Sub ChcLProveedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLProveedor.Click
    SubCambiarAcceso(CheckLProveedor, "LProveedor")
  End Sub

  Private Sub ChcLProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLProducto.Click
    SubCambiarAcceso(CheckLProducto, "LProducto")
  End Sub

  Private Sub ChcLExistenciaProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLExistenciaProducto.Click
    SubCambiarAcceso(CheckLExistenciaProducto, "LExistenciaProducto")
  End Sub

  Private Sub ChcLVendedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLVendedor.Click
    SubCambiarAcceso(CheckLVendedor, "LVendedor")
  End Sub

  Private Sub ChcLComisionVendedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLComisionVendedor.Click
    SubCambiarAcceso(CheckLComisionVendedor, "LComisionVendedor")
  End Sub

  Private Sub ChcLDeposito_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLDeposito.Click
    SubCambiarAcceso(CheckLDeposito, "LDeposito")
  End Sub

  Private Sub ChcLPtoPdoProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLPtoPdoProducto.Click
    SubCambiarAcceso(CheckLPtoPdoProducto, "LPtoPdoProducto")
  End Sub

  Private Sub ChcLRubro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLRubro.Click
    SubCambiarAcceso(CheckLRubro, "LRubro")
  End Sub

  Private Sub ChcLCtaCompra_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLCtaCompra.Click
    SubCambiarAcceso(CheckLCtaCompra, "LCtaCompra")
  End Sub

  Private Sub ChcLTransporte_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckLTransporte.Click
    SubCambiarAcceso(CheckLTransporte, "LTransporte")
  End Sub

  Private Sub ChcCCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCCliente.Click
    SubCambiarAcceso(CheckCCliente, "CCliente")
  End Sub

  Private Sub ChcNCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNCliente.Click
    SubCambiarAcceso(CheckNCliente, "NCliente")
  End Sub

  Private Sub ChcCCuentaCompra_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCCuentaCompra.Click
    SubCambiarAcceso(CheckCCuentaCompra, "CCuentaCompra")
  End Sub

  Private Sub ChcNCuentaCompra_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNCuentaCompra.Click
    SubCambiarAcceso(CheckNCuentaCompra, "NCuentaCompra")
  End Sub

  Private Sub ChcCProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCProducto.Click
    SubCambiarAcceso(CheckCProducto, "CProducto")
  End Sub

  Private Sub ChcNProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNProducto.Click
    SubCambiarAcceso(CheckNProducto, "NProducto")
  End Sub

  Private Sub ChcNVendedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNVendedor.Click
    SubCambiarAcceso(CheckNVendedor, "NVendedor")
  End Sub

  Private Sub ChcCTransporte_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCTransporte.Click
    SubCambiarAcceso(CheckCTransporte, "CTransporte")
  End Sub

  Private Sub ChcNTransporte_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNTransporte.Click
    SubCambiarAcceso(CheckNTransporte, "NTransporte")
  End Sub

  Private Sub ChcCProveedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCProveedor.Click
    SubCambiarAcceso(CheckCProveedor, "CProveedor")
  End Sub

  Private Sub ChcNProveedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNProveedor.Click
    SubCambiarAcceso(CheckNProveedor, "NProveedor")
  End Sub

  Private Sub ChcCVendedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCVendedor.Click
    SubCambiarAcceso(CheckCVendedor, "CVendedor")
  End Sub

  Private Sub ChcNListaPrecio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNListaPrecio.Click
    SubCambiarAcceso(CheckNListaPrecio, "NListaPrecio")
  End Sub

  Private Sub ChcCPrecioLista_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCPrecioLista.Click
    SubCambiarAcceso(CheckCPrecioLista, "CPrecioLista")
  End Sub

  Private Sub ChcNPrecioLista_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNPrecioLista.Click
    SubCambiarAcceso(CheckNPrecioLista, "NPrecioLista")
  End Sub

  Private Sub ChcCPrecioCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCPrecioCliente.Click
    SubCambiarAcceso(CheckCPrecioCliente, "CPrecioCliente")
  End Sub

  Private Sub ChcNPrecioCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNPrecioCliente.Click
    SubCambiarAcceso(CheckNPrecioCliente, "NPrecioCliente")
  End Sub

  Private Sub ChcCRubroProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCRubroProducto.Click
    SubCambiarAcceso(CheckCRubroProducto, "CRubroProducto")
  End Sub

  Private Sub ChcNRubroProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNRubroProducto.Click
    SubCambiarAcceso(CheckNRubroProducto, "NRubroProducto")
  End Sub

  Private Sub ChcCFamilia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCFamilia.Click
    SubCambiarAcceso(CheckCFamilia, "CFamilia")
  End Sub

  Private Sub ChcNFamilia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNFamilia.Click
    SubCambiarAcceso(CheckNFamilia, "NFamilia")
  End Sub

  Private Sub ChcCListaPrecio_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCListaPrecio.Click
    SubCambiarAcceso(CheckCListaPrecio, "CListaPrecio")
  End Sub

  Private Sub ChcNImpuesto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNImpuesto.Click
    SubCambiarAcceso(CheckNImpuesto, "NImpuesto")
  End Sub

  Private Sub ChcCDeposito_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCDeposito.Click
    SubCambiarAcceso(CheckCDeposito, "CDeposito")
  End Sub

  Private Sub ChcNDeposito_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNDeposito.Click
    SubCambiarAcceso(CheckNDeposito, "NDeposito")
  End Sub

  Private Sub ChcMImpuesto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckMImpuesto.Click
    SubCambiarAcceso(CheckMImpuesto, "MImpuesto")
  End Sub

  Private Sub ChcCImpositiva_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCImpositiva.Click
    SubCambiarAcceso(CheckCImpositiva, "CImpositiva")
  End Sub

  Private Sub ChcNImpositiva_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNImpositiva.Click
    SubCambiarAcceso(CheckNImpositiva, "NImpositiva")
  End Sub

  Private Sub ChcCImpuesto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCImpuesto.Click
    SubCambiarAcceso(CheckCImpuesto, "CImpuesto")
  End Sub

  Private Sub ChcNEmpresa_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNEmpresa.Click
    SubCambiarAcceso(CheckNEmpresa, "NEmpresa")
  End Sub

  Private Sub ChcMDocumento_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckMDocumento.Click
    SubCambiarAcceso(CheckMDocumento, "MDocumento")
  End Sub

  Private Sub ChcCompactarBD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCompactarBD.Click
    SubCambiarAcceso(CheckCompactarBD, "CompactarBD")
  End Sub

  Private Sub ChcCBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCBanco.Click
    SubCambiarAcceso(CheckCBanco, "CBanco")
  End Sub

  Private Sub ChcNBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNBanco.Click
    SubCambiarAcceso(CheckNBanco, "NBanco")
  End Sub

  Private Sub ChcNActivacion_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckNActivacion.CheckedChanged
    SubCambiarAcceso(CheckNActivacion, "NActivacion")
  End Sub

End Class
