Imports System.Drawing.Printing

Public Class LComprobanteProducto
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
    Friend WithEvents DisListado As System.Windows.Forms.GroupBox
    Friend WithEvents EqtProveedorCliente As System.Windows.Forms.Label
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents EqtDisOrden As System.Windows.Forms.Label
    Friend WithEvents OpnOrdenFecha As System.Windows.Forms.RadioButton
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Friend WithEvents ChcRegistro As System.Windows.Forms.CheckBox
  Friend WithEvents OpnOrdenNumero As System.Windows.Forms.RadioButton
  Friend WithEvents OpnOrdenClienteProveedor As System.Windows.Forms.RadioButton
  Friend WithEvents ListaProveedorCliente As System.Windows.Forms.ListBox
  Friend WithEvents CheckProducto As System.Windows.Forms.CheckBox
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Friend WithEvents ListaCP As System.Windows.Forms.ListBox
  Friend WithEvents OpnCPCliente As System.Windows.Forms.RadioButton
  Friend WithEvents OPcionCPProveedor As System.Windows.Forms.RadioButton
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.DisListado = New System.Windows.Forms.GroupBox()
    Me.OPcionCPProveedor = New System.Windows.Forms.RadioButton()
    Me.OpnCPCliente = New System.Windows.Forms.RadioButton()
    Me.ListaCP = New System.Windows.Forms.ListBox()
    Me.CheckProducto = New System.Windows.Forms.CheckBox()
    Me.ChcRegistro = New System.Windows.Forms.CheckBox()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.GroupBox1 = New System.Windows.Forms.GroupBox()
    Me.OpnOrdenNumero = New System.Windows.Forms.RadioButton()
    Me.OpnOrdenFecha = New System.Windows.Forms.RadioButton()
    Me.OpnOrdenClienteProveedor = New System.Windows.Forms.RadioButton()
    Me.EqtDisOrden = New System.Windows.Forms.Label()
    Me.EqtProveedorCliente = New System.Windows.Forms.Label()
    Me.ListaProveedorCliente = New System.Windows.Forms.ListBox()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtDesdeFecha = New System.Windows.Forms.Label()
    Me.EqtHastaFecha = New System.Windows.Forms.Label()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisListado.SuspendLayout()
    Me.DisComentario.SuspendLayout()
    Me.GroupBox1.SuspendLayout()
    Me.SuspendLayout()
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(456, 56)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 14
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
    Me.BtnImprimir.TabIndex = 13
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
    Me.Imagen1.TabIndex = 16
    Me.Imagen1.TabStop = False
    '
    'DisListado
    '
    Me.DisListado.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisListado.Controls.Add(Me.OPcionCPProveedor)
    Me.DisListado.Controls.Add(Me.OpnCPCliente)
    Me.DisListado.Controls.Add(Me.ListaCP)
    Me.DisListado.Controls.Add(Me.CheckProducto)
    Me.DisListado.Controls.Add(Me.ChcRegistro)
    Me.DisListado.Controls.Add(Me.DisComentario)
    Me.DisListado.Controls.Add(Me.GroupBox1)
    Me.DisListado.Controls.Add(Me.EqtProveedorCliente)
    Me.DisListado.Controls.Add(Me.ListaProveedorCliente)
    Me.DisListado.Controls.Add(Me.DiaHastaFecha)
    Me.DisListado.Controls.Add(Me.EqtDesdeFecha)
    Me.DisListado.Controls.Add(Me.EqtHastaFecha)
    Me.DisListado.Controls.Add(Me.DiaDesdeFecha)
    Me.DisListado.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisListado.Location = New System.Drawing.Point(8, 16)
    Me.DisListado.Name = "DisListado"
    Me.DisListado.Size = New System.Drawing.Size(440, 408)
    Me.DisListado.TabIndex = 24
    Me.DisListado.TabStop = False
    Me.DisListado.Text = "Selección de datos del listado"
    '
    'OPcionCPProveedor
    '
    Me.OPcionCPProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OPcionCPProveedor.Location = New System.Drawing.Point(152, 88)
    Me.OPcionCPProveedor.Name = "OPcionCPProveedor"
    Me.OPcionCPProveedor.Size = New System.Drawing.Size(136, 16)
    Me.OPcionCPProveedor.TabIndex = 161
    Me.OPcionCPProveedor.Text = "CP con proveedores"
    '
    'OpnCPCliente
    '
    Me.OpnCPCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnCPCliente.Location = New System.Drawing.Point(16, 88)
    Me.OpnCPCliente.Name = "OpnCPCliente"
    Me.OpnCPCliente.Size = New System.Drawing.Size(112, 16)
    Me.OpnCPCliente.TabIndex = 160
    Me.OpnCPCliente.Text = "CP con clientes"
    '
    'ListaCP
    '
    Me.ListaCP.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaCP.HorizontalScrollbar = True
    Me.ListaCP.Location = New System.Drawing.Point(16, 112)
    Me.ListaCP.Name = "ListaCP"
    Me.ListaCP.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaCP.Size = New System.Drawing.Size(272, 108)
    Me.ListaCP.TabIndex = 159
    '
    'CheckProducto
    '
    Me.CheckProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CheckProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.CheckProducto.Location = New System.Drawing.Point(304, 240)
    Me.CheckProducto.Name = "CheckProducto"
    Me.CheckProducto.Size = New System.Drawing.Size(120, 16)
    Me.CheckProducto.TabIndex = 158
    Me.CheckProducto.Text = "&Detallar productos"
    '
    'ChcRegistro
    '
    Me.ChcRegistro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcRegistro.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcRegistro.Location = New System.Drawing.Point(24, 384)
    Me.ChcRegistro.Name = "ChcRegistro"
    Me.ChcRegistro.Size = New System.Drawing.Size(256, 16)
    Me.ChcRegistro.TabIndex = 157
    Me.ChcRegistro.Text = "&Todos los conjuntos de datos"
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(304, 264)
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
    Me.GroupBox1.Controls.Add(Me.OpnOrdenClienteProveedor)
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
    Me.OpnOrdenNumero.TabIndex = 6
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
    Me.OpnOrdenFecha.TabIndex = 5
    Me.OpnOrdenFecha.TabStop = True
    Me.OpnOrdenFecha.Text = "&Fecha"
    '
    'OpnOrdenClienteProveedor
    '
    Me.OpnOrdenClienteProveedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OpnOrdenClienteProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.OpnOrdenClienteProveedor.Location = New System.Drawing.Point(8, 24)
    Me.OpnOrdenClienteProveedor.Name = "OpnOrdenClienteProveedor"
    Me.OpnOrdenClienteProveedor.Size = New System.Drawing.Size(104, 16)
    Me.OpnOrdenClienteProveedor.TabIndex = 4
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
    'EqtProveedorCliente
    '
    Me.EqtProveedorCliente.AutoSize = True
    Me.EqtProveedorCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtProveedorCliente.Location = New System.Drawing.Point(24, 232)
    Me.EqtProveedorCliente.Name = "EqtProveedorCliente"
    Me.EqtProveedorCliente.Size = New System.Drawing.Size(0, 13)
    Me.EqtProveedorCliente.TabIndex = 31
    '
    'ListaProveedorCliente
    '
    Me.ListaProveedorCliente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaProveedorCliente.HorizontalScrollbar = True
    Me.ListaProveedorCliente.Location = New System.Drawing.Point(16, 248)
    Me.ListaProveedorCliente.Name = "ListaProveedorCliente"
    Me.ListaProveedorCliente.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaProveedorCliente.Size = New System.Drawing.Size(272, 121)
    Me.ListaProveedorCliente.TabIndex = 30
    '
    'DiaHastaFecha
    '
    Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaHastaFecha.Location = New System.Drawing.Point(136, 56)
    Me.DiaHastaFecha.Name = "DiaHastaFecha"
    Me.DiaHastaFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaHastaFecha.TabIndex = 29
    '
    'EqtDesdeFecha
    '
    Me.EqtDesdeFecha.AutoSize = True
    Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 24)
    Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
    Me.EqtDesdeFecha.Size = New System.Drawing.Size(85, 13)
    Me.EqtDesdeFecha.TabIndex = 28
    Me.EqtDesdeFecha.Text = "Desde la fecha :"
    '
    'EqtHastaFecha
    '
    Me.EqtHastaFecha.AutoSize = True
    Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 56)
    Me.EqtHastaFecha.Name = "EqtHastaFecha"
    Me.EqtHastaFecha.Size = New System.Drawing.Size(82, 13)
    Me.EqtHastaFecha.TabIndex = 27
    Me.EqtHastaFecha.Text = "Hasta la fecha :"
    '
    'DiaDesdeFecha
    '
    Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaDesdeFecha.Location = New System.Drawing.Point(136, 24)
    Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
    Me.DiaDesdeFecha.Size = New System.Drawing.Size(208, 20)
    Me.DiaDesdeFecha.TabIndex = 26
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
    Me.ChcPrevisualizar.TabIndex = 159
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'LComprobanteProducto
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(570, 438)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisListado)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LComprobanteProducto"
    Me.Text = "Listados de comprobantes de productos"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisListado.ResumeLayout(False)
    Me.DisListado.PerformLayout()
    Me.DisComentario.ResumeLayout(False)
    Me.GroupBox1.ResumeLayout(False)
    Me.GroupBox1.PerformLayout()
    Me.ResumeLayout(False)

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LComprobanteProducto_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Icono ventana
    SubIconVentana(Me, "Files")
    SubIconImprimir(Imagen1)
    ' Manejo de datos combinada
    DiaDesdeFecha.Value = Today.Date.AddDays(-7)
  End Sub

  Private Sub LComprobanteProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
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
    Dim CicloComprobante As Int32
    Dim CicloClienteProveedor As Int32
    Dim FechaDesde As Date
    Dim FechaHasta As Date
    Dim CriterioOrden As String
    Dim OrdenPor As String
    Dim ClienteProveedorBancoESActual As String = ""
    Dim ValorComprobante As Double
    Dim TotalComprobante As Double = 0
    Dim CondicionComprobante As String
    Dim CondicionComprobanteLista As String = ""
    Try
      If ListaCP.Text = "" Or DiaDesdeFecha.Value = Nothing Or DiaHastaFecha.Value = Nothing Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        Cursor = Cursors.WaitCursor
        ' valores a caja de texto
        InformacionImpresion = ""
        ' Diferenciar por tipo de órden
        If OpnOrdenClienteProveedor.Checked Then
          CriterioOrden = "ClienteProveedor"
          OrdenPor = "Cliente/Proveedor"
        ElseIf OpnOrdenFecha.Checked Then
          CriterioOrden = "Fecha"
          OrdenPor = "Fecha"
        Else
          CriterioOrden = "PtoVtaComprobante, NumeroComprobante"
          OrdenPor = "Número de comprobante"
        End If
        ' Generar condición de CP
        CondicionComprobante = ""
        ' Calcular comprobantes de producto venta
        For CicloComprobante = 0 To ListaCP.SelectedItems.Count - 1
          If CondicionComprobante = "" Then
            CondicionComprobante = " AND (NombreComprobanteProducto = '" & ListaCP.SelectedItems(CicloComprobante).ToString & "'"
          Else
            CondicionComprobante += " OR NombreComprobanteProducto = '" & ListaCP.SelectedItems(CicloComprobante).ToString & "'"
          End If
        Next
        CondicionComprobante += ") ORDER BY " & CriterioOrden & ", Fecha"
        ' Saber que modo de selección está elegido
        If ChcRegistro.Checked Or ListaProveedorCliente.SelectedItems.Count = 0 Then
          ' Abrir tabla
          ' ATENCION: 02/06/2008 EXISTEN PROBLEMAS DE FECHAS MODO NORTEAMERICANO Y ARGENTINO: HECHO
          ' Inicializacion
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          ' Sentencia SQL
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
          Dim FTblRgt As DataRow = TTblRgt.Rows(0)
          ' Imprimir tipo de comprobante
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          For CicloComprobante = 0 To ListaCP.SelectedItems.Count - 1
            CondicionComprobanteLista += ListaCP.SelectedItems(CicloComprobante).ToString & Space(2)
          Next
          InformacionImpresion += "Tipo comprobantes de producto : " & FTblRgt("NombreComprobanteProducto").ToString & " Ordenado por : " & OrdenPor & vbCrLf & vbTab
          InformacionImpresion += "Deducción cta. cte. primer comprobante : " & FTblRgt("DeduccionCtaCte").ToString & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          ' Diferenciar entre órden por Cliente/Proveedor/Banco/ES y el resto
          If OpnOrdenClienteProveedor.Checked Then
            ' Agrupar por cliente proveedor o banco
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
              Dim FTblRgtB As DataRow = TTblRgt.Rows(Ciclo)
              If ClienteProveedorBancoESActual <> FTblRgtB("ClienteProveedor").ToString Then
                InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                InformacionImpresion += "Cliente/Proveedor : " & FTblRgtB("ClienteProveedor").ToString & vbCrLf & vbTab
                InformacionImpresion += vbCrLf & vbTab
              End If
              ' ATENCION: 10/11/2008 DESDE AHORA PUEDEN SER VARIOS COMPROBANTES POR LO TANTO TENER EN CUETNA CREDITO Y DEBITO
              If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                ValorComprobante = Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString))
              Else
                ValorComprobante = -Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString))
              End If
              Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
              InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgtB("Referencia").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(72 - FormatNumber(FTblRgtB("Total").ToString, 2).Length) & FormatNumber(ValorComprobante, 2) & vbCrLf & vbTab
              ' Sumar el total comprobante
              ' ATENCION: AQUI NO TENER EN CUENTA DEBITO O CREDITO YA QUE EN TEORIA TODOS LOS COMPROBANTES SON IGUALES
              ' ATENCION: 10/11/2008 DESDE AHORA PUEDEN SER VARIOS COMPROBANTES POR LO TANTO TENER EN CUETNA CREDITO Y DEBITO
              ' ATENCION: SE TUVO EN CUENTA EN VALORCOMPROBANTE
              TotalComprobante += ValorComprobante
              ' Saber si van los detalles de producto
              If CheckProducto.Checked Then SubImprimirProducto(FTblRgt("NombreComprobanteProducto").ToString, FTblRgtB("PtoVtaComprobante").ToString, FTblRgtB("NumeroComprobante").ToString, FTblRgtB("ClienteProveedor").ToString)
              ' Actualizar Cliente/Proveedor
              ClienteProveedorBancoESActual = FTblRgtB("ClienteProveedor").ToString
            Next
            ' Imprimir total comprobante
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total comprobante seleccionado : " & FormatNumber(TotalComprobante, 2) & vbCrLf & vbTab
          Else
            ' Imprimer listado ordenado
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
              Dim FTblRgtB As DataRow = TTblRgt.Rows(Ciclo)
              ' ATENCION: 10/11/2008 DESDE AHORA PUEDEN SER VARIOS COMPROBANTES POR LO TANTO TENER EN CUETNA CREDITO Y DEBITO
              If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                ValorComprobante = Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString))
              Else
                ValorComprobante = -Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString))
              End If
              Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
              InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgtB("Referencia").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(2) & FTblRgtB("ClienteProveedor").ToString & Space(72 - Len(FTblRgtB("ClienteProveedor").ToString) - FormatNumber(FTblRgtB("Total").ToString, 2).Length) & FormatNumber(ValorComprobante, 2) & vbCrLf & vbTab
              ' Sumar el total comprobante
              ' ATENCION: AQUI NO TENER EN CUENTA DEBITO O CREDITO YA QUE EN TEORIA TODOS LOS COMPROBANTES SON IGUALES
              ' ATENCION: 10/11/2008 DESDE AHORA PUEDEN SER VARIOS COMPROBANTES POR LO TANTO TENER EN CUETNA CREDITO Y DEBITO
              ' ATENCION: SE TUVO EN CUENTA EN VALORCOMPROBANTE
              TotalComprobante += ValorComprobante
              ' Saber si van los detalles de producto
              If CheckProducto.Checked Then SubImprimirProducto(FTblRgt("NombreComprobanteProducto").ToString, FTblRgtB("PtoVtaComprobante").ToString, FTblRgtB("NumeroComprobante").ToString, FTblRgtB("ClienteProveedor").ToString)
            Next
            ' Imprimir total comprobante
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Total comprobante seleccionado : " & FormatNumber(TotalComprobante, 2) & vbCrLf & vbTab
          End If
        Else
          ' Selección por control lista
          ' Imprimir tipo de comprobante
          ' ATENCION: LOS COMPROBANTES SELECCIONADOS DIFIEREN DE FECHA Y CLEITNE Y PROVEEDOR: NO HACERLO
          'SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY " & CriterioOrden & ", Fecha")
          'Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          'InformacionImpresion += "Tipo comprobante de producto : " & CmbComprobante.Text & " Ordenado por : " & OrdenPor & vbCrLf & vbTab
          'InformacionImpresion += "Deducción cta. cte. primer comprobante : " & FTblRgt4("DeduccionCtaCte").ToString & vbCrLf & vbTab
          For Ciclo = 0 To ListaProveedorCliente.SelectedItems.Count - 1
            FechaDesde = DiaDesdeFecha.Value
            FechaHasta = DiaHastaFecha.Value
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE ClienteProveedor = '" & ListaProveedorCliente.SelectedItems.Item(Ciclo).ToString & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Cliente/Proveedor : " & FTblRgt("ClienteProveedor").ToString & vbCrLf & vbTab
            InformacionImpresion += vbCrLf & vbTab
            For CicloClienteProveedor = 0 To TTblRgt.Rows.Count - 1
              Dim FTblRgtB As DataRow = TTblRgt.Rows(CicloClienteProveedor)
              ' datos de impresión
              ' ATENCION: 10/11/2008 DESDE AHORA PUEDEN SER VARIOS COMPROBANTES POR LO TANTO TENER EN CUETNA CREDITO Y DEBITO
              If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                ValorComprobante = Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString))
              Else
                ValorComprobante = -Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString))
              End If
              Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
              InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgtB("Referencia").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(72 - FormatNumber(FTblRgtB("Total").ToString, 2).Length) & FormatNumber(ValorComprobante, 2) & vbCrLf & vbTab
              ' Sumar el total comprobante
              ' ATENCION: AQUI NO TENER EN CUENTA DEBITO O CREDITO YA QUE EN TEORIA TODOS LOS COMPROBANTES SON IGUALES
              ' ATENCION: 10/11/2008 DESDE AHORA PUEDEN SER VARIOS COMPROBANTES POR LO TANTO TENER EN CUETNA CREDITO Y DEBITO
              ' ATENCION: SE TUVO EN CUENTA EN VALORCOMPROBANTE
              TotalComprobante += ValorComprobante
              ' Saber si van los detalles de producto
              If CheckProducto.Checked Then SubImprimirProducto(FTblRgt("NombreComprobanteProducto").ToString, FTblRgtB("PtoVtaComprobante").ToString, FTblRgtB("NumeroComprobante").ToString, FTblRgtB("ClienteProveedor").ToString)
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

  Private Sub SubImprimirProducto(ByVal NombreComprobanteProducto As String, ByVal PtoVtaComprobante As String, ByVal NumeroComprobante As String, ByVal ClienteProveedor As String)
    Dim Ciclo As Int32
    Dim CantidadPrecioDescuentoProducto As Double
    Dim TotalProductoDescuentoGlobal As Double
    Try
      ' tabla de los productos de los comprobantes
      SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & NombreComprobanteProducto & "' AND PtoVtaComprobante = " & PtoVtaComprobante & " AND NumeroComprobante = " & NumeroComprobante & " AND ClienteProveedor = '" & ClienteProveedor & "' ORDER BY NombreProducto")
      SubAbrirTblBDRgt5("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & NombreComprobanteProducto & "' AND PtoVtaComprobante = " & PtoVtaComprobante & " AND NumeroComprobante = " & NumeroComprobante & " AND ClienteProveedor = '" & ClienteProveedor & "'")
      Dim FTblRgt5 As DataRow = TTblRgt5.Rows(0)
      ' Recorrer cada uno de los productos e ingresar los valores
      For Ciclo = 0 To TTblRgt2.Rows.Count - 1
        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(Ciclo)
        ' Generar total producto con descuento producto
        CantidadPrecioDescuentoProducto = (Val(FnFormulaNumeroComaPorPunto(FTblRgt2("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt2("PrecioConImpuesto").ToString))) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt2("DescuentoProducto").ToString)) / 100) + 1)
        ' Aplicar descuento global de la factura y si es negativo o positivo
        If FTblRgt5("DeduccionCtaCte").ToString = "Debito" Then
          TotalProductoDescuentoGlobal = CantidadPrecioDescuentoProducto * (1 - (Val(FnFormulaNumeroComaPorPunto(FTblRgt5("DescuentoPorcentajeGlobal").ToString)) / 100))
        Else
          TotalProductoDescuentoGlobal = -CantidadPrecioDescuentoProducto * (1 - (Val(FnFormulaNumeroComaPorPunto(FTblRgt5("DescuentoPorcentajeGlobal").ToString)) / 100))
        End If
        InformacionImpresion += Space(2) & FTblRgt2("NombreProducto").ToString & Space(64 - FTblRgt2("NombreProducto").ToString.Length - FormatNumber(FTblRgt2("Cantidad").ToString, 2).Length) & FormatNumber(FTblRgt2("Cantidad").ToString, 2) & Space(13 - FormatNumber(FTblRgt2("PrecioSinImpuestos").ToString, CantidadDecimalPrecio).Length) & FormatNumber(FTblRgt2("PrecioSinImpuestos").ToString, CantidadDecimalPrecio) & Space(13 - FormatNumber(FTblRgt2("PrecioConImpuesto").ToString).Length) & FormatNumber(FTblRgt2("PrecioConImpuesto").ToString, 2) & Space(13 - FormatNumber(TotalProductoDescuentoGlobal, 2).Length) & FormatNumber(TotalProductoDescuentoGlobal, 2) & vbCrLf & vbTab
      Next
      InformacionImpresion += vbCrLf & vbTab
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub LComprobanteProducto_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(7).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub ChcRegistro_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcRegistro.CheckedChanged
    If ChcRegistro.Checked Then
      ListaProveedorCliente.Enabled = False
      ListaProveedorCliente.SelectedIndex = -1
    Else
      ListaProveedorCliente.Enabled = True
    End If
  End Sub

    Private Sub ListaProveedorCliente_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListaProveedorCliente.SelectedIndexChanged
        If ListaProveedorCliente.SelectedItems.Count = 0 Then
            OpnOrdenFecha.Enabled = True
            OpnOrdenNumero.Enabled = True
        Else
            OpnOrdenFecha.Enabled = False
            OpnOrdenNumero.Enabled = False
            OpnOrdenClienteProveedor.Checked = True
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
                    e.Graphics.DrawString("Listado de comprobantes de producto", font25, Brushes.Blue, 185, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    If OpnOrdenClienteProveedor.Checked Then
                        e.Graphics.DrawString("     Fecha       Número" & Space(72) & "Total", font8, Brushes.Black, 35, 135)
                    Else
                        e.Graphics.DrawString("     Fecha       Número" & Space(24) & "Cliente/Proveedor" & Space(33) & "Total", font8, Brushes.Black, 35, 135)
                    End If
                    If CheckProducto.Checked Then e.Graphics.DrawString("  Nombre producto                                         Cantidad  Precio s/Imp.  Precio c/Imp.   Total", font8, Brushes.Black, 35, 150)

                    ' Print the text to the page.
                    e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)

                    ' ATENCION: ESTO SE REPITE PORQUE NO SE EJECUTA DESPUES DEL EXIT DO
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

    Private Sub OpnCPCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnCPCliente.CheckedChanged
        Dim Ciclo As Int32
        Try
            If OpnCPCliente.Checked Then
                ' comprobantes con clientes
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE ConfiguracionDeduccion = 'Cliente'")
                ' Inicializar controles
                EqtProveedorCliente.Text = "Cliente"
                OpnOrdenClienteProveedor.Text = "Cliente"
                ' clientes
                SubAbrirTblBD2("SELECT * FROM VCliente")
                ' combinada cliente
                ListaProveedorCliente.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    ListaProveedorCliente.Items.Add(FTbl2("NombreCliente").ToString)
                Next
            Else
                ' comprobantes con proveedores
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE ConfiguracionDeduccion = 'Proveedor'")
                ' Inicializar controles
                EqtProveedorCliente.Text = "Proveedor"
                OpnOrdenClienteProveedor.Text = "Proveedor"
                ' proveedor
                SubAbrirTblBD2("SELECT * FROM VProveedor")
                ' combinada proveedor
                ListaProveedorCliente.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then ListaProveedorCliente.Items.Add(FTbl2("NombreProveedor").ToString)
                Next
            End If
            ' combinada comprobante de producto
            ListaCP.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                ListaCP.Items.Add(FTbl("NombreComprobanteProducto").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
