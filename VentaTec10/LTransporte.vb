Imports System.Drawing.Printing

Public Class LTransporte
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
  Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
  Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Friend WithEvents ChcTransporte As System.Windows.Forms.CheckBox
  Friend WithEvents ListaTransporte As System.Windows.Forms.ListBox
  Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
  Friend WithEvents EqtTransporte As System.Windows.Forms.Label
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.ChcTransporte = New System.Windows.Forms.CheckBox()
    Me.ListaTransporte = New System.Windows.Forms.ListBox()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.EqtTransporte = New System.Windows.Forms.Label()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.DisComentario.SuspendLayout()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(328, 91)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 170
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(320, 160)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(96, 104)
    Me.DisComentario.TabIndex = 169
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
    'ChcTransporte
    '
    Me.ChcTransporte.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcTransporte.Location = New System.Drawing.Point(24, 251)
    Me.ChcTransporte.Name = "ChcTransporte"
    Me.ChcTransporte.Size = New System.Drawing.Size(280, 16)
    Me.ChcTransporte.TabIndex = 168
    Me.ChcTransporte.Text = "&Todos los transportistas"
    '
    'ListaTransporte
    '
    Me.ListaTransporte.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaTransporte.HorizontalScrollbar = True
    Me.ListaTransporte.Location = New System.Drawing.Point(16, 35)
    Me.ListaTransporte.Name = "ListaTransporte"
    Me.ListaTransporte.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaTransporte.Size = New System.Drawing.Size(288, 199)
    Me.ListaTransporte.Sorted = True
    Me.ListaTransporte.TabIndex = 167
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(320, 51)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 163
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
    Me.BtnImprimir.Location = New System.Drawing.Point(320, 67)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 162
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(352, 11)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 165
    Me.Imagen1.TabStop = False
    '
    'EqtTransporte
    '
    Me.EqtTransporte.AutoSize = True
    Me.EqtTransporte.Location = New System.Drawing.Point(24, 19)
    Me.EqtTransporte.Name = "EqtTransporte"
    Me.EqtTransporte.Size = New System.Drawing.Size(140, 13)
    Me.EqtTransporte.TabIndex = 161
    Me.EqtTransporte.Text = "Selección de transportistas :"
    '
    'PrintDocumento
    '
    '
    'LTransporte
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(432, 278)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisComentario)
    Me.Controls.Add(Me.ChcTransporte)
    Me.Controls.Add(Me.ListaTransporte)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Controls.Add(Me.EqtTransporte)
    Me.Name = "LTransporte"
    Me.Text = "Listado de transportistas"
    Me.DisComentario.ResumeLayout(False)
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LTransporte_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "BeBox Watcher")
    SubIconImprimir(Imagen1)
  End Sub

  Private Sub LTransporte_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub LTransporte_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VTransporte")
      ' combinada transportista
      ListaTransporte.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        If Not FTbl("NombreTransporte").ToString = SinTransporte Then ListaTransporte.Items.Add(FTbl("NombreTransporte").ToString)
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
    Try
      Cursor = Cursors.WaitCursor
      ' valores a caja de texto
      InformacionImpresion = ""
      ' saber que modo de selección está elegido
      ' ATENCION: FALTA CUIT: HECHO
      SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      If ChcTransporte.Checked Or ListaTransporte.SelectedItems.Count = 0 Then
        SubAbrirTblBD("SELECT * FROM VTransporte ORDER BY NombreTransporte")
        For Ciclo = 0 To TTbl.Rows.Count - 1
          ' datos de impresión
          SubImprimirTransporte(FTblGral, TTbl, Ciclo)
        Next
      Else
        For Ciclo = 0 To ListaTransporte.SelectedItems.Count - 1
          SubAbrirTblBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & ListaTransporte.SelectedItems.Item(Ciclo).ToString & "'")
          ' datos de impresión
          SubImprimirTransporte(FTblGral, TTbl, 0)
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

  Private Sub SubImprimirTransporte(ByVal FTblGralLcal As DataRow, ByVal TTblLcal As DataTable, ByVal Ciclo As Int32)
    Dim FTbl As DataRow = TTblLcal.Rows(Ciclo)
    If Not FTbl("NombreTransporte").ToString = SinTransporte Then
      InformacionImpresion += LineaImpresion & vbCrLf & vbTab
      InformacionImpresion += "Nombre transportista : " & FTbl("NombreTransporte").ToString & "  Código : " & FTbl("CodigoTransporte").ToString & vbCrLf & vbTab
      InformacionImpresion += "Domicilio : " & FTbl("Domicilio").ToString & "  Contacto : " & FTbl("Contacto").ToString & vbCrLf & vbTab
      InformacionImpresion += "CP : " & FTbl("CodigoPostal").ToString & Space(2) & FTbl("Localidad").ToString & vbCrLf & vbTab
      InformacionImpresion += "Provincia : " & FTbl("Provincia").ToString & vbCrLf & vbTab
      InformacionImpresion += "Teléfono : " & FTbl("Telefono").ToString & vbCrLf & vbTab
      InformacionImpresion += "E-mail : " & FTbl("Email").ToString & vbCrLf & vbTab
      InformacionImpresion += FTblGralLcal("NombreDocumento").ToString & " : " & FTbl("ValorDocumento1").ToString & vbCrLf & vbTab
      InformacionImpresion += "Observaciones : " & FTbl("Observacion").ToString & vbCrLf & vbTab
    End If
  End Sub

  Private Sub LTransporte_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(24).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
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
          e.Graphics.DrawString("Listado de transportistas", font25, Brushes.Blue, 245, 60)
          e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
          e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
          e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)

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

  Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

End Class
