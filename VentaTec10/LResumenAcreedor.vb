Imports System.Drawing.Printing

Public Class LResumenAcreedor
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
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents ChcProveedor As System.Windows.Forms.CheckBox
  Friend WithEvents ListaProveedor As System.Windows.Forms.ListBox
  Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
  Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
  Friend WithEvents EqtProveedor As System.Windows.Forms.Label
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
  Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtDesdeFecha = New System.Windows.Forms.Label()
    Me.EqtHastaFecha = New System.Windows.Forms.Label()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.ChcProveedor = New System.Windows.Forms.CheckBox()
    Me.ListaProveedor = New System.Windows.Forms.ListBox()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.EqtProveedor = New System.Windows.Forms.Label()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisComentario.SuspendLayout()
    Me.SuspendLayout()
    '
    'DiaHastaFecha
    '
    Me.DiaHastaFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.DiaHastaFecha.Location = New System.Drawing.Point(120, 272)
    Me.DiaHastaFecha.Name = "DiaHastaFecha"
    Me.DiaHastaFecha.Size = New System.Drawing.Size(200, 20)
    Me.DiaHastaFecha.TabIndex = 151
    '
    'EqtDesdeFecha
    '
    Me.EqtDesdeFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtDesdeFecha.AutoSize = True
    Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 240)
    Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
    Me.EqtDesdeFecha.Size = New System.Drawing.Size(85, 13)
    Me.EqtDesdeFecha.TabIndex = 153
    Me.EqtDesdeFecha.Text = "Desde la fecha :"
    '
    'EqtHastaFecha
    '
    Me.EqtHastaFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtHastaFecha.AutoSize = True
    Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 272)
    Me.EqtHastaFecha.Name = "EqtHastaFecha"
    Me.EqtHastaFecha.Size = New System.Drawing.Size(82, 13)
    Me.EqtHastaFecha.TabIndex = 152
    Me.EqtHastaFecha.Text = "Hasta la fecha :"
    '
    'DiaDesdeFecha
    '
    Me.DiaDesdeFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.DiaDesdeFecha.Location = New System.Drawing.Point(120, 240)
    Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
    Me.DiaDesdeFecha.Size = New System.Drawing.Size(200, 20)
    Me.DiaDesdeFecha.TabIndex = 150
    '
    'ChcProveedor
    '
    Me.ChcProveedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcProveedor.Location = New System.Drawing.Point(24, 208)
    Me.ChcProveedor.Name = "ChcProveedor"
    Me.ChcProveedor.Size = New System.Drawing.Size(224, 16)
    Me.ChcProveedor.TabIndex = 161
    Me.ChcProveedor.Text = "&Todos los proveedores"
    '
    'ListaProveedor
    '
    Me.ListaProveedor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaProveedor.HorizontalScrollbar = True
    Me.ListaProveedor.Location = New System.Drawing.Point(16, 32)
    Me.ListaProveedor.Name = "ListaProveedor"
    Me.ListaProveedor.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaProveedor.Size = New System.Drawing.Size(304, 173)
    Me.ListaProveedor.Sorted = True
    Me.ListaProveedor.TabIndex = 160
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(336, 48)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 156
    Me.BtnCImpresion.Text = "Config. Imp."
    '
    'BtnImprimir
    '
    Me.BtnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnImprimir.BackColor = System.Drawing.SystemColors.Control
    Me.BtnImprimir.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnImprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnImprimir.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnImprimir.Location = New System.Drawing.Point(336, 64)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 155
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(368, 8)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 158
    Me.Imagen1.TabStop = False
    '
    'EqtProveedor
    '
    Me.EqtProveedor.AutoSize = True
    Me.EqtProveedor.Location = New System.Drawing.Point(24, 16)
    Me.EqtProveedor.Name = "EqtProveedor"
    Me.EqtProveedor.Size = New System.Drawing.Size(137, 13)
    Me.EqtProveedor.TabIndex = 154
    Me.EqtProveedor.Text = "Selección de proveedores :"
    '
    'PrintDocumento
    '
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(336, 184)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(104, 80)
    Me.DisComentario.TabIndex = 162
    Me.DisComentario.TabStop = False
    '
    'EqtComentario
    '
    Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(88, 56)
    Me.EqtComentario.TabIndex = 0
    Me.EqtComentario.Text = "Si no se realiza selección, se consideran todos los datos."
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(344, 88)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 163
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'LResumenAcreedor
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(448, 302)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisComentario)
    Me.Controls.Add(Me.ChcProveedor)
    Me.Controls.Add(Me.ListaProveedor)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Controls.Add(Me.EqtProveedor)
    Me.Controls.Add(Me.EqtDesdeFecha)
    Me.Controls.Add(Me.EqtHastaFecha)
    Me.Controls.Add(Me.DiaHastaFecha)
    Me.Controls.Add(Me.DiaDesdeFecha)
    Me.Name = "LResumenAcreedor"
    Me.Text = "Listado resumen cuenta proveedores"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisComentario.ResumeLayout(False)
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LResumenAcreedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Icons
    SubIconVentana(Me, "01000")
    SubIconImprimir(Imagen1)
    ' Determinar fecha
    DiaDesdeFecha.Value = Today.Date.AddDays(-7)
  End Sub

  Private Sub LResumenAcreedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Ciclo As Int32
    Dim CicloProveedor As Int32
    Dim CicloPago As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim ProveedorActual As String
    Dim TotalProveedorDebito As Double
    Dim TotalProveedorPago As Double
    Dim SaldoProveedorAnterior As Double
    Dim SaldoProveedorFinal As Double
    InformacionImpresion = ""
    Try
      If ChcProveedor.Checked Or ListaProveedor.SelectedItems.Count = 0 Then
        Cursor = Cursors.WaitCursor
        ' ATENCION: 02/06/2008 EXISTEN PROBLEMAS DE FECHAS MODO NORTEAMERICANO Y ARGENTINO: HECHO
        FechaDesde = DiaDesdeFecha.Value
        FechaHasta = DiaHastaFecha.Value
        ' ATENCION: FALTARIAN CD QUE SEAN CREDITO PARA EL PROVEEDOR
        '           LO HACEMOS DENTRO DE FOR
        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE DeduccionCtaCte = 'Credito' AND ConfiguracionDeduccion = 'Proveedor' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY ClienteProveedor, Fecha, PtoVtaComprobante, NumeroComprobante")
        Dim FTblRgtB As DataRow = TTblRgt.Rows(0)
        ' Inicializar                
        ProveedorActual = FTblRgtB("ClienteProveedor").ToString
        ' Agrupar por cliente
        For Ciclo = 0 To TTblRgt.Rows.Count - 1
          Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
          ' Verificamos si se cambia de cliente
          If ProveedorActual <> FTblRgt("ClienteProveedor").ToString Then
            ' Calculamos los CD que son crédito
            SubAbrirTblBDRgt5("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ProveedorActual & "' AND OperacionEnCartera = 'Suma' AND MovimientoConCartera = 'Proveedor' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
            ' Sumamos CD debito
            For CicloProveedor = 0 To TTblRgt5.Rows.Count - 1
              Dim FTblRgt5 As DataRow = TTblRgt5.Rows(CicloProveedor)
              ' Sumar total debito
              TotalProveedorDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt5("ImporteTotal").ToString))
            Next
            ' Imprimir cliente
            SubImrimirProveedor(ProveedorActual, TotalProveedorDebito)
            ' Inicializar
            TotalProveedorDebito = 0
          End If
          ' Sumar total debito
          TotalProveedorDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
          ' Actualizar cliente
          ProveedorActual = FTblRgt("ClienteProveedor").ToString
        Next
        ' Imprimir cliente
        SubImrimirProveedor(ProveedorActual, TotalProveedorDebito)
      Else
        ' Selección por control lista
        ' Imprimir proveedores seleccionados
        For Ciclo = 0 To ListaProveedor.SelectedItems.Count - 1
          ' Abrir tabla
          ' ATENCION: 02/06/2008 EXISTEN PROBLEMAS DE FECHAS MODO NORTEAMERICANO Y ARGENTINO: HECHO
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          ' ATENCION: FALTARIAN CD QUE SEAN CREDITO PARA EL PROVEEDOR
          '           SE AGREGA SQL
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE  ClienteProveedor = '" & ListaProveedor.SelectedItems(Ciclo).ToString & "' AND DeduccionCtaCte = 'Credito' AND ConfiguracionDeduccion = 'Proveedor' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
          SubAbrirTblBDRgt5("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ListaProveedor.SelectedItems(Ciclo).ToString & "' AND OperacionEnCartera = 'Suma' AND MovimientoConCartera = 'Proveedor' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
          ' Inicializar                
          TotalProveedorDebito = 0
          ' CP
          For CicloProveedor = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(CicloProveedor)
            ' Sumar total debito
            TotalProveedorDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
          Next
          ' CD
          For CicloProveedor = 0 To TTblRgt5.Rows.Count - 1
            Dim FTblRgt5 As DataRow = TTblRgt5.Rows(CicloProveedor)
            ' Sumar total debito
            TotalProveedorDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt5("ImporteTotal").ToString))
          Next
          ' Sacamos los pagos del cliente
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          ' ATENCION: FALTA TENER EN CUENTA CP COMO SER NOTAS DE CREDITO: HECHO
          SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ListaProveedor.SelectedItems(Ciclo).ToString & "' AND OperacionEnCartera = 'Resta' AND MovimientoConCartera = 'Proveedor' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
          SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND DeduccionCtaCte = 'Debito' AND ConfiguracionDeduccion = 'Proveedor' AND ClienteProveedor = '" & ListaProveedor.SelectedItems(Ciclo).ToString & "' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
          ' Inicializar
          TotalProveedorPago = 0
          ' CD
          For CicloPago = 0 To TTblRgt2.Rows.Count - 1
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloPago)
            ' Sumar total pago
            TotalProveedorPago += Val(FnFormulaNumeroComaPorPunto(FTblRgt2("ImporteTotal").ToString))
          Next
          ' CP
          For CicloPago = 0 To TTblRgt4.Rows.Count - 1
            Dim FTblRgt4 As DataRow = TTblRgt4.Rows(CicloPago)
            ' Sumar total pago
            TotalProveedorPago += Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Total").ToString))
          Next
          ' sacamos el saldo en cta cte en la última fecha
          ' SQL del proveedor seleccionado y con su respectiva fecha
          FechaDesde = DiaDesdeFecha.Value
          SubAbrirTblBDRgt3("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & ListaProveedor.SelectedItems(Ciclo).ToString & "' AND Fecha <= #" & FechaDesde.ToString("MM/dd/yyyy") & "# ORDER BY Fecha DESC, Hora DESC")
          If TTblRgt3.Rows.Count = 0 Then
            'If CBool(Err.Number) Then
            'Err.Clear()
            SaldoProveedorAnterior = 0
          Else
            Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
            SaldoProveedorAnterior = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("SaldoPosterior").ToString))
          End If
          ' Calcular saldo final
          SaldoProveedorFinal = SaldoProveedorAnterior - TotalProveedorDebito + TotalProveedorPago
          ' Imprimimos linea de cliente
          InformacionImpresion += ListaProveedor.SelectedItems(Ciclo).ToString & Space(64 - ListaProveedor.SelectedItems(Ciclo).ToString.Length - FormatNumber(SaldoProveedorAnterior, 2).Length) & FormatNumber(SaldoProveedorAnterior, 2) & Space(14 - FormatNumber(TotalProveedorDebito, 2).Length) & FormatNumber(TotalProveedorDebito, 2) & Space(14 - FormatNumber(TotalProveedorPago, 2).Length) & FormatNumber(TotalProveedorPago, 2) & Space(14 - FormatNumber(SaldoProveedorFinal, 2).Length) & FormatNumber(SaldoProveedorFinal, 2) & vbCrLf & vbTab
        Next
      End If
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
      If ChcPrevisualizar.Checked Then
        ' Previsualización
        Dim ppd As New PrintPreviewDialog
        With ppd
          .Document = PrintDocumento
          .Text = CmtTituloMensaje
          .Icon = New System.Drawing.Icon(Application.StartupPath & "\MundoTec.ico")
          .ShowDialog()
        End With
      Else
        ' Impresión directa
        Dim pd As New PrintDialog
        With pd
          .Document = PrintDocumento
          .AllowSomePages = True
          If .ShowDialog = DialogResult.OK Then PrintDocumento.Print()
        End With
      End If
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
      Cursor = Cursors.Default
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    End Try
  End Sub

  Private Sub SubImrimirProveedor(ByVal ProveedorActual As String, ByVal TotalProveedorDebito As Double)
    Dim CicloPago As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim TotalProveedorPago As Double
    Dim SaldoProveedorAnterior As Double
    Dim SaldoProveedorFinal As Double
    ' pagos del cliente
    Try
      FechaDesde = DiaDesdeFecha.Value
      FechaHasta = DiaHastaFecha.Value
      ' ATENCION: FALTA TENER EN CUENTA CP COMO SER NOTAS DE CREDITO
      SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ProveedorActual & "' AND OperacionEnCartera = 'Resta' AND MovimientoConCartera = 'Proveedor' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
      SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND DeduccionCtaCte = 'Debito' AND ConfiguracionDeduccion = 'Proveedor' AND ClienteProveedor = '" & ProveedorActual & "' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
      ' Inicializar
      TotalProveedorPago = 0
      ' Sumamos CD
      For CicloPago = 0 To TTblRgt2.Rows.Count - 1
        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloPago)
        ' Sumar total pago
        TotalProveedorPago += Val(FnFormulaNumeroComaPorPunto(FTblRgt2("ImporteTotal").ToString))
      Next
      ' Sumamos CP
      For CicloPago = 0 To TTblRgt4.Rows.Count - 1
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(CicloPago)
        ' Sumar total pago
        TotalProveedorPago += Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Total").ToString))
      Next
      ' sacamos el saldo en cta cte en la última fecha
      ' SQL del cliente seleccionado y con su respectiva fecha
      FechaDesde = DiaDesdeFecha.Value
      SubAbrirTblBDRgt3("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & ProveedorActual & "' AND Fecha <= #" & FechaDesde.ToString("MM/dd/yyyy") & "# ORDER BY Fecha DESC, Hora DESC")
      If TTblRgt3.Rows.Count = 0 Then
        'If CBool(Err.Number) Then
        'Err.Clear()
        SaldoProveedorAnterior = 0
      Else
        Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
        SaldoProveedorAnterior = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("SaldoPosterior").ToString))
      End If
      ' Calcular saldo final
      SaldoProveedorFinal = SaldoProveedorAnterior - TotalProveedorDebito + TotalProveedorPago
      ' Imprimimos linea de cliente
      InformacionImpresion += ProveedorActual & Space(64 - ProveedorActual.Length - FormatNumber(SaldoProveedorAnterior, 2).Length) & FormatNumber(SaldoProveedorAnterior, 2) & Space(14 - FormatNumber(TotalProveedorDebito, 2).Length) & FormatNumber(TotalProveedorDebito, 2) & Space(14 - FormatNumber(TotalProveedorPago, 2).Length) & FormatNumber(TotalProveedorPago, 2) & Space(14 - FormatNumber(SaldoProveedorFinal, 2).Length) & FormatNumber(SaldoProveedorFinal, 2) & vbCrLf & vbTab
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub LResumenAcreedor_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(5).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcProveedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcProveedor.CheckedChanged
    'If CheckProveedor.Checked Then
    'ListaProveedor.Enabled = False
    'Else
    'ListaProveedor.Enabled = True
    'End If
    ListaProveedor.Enabled = ChcProveedor.Checked
  End Sub

    Private Sub LResumenAcreedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VProveedor")
            ' combinada proveedor
            ListaProveedor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not (FTbl("NombreProveedor").ToString = SinProveedor Or FTbl("NombreProveedor").ToString = UsualmenteProducido) Then ListaProveedor.Items.Add(FTbl("NombreProveedor").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnCImpresion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCImpresion.Click
        Try
            Dim psd As New PageSetupDialog
            With psd
                .Document = PrintDocumento
                .PageSettings = PrintDocumento.DefaultPageSettings
            End With

            If psd.ShowDialog = DialogResult.OK Then
                PrintDocumento.DefaultPageSettings = psd.PageSettings
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

        Try
            With PrintDocumento.DefaultPageSettings
                .Margins.Left = 35
                .Margins.Right = 5
                .Margins.Top = 170
                ' Initialize local variables that contain the bounds of the printing 
                ' area rectangle.
                intPrintAreaHeight = .PaperSize.Height - .Margins.Top - .Margins.Bottom
                intPrintAreaWidth = .PaperSize.Width - .Margins.Left - .Margins.Right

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

            Do While intCurrentChar < InformacionImpresion.Length

                Pagina += 1

                e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1), font8, _
                            New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
                            intCharsFitted, intLinesFilled)


                If (Pagina >= PrintDocumento.PrinterSettings.FromPage And Pagina <= PrintDocumento.PrinterSettings.ToPage) Or PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
                    'SueldoTec.DefInstance.Cursor =Cursors.WaitCursor
                    SubAbrirTblBD3("SELECT * FROM VEmpresa")
                    Dim FTbl3 As DataRow = TTbl3.Rows(0)
                    e.Graphics.DrawString("Listado resumen proveedores acreedores", font25, Brushes.Blue, 195, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString(Space(4) & "Cliente" & Space(40) & "Saldo Inicial       Créditos       Débitos       Saldo Final", font8, Brushes.Black, 35, 135)
                    ' Print the text to the page.
                    e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)

                    intCurrentChar += intCharsFitted

                    Exit Do

                End If
                intCurrentChar += intCharsFitted

            Loop

            If PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
                If intCurrentChar < InformacionImpresion.Length Then
                    e.HasMorePages = True
                Else
                    e.HasMorePages = False
                    ' You must explicitly reset intCurrentChar as it is static.
                    intCurrentChar = 0
                    Pagina = 0
                    Cursor = Cursors.Default
                End If
            Else
                If intCurrentChar < InformacionImpresion.Length And Pagina < PrintDocumento.PrinterSettings.ToPage Then
                    e.HasMorePages = True
                Else
                    e.HasMorePages = False
                    ' You must explicitly reset intCurrentChar as it is static.
                    intCurrentChar = 0
                    Pagina = 0
                    Cursor = Cursors.Default
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
