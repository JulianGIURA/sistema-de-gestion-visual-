Imports System.Drawing.Printing

Public Class LResumenDeudor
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
  Friend WithEvents ChcCliente As System.Windows.Forms.CheckBox
  Friend WithEvents ListaCliente As System.Windows.Forms.ListBox
  Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
  Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
  Friend WithEvents EqtCliente As System.Windows.Forms.Label
  Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
  Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
  Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
  Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.ChcCliente = New System.Windows.Forms.CheckBox()
    Me.ListaCliente = New System.Windows.Forms.ListBox()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.EqtCliente = New System.Windows.Forms.Label()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtDesdeFecha = New System.Windows.Forms.Label()
    Me.EqtHastaFecha = New System.Windows.Forms.Label()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisComentario.SuspendLayout()
    Me.SuspendLayout()
    '
    'ChcCliente
    '
    Me.ChcCliente.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcCliente.Location = New System.Drawing.Point(24, 208)
    Me.ChcCliente.Name = "ChcCliente"
    Me.ChcCliente.Size = New System.Drawing.Size(280, 16)
    Me.ChcCliente.TabIndex = 53
    Me.ChcCliente.Text = "&Todos los clientes"
    '
    'ListaCliente
    '
    Me.ListaCliente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaCliente.HorizontalScrollbar = True
    Me.ListaCliente.Location = New System.Drawing.Point(16, 32)
    Me.ListaCliente.Name = "ListaCliente"
    Me.ListaCliente.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaCliente.Size = New System.Drawing.Size(304, 173)
    Me.ListaCliente.Sorted = True
    Me.ListaCliente.TabIndex = 52
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(336, 48)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 48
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
    Me.BtnImprimir.TabIndex = 47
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
    Me.Imagen1.TabIndex = 50
    Me.Imagen1.TabStop = False
    '
    'EqtCliente
    '
    Me.EqtCliente.AutoSize = True
    Me.EqtCliente.Location = New System.Drawing.Point(24, 16)
    Me.EqtCliente.Name = "EqtCliente"
    Me.EqtCliente.Size = New System.Drawing.Size(114, 13)
    Me.EqtCliente.TabIndex = 46
    Me.EqtCliente.Text = "Selección de clientes :"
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
    'PrintDocumento
    '
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(336, 176)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(96, 104)
    Me.DisComentario.TabIndex = 154
    Me.DisComentario.TabStop = False
    '
    'EqtComentario
    '
    Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(80, 80)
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
    Me.ChcPrevisualizar.TabIndex = 160
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'LResumenDeudor
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(448, 310)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisComentario)
    Me.Controls.Add(Me.DiaHastaFecha)
    Me.Controls.Add(Me.EqtDesdeFecha)
    Me.Controls.Add(Me.EqtHastaFecha)
    Me.Controls.Add(Me.EqtCliente)
    Me.Controls.Add(Me.DiaDesdeFecha)
    Me.Controls.Add(Me.ChcCliente)
    Me.Controls.Add(Me.ListaCliente)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LResumenDeudor"
    Me.Text = "Listado resumen cuenta clientes"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisComentario.ResumeLayout(False)
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LResumenDeudor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Icons
    SubIconVentana(Me, "Pretty Checkbook")
    SubIconImprimir(Imagen1)
    ' Determinar fecha
    DiaDesdeFecha.Value = Today.Date.AddDays(-7)
  End Sub

  Private Sub LResumenDeudor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub LResumenDeudor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VCliente")
      ' combinada de datos
      ListaCliente.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        ListaCliente.Items.Add(FTbl("NombreCliente").ToString)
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

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Ciclo As Int32
    Dim CicloCliente As Int32
    Dim CicloPago As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim ClienteActual As String
    Dim TotalClienteDebito As Double
    Dim TotalClientePago As Double
    Dim SaldoClienteAnterior As Double
    Dim SaldoClienteFinal As Double
    InformacionImpresion = ""
    Try
      If ChcCliente.Checked Or ListaCliente.SelectedItems.Count = 0 Then
        ' Abrir tabla
        ' ATENCION: 02/06/2008 EXISTEN PROBLEMAS DE FECHAS MODO NORTEAMERICANO Y ARGENTINO: HECHO
        FechaDesde = DiaDesdeFecha.Value
        FechaHasta = DiaHastaFecha.Value
        ' ATENCION: ERROR: PUEDE HABER DEBITOS EN CD, AUNQUE NO TAN PROBABLE
        '           LO HACEMOS DENTRO DE FOR
        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND DeduccionCtaCte = 'Debito' AND ConfiguracionDeduccion = 'Cliente' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY ClienteProveedor, Fecha, PtoVtaComprobante, NumeroComprobante")
        Dim FTblRgtB As DataRow = TTblRgt.Rows(0)
        ' Inicializar                
        ClienteActual = FTblRgtB("ClienteProveedor").ToString
        ' Agrupar por cliente
        For Ciclo = 0 To TTblRgt.Rows.Count - 1
          Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
          ' Verificamos si se cambia de cliente
          If ClienteActual <> FTblRgt("ClienteProveedor").ToString Then
            ' Calculamos los CD que son débito
            SubAbrirTblBDRgt5("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ClienteActual & "' AND OperacionEnCartera = 'Resta' AND MovimientoConCartera = 'Cliente' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
            ' Sumamos CD debito
            For CicloCliente = 0 To TTblRgt5.Rows.Count - 1
              Dim FTblRgt5 As DataRow = TTblRgt5.Rows(CicloCliente)
              ' Sumar total debito
              TotalClienteDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt5("ImporteTotal").ToString))
            Next
            ' Imprimir cliente
            SubImrimirCliente(ClienteActual, TotalClienteDebito)
            ' Inicializar
            TotalClienteDebito = 0
          End If
          ' Sumar total debito
          TotalClienteDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
          ' Actualizar cliente
          ClienteActual = FTblRgt("ClienteProveedor").ToString
        Next
        ' Imprimir cliente
        SubImrimirCliente(ClienteActual, TotalClienteDebito)
      Else
        ' Selección por control lista
        ' Imprimir proveedores seleccionados
        For Ciclo = 0 To ListaCliente.SelectedItems.Count - 1
          ' Abrir tabla
          ' ATENCION: 02/06/2008 EXISTEN PROBLEMAS DE FECHAS MODO NORTEAMERICANO Y ARGENTINO: SOLUCIONADO
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          ' ATENCION: ERROR: PUEDE HABER DEBITOS EN CD, AUNQUE NO TAN PROBABLE
          '           SE AGREGO SQL
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND ClienteProveedor = '" & ListaCliente.SelectedItems(Ciclo).ToString & "' AND DeduccionCtaCte = 'Debito' AND ConfiguracionDeduccion = 'Cliente' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY ClienteProveedor, Fecha, PtoVtaComprobante, NumeroComprobante")
          SubAbrirTblBDRgt5("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ListaCliente.SelectedItems(Ciclo).ToString & "' AND OperacionEnCartera = 'Resta' AND MovimientoConCartera = 'Cliente' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
          ' Inicializar                
          TotalClienteDebito = 0
          ' CP
          For CicloCliente = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(CicloCliente)
            ' Sumar total debito
            TotalClienteDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
          Next
          ' CD
          For CicloCliente = 0 To TTblRgt5.Rows.Count - 1
            Dim FTblRgt5 As DataRow = TTblRgt5.Rows(CicloCliente)
            ' Sumar total debito
            TotalClienteDebito += Val(FnFormulaNumeroComaPorPunto(FTblRgt5("ImporteTotal").ToString))
          Next
          ' Sacamos los pagos del cliente
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          ' ATENCION: ERROR: AQUI SE OBTIENEN LOS RECIBOS, PERO TAMBIEN HAY NOTAS DE CREDITO QUE SON CP: HECHO
          SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ListaCliente.SelectedItems(Ciclo).ToString & "' AND OperacionEnCartera = 'Suma' AND MovimientoConCartera = 'Cliente' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
          SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND DeduccionCtaCte = 'Credito' AND ConfiguracionDeduccion = 'Cliente' AND ClienteProveedor = '" & ListaCliente.SelectedItems(Ciclo).ToString & "' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
          ' Inicializar
          TotalClientePago = 0
          '' Saber si hubo error
          'If Not CBool(Err.Number) Then
          ' CP
          For CicloPago = 0 To TTblRgt4.Rows.Count - 1
            Dim FTblRgt4 As DataRow = TTblRgt4.Rows(CicloPago)
            ' Sumar total pago
            TotalClientePago += Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Total").ToString))
          Next
          ' CD
          For CicloPago = 0 To TTblRgt2.Rows.Count - 1
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloPago)
            ' Sumar total pago
            TotalClientePago += Val(FnFormulaNumeroComaPorPunto(FTblRgt2("ImporteTotal").ToString))
          Next
          'Else
          'Err.Clear()
          'End If
          ' sacamos el saldo en cta cte en la última fecha
          ' SQL del cliente seleccionado y con su respectiva fecha
          FechaDesde = DiaDesdeFecha.Value
          SubAbrirTblBDRgt3("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & ListaCliente.SelectedItems(Ciclo).ToString & "' AND Fecha <= #" & FechaDesde.ToString("MM/dd/yyyy") & "# ORDER BY Fecha DESC, Hora DESC")
          If TTblRgt3.Rows.Count = 0 Then
            'If CBool(Err.Number) Then
            'Err.Clear()
            SaldoClienteAnterior = 0
          Else
            Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
            SaldoClienteAnterior = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("SaldoPosterior").ToString))
          End If
          ' Calcular saldo final
          SaldoClienteFinal = SaldoClienteAnterior + TotalClienteDebito - TotalClientePago
          ' Imprimimos linea de cliente
          InformacionImpresion += ListaCliente.SelectedItems(Ciclo).ToString & Space(64 - ListaCliente.SelectedItems(Ciclo).ToString.Length - FormatNumber(SaldoClienteAnterior, 2).Length) & FormatNumber(SaldoClienteAnterior, 2) & Space(14 - FormatNumber(TotalClienteDebito, 2).Length) & FormatNumber(TotalClienteDebito, 2) & Space(14 - FormatNumber(TotalClientePago, 2).Length) & FormatNumber(TotalClientePago, 2) & Space(14 - FormatNumber(SaldoClienteFinal, 2).Length) & FormatNumber(SaldoClienteFinal, 2) & vbCrLf & vbTab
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

  Private Sub SubImrimirCliente(ByVal ClienteActual As String, ByVal TotalClienteDebito As Double)
    Dim Ciclo As Int32
    Dim CicloPago As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim TotalClientePago As Double
    Dim SaldoClienteAnterior As Double
    Dim SaldoClienteFinal As Double
    ' Sacamos los pagos del cliente
    On Error Resume Next
    FechaDesde = DiaDesdeFecha.Value
    FechaHasta = DiaHastaFecha.Value
    ' ATENCION: ERROR: AQUI SE OBTIENEN LOS RECIBOS, PERO TAMBIEN HAY NOTAS DE CREDITO QUE SON CP: HECHO
    SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE ClienteProveedorBancoES = '" & ClienteActual & "' AND OperacionEnCartera = 'Suma' AND MovimientoConCartera = 'Cliente' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
    SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND DeduccionCtaCte = 'Credito' AND ConfiguracionDeduccion = 'Cliente' AND ClienteProveedor = '" & ClienteActual & "' AND Fecha > #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante")
    ' Inicializar
    TotalClientePago = 0
    ' Saber si hubo error
    If Not CBool(Err.Number) Then
      ' Sumamos CD
      For CicloPago = 0 To TTblRgt2.Rows.Count - 1
        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloPago)
        ' Sumar total pago
        TotalClientePago += Val(FnFormulaNumeroComaPorPunto(FTblRgt2("ImporteTotal").ToString))
      Next
      ' Sumamos CP
      For CicloPago = 0 To TTblRgt4.Rows.Count - 1
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(CicloPago)
        ' Sumar total pago
        TotalClientePago += Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Total").ToString))
      Next
    Else
      Err.Clear()
    End If
    ' sacamos el saldo en cta cte en la última fecha
    ' SQL del cliente seleccionado y con su respectiva fecha
    FechaDesde = DiaDesdeFecha.Value
    SubAbrirTblBDRgt3("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & ClienteActual & "' AND Fecha <= #" & FechaDesde.ToString("MM/dd/yyyy") & "# ORDER BY Fecha DESC, Hora DESC")
    Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
    If CBool(Err.Number) Then
      Err.Clear()
      SaldoClienteAnterior = 0
    Else
      SaldoClienteAnterior = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("SaldoPosterior").ToString))
    End If
    On Error GoTo 0
    ' Calcular saldo final
    SaldoClienteFinal = SaldoClienteAnterior + TotalClienteDebito - TotalClientePago
    ' Imprimimos linea de cliente
    InformacionImpresion += ClienteActual & Space(64 - ClienteActual.Length - FormatNumber(SaldoClienteAnterior, 2).Length) & FormatNumber(SaldoClienteAnterior, 2) & Space(14 - FormatNumber(TotalClienteDebito, 2).Length) & FormatNumber(TotalClienteDebito, 2) & Space(14 - FormatNumber(TotalClientePago, 2).Length) & FormatNumber(TotalClientePago, 2) & Space(14 - FormatNumber(SaldoClienteFinal, 2).Length) & FormatNumber(SaldoClienteFinal, 2) & vbCrLf & vbTab
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub LResumenDeudor_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(2).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcCliente.CheckedChanged
    'If CheckCliente.Checked Then
    'ListaCliente.Enabled = False
    'Else
    'ListaCliente.Enabled = True
    'End If
    ListaCliente.Enabled = ChcCliente.Checked
  End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32
        Static intCurrentChar As Int32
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

            Do While intCurrentChar < InformacionImpresion.Length

                Pagina += 1

                e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1), font8, _
                            New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
                            intCharsFitted, intLinesFilled)


                If (Pagina >= PrintDocumento.PrinterSettings.FromPage And Pagina <= PrintDocumento.PrinterSettings.ToPage) Or PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
                    'SueldoTec.DefInstance.Cursor =Cursors.WaitCursor
                    SubAbrirTblBD3("SELECT * FROM VEmpresa")
                    Dim FTbl3 As DataRow = TTbl3.Rows(0)
                    e.Graphics.DrawString("Listado resumen clientes deudores", font25, Brushes.Blue, 195, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & " Desde el : " & FormatDateTime(DiaDesdeFecha.Value, DateFormat.ShortDate) & "  Hasta el : " & FormatDateTime(DiaHastaFecha.Value, DateFormat.ShortDate) & Space(10) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString(Space(4) & "Cliente" & Space(40) & "Saldo Inicial       Débitos       Créditos       Saldo Final", font8, Brushes.Black, 35, 135)
                    ' Print the text to the page.
                    e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)

                    intCurrentChar += intCharsFitted

                    Exit Do

                End If
                intCurrentChar += intCharsFitted

            Loop

            ' HasMorePages tells the printing module whether another PrintPage event
            ' should be fired.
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
