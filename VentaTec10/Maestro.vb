Public Class Maestro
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
    Public WithEvents BtnNProveedor As System.Windows.Forms.Button
    Public WithEvents BtnNCliente As System.Windows.Forms.Button
    Public WithEvents BtnNComprobanteProducto As System.Windows.Forms.Button
    Public WithEvents BtnNProducto As System.Windows.Forms.Button
    Public WithEvents BtnNPrecioLista As System.Windows.Forms.Button
    Public WithEvents BtnNComprobanteDinero As System.Windows.Forms.Button
    Public WithEvents Imagen6 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen5 As System.Windows.Forms.PictureBox
    Public WithEvents DisDato As System.Windows.Forms.GroupBox
    Public WithEvents DisComprobante As System.Windows.Forms.GroupBox
    Public WithEvents BtnEComprobanteDinero As System.Windows.Forms.Button
    Public WithEvents Imagen7 As System.Windows.Forms.PictureBox
    Public WithEvents BtnEComprobanteProducto As System.Windows.Forms.Button
    Public WithEvents BtnCSaldoProveedor As System.Windows.Forms.Button
    Public WithEvents BtnCSaldoCliente As System.Windows.Forms.Button
    Public WithEvents Imagen10 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen9 As System.Windows.Forms.PictureBox
    Public WithEvents DisTarea As System.Windows.Forms.GroupBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen8 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen11 As System.Windows.Forms.PictureBox
    Public WithEvents BtnCSaldoBanco As System.Windows.Forms.Button
  Friend WithEvents VnlEmailMundoTec As System.Windows.Forms.LinkLabel
  Friend WithEvents WebComunicacion As System.Windows.Forms.WebBrowser
    Public WithEvents EqtNota As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.DisDato = New System.Windows.Forms.GroupBox()
    Me.BtnNPrecioLista = New System.Windows.Forms.Button()
    Me.BtnNProducto = New System.Windows.Forms.Button()
    Me.BtnNProveedor = New System.Windows.Forms.Button()
    Me.BtnNCliente = New System.Windows.Forms.Button()
    Me.BtnNComprobanteDinero = New System.Windows.Forms.Button()
    Me.BtnNComprobanteProducto = New System.Windows.Forms.Button()
    Me.Imagen6 = New System.Windows.Forms.PictureBox()
    Me.Imagen5 = New System.Windows.Forms.PictureBox()
    Me.Imagen4 = New System.Windows.Forms.PictureBox()
    Me.Imagen3 = New System.Windows.Forms.PictureBox()
    Me.Imagen2 = New System.Windows.Forms.PictureBox()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.DisComprobante = New System.Windows.Forms.GroupBox()
    Me.BtnEComprobanteDinero = New System.Windows.Forms.Button()
    Me.BtnEComprobanteProducto = New System.Windows.Forms.Button()
    Me.Imagen8 = New System.Windows.Forms.PictureBox()
    Me.Imagen7 = New System.Windows.Forms.PictureBox()
    Me.DisTarea = New System.Windows.Forms.GroupBox()
    Me.BtnCSaldoBanco = New System.Windows.Forms.Button()
    Me.BtnCSaldoProveedor = New System.Windows.Forms.Button()
    Me.BtnCSaldoCliente = New System.Windows.Forms.Button()
    Me.Imagen11 = New System.Windows.Forms.PictureBox()
    Me.Imagen10 = New System.Windows.Forms.PictureBox()
    Me.Imagen9 = New System.Windows.Forms.PictureBox()
    Me.VnlEmailMundoTec = New System.Windows.Forms.LinkLabel()
    Me.EqtNota = New System.Windows.Forms.Label()
    Me.WebComunicacion = New System.Windows.Forms.WebBrowser()
    Me.DisDato.SuspendLayout()
    CType(Me.Imagen6, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen5, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen2, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisComprobante.SuspendLayout()
    CType(Me.Imagen8, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen7, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisTarea.SuspendLayout()
    CType(Me.Imagen11, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen10, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen9, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'DisDato
    '
    Me.DisDato.BackColor = System.Drawing.SystemColors.Control
    Me.DisDato.Controls.Add(Me.BtnNPrecioLista)
    Me.DisDato.Controls.Add(Me.BtnNProducto)
    Me.DisDato.Controls.Add(Me.BtnNProveedor)
    Me.DisDato.Controls.Add(Me.BtnNCliente)
    Me.DisDato.Controls.Add(Me.BtnNComprobanteDinero)
    Me.DisDato.Controls.Add(Me.BtnNComprobanteProducto)
    Me.DisDato.Controls.Add(Me.Imagen6)
    Me.DisDato.Controls.Add(Me.Imagen5)
    Me.DisDato.Controls.Add(Me.Imagen4)
    Me.DisDato.Controls.Add(Me.Imagen3)
    Me.DisDato.Controls.Add(Me.Imagen2)
    Me.DisDato.Controls.Add(Me.Imagen1)
    Me.DisDato.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisDato.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.DisDato.ForeColor = System.Drawing.SystemColors.ControlText
    Me.DisDato.Location = New System.Drawing.Point(8, 53)
    Me.DisDato.Name = "DisDato"
    Me.DisDato.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.DisDato.Size = New System.Drawing.Size(248, 313)
    Me.DisDato.TabIndex = 26
    Me.DisDato.TabStop = False
    Me.DisDato.Text = "Datos"
    '
    'BtnNPrecioLista
    '
    Me.BtnNPrecioLista.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNPrecioLista.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNPrecioLista.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNPrecioLista.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNPrecioLista.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNPrecioLista.Location = New System.Drawing.Point(46, 272)
    Me.BtnNPrecioLista.Name = "BtnNPrecioLista"
    Me.BtnNPrecioLista.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNPrecioLista.Size = New System.Drawing.Size(187, 33)
    Me.BtnNPrecioLista.TabIndex = 5
    Me.BtnNPrecioLista.Text = "Nuevo/Modificar/Eliminar Pre&cios por lista"
    Me.BtnNPrecioLista.UseVisualStyleBackColor = False
    '
    'BtnNProducto
    '
    Me.BtnNProducto.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNProducto.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNProducto.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNProducto.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNProducto.Location = New System.Drawing.Point(46, 224)
    Me.BtnNProducto.Name = "BtnNProducto"
    Me.BtnNProducto.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNProducto.Size = New System.Drawing.Size(187, 33)
    Me.BtnNProducto.TabIndex = 4
    Me.BtnNProducto.Text = "Nuevo/Modificar/Eliminar pr&oducto"
    Me.BtnNProducto.UseVisualStyleBackColor = False
    '
    'BtnNProveedor
    '
    Me.BtnNProveedor.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNProveedor.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNProveedor.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNProveedor.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNProveedor.Location = New System.Drawing.Point(46, 176)
    Me.BtnNProveedor.Name = "BtnNProveedor"
    Me.BtnNProveedor.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNProveedor.Size = New System.Drawing.Size(187, 33)
    Me.BtnNProveedor.TabIndex = 3
    Me.BtnNProveedor.Text = "&Nuevo/Modificar/Eliminar &proveedor"
    Me.BtnNProveedor.UseVisualStyleBackColor = False
    '
    'BtnNCliente
    '
    Me.BtnNCliente.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNCliente.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNCliente.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNCliente.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNCliente.Location = New System.Drawing.Point(46, 120)
    Me.BtnNCliente.Name = "BtnNCliente"
    Me.BtnNCliente.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNCliente.Size = New System.Drawing.Size(187, 33)
    Me.BtnNCliente.TabIndex = 2
    Me.BtnNCliente.Text = "Nuevo/Modificar/&Eliminar cliente"
    Me.BtnNCliente.UseVisualStyleBackColor = False
    '
    'BtnNComprobanteDinero
    '
    Me.BtnNComprobanteDinero.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNComprobanteDinero.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNComprobanteDinero.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNComprobanteDinero.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNComprobanteDinero.Location = New System.Drawing.Point(46, 72)
    Me.BtnNComprobanteDinero.Name = "BtnNComprobanteDinero"
    Me.BtnNComprobanteDinero.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNComprobanteDinero.Size = New System.Drawing.Size(187, 33)
    Me.BtnNComprobanteDinero.TabIndex = 1
    Me.BtnNComprobanteDinero.Text = "Nuevo/&Modificar/Eliminar config. comprobante de dinero"
    Me.BtnNComprobanteDinero.UseVisualStyleBackColor = False
    '
    'BtnNComprobanteProducto
    '
    Me.BtnNComprobanteProducto.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNComprobanteProducto.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNComprobanteProducto.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNComprobanteProducto.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNComprobanteProducto.Location = New System.Drawing.Point(46, 24)
    Me.BtnNComprobanteProducto.Name = "BtnNComprobanteProducto"
    Me.BtnNComprobanteProducto.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNComprobanteProducto.Size = New System.Drawing.Size(187, 33)
    Me.BtnNComprobanteProducto.TabIndex = 0
    Me.BtnNComprobanteProducto.Text = "&Nuevo/Modificar/Eliminar config. comprobante de producto"
    Me.BtnNComprobanteProducto.UseVisualStyleBackColor = False
    '
    'Imagen6
    '
    Me.Imagen6.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen6.Location = New System.Drawing.Point(8, 272)
    Me.Imagen6.Name = "Imagen6"
    Me.Imagen6.Size = New System.Drawing.Size(32, 32)
    Me.Imagen6.TabIndex = 7
    Me.Imagen6.TabStop = False
    '
    'Imagen5
    '
    Me.Imagen5.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen5.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.Imagen5.Location = New System.Drawing.Point(8, 224)
    Me.Imagen5.Name = "Imagen5"
    Me.Imagen5.Size = New System.Drawing.Size(32, 32)
    Me.Imagen5.TabIndex = 8
    Me.Imagen5.TabStop = False
    '
    'Imagen4
    '
    Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen4.Location = New System.Drawing.Point(8, 176)
    Me.Imagen4.Name = "Imagen4"
    Me.Imagen4.Size = New System.Drawing.Size(32, 32)
    Me.Imagen4.TabIndex = 9
    Me.Imagen4.TabStop = False
    '
    'Imagen3
    '
    Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen3.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.Imagen3.Location = New System.Drawing.Point(8, 120)
    Me.Imagen3.Name = "Imagen3"
    Me.Imagen3.Size = New System.Drawing.Size(32, 32)
    Me.Imagen3.TabIndex = 10
    Me.Imagen3.TabStop = False
    '
    'Imagen2
    '
    Me.Imagen2.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen2.Location = New System.Drawing.Point(8, 72)
    Me.Imagen2.Name = "Imagen2"
    Me.Imagen2.Size = New System.Drawing.Size(32, 32)
    Me.Imagen2.TabIndex = 11
    Me.Imagen2.TabStop = False
    '
    'Imagen1
    '
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(8, 24)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 12
    Me.Imagen1.TabStop = False
    '
    'DisComprobante
    '
    Me.DisComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComprobante.BackColor = System.Drawing.SystemColors.Control
    Me.DisComprobante.Controls.Add(Me.BtnEComprobanteDinero)
    Me.DisComprobante.Controls.Add(Me.BtnEComprobanteProducto)
    Me.DisComprobante.Controls.Add(Me.Imagen8)
    Me.DisComprobante.Controls.Add(Me.Imagen7)
    Me.DisComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComprobante.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.DisComprobante.ForeColor = System.Drawing.SystemColors.ControlText
    Me.DisComprobante.Location = New System.Drawing.Point(269, 53)
    Me.DisComprobante.Name = "DisComprobante"
    Me.DisComprobante.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.DisComprobante.Size = New System.Drawing.Size(265, 112)
    Me.DisComprobante.TabIndex = 27
    Me.DisComprobante.TabStop = False
    Me.DisComprobante.Text = "Comprobantes"
    '
    'BtnEComprobanteDinero
    '
    Me.BtnEComprobanteDinero.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnEComprobanteDinero.BackColor = System.Drawing.SystemColors.Control
    Me.BtnEComprobanteDinero.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnEComprobanteDinero.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnEComprobanteDinero.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnEComprobanteDinero.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnEComprobanteDinero.Location = New System.Drawing.Point(48, 72)
    Me.BtnEComprobanteDinero.Name = "BtnEComprobanteDinero"
    Me.BtnEComprobanteDinero.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnEComprobanteDinero.Size = New System.Drawing.Size(209, 33)
    Me.BtnEComprobanteDinero.TabIndex = 7
    Me.BtnEComprobanteDinero.Text = "Emitir comprobante de &dinero"
    Me.BtnEComprobanteDinero.UseVisualStyleBackColor = False
    '
    'BtnEComprobanteProducto
    '
    Me.BtnEComprobanteProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnEComprobanteProducto.BackColor = System.Drawing.SystemColors.Control
    Me.BtnEComprobanteProducto.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnEComprobanteProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnEComprobanteProducto.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnEComprobanteProducto.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnEComprobanteProducto.Location = New System.Drawing.Point(48, 24)
    Me.BtnEComprobanteProducto.Name = "BtnEComprobanteProducto"
    Me.BtnEComprobanteProducto.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnEComprobanteProducto.Size = New System.Drawing.Size(209, 33)
    Me.BtnEComprobanteProducto.TabIndex = 6
    Me.BtnEComprobanteProducto.Text = "Emitir comprobante de &producto"
    Me.BtnEComprobanteProducto.UseVisualStyleBackColor = False
    '
    'Imagen8
    '
    Me.Imagen8.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen8.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.Imagen8.Location = New System.Drawing.Point(8, 72)
    Me.Imagen8.Name = "Imagen8"
    Me.Imagen8.Size = New System.Drawing.Size(32, 32)
    Me.Imagen8.TabIndex = 11
    Me.Imagen8.TabStop = False
    '
    'Imagen7
    '
    Me.Imagen7.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen7.Location = New System.Drawing.Point(8, 24)
    Me.Imagen7.Name = "Imagen7"
    Me.Imagen7.Size = New System.Drawing.Size(32, 32)
    Me.Imagen7.TabIndex = 12
    Me.Imagen7.TabStop = False
    '
    'DisTarea
    '
    Me.DisTarea.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisTarea.BackColor = System.Drawing.SystemColors.Control
    Me.DisTarea.Controls.Add(Me.BtnCSaldoBanco)
    Me.DisTarea.Controls.Add(Me.BtnCSaldoProveedor)
    Me.DisTarea.Controls.Add(Me.BtnCSaldoCliente)
    Me.DisTarea.Controls.Add(Me.Imagen11)
    Me.DisTarea.Controls.Add(Me.Imagen10)
    Me.DisTarea.Controls.Add(Me.Imagen9)
    Me.DisTarea.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisTarea.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.DisTarea.ForeColor = System.Drawing.SystemColors.ControlText
    Me.DisTarea.Location = New System.Drawing.Point(269, 181)
    Me.DisTarea.Name = "DisTarea"
    Me.DisTarea.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.DisTarea.Size = New System.Drawing.Size(265, 184)
    Me.DisTarea.TabIndex = 28
    Me.DisTarea.TabStop = False
    Me.DisTarea.Text = "Tareas"
    '
    'BtnCSaldoBanco
    '
    Me.BtnCSaldoBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCSaldoBanco.BackColor = System.Drawing.SystemColors.Control
    Me.BtnCSaldoBanco.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnCSaldoBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCSaldoBanco.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnCSaldoBanco.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnCSaldoBanco.Location = New System.Drawing.Point(48, 128)
    Me.BtnCSaldoBanco.Name = "BtnCSaldoBanco"
    Me.BtnCSaldoBanco.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnCSaldoBanco.Size = New System.Drawing.Size(209, 33)
    Me.BtnCSaldoBanco.TabIndex = 10
    Me.BtnCSaldoBanco.Text = "Consulta &saldos de bancos y cajas"
    Me.BtnCSaldoBanco.UseVisualStyleBackColor = False
    '
    'BtnCSaldoProveedor
    '
    Me.BtnCSaldoProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCSaldoProveedor.BackColor = System.Drawing.SystemColors.Control
    Me.BtnCSaldoProveedor.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnCSaldoProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCSaldoProveedor.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnCSaldoProveedor.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnCSaldoProveedor.Location = New System.Drawing.Point(48, 80)
    Me.BtnCSaldoProveedor.Name = "BtnCSaldoProveedor"
    Me.BtnCSaldoProveedor.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnCSaldoProveedor.Size = New System.Drawing.Size(209, 33)
    Me.BtnCSaldoProveedor.TabIndex = 9
    Me.BtnCSaldoProveedor.Text = "Consulta saldos acreedores &proveedores"
    Me.BtnCSaldoProveedor.UseVisualStyleBackColor = False
    '
    'BtnCSaldoCliente
    '
    Me.BtnCSaldoCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCSaldoCliente.BackColor = System.Drawing.SystemColors.Control
    Me.BtnCSaldoCliente.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnCSaldoCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCSaldoCliente.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnCSaldoCliente.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnCSaldoCliente.Location = New System.Drawing.Point(48, 32)
    Me.BtnCSaldoCliente.Name = "BtnCSaldoCliente"
    Me.BtnCSaldoCliente.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnCSaldoCliente.Size = New System.Drawing.Size(209, 33)
    Me.BtnCSaldoCliente.TabIndex = 8
    Me.BtnCSaldoCliente.Text = "Consulta saldos deudores &clientes"
    Me.BtnCSaldoCliente.UseVisualStyleBackColor = False
    '
    'Imagen11
    '
    Me.Imagen11.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen11.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.Imagen11.Location = New System.Drawing.Point(8, 128)
    Me.Imagen11.Name = "Imagen11"
    Me.Imagen11.Size = New System.Drawing.Size(32, 32)
    Me.Imagen11.TabIndex = 10
    Me.Imagen11.TabStop = False
    '
    'Imagen10
    '
    Me.Imagen10.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen10.Location = New System.Drawing.Point(8, 80)
    Me.Imagen10.Name = "Imagen10"
    Me.Imagen10.Size = New System.Drawing.Size(32, 32)
    Me.Imagen10.TabIndex = 11
    Me.Imagen10.TabStop = False
    '
    'Imagen9
    '
    Me.Imagen9.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen9.Location = New System.Drawing.Point(8, 32)
    Me.Imagen9.Name = "Imagen9"
    Me.Imagen9.Size = New System.Drawing.Size(32, 32)
    Me.Imagen9.TabIndex = 12
    Me.Imagen9.TabStop = False
    '
    'VnlEmailMundoTec
    '
    Me.VnlEmailMundoTec.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.VnlEmailMundoTec.BackColor = System.Drawing.Color.Transparent
    Me.VnlEmailMundoTec.Location = New System.Drawing.Point(404, 8)
    Me.VnlEmailMundoTec.Name = "VnlEmailMundoTec"
    Me.VnlEmailMundoTec.Size = New System.Drawing.Size(120, 14)
    Me.VnlEmailMundoTec.TabIndex = 35
    Me.VnlEmailMundoTec.TabStop = True
    Me.VnlEmailMundoTec.Text = "info@email.com"
    Me.VnlEmailMundoTec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
    '
    'EqtNota
    '
    Me.EqtNota.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtNota.BackColor = System.Drawing.SystemColors.Control
    Me.EqtNota.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtNota.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtNota.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtNota.Location = New System.Drawing.Point(51, 9)
    Me.EqtNota.Name = "EqtNota"
    Me.EqtNota.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtNota.Size = New System.Drawing.Size(483, 29)
    Me.EqtNota.TabIndex = 34
    Me.EqtNota.Text = "Puede adquirir el ""estado Profesional"" del software enviando un e-mail a info@mun" & _
        "dotec.com.ar con el ""Código de estado"" indicado en el formulario ""Activación sof" & _
        "tware Gestion"" del menú ""Datos""."
    '
    'WebComunicacion
    '
    Me.WebComunicacion.Location = New System.Drawing.Point(8, 381)
    Me.WebComunicacion.MinimumSize = New System.Drawing.Size(20, 20)
    Me.WebComunicacion.Name = "WebComunicacion"
    Me.WebComunicacion.ScrollBarsEnabled = False
    Me.WebComunicacion.Size = New System.Drawing.Size(526, 68)
    Me.WebComunicacion.TabIndex = 36
    Me.WebComunicacion.Url = New System.Uri("", System.UriKind.Relative)
    '
    'Maestro
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(546, 374)
    Me.Controls.Add(Me.WebComunicacion)
    Me.Controls.Add(Me.VnlEmailMundoTec)
    Me.Controls.Add(Me.EqtNota)
    Me.Controls.Add(Me.DisTarea)
    Me.Controls.Add(Me.DisComprobante)
    Me.Controls.Add(Me.DisDato)
    Me.MaximizeBox = False
    Me.Name = "Maestro"
    Me.Text = "Maestro de formularios"
    Me.DisDato.ResumeLayout(False)
    CType(Me.Imagen6, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen5, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen2, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisComprobante.ResumeLayout(False)
    CType(Me.Imagen8, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen7, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisTarea.ResumeLayout(False)
    CType(Me.Imagen11, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen10, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen9, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)

  End Sub

#End Region

  Private Sub Maestro_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    e.Cancel = True
    Visible = False
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(0).MenuItems(0).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub Maestro_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    Try
      'SubIconVentana(Me, "MundoTec")
      Imagen1.Image = Image.FromFile(Application.StartupPath & "\PENS03.ico")
      Imagen2.Image = Image.FromFile(Application.StartupPath & "\money.ico")
      Imagen3.Image = Image.FromFile(Application.StartupPath & "\user.ico")
      Imagen4.Image = Image.FromFile(Application.StartupPath & "\BeBox Watcher.ico")
      Imagen5.Image = Image.FromFile(Application.StartupPath & "\PEN07.ICO")
      Imagen6.Image = Image.FromFile(Application.StartupPath & "\Money-2.ico")
      Imagen7.Image = Image.FromFile(Application.StartupPath & "\023cdr.ico")
      Imagen8.Image = Image.FromFile(Application.StartupPath & "\$1581.ico")
      Imagen9.Image = Image.FromFile(Application.StartupPath & "\Pretty Checkbook.ico")
      Imagen10.Image = Image.FromFile(Application.StartupPath & "\$1579.ico")
      Imagen11.Image = Image.FromFile(Application.StartupPath & "\$1556.ico")
      Top = CInt(((VentaTec.Height - Height) * 0.7) / 2)
      Left = CInt((VentaTec.Width - Width) / 2)
      If Rnd() >= 0.5 Then
        WebComunicacion.Navigate("http://url.....com")
        'WebComunicacion.Navigate("f il e :/ / /C : /U s er s /Die g o / D ocu m ents/M u n doTec / D es a r roll o % 20 s o ftware / V T2 0 0 8 %20V B 2 0 1 0%20 E xp res s %2010/ V e n taTe c 1 0/p r o pag a n da4.  htm")
        Height = 502
      Else
        Height = 412
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub Maestro_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    If VentaTec.TmrBloqueo.Enabled Then
      VentaTec.TmrBloqueo.Stop()
      VentaTec.TmrBloqueo.Start()
    End If

    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub BtnCSaldoCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCSaldoCliente.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("CSaldoCliente") Then
      'Dim FrmCSaldoCliente As New CSaldoCliente
      'FrmCSaldoCliente.MdiParent = CType(MdiParent, VentaTec)
      'FrmCSaldoCliente.Visible = True
      Dim FrmCSaldoCliente As New CSaldoCliente
      FrmCSaldoCliente.MdiParent = CType(MdiParent, VentaTec)
      FrmCSaldoCliente.Visible = True
      BtnCSaldoCliente.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(0).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnEComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEComprobanteDinero.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("EComprobanteDinero") Then
      'Dim FrmEComprobanteDinero As New EComprobanteDinero
      'FrmEComprobanteDinero.MdiParent = CType(MdiParent, VentaTec)
      'FrmEComprobanteDinero.Visible = True
      Dim FrmEComprobanteDinero As New EComprobanteDinero
      FrmEComprobanteDinero.MdiParent = CType(MdiParent, VentaTec)
      FrmEComprobanteDinero.Visible = True
      BtnEComprobanteDinero.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(5).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnNComprobanteDinero_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNComprobanteDinero.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NComprobanteDinero") Then
      'Dim FrmNComprobanteDinero As New NComprobanteDinero
      'FrmNComprobanteDinero.MdiParent = CType(MdiParent, VentaTec)
      'FrmNComprobanteDinero.Visible = True
      Dim FrmNComprobanteDinero As New NComprobanteDinero
      FrmNComprobanteDinero.MdiParent = CType(MdiParent, VentaTec)
      FrmNComprobanteDinero.Visible = True
      BtnNComprobanteDinero.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(13).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnNComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNComprobanteProducto.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NComprobanteProducto") Then
      'Dim FrmNComprobanteProducto As New NComprobanteProducto
      frmNComprobanteProducto.MdiParent = CType(MdiParent, VentaTec)
      frmNComprobanteProducto.Visible = True
      BtnNComprobanteProducto.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(10).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnEComprobanteProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEComprobanteProducto.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("EComprobanteProducto") Then
      'Dim FrmEComprobanteProducto As New EComprobanteProducto
      'FrmEComprobanteProducto.MdiParent = CType(MdiParent, VentaTec)
      'FrmEComprobanteProducto.Visible = True
      Dim FrmEComprobanteProducto As New EComprobanteProducto
      FrmEComprobanteProducto.MdiParent = CType(MdiParent, VentaTec)
      FrmEComprobanteProducto.Visible = True
      BtnEComprobanteProducto.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(0).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnNCliente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNCliente.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NCliente") Then
      'Dim FrmNCliente As New NCliente
      frmNCliente.MdiParent = CType(MdiParent, VentaTec)
      frmNCliente.Visible = True
      BtnNCliente.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(0).MenuItems(1).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnNProveedor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnNProveedor.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NProveedor") Then
      'Dim FrmNProveedor As New NProveedor
      frmNProveedor.MdiParent = CType(MdiParent, VentaTec)
      frmNProveedor.Visible = True
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(3).MenuItems(1).Enabled = False
      BtnNProveedor.Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnNProducto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNProducto.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NProducto") Then
      'Dim FrmNProducto As New NProducto
      frmNProducto.MdiParent = CType(MdiParent, VentaTec)
      frmNProducto.Visible = True
      BtnNProducto.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(1).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnCSaldoProveedor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCSaldoProveedor.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("CSaldoProveedor") Then
      Dim FrmCSaldoProveedor As New CSaldoProveedor
      FrmCSaldoProveedor.MdiParent = CType(MdiParent, VentaTec)
      FrmCSaldoProveedor.Visible = True
      BtnCSaldoProveedor.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(1).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnCSaldoBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCSaldoBanco.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("CSaldoBanco") Then
      'Dim FrmCSaldoBanco As New CSaldoBanco
      'FrmCSaldoBanco.MdiParent = CType(MdiParent, VentaTec)
      'FrmCSaldoBanco.Visible = True
      Dim FrmCSaldoBanco As New CSaldoBanco
      FrmCSaldoBanco.MdiParent = CType(MdiParent, VentaTec)
      FrmCSaldoBanco.Visible = True
      BtnCSaldoBanco.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(9).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnNPrecioLista_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNPrecioLista.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NPrecioLista") Then
      'Dim FrmNPrecioLista As New NPrecioLista
      'FrmNPrecioLista.MdiParent = CType(MdiParent, VentaTec)
      'FrmNPrecioLista.Visible = True
      Dim FrmNPrecioLista As New NPrecioLista
      FrmNPrecioLista.MdiParent = CType(MdiParent, VentaTec)
      FrmNPrecioLista.Visible = True
      BtnNPrecioLista.Enabled = False
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(4).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnNComprobanteProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNComprobanteProducto.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnNComprobanteProducto.Text & """"
  End Sub

  Private Sub BtnNComprobanteDinero_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNComprobanteDinero.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnNComprobanteDinero.Text & """"
  End Sub

  Private Sub BtnNCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNCliente.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnNCliente.Text & """"
  End Sub

  Private Sub BtnNProveedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNProveedor.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnNProveedor.Text & """"
  End Sub

  Private Sub BtnNProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNProducto.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnNProducto.Text & """"
  End Sub

  Private Sub BtnNPrecioLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNPrecioLista.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnNPrecioLista.Text & """"
  End Sub

  Private Sub BtnEComprobanteProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnEComprobanteProducto.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnEComprobanteProducto.Text & """"
  End Sub

  Private Sub BtnEComprobanteDinero_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnEComprobanteDinero.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnEComprobanteDinero.Text & """"
  End Sub

  Private Sub BtnCSaldoCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnCSaldoCliente.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnCSaldoCliente.Text & """"
  End Sub

  Private Sub BtnCSaldoProveedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnCSaldoProveedor.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnCSaldoProveedor.Text & """"
  End Sub

  Private Sub BtnCSaldoBanco_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnCSaldoBanco.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtIngresar & """" & BtnCSaldoBanco.Text & """"
  End Sub

  Private Sub Maestro_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    ' Activar o no leyenda de contacto según estado
    If MostrarLeyendaMaestro Then
      EqtNota.Visible = True
      VnlEmailMundoTec.Visible = True
    Else
      EqtNota.Visible = False
      VnlEmailMundoTec.Visible = False
    End If
  End Sub

  Private Sub VnlEmailMundoTec_LinkClicked(sender As Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)
    Try
      Process.Start(CmtMailto & VnlEmailMundoTec.Text & "?subject=Gestion")
    Catch ex As Exception
      MessageBox.Show(CmtEnlazarEmailError & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

End Class
