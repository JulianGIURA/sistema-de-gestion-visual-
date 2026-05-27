Imports System.Drawing.Printing

Public Class LCheque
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
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents CmbProveedor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents CmbCliente As System.Windows.Forms.ComboBox
    Friend WithEvents EqtCliente As System.Windows.Forms.Label
    Friend WithEvents DisFecha As System.Windows.Forms.GroupBox
    Friend WithEvents OpnPago As System.Windows.Forms.RadioButton
    Friend WithEvents OpnEmision As System.Windows.Forms.RadioButton
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents ChcCartera As System.Windows.Forms.CheckBox
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.CmbProveedor = New System.Windows.Forms.ComboBox()
    Me.EqtProveedor = New System.Windows.Forms.Label()
    Me.CmbCliente = New System.Windows.Forms.ComboBox()
    Me.EqtCliente = New System.Windows.Forms.Label()
    Me.DisFecha = New System.Windows.Forms.GroupBox()
    Me.OpnPago = New System.Windows.Forms.RadioButton()
    Me.OpnEmision = New System.Windows.Forms.RadioButton()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtDesdeFecha = New System.Windows.Forms.Label()
    Me.EqtHastaFecha = New System.Windows.Forms.Label()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.ChcCartera = New System.Windows.Forms.CheckBox()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisFecha.SuspendLayout()
    Me.SuspendLayout()
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(400, 48)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 47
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
    Me.BtnImprimir.Location = New System.Drawing.Point(400, 64)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 46
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(432, 8)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 49
    Me.Imagen1.TabStop = False
    '
    'CmbProveedor
    '
    Me.CmbProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbProveedor.Location = New System.Drawing.Point(152, 160)
    Me.CmbProveedor.Name = "CmbProveedor"
    Me.CmbProveedor.Size = New System.Drawing.Size(232, 21)
    Me.CmbProveedor.TabIndex = 58
    '
    'EqtProveedor
    '
    Me.EqtProveedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtProveedor.AutoSize = True
    Me.EqtProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtProveedor.Location = New System.Drawing.Point(16, 160)
    Me.EqtProveedor.Name = "EqtProveedor"
    Me.EqtProveedor.Size = New System.Drawing.Size(129, 13)
    Me.EqtProveedor.TabIndex = 57
    Me.EqtProveedor.Text = "Entregados al proveedor :"
    '
    'CmbCliente
    '
    Me.CmbCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbCliente.Location = New System.Drawing.Point(152, 192)
    Me.CmbCliente.Name = "CmbCliente"
    Me.CmbCliente.Size = New System.Drawing.Size(232, 21)
    Me.CmbCliente.TabIndex = 60
    '
    'EqtCliente
    '
    Me.EqtCliente.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtCliente.AutoSize = True
    Me.EqtCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtCliente.Location = New System.Drawing.Point(16, 192)
    Me.EqtCliente.Name = "EqtCliente"
    Me.EqtCliente.Size = New System.Drawing.Size(130, 13)
    Me.EqtCliente.TabIndex = 59
    Me.EqtCliente.Text = "Entregados por el cliente :"
    '
    'DisFecha
    '
    Me.DisFecha.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisFecha.Controls.Add(Me.OpnPago)
    Me.DisFecha.Controls.Add(Me.OpnEmision)
    Me.DisFecha.Controls.Add(Me.DiaHastaFecha)
    Me.DisFecha.Controls.Add(Me.EqtDesdeFecha)
    Me.DisFecha.Controls.Add(Me.EqtHastaFecha)
    Me.DisFecha.Controls.Add(Me.DiaDesdeFecha)
    Me.DisFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisFecha.Location = New System.Drawing.Point(16, 16)
    Me.DisFecha.Name = "DisFecha"
    Me.DisFecha.Size = New System.Drawing.Size(368, 128)
    Me.DisFecha.TabIndex = 62
    Me.DisFecha.TabStop = False
    Me.DisFecha.Text = "Rango de fechas"
    '
    'OpnPago
    '
    Me.OpnPago.Checked = True
    Me.OpnPago.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnPago.Location = New System.Drawing.Point(168, 32)
    Me.OpnPago.Name = "OpnPago"
    Me.OpnPago.Size = New System.Drawing.Size(136, 16)
    Me.OpnPago.TabIndex = 62
    Me.OpnPago.TabStop = True
    Me.OpnPago.Text = "Según fecha &pago"
    '
    'OpnEmision
    '
    Me.OpnEmision.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnEmision.Location = New System.Drawing.Point(16, 32)
    Me.OpnEmision.Name = "OpnEmision"
    Me.OpnEmision.Size = New System.Drawing.Size(136, 16)
    Me.OpnEmision.TabIndex = 61
    Me.OpnEmision.Text = "Según fecha &emisión"
    '
    'DiaHastaFecha
    '
    Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaHastaFecha.Location = New System.Drawing.Point(136, 96)
    Me.DiaHastaFecha.Name = "DiaHastaFecha"
    Me.DiaHastaFecha.Size = New System.Drawing.Size(216, 20)
    Me.DiaHastaFecha.TabIndex = 60
    '
    'EqtDesdeFecha
    '
    Me.EqtDesdeFecha.AutoSize = True
    Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 64)
    Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
    Me.EqtDesdeFecha.Size = New System.Drawing.Size(85, 13)
    Me.EqtDesdeFecha.TabIndex = 59
    Me.EqtDesdeFecha.Text = "Desde la fecha :"
    '
    'EqtHastaFecha
    '
    Me.EqtHastaFecha.AutoSize = True
    Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 96)
    Me.EqtHastaFecha.Name = "EqtHastaFecha"
    Me.EqtHastaFecha.Size = New System.Drawing.Size(82, 13)
    Me.EqtHastaFecha.TabIndex = 58
    Me.EqtHastaFecha.Text = "Hasta la fecha :"
    '
    'DiaDesdeFecha
    '
    Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaDesdeFecha.Location = New System.Drawing.Point(136, 64)
    Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
    Me.DiaDesdeFecha.Size = New System.Drawing.Size(216, 20)
    Me.DiaDesdeFecha.TabIndex = 57
    '
    'ChcCartera
    '
    Me.ChcCartera.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcCartera.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcCartera.Location = New System.Drawing.Point(152, 224)
    Me.ChcCartera.Name = "ChcCartera"
    Me.ChcCartera.Size = New System.Drawing.Size(176, 16)
    Me.ChcCartera.TabIndex = 63
    Me.ChcCartera.Text = "&En cartera"
    '
    'PrintDocumento
    '
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(408, 88)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 160
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'LCheque
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(512, 254)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.ChcCartera)
    Me.Controls.Add(Me.DisFecha)
    Me.Controls.Add(Me.CmbCliente)
    Me.Controls.Add(Me.EqtCliente)
    Me.Controls.Add(Me.EqtProveedor)
    Me.Controls.Add(Me.CmbProveedor)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.MaximizeBox = False
    Me.Name = "LCheque"
    Me.Text = "Listado cheques"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisFecha.ResumeLayout(False)
    Me.DisFecha.PerformLayout()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LCheque_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "Files")
    SubIconImprimir(Imagen1)
    DiaDesdeFecha.Value = Today.Date.AddDays(-7)
  End Sub

  Private Sub LCheque_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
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
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim SeleccionFecha As String
    Dim MovimientoCon As String
    Dim ClienteProveedor As String
    Try
      If CmbCliente.Text = "" And CmbProveedor.Text = "" And Not ChcCartera.Checked Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        InformacionImpresion = ""
        Cursor = Cursors.WaitCursor
        ' Saber si es por fecha de pago o emisión
        If OpnPago.Checked Then
          SeleccionFecha = " FechaPago "
        Else
          SeleccionFecha = " FechaEmision "
        End If
        ' Saber si es cliente,provedor o cartera
        If CmbCliente.Text <> "" Or CmbProveedor.Text <> "" Then
          ' Es con cliente o proveedor
          ' Saber cual
          If CmbCliente.Text <> "" Then
            MovimientoCon = " = 'Cliente' "
            ClienteProveedor = CmbCliente.Text
          Else
            MovimientoCon = " = 'Proveedor' "
            ClienteProveedor = CmbProveedor.Text
          End If
          ' Regirse por tabla tipo de valores economicos en comprobante de dinero
          ' base valores
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero WHERE MovimientoConCartera" & MovimientoCon & "AND ClienteProveedorBancoES = '" & ClienteProveedor & "' AND" & SeleccionFecha & ">= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND" & SeleccionFecha & "<= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY FechaPago DESC")
          ' Imprimir cada cheque
          For Ciclo = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
            InformacionImpresion += FormatDateTime(CDate(FTblRgt("FechaPago").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Banco").ToString & Space(52 - FTblRgt("Banco").ToString.Length - FormatNumber(FTblRgt("Importe").ToString, 2).Length) & FormatNumber(FTblRgt("Importe").ToString, 2) & vbCrLf & vbTab
            InformacionImpresion += FTblRgt("NombreTipoValor").ToString & Space(52 - FTblRgt("NombreTipoValor").ToString.Length) & FTblRgt("Numero").ToString & vbCrLf & vbTab
            InformacionImpresion += vbCrLf & vbTab
          Next
        Else
          ' Es en cartera
          ' Regirse por tabla de cheques en cartera
          ' base valores en cartera
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VTipoValorCarteraVigente WHERE" & SeleccionFecha & ">= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND" & SeleccionFecha & "<= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY FechaPago DESC")
          ' Imprimir cada cheque
          For Ciclo = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
            InformacionImpresion += FormatDateTime(CDate(FTblRgt("FechaPago").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Banco").ToString & Space(52 - FTblRgt("Banco").ToString.Length - FormatNumber(FTblRgt("Importe").ToString, 2).Length) & FormatNumber(FTblRgt("Importe").ToString, 2) & vbCrLf & vbTab
            InformacionImpresion += FTblRgt("NombreTipoValor").ToString & Space(52 - FTblRgt("NombreTipoValor").ToString.Length) & FTblRgt("Numero").ToString & vbCrLf & vbTab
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
          'If CBool(Err.Number) Then
          'MessageBox.Show(CmtErrorPreImpresion & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
          'End If
        Else
          ' Impresión directa
          Dim pd As New PrintDialog
          With pd
            .Document = PrintDocumento
            .AllowSomePages = True
            If .ShowDialog = DialogResult.OK Then PrintDocumento.Print()
            'If CBool(Err.Number) Then
            'MessageBox.Show(CmtErrorPreImpresion & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            'End If
          End With
        End If
        If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    End Try
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub ChcCartera_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcCartera.CheckedChanged
    If ChcCartera.Checked Then
      CmbCliente.Enabled = False
      CmbProveedor.Enabled = False
      CmbCliente.SelectedIndex = -1
      CmbProveedor.SelectedIndex = -1
    Else
      CmbCliente.Enabled = True
      CmbProveedor.Enabled = True
    End If
  End Sub

    Private Sub LCheque_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VCliente")
            SubAbrirTblBD2("SELECT * FROM VProveedor")
            ' combinada cliente
            CmbCliente.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbCliente.Items.Add(FTbl("NombreCliente").ToString)
            Next
            ' combinada proveedor
            CmbProveedor.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbCliente_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbCliente.KeyUp
        Dim Ciclo As Int32
        Try
            If CmbCliente.Text <> "" Then
                ' clientes selección
                SubAbrirTblBD2("SELECT * FROM VCliente WHERE NombreCliente LIKE '%" & CmbCliente.Text & "%'")
            Else
                ' Todos los clientes
                SubAbrirTblBD2("SELECT * FROM VCliente")
            End If
            ' combinada
            CmbCliente.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbCliente.Items.Add(FTbl2("NombreCliente").ToString)
            Next
            CmbCliente.SelectionStart = CmbCliente.Text.Length
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbProveedor_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProveedor.KeyUp
        Dim Ciclo As Int32
        Try
            ' proveedores
            If CmbProveedor.Text <> "" Then
                ' Selección
                SubAbrirTblBD2("SELECT * FROM VProveedor WHERE NombreProveedor LIKE '%" & CmbProveedor.Text & "%'")
            Else
                ' Todos
                SubAbrirTblBD2("SELECT * FROM VProveedor")
            End If
            ' combinada
            CmbProveedor.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
            Next
            CmbProveedor.SelectionStart = CmbProveedor.Text.Length
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32
        Static intCurrentChar As Int32
        ' Initialize the font to be used for printing.
        Dim font8 As New Font("Courier New", 8)
        Dim font25 As New Font("Times New Roman", 25, FontStyle.Bold)
        Dim intPrintAreaHeight, intPrintAreaWidth, marginLeft, marginTop As Int32

        Try
            With PrintDocumento.DefaultPageSettings
                .Margins.Left = 35
                .Margins.Right = 5
                .Margins.Top = 210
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
                    e.Graphics.DrawString("Listado de cheques", font25, Brushes.Blue, 245, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(52 - FTbl3("NombreEmpresa").ToString.Length) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString("Desde : " & FormatDateTime(DiaDesdeFecha.Value, DateFormat.ShortDate) & "  Hasta : " & FormatDateTime(DiaHastaFecha.Value, DateFormat.ShortDate), font8, Brushes.Black, 35, 135)
                    If CmbCliente.Text <> "" Then
                        e.Graphics.DrawString("Cliente : " & CmbCliente.Text, font8, Brushes.Black, 35, 145)
                    ElseIf CmbProveedor.Text <> "" Then
                        e.Graphics.DrawString("Proveedor : " & CmbProveedor.Text, font8, Brushes.Black, 35, 145)
                    Else
                        e.Graphics.DrawString("Valores en cartera", font8, Brushes.Black, 35, 145)
                    End If
                    e.Graphics.DrawString("Fecha y banco" & Space(43) & "Importe", font8, Brushes.Black, 35, 157)
                    e.Graphics.DrawString("Tipo de valor económico" & Space(30) & "Número", font8, Brushes.Black, 35, 167)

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

    Private Sub LCheque_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(13).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
