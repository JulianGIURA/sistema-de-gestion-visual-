Public Class BValorEconomico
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
        Me.TblResultado.ListViewItemSorter = lvwColumnSorter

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
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents TexNumero As System.Windows.Forms.TextBox
    Friend WithEvents CmbCliente As System.Windows.Forms.ComboBox
    Friend WithEvents CmbProveedor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtBanco As System.Windows.Forms.Label
    Friend WithEvents TexBanco As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporte As System.Windows.Forms.Label
    Friend WithEvents TexImporte As System.Windows.Forms.TextBox
    Friend WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    Friend WithEvents EqtDocumento1 As System.Windows.Forms.Label
    Friend WithEvents EqtFirmante As System.Windows.Forms.Label
    Friend WithEvents TexFirmante As System.Windows.Forms.TextBox
    Friend WithEvents EqtNumeroCuenta As System.Windows.Forms.Label
    Friend WithEvents TexNumeroCuenta As System.Windows.Forms.TextBox
    Friend WithEvents CheckEntradaSalida As System.Windows.Forms.CheckBox
    Friend WithEvents EqtDepositoBanco As System.Windows.Forms.Label
    Friend WithEvents EqtFechaPago As System.Windows.Forms.Label
    Friend WithEvents TexFechaPago As System.Windows.Forms.TextBox
    Friend WithEvents EqtFechaEmision As System.Windows.Forms.Label
    Friend WithEvents TexFechaEmision As System.Windows.Forms.TextBox
    Friend WithEvents TblResultado As System.Windows.Forms.ListView
    Friend WithEvents EqtResultado As System.Windows.Forms.Label
    Friend WithEvents CmbBanco As System.Windows.Forms.ComboBox
    Public WithEvents BtnBuscar As System.Windows.Forms.Button
    Friend WithEvents CmbTipoValor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtTipoValor As System.Windows.Forms.Label
    Friend WithEvents CheckExtraccion As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCartera As System.Windows.Forms.CheckBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnBuscar = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtComprobante = New System.Windows.Forms.Label
        Me.EqtProveedor = New System.Windows.Forms.Label
        Me.EqtNumero = New System.Windows.Forms.Label
        Me.TexNumero = New System.Windows.Forms.TextBox
        Me.CmbCliente = New System.Windows.Forms.ComboBox
        Me.CmbProveedor = New System.Windows.Forms.ComboBox
        Me.EqtBanco = New System.Windows.Forms.Label
        Me.TexBanco = New System.Windows.Forms.TextBox
        Me.EqtImporte = New System.Windows.Forms.Label
        Me.TexImporte = New System.Windows.Forms.TextBox
        Me.TexDocumento1 = New System.Windows.Forms.TextBox
        Me.EqtDocumento1 = New System.Windows.Forms.Label
        Me.EqtFirmante = New System.Windows.Forms.Label
        Me.TexFirmante = New System.Windows.Forms.TextBox
        Me.EqtNumeroCuenta = New System.Windows.Forms.Label
        Me.TexNumeroCuenta = New System.Windows.Forms.TextBox
        Me.CheckEntradaSalida = New System.Windows.Forms.CheckBox
        Me.CmbBanco = New System.Windows.Forms.ComboBox
        Me.EqtDepositoBanco = New System.Windows.Forms.Label
        Me.EqtFechaPago = New System.Windows.Forms.Label
        Me.TexFechaPago = New System.Windows.Forms.TextBox
        Me.EqtFechaEmision = New System.Windows.Forms.Label
        Me.TexFechaEmision = New System.Windows.Forms.TextBox
        Me.TblResultado = New System.Windows.Forms.ListView
        Me.EqtResultado = New System.Windows.Forms.Label
        Me.CmbTipoValor = New System.Windows.Forms.ComboBox
        Me.EqtTipoValor = New System.Windows.Forms.Label
        Me.CheckExtraccion = New System.Windows.Forms.CheckBox
        Me.CheckCartera = New System.Windows.Forms.CheckBox
        Me.SuspendLayout()
        '
        'BtnBuscar
        '
        Me.BtnBuscar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnBuscar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnBuscar.Cursor = Cursors.Default
        Me.BtnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnBuscar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnBuscar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnBuscar.Location = New System.Drawing.Point(592, 56)
        Me.BtnBuscar.Name = "BtnBuscar"
        Me.BtnBuscar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnBuscar.Size = New System.Drawing.Size(104, 32)
        Me.BtnBuscar.TabIndex = 203
        Me.BtnBuscar.Text = "&Buscar"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(632, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 204
        Me.Imagen1.TabStop = False
        '
        'EqtComprobante
        '
        Me.EqtComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.Location = New System.Drawing.Point(16, 40)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(130, 16)
        Me.EqtComprobante.TabIndex = 206
        Me.EqtComprobante.Text = "Entregado por el cliente :"
        '
        'EqtProveedor
        '
        Me.EqtProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtProveedor.AutoSize = True
        Me.EqtProveedor.Location = New System.Drawing.Point(16, 72)
        Me.EqtProveedor.Name = "EqtProveedor"
        Me.EqtProveedor.Size = New System.Drawing.Size(129, 16)
        Me.EqtProveedor.TabIndex = 208
        Me.EqtProveedor.Text = "Entregado al proveedor :"
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.Location = New System.Drawing.Point(16, 224)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(51, 16)
        Me.EqtNumero.TabIndex = 211
        Me.EqtNumero.Text = "Número :"
        '
        'TexNumero
        '
        Me.TexNumero.Location = New System.Drawing.Point(120, 224)
        Me.TexNumero.MaxLength = 50
        Me.TexNumero.Name = "TexNumero"
        Me.TexNumero.Size = New System.Drawing.Size(128, 20)
        Me.TexNumero.TabIndex = 212
        Me.TexNumero.Text = ""
        '
        'CmbCliente
        '
        Me.CmbCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCliente.Location = New System.Drawing.Point(152, 40)
        Me.CmbCliente.Name = "CmbCliente"
        Me.CmbCliente.Size = New System.Drawing.Size(256, 21)
        Me.CmbCliente.Sorted = True
        Me.CmbCliente.TabIndex = 213
        '
        'CmbProveedor
        '
        Me.CmbProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProveedor.Location = New System.Drawing.Point(152, 72)
        Me.CmbProveedor.Name = "CmbProveedor"
        Me.CmbProveedor.Size = New System.Drawing.Size(256, 21)
        Me.CmbProveedor.Sorted = True
        Me.CmbProveedor.TabIndex = 214
        '
        'EqtBanco
        '
        Me.EqtBanco.AutoSize = True
        Me.EqtBanco.Location = New System.Drawing.Point(256, 224)
        Me.EqtBanco.Name = "EqtBanco"
        Me.EqtBanco.Size = New System.Drawing.Size(63, 16)
        Me.EqtBanco.TabIndex = 215
        Me.EqtBanco.Text = "Del Banco :"
        '
        'TexBanco
        '
        Me.TexBanco.Location = New System.Drawing.Point(352, 224)
        Me.TexBanco.MaxLength = 50
        Me.TexBanco.Name = "TexBanco"
        Me.TexBanco.Size = New System.Drawing.Size(128, 20)
        Me.TexBanco.TabIndex = 216
        Me.TexBanco.Text = ""
        '
        'EqtImporte
        '
        Me.EqtImporte.AutoSize = True
        Me.EqtImporte.Location = New System.Drawing.Point(264, 160)
        Me.EqtImporte.Name = "EqtImporte"
        Me.EqtImporte.Size = New System.Drawing.Size(84, 16)
        Me.EqtImporte.TabIndex = 217
        Me.EqtImporte.Text = "Con el importe :"
        '
        'TexImporte
        '
        Me.TexImporte.Location = New System.Drawing.Point(352, 160)
        Me.TexImporte.MaxLength = 20
        Me.TexImporte.Name = "TexImporte"
        Me.TexImporte.Size = New System.Drawing.Size(128, 20)
        Me.TexImporte.TabIndex = 218
        Me.TexImporte.Text = ""
        '
        'TexDocumento1
        '
        Me.TexDocumento1.Location = New System.Drawing.Point(352, 192)
        Me.TexDocumento1.MaxLength = 35
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.Size = New System.Drawing.Size(128, 20)
        Me.TexDocumento1.TabIndex = 220
        Me.TexDocumento1.Text = ""
        '
        'EqtDocumento1
        '
        Me.EqtDocumento1.AutoSize = True
        Me.EqtDocumento1.Location = New System.Drawing.Point(264, 192)
        Me.EqtDocumento1.Name = "EqtDocumento1"
        Me.EqtDocumento1.Size = New System.Drawing.Size(0, 16)
        Me.EqtDocumento1.TabIndex = 221
        '
        'EqtFirmante
        '
        Me.EqtFirmante.AutoSize = True
        Me.EqtFirmante.Location = New System.Drawing.Point(488, 224)
        Me.EqtFirmante.Name = "EqtFirmante"
        Me.EqtFirmante.Size = New System.Drawing.Size(55, 16)
        Me.EqtFirmante.TabIndex = 222
        Me.EqtFirmante.Text = "Firmante :"
        '
        'TexFirmante
        '
        Me.TexFirmante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexFirmante.Location = New System.Drawing.Point(576, 224)
        Me.TexFirmante.MaxLength = 50
        Me.TexFirmante.Name = "TexFirmante"
        Me.TexFirmante.Size = New System.Drawing.Size(120, 20)
        Me.TexFirmante.TabIndex = 223
        Me.TexFirmante.Text = ""
        '
        'EqtNumeroCuenta
        '
        Me.EqtNumeroCuenta.AutoSize = True
        Me.EqtNumeroCuenta.Location = New System.Drawing.Point(488, 192)
        Me.EqtNumeroCuenta.Name = "EqtNumeroCuenta"
        Me.EqtNumeroCuenta.Size = New System.Drawing.Size(88, 16)
        Me.EqtNumeroCuenta.TabIndex = 224
        Me.EqtNumeroCuenta.Text = "Número cuenta :"
        '
        'TexNumeroCuenta
        '
        Me.TexNumeroCuenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNumeroCuenta.Location = New System.Drawing.Point(576, 192)
        Me.TexNumeroCuenta.MaxLength = 50
        Me.TexNumeroCuenta.Name = "TexNumeroCuenta"
        Me.TexNumeroCuenta.Size = New System.Drawing.Size(120, 20)
        Me.TexNumeroCuenta.TabIndex = 225
        Me.TexNumeroCuenta.Text = ""
        '
        'CheckEntradaSalida
        '
        Me.CheckEntradaSalida.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckEntradaSalida.Location = New System.Drawing.Point(16, 133)
        Me.CheckEntradaSalida.Name = "CheckEntradaSalida"
        Me.CheckEntradaSalida.Size = New System.Drawing.Size(152, 16)
        Me.CheckEntradaSalida.TabIndex = 226
        Me.CheckEntradaSalida.Text = "Valores &entrada/salida"
        '
        'CmbBanco
        '
        Me.CmbBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbBanco.Location = New System.Drawing.Point(152, 104)
        Me.CmbBanco.Name = "CmbBanco"
        Me.CmbBanco.Size = New System.Drawing.Size(256, 21)
        Me.CmbBanco.Sorted = True
        Me.CmbBanco.TabIndex = 228
        '
        'EqtDepositoBanco
        '
        Me.EqtDepositoBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtDepositoBanco.AutoSize = True
        Me.EqtDepositoBanco.Location = New System.Drawing.Point(16, 104)
        Me.EqtDepositoBanco.Name = "EqtDepositoBanco"
        Me.EqtDepositoBanco.Size = New System.Drawing.Size(129, 16)
        Me.EqtDepositoBanco.TabIndex = 227
        Me.EqtDepositoBanco.Text = "Depositado en el banco :"
        '
        'EqtFechaPago
        '
        Me.EqtFechaPago.AutoSize = True
        Me.EqtFechaPago.Location = New System.Drawing.Point(16, 192)
        Me.EqtFechaPago.Name = "EqtFechaPago"
        Me.EqtFechaPago.Size = New System.Drawing.Size(86, 16)
        Me.EqtFechaPago.TabIndex = 229
        Me.EqtFechaPago.Text = "Fecha de pago :"
        '
        'TexFechaPago
        '
        Me.TexFechaPago.Location = New System.Drawing.Point(120, 192)
        Me.TexFechaPago.MaxLength = 11
        Me.TexFechaPago.Name = "TexFechaPago"
        Me.TexFechaPago.Size = New System.Drawing.Size(128, 20)
        Me.TexFechaPago.TabIndex = 230
        Me.TexFechaPago.Text = ""
        '
        'EqtFechaEmision
        '
        Me.EqtFechaEmision.AutoSize = True
        Me.EqtFechaEmision.Location = New System.Drawing.Point(16, 160)
        Me.EqtFechaEmision.Name = "EqtFechaEmision"
        Me.EqtFechaEmision.TabIndex = 231
        Me.EqtFechaEmision.Text = "Fecha de emisión :"
        '
        'TexFechaEmision
        '
        Me.TexFechaEmision.Location = New System.Drawing.Point(120, 160)
        Me.TexFechaEmision.MaxLength = 11
        Me.TexFechaEmision.Name = "TexFechaEmision"
        Me.TexFechaEmision.Size = New System.Drawing.Size(128, 20)
        Me.TexFechaEmision.TabIndex = 232
        Me.TexFechaEmision.Text = ""
        '
        'TblResultado
        '
        Me.TblResultado.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblResultado.Location = New System.Drawing.Point(16, 272)
        Me.TblResultado.Name = "TblResultado"
        Me.TblResultado.Size = New System.Drawing.Size(680, 152)
        Me.TblResultado.TabIndex = 233
        Me.TblResultado.View = System.Windows.Forms.View.Details
        '
        'EqtResultado
        '
        Me.EqtResultado.AutoSize = True
        Me.EqtResultado.Location = New System.Drawing.Point(24, 256)
        Me.EqtResultado.Name = "EqtResultado"
        Me.EqtResultado.Size = New System.Drawing.Size(130, 16)
        Me.EqtResultado.TabIndex = 234
        Me.EqtResultado.Text = "Resultado de busqueda :"
        '
        'CmbTipoValor
        '
        Me.CmbTipoValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbTipoValor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoValor.Location = New System.Drawing.Point(152, 8)
        Me.CmbTipoValor.Name = "CmbTipoValor"
        Me.CmbTipoValor.Size = New System.Drawing.Size(256, 21)
        Me.CmbTipoValor.Sorted = True
        Me.CmbTipoValor.TabIndex = 237
        '
        'EqtTipoValor
        '
        Me.EqtTipoValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtTipoValor.AutoSize = True
        Me.EqtTipoValor.Location = New System.Drawing.Point(16, 8)
        Me.EqtTipoValor.Name = "EqtTipoValor"
        Me.EqtTipoValor.Size = New System.Drawing.Size(134, 16)
        Me.EqtTipoValor.TabIndex = 236
        Me.EqtTipoValor.Text = "Tipo de valor económico :"
        '
        'CheckExtraccion
        '
        Me.CheckExtraccion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckExtraccion.Location = New System.Drawing.Point(176, 133)
        Me.CheckExtraccion.Name = "CheckExtraccion"
        Me.CheckExtraccion.Size = New System.Drawing.Size(152, 16)
        Me.CheckExtraccion.TabIndex = 238
        Me.CheckExtraccion.Text = "Valores E&xtraídos banco"
        '
        'CheckCartera
        '
        Me.CheckCartera.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCartera.Location = New System.Drawing.Point(344, 133)
        Me.CheckCartera.Name = "CheckCartera"
        Me.CheckCartera.Size = New System.Drawing.Size(120, 16)
        Me.CheckCartera.TabIndex = 239
        Me.CheckCartera.Text = "Valores en &cartera"
        '
        'BValorEconomico
        '
        Me.AcceptButton = Me.BtnBuscar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(712, 438)
        Me.Controls.Add(Me.CheckCartera)
        Me.Controls.Add(Me.CheckExtraccion)
        Me.Controls.Add(Me.CmbTipoValor)
        Me.Controls.Add(Me.EqtTipoValor)
        Me.Controls.Add(Me.EqtResultado)
        Me.Controls.Add(Me.TblResultado)
        Me.Controls.Add(Me.EqtFechaEmision)
        Me.Controls.Add(Me.TexFechaEmision)
        Me.Controls.Add(Me.EqtFechaPago)
        Me.Controls.Add(Me.TexFechaPago)
        Me.Controls.Add(Me.CmbBanco)
        Me.Controls.Add(Me.EqtDepositoBanco)
        Me.Controls.Add(Me.CheckEntradaSalida)
        Me.Controls.Add(Me.EqtNumeroCuenta)
        Me.Controls.Add(Me.TexNumeroCuenta)
        Me.Controls.Add(Me.EqtFirmante)
        Me.Controls.Add(Me.TexFirmante)
        Me.Controls.Add(Me.EqtDocumento1)
        Me.Controls.Add(Me.TexDocumento1)
        Me.Controls.Add(Me.EqtImporte)
        Me.Controls.Add(Me.TexImporte)
        Me.Controls.Add(Me.EqtBanco)
        Me.Controls.Add(Me.TexBanco)
        Me.Controls.Add(Me.CmbProveedor)
        Me.Controls.Add(Me.CmbCliente)
        Me.Controls.Add(Me.EqtNumero)
        Me.Controls.Add(Me.TexNumero)
        Me.Controls.Add(Me.EqtProveedor)
        Me.Controls.Add(Me.EqtComprobante)
        Me.Controls.Add(Me.BtnBuscar)
        Me.Controls.Add(Me.Imagen1)
        Me.Name = "BValorEconomico"
        Me.Text = "Busqueda de valores económicos"
        Me.ResumeLayout(False)

    End Sub

#End Region

  Private Sub BValorEconomico_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(8).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub BCheque_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    Try
      SubIcon(Imagen1, "Money-2")
      SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
      ' documento
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      EqtDocumento1.Text = FTblGral("NombreDocumento").ToString
      ' inicializar
      With TblResultado
        .FullRowSelect = True
        With .Columns
          .Add("Ref.", 50, HorizontalAlignment.Left)
          .Add("Número", 80, HorizontalAlignment.Left)
          .Add("Movimiento con", 90, HorizontalAlignment.Left)
          .Add("Cliente/Provee./Banco/ES", 100, HorizontalAlignment.Left)
          .Add("Tipo valor", 100, HorizontalAlignment.Left)
          .Add("Importe", 90, HorizontalAlignment.Right)
          .Add("Fecha emisión", 90, HorizontalAlignment.Left)
          .Add("Fecha pago", 90, HorizontalAlignment.Left)
          .Add("Banco", 100, HorizontalAlignment.Left)
          ' Saber si hubo error
          If TTblGral.Rows.Count <> 0 Then
            'If Not FnErrorADONET(Me) Then
            .Add(FTblGral("NombreDocumento").ToString, 80, HorizontalAlignment.Left)
          Else
            .Add("Error documento", 80, HorizontalAlignment.Left)
          End If
          .Add("Número", 90, HorizontalAlignment.Left)
          .Add("Cuenta", 90, HorizontalAlignment.Left)
          .Add("Firmante", 90, HorizontalAlignment.Left)
        End With
      End With
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BCheque_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub TexFechaEmision_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFechaEmision.KeyUp
    SubCondicionFecha(TexFechaEmision, e.KeyCode)
  End Sub

  Private Sub TexFechaPago_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFechaPago.KeyUp
    SubCondicionFecha(TexFechaPago, e.KeyCode)
  End Sub

  Private Sub BCheque_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VCliente")
      SubAbrirTblBD2("SELECT * FROM VProveedor")
      SubAbrirTblBD3("SELECT * FROM VBanco")
      SubAbrirTblBD4("SELECT * FROM VTipoValor")
      ' combinada cliente
      CmbCliente.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbCliente.Items.Add(FTbl("NombreCliente").ToString)
      Next
      ' combinada proveedor
      CmbProveedor.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl2("NombreProveedor").ToString)
      Next
      ' combinada banco
      CmbBanco.Items.Clear()
      For Ciclo = 0 To TTbl3.Rows.Count - 1
        Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
        CmbBanco.Items.Add(FTbl3("NombreBanco").ToString)
      Next
      ' combinada tipo valor
      CmbTipoValor.Items.Clear()
      For Ciclo = 0 To TTbl4.Rows.Count - 1
        Dim FTbl4 As DataRow = TTbl4.Rows(Ciclo)
        CmbTipoValor.Items.Add(FTbl4("NombreTipoValor").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub TblResultado_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblResultado.ColumnClick
    Dim TipoVariable As String
    If e.Column = 5 Then
      TipoVariable = Numerics
    ElseIf e.Column = 6 Or e.Column = 7 Then
      TipoVariable = Dates
    Else
      TipoVariable = Strings
    End If
    SubTablaOrdenarDatos(TblResultado, e, TipoVariable, lvwColumnSorter)
  End Sub

  Private Sub BtnBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBuscar.Click
    Dim Fila As Int32
    Dim SentenciaSQL As String
    Dim Ciclo As Int32
    Try
      ' Verificar que al menos hay un criterio
      Cursor = Cursors.WaitCursor
      If CmbTipoValor.Text <> "" Or _
      CmbCliente.Text <> "" Or _
      CmbProveedor.Text <> "" Or _
      CmbBanco.Text <> "" Or _
      CheckEntradaSalida.Checked Or _
      TexFechaEmision.Text <> "" Or _
      TexFechaPago.Text <> "" Or _
      TexNumero.Text <> "" Or _
      TexImporte.Text <> "" Or _
      TexDocumento1.Text <> "" Or _
      TexBanco.Text <> "" Or _
      TexNumeroCuenta.Text <> "" Or _
      TexFirmante.Text <> "" Then
        ' Al menos al un criterio de selección
        ' Construir sentencia SQL
        ' Saber de que tabla
        If CheckExtraccion.Checked Then
          SentenciaSQL = "SELECT * FROM VTipoValorBancoExtraccion WHERE"
        ElseIf CheckCartera.Checked Then
          SentenciaSQL = "SELECT * FROM VTipoValorCarteraVigente WHERE"
        Else
          SentenciaSQL = "SELECT * FROM VTipoValorComprobanteDinero WHERE"
        End If
        ' Condiciones WHERE
        If CmbTipoValor.Text <> "" Then SentenciaSQL = SentenciaSQL & " NombreTipoValor LIKE '%" & CmbTipoValor.Text & "%' AND"
        If CmbCliente.Text <> "" Then SentenciaSQL = SentenciaSQL & " ClienteProveedorBancoES LIKE '%" & CmbCliente.Text & "%' AND"
        If CmbProveedor.Text <> "" Then SentenciaSQL = SentenciaSQL & " ClienteProveedorBancoES LIKE '%" & CmbProveedor.Text & "%' AND"
        If CmbBanco.Text <> "" Then SentenciaSQL = SentenciaSQL & " ClienteProveedorBancoES LIKE '%" & CmbBanco.Text & "%' AND"
        If CheckEntradaSalida.Checked Then SentenciaSQL = SentenciaSQL & " ClienteProveedorBancoES  = 'Entrada/Salida' AND"
        If TexFechaEmision.Text <> "" Then SentenciaSQL = SentenciaSQL & " FechaEmision LIKE '%" & TexFechaEmision.Text & "%' AND"
        If TexFechaPago.Text <> "" Then SentenciaSQL = SentenciaSQL & " FechaPago LIKE '%" & TexFechaPago.Text & "%' AND"
        If TexNumero.Text <> "" Then SentenciaSQL = SentenciaSQL & " Numero LIKE '%" & TexNumero.Text & "%' AND"
        If TexImporte.Text <> "" Then SentenciaSQL = SentenciaSQL & " Importe LIKE '%" & TexImporte.Text & "%' AND"
        If TexDocumento1.Text <> "" Then SentenciaSQL = SentenciaSQL & " ValorDocumento1 LIKE '%" & TexDocumento1.Text & "%' AND"
        If TexBanco.Text <> "" Then SentenciaSQL = SentenciaSQL & " Banco LIKE '%" & TexBanco.Text & "%' AND"
        If TexNumeroCuenta.Text <> "" Then SentenciaSQL = SentenciaSQL & " Cuenta LIKE '%" & TexNumeroCuenta.Text & "%' AND"
        If TexFirmante.Text <> "" Then SentenciaSQL = SentenciaSQL & " Firmante LIKE '%" & TexFirmante.Text & "%' AND"
        ' Sacar el último AND
        SentenciaSQL = SentenciaSQL.Substring(0, SentenciaSQL.Length - 4)
        SubAbrirTblBDRgt(SentenciaSQL)
        ' Saber si hay registros
        If TTblRgt.Rows.Count = 0 Then
          ' No hay registros
          MessageBox.Show(CmtNoRegistro, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
          TblResultado.Items.Clear()
        Else
          ' Hay registros
          ' Mostrarlos
          TblResultado.Items.Clear()
          For Ciclo = 0 To TTblRgt.Rows.Count - 1
            Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
            ' Ingresar valor a lista
            With TblResultado
              Fila = .Items.Count - 1
              .Items.Add(FTblRgt("Referencia").ToString, Fila)
              Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
              Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
              .Items(Fila + 1).SubItems.Add(CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
              If CheckExtraccion.Checked Then
                .Items(Fila + 1).SubItems.Add("Extracción valor banco")
              Else
                .Items(Fila + 1).SubItems.Add(FTblRgt("MovimientoConCartera").ToString)
              End If
              .Items(Fila + 1).SubItems.Add(FTblRgt("ClienteProveedorBancoES").ToString)
              .Items(Fila + 1).SubItems.Add(FTblRgt("NombreTipoValor").ToString)
              .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("Importe").ToString, 2))
              .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(FTblRgt("FechaEmision").ToString), DateFormat.ShortDate))
              .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(FTblRgt("FechaPago").ToString), DateFormat.ShortDate))
              .Items(Fila + 1).SubItems.Add(FTblRgt("Banco").ToString)
              .Items(Fila + 1).SubItems.Add(FTblRgt("ValorDocumento1").ToString)
              .Items(Fila + 1).SubItems.Add(FTblRgt("Numero").ToString)
              .Items(Fila + 1).SubItems.Add(FTblRgt("Cuenta").ToString)
              .Items(Fila + 1).SubItems.Add(FTblRgt("Firmante").ToString)
            End With
          Next
        End If
      End If
      'Else
      'MessageBox.Show(CmtFaltaDatoRequerido, _
      '                CmtTituloMensaje, _
      '                MessageBoxButtons.OK, MessageBoxIcon.Error)
      'TblResultado.Items.Clear()
      'End If
      Cursor = Cursors.Default
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      TblResultado.Items.Clear()
    End Try
  End Sub

  Private Sub BtnBuscar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnBuscar.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtBuscar
  End Sub

  Private Sub ChcEntradaSalida_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckEntradaSalida.CheckedChanged
    If CheckEntradaSalida.Checked Then
      CmbCliente.SelectedIndex = -1
      CmbProveedor.SelectedIndex = -1
      CmbBanco.SelectedIndex = -1
      CmbCliente.Enabled = False
      CmbProveedor.Enabled = False
      CmbBanco.Enabled = False
      CheckCartera.Enabled = False
      CheckExtraccion.Enabled = False
    Else
      CmbCliente.Enabled = True
      CmbProveedor.Enabled = True
      CmbBanco.Enabled = True
      CheckCartera.Enabled = True
      CheckExtraccion.Enabled = True
    End If
  End Sub

  Private Sub ChcExtraccion_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckExtraccion.CheckedChanged
    If CheckExtraccion.Checked Then
      CmbCliente.SelectedIndex = -1
      CmbProveedor.SelectedIndex = -1
      CmbBanco.SelectedIndex = -1
      CmbCliente.Enabled = False
      CmbProveedor.Enabled = False
      CmbBanco.Enabled = False
      CheckCartera.Enabled = False
      CheckEntradaSalida.Enabled = False
    Else
      CmbCliente.Enabled = True
      CmbProveedor.Enabled = True
      CmbBanco.Enabled = True
      CheckCartera.Enabled = True
      CheckEntradaSalida.Enabled = True
    End If
  End Sub

  Private Sub ChcCartera_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CheckCartera.CheckedChanged
    If CheckCartera.Checked Then
      CheckEntradaSalida.Enabled = False
      CheckExtraccion.Enabled = False
    Else
      CheckEntradaSalida.Enabled = True
      CheckExtraccion.Enabled = True
    End If
  End Sub

End Class
