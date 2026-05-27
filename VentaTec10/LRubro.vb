Imports System.Drawing.Printing

Public Class LRubro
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
  Friend WithEvents ChcProducto As System.Windows.Forms.CheckBox
  Friend WithEvents ListaProducto As System.Windows.Forms.ListBox
  Friend WithEvents EqtProducto As System.Windows.Forms.Label
  Friend WithEvents ChcRubro As System.Windows.Forms.CheckBox
  Friend WithEvents ListaRubro As System.Windows.Forms.ListBox
  Friend WithEvents EqtRubro As System.Windows.Forms.Label
  Friend WithEvents ChcDetalleProducto As System.Windows.Forms.CheckBox
  Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
  Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
  Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents DisValor As System.Windows.Forms.GroupBox
  Friend WithEvents OpnCantidad As System.Windows.Forms.RadioButton
  Friend WithEvents OpnImporte As System.Windows.Forms.RadioButton
  Friend WithEvents ListaComprobante As System.Windows.Forms.ListBox
  Friend WithEvents EqtComprobante As System.Windows.Forms.Label
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.ChcProducto = New System.Windows.Forms.CheckBox()
    Me.ListaProducto = New System.Windows.Forms.ListBox()
    Me.EqtProducto = New System.Windows.Forms.Label()
    Me.ChcRubro = New System.Windows.Forms.CheckBox()
    Me.ListaRubro = New System.Windows.Forms.ListBox()
    Me.EqtRubro = New System.Windows.Forms.Label()
    Me.ChcDetalleProducto = New System.Windows.Forms.CheckBox()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtDesdeFecha = New System.Windows.Forms.Label()
    Me.EqtHastaFecha = New System.Windows.Forms.Label()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.DisValor = New System.Windows.Forms.GroupBox()
    Me.OpnImporte = New System.Windows.Forms.RadioButton()
    Me.OpnCantidad = New System.Windows.Forms.RadioButton()
    Me.ListaComprobante = New System.Windows.Forms.ListBox()
    Me.EqtComprobante = New System.Windows.Forms.Label()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisValor.SuspendLayout()
    Me.SuspendLayout()
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(640, 96)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 166
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(632, 56)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(88, 16)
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
    Me.BtnImprimir.Location = New System.Drawing.Point(632, 72)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(88, 25)
    Me.BtnImprimir.TabIndex = 161
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(664, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 164
    Me.Imagen1.TabStop = False
    '
    'ChcProducto
    '
    Me.ChcProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcProducto.Location = New System.Drawing.Point(32, 224)
    Me.ChcProducto.Name = "ChcProducto"
    Me.ChcProducto.Size = New System.Drawing.Size(168, 16)
    Me.ChcProducto.TabIndex = 169
    Me.ChcProducto.Text = "&Todos los productos"
    '
    'ListaProducto
    '
    Me.ListaProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ListaProducto.HorizontalScrollbar = True
    Me.ListaProducto.Location = New System.Drawing.Point(16, 32)
    Me.ListaProducto.Name = "ListaProducto"
    Me.ListaProducto.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaProducto.Size = New System.Drawing.Size(190, 186)
    Me.ListaProducto.Sorted = True
    Me.ListaProducto.TabIndex = 168
    '
    'EqtProducto
    '
    Me.EqtProducto.AutoSize = True
    Me.EqtProducto.Location = New System.Drawing.Point(24, 16)
    Me.EqtProducto.Name = "EqtProducto"
    Me.EqtProducto.Size = New System.Drawing.Size(125, 13)
    Me.EqtProducto.TabIndex = 167
    Me.EqtProducto.Text = "Selección de productos :"
    '
    'ChcRubro
    '
    Me.ChcRubro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcRubro.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcRubro.Location = New System.Drawing.Point(232, 224)
    Me.ChcRubro.Name = "ChcRubro"
    Me.ChcRubro.Size = New System.Drawing.Size(176, 16)
    Me.ChcRubro.TabIndex = 172
    Me.ChcRubro.Text = "&Todos los rubros"
    '
    'ListaRubro
    '
    Me.ListaRubro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ListaRubro.HorizontalScrollbar = True
    Me.ListaRubro.Location = New System.Drawing.Point(224, 32)
    Me.ListaRubro.Name = "ListaRubro"
    Me.ListaRubro.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaRubro.Size = New System.Drawing.Size(190, 186)
    Me.ListaRubro.Sorted = True
    Me.ListaRubro.TabIndex = 171
    '
    'EqtRubro
    '
    Me.EqtRubro.AutoSize = True
    Me.EqtRubro.Location = New System.Drawing.Point(232, 16)
    Me.EqtRubro.Name = "EqtRubro"
    Me.EqtRubro.Size = New System.Drawing.Size(107, 13)
    Me.EqtRubro.TabIndex = 170
    Me.EqtRubro.Text = "Selección de rubros :"
    '
    'ChcDetalleProducto
    '
    Me.ChcDetalleProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcDetalleProducto.Checked = True
    Me.ChcDetalleProducto.CheckState = System.Windows.Forms.CheckState.Checked
    Me.ChcDetalleProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcDetalleProducto.Location = New System.Drawing.Point(24, 256)
    Me.ChcDetalleProducto.Name = "ChcDetalleProducto"
    Me.ChcDetalleProducto.Size = New System.Drawing.Size(176, 16)
    Me.ChcDetalleProducto.TabIndex = 173
    Me.ChcDetalleProducto.Text = "&Detallar productos"
    '
    'DiaHastaFecha
    '
    Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaHastaFecha.Location = New System.Drawing.Point(288, 328)
    Me.DiaHastaFecha.Name = "DiaHastaFecha"
    Me.DiaHastaFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaHastaFecha.TabIndex = 175
    '
    'EqtDesdeFecha
    '
    Me.EqtDesdeFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtDesdeFecha.AutoSize = True
    Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDesdeFecha.Location = New System.Drawing.Point(296, 264)
    Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
    Me.EqtDesdeFecha.Size = New System.Drawing.Size(85, 13)
    Me.EqtDesdeFecha.TabIndex = 177
    Me.EqtDesdeFecha.Text = "Desde la fecha :"
    '
    'EqtHastaFecha
    '
    Me.EqtHastaFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtHastaFecha.AutoSize = True
    Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtHastaFecha.Location = New System.Drawing.Point(296, 312)
    Me.EqtHastaFecha.Name = "EqtHastaFecha"
    Me.EqtHastaFecha.Size = New System.Drawing.Size(82, 13)
    Me.EqtHastaFecha.TabIndex = 176
    Me.EqtHastaFecha.Text = "Hasta la fecha :"
    '
    'DiaDesdeFecha
    '
    Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaDesdeFecha.Location = New System.Drawing.Point(288, 280)
    Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
    Me.DiaDesdeFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaDesdeFecha.TabIndex = 174
    '
    'DisValor
    '
    Me.DisValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.DisValor.Controls.Add(Me.OpnImporte)
    Me.DisValor.Controls.Add(Me.OpnCantidad)
    Me.DisValor.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisValor.Location = New System.Drawing.Point(24, 280)
    Me.DisValor.Name = "DisValor"
    Me.DisValor.Size = New System.Drawing.Size(240, 72)
    Me.DisValor.TabIndex = 178
    Me.DisValor.TabStop = False
    Me.DisValor.Text = "Selección de valor a tomar"
    '
    'OpnImporte
    '
    Me.OpnImporte.Checked = True
    Me.OpnImporte.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnImporte.Location = New System.Drawing.Point(16, 48)
    Me.OpnImporte.Name = "OpnImporte"
    Me.OpnImporte.Size = New System.Drawing.Size(192, 16)
    Me.OpnImporte.TabIndex = 1
    Me.OpnImporte.TabStop = True
    Me.OpnImporte.Text = "&Importes ($) de productos"
    '
    'OpnCantidad
    '
    Me.OpnCantidad.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnCantidad.Location = New System.Drawing.Point(16, 24)
    Me.OpnCantidad.Name = "OpnCantidad"
    Me.OpnCantidad.Size = New System.Drawing.Size(192, 16)
    Me.OpnCantidad.TabIndex = 0
    Me.OpnCantidad.Text = "&Cantidades de productos"
    '
    'ListaComprobante
    '
    Me.ListaComprobante.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ListaComprobante.HorizontalScrollbar = True
    Me.ListaComprobante.Location = New System.Drawing.Point(432, 32)
    Me.ListaComprobante.Name = "ListaComprobante"
    Me.ListaComprobante.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaComprobante.Size = New System.Drawing.Size(190, 186)
    Me.ListaComprobante.Sorted = True
    Me.ListaComprobante.TabIndex = 180
    '
    'EqtComprobante
    '
    Me.EqtComprobante.AutoSize = True
    Me.EqtComprobante.Location = New System.Drawing.Point(432, 16)
    Me.EqtComprobante.Name = "EqtComprobante"
    Me.EqtComprobante.Size = New System.Drawing.Size(195, 13)
    Me.EqtComprobante.TabIndex = 179
    Me.EqtComprobante.Text = "Selección comprobantes de productos :"
    '
    'PrintDocumento
    '
    '
    'LRubro
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(736, 366)
    Me.Controls.Add(Me.ListaComprobante)
    Me.Controls.Add(Me.EqtComprobante)
    Me.Controls.Add(Me.EqtDesdeFecha)
    Me.Controls.Add(Me.EqtHastaFecha)
    Me.Controls.Add(Me.ChcDetalleProducto)
    Me.Controls.Add(Me.EqtRubro)
    Me.Controls.Add(Me.EqtProducto)
    Me.Controls.Add(Me.DisValor)
    Me.Controls.Add(Me.DiaHastaFecha)
    Me.Controls.Add(Me.DiaDesdeFecha)
    Me.Controls.Add(Me.ChcRubro)
    Me.Controls.Add(Me.ListaRubro)
    Me.Controls.Add(Me.ChcProducto)
    Me.Controls.Add(Me.ListaProducto)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LRubro"
    Me.Text = "Listado por rubros"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisValor.ResumeLayout(False)
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim InformacionImpresion As String
  Dim TotalRubroListado As Double

  Private Sub LRubro_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Icons
    SubIconVentana(Me, "01000")
    SubIconImprimir(Imagen1)
    ' Determinar fecha
    DiaDesdeFecha.Value = Today.Date.AddDays(-7)
  End Sub

  Private Sub LRubro_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(21).MenuItems(4).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub LRubro_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto")
      SubAbrirTblBD2("SELECT * FROM VProducto")
      SubAbrirTblBD4("SELECT * FROM VRubro ORDER BY NombreRubro")
      ' combinada comprobante de producto
      ListaComprobante.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        ListaComprobante.Items.Add(FTbl("NombreComprobanteProducto").ToString)
      Next
      ' combinada producto
      ListaProducto.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        ListaProducto.Items.Add(FTbl2("NombreProducto").ToString)
      Next
      ' combinada rubro
      ListaRubro.Items.Clear()
      For Ciclo = 0 To TTbl4.Rows.Count - 1
        Dim FTbl4 As DataRow = TTbl4.Rows(Ciclo)
        ListaRubro.Items.Add(FTbl4("NombreRubro").ToString)
      Next
      ' Seleccionar los comprobates de producto factura por defecto
      For Ciclo = 0 To ListaComprobante.Items.Count - 1
        If ListaComprobante.Items(Ciclo).ToString.ToLower.LastIndexOf("cliente") <> -1 Then ListaComprobante.SetSelected(Ciclo, True)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcProducto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcProducto.CheckedChanged
    'If CheckProducto.Checked Then
    'ListaProducto.Enabled = False
    'Else
    'ListaProducto.Enabled = True
    'End If
    ListaProducto.Enabled = ChcProducto.Checked
  End Sub

  Private Sub ChcRubro_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcRubro.CheckedChanged
    'If CheckRubro.Checked Then
    'ListaRubro.Enabled = False
    'Else
    'ListaRubro.Enabled = True
    'End If
    ListaRubro.Enabled = ChcRubro.Checked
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
      MessageBox.Show(ex.Message, _
                      CmtTituloMensaje, _
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Continuar As Boolean = True
    Dim CicloRubro As Int32
    Try
      ' inicialización
      InformacionImpresion = ""
      ' Saber si van o no todos los productos
      If (ListaRubro.SelectedItems.Count = 0 And Not ChcRubro.Checked) Or (ListaProducto.SelectedItems.Count = 0 And Not ChcProducto.Checked) Or ListaComprobante.SelectedItems.Count = 0 Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        Cursor = Cursors.WaitCursor
        TotalRubroListado = 0
        If ChcProducto.Checked Then
          ' Van todos los productos
          ' Diferenciar todos o no rubros
          If ChcRubro.Checked Then
            ' Van todos los rubros
            SubAbrirTblBD("SELECT * FROM VRubro")
            For CicloRubro = 0 To TTbl.Rows.Count - 1
              Dim FTbl As DataRow = TTbl.Rows(CicloRubro)
              ' Imprimir rubro
              SubImprimirTodoProducto(FTbl, Continuar)
              If Not Continuar Then Exit Sub
            Next
            ' Imprimir total de rubros de listado
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total rubros y productos seleccionados del listado : " & FormatNumber(TotalRubroListado, 2) & vbCrLf & vbTab
          Else
            ' Selección de rubros
            For CicloRubro = 0 To ListaRubro.SelectedItems.Count - 1
              ' Recorrer cada uno de los rubros seleccionados
              SubAbrirTblBD("SELECT * FROM VRubro WHERE NombreRubro = '" & ListaRubro.SelectedItems.Item(CicloRubro).ToString & "'")
              Dim FTbl As DataRow = TTbl.Rows(0)
              ' Imprimir rubro
              SubImprimirTodoProducto(FTbl, Continuar)
              If Not Continuar Then Exit Sub
            Next
            ' Imprimir total de rubros de listado
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total rubros y productos seleccionados del listado : " & FormatNumber(TotalRubroListado, 2) & vbCrLf & vbTab
          End If
        Else
          ' Selección de productos
          ' Diferenciar todos o no rubros
          If ChcRubro.Checked Then
            ' Van todos los rubros y selección de productos
            SubAbrirTblBD("SELECT * FROM VRubro")
            For CicloRubro = 0 To TTbl.Rows.Count - 1
              Dim FTbl As DataRow = TTbl.Rows(CicloRubro)
              ' Imprimir rubro
              SubImprimirSeleccionProducto(FTbl, Continuar)
              If Not Continuar Then Exit Sub
            Next
            ' Imprimir total de rubros de listado
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total rubros y productos seleccionados del listado : " & FormatNumber(TotalRubroListado, 2) & vbCrLf & vbTab
          Else
            ' Selección de rubros y productos
            For CicloRubro = 0 To ListaRubro.SelectedItems.Count - 1
              ' Recorrer cada uno de los rubros seleccionados
              SubAbrirTblBD("SELECT * FROM VRubro WHERE NombreRubro = '" & ListaRubro.SelectedItems.Item(CicloRubro).ToString & "'")
              Dim FTbl As DataRow = TTbl.Rows(0)
              ' Imprimir rubro
              SubImprimirSeleccionProducto(FTbl, Continuar)
              If Not Continuar Then Exit Sub
            Next
            ' Imprimir total de rubros de listado
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total rubros y productos seleccionados del listado : " & FormatNumber(TotalRubroListado, 2) & vbCrLf & vbTab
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
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    End Try
  End Sub

  Private Sub SubImprimirTodoProducto(ByVal FTblRubro As DataRow, ByRef Continuar As Boolean)
    Dim CicloProducto As Int32
    Dim CicloComprobante As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim CondicionComprobante As String
    Dim TotalRubro As Double
    Dim TotalImporte As Double
    Try
      ' inicialización
      TotalRubro = 0
      SubAbrirTblBD2("SELECT * FROM VProducto WHERE NombreRubro = '" & FTblRubro("NombreRubro").ToString & "' ORDER BY NombreProducto")
      ' Abrir la tabla de comprobantes con aquellos que tienen el producto seleccionado
      ' Impresión encabezado rubro
      InformacionImpresion += "Rubro : " & FTblRubro("NombreRubro").ToString & vbCrLf & vbTab
      InformacionImpresion += vbCrLf & vbTab
      For CicloProducto = 0 To TTbl2.Rows.Count - 1
        ' Establecer que comprobantes van según selección
        CondicionComprobante = ""
        For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
          If CondicionComprobante = "" Then
            CondicionComprobante = " AND (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
          Else
            CondicionComprobante += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
          End If
        Next
        CondicionComprobante += ") ORDER BY NombreComprobanteProducto, Fecha"
        ' Abrir tabla
        Dim FTbl2 As DataRow = TTbl2.Rows(CicloProducto)
        FechaDesde = DiaDesdeFecha.Value
        FechaHasta = DiaHastaFecha.Value
        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreProducto = '" & FTbl2("NombreProducto").ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
        For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
          Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
          ' Imprimir producto en caso que esté configurado
          If ChcDetalleProducto.Checked Then
            Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
            Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
            ' Si imprime producto
            If OpnImporte.Checked Then
              ' Imprimir importe
              TotalImporte = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt("PrecioSinImpuestos").ToString))
              InformacionImpresion += FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString & Space(2) & FTblRgt("NombreProducto").ToString & Space(62 - FTblRgt("NombreProducto").ToString.Length - FormatNumber(TotalImporte, 2).Length) & FormatNumber(TotalImporte, 2) & vbCrLf & vbTab
            Else
              ' Imprimir cantidad
              InformacionImpresion += FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString & Space(2) & FTblRgt("NombreProducto").ToString & Space(62 - FTblRgt("NombreProducto").ToString.Length - FormatNumber(FTblRgt("Cantidad").ToString, 2).Length) & FormatNumber(FTblRgt("Cantidad").ToString, 2) & vbCrLf & vbTab
            End If
          End If
          ' Hacer la sumatoria de cantidad o valor según corresponda
          If OpnImporte.Checked Then
            TotalRubro += TotalImporte
            TotalRubroListado += TotalImporte
          Else
            TotalRubro += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString))
            TotalRubroListado += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString))
          End If
        Next
      Next
      ' Impresión pie rubro
      InformacionImpresion += vbCrLf & vbTab
      ' Imprimir total cantidad o valor según corresponda
      If OpnImporte.Checked Then
        InformacionImpresion += "Total rubro : " & FTblRubro("NombreRubro").ToString & " en importe ($) : " & FormatNumber(TotalRubro, 2) & vbCrLf & vbTab
      Else
        InformacionImpresion += "Total rubro : " & FTblRubro("NombreRubro").ToString & " en cantidades : " & FormatNumber(TotalRubro, 2) & vbCrLf & vbTab
      End If
      InformacionImpresion += LineaImpresion & vbCrLf & vbTab
      InformacionImpresion += vbCrLf & vbTab
      InformacionImpresion += vbCrLf & vbTab
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Continuar = False
    End Try
  End Sub

  Private Sub SubImprimirSeleccionProducto(ByVal FTblRubro As DataRow, ByRef Continuar As Boolean)
    Dim CicloProducto As Int32
    Dim CicloComprobante As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim CondicionComprobante As String
    Dim TotalRubro As Double
    Dim TotalImporte As Double
    Try
      ' inicialización
      TotalRubro = 0
      ' Impresión encabezado rubro
      InformacionImpresion += "Rubro : " & FTblRubro("NombreRubro").ToString & vbCrLf & vbTab
      InformacionImpresion += vbCrLf & vbTab
      For CicloProducto = 0 To ListaProducto.SelectedItems.Count - 1
        ' Recorrer cada uno de los rubros seleccionados, con los productos seleccionados
        SubAbrirTblBD2("SELECT * FROM VProducto WHERE NombreRubro = '" & FTblRubro("NombreRubro").ToString & "' AND NombreProducto = '" & ListaProducto.SelectedItems.Item(CicloProducto).ToString & "'")
        ' Abrir la tabla de comprobantes con aquellos que tienen el producto seleccionado y comprobante
        ' Establecer que comprobantes van según selección
        CondicionComprobante = ""
        For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
          If CondicionComprobante = "" Then
            CondicionComprobante = " AND (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
          Else
            CondicionComprobante += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
          End If
        Next
        CondicionComprobante += ") ORDER BY NombreComprobanteProducto, Fecha"
        ' Abrir tabla
        ' ATENCION: LA COMBINACION RUBRO PRODUCTO PUEDE NO EXISTIR
        'Dim FTbl2 As DataRow = TTbl2.Rows(0)
        If TTbl2.Rows.Count <> 0 Then
          'If Not CBool(Err.Number) Then
          Dim FTbl2 As DataRow = TTbl2.Rows(0)
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreProducto = '" & FTbl2("NombreProducto").ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
          For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
            'If Not FnErrorADONET(Me) Then
            ' Imprimir producto en caso que esté configurado
            If ChcDetalleProducto.Checked Then
              Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
              ' Si imprime producto
              If OpnImporte.Checked Then
                ' Imprimir importe
                TotalImporte = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt("PrecioSinImpuestos").ToString))
                InformacionImpresion += FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString & Space(2) & FTblRgt("NombreProducto").ToString & Space(62 - FTblRgt("NombreProducto").ToString.Length - FormatNumber(TotalImporte, 2).Length) & FormatNumber(TotalImporte, 2) & vbCrLf & vbTab
              Else
                ' Imprimir cantidad
                InformacionImpresion += FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString & Space(2) & FTblRgt("NombreProducto").ToString & Space(62 - FTblRgt("NombreProducto").ToString.Length - FormatNumber(FTblRgt("Cantidad").ToString, 2).Length) & FormatNumber(FTblRgt("Cantidad").ToString, 2) & vbCrLf & vbTab
              End If
            End If
            'End If
            ' Hacer la sumatoria de cantidad o valor según corresponda
            If OpnImporte.Checked Then
              TotalRubro += TotalImporte
              TotalRubroListado += TotalImporte
            Else
              TotalRubro += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString))
              TotalRubroListado += Val(FnFormulaNumeroComaPorPunto(FTblRgt("Cantidad").ToString))
            End If
          Next
          'Else
          '' La combinación de producto y rubro no existe
          'Err.Clear()
        End If
      Next
      ' Impresión pie rubro
      InformacionImpresion += vbCrLf & vbTab
      ' Imprimir total cantidad o valor según corresponda
      If OpnImporte.Checked Then
        InformacionImpresion += "Total rubro : " & FTblRubro("NombreRubro").ToString & " en importe ($) : " & FormatNumber(TotalRubro, 2) & vbCrLf & vbTab
      Else
        InformacionImpresion += "Total rubro : " & FTblRubro("NombreRubro").ToString & " en cantidades : " & FormatNumber(TotalRubro, 2) & vbCrLf & vbTab
      End If
      InformacionImpresion += LineaImpresion & vbCrLf & vbTab
      InformacionImpresion += vbCrLf & vbTab
      InformacionImpresion += vbCrLf & vbTab
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Continuar = False
    End Try
  End Sub

    Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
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
                    e.Graphics.DrawString("Listado por rubros", font25, Brushes.Blue, 235, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    If OpnImporte.Checked Then
                        e.Graphics.DrawString("Período desde el " & FormatDateTime(DiaDesdeFecha.Value, DateFormat.ShortDate) & " hasta el " & FormatDateTime(DiaHastaFecha.Value, DateFormat.ShortDate) & " en importes", font8, Brushes.Black, 35, 135)
                    Else
                        e.Graphics.DrawString("Período desde el " & FormatDateTime(DiaDesdeFecha.Value, DateFormat.ShortDate) & " hasta el " & FormatDateTime(DiaHastaFecha.Value, DateFormat.ShortDate) & " en cantidades", font8, Brushes.Black, 35, 135)
                    End If
                    e.Graphics.DrawString("Fecha" & Space(7) & "Nombre comprobante       Nombre producto" & Space(35) & "Valor", font8, Brushes.Black, 35, 150)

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

    Private Sub LRubro_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
