Imports System.Drawing.Printing

Public Class LComprobanteDinero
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
    Friend WithEvents DisListado As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents EqtDisOrden As System.Windows.Forms.Label
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Friend WithEvents OpnOrdenFecha As System.Windows.Forms.RadioButton
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Friend WithEvents ChcRegistro As System.Windows.Forms.CheckBox
  Friend WithEvents OpnOrdenNumero As System.Windows.Forms.RadioButton
  Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents EqtProveedorClienteBancoES As System.Windows.Forms.Label
  Friend WithEvents ListaProveedorClienteBancoES As System.Windows.Forms.ListBox
  Friend WithEvents OpnOrdenClienteProveedorBancoES As System.Windows.Forms.RadioButton
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.DisListado = New System.Windows.Forms.GroupBox()
    Me.ChcRegistro = New System.Windows.Forms.CheckBox()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.GroupBox1 = New System.Windows.Forms.GroupBox()
    Me.OpnOrdenNumero = New System.Windows.Forms.RadioButton()
    Me.OpnOrdenFecha = New System.Windows.Forms.RadioButton()
    Me.OpnOrdenClienteProveedorBancoES = New System.Windows.Forms.RadioButton()
    Me.EqtDisOrden = New System.Windows.Forms.Label()
    Me.EqtProveedorClienteBancoES = New System.Windows.Forms.Label()
    Me.ListaProveedorClienteBancoES = New System.Windows.Forms.ListBox()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtDesdeFecha = New System.Windows.Forms.Label()
    Me.EqtHastaFecha = New System.Windows.Forms.Label()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.CmbComprobante = New System.Windows.Forms.ComboBox()
    Me.EqtComprobante = New System.Windows.Forms.Label()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    Me.DisListado.SuspendLayout()
    Me.DisComentario.SuspendLayout()
    Me.GroupBox1.SuspendLayout()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'DisListado
    '
    Me.DisListado.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisListado.Controls.Add(Me.ChcRegistro)
    Me.DisListado.Controls.Add(Me.DisComentario)
    Me.DisListado.Controls.Add(Me.GroupBox1)
    Me.DisListado.Controls.Add(Me.EqtProveedorClienteBancoES)
    Me.DisListado.Controls.Add(Me.ListaProveedorClienteBancoES)
    Me.DisListado.Controls.Add(Me.DiaHastaFecha)
    Me.DisListado.Controls.Add(Me.EqtDesdeFecha)
    Me.DisListado.Controls.Add(Me.EqtHastaFecha)
    Me.DisListado.Controls.Add(Me.DiaDesdeFecha)
    Me.DisListado.Controls.Add(Me.CmbComprobante)
    Me.DisListado.Controls.Add(Me.EqtComprobante)
    Me.DisListado.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisListado.Location = New System.Drawing.Point(8, 8)
    Me.DisListado.Name = "DisListado"
    Me.DisListado.Size = New System.Drawing.Size(440, 408)
    Me.DisListado.TabIndex = 30
    Me.DisListado.TabStop = False
    Me.DisListado.Text = "Selección de datos del listado"
    '
    'ChcRegistro
    '
    Me.ChcRegistro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcRegistro.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcRegistro.Location = New System.Drawing.Point(24, 384)
    Me.ChcRegistro.Name = "ChcRegistro"
    Me.ChcRegistro.Size = New System.Drawing.Size(256, 16)
    Me.ChcRegistro.TabIndex = 4
    Me.ChcRegistro.Text = "&Todos los conjuntos de datos"
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(304, 248)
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
    Me.GroupBox1.Controls.Add(Me.OpnOrdenNumero)
    Me.GroupBox1.Controls.Add(Me.OpnOrdenFecha)
    Me.GroupBox1.Controls.Add(Me.OpnOrdenClienteProveedorBancoES)
    Me.GroupBox1.Controls.Add(Me.EqtDisOrden)
    Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.GroupBox1.Location = New System.Drawing.Point(304, 136)
    Me.GroupBox1.Name = "GroupBox1"
    Me.GroupBox1.Size = New System.Drawing.Size(120, 96)
    Me.GroupBox1.TabIndex = 32
    Me.GroupBox1.TabStop = False
    '
    'OpnOrdenNumero
    '
    Me.OpnOrdenNumero.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OpnOrdenNumero.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnOrdenNumero.Location = New System.Drawing.Point(8, 72)
    Me.OpnOrdenNumero.Name = "OpnOrdenNumero"
    Me.OpnOrdenNumero.Size = New System.Drawing.Size(104, 16)
    Me.OpnOrdenNumero.TabIndex = 7
    Me.OpnOrdenNumero.Text = "&Número"
    '
    'OpnOrdenFecha
    '
    Me.OpnOrdenFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OpnOrdenFecha.Checked = True
    Me.OpnOrdenFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnOrdenFecha.Location = New System.Drawing.Point(8, 48)
    Me.OpnOrdenFecha.Name = "OpnOrdenFecha"
    Me.OpnOrdenFecha.Size = New System.Drawing.Size(104, 16)
    Me.OpnOrdenFecha.TabIndex = 6
    Me.OpnOrdenFecha.TabStop = True
    Me.OpnOrdenFecha.Text = "&Fecha"
    '
    'OpnOrdenClienteProveedorBancoES
    '
    Me.OpnOrdenClienteProveedorBancoES.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OpnOrdenClienteProveedorBancoES.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnOrdenClienteProveedorBancoES.Location = New System.Drawing.Point(8, 24)
    Me.OpnOrdenClienteProveedorBancoES.Name = "OpnOrdenClienteProveedorBancoES"
    Me.OpnOrdenClienteProveedorBancoES.Size = New System.Drawing.Size(104, 16)
    Me.OpnOrdenClienteProveedorBancoES.TabIndex = 5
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
    'EqtProveedorClienteBancoES
    '
    Me.EqtProveedorClienteBancoES.AutoSize = True
    Me.EqtProveedorClienteBancoES.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtProveedorClienteBancoES.Location = New System.Drawing.Point(24, 128)
    Me.EqtProveedorClienteBancoES.Name = "EqtProveedorClienteBancoES"
    Me.EqtProveedorClienteBancoES.Size = New System.Drawing.Size(0, 13)
    Me.EqtProveedorClienteBancoES.TabIndex = 31
    '
    'ListaProveedorClienteBancoES
    '
    Me.ListaProveedorClienteBancoES.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaProveedorClienteBancoES.HorizontalScrollbar = True
    Me.ListaProveedorClienteBancoES.Location = New System.Drawing.Point(16, 144)
    Me.ListaProveedorClienteBancoES.Name = "ListaProveedorClienteBancoES"
    Me.ListaProveedorClienteBancoES.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaProveedorClienteBancoES.Size = New System.Drawing.Size(272, 225)
    Me.ListaProveedorClienteBancoES.Sorted = True
    Me.ListaProveedorClienteBancoES.TabIndex = 3
    '
    'DiaHastaFecha
    '
    Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaHastaFecha.Location = New System.Drawing.Point(160, 96)
    Me.DiaHastaFecha.Name = "DiaHastaFecha"
    Me.DiaHastaFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaHastaFecha.TabIndex = 2
    '
    'EqtDesdeFecha
    '
    Me.EqtDesdeFecha.AutoSize = True
    Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 64)
    Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
    Me.EqtDesdeFecha.Size = New System.Drawing.Size(85, 13)
    Me.EqtDesdeFecha.TabIndex = 28
    Me.EqtDesdeFecha.Text = "Desde la fecha :"
    '
    'EqtHastaFecha
    '
    Me.EqtHastaFecha.AutoSize = True
    Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 96)
    Me.EqtHastaFecha.Name = "EqtHastaFecha"
    Me.EqtHastaFecha.Size = New System.Drawing.Size(82, 13)
    Me.EqtHastaFecha.TabIndex = 27
    Me.EqtHastaFecha.Text = "Hasta la fecha :"
    '
    'DiaDesdeFecha
    '
    Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaDesdeFecha.Location = New System.Drawing.Point(160, 64)
    Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
    Me.DiaDesdeFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaDesdeFecha.TabIndex = 1
    '
    'CmbComprobante
    '
    Me.CmbComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbComprobante.Location = New System.Drawing.Point(160, 24)
    Me.CmbComprobante.Name = "CmbComprobante"
    Me.CmbComprobante.Size = New System.Drawing.Size(264, 21)
    Me.CmbComprobante.Sorted = True
    Me.CmbComprobante.TabIndex = 0
    '
    'EqtComprobante
    '
    Me.EqtComprobante.AutoSize = True
    Me.EqtComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtComprobante.Location = New System.Drawing.Point(16, 24)
    Me.EqtComprobante.Name = "EqtComprobante"
    Me.EqtComprobante.Size = New System.Drawing.Size(123, 13)
    Me.EqtComprobante.TabIndex = 24
    Me.EqtComprobante.Text = "Comprobante de dinero :"
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(456, 56)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 8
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
    Me.BtnImprimir.Location = New System.Drawing.Point(456, 72)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 9
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(488, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 28
    Me.Imagen1.TabStop = False
    '
    'PrintDocumento
    '
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(464, 96)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 160
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'LComprobanteDinero
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(568, 436)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisListado)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LComprobanteDinero"
    Me.Text = "Listado de comprobantes de dinero"
    Me.DisListado.ResumeLayout(False)
    Me.DisListado.PerformLayout()
    Me.DisComentario.ResumeLayout(False)
    Me.GroupBox1.ResumeLayout(False)
    Me.GroupBox1.PerformLayout()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)

  End Sub

#End Region

  Dim SeleccionComprobanteDinero As String
  Dim CambioInterno As Boolean
  Dim InformacionImpresion As String

  Private Sub LComprobanteDinero_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Iconos
    SubIconVentana(Me, "Files")
    SubIconImprimir(Imagen1)
    ' Manejo de datos combinada
    CambioInterno = False
    SeleccionComprobanteDinero = ""
    DiaDesdeFecha.Value = Today.Date.AddDays(-7)
  End Sub

  Private Sub LComprobanteDinero_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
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
      MessageBox.Show(ex.Message, _
                      CmtTituloMensaje, _
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Ciclo As Int32
    Dim CicloClienteProveedorBancoES As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim CriterioOrden As String
    Dim OrdenPor As String
    Dim ClienteProveedorBancoESActual As String = ""
    Dim TotalComprobante As Double = 0
    Try
      If CmbComprobante.Text = "" Or DiaDesdeFecha.Value = Nothing Or DiaHastaFecha.Value = Nothing Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        Cursor = Cursors.WaitCursor
        ' valores a caja de texto
        InformacionImpresion = ""
        ' Diferenciar por tipo de órden
        If OpnOrdenClienteProveedorBancoES.Checked Then
          CriterioOrden = "ClienteProveedorBancoES"
          OrdenPor = "Cliente/Proveedor/Banco/Entrada-Salida"
        ElseIf OpnOrdenFecha.Checked Then
          CriterioOrden = "Fecha"
          OrdenPor = "Fecha"
        Else
          CriterioOrden = "NumeroComprobante"
          OrdenPor = "Número de comprobante"
        End If
        ' Saber que modo de selección está elegido
        If ChcRegistro.Checked Or ListaProveedorClienteBancoES.SelectedItems.Count = 0 Then
          ' Abrir tabla
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY " & CriterioOrden & ", Fecha")
          Dim FTblRgt As DataRow = TTblRgt.Rows(0)
          ' Imprimir tipo de comprobante
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += "Tipo comprobante de dinero : " & FTblRgt("NombreComprobanteDinero").ToString & " Ordenado por : " & OrdenPor & vbCrLf & vbTab
          InformacionImpresion += "Opereción en cartera del primer registro : " & FTblRgt("OperacionEnCartera").ToString & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          ' Diferenciar entre órden por Cliente/Proveedor/Banco/ES y el resto
          If OpnOrdenClienteProveedorBancoES.Checked Then
            ' Agrupar por cliente proveedor o banco
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
              Dim FTblRgtB As DataRow = TTblRgt.Rows(Ciclo)
              If ClienteProveedorBancoESActual <> FTblRgtB("ClienteProveedorBancoES").ToString Then
                InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                InformacionImpresion += "Cliente/Proveedor/Banco/Entrada-Salida : " & FTblRgtB("ClienteProveedorBancoES").ToString & vbCrLf & vbTab
                InformacionImpresion += vbCrLf & vbTab
              End If
              Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
              InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(72 - FormatNumber(FTblRgtB("ImporteTotal").ToString, 2).Length) & FormatNumber(FTblRgtB("ImporteTotal").ToString, 2) & vbCrLf & vbTab
              ' Sumer a total comprobante
              ' ATENCION: AQUI NO TENER EN CUENTA DEBITO O CREDITO YA QUE EN TEORIA TODOS LOS COMPROBANTES SON IGUALES
              TotalComprobante += Val(FnFormulaNumeroComaPorPunto(FTblRgtB("ImporteTotal").ToString))
              ' Actualizar Cliente/Proveedor/Banco
              ClienteProveedorBancoESActual = FTblRgtB("ClienteProveedorBancoES").ToString
            Next
            ' Imprimir total comprobante
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total comprobante seleccionado : " & FormatNumber(TotalComprobante, 2) & vbCrLf & vbTab
          Else
            ' Imprimer listado ordenado
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
              Dim FTblRgtB As DataRow = TTblRgt.Rows(Ciclo)
              Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
              InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(52 - Len(FTblRgtB("ClienteProveedorBancoES").ToString)) & FTblRgtB("ClienteProveedorBancoES").ToString & Space(20 - FormatNumber(FTblRgtB("ImporteTotal").ToString, 2).Length) & FormatNumber(FTblRgtB("ImporteTotal").ToString, 2) & vbCrLf & vbTab
              ' Sumer a total comprobante
              ' ATENCION: AQUI NO TENER EN CUENTA DEBITO O CREDITO YA QUE EN TEORIA TODOS LOS COMPROBANTES SON IGUALES
              TotalComprobante += Val(FnFormulaNumeroComaPorPunto(FTblRgtB("ImporteTotal").ToString))
            Next
            ' Imprimir total comprobante
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total comprobante seleccionado : " & FormatNumber(TotalComprobante, 2) & vbCrLf & vbTab
          End If
        Else
          ' Selección por control lista
          ' Imprimir tipo de comprobante
          SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY " & CriterioOrden & ", Fecha")
          Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += "Tipo comprobante de dinero : " & CmbComprobante.Text & " Ordenado por : " & OrdenPor & vbCrLf & vbTab
          'InformacionImpresion += "Operación en cartera del primer registro : " & FTblRgt2("OperacionEnCartera").ToString & vbCrLf & vbTab
          For Ciclo = 0 To ListaProveedorClienteBancoES.SelectedItems.Count - 1
            FechaDesde = DiaDesdeFecha.Value
            FechaHasta = DiaHastaFecha.Value
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND ClienteProveedorBancoES = '" & ListaProveedorClienteBancoES.SelectedItems.Item(Ciclo).ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY " & CriterioOrden & ", Fecha")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Cliente/Proveedor/Banco/Entrada-Salida : " & FTblRgt("ClienteProveedorBancoES").ToString & vbCrLf & vbTab
            InformacionImpresion += vbCrLf & vbTab
            For CicloClienteProveedorBancoES = 0 To TTblRgt.Rows.Count - 1
              Dim FTblRgtB As DataRow = TTblRgt.Rows(CicloClienteProveedorBancoES)
              ' datos de impresión
              Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
              InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(72 - FormatNumber(FTblRgtB("ImporteTotal").ToString, 2).Length) & FormatNumber(FTblRgtB("ImporteTotal").ToString, 2) & vbCrLf & vbTab
              ' Sumer a total comprobante
              ' ATENCION: AQUI NO TENER EN CUENTA DEBITO O CREDITO YA QUE EN TEORIA TODOS LOS COMPROBANTES SON IGUALES
              TotalComprobante += Val(FnFormulaNumeroComaPorPunto(FTblRgtB("ImporteTotal").ToString))
            Next
            ' Imprimir total comprobante
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total comprobante seleccionado : " & FormatNumber(TotalComprobante, 2) & vbCrLf & vbTab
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

  Private Sub LComprobanteDinero_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero")
      ' combinada comprobante de dinero
      CmbComprobante.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbComprobante.Items.Add(FTbl("NombreComprobanteDinero").ToString)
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

  Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
    Dim Ciclo As Int32
    Try
      ' clientes o proveedores según el caso
      If CmbComprobante.Text <> "" And Not CambioInterno Then
        SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        If FTbl("MovimientoConCartera").ToString = "Cliente" Then
          EqtProveedorClienteBancoES.Text = "Cliente"
          OpnOrdenClienteProveedorBancoES.Text = "Cliente"
          ' clientes
          SubAbrirTblBD2("SELECT * FROM VCliente")
          ' combinada cliente
          ListaProveedorClienteBancoES.Items.Clear()
          For Ciclo = 0 To TTbl2.Rows.Count - 1
            Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
            ListaProveedorClienteBancoES.Items.Add(FTbl2("NombreCliente").ToString)
          Next
        ElseIf FTbl("MovimientoConCartera").ToString = "Proveedor" Then
          EqtProveedorClienteBancoES.Text = "Proveedor"
          OpnOrdenClienteProveedorBancoES.Text = "Proveedor"
          ' proveedor
          SubAbrirTblBD2("SELECT * FROM VProveedor")
          ' combinada proveedor
          ListaProveedorClienteBancoES.Items.Clear()
          For Ciclo = 0 To TTbl2.Rows.Count - 1
            Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
            If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then ListaProveedorClienteBancoES.Items.Add(FTbl2("NombreProveedor").ToString)
          Next
        ElseIf FTbl("MovimientoConCartera").ToString = "Banco" Then
          EqtProveedorClienteBancoES.Text = "Banco"
          OpnOrdenClienteProveedorBancoES.Text = "Banco"
          ' bancos
          SubAbrirTblBD2("SELECT * FROM VBanco")
          ' combinada banco
          ListaProveedorClienteBancoES.Items.Clear()
          For Ciclo = 0 To TTbl2.Rows.Count - 1
            Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
            ListaProveedorClienteBancoES.Items.Add(FTbl2("NombreBanco").ToString)
          Next
        Else
          EqtProveedorClienteBancoES.Text = "Entrada/Salida"
          OpnOrdenClienteProveedorBancoES.Text = "Entrada/Salida"
          ListaProveedorClienteBancoES.Items.Clear()
          ListaProveedorClienteBancoES.Enabled = False
        End If
      End If
      ' Indicar selección
      SeleccionComprobanteDinero = CmbComprobante.Text
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub LComprobanteDinero_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(8).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcRegistro_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcRegistro.CheckedChanged
    If ChcRegistro.Checked Then
      ListaProveedorClienteBancoES.Enabled = False
      ListaProveedorClienteBancoES.SelectedIndex = -1
    Else
      ListaProveedorClienteBancoES.Enabled = True
    End If
  End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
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
                    e.Graphics.DrawString("Listado de comprobantes de dinero", font25, Brushes.Blue, 200, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    If OpnOrdenClienteProveedorBancoES.Checked Then
                        e.Graphics.DrawString("     Fecha       Número" & Space(68) & "Total", font8, Brushes.Black, 35, 135)
                    Else
                        e.Graphics.DrawString("     Fecha       Número                Cliente/Proveedor/Banco/Salida-Entrada              Total", font8, Brushes.Black, 35, 135)
                    End If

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

    Private Sub ListaProveedorClienteBancoES_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListaProveedorClienteBancoES.SelectedIndexChanged
        If ListaProveedorClienteBancoES.SelectedItems.Count = 0 Then
            OpnOrdenFecha.Enabled = True
            OpnOrdenNumero.Enabled = True
        Else
            OpnOrdenFecha.Enabled = False
            OpnOrdenNumero.Enabled = False
            OpnOrdenClienteProveedorBancoES.Checked = True
        End If
    End Sub

End Class
