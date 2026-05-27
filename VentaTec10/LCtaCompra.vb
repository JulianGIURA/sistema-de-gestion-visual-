Imports System.Drawing.Printing

Public Class LCtaCompra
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
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
  Friend WithEvents DisListado As System.Windows.Forms.GroupBox
  Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
  Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
  Friend WithEvents OpnOrdenCodigo As System.Windows.Forms.RadioButton
  Friend WithEvents OpnOrdenNombre As System.Windows.Forms.RadioButton
  Friend WithEvents EqtDisOrden As System.Windows.Forms.Label
  Friend WithEvents EqtProveedorCliente As System.Windows.Forms.Label
  Friend WithEvents ListaCuenta As System.Windows.Forms.ListBox
  Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
  Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
  Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents EqtCuenta As System.Windows.Forms.Label
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  Friend WithEvents ChcCuenta As System.Windows.Forms.CheckBox
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.DisListado = New System.Windows.Forms.GroupBox()
    Me.ChcCuenta = New System.Windows.Forms.CheckBox()
    Me.EqtCuenta = New System.Windows.Forms.Label()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.GroupBox1 = New System.Windows.Forms.GroupBox()
    Me.OpnOrdenCodigo = New System.Windows.Forms.RadioButton()
    Me.OpnOrdenNombre = New System.Windows.Forms.RadioButton()
    Me.EqtDisOrden = New System.Windows.Forms.Label()
    Me.EqtProveedorCliente = New System.Windows.Forms.Label()
    Me.ListaCuenta = New System.Windows.Forms.ListBox()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtDesdeFecha = New System.Windows.Forms.Label()
    Me.EqtHastaFecha = New System.Windows.Forms.Label()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisListado.SuspendLayout()
    Me.DisComentario.SuspendLayout()
    Me.GroupBox1.SuspendLayout()
    Me.SuspendLayout()
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(480, 96)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 165
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(472, 56)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 161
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
    Me.BtnImprimir.Location = New System.Drawing.Point(472, 72)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 160
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(504, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 163
    Me.Imagen1.TabStop = False
    '
    'DisListado
    '
    Me.DisListado.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisListado.Controls.Add(Me.ChcCuenta)
    Me.DisListado.Controls.Add(Me.EqtCuenta)
    Me.DisListado.Controls.Add(Me.DisComentario)
    Me.DisListado.Controls.Add(Me.GroupBox1)
    Me.DisListado.Controls.Add(Me.EqtProveedorCliente)
    Me.DisListado.Controls.Add(Me.ListaCuenta)
    Me.DisListado.Controls.Add(Me.DiaHastaFecha)
    Me.DisListado.Controls.Add(Me.EqtDesdeFecha)
    Me.DisListado.Controls.Add(Me.EqtHastaFecha)
    Me.DisListado.Controls.Add(Me.DiaDesdeFecha)
    Me.DisListado.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisListado.Location = New System.Drawing.Point(16, 16)
    Me.DisListado.Name = "DisListado"
    Me.DisListado.Size = New System.Drawing.Size(440, 280)
    Me.DisListado.TabIndex = 166
    Me.DisListado.TabStop = False
    Me.DisListado.Text = "Selección de datos del listado"
    '
    'ChcCuenta
    '
    Me.ChcCuenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcCuenta.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcCuenta.Location = New System.Drawing.Point(16, 248)
    Me.ChcCuenta.Name = "ChcCuenta"
    Me.ChcCuenta.Size = New System.Drawing.Size(264, 16)
    Me.ChcCuenta.TabIndex = 157
    Me.ChcCuenta.Text = "&Todas las cuentas de compras"
    '
    'EqtCuenta
    '
    Me.EqtCuenta.AutoSize = True
    Me.EqtCuenta.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtCuenta.Location = New System.Drawing.Point(24, 88)
    Me.EqtCuenta.Name = "EqtCuenta"
    Me.EqtCuenta.Size = New System.Drawing.Size(154, 13)
    Me.EqtCuenta.TabIndex = 156
    Me.EqtCuenta.Text = "Selección cuenta de compras :"
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(304, 184)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(120, 80)
    Me.DisComentario.TabIndex = 155
    Me.DisComentario.TabStop = False
    '
    'EqtComentario
    '
    Me.EqtComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(104, 56)
    Me.EqtComentario.TabIndex = 0
    Me.EqtComentario.Text = "Si no se realiza selección, se consideran todos los datos."
    '
    'GroupBox1
    '
    Me.GroupBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.GroupBox1.Controls.Add(Me.OpnOrdenCodigo)
    Me.GroupBox1.Controls.Add(Me.OpnOrdenNombre)
    Me.GroupBox1.Controls.Add(Me.EqtDisOrden)
    Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.GroupBox1.Location = New System.Drawing.Point(304, 96)
    Me.GroupBox1.Name = "GroupBox1"
    Me.GroupBox1.Size = New System.Drawing.Size(120, 72)
    Me.GroupBox1.TabIndex = 32
    Me.GroupBox1.TabStop = False
    '
    'OpnOrdenCodigo
    '
    Me.OpnOrdenCodigo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OpnOrdenCodigo.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnOrdenCodigo.Location = New System.Drawing.Point(8, 48)
    Me.OpnOrdenCodigo.Name = "OpnOrdenCodigo"
    Me.OpnOrdenCodigo.Size = New System.Drawing.Size(104, 16)
    Me.OpnOrdenCodigo.TabIndex = 5
    Me.OpnOrdenCodigo.Text = "&Código"
    '
    'OpnOrdenNombre
    '
    Me.OpnOrdenNombre.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OpnOrdenNombre.Checked = True
    Me.OpnOrdenNombre.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnOrdenNombre.Location = New System.Drawing.Point(8, 24)
    Me.OpnOrdenNombre.Name = "OpnOrdenNombre"
    Me.OpnOrdenNombre.Size = New System.Drawing.Size(104, 16)
    Me.OpnOrdenNombre.TabIndex = 4
    Me.OpnOrdenNombre.TabStop = True
    Me.OpnOrdenNombre.Text = "&Nombre"
    '
    'EqtDisOrden
    '
    Me.EqtDisOrden.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtDisOrden.AutoSize = True
    Me.EqtDisOrden.ForeColor = System.Drawing.SystemColors.ActiveCaption
    Me.EqtDisOrden.Location = New System.Drawing.Point(8, 0)
    Me.EqtDisOrden.Name = "EqtDisOrden"
    Me.EqtDisOrden.Size = New System.Drawing.Size(72, 13)
    Me.EqtDisOrden.TabIndex = 0
    Me.EqtDisOrden.Text = "Ordenado por"
    '
    'EqtProveedorCliente
    '
    Me.EqtProveedorCliente.AutoSize = True
    Me.EqtProveedorCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtProveedorCliente.Location = New System.Drawing.Point(24, 128)
    Me.EqtProveedorCliente.Name = "EqtProveedorCliente"
    Me.EqtProveedorCliente.Size = New System.Drawing.Size(0, 13)
    Me.EqtProveedorCliente.TabIndex = 31
    '
    'ListaCuenta
    '
    Me.ListaCuenta.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaCuenta.HorizontalScrollbar = True
    Me.ListaCuenta.Location = New System.Drawing.Point(16, 104)
    Me.ListaCuenta.Name = "ListaCuenta"
    Me.ListaCuenta.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaCuenta.Size = New System.Drawing.Size(272, 134)
    Me.ListaCuenta.Sorted = True
    Me.ListaCuenta.TabIndex = 30
    '
    'DiaHastaFecha
    '
    Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaHastaFecha.Location = New System.Drawing.Point(160, 56)
    Me.DiaHastaFecha.Name = "DiaHastaFecha"
    Me.DiaHastaFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaHastaFecha.TabIndex = 29
    '
    'EqtDesdeFecha
    '
    Me.EqtDesdeFecha.AutoSize = True
    Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 24)
    Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
    Me.EqtDesdeFecha.Size = New System.Drawing.Size(85, 13)
    Me.EqtDesdeFecha.TabIndex = 28
    Me.EqtDesdeFecha.Text = "Desde la fecha :"
    '
    'EqtHastaFecha
    '
    Me.EqtHastaFecha.AutoSize = True
    Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 56)
    Me.EqtHastaFecha.Name = "EqtHastaFecha"
    Me.EqtHastaFecha.Size = New System.Drawing.Size(82, 13)
    Me.EqtHastaFecha.TabIndex = 27
    Me.EqtHastaFecha.Text = "Hasta la fecha :"
    '
    'DiaDesdeFecha
    '
    Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaDesdeFecha.Location = New System.Drawing.Point(160, 24)
    Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
    Me.DiaDesdeFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaDesdeFecha.TabIndex = 26
    '
    'PrintDocumento
    '
    '
    'LCtaCompra
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(592, 310)
    Me.Controls.Add(Me.DisListado)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LCtaCompra"
    Me.Text = "Listado de cuentas de compras"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisListado.ResumeLayout(False)
    Me.DisListado.PerformLayout()
    Me.DisComentario.ResumeLayout(False)
    Me.GroupBox1.ResumeLayout(False)
    Me.GroupBox1.PerformLayout()
    Me.ResumeLayout(False)

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LCtaCompra_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "Files")
    SubIconImprimir(Imagen1)
    DiaDesdeFecha.Value = Today.Date.AddDays(-30)
  End Sub

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Ciclo As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Try
      Cursor = Cursors.WaitCursor
      InformacionImpresion = ""
      ' Saber que modo de selección está elegido
      If ChcCuenta.Checked Or ListaCuenta.SelectedItems.Count = 0 Then
        ' Saber con que órden
        If OpnOrdenNombre.Checked Then
          SubAbrirTblBD("SELECT * FROM VCuentaCompra ORDER BY NombreCuentaCompra")
        Else
          SubAbrirTblBD("SELECT * FROM VCuentaCompra ORDER BY CodigoCuentaCompra")
        End If
        For Ciclo = 0 To TTbl.Rows.Count - 1
          Dim FTbl As DataRow = TTbl.Rows(Ciclo)
          ' Abrir en registro cada una de las cuentas
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoCuentaCompra WHERE NombreCuentaCompra = '" & FTbl("NombreCuentaCompra").ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha")
          ' Imprimir encabezado cuenta
          InformacionImpresion += "Nombre Cuentas de compras : " & FTbl("NombreCuentaCompra").ToString & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          ' datos de impresión
          SubImprimirComprobanteCuenta(FTbl("NombreCuentaCompra").ToString)
          ' Imprimir pie de cuenta
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
        Next
      Else
        For Ciclo = 0 To ListaCuenta.SelectedItems.Count - 1
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoCuentaCompra WHERE NombreCuentaCompra = '" & ListaCuenta.SelectedItems.Item(Ciclo).ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha")
          ' Imprimir encabezado cuenta
          InformacionImpresion += "Nombre Cuentas de compras : " & ListaCuenta.SelectedItems.Item(Ciclo).ToString & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          ' datos de impresión
          SubImprimirComprobanteCuenta(ListaCuenta.SelectedItems.Item(Ciclo).ToString)
          ' Imprimir pie de cuenta
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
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

  Private Sub SubImprimirComprobanteCuenta(ByVal NombreCuenta As String)
    Dim CicloCuenta As Int32
    Dim TotalComprobante As Double
    Dim TotalCuenta As Double
    ' Inicializacion
    TotalCuenta = 0
    ' Imprimir cada uno de los comprobates con cuenta compra
    For CicloCuenta = 0 To TTblRgt.Rows.Count - 1
      Dim FTblRgt As DataRow = TTblRgt.Rows(CicloCuenta)
      Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
      Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
      ' ATENCION: FALTA INDICAR SI ES DEBITO O CREDITO: HECHO
      If FTblRgt("DeduccionCtaCompra").ToString = "Credito" Then
        TotalComprobante = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Valor").ToString))
      Else
        TotalComprobante = -Val(FnFormulaNumeroComaPorPunto(FTblRgt("Valor").ToString))
      End If
      InformacionImpresion += FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString & Space(2) & FTblRgt("ClienteProveedor").ToString & Space(62 - FTblRgt("ClienteProveedor").ToString.Length - FormatNumber(TotalComprobante, 2).Length) & FormatNumber(TotalComprobante, 2) & vbCrLf & vbTab
      ' Sumar o restar
      TotalCuenta += TotalComprobante
    Next
    ' Imprimir total cuenta
    InformacionImpresion += vbCrLf & vbTab
    InformacionImpresion += "Total cuenta compra " & NombreCuenta & " : " & FormatNumber(TotalCuenta, 2) & vbCrLf & vbTab
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub LCtaCompra_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(23).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub LCtaCompra_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VCuentaCompra")
      ' combinada cuentasde compras
      ListaCuenta.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        ListaCuenta.Items.Add(FTbl("NombreCuentaCompra").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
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
        intPrintAreaHeight = .PaperSize.Height - .Margins.Top - .Margins.Bottom
        intPrintAreaWidth = .PaperSize.Width - .Margins.Left - .Margins.Right

        marginLeft = .Margins.Left ' X coordinate
        marginTop = .Margins.Top ' Y coordinate
      End With

      If PrintDocumento.DefaultPageSettings.Landscape Then
        Dim intTemp As Int32
        intTemp = intPrintAreaHeight
        intPrintAreaHeight = intPrintAreaWidth
        intPrintAreaWidth = intTemp
      End If

      Dim intLineCount As Int32 = CInt(intPrintAreaHeight / Font.Height)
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
          e.Graphics.DrawString("Listado de cuentas de compras", font25, Brushes.Blue, 215, 60)
          e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
          e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
          e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
          e.Graphics.DrawString("Período desde el " & FormatDateTime(DiaDesdeFecha.Value, DateFormat.ShortDate) & " hasta el " & FormatDateTime(DiaHastaFecha.Value, DateFormat.ShortDate), font8, Brushes.Black, 35, 135)
          e.Graphics.DrawString(" Fecha       Comprobante                        Proveedor                            Importe", font8, Brushes.Black, 35, 150)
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
        End If
      Else
        If intCurrentChar < InformacionImpresion.Length And Pagina < PrintDocumento.PrinterSettings.ToPage Then
          e.HasMorePages = True
        Else
          e.HasMorePages = False
          ' You must explicitly reset intCurrentChar as it is static.
          intCurrentChar = 0
          Pagina = 0
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub LCtaCompra_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcCuenta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcCuenta.CheckedChanged
    If ChcCuenta.Checked Then
      OpnOrdenCodigo.Enabled = True
      ListaCuenta.Enabled = False
      ListaCuenta.SelectedIndex = -1
    Else
      OpnOrdenCodigo.Checked = False
      ListaCuenta.Enabled = True
    End If
  End Sub

  Private Sub ListaCuenta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListaCuenta.SelectedIndexChanged
    If ListaCuenta.SelectedItems.Count = 0 Then
      OpnOrdenCodigo.Enabled = True
    Else
      OpnOrdenCodigo.Enabled = False
      OpnOrdenCodigo.Checked = False
    End If
  End Sub

End Class
