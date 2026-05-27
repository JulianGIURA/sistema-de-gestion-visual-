Imports System.Drawing.Printing

Public Class LPrecioLista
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
  Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
  Friend WithEvents ListaLista As System.Windows.Forms.ListBox
  Friend WithEvents EqtLista As System.Windows.Forms.Label
  Friend WithEvents ChcLista As System.Windows.Forms.CheckBox
  Friend WithEvents ChcNombreLista As System.Windows.Forms.CheckBox
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.ChcLista = New System.Windows.Forms.CheckBox()
    Me.ListaLista = New System.Windows.Forms.ListBox()
    Me.EqtLista = New System.Windows.Forms.Label()
    Me.ChcNombreLista = New System.Windows.Forms.CheckBox()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.DisComentario.SuspendLayout()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(328, 96)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 167
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(320, 168)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(96, 104)
    Me.DisComentario.TabIndex = 166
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
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(320, 56)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 162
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
    Me.BtnImprimir.Location = New System.Drawing.Point(320, 72)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 161
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(352, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 164
    Me.Imagen1.TabStop = False
    '
    'ChcLista
    '
    Me.ChcLista.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcLista.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcLista.Location = New System.Drawing.Point(24, 232)
    Me.ChcLista.Name = "ChcLista"
    Me.ChcLista.Size = New System.Drawing.Size(280, 16)
    Me.ChcLista.TabIndex = 170
    Me.ChcLista.Text = "&Todas las listas de precios"
    '
    'ListaLista
    '
    Me.ListaLista.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaLista.HorizontalScrollbar = True
    Me.ListaLista.Location = New System.Drawing.Point(16, 32)
    Me.ListaLista.Name = "ListaLista"
    Me.ListaLista.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaLista.Size = New System.Drawing.Size(288, 186)
    Me.ListaLista.TabIndex = 169
    '
    'EqtLista
    '
    Me.EqtLista.AutoSize = True
    Me.EqtLista.Location = New System.Drawing.Point(24, 16)
    Me.EqtLista.Name = "EqtLista"
    Me.EqtLista.Size = New System.Drawing.Size(153, 13)
    Me.EqtLista.TabIndex = 168
    Me.EqtLista.Text = "Selección de listas de precios :"
    '
    'ChcNombreLista
    '
    Me.ChcNombreLista.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcNombreLista.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcNombreLista.Location = New System.Drawing.Point(24, 256)
    Me.ChcNombreLista.Name = "ChcNombreLista"
    Me.ChcNombreLista.Size = New System.Drawing.Size(280, 16)
    Me.ChcNombreLista.TabIndex = 171
    Me.ChcNombreLista.Text = "&Imprimir lista de nombres de listas de precios"
    '
    'PrintDocumento
    '
    '
    'LPrecioLista
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(432, 286)
    Me.Controls.Add(Me.ChcNombreLista)
    Me.Controls.Add(Me.ChcLista)
    Me.Controls.Add(Me.ListaLista)
    Me.Controls.Add(Me.EqtLista)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisComentario)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LPrecioLista"
    Me.Text = "Listado de precios por lista"
    Me.DisComentario.ResumeLayout(False)
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LPrecio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "Money")
    SubIconImprimir(Imagen1)
  End Sub

  Private Sub LPrecio_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try

      If VentaTec.TmrBloqueo.Enabled Then
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Start()
      End If

      SubAbrirTblBD2("SELECT * FROM VListaPrecio")
      ' combinada de listas
      ListaLista.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        If Not ListaPrecio = FTbl2("NombreListaPrecio").ToString Then ListaLista.Items.Add(FTbl2("NombreListaPrecio").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Ciclo As Int32
    Dim CicloProducto As Int32
    Dim Continuar As Boolean = True
    Dim ListaActual As String
    Try
      Cursor = Cursors.WaitCursor
      ' valores a caja de texto
      InformacionImpresion = ""
      ListaActual = ""
      ' Diferenciar si es impresion de listas de precio o precios por lista
      If ChcNombreLista.Checked Then
        ' Impresion de nombres de listas
        SubAbrirTblBD("SELECT * FROM VListaPrecio ORDER BY NombreListaPrecio")
        For Ciclo = 0 To TTbl.Rows.Count - 1
          Dim FTbl As DataRow = TTbl.Rows(Ciclo)
          If Not ListaPrecio = FTbl("NombreListaPrecio").ToString Then
            InformacionImpresion += "Lista de precio : " & FTbl("NombreListaPrecio").ToString & vbCrLf & vbTab
            InformacionImpresion += "Moneda : " & FTbl("TipoMoneda").ToString & "  Coeficiente : " & FTbl("Coeficiente").ToString & vbCrLf & vbTab
            InformacionImpresion += "Observación : " & FTbl("Observacion").ToString & vbCrLf & vbTab
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          End If
        Next
      Else
        ' Impresión precios por lista
        ' Saber que modo de selección está elegido
        If ChcLista.Checked Or ListaLista.SelectedItems.Count = 0 Then
          SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista ORDER BY NombreListaPrecio, NombreProducto")
          For Ciclo = 0 To TTbl.Rows.Count - 1
            ' Imprimir encabezado lista de precio
            Dim FTbl As DataRow = TTbl.Rows(Ciclo)
            ' Saber si se cambió de lista
            If ListaActual <> FTbl("NombreListaPrecio").ToString Then
              InformacionImpresion += "   ____________________________________________________________________________________________________________" & vbCrLf & vbTab
              InformacionImpresion += "Lista de precio : " & FTbl("NombreListaPrecio").ToString & vbCrLf & vbTab
            End If
            ' datos de impresión
            SubImprimirPrecioLista(FTbl)
            ListaActual = FTbl("NombreListaPrecio").ToString
          Next
        Else
          For Ciclo = 0 To ListaLista.SelectedItems.Count - 1
            SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & ListaLista.SelectedItems.Item(Ciclo).ToString & "' ORDER BY NombreProducto")
            Dim FTbl As DataRow = TTbl.Rows(0)
            ' Imprimir encabezado lista
            InformacionImpresion += "   ____________________________________________________________________________________________________________" & vbCrLf & vbTab
            InformacionImpresion += "Lista de precio : " & FTbl("NombreListaPrecio").ToString & vbCrLf & vbTab
            ' Imprimir cada uno de los precios
            For CicloProducto = 0 To TTbl.Rows.Count - 1
              Dim FTblB As DataRow = TTbl.Rows(CicloProducto)
              ' datos de impresión
              SubImprimirPrecioLista(FTblB)
            Next
          Next
        End If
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
      MessageBox.Show(CmtNoPrecioLista & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    End Try
  End Sub

  Private Sub SubImprimirPrecioLista(ByVal FTblLcal As DataRow)
    InformacionImpresion += FTblLcal("NombreProducto").ToString & Space(52 - FTblLcal("NombreProducto").ToString.Length) & FormatNumber(FTblLcal("Precio").ToString, CantidadDecimalPrecio) & vbCrLf & vbTab
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub LPrecio_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcNombreLista_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcNombreLista.CheckedChanged
    If ChcNombreLista.Checked Then
      ListaLista.Enabled = False
      ChcLista.Checked = False
      ChcLista.Enabled = False
    Else
      ListaLista.Enabled = True
      ChcLista.Enabled = True
    End If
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

          'SueldoTec.DefInstance.Cursor =Cursors.WaitCursor
          SubAbrirTblBD3("SELECT * FROM VEmpresa")
          Dim FTbl3 As DataRow = TTbl3.Rows(0)
          If ChcNombreLista.Checked Then
            e.Graphics.DrawString("Listado de listas de precios", font25, Brushes.Blue, 245, 60)
          Else
            e.Graphics.DrawString("Listado de precios por lista", font25, Brushes.Blue, 245, 60)
            e.Graphics.DrawString("Producto" & Space(44) & "Precio", font8, Brushes.Black, 35, 135)
          End If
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

  Private Sub ChcLista_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcLista.CheckedChanged
    'If CheckLista.Checked Then
    'ListaLista.Enabled = False
    'Else
    'ListaLista.Enabled = True
    'End If
    ListaLista.Enabled = Not ChcLista.Checked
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

    Private Sub LPrecioLista_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(5).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
