Imports System.Drawing.Printing

Public Class RComprobanteDinero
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
    Friend WithEvents DisComprobante As System.Windows.Forms.GroupBox
    Friend WithEvents CmbNumero As System.Windows.Forms.ComboBox
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents CmbClienteProveedorBanco As System.Windows.Forms.ComboBox
    Friend WithEvents EqtClienteProveedorBanco As System.Windows.Forms.Label
    Public WithEvents BtnReimprimir As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.DisComprobante = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.CmbClienteProveedorBanco = New System.Windows.Forms.ComboBox
        Me.EqtClienteProveedorBanco = New System.Windows.Forms.Label
        Me.CmbNumero = New System.Windows.Forms.ComboBox
        Me.EqtNumero = New System.Windows.Forms.Label
        Me.CmbComprobante = New System.Windows.Forms.ComboBox
        Me.EqtComprobante = New System.Windows.Forms.Label
        Me.BtnReimprimir = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox
        Me.BtnCImpresion = New System.Windows.Forms.Button
        Me.DisComprobante.SuspendLayout()
        Me.SuspendLayout()
        '
        'DisComprobante
        '
        Me.DisComprobante.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComprobante.Controls.Add(Me.EqtComentario)
        Me.DisComprobante.Controls.Add(Me.CmbClienteProveedorBanco)
        Me.DisComprobante.Controls.Add(Me.EqtClienteProveedorBanco)
        Me.DisComprobante.Controls.Add(Me.CmbNumero)
        Me.DisComprobante.Controls.Add(Me.EqtNumero)
        Me.DisComprobante.Controls.Add(Me.CmbComprobante)
        Me.DisComprobante.Controls.Add(Me.EqtComprobante)
        Me.DisComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComprobante.Location = New System.Drawing.Point(16, 8)
        Me.DisComprobante.Name = "DisComprobante"
        Me.DisComprobante.Size = New System.Drawing.Size(504, 176)
        Me.DisComprobante.TabIndex = 1
        Me.DisComprobante.TabStop = False
        Me.DisComprobante.Text = "Selección comprobante producto"
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(16, 136)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(472, 32)
        Me.EqtComentario.TabIndex = 37
        Me.EqtComentario.Text = "Primero seleccionar el tipo de comprobante, luego el cliente, proveedor, o banco," & _
        " según corresponda, y luego la fecha y número."
        '
        'CmbClienteProveedorBanco
        '
        Me.CmbClienteProveedorBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbClienteProveedorBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbClienteProveedorBanco.Enabled = False
        Me.CmbClienteProveedorBanco.Location = New System.Drawing.Point(200, 56)
        Me.CmbClienteProveedorBanco.Name = "CmbClienteProveedorBanco"
        Me.CmbClienteProveedorBanco.Size = New System.Drawing.Size(288, 21)
        Me.CmbClienteProveedorBanco.Sorted = True
        Me.CmbClienteProveedorBanco.TabIndex = 1
        '
        'EqtClienteProveedorBanco
        '
        Me.EqtClienteProveedorBanco.AutoSize = True
        Me.EqtClienteProveedorBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtClienteProveedorBanco.Location = New System.Drawing.Point(16, 56)
        Me.EqtClienteProveedorBanco.Name = "EqtClienteProveedorBanco"
        Me.EqtClienteProveedorBanco.Size = New System.Drawing.Size(0, 16)
        Me.EqtClienteProveedorBanco.TabIndex = 36
        '
        'CmbNumero
        '
        Me.CmbNumero.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbNumero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbNumero.Enabled = False
        Me.CmbNumero.Location = New System.Drawing.Point(200, 88)
        Me.CmbNumero.Name = "CmbNumero"
        Me.CmbNumero.Size = New System.Drawing.Size(288, 21)
        Me.CmbNumero.TabIndex = 2
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtNumero.Location = New System.Drawing.Point(16, 88)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(177, 16)
        Me.EqtNumero.TabIndex = 34
        Me.EqtNumero.Text = "Fecha y número de comprobante :"
        '
        'CmbComprobante
        '
        Me.CmbComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobante.Location = New System.Drawing.Point(200, 24)
        Me.CmbComprobante.Name = "CmbComprobante"
        Me.CmbComprobante.Size = New System.Drawing.Size(288, 21)
        Me.CmbComprobante.Sorted = True
        Me.CmbComprobante.TabIndex = 0
        '
        'EqtComprobante
        '
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobante.Location = New System.Drawing.Point(16, 24)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(152, 16)
        Me.EqtComprobante.TabIndex = 32
        Me.EqtComprobante.Text = "Tipo comprobante de dinero :"
        '
        'BtnReimprimir
        '
        Me.BtnReimprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnReimprimir.BackColor = System.Drawing.SystemColors.Control
        Me.BtnReimprimir.Cursor = Cursors.Default
        Me.BtnReimprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnReimprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnReimprimir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnReimprimir.Location = New System.Drawing.Point(536, 64)
        Me.BtnReimprimir.Name = "BtnReimprimir"
        Me.BtnReimprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnReimprimir.Size = New System.Drawing.Size(104, 24)
        Me.BtnReimprimir.TabIndex = 4
        Me.BtnReimprimir.Text = "&Reimprimir"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(576, 8)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 141
        Me.Imagen1.TabStop = False
        '
        'PrintDocumento
        '
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.Checked = True
        Me.CheckPrevisualizar.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(544, 88)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(80, 16)
        Me.CheckPrevisualizar.TabIndex = 5
        Me.CheckPrevisualizar.Text = "&Previsualizar"
        '
        'BtnCImpresion
        '
        Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCImpresion.Location = New System.Drawing.Point(536, 48)
        Me.BtnCImpresion.Name = "BtnCImpresion"
        Me.BtnCImpresion.Size = New System.Drawing.Size(104, 16)
        Me.BtnCImpresion.TabIndex = 3
        Me.BtnCImpresion.Text = "Config. Imp."
        '
        'RComprobanteDinero
        '
        Me.AcceptButton = Me.BtnReimprimir
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(656, 198)
        Me.Controls.Add(Me.CheckPrevisualizar)
        Me.Controls.Add(Me.BtnCImpresion)
        Me.Controls.Add(Me.BtnReimprimir)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.DisComprobante)
        Me.Name = "RComprobanteDinero"
        Me.Text = "Reimprimir comprobante de dinero emitidos"
        Me.DisComprobante.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionComprobanteDinero As String
  Dim CambioInterno As Boolean
  Dim InformacionImpresion As String

  Private Sub RComprobanteDinero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "money")
    SubIconImprimir(Imagen1)
    ' Manejo de datos combinada
    CambioInterno = False
    SeleccionComprobanteDinero = ""
  End Sub

  Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
    Dim Ciclo As Int32
    Try
      Cursor = Cursors.WaitCursor
      SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
      Dim FTbl As DataRow = TTbl.Rows(0)
      ' Manejar controles
      CmbNumero.Items.Clear()
      CmbNumero.Enabled = False
      CmbClienteProveedorBanco.Enabled = True
      ' De acuerdo al movimiento en cartera llenar combinada
      If FTbl("MovimientoConCartera").ToString = "Cliente" Then
        EqtClienteProveedorBanco.Text = "Cliente :"
        ' clientes
        SubAbrirTblBD2("SELECT * FROM VCliente ORDER BY NombreCliente")
        CmbClienteProveedorBanco.Enabled = True
        CmbClienteProveedorBanco.Items.Clear()
        For Ciclo = 0 To TTbl2.Rows.Count - 1
          Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
          CmbClienteProveedorBanco.Items.Add(FTbl2("NombreCliente").ToString)
        Next
      ElseIf FTbl("MovimientoConCartera").ToString = "Proveedor" Then
        EqtClienteProveedorBanco.Text = "Proveedor :"
        ' proveedores
        SubAbrirTblBD2("SELECT * FROM VProveedor ORDER BY NombreProveedor")
        CmbClienteProveedorBanco.Enabled = True
        CmbClienteProveedorBanco.Items.Clear()
        For Ciclo = 0 To TTbl2.Rows.Count - 1
          Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
          If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbClienteProveedorBanco.Items.Add(FTbl2("NombreProveedor").ToString)
        Next
      ElseIf FTbl("MovimientoConCartera").ToString = "Banco" Then
        EqtClienteProveedorBanco.Text = "Banco :"
        ' banco
        SubAbrirTblBD2("SELECT * FROM VBanco ORDER BY NombreBanco")
        CmbClienteProveedorBanco.Enabled = True
        CmbClienteProveedorBanco.Items.Clear()
        For Ciclo = 0 To TTbl2.Rows.Count - 1
          Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
          CmbClienteProveedorBanco.Items.Add(FTbl2("NombreBanco").ToString)
        Next
      Else
        ' Es Entrada/Salida
        ' Desactivar combinada e indicar situación
        EqtClienteProveedorBanco.Text = "Entrada/Salida"
        CmbClienteProveedorBanco.Enabled = False
        ' numeración
        SubCmbNumero()
      End If
      ' Indicar selección
      SeleccionComprobanteDinero = CmbComprobante.Text
      Cursor = Cursors.Default
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub SubCmbNumero()
    Dim Ciclo As Int32
    Try
      ' combinada de clientes o proveedores
      Cursor = Cursors.WaitCursor
      If CmbClienteProveedorBanco.Enabled Then
        SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "' ORDER BY Fecha DESC, PtoVtaComprobante DESC, NumeroComprobante DESC")
      Else
        SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND ClienteProveedorBancoES = 'Entrada/Salida' ORDER BY Fecha DESC, PtoVtaComprobante DESC, NumeroComprobante DESC")
      End If
      CmbNumero.Enabled = True
      CmbNumero.Items.Clear()
      For Ciclo = 0 To TTblRgt.Rows.Count - 1
        Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
        Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
        Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
        CmbNumero.Items.Add(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
      Next
      Cursor = Cursors.Default
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub RComprobanteDinero_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero")
      ' combinada comprobante de dinero
      CmbComprobante.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        If Not CmtCDCompensacion = FTbl("NombreComprobanteDinero").ToString Then CmbComprobante.Items.Add(FTbl("NombreComprobanteDinero").ToString)
      Next
      If SeleccionComprobanteDinero <> "" Then
        CambioInterno = True
        CmbComprobante.Text = SeleccionComprobanteDinero
        CambioInterno = False
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbClienteProveedorBanco_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbClienteProveedorBanco.SelectedIndexChanged
    ' Ingresar la numeración en caso de haber seleccionado cliente/proveedor/banco
    If CmbClienteProveedorBanco.Text <> "" Then SubCmbNumero()
  End Sub

  Private Sub BtnReimprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnReimprimir.Click
    ' Reimprimir comprobante, esté o no configurado
    If CmbComprobante.Text <> "" And CmbClienteProveedorBanco.Text <> "" And CmbNumero.Text <> "" Then
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
      GlbPtoVtaComprobanteDinero = CInt(CmbNumero.Text.Substring(13, 4))
      GlbNumeroComprobanteDinero = CLng(CmbNumero.Text.Substring(18, 8))
      SubConfigurarImpresionCD(InformacionImpresion, CmbClienteProveedorBanco, CmbComprobante)
      If Not GlbCancelar Then
        SubImprimirComprobante()
      Else
        ' Hubo error en la ventana llamada FrmICPComprobanteProducto
        MessageBox.Show(Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      End If
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    Else
      MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End If
  End Sub

  Private Sub SubImprimirComprobante()
    Try
      ' Saber si hay o no previsualización
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
      If CheckPrevisualizar.Checked Then
        ' Con previsualización
        Dim ppd As New PrintPreviewDialog
        With ppd
          .Document = PrintDocumento
          .Text = CmtTituloMensaje
          .Icon = New System.Drawing.Icon(Application.StartupPath & "\MundoTec.ico")
          .ShowDialog()
        End With
      Else
        ' Sin previsualización
        Dim pd As New PrintDialog
        With pd
          .Document = PrintDocumento
          .AllowSomePages = True
          If .ShowDialog = DialogResult.OK Then PrintDocumento.Print()
        End With
      End If
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    End Try
  End Sub

  Private Sub RComprobanteDinero_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(6).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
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
    With PrintDocumento.DefaultPageSettings
      .Margins.Left = 35
      .Margins.Right = 5
      .Margins.Top = 70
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

    ' ATENCION: SE AGREGA EL 3 POR SALTO DE PAGINA
    Do While intCurrentChar + 3 < InformacionImpresion.Length

      Pagina += 1

      ' ATENCION: MODIFICAMOS PARA SALTO DE PAGINA
      'e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1), font8, _
      '                   New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
      '                   intCharsFitted, intLinesFilled)
      e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1, InStr(intCurrentChar + 2, InformacionImpresion, "Firma autorizado/a") - intCurrentChar + 17), font8, _
                  New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
                  intCharsFitted, intLinesFilled)

      If (Pagina >= PrintDocumento.PrinterSettings.FromPage And Pagina <= PrintDocumento.PrinterSettings.ToPage) Or PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then

        ' Print the text to the page.
        ' ATENCION: MODIFICAMOS PARA SALTO DE PAGINA
        'e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)
        e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1, InStr(intCurrentChar + 2, InformacionImpresion, "Firma autorizado/a") - intCurrentChar + 17), font8, Brushes.Black, rectPrintingArea, fmt)

        intCurrentChar += intCharsFitted

        Exit Do

      End If
      intCurrentChar += intCharsFitted

    Loop
    ' HasMorePages tells the printing module whether another PrintPage event
    ' should be fired.
    ' ATENCION: SE AGREGA EL 3 POR SALTO DE PAGINA
    If PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
      If intCurrentChar + 3 < InformacionImpresion.Length Then
        e.HasMorePages = True
      Else
        e.HasMorePages = False
        ' You must explicitly reset intCurrentChar as it is static.
        intCurrentChar = 0
        Pagina = 0
      End If
    Else
      If intCurrentChar + 3 < InformacionImpresion.Length And Pagina < PrintDocumento.PrinterSettings.ToPage Then
        e.HasMorePages = True
      Else
        e.HasMorePages = False
        ' You must explicitly reset intCurrentChar as it is static.
        intCurrentChar = 0
        Pagina = 0
      End If
    End If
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

  Private Sub BtnReimprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnReimprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

End Class
