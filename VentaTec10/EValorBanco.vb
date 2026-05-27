Public Class EValorBanco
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
    Friend WithEvents CmbBanco As System.Windows.Forms.ComboBox
    Friend WithEvents EqtSeleccionBanco As System.Windows.Forms.Label
    Friend WithEvents DisValor As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObservacion As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents EqtCuenta As System.Windows.Forms.Label
    Friend WithEvents TexCuenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtFechaPago As System.Windows.Forms.Label
    Friend WithEvents TexFechaPago As System.Windows.Forms.TextBox
    Friend WithEvents EqtFirmante As System.Windows.Forms.Label
    Friend WithEvents TexFirmante As System.Windows.Forms.TextBox
    Friend WithEvents EqtValorDocumento1 As System.Windows.Forms.Label
    Friend WithEvents TexValorDocumento1 As System.Windows.Forms.TextBox
    Friend WithEvents EqtBanco As System.Windows.Forms.Label
    Friend WithEvents TexBanco As System.Windows.Forms.TextBox
    Friend WithEvents EqtFechaEmision As System.Windows.Forms.Label
    Friend WithEvents TexFechaEmision As System.Windows.Forms.TextBox
    Friend WithEvents EqtNumeroValor As System.Windows.Forms.Label
    Friend WithEvents TexNumeroValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporteValor As System.Windows.Forms.Label
    Friend WithEvents TexImporteValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtTipoValor As System.Windows.Forms.Label
    Friend WithEvents CmbTipoValor As System.Windows.Forms.ComboBox
    Public WithEvents BtnRegistrar As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents EqtVariable2 As System.Windows.Forms.Label
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbBanco = New System.Windows.Forms.ComboBox
        Me.EqtSeleccionBanco = New System.Windows.Forms.Label
        Me.DisValor = New System.Windows.Forms.GroupBox
        Me.EqtVariable2 = New System.Windows.Forms.Label
        Me.EqtObservacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtCuenta = New System.Windows.Forms.Label
        Me.TexCuenta = New System.Windows.Forms.TextBox
        Me.EqtFechaPago = New System.Windows.Forms.Label
        Me.TexFechaPago = New System.Windows.Forms.TextBox
        Me.EqtFirmante = New System.Windows.Forms.Label
        Me.TexFirmante = New System.Windows.Forms.TextBox
        Me.EqtValorDocumento1 = New System.Windows.Forms.Label
        Me.TexValorDocumento1 = New System.Windows.Forms.TextBox
        Me.EqtBanco = New System.Windows.Forms.Label
        Me.TexBanco = New System.Windows.Forms.TextBox
        Me.EqtFechaEmision = New System.Windows.Forms.Label
        Me.TexFechaEmision = New System.Windows.Forms.TextBox
        Me.EqtNumeroValor = New System.Windows.Forms.Label
        Me.TexNumeroValor = New System.Windows.Forms.TextBox
        Me.EqtImporteValor = New System.Windows.Forms.Label
        Me.TexImporteValor = New System.Windows.Forms.TextBox
        Me.EqtTipoValor = New System.Windows.Forms.Label
        Me.CmbTipoValor = New System.Windows.Forms.ComboBox
        Me.BtnRegistrar = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.DisValor.SuspendLayout()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmbBanco
        '
        Me.CmbBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbBanco.Location = New System.Drawing.Point(144, 16)
        Me.CmbBanco.Name = "CmbBanco"
        Me.CmbBanco.Size = New System.Drawing.Size(248, 21)
        Me.CmbBanco.Sorted = True
        Me.CmbBanco.TabIndex = 0
        '
        'EqtSeleccionBanco
        '
        Me.EqtSeleccionBanco.AutoSize = True
        Me.EqtSeleccionBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtSeleccionBanco.Location = New System.Drawing.Point(16, 16)
        Me.EqtSeleccionBanco.Name = "EqtSeleccionBanco"
        Me.EqtSeleccionBanco.Size = New System.Drawing.Size(127, 16)
        Me.EqtSeleccionBanco.TabIndex = 127
        Me.EqtSeleccionBanco.Text = "Selección banco o caja :"
        '
        'DisValor
        '
        Me.DisValor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValor.Controls.Add(Me.EqtVariable2)
        Me.DisValor.Controls.Add(Me.EqtObservacion)
        Me.DisValor.Controls.Add(Me.TexObservacion)
        Me.DisValor.Controls.Add(Me.EqtCuenta)
        Me.DisValor.Controls.Add(Me.TexCuenta)
        Me.DisValor.Controls.Add(Me.EqtFechaPago)
        Me.DisValor.Controls.Add(Me.TexFechaPago)
        Me.DisValor.Controls.Add(Me.EqtFirmante)
        Me.DisValor.Controls.Add(Me.TexFirmante)
        Me.DisValor.Controls.Add(Me.EqtValorDocumento1)
        Me.DisValor.Controls.Add(Me.TexValorDocumento1)
        Me.DisValor.Controls.Add(Me.EqtBanco)
        Me.DisValor.Controls.Add(Me.TexBanco)
        Me.DisValor.Controls.Add(Me.EqtFechaEmision)
        Me.DisValor.Controls.Add(Me.TexFechaEmision)
        Me.DisValor.Controls.Add(Me.EqtNumeroValor)
        Me.DisValor.Controls.Add(Me.TexNumeroValor)
        Me.DisValor.Controls.Add(Me.EqtImporteValor)
        Me.DisValor.Controls.Add(Me.TexImporteValor)
        Me.DisValor.Controls.Add(Me.EqtTipoValor)
        Me.DisValor.Controls.Add(Me.CmbTipoValor)
        Me.DisValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValor.Location = New System.Drawing.Point(16, 48)
        Me.DisValor.Name = "DisValor"
        Me.DisValor.Size = New System.Drawing.Size(376, 304)
        Me.DisValor.TabIndex = 193
        Me.DisValor.TabStop = False
        Me.DisValor.Text = "Extracción de valores económicos"
        '
        'EqtVariable2
        '
        Me.EqtVariable2.AutoSize = True
        Me.EqtVariable2.BackColor = System.Drawing.SystemColors.Control
        Me.EqtVariable2.Cursor = Cursors.Default
        Me.EqtVariable2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtVariable2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtVariable2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtVariable2.Location = New System.Drawing.Point(64, 208)
        Me.EqtVariable2.Name = "EqtVariable2"
        Me.EqtVariable2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtVariable2.Size = New System.Drawing.Size(25, 16)
        Me.EqtVariable2.TabIndex = 214
        Me.EqtVariable2.Text = "(V) :"
        '
        'EqtObservacion
        '
        Me.EqtObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtObservacion.AutoSize = True
        Me.EqtObservacion.Location = New System.Drawing.Point(16, 272)
        Me.EqtObservacion.Name = "EqtObservacion"
        Me.EqtObservacion.Size = New System.Drawing.Size(74, 16)
        Me.EqtObservacion.TabIndex = 213
        Me.EqtObservacion.Text = "Observación :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(96, 272)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(264, 20)
        Me.TexObservacion.TabIndex = 10
        Me.TexObservacion.Text = ""
        '
        'EqtCuenta
        '
        Me.EqtCuenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCuenta.AutoSize = True
        Me.EqtCuenta.Location = New System.Drawing.Point(16, 112)
        Me.EqtCuenta.Name = "EqtCuenta"
        Me.EqtCuenta.Size = New System.Drawing.Size(47, 16)
        Me.EqtCuenta.TabIndex = 211
        Me.EqtCuenta.Text = "Cuenta :"
        '
        'TexCuenta
        '
        Me.TexCuenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCuenta.Location = New System.Drawing.Point(96, 112)
        Me.TexCuenta.Name = "TexCuenta"
        Me.TexCuenta.Size = New System.Drawing.Size(264, 20)
        Me.TexCuenta.TabIndex = 5
        Me.TexCuenta.Text = ""
        '
        'EqtFechaPago
        '
        Me.EqtFechaPago.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtFechaPago.AutoSize = True
        Me.EqtFechaPago.Location = New System.Drawing.Point(200, 80)
        Me.EqtFechaPago.Name = "EqtFechaPago"
        Me.EqtFechaPago.Size = New System.Drawing.Size(67, 16)
        Me.EqtFechaPago.TabIndex = 209
        Me.EqtFechaPago.Text = "F. pago (R) :"
        '
        'TexFechaPago
        '
        Me.TexFechaPago.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexFechaPago.Location = New System.Drawing.Point(272, 80)
        Me.TexFechaPago.Name = "TexFechaPago"
        Me.TexFechaPago.Size = New System.Drawing.Size(88, 20)
        Me.TexFechaPago.TabIndex = 4
        Me.TexFechaPago.Text = ""
        '
        'EqtFirmante
        '
        Me.EqtFirmante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtFirmante.AutoSize = True
        Me.EqtFirmante.Location = New System.Drawing.Point(16, 240)
        Me.EqtFirmante.Name = "EqtFirmante"
        Me.EqtFirmante.Size = New System.Drawing.Size(55, 16)
        Me.EqtFirmante.TabIndex = 207
        Me.EqtFirmante.Text = "Firmante :"
        '
        'TexFirmante
        '
        Me.TexFirmante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexFirmante.Location = New System.Drawing.Point(96, 240)
        Me.TexFirmante.Name = "TexFirmante"
        Me.TexFirmante.Size = New System.Drawing.Size(264, 20)
        Me.TexFirmante.TabIndex = 9
        Me.TexFirmante.Text = ""
        '
        'EqtValorDocumento1
        '
        Me.EqtValorDocumento1.AutoSize = True
        Me.EqtValorDocumento1.Location = New System.Drawing.Point(16, 208)
        Me.EqtValorDocumento1.Name = "EqtValorDocumento1"
        Me.EqtValorDocumento1.Size = New System.Drawing.Size(0, 16)
        Me.EqtValorDocumento1.TabIndex = 205
        '
        'TexValorDocumento1
        '
        Me.TexValorDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValorDocumento1.Location = New System.Drawing.Point(96, 208)
        Me.TexValorDocumento1.Name = "TexValorDocumento1"
        Me.TexValorDocumento1.Size = New System.Drawing.Size(264, 20)
        Me.TexValorDocumento1.TabIndex = 8
        Me.TexValorDocumento1.Text = ""
        '
        'EqtBanco
        '
        Me.EqtBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtBanco.AutoSize = True
        Me.EqtBanco.Location = New System.Drawing.Point(16, 176)
        Me.EqtBanco.Name = "EqtBanco"
        Me.EqtBanco.Size = New System.Drawing.Size(42, 16)
        Me.EqtBanco.TabIndex = 203
        Me.EqtBanco.Text = "Banco :"
        '
        'TexBanco
        '
        Me.TexBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexBanco.Location = New System.Drawing.Point(96, 176)
        Me.TexBanco.Name = "TexBanco"
        Me.TexBanco.Size = New System.Drawing.Size(264, 20)
        Me.TexBanco.TabIndex = 7
        Me.TexBanco.Text = ""
        '
        'EqtFechaEmision
        '
        Me.EqtFechaEmision.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtFechaEmision.AutoSize = True
        Me.EqtFechaEmision.Location = New System.Drawing.Point(16, 80)
        Me.EqtFechaEmision.Name = "EqtFechaEmision"
        Me.EqtFechaEmision.Size = New System.Drawing.Size(63, 16)
        Me.EqtFechaEmision.TabIndex = 196
        Me.EqtFechaEmision.Text = "F. emisión :"
        '
        'TexFechaEmision
        '
        Me.TexFechaEmision.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexFechaEmision.Location = New System.Drawing.Point(96, 80)
        Me.TexFechaEmision.Name = "TexFechaEmision"
        Me.TexFechaEmision.Size = New System.Drawing.Size(96, 20)
        Me.TexFechaEmision.TabIndex = 3
        Me.TexFechaEmision.Text = ""
        '
        'EqtNumeroValor
        '
        Me.EqtNumeroValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtNumeroValor.AutoSize = True
        Me.EqtNumeroValor.Location = New System.Drawing.Point(16, 144)
        Me.EqtNumeroValor.Name = "EqtNumeroValor"
        Me.EqtNumeroValor.Size = New System.Drawing.Size(69, 16)
        Me.EqtNumeroValor.TabIndex = 194
        Me.EqtNumeroValor.Text = "Número (R) :"
        '
        'TexNumeroValor
        '
        Me.TexNumeroValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNumeroValor.Location = New System.Drawing.Point(96, 144)
        Me.TexNumeroValor.Name = "TexNumeroValor"
        Me.TexNumeroValor.Size = New System.Drawing.Size(264, 20)
        Me.TexNumeroValor.TabIndex = 6
        Me.TexNumeroValor.Text = ""
        '
        'EqtImporteValor
        '
        Me.EqtImporteValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImporteValor.AutoSize = True
        Me.EqtImporteValor.Location = New System.Drawing.Point(16, 48)
        Me.EqtImporteValor.Name = "EqtImporteValor"
        Me.EqtImporteValor.Size = New System.Drawing.Size(77, 16)
        Me.EqtImporteValor.TabIndex = 192
        Me.EqtImporteValor.Text = "Importe $ (R) :"
        '
        'TexImporteValor
        '
        Me.TexImporteValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImporteValor.Location = New System.Drawing.Point(96, 48)
        Me.TexImporteValor.Name = "TexImporteValor"
        Me.TexImporteValor.Size = New System.Drawing.Size(96, 20)
        Me.TexImporteValor.TabIndex = 2
        Me.TexImporteValor.Text = ""
        Me.TexImporteValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtTipoValor
        '
        Me.EqtTipoValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtTipoValor.AutoSize = True
        Me.EqtTipoValor.Location = New System.Drawing.Point(16, 16)
        Me.EqtTipoValor.Name = "EqtTipoValor"
        Me.EqtTipoValor.Size = New System.Drawing.Size(60, 16)
        Me.EqtTipoValor.TabIndex = 186
        Me.EqtTipoValor.Text = "Tipo valor :"
        '
        'CmbTipoValor
        '
        Me.CmbTipoValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbTipoValor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoValor.Location = New System.Drawing.Point(96, 16)
        Me.CmbTipoValor.Name = "CmbTipoValor"
        Me.CmbTipoValor.Size = New System.Drawing.Size(264, 21)
        Me.CmbTipoValor.TabIndex = 1
        '
        'BtnRegistrar
        '
        Me.BtnRegistrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnRegistrar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnRegistrar.Cursor = Cursors.Default
        Me.BtnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnRegistrar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnRegistrar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnRegistrar.Location = New System.Drawing.Point(408, 48)
        Me.BtnRegistrar.Name = "BtnRegistrar"
        Me.BtnRegistrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnRegistrar.Size = New System.Drawing.Size(112, 32)
        Me.BtnRegistrar.TabIndex = 11
        Me.BtnRegistrar.Text = "&Guardar datos"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(448, 8)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 208
        Me.Imagen1.TabStop = False
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(408, 176)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(112, 152)
        Me.DisComentario.TabIndex = 209
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(96, 128)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "El dato ""Número"", solo puede ser un número entero, que puede corresponder al núme" & _
        "ro del cheque sin letra, o un número correlativo."
        '
        'EValorBanco
        '
        Me.AcceptButton = Me.BtnRegistrar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(536, 366)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.BtnRegistrar)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.DisValor)
        Me.Controls.Add(Me.CmbBanco)
        Me.Controls.Add(Me.EqtSeleccionBanco)
        Me.MaximizeBox = False
        Me.Name = "EValorBanco"
        Me.Text = "Extracción de valores económicos del banco o caja"
        Me.DisValor.ResumeLayout(False)
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub EValorBanco_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(7).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub EValorBanco_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "Money-2")
        SubIconRegistrar(Imagen1)
    End Sub

    Private Sub EValorBanco_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VBanco ORDER BY NombreBanco")
            SubAbrirTblBD2("SELECT * FROM VTipoValor ORDER BY NombreTipoValor")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            ' combinada banco
            CmbBanco.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbBanco.Items.Add(FTbl("NombreBanco").ToString)
            Next
            ' combinada tipo valor
            CmbTipoValor.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbTipoValor.Items.Add(FTbl2("NombreTipoValor").ToString)
            Next
            ' documento
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            EqtValorDocumento1.Text = FTblGral("NombreDocumento").ToString
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbTipoValor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbTipoValor.SelectedIndexChanged
        Try
            If CmbTipoValor.Text <> "" Then
                SubAbrirTblBD("SELECT * FROM VTipoValor WHERE NombreTipoValor = '" & CmbTipoValor.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                If CBool(FTbl("ConFecha").ToString) Then
                    TexFechaEmision.ReadOnly = False
                Else
                    TexFechaEmision.Text = ""
                    TexFechaEmision.ReadOnly = True
                End If
                If Not CBool(FTbl("ConBanco").ToString) Then
                    TexBanco.Text = ""
                    TexBanco.ReadOnly = True
                Else
                    TexBanco.ReadOnly = False
                End If
                If Not CBool(FTbl("ConCuenta").ToString) Then
                    TexCuenta.Text = ""
                    TexCuenta.ReadOnly = True
                Else
                    TexCuenta.ReadOnly = False
                End If
                If Not CBool(FTbl("ConValorDocumento1").ToString) Then
                    TexValorDocumento1.Text = ""
                    TexValorDocumento1.ReadOnly = True
                Else
                    TexValorDocumento1.ReadOnly = False
                End If
                If Not CBool(FTbl("ConFirmante").ToString) Then
                    TexFirmante.Text = ""
                    TexFirmante.ReadOnly = True
                Else
                    TexFirmante.ReadOnly = False
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnRegistrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRegistrar.Click
        Try
            ' Registrar el valor en caso de haber un tipo de valor seleccionado
            If CmbTipoValor.Text = "" Or CmbBanco.Text = "" Then
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VTipoValorBancoExtraccion")
                SubAbrirTblBDRgt2("SELECT * FROM VCtaCteBanco WHERE NombreBanco = '" & CmbBanco.Text & "' ORDER BY Fecha DESC")
                ' ATENCION: 30/05/2008 ES NECESARIO CREAR UN REGISTRO EN TABLA COMPROBANTE DE DINERO POR LAS RELACIONES DE TABLAS
                SubAbrirTblBDRgt3("SELECT * FROM VComprobanteDinero")
                Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
                ' valores
                FNTblRgt3("NombreComprobanteDinero") = CmtCDExtraccion
                FNTblRgt3("ClienteProveedorBancoES") = CmbBanco.Text
                FNTblRgt3("PtoVtaComprobante") = 0
                ' ATENCION: El Número no tiene decimales por lo tanto no hay que cambiar coma por punto
                FNTblRgt3("NumeroComprobante") = CLng(TexNumeroValor.Text)
                FNTblRgt3("MovimientoConCartera") = "No corresponde"
                FNTblRgt3("Fecha") = TexFechaPago.Text
                FNTblRgt3("Letra") = X
                FNTblRgt3("Referencia") = EXT
                FNTblRgt3("ConRecepciónValores") = True
                FNTblRgt3("ConCalculoPromedio") = False
                FNTblRgt3("ConImputarProducto") = False
                FNTblRgt3("OperacionEnCartera") = "Ninguna"
                FNTblRgt3("ConfiguracionImpresion") = "Pregunta"
                FNTblRgt3("TipoImpresora") = "No corresponde"
                FNTblRgt3("Copias") = 1
                FNTblRgt3("ImporteTotal") = Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                FNTblRgt3("Usuario") = UsuarioActual
                ' nueva fila a la tabla
                TTblRgt3.Rows.Add(FNTblRgt3)
                BDTblRgt3.Update(TTblRgt3)
                TTblRgt3.AcceptChanges()
                ' El registro del comprobate fue creado
                ' Generar la extracción
                Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                Dim FNTblRgt2 As DataRow = TTblRgt2.NewRow()
                ' Registrar ya que el valor no es mayor al faltante
                FNTblRgt("BancoPropio") = CmbBanco.Text
                FNTblRgt("NombreTipoValor") = CmbTipoValor.Text
                FNTblRgt("Referencia") = EXT
                FNTblRgt("PtoVtaComprobante") = 0
                ' ATENCION: El Número no tiene decimales por lo tanto no hay que cambiar coma por punto
                FNTblRgt("NumeroComprobante") = CLng(TexNumeroValor.Text)
                FNTblRgt("ClienteProveedorBancoES") = CmbBanco.Text
                FNTblRgt("Importe") = Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                If TexFechaEmision.ReadOnly Then
                    FNTblRgt("ConFecha") = False
                Else
                    FNTblRgt("ConFecha") = True
                    FNTblRgt("FechaEmision") = TexFechaEmision.Text
                End If
                FNTblRgt("FechaPago") = TexFechaPago.Text
                If TexBanco.ReadOnly Then
                    FNTblRgt("ConBanco") = False
                Else
                    FNTblRgt("ConBanco") = True
                    FNTblRgt("Banco") = TexBanco.Text
                End If
                If TexValorDocumento1.ReadOnly Then
                    FNTblRgt("ConValorDocumento1") = False
                Else
                    FNTblRgt("ConValorDocumento1") = True
                    FNTblRgt("ValorDocumento1") = TexValorDocumento1.Text
                End If
                FNTblRgt("Numero") = TexNumeroValor.Text
                If TexCuenta.ReadOnly Then
                    FNTblRgt("ConCuenta") = False
                Else
                    FNTblRgt("ConCuenta") = True
                    FNTblRgt("Cuenta") = TexCuenta.Text
                End If
                If TexFirmante.ReadOnly Then
                    FNTblRgt("ConFirmante") = False
                Else
                    FNTblRgt("ConFirmante") = True
                    FNTblRgt("Firmante") = TexFirmante.Text
                End If
                FNTblRgt("Usuario") = UsuarioActual
                FNTblRgt("Observacion") = TexObservacion.Text
                ' nueva fila a la tabla
                TTblRgt.Rows.Add(FNTblRgt)
                BDTblRgt.Update(TTblRgt)
                TTblRgt.AcceptChanges()
                ' El tipo de valor fue registrado con éxito
                ' Registrar en la cuenta corriente del banco
                If TTblRgt2.Rows.Count <> 0 Then
                    Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
                    '' Saber si se generó error
                    'If Not CBool(Err.Number) Then
                    ' Existe movimientos anteriores
                    FNTblRgt2("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString))
                    FNTblRgt2("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString)) - Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                Else
                    '' No existen movimientos anteiores
                    'Err.Clear()
                    FNTblRgt2("SaldoAnterior") = 0
                    FNTblRgt2("SaldoPosterior") = -Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                End If
                FNTblRgt2("NombreComprobanteDinero") = CmtCDExtraccion
                FNTblRgt2("Letra") = X
                FNTblRgt2("Referencia") = EXT
                FNTblRgt2("PtoVtaComprobante") = 0
                ' ATENCION: El Número no tiene decimales por lo tanto no hay que cambiar coma por punto
                FNTblRgt2("NumeroComprobante") = CLng(TexNumeroValor.Text)
                FNTblRgt2("NombreBanco") = CmbBanco.Text
                FNTblRgt2("Fecha") = TexFechaPago.Text
                FNTblRgt2("Hora") = CDate(Now.ToString("HH:mm:ss"))
                FNTblRgt2("Debito") = Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                ' nueva fila a la tabla
                TTblRgt2.Rows.Add(FNTblRgt2)
                BDTblRgt2.Update(TTblRgt2)
                TTblRgt2.AcceptChanges()
                ' Indicar resultado
                MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            SubCancelarEValorBanco()
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCancelarEValorBanco()
        Try
            ' Abrir registro en CD
            SubAbrirTblBDRgt3("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmtCDExtraccion & "' AND PtoVtaComprobante = 0 AND NumeroComprobante = " & CLng(TexNumeroValor.Text) & " ClienteProveedorBancoES = '" & CmbBanco.Text & "'")
            ' Eliminar los registros
            SubEliminarRegistrosTbl(TTblRgt3, BDTblRgt3)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexFechaEmision_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFechaEmision.KeyUp
        SubCondicionFecha(TexFechaEmision, e.KeyCode)
    End Sub

    Private Sub TexFechaPago_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFechaPago.KeyUp
        SubCondicionFecha(TexFechaPago, e.KeyCode)
    End Sub

    Private Sub TexImporteValor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexImporteValor.KeyPress
        SubCondicionNumeroReal(TexImporteValor, e.KeyChar)
    End Sub

    Private Sub TexNumeroValor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNumeroValor.KeyPress
        SubCondicionNumeroEntero(TexNumeroValor, e.KeyChar)
    End Sub

End Class
