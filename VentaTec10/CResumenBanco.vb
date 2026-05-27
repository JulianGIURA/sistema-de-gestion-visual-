Imports System.Drawing.Printing

Public Class CResumenBanco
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
    Friend WithEvents CmbBanco As System.Windows.Forms.ComboBox
    Friend WithEvents EqtSeleccionBanco As System.Windows.Forms.Label
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents TblResumen As System.Windows.Forms.ListView
    Public WithEvents BtnImprimir As System.Windows.Forms.Button
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Friend WithEvents EqtSaldo As System.Windows.Forms.Label
    Friend WithEvents TexSaldo As System.Windows.Forms.TextBox
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents BtnResumen As System.Windows.Forms.Button
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbBanco = New System.Windows.Forms.ComboBox
        Me.EqtSeleccionBanco = New System.Windows.Forms.Label
        Me.TblResumen = New System.Windows.Forms.ListView
        Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker
        Me.EqtDesdeFecha = New System.Windows.Forms.Label
        Me.EqtHastaFecha = New System.Windows.Forms.Label
        Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker
        Me.BtnImprimir = New System.Windows.Forms.Button
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.BtnCImpresion = New System.Windows.Forms.Button
        Me.EqtSaldo = New System.Windows.Forms.Label
        Me.TexSaldo = New System.Windows.Forms.TextBox
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument
        Me.BtnResumen = New System.Windows.Forms.Button
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox
        Me.SuspendLayout()
        '
        'CmbBanco
        '
        Me.CmbBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbBanco.Location = New System.Drawing.Point(144, 16)
        Me.CmbBanco.Name = "CmbBanco"
        Me.CmbBanco.Size = New System.Drawing.Size(240, 21)
        Me.CmbBanco.Sorted = True
        Me.CmbBanco.TabIndex = 0
        '
        'EqtSeleccionBanco
        '
        Me.EqtSeleccionBanco.AutoSize = True
        Me.EqtSeleccionBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtSeleccionBanco.Location = New System.Drawing.Point(16, 16)
        Me.EqtSeleccionBanco.Name = "EqtSeleccionBanco"
        Me.EqtSeleccionBanco.Size = New System.Drawing.Size(127, 16)
        Me.EqtSeleccionBanco.TabIndex = 125
        Me.EqtSeleccionBanco.Text = "Selección banco o caja :"
        '
        'TblResumen
        '
        Me.TblResumen.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblResumen.Location = New System.Drawing.Point(16, 176)
        Me.TblResumen.Name = "TblResumen"
        Me.TblResumen.Size = New System.Drawing.Size(576, 256)
        Me.TblResumen.TabIndex = 3
        Me.TblResumen.View = System.Windows.Forms.View.Details
        '
        'DiaHastaFecha
        '
        Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DiaHastaFecha.Location = New System.Drawing.Point(144, 112)
        Me.DiaHastaFecha.Name = "DiaHastaFecha"
        Me.DiaHastaFecha.Size = New System.Drawing.Size(240, 20)
        Me.DiaHastaFecha.TabIndex = 2
        '
        'EqtDesdeFecha
        '
        Me.EqtDesdeFecha.AutoSize = True
        Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 80)
        Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
        Me.EqtDesdeFecha.Size = New System.Drawing.Size(86, 16)
        Me.EqtDesdeFecha.TabIndex = 132
        Me.EqtDesdeFecha.Text = "Desde la fecha :"
        '
        'EqtHastaFecha
        '
        Me.EqtHastaFecha.AutoSize = True
        Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 112)
        Me.EqtHastaFecha.Name = "EqtHastaFecha"
        Me.EqtHastaFecha.Size = New System.Drawing.Size(83, 16)
        Me.EqtHastaFecha.TabIndex = 131
        Me.EqtHastaFecha.Text = "Hasta la fecha :"
        '
        'DiaDesdeFecha
        '
        Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DiaDesdeFecha.Location = New System.Drawing.Point(144, 80)
        Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
        Me.DiaDesdeFecha.Size = New System.Drawing.Size(240, 20)
        Me.DiaDesdeFecha.TabIndex = 1
        '
        'BtnImprimir
        '
        Me.BtnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnImprimir.BackColor = System.Drawing.SystemColors.Control
        Me.BtnImprimir.Cursor = Cursors.Default
        Me.BtnImprimir.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnImprimir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnImprimir.Location = New System.Drawing.Point(392, 112)
        Me.BtnImprimir.Name = "BtnImprimir"
        Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
        Me.BtnImprimir.TabIndex = 133
        Me.BtnImprimir.Text = "&Imprimir"
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(424, 56)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 134
        Me.Imagen3.TabStop = False
        '
        'BtnCImpresion
        '
        Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCImpresion.Location = New System.Drawing.Point(392, 96)
        Me.BtnCImpresion.Name = "BtnCImpresion"
        Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
        Me.BtnCImpresion.TabIndex = 135
        Me.BtnCImpresion.Text = "Config. Imp."
        '
        'EqtSaldo
        '
        Me.EqtSaldo.AutoSize = True
        Me.EqtSaldo.Location = New System.Drawing.Point(16, 48)
        Me.EqtSaldo.Name = "EqtSaldo"
        Me.EqtSaldo.Size = New System.Drawing.Size(73, 16)
        Me.EqtSaldo.TabIndex = 138
        Me.EqtSaldo.Text = "Ultimo saldo :"
        '
        'TexSaldo
        '
        Me.TexSaldo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexSaldo.BackColor = System.Drawing.SystemColors.Control
        Me.TexSaldo.Location = New System.Drawing.Point(144, 48)
        Me.TexSaldo.Name = "TexSaldo"
        Me.TexSaldo.ReadOnly = True
        Me.TexSaldo.Size = New System.Drawing.Size(128, 20)
        Me.TexSaldo.TabIndex = 137
        Me.TexSaldo.Text = ""
        '
        'PrintDocumento
        '
        '
        'BtnResumen
        '
        Me.BtnResumen.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnResumen.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnResumen.Location = New System.Drawing.Point(392, 16)
        Me.BtnResumen.Name = "BtnResumen"
        Me.BtnResumen.Size = New System.Drawing.Size(200, 24)
        Me.BtnResumen.TabIndex = 215
        Me.BtnResumen.Text = "&Calcular resumen"
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(400, 136)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(80, 16)
        Me.CheckPrevisualizar.TabIndex = 216
        Me.CheckPrevisualizar.Text = "&Previsualizar"
        '
        'CResumenBanco
        '
        Me.AcceptButton = Me.BtnResumen
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(608, 446)
        Me.Controls.Add(Me.CheckPrevisualizar)
        Me.Controls.Add(Me.BtnResumen)
        Me.Controls.Add(Me.EqtSaldo)
        Me.Controls.Add(Me.TexSaldo)
        Me.Controls.Add(Me.BtnCImpresion)
        Me.Controls.Add(Me.BtnImprimir)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.DiaHastaFecha)
        Me.Controls.Add(Me.EqtDesdeFecha)
        Me.Controls.Add(Me.EqtHastaFecha)
        Me.Controls.Add(Me.DiaDesdeFecha)
        Me.Controls.Add(Me.TblResumen)
        Me.Controls.Add(Me.CmbBanco)
        Me.Controls.Add(Me.EqtSeleccionBanco)
        Me.Name = "CResumenBanco"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim Listado As Boolean
    Dim InformacionImpresion As String

    Private Sub CResumenBanco_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "HOUSE")
        SubIconImprimir(Imagen3)
        ' Configurar tabla
        SubConfigurarTblResumen()
        If VentanaComoListado Then
            Me.Text = "Listado resumen de bancos y cajas"
            Listado = True
        Else
            Me.Text = "Consulta resumen de bancos y cajas"
            Listado = False
        End If
        DiaDesdeFecha.Value = Today.Date.AddDays(-7)
    End Sub

    Private Sub SubConfigurarTblResumen()
        With TblResumen
            .FullRowSelect = True
            With .Columns
                .Add("Fecha", 100, HorizontalAlignment.Left)
                .Add("Concepto", 160, HorizontalAlignment.Left)
                .Add("Débito", 80, HorizontalAlignment.Right)
                .Add("Crédito", 80, HorizontalAlignment.Right)
                .Add("Saldo", 100, HorizontalAlignment.Right)
            End With
        End With
    End Sub

    Private Sub CResumenBanco_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VBanco ORDER BY NombreBanco")
            CmbBanco.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbBanco.Items.Add(FTbl("NombreBanco").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CResumenBanco_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CResumenBanco_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        If Listado Then
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(14).Enabled = True
        Else
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(10).Enabled = True
        End If
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CmbBanco_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbBanco.SelectedIndexChanged
        Try
            SubAbrirTblBDRgt("SELECT * FROM VCtaCteBanco WHERE NombreBanco = '" & CmbBanco.Text & "' ORDER BY Fecha DESC, Hora DESC")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            TexSaldo.Text = FormatNumber(FTblRgt("SaldoPosterior").ToString, 2)
            TblResumen.Items.Clear()
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            TexSaldo.Text = ""
        End Try
    End Sub

    Private Sub SubResumenBanco()
        Dim Fila As Int32
        Dim Ciclo As Int32
        Dim FechaDesde As Date
        Dim FechaHasta As Date
        Try
            ' inicializacion
            TblResumen.Items.Clear()
            TexSaldo.Text = ""
            FechaDesde = DiaDesdeFecha.Value
            FechaHasta = DiaHastaFecha.Value
            Cursor = Cursors.WaitCursor
            SubAbrirTblBDRgt("SELECT * FROM VCtaCteBanco WHERE NombreBanco = '" & CmbBanco.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha DESC, Hora DESC")
            If TTblRgt.Rows.Count = 0 Then
                MessageBox.Show(CmtNoRegistro, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim FTblRgtB As DataRow = TTblRgt.Rows(0)
                TexSaldo.Text = FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2)
                With TblResumen
                    For Ciclo = 0 To TTblRgt.Rows.Count - 1
                        Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                        Fila = .Items.Count - 1
                        .Items.Add(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate), Fila)
                        Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
                        Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
                        .Items(Fila + 1).SubItems.Add(FTblRgt("Referencia").ToString & Space(1) & FTblRgt("Letra").ToString & Space(1) & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
                        If FTblRgt("Debito").ToString = "" Then
                            .Items(Fila + 1).SubItems.Add("")
                        Else
                            .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("Debito").ToString, 2))
                        End If
                        If FTblRgt("Credito").ToString = "" Then
                            .Items(Fila + 1).SubItems.Add("")
                        Else
                            .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("Credito").ToString, 2))
                        End If
                        .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("SaldoPosterior").ToString, 2))
                    Next
                End With
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
        Dim Ciclo As Int32
        Dim FechaDesde As Date
        Dim FechaHasta As Date
        Try
            ' inicialización
            InformacionImpresion = ""
            Cursor = Cursors.WaitCursor
            If CmbBanco.Text = "" Or DiaDesdeFecha.Value = Nothing Or DiaHastaFecha.Value = Nothing Then
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' SQL del banco seleccionado y sus respectivas fechas
                FechaDesde = DiaDesdeFecha.Value
                FechaHasta = DiaHastaFecha.Value
                SubAbrirTblBDRgt("SELECT * FROM VCtaCteBanco WHERE NombreBanco = '" & CmbBanco.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, Hora")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                ' Indicar banco
                InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                InformacionImpresion += "Banco seleccionado : " & FTblRgt("NombreBanco").ToString & vbCrLf & vbTab
                For Ciclo = 0 To TTblRgt.Rows.Count - 1
                    Dim FTblRgtB As DataRow = TTblRgt.Rows(Ciclo)
                    Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
                    Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
                    ' impresión
                    If FTblRgtB("Debito").ToString = "" Then
                        InformacionImpresion += FTblRgtB("Referencia").ToString & Space(1) & FTblRgtB("Letra").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(2) & FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(40 - FormatNumber(FTblRgtB("Credito").ToString, 2).Length) & FormatNumber(FTblRgtB("Credito").ToString, 2) & Space(20 - FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2).Length) & FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2) & vbCrLf & vbTab
                    Else
                        InformacionImpresion += FTblRgtB("Referencia").ToString & Space(1) & FTblRgtB("Letra").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(2) & FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(20 - FormatNumber(FTblRgtB("Debito").ToString, 2).Length) & FormatNumber(FTblRgtB("Debito").ToString, 2) & Space(40 - FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2).Length) & FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2) & vbCrLf & vbTab
                    End If
                Next
                If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
                If CheckPrevisualizar.Checked Then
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
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
        End Try
    End Sub

    Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
    End Sub

    Private Sub TblResumen_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblResumen.ColumnClick
        MessageBox.Show(CmtNoOrden, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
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

                    ' Imprimir encabezado
                    'SueldoTec.DefInstance.Cursor =Cursors.WaitCursor
                    SubAbrirTblBD3("SELECT * FROM VEmpresa")
                    Dim FTbl3 As DataRow = TTbl3.Rows(0)
                    e.Graphics.DrawString("Listado resumen de banco", font25, Brushes.Blue, 155, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString("Referencia Número y Fecha" & Space(20) & "Débito             Crédito               Saldo", font8, Brushes.Black, 35, 135)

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

    Private Sub BtnResumen_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnResumen.Click
        ' Calcular resumen
        If DiaDesdeFecha.Value <> Nothing And DiaHastaFecha.Value <> Nothing And CmbBanco.Text <> "" Then
            SubResumenBanco()
        Else
            MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub DiaDesdeFecha_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DiaDesdeFecha.ValueChanged
        TblResumen.Items.Clear()
    End Sub

    Private Sub DiaHastaFecha_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DiaHastaFecha.ValueChanged
        TblResumen.Items.Clear()
    End Sub

End Class
