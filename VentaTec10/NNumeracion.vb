Public Class NNumeracion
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
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Public WithEvents BtnModificarNumeracion As System.Windows.Forms.Button
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtComprobanteNumeracion As System.Windows.Forms.Label
    Friend WithEvents CmbComprobanteNumerado As System.Windows.Forms.ComboBox
    Friend WithEvents DisNumeracion As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComprobanteNuevo As System.Windows.Forms.Label
    Friend WithEvents CmbComprobanteNuevo As System.Windows.Forms.ComboBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents EqtPuntoVenta As System.Windows.Forms.Label
    Friend WithEvents TexPuntoVenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents TexNumero As System.Windows.Forms.TextBox
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    Public WithEvents BtnEliminarAnadido As System.Windows.Forms.Button
    Public WithEvents Imagen5 As System.Windows.Forms.PictureBox
    Friend WithEvents BtnAnadir As System.Windows.Forms.Button
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents CmbComprobanteAnadir As System.Windows.Forms.ComboBox
    Friend WithEvents EqtComprobanteAnadido As System.Windows.Forms.Label
    Friend WithEvents TblComprobante As System.Windows.Forms.ListView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnModificarNumeracion = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtComprobanteNumeracion = New System.Windows.Forms.Label
        Me.CmbComprobanteNumerado = New System.Windows.Forms.ComboBox
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.DisNumeracion = New System.Windows.Forms.GroupBox
        Me.EqtComprobanteNuevo = New System.Windows.Forms.Label
        Me.CmbComprobanteNuevo = New System.Windows.Forms.ComboBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtPuntoVenta = New System.Windows.Forms.Label
        Me.TexPuntoVenta = New System.Windows.Forms.TextBox
        Me.EqtNumero = New System.Windows.Forms.Label
        Me.TexNumero = New System.Windows.Forms.TextBox
        Me.DisValorImpuesto = New System.Windows.Forms.GroupBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.BtnEliminarAnadido = New System.Windows.Forms.Button
        Me.Imagen5 = New System.Windows.Forms.PictureBox
        Me.BtnAnadir = New System.Windows.Forms.Button
        Me.EqtComprobante = New System.Windows.Forms.Label
        Me.CmbComprobanteAnadir = New System.Windows.Forms.ComboBox
        Me.EqtComprobanteAnadido = New System.Windows.Forms.Label
        Me.TblComprobante = New System.Windows.Forms.ListView
        Me.DisComentario.SuspendLayout()
        Me.DisNumeracion.SuspendLayout()
        Me.DisValorImpuesto.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnModificarNumeracion
        '
        Me.BtnModificarNumeracion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificarNumeracion.BackColor = System.Drawing.SystemColors.Control
        Me.BtnModificarNumeracion.Cursor = Cursors.Default
        Me.BtnModificarNumeracion.Enabled = False
        Me.BtnModificarNumeracion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificarNumeracion.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnModificarNumeracion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnModificarNumeracion.Location = New System.Drawing.Point(504, 56)
        Me.BtnModificarNumeracion.Name = "BtnModificarNumeracion"
        Me.BtnModificarNumeracion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificarNumeracion.Size = New System.Drawing.Size(128, 32)
        Me.BtnModificarNumeracion.TabIndex = 9
        Me.BtnModificarNumeracion.Text = "&Modificar datos"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(552, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 170
        Me.Imagen1.TabStop = False
        '
        'EqtComprobanteNumeracion
        '
        Me.EqtComprobanteNumeracion.AutoSize = True
        Me.EqtComprobanteNumeracion.Location = New System.Drawing.Point(16, 8)
        Me.EqtComprobanteNumeracion.Name = "EqtComprobanteNumeracion"
        Me.EqtComprobanteNumeracion.Size = New System.Drawing.Size(122, 16)
        Me.EqtComprobanteNumeracion.TabIndex = 172
        Me.EqtComprobanteNumeracion.Text = "Selección numeración :"
        '
        'CmbComprobanteNumerado
        '
        Me.CmbComprobanteNumerado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobanteNumerado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobanteNumerado.Location = New System.Drawing.Point(160, 8)
        Me.CmbComprobanteNumerado.Name = "CmbComprobanteNumerado"
        Me.CmbComprobanteNumerado.Size = New System.Drawing.Size(320, 21)
        Me.CmbComprobanteNumerado.Sorted = True
        Me.CmbComprobanteNumerado.TabIndex = 0
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(16, 456)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(616, 64)
        Me.DisComentario.TabIndex = 176
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(600, 40)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Si no se configura numeración, no tiene el comprobante numeración automática. Los" & _
        " comprobantes añadidos, son aquellos que siguen con la numeración del comprobant" & _
        "e seleccionado. Si no se necesita ""Punto de venta"" se puede no ingresar un valor" & _
        "."
        '
        'BtnNuevo
        '
        Me.BtnNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNuevo.BackColor = System.Drawing.SystemColors.Control
        Me.BtnNuevo.Cursor = Cursors.Default
        Me.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnNuevo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnNuevo.Location = New System.Drawing.Point(504, 160)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(128, 24)
        Me.BtnNuevo.TabIndex = 10
        Me.BtnNuevo.Text = "&Alta de datos"
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(552, 120)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 187
        Me.Imagen3.TabStop = False
        '
        'BtnEliminar
        '
        Me.BtnEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnEliminar.Cursor = Cursors.Default
        Me.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnEliminar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnEliminar.Location = New System.Drawing.Point(504, 240)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(128, 24)
        Me.BtnEliminar.TabIndex = 11
        Me.BtnEliminar.Text = "&Elimnar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(552, 200)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 189
        Me.Imagen4.TabStop = False
        '
        'DisNumeracion
        '
        Me.DisNumeracion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisNumeracion.Controls.Add(Me.EqtComprobanteNuevo)
        Me.DisNumeracion.Controls.Add(Me.CmbComprobanteNuevo)
        Me.DisNumeracion.Controls.Add(Me.EqtObervacion)
        Me.DisNumeracion.Controls.Add(Me.TexUsuario)
        Me.DisNumeracion.Controls.Add(Me.EqtUsuario)
        Me.DisNumeracion.Controls.Add(Me.TexObservacion)
        Me.DisNumeracion.Controls.Add(Me.EqtPuntoVenta)
        Me.DisNumeracion.Controls.Add(Me.TexPuntoVenta)
        Me.DisNumeracion.Controls.Add(Me.EqtNumero)
        Me.DisNumeracion.Controls.Add(Me.TexNumero)
        Me.DisNumeracion.Controls.Add(Me.DisValorImpuesto)
        Me.DisNumeracion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisNumeracion.Location = New System.Drawing.Point(16, 40)
        Me.DisNumeracion.Name = "DisNumeracion"
        Me.DisNumeracion.Size = New System.Drawing.Size(472, 408)
        Me.DisNumeracion.TabIndex = 190
        Me.DisNumeracion.TabStop = False
        Me.DisNumeracion.Text = "Numeración del comprobante seleccionado"
        '
        'EqtComprobanteNuevo
        '
        Me.EqtComprobanteNuevo.AutoSize = True
        Me.EqtComprobanteNuevo.Location = New System.Drawing.Point(12, 32)
        Me.EqtComprobanteNuevo.Name = "EqtComprobanteNuevo"
        Me.EqtComprobanteNuevo.Size = New System.Drawing.Size(129, 16)
        Me.EqtComprobanteNuevo.TabIndex = 202
        Me.EqtComprobanteNuevo.Text = "Selección comprobante :"
        '
        'CmbComprobanteNuevo
        '
        Me.CmbComprobanteNuevo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobanteNuevo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobanteNuevo.Location = New System.Drawing.Point(156, 32)
        Me.CmbComprobanteNuevo.Name = "CmbComprobanteNuevo"
        Me.CmbComprobanteNuevo.Size = New System.Drawing.Size(296, 21)
        Me.CmbComprobanteNuevo.Sorted = True
        Me.CmbComprobanteNuevo.TabIndex = 192
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(12, 128)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 199
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(156, 160)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(168, 20)
        Me.TexUsuario.TabIndex = 200
        Me.TexUsuario.Text = ""
        '
        'EqtUsuario
        '
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(12, 160)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 201
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(156, 128)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(296, 20)
        Me.TexObservacion.TabIndex = 195
        Me.TexObservacion.Text = ""
        '
        'EqtPuntoVenta
        '
        Me.EqtPuntoVenta.AutoSize = True
        Me.EqtPuntoVenta.Location = New System.Drawing.Point(12, 64)
        Me.EqtPuntoVenta.Name = "EqtPuntoVenta"
        Me.EqtPuntoVenta.Size = New System.Drawing.Size(86, 16)
        Me.EqtPuntoVenta.TabIndex = 198
        Me.EqtPuntoVenta.Text = "Punto de venta :"
        '
        'TexPuntoVenta
        '
        Me.TexPuntoVenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPuntoVenta.Location = New System.Drawing.Point(156, 64)
        Me.TexPuntoVenta.MaxLength = 4
        Me.TexPuntoVenta.Name = "TexPuntoVenta"
        Me.TexPuntoVenta.Size = New System.Drawing.Size(168, 20)
        Me.TexPuntoVenta.TabIndex = 193
        Me.TexPuntoVenta.Text = "0"
        Me.TexPuntoVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.Location = New System.Drawing.Point(12, 96)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(112, 16)
        Me.EqtNumero.TabIndex = 197
        Me.EqtNumero.Text = "Próximo número (R) :"
        '
        'TexNumero
        '
        Me.TexNumero.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNumero.Location = New System.Drawing.Point(156, 96)
        Me.TexNumero.MaxLength = 8
        Me.TexNumero.Name = "TexNumero"
        Me.TexNumero.Size = New System.Drawing.Size(168, 20)
        Me.TexNumero.TabIndex = 194
        Me.TexNumero.Text = "0"
        Me.TexNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DisValorImpuesto
        '
        Me.DisValorImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValorImpuesto.Controls.Add(Me.Label1)
        Me.DisValorImpuesto.Controls.Add(Me.BtnEliminarAnadido)
        Me.DisValorImpuesto.Controls.Add(Me.Imagen5)
        Me.DisValorImpuesto.Controls.Add(Me.BtnAnadir)
        Me.DisValorImpuesto.Controls.Add(Me.EqtComprobante)
        Me.DisValorImpuesto.Controls.Add(Me.CmbComprobanteAnadir)
        Me.DisValorImpuesto.Controls.Add(Me.EqtComprobanteAnadido)
        Me.DisValorImpuesto.Controls.Add(Me.TblComprobante)
        Me.DisValorImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValorImpuesto.Location = New System.Drawing.Point(12, 200)
        Me.DisValorImpuesto.Name = "DisValorImpuesto"
        Me.DisValorImpuesto.Size = New System.Drawing.Size(448, 192)
        Me.DisValorImpuesto.TabIndex = 196
        Me.DisValorImpuesto.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label1.Location = New System.Drawing.Point(16, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(339, 16)
        Me.Label1.TabIndex = 203
        Me.Label1.Text = "Selección de comprobante a añadir del comprobante seleccionado"
        '
        'BtnEliminarAnadido
        '
        Me.BtnEliminarAnadido.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminarAnadido.Enabled = False
        Me.BtnEliminarAnadido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminarAnadido.Location = New System.Drawing.Point(336, 88)
        Me.BtnEliminarAnadido.Name = "BtnEliminarAnadido"
        Me.BtnEliminarAnadido.Size = New System.Drawing.Size(96, 24)
        Me.BtnEliminarAnadido.TabIndex = 8
        Me.BtnEliminarAnadido.Text = "&Eliminar comprob."
        '
        'Imagen5
        '
        Me.Imagen5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen5.Cursor = Cursors.Default
        Me.Imagen5.Location = New System.Drawing.Point(376, 16)
        Me.Imagen5.Name = "Imagen5"
        Me.Imagen5.Size = New System.Drawing.Size(32, 32)
        Me.Imagen5.TabIndex = 83
        Me.Imagen5.TabStop = False
        '
        'BtnAnadir
        '
        Me.BtnAnadir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnAnadir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnAnadir.Location = New System.Drawing.Point(336, 56)
        Me.BtnAnadir.Name = "BtnAnadir"
        Me.BtnAnadir.Size = New System.Drawing.Size(96, 24)
        Me.BtnAnadir.TabIndex = 7
        Me.BtnAnadir.Text = "&Añadir comprob."
        '
        'EqtComprobante
        '
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.Location = New System.Drawing.Point(24, 32)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(173, 16)
        Me.EqtComprobante.TabIndex = 70
        Me.EqtComprobante.Text = "Selección comprobante a añadir :"
        '
        'CmbComprobanteAnadir
        '
        Me.CmbComprobanteAnadir.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobanteAnadir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobanteAnadir.Location = New System.Drawing.Point(16, 48)
        Me.CmbComprobanteAnadir.Name = "CmbComprobanteAnadir"
        Me.CmbComprobanteAnadir.Size = New System.Drawing.Size(304, 21)
        Me.CmbComprobanteAnadir.Sorted = True
        Me.CmbComprobanteAnadir.TabIndex = 5
        '
        'EqtComprobanteAnadido
        '
        Me.EqtComprobanteAnadido.AutoSize = True
        Me.EqtComprobanteAnadido.Location = New System.Drawing.Point(24, 80)
        Me.EqtComprobanteAnadido.Name = "EqtComprobanteAnadido"
        Me.EqtComprobanteAnadido.Size = New System.Drawing.Size(134, 16)
        Me.EqtComprobanteAnadido.TabIndex = 68
        Me.EqtComprobanteAnadido.Text = "Comprobantes añadidos :"
        '
        'TblComprobante
        '
        Me.TblComprobante.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblComprobante.Location = New System.Drawing.Point(16, 96)
        Me.TblComprobante.MultiSelect = False
        Me.TblComprobante.Name = "TblComprobante"
        Me.TblComprobante.Size = New System.Drawing.Size(304, 80)
        Me.TblComprobante.Sorting = System.Windows.Forms.SortOrder.Ascending
        Me.TblComprobante.TabIndex = 6
        Me.TblComprobante.View = System.Windows.Forms.View.Details
        '
        'NNumeracion
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(648, 534)
        Me.Controls.Add(Me.DisNumeracion)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.EqtComprobanteNumeracion)
        Me.Controls.Add(Me.CmbComprobanteNumerado)
        Me.Controls.Add(Me.BtnModificarNumeracion)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NNumeracion"
        Me.Text = "Nuevo/Modificar/Eliminar Numeración de comprobantes"
        Me.DisComentario.ResumeLayout(False)
        Me.DisNumeracion.ResumeLayout(False)
        Me.DisValorImpuesto.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionComprobanteNumeracion As String
  Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean

  Private Sub NNumeracion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "123d")
    SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
    SubIconRegistrar(Imagen5)
    ' Manejo de datos combinada
    CambioInterno = False
    SeleccionComprobanteNumeracion = ""
    ' Inicializar tabla
    With TblComprobante
      .FullRowSelect = True
      With .Columns
        .Add("Comprobante añadido", 260, HorizontalAlignment.Left)
      End With
    End With
  End Sub

  Private Sub NNumeracion_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
        e.Cancel = True
      End If
    Else
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(18).Enabled = True
      CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End If
  End Sub

  Private Sub NNumeracion_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub NNumeracion_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VNumeracionCP")
      SubAbrirTblBD4("SELECT * FROM VNumeracionCD")
      SubAbrirTblBD2("SELECT * FROM VTipoComprobanteDinero")
      SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProducto")
      ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
      '' Limpiar controles
      'SubLimpiarTex()
      ' combinada comprobantes
      CmbComprobanteNumerado.Items.Clear()
      ' Comprobantes de producto
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbComprobanteNumerado.Items.Add(CP & Separador & FTbl("NombreComprobante").ToString)
      Next
      ' Comprobantes de dinero
      For Ciclo = 0 To TTbl4.Rows.Count - 1
        Dim FTbl4 As DataRow = TTbl4.Rows(Ciclo)
        CmbComprobanteNumerado.Items.Add(CD & Separador & FTbl4("NombreComprobante").ToString)
      Next
      ' combinadas comprobantes de dinero
      CmbComprobanteAnadir.Items.Clear()
      CmbComprobanteNuevo.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        CmbComprobanteAnadir.Items.Add(CD & Separador & FTbl2("NombreComprobanteDinero").ToString)
        CmbComprobanteNuevo.Items.Add(CD & Separador & FTbl2("NombreComprobanteDinero").ToString)
      Next
      ' combinadas comprobantes de producto
      For Ciclo = 0 To TTbl3.Rows.Count - 1
        Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
        CmbComprobanteNuevo.Items.Add(CP & Separador & FTbl3("NombreComprobanteProducto").ToString)
        CmbComprobanteAnadir.Items.Add(CP & Separador & FTbl3("NombreComprobanteProducto").ToString)
      Next
      If SeleccionComprobanteNumeracion <> "" Then
        CambioInterno = True
        CmbComprobanteNumerado.Text = SeleccionComprobanteNumeracion
        CambioInterno = False
      End If
      ' inicialización
      DatosNoGuardados = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    TblComprobante.Items.Clear()
  End Sub

  Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
    Dim Continuar As Boolean = True
    Try
      ' Si la combinada de selección de numeración no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      ' Saber también si está configurado preguntar
      If CmbComprobanteNuevo.Text <> "" And PreguntarCrearModificar Then
        ' La combinada no está vacía y configurado para preguntar
        If MessageBox.Show(CmtPreguntaCrear, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          Continuar = True
        Else
          Continuar = False
        End If
      End If
      ' Si el usuario decidió continuar, se sigue con el proceso
      If Continuar Then
        Cursor = Cursors.WaitCursor
        If CmbComprobanteNuevo.Text.Substring(0, 2) = CP Then
          SubAbrirTblBD("SELECT * FROM VNumeracionCP")
        Else
          SubAbrirTblBD("SELECT * FROM VNumeracionCD")
        End If
        Dim FNTbl As DataRow = TTbl.NewRow()
        ' Verificar que TexNumero no sea cero
        If CLng(TexNumero.Text) = 0 Then
          MessageBox.Show(CmtNumeroNoCero, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
          FNTbl("NombreComprobante") = CmbComprobanteNuevo.Text.Substring(5, Len(CmbComprobanteNuevo.Text) - 5)
          FNTbl("NumeroPtoVenta") = CInt(TexPuntoVenta.Text)
          FNTbl("NumeroComprobante") = CLng(TexNumero.Text)
          FNTbl("Usuario") = UsuarioActual
          FNTbl("Observacion") = TexObservacion.Text
          ' nueva fila a la tabla
          TTbl.Rows.Add(FNTbl)
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' valor a combinada
          CmbComprobanteNumerado.Items.Add(CmbComprobanteNuevo.Text)
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
        End If
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbComprobanteNumerado_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobanteNumerado.SelectedIndexChanged
    Dim Ciclo As Int32
    Dim Fila As Int32
    Try
      If CmbComprobanteNumerado.Text <> "" Then
        Cursor = Cursors.WaitCursor
        If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
          SubAbrirTblBD("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
          SubAbrirTblBD2("SELECT * FROM VNumeracionAnadidoCP WHERE ComprobantePrincipal = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
        Else
          SubAbrirTblBD("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
          SubAbrirTblBD2("SELECT * FROM VNumeracionAnadidoCD WHERE ComprobantePrincipal = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
        End If
        Dim FTbl As DataRow = TTbl.Rows(0)
        CmbComprobanteNuevo.Text = CmbComprobanteNumerado.Text
        TexPuntoVenta.Text = FTbl("NumeroPtoVenta").ToString
        TexNumero.Text = FTbl("NumeroComprobante").ToString
        TexUsuario.Text = FTbl("Usuario").ToString
        TexObservacion.Text = FTbl("Observacion").ToString
        ' Visualizar comprobantes añadidos
        With TblComprobante
          .Items.Clear()
          For Ciclo = 0 To TTbl2.Rows.Count - 1
            Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
            Fila = .Items.Count - 1
            If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
              .Items.Add(CP & Separador & FTbl2("ComprobanteAnadido").ToString, Fila)
            Else
              .Items.Add(CD & Separador & FTbl2("ComprobanteAnadido").ToString, Fila)
            End If
          Next
        End With
        TexNumero.Focus()
        BtnModificarNumeracion.Enabled = True
        DatosNoGuardados = False
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub BtnModificarNumeracion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificarNumeracion.Click
    Dim Continuar As Boolean = True
    Try
      ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
      If CmbComprobanteNumerado.Text = "" Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' confirmar modificación, si indica configuración
        If PreguntarCrearModificar Then
          If MessageBox.Show(CmtPreguntaModificar, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
            Continuar = True
          Else
            Continuar = False
          End If
        End If
        ' Si el usuario decidió continuar, se sigue con el proceso
        If Continuar Then
          Cursor = Cursors.WaitCursor
          ' Abrir tabla
          If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
            SubAbrirTblBD("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
          Else
            SubAbrirTblBD("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
          End If
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Verificar que TexNumero no sea cero
          If CLng(TexNumero.Text) = 0 Then
            MessageBox.Show(CmtNumeroNoCero, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
          Else
            ' Registrar las modificaciones
            FTbl("NumeroPtoVenta") = TexPuntoVenta.Text
            FTbl("NumeroComprobante") = TexNumero.Text
            FTbl("Usuario") = UsuarioActual
            FTbl("Observacion") = TexObservacion.Text
            ' datos a base
            BDTbl.Update(TTbl)
            TTbl.AcceptChanges()
            ' Indicar éxito
            MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ' Deshabilitar la funcion no guardados
            DatosNoGuardados = False
          End If
          Cursor = Cursors.Default
        End If
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnAnadir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAnadir.Click
    Dim Fila As Int32
    Try
      If CmbComprobanteNumerado.Text = "" Or CmbComprobanteAnadir.Text = "" Then
        ' Falta dato requerido
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' tabla numeración añadida
        Cursor = Cursors.WaitCursor
        If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
          SubAbrirTblBD("SELECT * FROM VNumeracionAnadidoCP")
        Else
          SubAbrirTblBD("SELECT * FROM VNumeracionAnadidoCD")
        End If
        Dim FNTbl As DataRow = TTbl.NewRow()
        FNTbl("ComprobantePrincipal") = Mid(CmbComprobanteNumerado.Text, InStr(CmbComprobanteNumerado.Text, Separador) + 3)
        FNTbl("ComprobanteAnadido") = Mid(CmbComprobanteAnadir.Text, InStr(CmbComprobanteAnadir.Text, Separador) + 3)
        ' nueva fila a la tabla
        TTbl.Rows.Add(FNTbl)
        ' datos en la base
        BDTbl.Update(TTbl)
        TTbl.AcceptChanges()
        ' Agregar comprobante a la tabla
        With TblComprobante
          Fila = .Items.Count - 1
          .Items.Add(CmbComprobanteAnadir.Text, Fila)
        End With
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub TexNumero_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNumero.KeyPress
    SubCondicionNumeroEntero(TexNumero, e.KeyChar)
  End Sub

  Private Sub TexObservacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexNumero_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNumero.TextChanged
    DatosNoGuardados = True
    If TexNumero.Text = "" Then TexNumero.Text = "0"
  End Sub

  Private Sub TexPuntoVenta_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexPuntoVenta.TextChanged
    DatosNoGuardados = True
    If TexPuntoVenta.Text = "" Then TexPuntoVenta.Text = "0"
  End Sub

  Private Sub TexPuntoVenta_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPuntoVenta.KeyPress
    SubCondicionNumeroEntero(TexPuntoVenta, e.KeyChar)
  End Sub

  Private Sub TblComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblComprobante.SelectedIndexChanged
    If TblComprobante.SelectedItems.Count > 0 Then
      BtnEliminarAnadido.Enabled = True
    Else
      BtnEliminarAnadido.Enabled = False
    End If
  End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de numeración está vacía, no es posible eliminar
      If CmbComprobanteNumerado.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' En caso de querer eliminar la numeración de compesaación alertar
        If CmbComprobanteNumerado.Text = CD & Separador & CmtCDCompensacion Then
          ' Se seleccionó la compensación
          ' No borrar
          MessageBox.Show(CmtNoBorrarNumeración, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
          ' Preguntar para confirmar la eliminación
          If MessageBox.Show(CmtEliminar & "de la numeración del comprobante " & StrConv(CmbComprobanteNumerado.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
            If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
              SubAbrirTblBD("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
            Else
              SubAbrirTblBD("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
            End If
            ' Saber existencia de registro
            Dim FTbl As DataRow = TTbl.Rows(0)
            ' Eliminar registro
            FTbl.Delete()
            BDTbl.Update(TTbl)
            TTbl.AcceptChanges()
            ' Borrar registro en pantalla
            SubLimpiarTex()
            ' Borrar la numeración en la combinada
            CmbComprobanteNumerado.Items.Remove(CmbComprobanteNumerado.Text)
            ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
            '' Indicar que fue con éxito
            'MessageBox.Show(CmtEliminado, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ' Deshabilitar la funcion no guardados
            DatosNoGuardados = False
          End If
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnEliminarAnadido_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEliminarAnadido.Click
    Try
      ' Si la tabla seleccion de numeración añadida está vacía, no es posible eliminar
      If TblComprobante.SelectedItems.Count = 0 Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "del añadido del comprobante " & StrConv(TblComprobante.SelectedItems(0).Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
            SubAbrirTblBD("SELECT * FROM VNumeracionAnadidoCP WHERE ComprobantePrincipal = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "' AND ComprobanteAnadido = '" & TblComprobante.SelectedItems(0).Text.Substring(5, TblComprobante.SelectedItems(0).Text.Length - 5) & "'")
          Else
            SubAbrirTblBD("SELECT * FROM VNumeracionAnadidoCD WHERE ComprobantePrincipal = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "' AND ComprobanteAnadido = '" & TblComprobante.SelectedItems(0).Text.Substring(5, TblComprobante.SelectedItems(0).Text.Length - 5) & "'")
          End If
          ' Saber existencia de registro
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar la numeración añadida de la tabla
          With TblComprobante
            Dim Item As System.Windows.Forms.ListViewItem
            For Each Item In .SelectedItems
              .Items.Remove(Item)
            Next
          End With
          ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
          '' Indicar que fue con éxito
          'MessageBox.Show(CmtEliminado, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbComprobanteNuevo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobanteNuevo.SelectedIndexChanged
    TblComprobante.Items.Clear()
  End Sub

End Class
