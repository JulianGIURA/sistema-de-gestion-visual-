Imports System.Drawing.Printing

Public Class CComisionVendedor
    Inherits System.Windows.Forms.Form
    Private lvwColumnSorter As ListViewColumnSorter

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

        ' Crear una instancia de una ordenación de columna ListView y asignarla 
        ' al control ListView. 
        lvwColumnSorter = New ListViewColumnSorter
        Me.TblComision.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents EqtVendedor As System.Windows.Forms.Label
    Friend WithEvents ListaVendedor As System.Windows.Forms.ListBox
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents CheckTodoVendedor As System.Windows.Forms.CheckBox
    Friend WithEvents TblComision As System.Windows.Forms.ListView
    Friend WithEvents EqtComision As System.Windows.Forms.Label
    Friend WithEvents EqtTotal As System.Windows.Forms.Label
    Friend WithEvents TexTotal As System.Windows.Forms.TextBox
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Public WithEvents BtnImprimir As System.Windows.Forms.Button
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Public WithEvents BtnComision As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtVendedor = New System.Windows.Forms.Label()
        Me.ListaVendedor = New System.Windows.Forms.ListBox()
        Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
        Me.EqtDesdeFecha = New System.Windows.Forms.Label()
        Me.EqtHastaFecha = New System.Windows.Forms.Label()
        Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
        Me.CheckTodoVendedor = New System.Windows.Forms.CheckBox()
        Me.TblComision = New System.Windows.Forms.ListView()
        Me.EqtComision = New System.Windows.Forms.Label()
        Me.EqtTotal = New System.Windows.Forms.Label()
        Me.TexTotal = New System.Windows.Forms.TextBox()
        Me.BtnCImpresion = New System.Windows.Forms.Button()
        Me.BtnImprimir = New System.Windows.Forms.Button()
        Me.Imagen3 = New System.Windows.Forms.PictureBox()
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
        Me.BtnComision = New System.Windows.Forms.Button()
        Me.Imagen1 = New System.Windows.Forms.PictureBox()
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox()
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DisComentario.SuspendLayout()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EqtVendedor
        '
        Me.EqtVendedor.AutoSize = True
        Me.EqtVendedor.Location = New System.Drawing.Point(24, 16)
        Me.EqtVendedor.Name = "EqtVendedor"
        Me.EqtVendedor.Size = New System.Drawing.Size(108, 13)
        Me.EqtVendedor.TabIndex = 187
        Me.EqtVendedor.Text = "Selección vendedor :"
        '
        'ListaVendedor
        '
        Me.ListaVendedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ListaVendedor.HorizontalScrollbar = True
        Me.ListaVendedor.Location = New System.Drawing.Point(16, 32)
        Me.ListaVendedor.Name = "ListaVendedor"
        Me.ListaVendedor.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaVendedor.Size = New System.Drawing.Size(296, 212)
        Me.ListaVendedor.Sorted = True
        Me.ListaVendedor.TabIndex = 0
        '
        'DiaHastaFecha
        '
        Me.DiaHastaFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DiaHastaFecha.Location = New System.Drawing.Point(112, 320)
        Me.DiaHastaFecha.Name = "DiaHastaFecha"
        Me.DiaHastaFecha.Size = New System.Drawing.Size(200, 20)
        Me.DiaHastaFecha.TabIndex = 3
        '
        'EqtDesdeFecha
        '
        Me.EqtDesdeFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtDesdeFecha.AutoSize = True
        Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtDesdeFecha.Location = New System.Drawing.Point(24, 288)
        Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
        Me.EqtDesdeFecha.Size = New System.Drawing.Size(85, 13)
        Me.EqtDesdeFecha.TabIndex = 191
        Me.EqtDesdeFecha.Text = "Desde la fecha :"
        '
        'EqtHastaFecha
        '
        Me.EqtHastaFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtHastaFecha.AutoSize = True
        Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtHastaFecha.Location = New System.Drawing.Point(24, 320)
        Me.EqtHastaFecha.Name = "EqtHastaFecha"
        Me.EqtHastaFecha.Size = New System.Drawing.Size(82, 13)
        Me.EqtHastaFecha.TabIndex = 190
        Me.EqtHastaFecha.Text = "Hasta la fecha :"
        '
        'DiaDesdeFecha
        '
        Me.DiaDesdeFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DiaDesdeFecha.Location = New System.Drawing.Point(112, 288)
        Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
        Me.DiaDesdeFecha.Size = New System.Drawing.Size(200, 20)
        Me.DiaDesdeFecha.TabIndex = 2
        '
        'CheckTodoVendedor
        '
        Me.CheckTodoVendedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CheckTodoVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckTodoVendedor.Location = New System.Drawing.Point(160, 256)
        Me.CheckTodoVendedor.Name = "CheckTodoVendedor"
        Me.CheckTodoVendedor.Size = New System.Drawing.Size(144, 16)
        Me.CheckTodoVendedor.TabIndex = 1
        Me.CheckTodoVendedor.Text = "&Todos los vendedores"
        '
        'TblComision
        '
        Me.TblComision.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblComision.Location = New System.Drawing.Point(432, 32)
        Me.TblComision.MultiSelect = False
        Me.TblComision.Name = "TblComision"
        Me.TblComision.Size = New System.Drawing.Size(288, 272)
        Me.TblComision.TabIndex = 6
        Me.TblComision.UseCompatibleStateImageBehavior = False
        Me.TblComision.View = System.Windows.Forms.View.Details
        '
        'EqtComision
        '
        Me.EqtComision.AutoSize = True
        Me.EqtComision.Location = New System.Drawing.Point(440, 16)
        Me.EqtComision.Name = "EqtComision"
        Me.EqtComision.Size = New System.Drawing.Size(120, 13)
        Me.EqtComision.TabIndex = 195
        Me.EqtComision.Text = "Comisiones calculadas :"
        '
        'EqtTotal
        '
        Me.EqtTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtTotal.AutoSize = True
        Me.EqtTotal.Location = New System.Drawing.Point(432, 320)
        Me.EqtTotal.Name = "EqtTotal"
        Me.EqtTotal.Size = New System.Drawing.Size(151, 13)
        Me.EqtTotal.TabIndex = 196
        Me.EqtTotal.Text = "Total vendedor seleccionado :"
        '
        'TexTotal
        '
        Me.TexTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTotal.Location = New System.Drawing.Point(608, 320)
        Me.TexTotal.Name = "TexTotal"
        Me.TexTotal.ReadOnly = True
        Me.TexTotal.Size = New System.Drawing.Size(112, 20)
        Me.TexTotal.TabIndex = 197
        '
        'BtnCImpresion
        '
        Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCImpresion.Location = New System.Drawing.Point(320, 128)
        Me.BtnCImpresion.Name = "BtnCImpresion"
        Me.BtnCImpresion.Size = New System.Drawing.Size(104, 16)
        Me.BtnCImpresion.TabIndex = 200
        Me.BtnCImpresion.Text = "Config. Imp."
        '
        'BtnImprimir
        '
        Me.BtnImprimir.BackColor = System.Drawing.SystemColors.Control
        Me.BtnImprimir.Cursor = Cursors.Default
        Me.BtnImprimir.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnImprimir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnImprimir.Location = New System.Drawing.Point(320, 144)
        Me.BtnImprimir.Name = "BtnImprimir"
        Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnImprimir.Size = New System.Drawing.Size(104, 25)
        Me.BtnImprimir.TabIndex = 198
        Me.BtnImprimir.Text = "&Imprimir"
        Me.BtnImprimir.UseVisualStyleBackColor = False
        '
        'Imagen3
        '
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(360, 88)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 199
        Me.Imagen3.TabStop = False
        '
        'DisComentario
        '
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(320, 264)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(104, 80)
        Me.DisComentario.TabIndex = 201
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
        'PrintDocumento
        '
        '
        'BtnComision
        '
        Me.BtnComision.BackColor = System.Drawing.SystemColors.Control
        Me.BtnComision.Cursor = Cursors.Default
        Me.BtnComision.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnComision.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnComision.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnComision.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnComision.Location = New System.Drawing.Point(320, 48)
        Me.BtnComision.Name = "BtnComision"
        Me.BtnComision.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnComision.Size = New System.Drawing.Size(104, 34)
        Me.BtnComision.TabIndex = 202
        Me.BtnComision.Text = "&Cálculo de datos de comisiones"
        Me.BtnComision.UseVisualStyleBackColor = False
        '
        'Imagen1
        '
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(360, 8)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 203
        Me.Imagen1.TabStop = False
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(328, 168)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(80, 16)
        Me.CheckPrevisualizar.TabIndex = 204
        Me.CheckPrevisualizar.Text = "&Previsualizar"
        '
        'CComisionVendedor
        '
        Me.AcceptButton = Me.BtnComision
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(736, 358)
        Me.Controls.Add(Me.CheckPrevisualizar)
        Me.Controls.Add(Me.BtnComision)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.BtnCImpresion)
        Me.Controls.Add(Me.BtnImprimir)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.TexTotal)
        Me.Controls.Add(Me.EqtTotal)
        Me.Controls.Add(Me.EqtComision)
        Me.Controls.Add(Me.EqtDesdeFecha)
        Me.Controls.Add(Me.EqtHastaFecha)
        Me.Controls.Add(Me.EqtVendedor)
        Me.Controls.Add(Me.TblComision)
        Me.Controls.Add(Me.CheckTodoVendedor)
        Me.Controls.Add(Me.DiaHastaFecha)
        Me.Controls.Add(Me.DiaDesdeFecha)
        Me.Controls.Add(Me.ListaVendedor)
        Me.Name = "CComisionVendedor"
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DisComentario.ResumeLayout(False)
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

  Dim Listado As Boolean
  Dim NombreVendedor As New ArrayList
  Dim ComisionTotalVendedor As New ArrayList
  Dim InformacionImpresion As String

  Private Sub CComisionVendedor_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    If Listado Then
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(19).Enabled = True
    Else
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(14).Enabled = True
    End If
    'CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub CComisionVendedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "Money-2")
    SubIcon(Imagen1, "Money-2")
    SubIconImprimir(Imagen3)
    ' Inicializar tabla
    SubConfigurarTblComision()
    ' Colocar título
    If VentanaComoListado Then
      Me.Text = "Listado de comisiones de vendedores"
      Listado = True
    Else
      Me.Text = "Calcular comisiones de vendedores"
      Listado = False
    End If
    DiaDesdeFecha.Value = Today.Date.AddDays(-7)
  End Sub

  Private Sub SubConfigurarTblComision()
    With TblComision
      .FullRowSelect = True
      With .Columns
        .Add("Vendedor", 160, HorizontalAlignment.Left)
        .Add("Comprobante", 130, HorizontalAlignment.Left)
        .Add("Fecha", 80, HorizontalAlignment.Left)
        .Add("Total", 70, HorizontalAlignment.Right)
        .Add("Comisión", 70, HorizontalAlignment.Right)
      End With
    End With
  End Sub

  Private Sub CComisionVendedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcTodoVendedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckTodoVendedor.CheckedChanged
    'If CheckTodoVendedor.Checked Then
    'ListaVendedor.Enabled = False
    'Else
    'ListaVendedor.Enabled = True
    'End If
    ListaVendedor.Enabled = Not CheckTodoVendedor.Checked
  End Sub

  Private Sub CComisionVendedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VVendedor")
      ' combinada vendedor
      ListaVendedor.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        If Not FTbl("NombreVendedor").ToString = SinVendedor Then ListaVendedor.Items.Add(FTbl("NombreVendedor").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub TblComision_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblComision.ColumnClick
    Dim TipoVariable As String
    If e.Column = 2 Then
      TipoVariable = Dates
    ElseIf e.Column = 3 Or e.Column = 4 Then
      TipoVariable = Numerics
    Else
      TipoVariable = Strings
    End If
    SubTablaOrdenarDatos(TblComision, e, TipoVariable, lvwColumnSorter)
  End Sub

  Private Sub TblComision_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblComision.SelectedIndexChanged
    ' Colocar la comisión total
    If TblComision.SelectedItems.Count > 0 Then TexTotal.Text = FormatNumber(ComisionTotalVendedor.Item(NombreVendedor.IndexOf(TblComision.SelectedItems(0).Text)).ToString, 2)
  End Sub

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim CicloVendedor As Int32
    Dim Ciclo As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim ValorComision As Double
    Dim ValorComisionTotal As Double
    Dim ValorComisionTotalListado As Double
    ' inicialización
    InformacionImpresion = ""
    Try
      Cursor = Cursors.WaitCursor
      ' inicialización
      ComisionTotalVendedor.Clear()
      ValorComisionTotalListado = 0
      ' Difernciar entre selección total o parcial
      If CheckTodoVendedor.Checked Or ListaVendedor.SelectedItems.Count = 0 Then
        ' SQL con los productos proveidos por todos los vendedores, y a estos calcular comisión
        SubAbrirTblBD("SELECT * FROM VVendedor")
        For CicloVendedor = 0 To TTbl.Rows.Count - 1
          Dim FTbl As DataRow = TTbl.Rows(CicloVendedor)
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreVendedor = '" & FTbl("NombreVendedor").ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#")
          ' inicialización
          ValorComisionTotal = 0
          ' Indicar vendedor
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += "Vendedor : " & FTbl("NombreVendedor").ToString & vbCrLf & vbTab
          ' Calcular comisiones
          For Ciclo = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
            ValorComision = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl("Comision").ToString)) / 100
            ' a impresión
            InformacionImpresion += FTblRgt("Referencia").ToString & FTblRgt("NumeroComprobante").ToString & Space(55 - Len(FTblRgt("Referencia").ToString & FTblRgt("NumeroComprobante").ToString)) & FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(30 - Len(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate)) - FormatNumber(FTblRgt("Total").ToString, 2).Length) & FormatNumber(FTblRgt("Total").ToString, 2) & Space(20 - FormatNumber(ValorComision, 2).Length) & FormatNumber(ValorComision, 2) & vbCrLf & vbTab
            ' Acumular comisión
            ValorComisionTotal += ValorComision
          Next
          ComisionTotalVendedor.Add(ValorComisionTotal)
          ' Indicar el total del empledo
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += "Total comisión de vendedor " & FTbl("NombreVendedor").ToString & " ($) : " & FormatNumber(ValorComisionTotal, 2) & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
        Next
      Else
        ' SQL con los productos proveidos por los vendedores seleccionados, y a estos calcular comisión
        For CicloVendedor = 0 To ListaVendedor.SelectedItems.Count - 1
          SubAbrirTblBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & ListaVendedor.SelectedItems.Item(CicloVendedor).ToString & "'")
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreVendedor = '" & ListaVendedor.SelectedItems.Item(CicloVendedor).ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' inicialización
          ValorComisionTotal = 0
          ' Indicar vendedor
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += "Vendedor : " & FTbl("NombreVendedor").ToString & vbCrLf & vbTab
          ' Calcular comisiones
          For Ciclo = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
            ValorComision = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl("Comision").ToString)) / 100
            ' a impresión
            InformacionImpresion += FTblRgt("Referencia").ToString & FTblRgt("NumeroComprobante").ToString & Space(55 - Len(FTblRgt("Referencia").ToString & FTblRgt("NumeroComprobante").ToString)) & FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(30 - Len(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate)) - FormatNumber(FTblRgt("Total").ToString, 2).Length) & FormatNumber(FTblRgt("Total").ToString, 2) & Space(20 - FormatNumber(ValorComision, 2).Length) & FormatNumber(ValorComision, 2) & vbCrLf & vbTab
            ' Acumular comisión
            ValorComisionTotal += ValorComision
          Next
          ComisionTotalVendedor.Add(ValorComisionTotal)
          ' Indicar el total del empledo
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += "Total comisión de vendedor " & FTbl("NombreVendedor").ToString & " ($) : " & FormatNumber(ValorComisionTotal, 2) & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
        Next
      End If
      ' Imprimir totales de vendedores
      For Ciclo = 0 To ComisionTotalVendedor.Count - 1
        ValorComisionTotalListado += Val(ComisionTotalVendedor(Ciclo))
      Next
      InformacionImpresion += LineaImpresion & vbCrLf & vbTab
      InformacionImpresion += "Total comisión del listado ($) : " & FormatNumber(ValorComisionTotalListado, 2) & vbCrLf & vbTab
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
          e.Graphics.DrawString("Listado de comisiones de vendedores", font25, Brushes.Blue, 155, 60)
          e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
          e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString, font8, Brushes.Black, 65, 112)
          e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
          e.Graphics.DrawString("Referencia y Número                                       Fecha               Total           Comisión", font8, Brushes.Black, 35, 135)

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

  Private Sub BtnComision_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnComision.Click
    Dim CicloVendedor As Int32
    Dim Ciclo As Int32
    Dim Fila As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim ValorComision As Double
    Dim ValorComisionTotal As Double
    Try
      Cursor = Cursors.WaitCursor
      ' Inicializar
      TblComision.Items.Clear()
      NombreVendedor.Clear()
      ComisionTotalVendedor.Clear()
      ' Difernciar entre selección total o parcial
      If CheckTodoVendedor.Checked Or ListaVendedor.SelectedItems.Count = 0 Then
        ' SQL con los productos proveidos por todos los vendedores, y a estos calcular comisión
        SubAbrirTblBD("SELECT * FROM VVendedor WHERE NombreVendedor <> 'Sin vendedor'")
        For CicloVendedor = 0 To TTbl.Rows.Count - 1
          Dim FTbl As DataRow = TTbl.Rows(CicloVendedor)
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND NombreVendedor = '" & FTbl("NombreVendedor").ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#")
          ' inicialización
          ValorComisionTotal = 0
          ' Indicar vendedor
          NombreVendedor.Add(ListaVendedor.SelectedItems.Item(CicloVendedor).ToString)
          ' Calcular comisiones
          For Ciclo = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
            ValorComision = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl("Comision").ToString)) / 100
            With TblComision
              Fila = .Items.Count - 1
              .Items.Add(FTbl("NombreVendedor").ToString, Fila)
              Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
              .Items(Fila + 1).SubItems.Add(FTblRgt("Referencia").ToString & Space(1) & FTblRgt("Letra").ToString & Space(1) & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
              .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate))
              .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("Total").ToString, 2))
              .Items(Fila + 1).SubItems.Add(FormatNumber(ValorComision, 2))
            End With
            ValorComisionTotal += ValorComision
          Next
          ComisionTotalVendedor.Add(ValorComisionTotal)
        Next
      Else
        ' SQL con los productos proveidos por los vendedores seleccionados, y a estos calcular comisión
        For CicloVendedor = 0 To ListaVendedor.SelectedItems.Count - 1
          SubAbrirTblBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & ListaVendedor.SelectedItems.Item(CicloVendedor).ToString & "'")
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Valorizable = True AND NombreVendedor = '" & ListaVendedor.SelectedItems.Item(CicloVendedor).ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' inicialización
          ValorComisionTotal = 0
          ' Indicar vendedor
          NombreVendedor.Add(ListaVendedor.SelectedItems.Item(CicloVendedor).ToString)
          ' Calcular comisiones
          For Ciclo = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
            ValorComision = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl("Comision").ToString)) / 100
            With TblComision
              Fila = .Items.Count - 1
              .Items.Add(ListaVendedor.SelectedItems.Item(CicloVendedor).ToString, Fila)
              Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
              .Items(Fila + 1).SubItems.Add(FTblRgt("Referencia").ToString & Space(1) & FTblRgt("Letra").ToString & Space(1) & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
              .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate))
              .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("Total").ToString, 2))
              .Items(Fila + 1).SubItems.Add(FormatNumber(ValorComision, 2))
            End With
            ValorComisionTotal += ValorComision
          Next
          ComisionTotalVendedor.Add(ValorComisionTotal)
        Next
      End If
      Cursor = Cursors.Default
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ListaVendedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListaVendedor.SelectedIndexChanged
    TblComision.Items.Clear()
    TexTotal.Text = ""
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

End Class
