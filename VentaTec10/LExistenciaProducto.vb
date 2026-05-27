Imports System.Drawing.Printing

Public Class LExistenciaProducto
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
  Friend WithEvents ChcSoloPtoPedido As System.Windows.Forms.CheckBox
  Friend WithEvents ChcProducto As System.Windows.Forms.CheckBox
  Friend WithEvents ListaProducto As System.Windows.Forms.ListBox
  Friend WithEvents EqtProducto As System.Windows.Forms.Label
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
  Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.ChcSoloPtoPedido = New System.Windows.Forms.CheckBox()
    Me.ChcProducto = New System.Windows.Forms.CheckBox()
    Me.ListaProducto = New System.Windows.Forms.ListBox()
    Me.EqtProducto = New System.Windows.Forms.Label()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisComentario.SuspendLayout()
    Me.SuspendLayout()
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(320, 48)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 31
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
    Me.BtnImprimir.Location = New System.Drawing.Point(320, 64)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 30
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(352, 8)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 33
    Me.Imagen1.TabStop = False
    '
    'ChcSoloPtoPedido
    '
    Me.ChcSoloPtoPedido.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcSoloPtoPedido.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcSoloPtoPedido.Location = New System.Drawing.Point(24, 280)
    Me.ChcSoloPtoPedido.Name = "ChcSoloPtoPedido"
    Me.ChcSoloPtoPedido.Size = New System.Drawing.Size(280, 16)
    Me.ChcSoloPtoPedido.TabIndex = 37
    Me.ChcSoloPtoPedido.Text = "&Solo productos por debajo de pto. de pedido"
    '
    'ChcProducto
    '
    Me.ChcProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcProducto.Location = New System.Drawing.Point(24, 256)
    Me.ChcProducto.Name = "ChcProducto"
    Me.ChcProducto.Size = New System.Drawing.Size(280, 16)
    Me.ChcProducto.TabIndex = 48
    Me.ChcProducto.Text = "&Todos los productos"
    '
    'ListaProducto
    '
    Me.ListaProducto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaProducto.HorizontalScrollbar = True
    Me.ListaProducto.Location = New System.Drawing.Point(16, 32)
    Me.ListaProducto.Name = "ListaProducto"
    Me.ListaProducto.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaProducto.Size = New System.Drawing.Size(288, 212)
    Me.ListaProducto.TabIndex = 47
    '
    'EqtProducto
    '
    Me.EqtProducto.AutoSize = True
    Me.EqtProducto.Location = New System.Drawing.Point(24, 16)
    Me.EqtProducto.Name = "EqtProducto"
    Me.EqtProducto.Size = New System.Drawing.Size(125, 13)
    Me.EqtProducto.TabIndex = 46
    Me.EqtProducto.Text = "Selección de productos :"
    '
    'PrintDocumento
    '
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(320, 176)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(96, 88)
    Me.DisComentario.TabIndex = 155
    Me.DisComentario.TabStop = False
    '
    'EqtComentario
    '
    Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(80, 64)
    Me.EqtComentario.TabIndex = 0
    Me.EqtComentario.Text = "Si no se realiza selección, se consideran todos los datos."
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(328, 88)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 160
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'LExistenciaProducto
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(440, 310)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisComentario)
    Me.Controls.Add(Me.ChcProducto)
    Me.Controls.Add(Me.ListaProducto)
    Me.Controls.Add(Me.EqtProducto)
    Me.Controls.Add(Me.ChcSoloPtoPedido)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LExistenciaProducto"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisComentario.ResumeLayout(False)
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim PuntoPedido As Boolean
  Dim InformacionImpresion As String

  Private Sub LExistenciaProducto_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    If PuntoPedido Then
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(3).Enabled = True
    Else
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(2).Enabled = True
    End If
  End Sub

  Private Sub LExistenciaProducto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "PENS03")
    SubIconImprimir(Imagen1)
    If VentanaComoListado Then
      Me.Text = "Listados de existencia de productos"
      PuntoPedido = False
    Else
      Me.Text = "Listado de punto de pedido de productos"
      ChcSoloPtoPedido.Checked = True
      PuntoPedido = True
    End If
  End Sub

  Private Sub LExistenciaProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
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
    Dim CicloDeposito As Int32
    Dim DepositoActual As String
    Try
      Cursor = Cursors.WaitCursor
      ' valores a caja de texto
      InformacionImpresion = ""
      DepositoActual = ""
      ' Saber que modo de selección está elegido
      If (ChcProducto.Checked Or ListaProducto.SelectedItems.Count = 0) And Not ChcSoloPtoPedido.Checked Then
        ' Existencia de productos general
        SubAbrirTblBDRgt("SELECT * FROM VExistencias ORDER BY NombreProducto, NombreDeposito")
        For Ciclo = 0 To TTblRgt.Rows.Count - 1
          Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
          If DepositoActual <> FTblRgt("NombreDeposito").ToString Then
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Depósito : " & FTblRgt("NombreDeposito").ToString & vbCrLf & vbTab
          End If
          ' datos de impresión
          SubImprimirProducto(TTblRgt, Ciclo)
          DepositoActual = FTblRgt("NombreDeposito").ToString
        Next
      ElseIf ChcSoloPtoPedido.Checked Then
        ' Listado de punto de pedido
        SubAbrirTblBDRgt("SELECT * FROM VExistencias ORDER BY NombreProducto, NombreDeposito")
        For Ciclo = 0 To TTblRgt.Rows.Count - 1
          Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
          ' Saber si está por debajo del punto de pedido
          SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto = '" & FTblRgt("NombreProducto").ToString & "'")
          If TTbl.Rows.Count = 0 Then
            'If CBool(Err.Number) Then
            MessageBox.Show("Lo probable es que se modificó un nombre de producto que ya tenia movimientos, debería evatiarse porque podría generar errores de datos. Se continúa con la generación del listado de los restantes productos." & vbCrLf & "Error : " & Err.Description, _
                                CmtTituloMensaje, _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)

            'Err.Clear()
          Else
            Dim FTbl As DataRow = TTbl.Rows(0)
            If Val(FnFormulaNumeroComaPorPunto(FTblRgt("Existencia").ToString)) < Val(FnFormulaNumeroComaPorPunto(FTbl("PuntoPedido").ToString)) Then
              If DepositoActual <> FTblRgt("NombreDeposito").ToString Then
                InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                InformacionImpresion += "Depósito : " & FTblRgt("NombreDeposito").ToString & vbCrLf & vbTab
              End If
              ' datos de impresión
              InformacionImpresion += Space(7) & FTblRgt("NombreProducto").ToString & Space(65 - Len(FTblRgt("NombreProducto").ToString) - FormatNumber(FTblRgt("Existencia").ToString, 2).Length) & FormatNumber(FTblRgt("Existencia").ToString, 2) & Space(15 - FormatNumber(FTbl("PuntoPedido").ToString, 2).Length) & FormatNumber(FTbl("PuntoPedido").ToString, 2) & vbCrLf & vbTab
            End If
            DepositoActual = FTblRgt("NombreDeposito").ToString
          End If
        Next
      Else
        For Ciclo = 0 To ListaProducto.SelectedItems.Count - 1
          SubAbrirTblBDRgt("SELECT * FROM VExistencias WHERE NombreProducto = '" & ListaProducto.SelectedItems.Item(Ciclo).ToString & "' ORDER BY NombreDeposito")
          For CicloDeposito = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(CicloDeposito)
            If DepositoActual <> FTblRgt("NombreDeposito").ToString Then
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += "Depósito : " & FTblRgt("NombreDeposito").ToString & vbCrLf & vbTab
            End If
            ' datos de impresión
            SubImprimirProducto(TTblRgt, CicloDeposito)
            DepositoActual = FTblRgt("NombreDeposito").ToString
          Next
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

  Private Sub SubImprimirProducto(ByVal TTblLcal As DataTable, ByVal Ciclo As Int32)
    Dim FTbl As DataRow = TTblLcal.Rows(Ciclo)
    InformacionImpresion += Space(7) & FTbl("NombreProducto").ToString & Space(65 - FTbl("NombreProducto").ToString.Length - FormatNumber(FTbl("Existencia").ToString, 2).Length) & FormatNumber(FTbl("Existencia").ToString, 2) & vbCrLf & vbTab
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub LExistenciaProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VProducto")
      ' combinada producto
      ListaProducto.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        ListaProducto.Items.Add(FTbl("NombreProducto").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcProducto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcProducto.CheckedChanged
    If ChcProducto.Checked Then
      ListaProducto.Enabled = False
      ChcSoloPtoPedido.Enabled = False
    Else
      ListaProducto.Enabled = True
      ChcSoloPtoPedido.Enabled = True
    End If
  End Sub

  Private Sub ChcSoloPtoPedido_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcSoloPtoPedido.CheckedChanged
    If ChcSoloPtoPedido.Checked Then
      ListaProducto.Enabled = False
      ChcProducto.Enabled = False
    Else
      ListaProducto.Enabled = True
      ChcProducto.Enabled = True
    End If
  End Sub

  Private Sub PrintDocumento_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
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
          If ChcSoloPtoPedido.Checked Then
            e.Graphics.DrawString("Listado de existencias faltantes de productos", font25, Brushes.Blue, 100, 60)
            e.Graphics.DrawString("     Nombre producto                                Existencia en Unid. venta    Punto de pedido", font8, Brushes.Black, 35, 135)
          Else
            e.Graphics.DrawString("Listado de existencias de productos", font25, Brushes.Blue, 180, 60)
            e.Graphics.DrawString("     Nombre producto                                   Existencia en Unid. de venta del producto", font8, Brushes.Black, 35, 135)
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

End Class
