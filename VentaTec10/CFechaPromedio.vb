Imports System.Drawing.Printing

Public Class CFechaPromedio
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
    Friend WithEvents BtnAceptar As System.Windows.Forms.Button
    Friend WithEvents DisPromedio As System.Windows.Forms.GroupBox
    Friend WithEvents EqtFecha As System.Windows.Forms.Label
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Public WithEvents BtnImprimir As System.Windows.Forms.Button
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnAceptar = New System.Windows.Forms.Button
        Me.DisPromedio = New System.Windows.Forms.GroupBox
        Me.EqtFecha = New System.Windows.Forms.Label
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox
        Me.BtnCImpresion = New System.Windows.Forms.Button
        Me.BtnImprimir = New System.Windows.Forms.Button
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument
        Me.DisPromedio.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnAceptar.Location = New System.Drawing.Point(144, 152)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(88, 32)
        Me.BtnAceptar.TabIndex = 1
        Me.BtnAceptar.Text = "&Aceptar"
        '
        'DisPromedio
        '
        Me.DisPromedio.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisPromedio.Controls.Add(Me.EqtFecha)
        Me.DisPromedio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisPromedio.Location = New System.Drawing.Point(16, 8)
        Me.DisPromedio.Name = "DisPromedio"
        Me.DisPromedio.Size = New System.Drawing.Size(256, 112)
        Me.DisPromedio.TabIndex = 2
        Me.DisPromedio.TabStop = False
        Me.DisPromedio.Text = "Fecha promedio de valores"
        '
        'EqtFecha
        '
        Me.EqtFecha.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtFecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtFecha.Location = New System.Drawing.Point(24, 40)
        Me.EqtFecha.Name = "EqtFecha"
        Me.EqtFecha.Size = New System.Drawing.Size(208, 32)
        Me.EqtFecha.TabIndex = 0
        Me.EqtFecha.Text = "No calculado"
        Me.EqtFecha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(56, 184)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(80, 16)
        Me.CheckPrevisualizar.TabIndex = 163
        Me.CheckPrevisualizar.Text = "&Previsualizar"
        '
        'BtnCImpresion
        '
        Me.BtnCImpresion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCImpresion.Location = New System.Drawing.Point(48, 136)
        Me.BtnCImpresion.Name = "BtnCImpresion"
        Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
        Me.BtnCImpresion.TabIndex = 162
        Me.BtnCImpresion.Text = "Config. Imp."
        '
        'BtnImprimir
        '
        Me.BtnImprimir.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnImprimir.BackColor = System.Drawing.SystemColors.Control
        Me.BtnImprimir.Cursor = Cursors.Default
        Me.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnImprimir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnImprimir.Location = New System.Drawing.Point(48, 152)
        Me.BtnImprimir.Name = "BtnImprimir"
        Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnImprimir.Size = New System.Drawing.Size(97, 32)
        Me.BtnImprimir.TabIndex = 161
        Me.BtnImprimir.Text = "&Imprimir"
        '
        'PrintDocumento
        '
        '
        'CFechaPromedio
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(288, 206)
        Me.ControlBox = False
        Me.Controls.Add(Me.CheckPrevisualizar)
        Me.Controls.Add(Me.BtnCImpresion)
        Me.Controls.Add(Me.BtnImprimir)
        Me.Controls.Add(Me.DisPromedio)
        Me.Controls.Add(Me.BtnAceptar)
        Me.Name = "CFechaPromedio"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cálculo de fecha promedio"
        Me.DisPromedio.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim InformacionImpresion As String

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Close()
    End Sub

    Private Sub CFechaPromedio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Ciclo As Int32
        Dim PlazoDias As Long
        Dim DuplaValor As Double
        Dim TotalDuplaValor As Double
        Dim TotalCDCuenta As Double
        Dim CantidadDias As Double
        Dim Fecha As DateTime = Now
        Dim FechaPromedio As String
        Try
            Cursor = Cursors.WaitCursor
            SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
            ' Inicializar
            TotalDuplaValor = 0
            TotalCDCuenta = 0
            ' Calcular los dias de plazo y multiplicar con importe de tipo de valor
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                ' Saber si está configurado tener en cuenta valor en cálculo promedio
                If CBool(FTblRgt("CuentaCalculoPromedio").ToString) Then
                    ' Calcular plazo de dias de pago del tipo de valor
                    PlazoDias = DateDiff(DateInterval.Day, CDate(Fecha.ToString("d")), CDate(FTblRgt("FechaPago").ToString))
                    If PlazoDias < 0 Then PlazoDias = 0
                    DuplaValor = PlazoDias * Val(FnFormulaNumeroComaPorPunto(FTblRgt("Importe").ToString))
                    ' Acumular totales
                    TotalDuplaValor += DuplaValor
                    TotalCDCuenta += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Importe").ToString))
                End If
            Next
            ' Calcular cantidad dias
            CantidadDias = TotalDuplaValor / TotalCDCuenta
            ' Determinar fecha
            FechaPromedio = DateAdd(DateInterval.Day, CantidadDias, Fecha).ToShortDateString
            FechaPromedio = FechaPromedio & " : " & Int(CantidadDias) & " días."
            ' valor a etiqueta
            EqtFecha.Text = FechaPromedio.ToString
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
        Dim Ciclo As Int32
        Dim PlazoDias As Long
        Dim DuplaValor As Double
        Dim TotalDuplaValor As Double
        Dim CantidadDias As Double
        Dim Fecha As DateTime = Now
        Dim FechaPromedio As String
        Dim Dia_s As String
        Try
            Cursor = Cursors.WaitCursor
            InformacionImpresion = ""
            SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
            InformacionImpresion += "Comprobante de dinero : " & FTblRgt2("NombreComprobanteDinero").ToString & Space(2) & FTblRgt2("MovimientoConCartera").ToString & " : " & FTblRgt2("ClienteProveedorBancoES").ToString & "  Fecha del comprobante : " & FormatDateTime(CDate(FTblRgt2("Fecha").ToString), DateFormat.ShortDate) & vbCrLf & vbTab
            InformacionImpresion += vbCrLf & vbTab
            ' Calcular los dias de plazo y multiplicar con importe de tipo de valor
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                ' Calcular plazo de dias de pago del tipo de valor
                PlazoDias = DateDiff(DateInterval.Day, CDate(Fecha.ToString("d")), CDate(FTblRgt("FechaPago").ToString))
                If PlazoDias < 0 Then PlazoDias = 0
                DuplaValor = PlazoDias * Val(FnFormulaNumeroComaPorPunto(FTblRgt("Importe").ToString))
                InformacionImpresion += FormatDateTime(CDate(FTblRgt("FechaPago").ToString), DateFormat.ShortDate) & Space(10 - Len(FTblRgt("Numero").ToString)) & FTblRgt("Numero").ToString & Space(2) & FTblRgt("NombreTipoValor").ToString & Space(15 - FormatNumber(FTblRgt("Importe").ToString, 2).Length) & FormatNumber(FTblRgt("Importe").ToString, 2) & Space(7 - Str(PlazoDias).Length) & PlazoDias & vbCrLf & vbTab
                ' Acumular totales
                TotalDuplaValor += DuplaValor
            Next
            ' Calcular cantidad dias
            CantidadDias = TotalDuplaValor / Val(FnFormulaNumeroComaPorPunto(FTblRgt2("ImporteTotal").ToString))
            ' Determinar fecha
            FechaPromedio = DateAdd(DateInterval.Day, CantidadDias, Fecha).ToShortDateString
            If Int(CantidadDias) <= 1 Then
                Dia_s = " día "
            Else
                Dia_s = " días "
            End If
            FechaPromedio = FechaPromedio & " a " & Int(CantidadDias) & Dia_s & "de hoy."
            ' valor a impresión
            InformacionImpresion += vbCrLf & vbTab
            InformacionImpresion += "Importe total del ocmprobante : " & FormatNumber(FTblRgt2("ImporteTotal").ToString, 2) & vbCrLf & vbTab
            InformacionImpresion += "Fecha promedio de pago : " & FechaPromedio.ToString & vbCrLf & vbTab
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
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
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
                    SubAbrirTblBD3("SELECT * FROM VEmpresa")
                    Dim FTbl3 As DataRow = TTbl3.Rows(0)
                    e.Graphics.DrawString("Cálculo de fecha promedio de valores económicos", font25, Brushes.Blue, 45, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString("Fecha        Número        Tipo valor económico                              Importe      Plazo días", font8, Brushes.Black, 35, 135)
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

End Class
