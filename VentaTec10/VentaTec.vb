Imports System.Globalization
Imports System.IO

Public Class VentaTec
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
    Friend WithEvents MenuPrincipal As System.Windows.Forms.MainMenu
    Friend WithEvents BarraEstado As System.Windows.Forms.StatusBar
    Friend WithEvents Seccion1 As System.Windows.Forms.StatusBarPanel
    Friend WithEvents TmrBloqueo As System.Windows.Forms.Timer
    ' ATENCION: 19/03/2008 CAMBIE EL PRIVATE POR PUBLIC
    Friend WithEvents Ayuda As System.Windows.Forms.HelpProvider
    <System.Diagnostics.DebuggerStepThrough()> Public Sub InitializeComponent()
    Me.components = New System.ComponentModel.Container()
    Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VentaTec))
    Me.MenuPrincipal = New System.Windows.Forms.MainMenu(Me.components)
    Me.BarraEstado = New System.Windows.Forms.StatusBar()
    Me.Seccion1 = New System.Windows.Forms.StatusBarPanel()
    Me.Ayuda = New System.Windows.Forms.HelpProvider()
    Me.TmrBloqueo = New System.Windows.Forms.Timer(Me.components)
    CType(Me.Seccion1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'BarraEstado
    '
    Me.BarraEstado.Location = New System.Drawing.Point(0, 492)
    Me.BarraEstado.Name = "BarraEstado"
    Me.BarraEstado.Panels.AddRange(New System.Windows.Forms.StatusBarPanel() {Me.Seccion1})
    Me.BarraEstado.ShowPanels = True
    Me.BarraEstado.Size = New System.Drawing.Size(792, 24)
    Me.BarraEstado.TabIndex = 1
    Me.BarraEstado.Text = "StatusBar1"
    '
    'Seccion1
    '
    Me.Seccion1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Spring
    Me.Seccion1.Name = "Seccion1"
    Me.Seccion1.Width = 776
    '
    'TmrBloqueo
    '
    '
    'VentaTec
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
    Me.ClientSize = New System.Drawing.Size(792, 516)
    Me.Controls.Add(Me.BarraEstado)
    Me.IsMdiContainer = True
    Me.Menu = Me.MenuPrincipal
    Me.Name = "VentaTec"
    Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
    CType(Me.Seccion1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)

  End Sub

#End Region

  ' Sistema informático de gestion empresarial
  ' Desarrollado en Visual Basic 2010 Express - Primera versión en VS2003.NET
  ' Autor : Ing. Diego H. Chivilo
  ' Fecha de distribución del código fuente : 25/OCT/2014
  ' Formato de archivo ayuda CHM
  ' Generador de archivo Ayuda CHM programa informático HelpNDoc
  ' Programa informatico de instalación Inno Setup 5
  ' Manejo de impresora por medio de control PrintDocument


  Private Sub VentaTec_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    Try
      'VBMath.Randomize(DateTime.Now.Millisecond)
      If Rnd() >= 0.8 Then MessageBox.Show("Es recomendado realizar copias de seguridad, a cargo del usuario, para evitar pérdidas no deseadas de la información generada, y, si corresponde, de la licencia adquirida. Software no se responsabiliza por los daños generados en accidentes informáticos o mal manejo informático por parte de los usuarios.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub VentaTec_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    End
  End Sub

  Private Sub VentaTec_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
    Dim FrmUsuario As New Usuario
    Try
      Cursor = Cursors.WaitCursor
      ' Inicializar
      VentanaComoListado = False
      ' menú Programa
      MenuPrincipal.MenuItems.Add("&Programa")
      Dim MiPrograma As MenuItem = MenuPrincipal.MenuItems(0)
      Dim handlerPrograma As EventHandler = New EventHandler(AddressOf MenuItemProgramaClick)
      With MiPrograma.MenuItems
        .Add(New IconMenuItem("&Maestro de formularios ", New Icon(Application.StartupPath & "\vbMDIForm.ico"), handlerPrograma, Shortcut.CtrlM))
        .Add(New IconMenuItem("C&onfiguración general ", Nothing, handlerPrograma, Shortcut.CtrlO))
        .Add(New IconMenuItem("&Compensación de saldos de cuentas corrientes ", Nothing, handlerPrograma, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Software.com.ar &Web ", Nothing, handlerPrograma, Shortcut.CtrlW))
        .Add(New IconMenuItem("&Acerca de Gestion.. ", Nothing, handlerPrograma, Shortcut.CtrlA))
        .Add(New IconMenuItem("&Salir ", Nothing, handlerPrograma, Shortcut.CtrlS))
      End With
      ' menú Tareas
      MenuPrincipal.MenuItems.Add("&Tareas")
      Dim MiTareas As MenuItem = MenuPrincipal.MenuItems(1)
      Dim handlerTareas As EventHandler = New EventHandler(AddressOf MenuItemTareasClick)
      With MiTareas.MenuItems
        .Add(New IconMenuItem("Consulta saldos deudores &clientes ", Nothing, handlerTareas, Shortcut.AltF1))
        .Add(New IconMenuItem("Consulta saldos acreedores &proveedores ", Nothing, handlerTareas, Shortcut.AltF2))
        .Add("-")
        .Add(New IconMenuItem("&Movimiento de productos entre depósitos", Nothing, handlerTareas, Shortcut.None))
        .Add(New IconMenuItem("&Ajustes de productos en existencia", Nothing, handlerTareas, Shortcut.None))
        .Add(New IconMenuItem("Consulta &existencias de productos", Nothing, handlerTareas, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("&Extracción de valores económicos del banco o caja", Nothing, handlerTareas, Shortcut.None))
        .Add(New IconMenuItem("&Busqueda de valores económicos", Nothing, handlerTareas, Shortcut.None))
        .Add(New IconMenuItem("Consulta &saldos de bancos y cajas", Nothing, handlerTareas, Shortcut.None))
        .Add(New IconMenuItem("Consulta &resumen de bancos y cajas", Nothing, handlerTareas, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Macro-modificar precios de pro&ductos ", Nothing, handlerTareas, Shortcut.F7))
        .Add("-")
        .Add(New IconMenuItem("Calcular comisiones de &vendedores ", Nothing, handlerTareas, Shortcut.F6))
        .Add("-")
        .Add(New IconMenuItem("&Tablero de control ", Nothing, handlerTareas, Shortcut.F5))
        .Add("-")
        .Add(New IconMenuItem("&Inicialización de información de las BDs", Nothing, handlerTareas, Shortcut.None))
      End With
      ' menú Listados
      MenuPrincipal.MenuItems.Add("&Listados")
      Dim MiListados As MenuItem = MenuPrincipal.MenuItems(2)
      Dim handlerListados As EventHandler = New EventHandler(AddressOf MenuItemListadoClick)
      With MiListados.MenuItems
        .Add(New IconMenuItem("Listado clientes &deudores ", Nothing, handlerListados, Shortcut.AltF7))
        .Add(New IconMenuItem("Listado cuenta corriente &cliente", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado &resumen cuenta clientes ", Nothing, handlerListados, Shortcut.AltF5))
        .Add(New IconMenuItem("Listado proveedores &acreedores ", Nothing, handlerListados, Shortcut.AltF8))
        .Add(New IconMenuItem("Listado cuenta corriente pro&veedor", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado re&sumen cuenta proveedores ", Nothing, handlerListados, Shortcut.AltF6))
        .Add("-")
        .Add(New IconMenuItem("&Listado de comprobantes de productos", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado de comprobantes de &dinero", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado Libro IVA &ventas ", New Icon(Application.StartupPath & "\Lista.ico"), handlerListados, Shortcut.AltF3))
        .Add(New IconMenuItem("Listado Libro IVA co&mpras ", New Icon(Application.StartupPath & "\Lista.ico"), handlerListados, Shortcut.AltF4))
        .Add("-")
        .Add(New IconMenuItem("Listado ba&ncos y cajas", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado c&heques", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado resumen de &bancos y cajas", Nothing, handlerListados, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("L&istado de clientes", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Li&stado de proveedores", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado de &vendedores", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado de comisiones de ve&ndedores", Nothing, handlerListados, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Lis&tado de productos precios y depósitos", Nothing, handlerListados, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Listad&o de cuentas de compras", Nothing, handlerListados, Shortcut.None))
        .Add(New IconMenuItem("Listado de &transportistas", Nothing, handlerListados, Shortcut.None))
      End With
      ' sub menú Listado/ProductosDepositos
      Dim MiProductosDepositos As MenuItem = MiListados.MenuItems(21)
      Dim handlerProductosDepositos As EventHandler = New EventHandler(AddressOf MenuItemProductosDepositosClick)
      With MiProductosDepositos.MenuItems
        .Add(New IconMenuItem("Lis&tado de productos", Nothing, handlerProductosDepositos, Shortcut.None))
        .Add(New IconMenuItem("Listado de depósi&tos", Nothing, handlerProductosDepositos, Shortcut.None))
        .Add(New IconMenuItem("Listado de &existencia de productos", Nothing, handlerProductosDepositos, Shortcut.None))
        .Add(New IconMenuItem("Listado de p&unto de pedido de productos", Nothing, handlerProductosDepositos, Shortcut.None))
        .Add(New IconMenuItem("Listado &por rubros", Nothing, handlerProductosDepositos, Shortcut.None))
        .Add(New IconMenuItem("Listado de precios por lista", Nothing, handlerProductosDepositos, Shortcut.None))
        .Add(New IconMenuItem("Listado de precios por cliente", Nothing, handlerProductosDepositos, Shortcut.None))
      End With
      ' menú Comprobantes
      MenuPrincipal.MenuItems.Add("&Comprobantes")
      Dim MiComprobantes As MenuItem = MenuPrincipal.MenuItems(3)
      Dim handlerComprobantes As EventHandler = New EventHandler(AddressOf MenuItemComprobantesClick)
      With MiComprobantes.MenuItems
        .Add(New IconMenuItem("&Emitir comprobante de producto ", Nothing, handlerComprobantes, Shortcut.F2))
        .Add(New IconMenuItem("&Reimprimir comprobante de producto emitidos ", Nothing, handlerComprobantes, Shortcut.ShiftF2))
        .Add(New IconMenuItem("&Consultar comprobante de producto emitidos ", Nothing, handlerComprobantes, Shortcut.CtrlShiftF2))
        .Add(New IconMenuItem("&Generar cierre X y/o Z para controlador fiscal ", Nothing, handlerComprobantes, Shortcut.CtrlX))
        .Add("-")
        .Add(New IconMenuItem("Emitir co&mprobante de dinero ", Nothing, handlerComprobantes, Shortcut.F3))
        .Add(New IconMenuItem("Reimprimir comprobante de diner&o emitidos ", Nothing, handlerComprobantes, Shortcut.ShiftF3))
        .Add(New IconMenuItem("Consultar compro&bante de dinero emitidos ", Nothing, handlerComprobantes, Shortcut.CtrlShiftF3))
        .Add("-")
        .Add(New IconMenuItem("Consultar configuración comprobante de &producto ", Nothing, handlerComprobantes, Shortcut.CtrlShiftP))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar configuración comprobante de producto ", Nothing, handlerComprobantes, Shortcut.CtrlP))
        .Add("-")
        .Add(New IconMenuItem("Consultar configuración comprobante de &dinero ", New Icon(Application.StartupPath & "\money bag.ico"), handlerComprobantes, Shortcut.CtrlShiftD))
        .Add(New IconMenuItem("Nuevo/Modificar/&Eliminar configuración comprobante de dinero ", Nothing, handlerComprobantes, Shortcut.CtrlD))
        .Add(New IconMenuItem("Consultar &tipo de valores económicos ", Nothing, handlerComprobantes, Shortcut.CtrlShiftV))
        .Add(New IconMenuItem("Nuevo/Modificar/Eliminar tipo de va&lores económicos ", Nothing, handlerComprobantes, Shortcut.CtrlV))
        .Add("-")
        .Add(New IconMenuItem("Consultar Numeración de comproban&tes ", Nothing, handlerComprobantes, Shortcut.CtrlShiftN))
        .Add(New IconMenuItem("Nuevo/Modificar/Eliminar Numeración de comprobante&s ", Nothing, handlerComprobantes, Shortcut.CtrlN))
      End With
      ' menú Datos
      MenuPrincipal.MenuItems.Add("Dat&os")
      Dim MiDatos As MenuItem = MenuPrincipal.MenuItems(4)
      Dim handlerDatos As EventHandler = New EventHandler(AddressOf MenuItemDatosClick)
      With MiDatos.MenuItems
        .Add(New IconMenuItem("&Clientes", New Icon(Application.StartupPath & "\cliente.ico"), handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("&Vendedores", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("&Transportistas", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("&Proveedores", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("Cuent&as de compras", Nothing, handlerDatos, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Pr&oductos", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("&Precios", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("&Impuestos", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("Depó&sitos", Nothing, handlerDatos, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Condición i&mpositiva", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("&Bancos y Cajas", Nothing, handlerDatos, Shortcut.None))
        .Add(New IconMenuItem("E&mpresas ", New Icon(Application.StartupPath & "\argentina.ico"), handlerDatos, Shortcut.CtrlE))
        .Add(New IconMenuItem("Modificar &Documentación ", Nothing, handlerDatos, Shortcut.CtrlM))
        .Add("-")
        .Add(New IconMenuItem("&Usuarios", New Icon(Application.StartupPath & "\Usuario.ico"), handlerDatos, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Compactar &BDs ", New Icon(Application.StartupPath & "\compactar.ico"), handlerDatos, Shortcut.CtrlB))
        .Add(New IconMenuItem("Ac&tivación software Gestion ", Nothing, handlerDatos, Shortcut.F4))
      End With
      ' sub menú Datos/Clientes
      Dim MiClientes As MenuItem = MiDatos.MenuItems(0)
      Dim handlerClientes As EventHandler = New EventHandler(AddressOf MenuItemClientesClick)
      With MiClientes.MenuItems
        .Add(New IconMenuItem("&Consultar cliente ", Nothing, handlerClientes, Shortcut.CtrlShiftC))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar cliente ", New Icon(Application.StartupPath & "\cliente.ico"), handlerClientes, Shortcut.CtrlC))
      End With
      ' sub menú Datos/Vendedores
      Dim MiVendedor As MenuItem = MiDatos.MenuItems(1)
      Dim handlerVendedor As EventHandler = New EventHandler(AddressOf MenuItemVendedorClick)
      With MiVendedor.MenuItems
        .Add(New IconMenuItem("&Consultar vendedor ", Nothing, handlerVendedor, Shortcut.CtrlShiftV))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar vendedor ", Nothing, handlerVendedor, Shortcut.CtrlV))
      End With
      ' sub menú Datos/Transportista
      Dim MiTransporte As MenuItem = MiDatos.MenuItems(2)
      Dim handlerTransporte As EventHandler = New EventHandler(AddressOf MenuItemTransporteClick)
      With MiTransporte.MenuItems
        .Add(New IconMenuItem("&Consultar transportista ", Nothing, handlerTransporte, Shortcut.CtrlShiftT))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar transportista ", Nothing, handlerTransporte, Shortcut.CtrlT))
      End With
      ' Crear sub menú Datos/Proveedores
      Dim MiProveedores As MenuItem = MiDatos.MenuItems(3)
      Dim handlerProveedores As EventHandler = New EventHandler(AddressOf MenuItemProveedoresClick)
      With MiProveedores.MenuItems
        .Add(New IconMenuItem("&Consultar proveedor", Nothing, handlerProveedores, Shortcut.None))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar proveedor", Nothing, handlerProveedores, Shortcut.None))
      End With
      ' sub menú Datos/Cuentas de compras
      Dim MiCuentasCompras As MenuItem = MiDatos.MenuItems(4)
      Dim handlerCuentasCompras As EventHandler = New EventHandler(AddressOf MenuItemCuentasComprasClick)
      With MiCuentasCompras.MenuItems
        .Add(New IconMenuItem("&Consultar cuentas de compras ", Nothing, handlerCuentasCompras, Shortcut.CtrlShiftZ))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar cuentas de compras ", Nothing, handlerCuentasCompras, Shortcut.CtrlZ))
      End With
      ' sub menú Datos/Productos
      Dim MiProductos As MenuItem = MiDatos.MenuItems(6)
      Dim handlerProductos As EventHandler = New EventHandler(AddressOf MenuItemProductosClick)
      With MiProductos.MenuItems
        .Add(New IconMenuItem("&Consultar producto ", Nothing, handlerProductos, Shortcut.ShiftF9))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar producto ", Nothing, handlerProductos, Shortcut.F9))
        .Add("-")
        .Add(New IconMenuItem("Consultar &rubro de productos ", Nothing, handlerProductos, Shortcut.CtrlShiftR))
        .Add(New IconMenuItem("Nuevo/&Modificar/Eliminar rubro de productos ", Nothing, handlerProductos, Shortcut.CtrlR))
        .Add("-")
        .Add(New IconMenuItem("Consultar &familia de productos ", Nothing, handlerProductos, Shortcut.CtrlShiftF))
        .Add(New IconMenuItem("Nueva/Modificar/&Eliminar familia de productos ", Nothing, handlerProductos, Shortcut.CtrlF))
      End With
      ' sub menú Datos/Precios
      Dim MiPrecios As MenuItem = MiDatos.MenuItems(7)
      Dim handlerPrecios As EventHandler = New EventHandler(AddressOf MenuItemPreciosClick)
      With MiPrecios.MenuItems
        .Add(New IconMenuItem("&Consultar lista de precios ", Nothing, handlerPrecios, Shortcut.CtrlShiftL))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar lista de precios ", Nothing, handlerPrecios, Shortcut.CtrlL))
        .Add("-")
        .Add(New IconMenuItem("Consultar &precios por lista ", Nothing, handlerPrecios, Shortcut.CtrlShiftY))
        .Add(New IconMenuItem("Nuevo/Modificar/Eliminar precios por &lista ", Nothing, handlerPrecios, Shortcut.CtrlY))
        .Add("-")
        .Add(New IconMenuItem("Consultar precios p&or cliente", Nothing, handlerPrecios, Shortcut.None))
        .Add(New IconMenuItem("Nuevo/Modificar/Eliminar precios por &cliente", Nothing, handlerPrecios, Shortcut.None))
      End With
      ' sub menú Datos/Impuestos
      Dim MiImpuestos As MenuItem = MiDatos.MenuItems(8)
      Dim handlerImpuestos As EventHandler = New EventHandler(AddressOf MenuItemImpuestosClick)
      With MiImpuestos.MenuItems
        .Add(New IconMenuItem("&Consultar impuesto ", Nothing, handlerImpuestos, Shortcut.CtrlShiftI))
        .Add(New IconMenuItem("&Nuevo/Modificar/Eliminar impuesto ", Nothing, handlerImpuestos, Shortcut.CtrlI))
        .Add("-")
        .Add(New IconMenuItem("&Macro-modificar valor impuesto ", Nothing, handlerImpuestos, Shortcut.F8))
      End With
      ' sub menú Datos/Depósito
      Dim MiDepositos As MenuItem = MiDatos.MenuItems(9)
      Dim handlerLocales As EventHandler = New EventHandler(AddressOf MenuItemDepositoClick)
      With MiDepositos.MenuItems
        .Add(New IconMenuItem("Consulta &depósito", Nothing, handlerLocales, Shortcut.None))
        .Add(New IconMenuItem("&Nuevo/Modificar/Elimnar depósito", Nothing, handlerLocales, Shortcut.None))
      End With
      ' sub menú Datos/Condición impositiva
      Dim MiImpositiva As MenuItem = MiDatos.MenuItems(11)
      Dim handlerImpositiva As EventHandler = New EventHandler(AddressOf MenuItemImpositivaClick)
      With MiImpositiva.MenuItems
        .Add(New IconMenuItem("&Consulta condición impositiva ", Nothing, handlerImpositiva, Shortcut.CtrlShiftQ))
        .Add(New IconMenuItem("&Nuevo/Modificar/Elimnar condición impostiva ", Nothing, handlerImpositiva, Shortcut.CtrlQ))
      End With
      ' sub menú Datos/Bancos
      Dim MiBancos As MenuItem = MiDatos.MenuItems(12)
      Dim handlerBancos As EventHandler = New EventHandler(AddressOf MenuItemBancosClick)
      With MiBancos.MenuItems
        .Add(New IconMenuItem("Consulta &banco y caja ", Nothing, handlerBancos, Shortcut.CtrlShiftB))
        .Add(New IconMenuItem("&Nuevo/Modificar/Elimnar banco y caja ", Nothing, handlerBancos, Shortcut.CtrlB))
      End With
      ' sub menú Datos/Usuarios
      Dim MiUsuarios As MenuItem = MiDatos.MenuItems(16)
      Dim handlerUsuarios As EventHandler = New EventHandler(AddressOf MenuItemUsuariosClick)
      With MiUsuarios.MenuItems
        .Add(New IconMenuItem("&Nuevo/Elimnar usuario ", New Icon(Application.StartupPath & "\Usuario.ico"), handlerUsuarios, Shortcut.CtrlU))
        .Add("-")
        .Add(New IconMenuItem("Permisos de &usuarios ", Nothing, handlerUsuarios, Shortcut.CtrlShiftU))
      End With
      ' menú Ventana
      MenuPrincipal.MenuItems.Add("&Ventana")
      Dim MiVentana As MenuItem = MenuPrincipal.MenuItems(5)
      Dim handlerVentana As EventHandler = New EventHandler(AddressOf MenuItemVentanaClick)
      With MiVentana.MenuItems
        .Add(New IconMenuItem("&Mosaico", New Icon(Application.StartupPath & "\mosaico.ico"), handlerVentana, Shortcut.None))
        .Add(New IconMenuItem("&Cascada", New Icon(Application.StartupPath & "\cascada.ico"), handlerVentana, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("&Ayuda ", Nothing, handlerVentana, Shortcut.F1))
        .Add("-")
        .Add(New IconMenuItem("Calc&uladora de Windows", Nothing, handlerVentana, Shortcut.None))
        .Add(New IconMenuItem("&Ordenar Iconos", Nothing, handlerVentana, Shortcut.None))
        .Add(New IconMenuItem("&Listado de ventanas", Nothing, handlerVentana, Shortcut.None))
        .Add("-")
        .Add(New IconMenuItem("Bloqueo/Cambio de usuario", Nothing, handlerVentana, Shortcut.None))
      End With
      ' Definir lista de ventanas
      MenuPrincipal.MenuItems(5).MenuItems(7).MdiList = True
      ' inicializar random
      VBMath.Randomize(DateTime.Now.Millisecond)

      ' Establecer ruta de acceso
      'FileOpen(1, Application.StartupPath & "\Ruta.txt", OpenMode.Input)
      'If CBool(Err.Number) Then
      'Ruta = Application.StartupPath
      'Else
      'Input(1, Ruta)
      'FileClose()
      'End If
      If Not File.Exists(System.IO.Path.Combine(Application.StartupPath & "\Ruta.txt")) Then
        'If CBool(Err.Number) Then
        'Err.Clear()
        Ruta = Application.StartupPath
      Else
        FileOpen(1, Application.StartupPath & "\Ruta.txt", OpenMode.Input)
        Input(1, Ruta)
        FileClose()
      End If

      ' determinar contraseñas
      SubAbrirTblBDValores("SELECT * FROM Valores")
      Dim FTValores As DataRow = TTValores.Rows(0)
      ContrasenPrincipal = Str((CLng(FTValores("Valores").ToString) / 2) - 25187)
      ContrasenPrincipalGral = Str((CLng(FTValores("Valores").ToString) / 2) - 25187)
      SubAbrirEmpresasGral("SELECT * FROM VEmpresas WHERE Directorio = '0'")
      Dim FTEmpresas As DataRow = TTEmpresas.Rows(0)
      ContrasenActividad = Str((CLng(FTEmpresas("ValoresNumeros").ToString) / 2) - 25187)

      ' usuario
      Cursor = Cursors.Default
      FrmUsuario.ShowDialog()
      Cursor = Cursors.WaitCursor

      ' Mostrar VentaTec
      Show()

      '' Maximizar ventana
      'Me.WindowState = FormWindowState.Maximized
      ' Determinar resolución de pantalla y maximizar o no
      SubResolucion(True)

      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)

      SubAbrirTblBDGral2("SELECT * FROM VEmpresa")
      SubAbrirTblBDGral3("SELECT * FROM VEmpresas")
      Dim FTblGral2 As DataRow = TTblGral2.Rows(0)
      Dim FTblGral3 As DataRow = TTblGral3.Rows(0)

      ' clave aleatoria
      ' Saber si ya tiene ClaveVersion
      ' ATENCION: TEMA PUNTO Y COMA: NO TIENE DECIMALES, HASTA AHORA FUNCIONO BIEN: NO TOCAMOS
      ' ATENCION: VERIFICAR SI HAY QUE MODIFICAR ECUACION: DEJAMOS LA MISMA CAMBIA OTRO TERMINO
      If CDbl(FTblGral2("DocEmpleado").ToString) = 0 Then
        ' El codigo versión no fue realizado con anterioridad
        FTblGral2("DocEmpleado") = ((CInt(Rnd() * 10000)) ^ 2) + 315
        BDTblGral2.Update(TTblGral2)
        TTblGral2.AcceptChanges()
      End If
      ' Determinar el estado
      SubDeterminarEstado(TTblGral2)
      If EstadoPrograma = Profesional And Not Evaluacion Then
        Me.MenuPrincipal.MenuItems(4).MenuItems(19).Enabled = False
      Else
        Me.MenuPrincipal.MenuItems(4).MenuItems(19).Enabled = True
      End If

      ' configuración
      If CBool(FTblGral("IniciarMaestroVentana").ToString) Then
        'Dim FrmMaestro As New Maestro
        frmMaestro.MdiParent = Me
        frmMaestro.Visible = True
        MenuPrincipal.MenuItems(0).MenuItems(0).Enabled = False
      End If
      PreguntarCrearModificar = CBool(FTblGral("PreguntarCrearModificar").ToString)
      CambiarPunto = CBool(FTblGral("CambiarPuntoPorComa").ToString)
      CambiarComaInterno = CBool(FTblGral("CambiarComaPorPuntoInterno").ToString)
      CantidadDecimalPrecio = CInt(FTblGral("CantidadDecimalPrecio").ToString)
      If CInt(FTblGral("Bloqueo").ToString) > 0 Then
        TmrBloqueo.Enabled = True
        TmrBloqueo.Interval = CInt(FTblGral("Bloqueo").ToString) * 60 * 1000
        TmrBloqueo.Start()
      Else
        TmrBloqueo.Stop()
        TmrBloqueo.Enabled = False
      End If

      If Not CBool(FTblGral("ActualizacionSoftware").ToString) Then ActualizacionSoftwareSi = False
      If Not CBool(FTblGral("ActualizacionVersion").ToString) Then ActualizacionVersionSi = False
      'If CBool(Err.Number) Then
      If FTblGral("FechaActualizacion").ToString & "" = "" Then
        If (ActualizacionSoftwareSi Or ActualizacionVersionSi) And EstadoPrograma = Profesional Then SubVerificarActualizacion()
      Else
        If DateDiff(Microsoft.VisualBasic.DateInterval.Day, CDate(FTblGral("FechaActualizacion").ToString), Today) >= 30 And EstadoPrograma = Profesional Then
          If ActualizacionSoftwareSi Or ActualizacionVersionSi Then SubVerificarActualizacion()
        End If
      End If
      'Else
      'Err.Clear()
      'ActualizacionSoftwareSi = False
      'ActualizacionVersionSi = False
      'ActualizacionDeshabilitado = True
      'End If

      ' Escribir título
      Me.Text = CmtTitulo & FTblGral3("NombreEmpresa").ToString
      ' Establecer empresa
      If FTblGral3("Directorio").ToString = "0" Then
        Directorio = "\"
      Else
        Directorio = "\" & FTblGral3("Directorio").ToString & "\"
      End If

      ' Configurar ayuda
      Ayuda.HelpNamespace = Application.StartupPath & "\Ayuda.chm"
      Ayuda.SetHelpNavigator(Me, HelpNavigator.TableOfContents)

      Cursor = Cursors.Default

    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(CmtFalloInicio & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub MenuItemProgramaClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Maestro de ventanas
        'Cursor = Cursors.WaitCursor
        'Dim FrmMaestro As New Maestro
        frmMaestro.MdiParent = Me
        frmMaestro.Visible = True
        ' Anular menu
        MenuPrincipal.MenuItems(0).MenuItems(0).Enabled = False
        'Cursor = Cursors.Default
      Case 1    ' Configuración general
        'Cursor = Cursors.WaitCursor
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: EN CONFIGURACION NO CUENTA
        Dim FrmConfiguracion As New Configuracion
        FrmConfiguracion.MdiParent = Me
        FrmConfiguracion.Visible = True
        ' Anular menu
        MenuPrincipal.MenuItems(0).MenuItems(1).Enabled = False
        'Cursor = Cursors.Default
      Case 2    ' Compensación de saldos de cuentas corrientes
        Cursor = Cursors.WaitCursor
        BarraEstado.Panels(0).Text = CmtCompensacion
        ' ATENCION: COMPENSAR SALDOS CLIENTES: HECHO
        SubCompensacionSaldoCliente()
        ' ATENCION: COMPENSAR SALDOS PROVEEDORES: HECHO
        SubCompensacionSaldoProveedor()
        BarraEstado.Panels(0).Text = ""
        Cursor = Cursors.Default
      Case 4    ' MundoTec sitio web
        Process.Start(CmtWebMundotec)
        'Case 5    ' Actualizaciones web VentaTec
        'System.Diagnostics.Process.Start(CmtWebMundotec & "/ventatecactualizacion.htm")
      Case 5    ' Acerca de VentaTec
        Dim FrmAcercade As New Acercade
        FrmAcercade.ShowDialog()
      Case 6    ' Salir
        End
        'SubSalirSoft()
    End Select
  End Sub

  Private Sub MenuItemTareasClick(ByVal sender As Object, ByVal e As EventArgs)
    Try
      Select Case CType(sender, MenuItem).Index
        Case 0    ' Consulta saldos deudores clientes
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: HECHO
          If FnConAutorizacionVentana("CSaldoCliente") Then
            'Cursor = Cursors.WaitCursor
            Dim FrmCSaldoCliente As New CSaldoCliente
            FrmCSaldoCliente.MdiParent = Me
            FrmCSaldoCliente.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(0).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 1    ' Consulta saldos acreedores proveedores
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          If FnConAutorizacionVentana("CSaldoProveedor") Then
            'Cursor = Cursors.WaitCursor
            Dim FrmCSaldoProveedor As New CSaldoProveedor
            FrmCSaldoProveedor.MdiParent = Me
            FrmCSaldoProveedor.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(1).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 3    ' Movimiento de productos entre depósitos
          If FnConAutorizacionVentana("MExistencia") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            'Dim FrmMExistencia As New MExistencia
            frmMExistencia.MdiParent = Me
            frmMExistencia.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(3).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 4    ' Ajustes de productos en existencia
          If FnConAutorizacionVentana("AExistencia") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            'Dim FrmAExistencia As New AExistencia
            frmAExistencia.MdiParent = Me
            frmAExistencia.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(4).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, _
                            CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 5    ' Consulta existencias de productos
          If FnConAutorizacionVentana("CExistencia") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            Dim FrmCExistencia As New CExistencia
            FrmCExistencia.MdiParent = Me
            FrmCExistencia.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(5).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If

        Case 7    ' Extracción de valores económicos del banco
          If FnConAutorizacionVentana("EValorBanco") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            Dim FrmEValorBanco As New EValorBanco
            FrmEValorBanco.MdiParent = Me
            FrmEValorBanco.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(7).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, _
                            CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 8    ' Busqueda de valores económicos
          If FnConAutorizacionVentana("BValorEconomico") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            Dim FrmBValorEconomico As New BValorEconomico
            FrmBValorEconomico.MdiParent = Me
            FrmBValorEconomico.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(8).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, _
                            CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 9    ' Consulta saldos de bancos
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          If FnConAutorizacionVentana("CSaldoBanco") Then
            'Cursor = Cursors.WaitCursor
            Dim FrmCSaldoBanco As New CSaldoBanco
            FrmCSaldoBanco.MdiParent = Me
            FrmCSaldoBanco.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(9).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 10   ' Consulta resumen de bancos
          If FnConAutorizacionVentana("CResumenBanco") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            Dim FrmCResumenBanco As New CResumenBanco
            FrmCResumenBanco.MdiParent = Me
            FrmCResumenBanco.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(10).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If

        Case 12   ' Macro-modificar precios de productos
          If FnConAutorizacionVentana("MPrecio") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            Dim FrmMPrecio As New MPrecio
            FrmMPrecio.MdiParent = Me
            FrmMPrecio.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(12).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 14   ' Calcular comisiones de vendedores
          If FnConAutorizacionVentana("CComisionVendedor") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            Dim FrmCComisionVendedor As New CComisionVendedor
            FrmCComisionVendedor.MdiParent = Me
            FrmCComisionVendedor.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(14).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Case 16   ' Tablero de control
          If FnConAutorizacionVentana("TableroControl") Then
            'Cursor = Cursors.WaitCursor
            ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
            Dim FrmTableroControl As New TableroControl
            FrmTableroControl.MdiParent = Me
            FrmTableroControl.Visible = True
            MenuPrincipal.MenuItems(1).MenuItems(16).Enabled = False
            'Cursor = Cursors.Default
          Else
            MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If

        Case 18   ' inicialización información base de datos
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          If UsuarioActual.ToLower = "admin" Then
            ' Eliminar solo en caso de estar registrado el sistema
            If EstadoPrograma = Profesional And Not Evaluacion Then
              ' Preguntar dos veces
              If MessageBox.Show("ATENCION: SI CONTINUA ELIMANARA TODOS LOS DATOS DE COMPROBANTES, CUENTAS CORRIENTES, EXISTENCIAS DE DEPOSITOS, CUENTAS COMPRAS, Y CHEQUES." & vbCrLf & "¿DESEA CONTINUAR?", "ATENCION : " & CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                If MessageBox.Show("ATENCION: SI ACEPTA SE ELIMINARA TODA LA INFORMCION MENCIONADA. ULTIMA NOTIFICACION." & vbCrLf & "¿DESEA CONTINUAR?", "ATENCION : " & CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                  Cursor = Cursors.WaitCursor
                  If TmrBloqueo.Enabled Then TmrBloqueo.Stop()
                  ' Inicializar BD registro
                  ' Borrar ctas ctes
                  SubAbrirTblBDRgt("SELECT * FROM VCtaCteCliente")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VCtaCteProveedor")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VCtaCteBanco")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VExistencias")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoCuentaCompra")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoImpuestos")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VTipoValorCarteraVigente")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  SubAbrirTblBDRgt("SELECT * FROM VTipoValorBancoExtraccion")
                  SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
                  ' Si no hubo error, indicar exito con mensaje
                  MessageBox.Show("Se realizó la inicialización de la BDs.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
                  If TmrBloqueo.Enabled Then TmrBloqueo.Start()
                  Cursor = Cursors.Default
                End If
              End If
            Else
              MessageBox.Show("Solo si Gestion es ""activado"" en todas las funciones, es permitido inicializar las BDs.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
          Else
            MessageBox.Show(CmtSoloIngresoAdmin, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
      End Select
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub MenuItemListadoClick(ByVal sender As Object, ByVal e As EventArgs)
    ' Activar ventana listado
    VentanaComoListado = True
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Listado deudores
        If FnConAutorizacionVentana("LDeudores") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLDeudores As New LDeudores
          FrmLDeudores.MdiParent = Me
          FrmLDeudores.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(0).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Listado cuenta corriente cliente
        If FnConAutorizacionVentana("LSaldoCliente") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmCSaldoCliente As New CSaldoCliente
          FrmCSaldoCliente.MdiParent = Me
          FrmCSaldoCliente.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(1).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 2    ' Listado resumen clientes deudores
        If FnConAutorizacionVentana("LResumenDeudor") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLResumenDeudor As New LResumenDeudor
          FrmLResumenDeudor.MdiParent = Me
          FrmLResumenDeudor.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(2).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 3    ' Listado acreedores
        If FnConAutorizacionVentana("LAcreedores") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLAcreedores As New LAcreedores
          FrmLAcreedores.MdiParent = Me
          FrmLAcreedores.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(3).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 4    ' Listado cuenta corriente proveedor
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("LSaldoProveedor") Then
          'Cursor = Cursors.WaitCursor
          'Dim FrmCSaldoProveedor As New CSaldoProveedor
          'FrmCSaldoProveedor.MdiParent = Me
          'FrmCSaldoProveedor.Visible = True
          Dim FrmCSaldoProveedor As New CSaldoProveedor
          FrmCSaldoProveedor.MdiParent = Me
          FrmCSaldoProveedor.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(4).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 5    ' Listado resumen proveedor acreedores
        If FnConAutorizacionVentana("LResumenAcreedor") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLResumenAcreedor As New LResumenAcreedor
          FrmLResumenAcreedor.MdiParent = Me
          FrmLResumenAcreedor.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(5).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 7    ' Listado de comprobantes de productos
        If FnConAutorizacionVentana("LComprobanteProducto") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLComprobanteProducto As New LComprobanteProducto
          FrmLComprobanteProducto.MdiParent = Me
          FrmLComprobanteProducto.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(7).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 8    ' Listado de comprobantes de dinero
        If FnConAutorizacionVentana("LComprobanteDinero") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLComprobanteDinero As New LComprobanteDinero
          FrmLComprobanteDinero.MdiParent = Me
          FrmLComprobanteDinero.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(8).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 9    ' Listado Libro IVA ventas
        If FnConAutorizacionVentana("LLibroIVAVenta") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLLibroIVAVenta As New LLibroIVAVenta
          FrmLLibroIVAVenta.MdiParent = Me
          FrmLLibroIVAVenta.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(9).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 10    ' Listado Libro IVA compras
        If FnConAutorizacionVentana("LLibroIVACompra") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLLibroIVACompra As New LLibroIVACompra
          FrmLLibroIVACompra.MdiParent = Me
          FrmLLibroIVACompra.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(10).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 12    ' Listado bancos
        If FnConAutorizacionVentana("LBanco") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLBanco As New LBanco
          FrmLBanco.MdiParent = Me
          FrmLBanco.Visible = True
          ' Anular menu
          MenuPrincipal.MenuItems(2).MenuItems(12).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 13    ' Listado cheques
        If FnConAutorizacionVentana("LCheque") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLCheque As New LCheque
          FrmLCheque.MdiParent = Me
          FrmLCheque.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(13).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 14    ' Listado resumen de bancos
        If FnConAutorizacionVentana("LResumenBanco") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmCResumenBanco As New CResumenBanco
          FrmCResumenBanco.MdiParent = Me
          FrmCResumenBanco.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(14).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 16    ' Listado de clientes
        If FnConAutorizacionVentana("LCliente") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLCliente As New LCliente
          FrmLCliente.MdiParent = Me
          FrmLCliente.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(16).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 17    ' Listado de proveedores
        If FnConAutorizacionVentana("LProveedor") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLProveedor As New LProveedor
          FrmLProveedor.MdiParent = Me
          FrmLProveedor.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(17).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 18    ' Listado de vendedores
        If FnConAutorizacionVentana("LVendedor") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLVendedor As New LVendedor
          FrmLVendedor.MdiParent = Me
          FrmLVendedor.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(18).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 19    ' Listado de comisiones de vendedores
        If FnConAutorizacionVentana("LComisionVendedor") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmCComisionVendedor As New CComisionVendedor
          FrmCComisionVendedor.MdiParent = Me
          FrmCComisionVendedor.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(19).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 23    ' Listado de cuentas de compras
        If FnConAutorizacionVentana("LCtaCompra") Then
          VentanaComoListado = False
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLCtaCompra As New LCtaCompra
          FrmLCtaCompra.MdiParent = Me
          FrmLCtaCompra.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(23).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 24    ' Listado de transportistas
        If FnConAutorizacionVentana("LTransporte") Then
          VentanaComoListado = False
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLTransporte As New LTransporte
          FrmLTransporte.MdiParent = Me
          FrmLTransporte.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(24).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
    ' Inicializar
    VentanaComoListado = False
  End Sub

  Private Sub MenuItemProductosDepositosClick(ByVal sender As Object, ByVal e As EventArgs)
    VentanaComoListado = True
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Listado de productos
        If FnConAutorizacionVentana("LProducto") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLProducto As New LProducto
          FrmLProducto.MdiParent = Me
          FrmLProducto.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(0).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Listado de depósitos
        If FnConAutorizacionVentana("LDeposito") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLDeposito As New LDeposito
          FrmLDeposito.MdiParent = Me
          FrmLDeposito.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(1).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 2    ' Listado de existencia de productos
        If FnConAutorizacionVentana("LExistenciaProducto") Then
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLExistenciaProducto As New LExistenciaProducto
          FrmLExistenciaProducto.MdiParent = Me
          FrmLExistenciaProducto.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(2).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 3    ' Listado de punto de pedido de productos
        If FnConAutorizacionVentana("LPtoPdoProducto") Then
          VentanaComoListado = False
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLExistenciaProducto As New LExistenciaProducto
          FrmLExistenciaProducto.MdiParent = Me
          FrmLExistenciaProducto.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(3).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 4    ' Listado por rubros
        If FnConAutorizacionVentana("LRubro") Then
          VentanaComoListado = False
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLRubro As New LRubro
          FrmLRubro.MdiParent = Me
          FrmLRubro.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(4).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 5    ' Listado de precios por lista
        If FnConAutorizacionVentana("LPrecioLista") Then
          VentanaComoListado = False
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLPrecioLista As New LPrecioLista
          FrmLPrecioLista.MdiParent = Me
          FrmLPrecioLista.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(5).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 6    ' Listado de precios por cliente
        If FnConAutorizacionVentana("LPrecioCliente") Then
          VentanaComoListado = False
          'Cursor = Cursors.WaitCursor
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmLPrecioCliente As New LPrecioCliente
          FrmLPrecioCliente.MdiParent = Me
          FrmLPrecioCliente.Visible = True
          MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(6).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
    ' Inicializar
    VentanaComoListado = False
  End Sub

  Private Sub MenuItemComprobantesClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Emitir comprobante de producto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("EComprobanteProducto") Then
          'Dim FrmEComprobanteProducto As New EComprobanteProducto
          'FrmEComprobanteProducto.MdiParent = Me
          'FrmEComprobanteProducto.Visible = True
          Dim FrmEComprobanteProducto As New EComprobanteProducto
          FrmEComprobanteProducto.MdiParent = Me
          FrmEComprobanteProducto.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Reimprimir comprobante de producto emitdos
        If FnConAutorizacionVentana("RComprobanteProducto") Then
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmRComprobanteProducto As New RComprobanteProducto
          FrmRComprobanteProducto.MdiParent = Me
          FrmRComprobanteProducto.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 2    ' Consultar comprobante de producto emitidos
        If FnConAutorizacionVentana("CEComprobanteProducto") Then
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmCEComprobanteProducto As New CEComprobanteProducto
          FrmCEComprobanteProducto.MdiParent = Me
          FrmCEComprobanteProducto.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(2).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 3    ' Generar cierre X y/o Z para controlador fiscal
        MessageBox.Show(CmtNoControlFiscal, CmtTituloMensaje, _
                        MessageBoxButtons.OK, MessageBoxIcon.Information)

      Case 5    ' Emitir comprobante de dinero
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("EComprobanteDinero") Then
          'Dim FrmEComprobanteDinero As New EComprobanteDinero
          'FrmEComprobanteDinero.MdiParent = Me
          'FrmEComprobanteDinero.Visible = True
          Dim FrmEComprobanteDinero As New EComprobanteDinero
          FrmEComprobanteDinero.MdiParent = Me
          FrmEComprobanteDinero.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(5).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 6    ' Reimprimir comprobante de dinero emitidos
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("RComprobanteDinero") Then
          Dim FrmRComprobanteDinero As New RComprobanteDinero
          FrmRComprobanteDinero.MdiParent = Me
          FrmRComprobanteDinero.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(6).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 7    ' Consultar comprobante de dinero emitidos
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CEComprobanteDinero") Then
          Dim FrmCEComprobanteDinero As New CEComprobanteDinero
          FrmCEComprobanteDinero.MdiParent = Me
          FrmCEComprobanteDinero.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(7).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 9    ' Consultar configuración comprobantes de producto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CComprobanteProducto") Then
          Dim FrmCComprobanteProducto As New CComprobanteProducto
          FrmCComprobanteProducto.MdiParent = Me
          FrmCComprobanteProducto.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(9).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 10    ' Nuevo/Modificar/Elimimnar configuración compronates de producto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NComprobanteProducto") Then
          'Dim FrmNComprobanteProducto As New NComprobanteProducto
          frmNComprobanteProducto.MdiParent = Me
          frmNComprobanteProducto.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(10).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 12    ' Consultar configuración comprobantes de dinero
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CComprobanteDinero") Then
          Dim FrmCComprobanteDinero As New CComprobanteDinero
          FrmCComprobanteDinero.MdiParent = Me
          FrmCComprobanteDinero.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(12).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 13    ' Nuevo/Modificar/Elimimnar configuración compronates de dinero
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NComprobanteDinero") Then
          'Dim FrmNComprobanteDinero As New NComprobanteDinero
          'FrmNComprobanteDinero.MdiParent = Me
          'FrmNComprobanteDinero.Visible = True
          Dim FrmNComprobanteDinero As New NComprobanteDinero
          FrmNComprobanteDinero.MdiParent = Me
          FrmNComprobanteDinero.Visible = True
          ' Bloquear menú
          MenuPrincipal.MenuItems(3).MenuItems(13).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 14    ' Consultar tipo de valores
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CTipoValor") Then
          Dim FrmCTipoValor As New CTipoValor
          FrmCTipoValor.MdiParent = Me
          FrmCTipoValor.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(14).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 15    ' Nuevo/Modificar/Elimimnar tipo de valores
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NTipoValor") Then
          Dim FrmNTipoValor As New NTipoValor
          FrmNTipoValor.MdiParent = Me
          FrmNTipoValor.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(15).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 17    ' Consultar numeración de comprobantes
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CNumeracion") Then
          Dim FrmCNumeracion As New CNumeracion
          FrmCNumeracion.MdiParent = Me
          FrmCNumeracion.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(17).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 18    ' Nuevo/Modificar/Eliminar Numeración de comprobante&s
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NNumeracion") Then
          Dim FrmNNumeracion As New NNumeracion
          FrmNNumeracion.MdiParent = Me
          FrmNNumeracion.Visible = True
          MenuPrincipal.MenuItems(3).MenuItems(18).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Select
  End Sub

  Private Sub MenuItemDatosClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index

      Case 13    ' Empresa
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NEmpresa") Then
          Dim FrmNEmpresa As New NEmpresa
          FrmNEmpresa.MdiParent = Me
          FrmNEmpresa.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(13).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 14    ' Modificar documentación
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("MDocumento") Then
          Dim FrmMDocumento As New MDocumento
          FrmMDocumento.MdiParent = Me
          FrmMDocumento.Visible = True
          ' Bloquear menú
          MenuPrincipal.MenuItems(4).MenuItems(14).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 18    ' Compactar base de datos
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CompactarBD") Then
          Dim FrmCompactarBD As New CompactarBD
          FrmCompactarBD.MdiParent = Me
          FrmCompactarBD.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(18).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 19    '  Estado
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NActivacion") Then
          Dim FrmNActivacion As New NActivacion
          FrmNActivacion.MdiParent = Me
          FrmNActivacion.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(19).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemClientesClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar cliente
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CCliente") Then
          Dim FrmCCliente As New CCliente
          FrmCCliente.MdiParent = Me
          FrmCCliente.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(0).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar cliente
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NCliente") Then
          'Dim FrmNCliente As New NCliente
          frmNCliente.MdiParent = Me
          frmNCliente.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(0).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemProveedoresClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar proveedor
        If FnConAutorizacionVentana("CProveedor") Then
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmCProveedor As New CProveedor
          FrmCProveedor.MdiParent = Me
          FrmCProveedor.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(3).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar proveedor
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NProveedor") Then
          'Dim FrmNProveedor As New NProveedor
          frmNProveedor.MdiParent = Me
          frmNProveedor.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(3).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemTransporteClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar transportista
        If FnConAutorizacionVentana("CTransporte") Then
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmCTransporte As New CTransporte
          FrmCTransporte.MdiParent = Me
          FrmCTransporte.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(2).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar transportista
        If FnConAutorizacionVentana("NTransporte") Then
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmNTransporte As New NTransporte
          FrmNTransporte.MdiParent = Me
          FrmNTransporte.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(2).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemVendedorClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar vendedor
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CVendedor") Then
          Dim FrmCVendedor As New CVendedor
          FrmCVendedor.MdiParent = Me
          FrmCVendedor.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(1).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar vendedor
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NVendedor") Then
          Dim FrmNVendedor As New NVendedor
          FrmNVendedor.MdiParent = Me
          FrmNVendedor.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(1).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemCuentasComprasClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar cuentas de compras
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CCuentaCompra") Then
          Dim FrmCCuentaCompra As New CCuentaCompra
          FrmCCuentaCompra.MdiParent = Me
          FrmCCuentaCompra.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(4).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar cuentas de compras
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NCuentaCompra") Then
          Dim FrmNCuentaCompra As New NCuentaCompra
          FrmNCuentaCompra.MdiParent = Me
          FrmNCuentaCompra.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(4).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemProductosClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar lista de precios
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CProducto") Then
          Dim FrmCProducto As New CProducto
          FrmCProducto.MdiParent = Me
          FrmCProducto.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar producto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NProducto") Then
          'Dim FrmNProducto As New NProducto
          frmNProducto.MdiParent = Me
          frmNProducto.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 3    ' Consultar rubro de productos
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CRubroProducto") Then
          Dim FrmCRubroProducto As New CRubroProducto
          FrmCRubroProducto.MdiParent = Me
          FrmCRubroProducto.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(3).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 4    ' Nuevo/Modificar/Eliminar rubro de productos
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NRubroProducto") Then
          'Dim FrmNRubroProducto As New NRubroProducto
          'FrmNRubroProducto.MdiParent = Me
          'FrmNRubroProducto.Visible = True
          Dim FrmNRubroProducto As New NRubroProducto
          FrmNRubroProducto.MdiParent = Me
          FrmNRubroProducto.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(4).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 6    ' Consultar familia de productos
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CFamilia") Then
          Dim FrmCFamilia As New CFamilia
          FrmCFamilia.MdiParent = Me
          FrmCFamilia.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(6).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 7    ' Nuevo/Modificar/Eliminar producto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NFamilia") Then
          Dim FrmNFamilia As New NFamilia
          FrmNFamilia.MdiParent = Me
          FrmNFamilia.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(7).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemDepositoClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar depósito
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CDeposito") Then
          Dim FrmCDeposito As New CDeposito
          FrmCDeposito.MdiParent = Me
          FrmCDeposito.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(9).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar lista de precios
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NDeposito") Then
          'Dim FrmNDeposito As New NDeposito
          frmNDeposito.MdiParent = Me
          frmNDeposito.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(9).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemBancosClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar banco
        If FnConAutorizacionVentana("CBanco") Then
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmCBanco As New CBanco
          FrmCBanco.MdiParent = Me
          FrmCBanco.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(12).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar banco
        If FnConAutorizacionVentana("NBanco") Then
          ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
          Dim FrmNBanco As New NBanco
          FrmNBanco.MdiParent = Me
          FrmNBanco.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(12).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemImpositivaClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar condición impositiva
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CImpositiva") Then
          Dim FrmCImpositiva As New CImpositiva
          FrmCImpositiva.MdiParent = Me
          FrmCImpositiva.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(11).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar condición impositiva
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NImpositiva") Then
          Dim FrmNImpositiva As New NImpositiva
          FrmNImpositiva.MdiParent = Me
          FrmNImpositiva.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(11).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemPreciosClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar lista de precio
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: HECHO
        If FnConAutorizacionVentana("CListaPrecio") Then
          Dim FrmCListaPrecio As New CListaPrecio
          FrmCListaPrecio.MdiParent = Me
          FrmCListaPrecio.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar lista de precios
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: HECHO
        If FnConAutorizacionVentana("NListaPrecio") Then
          Dim FrmNListaPrecio As New NListaPrecio
          FrmNListaPrecio.MdiParent = Me
          FrmNListaPrecio.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 3    ' Consultar precios por lista
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: HECHO
        If FnConAutorizacionVentana("CPrecioLista") Then
          Dim FrmCPrecioLista As New CPrecioLista
          FrmCPrecioLista.MdiParent = Me
          FrmCPrecioLista.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(3).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 4    ' Nuevo/Modificar/Eliminar precios por lista
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: HECHO
        If FnConAutorizacionVentana("NPrecioLista") Then
          'Dim FrmNPrecioLista As New NPrecioLista
          'FrmNPrecioLista.MdiParent = Me
          'FrmNPrecioLista.Visible = True
          Dim FrmNPrecioLista As New NPrecioLista
          FrmNPrecioLista.MdiParent = Me
          FrmNPrecioLista.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(4).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 6    ' Consultar precios por cliente
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CPrecioCliente") Then
          Dim FrmCPrecioCliente As New CPrecioCliente
          FrmCPrecioCliente.MdiParent = Me
          FrmCPrecioCliente.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(6).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 7    ' Nuevo/Modificar/Eliminar precios por cliente
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NPrecioCliente") Then
          Dim FrmNPrecioCliente As New NPrecioCliente
          FrmNPrecioCliente.MdiParent = Me
          FrmNPrecioCliente.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(7).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemImpuestosClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Consultar impuesto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("CImpuesto") Then
          Dim FrmCImpuesto As New CImpuesto
          FrmCImpuesto.MdiParent = Me
          FrmCImpuesto.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(8).MenuItems(0).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 1    ' Nuevo/Modificar/Eliminar impuesto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("NImpuesto") Then
          'Dim FrmNImpuesto As New NImpuesto
          frmNImpuesto.MdiParent = Me
          frmNImpuesto.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(8).MenuItems(1).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

      Case 3    ' Macro-modificar impuesto
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
        If FnConAutorizacionVentana("MImpuesto") Then
          Dim FrmMImpuesto As New MImpuesto
          FrmMImpuesto.MdiParent = Me
          FrmMImpuesto.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(8).MenuItems(3).Enabled = False
        Else
          MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemUsuariosClick(ByVal sender As Object, ByVal e As EventArgs)
    Select Case CType(sender, MenuItem).Index
      Case 0    ' Nuevo/Eliminar usuarios
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: HECHO
        If UsuarioActual.ToLower = "admin" Then
          'Cursor = Cursors.WaitCursor
          Dim FrmNUsuario As New NUsuario
          FrmNUsuario.MdiParent = Me
          FrmNUsuario.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(16).MenuItems(0).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtSoloIngresoAdmin, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      Case 2    ' Consulta saldos acreedores proveedores
        ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO: HECHO
        If UsuarioActual.ToLower = "admin" Then
          'Cursor = Cursors.WaitCursor
          Dim FrmPUsuario As New PUsuario
          FrmPUsuario.MdiParent = Me
          FrmPUsuario.Visible = True
          MenuPrincipal.MenuItems(4).MenuItems(16).MenuItems(2).Enabled = False
          'Cursor = Cursors.Default
        Else
          MessageBox.Show(CmtSoloIngresoAdmin, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Select
  End Sub

  Private Sub MenuItemVentanaClick(ByVal sender As Object, ByVal e As EventArgs)
    Try
      Select Case CType(sender, MenuItem).Index
        Case 0  ' Mosaico
          Me.LayoutMdi(MdiLayout.TileHorizontal)
        Case 1  ' Cascada
          Me.LayoutMdi(MdiLayout.Cascade)
        Case 3
          Help.ShowHelp(Me, "file://" & Application.StartupPath & "\Ayuda.chm")
        Case 5  ' Llamar calculadora de Windows
          Shell("calc.exe", AppWinStyle.NormalFocus)
        Case 6  ' Ordenar iconos
          Me.LayoutMdi(MdiLayout.ArrangeIcons)
        Case 9
          Dim frmUsuario As New Usuario
          frmUsuario.TexUsuario.Text = ""
          frmUsuario.TexClave.Text = ""
          frmUsuario.TexNuevaClaveRepite.Text = ""
          frmUsuario.TexNuevaClave.Text = ""
          frmUsuario.ShowDialog()
      End Select
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BarraEstado_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BarraEstado.Click
    'Dim FrmMaestro As New Maestro
    frmMaestro.MdiParent = Me
    frmMaestro.Visible = True
    MenuPrincipal.MenuItems(0).MenuItems(0).Enabled = False
  End Sub

  Private Sub BarraEstado_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BarraEstado.MouseMove
    BarraEstado.Panels(0).Text = "Haga clic sobre esta barra abrir Maestro de formularios"
  End Sub

    ' ATENCION: NO FUNCIONA EL EVENTO EN MDIFORM
    'Private Sub VentaTec_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    'If TmrBloqueo.Enabled Then
    'TmrBloqueo.Stop()
    'TmrBloqueo.Start()
    'End If
    'BarraEstado.Panels(0).Text = ""
    'End Sub

  Private Sub TmrBloqueo_Tick(sender As Object, e As System.EventArgs) Handles TmrBloqueo.Tick
    Dim frmUsuario As New Usuario
    TmrBloqueo.Stop()
    frmUsuario.TexUsuario.Text = ""
    frmUsuario.TexClave.Text = ""
    frmUsuario.TexNuevaClaveRepite.Text = ""
    frmUsuario.TexNuevaClave.Text = ""
    frmUsuario.ShowDialog()
    TmrBloqueo.Start()
  End Sub

End Class
