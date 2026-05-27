Public Class NEmpresa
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
    Public WithEvents TexRaiz As System.Windows.Forms.TextBox
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents CmbEmpresa As System.Windows.Forms.ComboBox
    Public WithEvents EqtCmbEmpresa As System.Windows.Forms.Label
    Friend WithEvents OrejaEmpresa As System.Windows.Forms.TabControl
    Friend WithEvents OrejaEmpresaDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaEmpresaDomicilio As System.Windows.Forms.TabPage
    Public WithEvents EqtWeb As System.Windows.Forms.Label
    Public WithEvents TexEmail As System.Windows.Forms.TextBox
    Public WithEvents EqtEmail As System.Windows.Forms.Label
    Public WithEvents TexTelefono As System.Windows.Forms.TextBox
    Public WithEvents EqtTelefono As System.Windows.Forms.Label
    Public WithEvents EqtLocalidad As System.Windows.Forms.Label
    Public WithEvents EqtDireccion As System.Windows.Forms.Label
    Public WithEvents EqtVariable2 As System.Windows.Forms.Label
    Public WithEvents TexDocumento2 As System.Windows.Forms.TextBox
    Public WithEvents EqtVariable1 As System.Windows.Forms.Label
    Public WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    Public WithEvents EqtDocumento1 As System.Windows.Forms.Label
    Public WithEvents EqtEmpresa As System.Windows.Forms.Label
    Public WithEvents EqtDocumento2 As System.Windows.Forms.Label
    Public WithEvents TexInicioActividad As System.Windows.Forms.TextBox
    Public WithEvents EqtInicioActividad As System.Windows.Forms.Label
    Public WithEvents TexActividad1 As System.Windows.Forms.TextBox
    Public WithEvents EqtActividad1 As System.Windows.Forms.Label
    Public WithEvents TexActividad2 As System.Windows.Forms.TextBox
    Public WithEvents EqtActividad2 As System.Windows.Forms.Label
    Public WithEvents CmbImpositiva As System.Windows.Forms.ComboBox
    Friend WithEvents EqtImpositiva As System.Windows.Forms.Label
    Public WithEvents CmbProvincia As System.Windows.Forms.ComboBox
    Friend WithEvents EqtProvincia As System.Windows.Forms.Label
    Friend WithEvents EqtCodigoPostal As System.Windows.Forms.Label
    Friend WithEvents TexCodigoPostal As System.Windows.Forms.TextBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents TexPortal As System.Windows.Forms.TextBox
    Public WithEvents TexDomicilio As System.Windows.Forms.TextBox
    Public WithEvents TexLocalidad As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents BtnImpositivaRapida As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents TexEmpresa As System.Windows.Forms.TextBox
    Friend WithEvents DisDatoVariable As System.Windows.Forms.GroupBox
    Friend WithEvents EqtDatoVariable As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.TexRaiz = New System.Windows.Forms.TextBox()
    Me.BtnEliminar = New System.Windows.Forms.Button()
    Me.BtnNuevo = New System.Windows.Forms.Button()
    Me.CmbEmpresa = New System.Windows.Forms.ComboBox()
    Me.BtnModificar = New System.Windows.Forms.Button()
    Me.Imagen4 = New System.Windows.Forms.PictureBox()
    Me.Imagen3 = New System.Windows.Forms.PictureBox()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.EqtCmbEmpresa = New System.Windows.Forms.Label()
    Me.OrejaEmpresa = New System.Windows.Forms.TabControl()
    Me.OrejaEmpresaDato = New System.Windows.Forms.TabPage()
    Me.DisDatoVariable = New System.Windows.Forms.GroupBox()
    Me.EqtDatoVariable = New System.Windows.Forms.Label()
    Me.BtnImpositivaRapida = New System.Windows.Forms.Button()
    Me.EqtObervacion = New System.Windows.Forms.Label()
    Me.TexObservacion = New System.Windows.Forms.TextBox()
    Me.CmbImpositiva = New System.Windows.Forms.ComboBox()
    Me.EqtImpositiva = New System.Windows.Forms.Label()
    Me.TexActividad2 = New System.Windows.Forms.TextBox()
    Me.EqtActividad2 = New System.Windows.Forms.Label()
    Me.TexInicioActividad = New System.Windows.Forms.TextBox()
    Me.EqtInicioActividad = New System.Windows.Forms.Label()
    Me.EqtDocumento2 = New System.Windows.Forms.Label()
    Me.EqtVariable2 = New System.Windows.Forms.Label()
    Me.TexDocumento2 = New System.Windows.Forms.TextBox()
    Me.EqtVariable1 = New System.Windows.Forms.Label()
    Me.TexActividad1 = New System.Windows.Forms.TextBox()
    Me.TexDocumento1 = New System.Windows.Forms.TextBox()
    Me.TexEmpresa = New System.Windows.Forms.TextBox()
    Me.EqtActividad1 = New System.Windows.Forms.Label()
    Me.EqtDocumento1 = New System.Windows.Forms.Label()
    Me.EqtEmpresa = New System.Windows.Forms.Label()
    Me.OrejaEmpresaDomicilio = New System.Windows.Forms.TabPage()
    Me.CmbProvincia = New System.Windows.Forms.ComboBox()
    Me.EqtProvincia = New System.Windows.Forms.Label()
    Me.EqtCodigoPostal = New System.Windows.Forms.Label()
    Me.TexCodigoPostal = New System.Windows.Forms.TextBox()
    Me.TexPortal = New System.Windows.Forms.TextBox()
    Me.EqtWeb = New System.Windows.Forms.Label()
    Me.TexEmail = New System.Windows.Forms.TextBox()
    Me.EqtEmail = New System.Windows.Forms.Label()
    Me.TexTelefono = New System.Windows.Forms.TextBox()
    Me.EqtTelefono = New System.Windows.Forms.Label()
    Me.TexLocalidad = New System.Windows.Forms.TextBox()
    Me.EqtLocalidad = New System.Windows.Forms.Label()
    Me.TexDomicilio = New System.Windows.Forms.TextBox()
    Me.EqtDireccion = New System.Windows.Forms.Label()
    Me.EqtUsuario = New System.Windows.Forms.Label()
    Me.TexUsuario = New System.Windows.Forms.TextBox()
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.OrejaEmpresa.SuspendLayout()
    Me.OrejaEmpresaDato.SuspendLayout()
    Me.DisDatoVariable.SuspendLayout()
    Me.OrejaEmpresaDomicilio.SuspendLayout()
    Me.SuspendLayout()
    '
    'TexRaiz
    '
    Me.TexRaiz.AcceptsReturn = True
    Me.TexRaiz.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexRaiz.BackColor = System.Drawing.SystemColors.Control
    Me.TexRaiz.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexRaiz.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexRaiz.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexRaiz.Location = New System.Drawing.Point(480, 96)
    Me.TexRaiz.MaxLength = 0
    Me.TexRaiz.Name = "TexRaiz"
    Me.TexRaiz.ReadOnly = True
    Me.TexRaiz.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexRaiz.Size = New System.Drawing.Size(97, 19)
    Me.TexRaiz.TabIndex = 44
    Me.TexRaiz.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
    '
    'BtnEliminar
    '
    Me.BtnEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnEliminar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnEliminar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnEliminar.Enabled = False
    Me.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnEliminar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnEliminar.Location = New System.Drawing.Point(480, 262)
    Me.BtnEliminar.Name = "BtnEliminar"
    Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnEliminar.Size = New System.Drawing.Size(97, 35)
    Me.BtnEliminar.TabIndex = 18
    Me.BtnEliminar.Text = "&Baja de datos de empresa"
    Me.BtnEliminar.UseVisualStyleBackColor = False
    '
    'BtnNuevo
    '
    Me.BtnNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnNuevo.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNuevo.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNuevo.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNuevo.Location = New System.Drawing.Point(480, 176)
    Me.BtnNuevo.Name = "BtnNuevo"
    Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNuevo.Size = New System.Drawing.Size(97, 35)
    Me.BtnNuevo.TabIndex = 17
    Me.BtnNuevo.Text = "&Alta de datos de empresa"
    Me.BtnNuevo.UseVisualStyleBackColor = False
    '
    'CmbEmpresa
    '
    Me.CmbEmpresa.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbEmpresa.BackColor = System.Drawing.SystemColors.Window
    Me.CmbEmpresa.Cursor = System.Windows.Forms.Cursors.Default
    Me.CmbEmpresa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbEmpresa.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.CmbEmpresa.ForeColor = System.Drawing.SystemColors.WindowText
    Me.CmbEmpresa.Location = New System.Drawing.Point(168, 24)
    Me.CmbEmpresa.Name = "CmbEmpresa"
    Me.CmbEmpresa.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.CmbEmpresa.Size = New System.Drawing.Size(296, 22)
    Me.CmbEmpresa.Sorted = True
    Me.CmbEmpresa.TabIndex = 0
    '
    'BtnModificar
    '
    Me.BtnModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnModificar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnModificar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnModificar.Enabled = False
    Me.BtnModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnModificar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnModificar.Location = New System.Drawing.Point(480, 56)
    Me.BtnModificar.Name = "BtnModificar"
    Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnModificar.Size = New System.Drawing.Size(96, 32)
    Me.BtnModificar.TabIndex = 16
    Me.BtnModificar.Text = "&Modificar datos"
    Me.BtnModificar.UseVisualStyleBackColor = False
    '
    'Imagen4
    '
    Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen4.Location = New System.Drawing.Point(512, 222)
    Me.Imagen4.Name = "Imagen4"
    Me.Imagen4.Size = New System.Drawing.Size(33, 33)
    Me.Imagen4.TabIndex = 49
    Me.Imagen4.TabStop = False
    '
    'Imagen3
    '
    Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen3.Location = New System.Drawing.Point(512, 136)
    Me.Imagen3.Name = "Imagen3"
    Me.Imagen3.Size = New System.Drawing.Size(32, 32)
    Me.Imagen3.TabIndex = 50
    Me.Imagen3.TabStop = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(512, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 52
    Me.Imagen1.TabStop = False
    '
    'EqtCmbEmpresa
    '
    Me.EqtCmbEmpresa.AutoSize = True
    Me.EqtCmbEmpresa.BackColor = System.Drawing.SystemColors.Control
    Me.EqtCmbEmpresa.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtCmbEmpresa.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtCmbEmpresa.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtCmbEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtCmbEmpresa.Location = New System.Drawing.Point(32, 24)
    Me.EqtCmbEmpresa.Name = "EqtCmbEmpresa"
    Me.EqtCmbEmpresa.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtCmbEmpresa.Size = New System.Drawing.Size(120, 14)
    Me.EqtCmbEmpresa.TabIndex = 48
    Me.EqtCmbEmpresa.Text = "Selección de empresa :"
    '
    'OrejaEmpresa
    '
    Me.OrejaEmpresa.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OrejaEmpresa.Controls.Add(Me.OrejaEmpresaDato)
    Me.OrejaEmpresa.Controls.Add(Me.OrejaEmpresaDomicilio)
    Me.OrejaEmpresa.Location = New System.Drawing.Point(16, 56)
    Me.OrejaEmpresa.Name = "OrejaEmpresa"
    Me.OrejaEmpresa.SelectedIndex = 0
    Me.OrejaEmpresa.Size = New System.Drawing.Size(448, 304)
    Me.OrejaEmpresa.TabIndex = 74
    '
    'OrejaEmpresaDato
    '
    Me.OrejaEmpresaDato.Controls.Add(Me.DisDatoVariable)
    Me.OrejaEmpresaDato.Controls.Add(Me.BtnImpositivaRapida)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtObervacion)
    Me.OrejaEmpresaDato.Controls.Add(Me.TexObservacion)
    Me.OrejaEmpresaDato.Controls.Add(Me.CmbImpositiva)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtImpositiva)
    Me.OrejaEmpresaDato.Controls.Add(Me.TexActividad2)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtActividad2)
    Me.OrejaEmpresaDato.Controls.Add(Me.TexInicioActividad)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtInicioActividad)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtDocumento2)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtVariable2)
    Me.OrejaEmpresaDato.Controls.Add(Me.TexDocumento2)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtVariable1)
    Me.OrejaEmpresaDato.Controls.Add(Me.TexActividad1)
    Me.OrejaEmpresaDato.Controls.Add(Me.TexDocumento1)
    Me.OrejaEmpresaDato.Controls.Add(Me.TexEmpresa)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtActividad1)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtDocumento1)
    Me.OrejaEmpresaDato.Controls.Add(Me.EqtEmpresa)
    Me.OrejaEmpresaDato.Location = New System.Drawing.Point(4, 22)
    Me.OrejaEmpresaDato.Name = "OrejaEmpresaDato"
    Me.OrejaEmpresaDato.Size = New System.Drawing.Size(440, 278)
    Me.OrejaEmpresaDato.TabIndex = 0
    Me.OrejaEmpresaDato.Text = "Datos de la empresa"
    '
    'DisDatoVariable
    '
    Me.DisDatoVariable.Controls.Add(Me.EqtDatoVariable)
    Me.DisDatoVariable.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisDatoVariable.Location = New System.Drawing.Point(320, 176)
    Me.DisDatoVariable.Name = "DisDatoVariable"
    Me.DisDatoVariable.Size = New System.Drawing.Size(96, 64)
    Me.DisDatoVariable.TabIndex = 191
    Me.DisDatoVariable.TabStop = False
    '
    'EqtDatoVariable
    '
    Me.EqtDatoVariable.Location = New System.Drawing.Point(8, 16)
    Me.EqtDatoVariable.Name = "EqtDatoVariable"
    Me.EqtDatoVariable.Size = New System.Drawing.Size(80, 40)
    Me.EqtDatoVariable.TabIndex = 0
    Me.EqtDatoVariable.Text = "Los datos (V) puede cambiar su nombre."
    '
    'BtnImpositivaRapida
    '
    Me.BtnImpositivaRapida.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnImpositivaRapida.Location = New System.Drawing.Point(144, 151)
    Me.BtnImpositivaRapida.Name = "BtnImpositivaRapida"
    Me.BtnImpositivaRapida.Size = New System.Drawing.Size(24, 24)
    Me.BtnImpositivaRapida.TabIndex = 190
    Me.BtnImpositivaRapida.Text = ">"
    '
    'EqtObervacion
    '
    Me.EqtObervacion.AutoSize = True
    Me.EqtObervacion.Location = New System.Drawing.Point(16, 248)
    Me.EqtObervacion.Name = "EqtObervacion"
    Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
    Me.EqtObervacion.TabIndex = 189
    Me.EqtObervacion.Text = "Observaciones :"
    '
    'TexObservacion
    '
    Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexObservacion.Location = New System.Drawing.Point(144, 248)
    Me.TexObservacion.MaxLength = 150
    Me.TexObservacion.Name = "TexObservacion"
    Me.TexObservacion.Size = New System.Drawing.Size(272, 20)
    Me.TexObservacion.TabIndex = 8
    '
    'CmbImpositiva
    '
    Me.CmbImpositiva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbImpositiva.BackColor = System.Drawing.SystemColors.Window
    Me.CmbImpositiva.Cursor = System.Windows.Forms.Cursors.Default
    Me.CmbImpositiva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbImpositiva.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.CmbImpositiva.ForeColor = System.Drawing.SystemColors.WindowText
    Me.CmbImpositiva.Location = New System.Drawing.Point(176, 152)
    Me.CmbImpositiva.Name = "CmbImpositiva"
    Me.CmbImpositiva.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.CmbImpositiva.Size = New System.Drawing.Size(240, 22)
    Me.CmbImpositiva.Sorted = True
    Me.CmbImpositiva.TabIndex = 5
    '
    'EqtImpositiva
    '
    Me.EqtImpositiva.AutoSize = True
    Me.EqtImpositiva.Location = New System.Drawing.Point(16, 152)
    Me.EqtImpositiva.Name = "EqtImpositiva"
    Me.EqtImpositiva.Size = New System.Drawing.Size(126, 13)
    Me.EqtImpositiva.TabIndex = 187
    Me.EqtImpositiva.Text = "Condición impositiva (R) :"
    '
    'TexActividad2
    '
    Me.TexActividad2.AcceptsReturn = True
    Me.TexActividad2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexActividad2.BackColor = System.Drawing.SystemColors.Window
    Me.TexActividad2.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexActividad2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexActividad2.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexActividad2.Location = New System.Drawing.Point(144, 88)
    Me.TexActividad2.MaxLength = 50
    Me.TexActividad2.Name = "TexActividad2"
    Me.TexActividad2.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexActividad2.Size = New System.Drawing.Size(272, 19)
    Me.TexActividad2.TabIndex = 3
    '
    'EqtActividad2
    '
    Me.EqtActividad2.AutoSize = True
    Me.EqtActividad2.BackColor = System.Drawing.SystemColors.Control
    Me.EqtActividad2.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtActividad2.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtActividad2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtActividad2.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtActividad2.Location = New System.Drawing.Point(16, 88)
    Me.EqtActividad2.Name = "EqtActividad2"
    Me.EqtActividad2.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtActividad2.Size = New System.Drawing.Size(67, 14)
    Me.EqtActividad2.TabIndex = 86
    Me.EqtActividad2.Text = "Actividad 2 :"
    '
    'TexInicioActividad
    '
    Me.TexInicioActividad.AcceptsReturn = True
    Me.TexInicioActividad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexInicioActividad.BackColor = System.Drawing.SystemColors.Window
    Me.TexInicioActividad.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexInicioActividad.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexInicioActividad.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexInicioActividad.Location = New System.Drawing.Point(144, 120)
    Me.TexInicioActividad.MaxLength = 11
    Me.TexInicioActividad.Name = "TexInicioActividad"
    Me.TexInicioActividad.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexInicioActividad.Size = New System.Drawing.Size(272, 19)
    Me.TexInicioActividad.TabIndex = 4
    '
    'EqtInicioActividad
    '
    Me.EqtInicioActividad.AutoSize = True
    Me.EqtInicioActividad.BackColor = System.Drawing.SystemColors.Control
    Me.EqtInicioActividad.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtInicioActividad.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtInicioActividad.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtInicioActividad.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtInicioActividad.Location = New System.Drawing.Point(16, 120)
    Me.EqtInicioActividad.Name = "EqtInicioActividad"
    Me.EqtInicioActividad.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtInicioActividad.Size = New System.Drawing.Size(116, 14)
    Me.EqtInicioActividad.TabIndex = 84
    Me.EqtInicioActividad.Text = "Inicio de actividad (R) :"
    '
    'EqtDocumento2
    '
    Me.EqtDocumento2.AutoSize = True
    Me.EqtDocumento2.BackColor = System.Drawing.SystemColors.Control
    Me.EqtDocumento2.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtDocumento2.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDocumento2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtDocumento2.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtDocumento2.Location = New System.Drawing.Point(16, 216)
    Me.EqtDocumento2.Name = "EqtDocumento2"
    Me.EqtDocumento2.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtDocumento2.Size = New System.Drawing.Size(0, 14)
    Me.EqtDocumento2.TabIndex = 82
    '
    'EqtVariable2
    '
    Me.EqtVariable2.AutoSize = True
    Me.EqtVariable2.BackColor = System.Drawing.SystemColors.Control
    Me.EqtVariable2.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtVariable2.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtVariable2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtVariable2.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtVariable2.Location = New System.Drawing.Point(96, 216)
    Me.EqtVariable2.Name = "EqtVariable2"
    Me.EqtVariable2.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtVariable2.Size = New System.Drawing.Size(47, 14)
    Me.EqtVariable2.TabIndex = 81
    Me.EqtVariable2.Text = "(V) (R) :"
    '
    'TexDocumento2
    '
    Me.TexDocumento2.AcceptsReturn = True
    Me.TexDocumento2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexDocumento2.BackColor = System.Drawing.SystemColors.Window
    Me.TexDocumento2.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexDocumento2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexDocumento2.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexDocumento2.Location = New System.Drawing.Point(144, 216)
    Me.TexDocumento2.MaxLength = 35
    Me.TexDocumento2.Name = "TexDocumento2"
    Me.TexDocumento2.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexDocumento2.Size = New System.Drawing.Size(169, 19)
    Me.TexDocumento2.TabIndex = 7
    '
    'EqtVariable1
    '
    Me.EqtVariable1.AutoSize = True
    Me.EqtVariable1.BackColor = System.Drawing.SystemColors.Control
    Me.EqtVariable1.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtVariable1.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtVariable1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtVariable1.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtVariable1.Location = New System.Drawing.Point(96, 184)
    Me.EqtVariable1.Name = "EqtVariable1"
    Me.EqtVariable1.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtVariable1.Size = New System.Drawing.Size(47, 14)
    Me.EqtVariable1.TabIndex = 79
    Me.EqtVariable1.Text = "(V) (R) :"
    '
    'TexActividad1
    '
    Me.TexActividad1.AcceptsReturn = True
    Me.TexActividad1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexActividad1.BackColor = System.Drawing.SystemColors.Window
    Me.TexActividad1.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexActividad1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexActividad1.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexActividad1.Location = New System.Drawing.Point(144, 56)
    Me.TexActividad1.MaxLength = 50
    Me.TexActividad1.Name = "TexActividad1"
    Me.TexActividad1.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexActividad1.Size = New System.Drawing.Size(272, 19)
    Me.TexActividad1.TabIndex = 2
    '
    'TexDocumento1
    '
    Me.TexDocumento1.AcceptsReturn = True
    Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexDocumento1.BackColor = System.Drawing.SystemColors.Window
    Me.TexDocumento1.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexDocumento1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexDocumento1.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexDocumento1.Location = New System.Drawing.Point(144, 184)
    Me.TexDocumento1.MaxLength = 35
    Me.TexDocumento1.Name = "TexDocumento1"
    Me.TexDocumento1.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexDocumento1.Size = New System.Drawing.Size(169, 19)
    Me.TexDocumento1.TabIndex = 6
    '
    'TexEmpresa
    '
    Me.TexEmpresa.AcceptsReturn = True
    Me.TexEmpresa.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexEmpresa.BackColor = System.Drawing.SystemColors.Window
    Me.TexEmpresa.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexEmpresa.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexEmpresa.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexEmpresa.Location = New System.Drawing.Point(144, 24)
    Me.TexEmpresa.MaxLength = 50
    Me.TexEmpresa.Name = "TexEmpresa"
    Me.TexEmpresa.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexEmpresa.Size = New System.Drawing.Size(272, 19)
    Me.TexEmpresa.TabIndex = 1
    '
    'EqtActividad1
    '
    Me.EqtActividad1.AutoSize = True
    Me.EqtActividad1.BackColor = System.Drawing.SystemColors.Control
    Me.EqtActividad1.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtActividad1.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtActividad1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtActividad1.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtActividad1.Location = New System.Drawing.Point(16, 56)
    Me.EqtActividad1.Name = "EqtActividad1"
    Me.EqtActividad1.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtActividad1.Size = New System.Drawing.Size(85, 14)
    Me.EqtActividad1.TabIndex = 78
    Me.EqtActividad1.Text = "Actividad 1 (R) :"
    '
    'EqtDocumento1
    '
    Me.EqtDocumento1.AutoSize = True
    Me.EqtDocumento1.BackColor = System.Drawing.SystemColors.Control
    Me.EqtDocumento1.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtDocumento1.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDocumento1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtDocumento1.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtDocumento1.Location = New System.Drawing.Point(16, 184)
    Me.EqtDocumento1.Name = "EqtDocumento1"
    Me.EqtDocumento1.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtDocumento1.Size = New System.Drawing.Size(0, 14)
    Me.EqtDocumento1.TabIndex = 77
    '
    'EqtEmpresa
    '
    Me.EqtEmpresa.AutoSize = True
    Me.EqtEmpresa.BackColor = System.Drawing.SystemColors.Control
    Me.EqtEmpresa.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtEmpresa.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtEmpresa.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtEmpresa.Location = New System.Drawing.Point(16, 24)
    Me.EqtEmpresa.Name = "EqtEmpresa"
    Me.EqtEmpresa.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtEmpresa.Size = New System.Drawing.Size(73, 14)
    Me.EqtEmpresa.TabIndex = 76
    Me.EqtEmpresa.Text = "Empresa (R) :"
    '
    'OrejaEmpresaDomicilio
    '
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.CmbProvincia)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.EqtProvincia)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.EqtCodigoPostal)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.TexCodigoPostal)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.TexPortal)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.EqtWeb)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.TexEmail)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.EqtEmail)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.TexTelefono)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.EqtTelefono)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.TexLocalidad)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.EqtLocalidad)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.TexDomicilio)
    Me.OrejaEmpresaDomicilio.Controls.Add(Me.EqtDireccion)
    Me.OrejaEmpresaDomicilio.Location = New System.Drawing.Point(4, 22)
    Me.OrejaEmpresaDomicilio.Name = "OrejaEmpresaDomicilio"
    Me.OrejaEmpresaDomicilio.Size = New System.Drawing.Size(440, 278)
    Me.OrejaEmpresaDomicilio.TabIndex = 1
    Me.OrejaEmpresaDomicilio.Text = "Domicilio"
    '
    'CmbProvincia
    '
    Me.CmbProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbProvincia.BackColor = System.Drawing.SystemColors.Window
    Me.CmbProvincia.Cursor = System.Windows.Forms.Cursors.Default
    Me.CmbProvincia.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.CmbProvincia.ForeColor = System.Drawing.SystemColors.WindowText
    Me.CmbProvincia.Location = New System.Drawing.Point(120, 88)
    Me.CmbProvincia.Name = "CmbProvincia"
    Me.CmbProvincia.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.CmbProvincia.Size = New System.Drawing.Size(296, 22)
    Me.CmbProvincia.Sorted = True
    Me.CmbProvincia.TabIndex = 11
    '
    'EqtProvincia
    '
    Me.EqtProvincia.AutoSize = True
    Me.EqtProvincia.Location = New System.Drawing.Point(16, 88)
    Me.EqtProvincia.Name = "EqtProvincia"
    Me.EqtProvincia.Size = New System.Drawing.Size(74, 13)
    Me.EqtProvincia.TabIndex = 183
    Me.EqtProvincia.Text = "Provincia (R) :"
    '
    'EqtCodigoPostal
    '
    Me.EqtCodigoPostal.AutoSize = True
    Me.EqtCodigoPostal.Location = New System.Drawing.Point(16, 120)
    Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
    Me.EqtCodigoPostal.Size = New System.Drawing.Size(77, 13)
    Me.EqtCodigoPostal.TabIndex = 182
    Me.EqtCodigoPostal.Text = "Código postal :"
    '
    'TexCodigoPostal
    '
    Me.TexCodigoPostal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexCodigoPostal.Location = New System.Drawing.Point(120, 120)
    Me.TexCodigoPostal.MaxLength = 10
    Me.TexCodigoPostal.Name = "TexCodigoPostal"
    Me.TexCodigoPostal.Size = New System.Drawing.Size(120, 20)
    Me.TexCodigoPostal.TabIndex = 12
    '
    'TexPortal
    '
    Me.TexPortal.AcceptsReturn = True
    Me.TexPortal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexPortal.BackColor = System.Drawing.SystemColors.Window
    Me.TexPortal.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexPortal.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexPortal.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexPortal.Location = New System.Drawing.Point(120, 216)
    Me.TexPortal.MaxLength = 50
    Me.TexPortal.Name = "TexPortal"
    Me.TexPortal.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexPortal.Size = New System.Drawing.Size(297, 19)
    Me.TexPortal.TabIndex = 15
    '
    'EqtWeb
    '
    Me.EqtWeb.AutoSize = True
    Me.EqtWeb.BackColor = System.Drawing.SystemColors.Control
    Me.EqtWeb.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtWeb.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtWeb.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtWeb.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtWeb.Location = New System.Drawing.Point(16, 216)
    Me.EqtWeb.Name = "EqtWeb"
    Me.EqtWeb.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtWeb.Size = New System.Drawing.Size(40, 14)
    Me.EqtWeb.TabIndex = 79
    Me.EqtWeb.Text = "Portal :"
    '
    'TexEmail
    '
    Me.TexEmail.AcceptsReturn = True
    Me.TexEmail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexEmail.BackColor = System.Drawing.SystemColors.Window
    Me.TexEmail.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexEmail.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexEmail.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexEmail.Location = New System.Drawing.Point(120, 184)
    Me.TexEmail.MaxLength = 50
    Me.TexEmail.Name = "TexEmail"
    Me.TexEmail.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexEmail.Size = New System.Drawing.Size(297, 19)
    Me.TexEmail.TabIndex = 14
    '
    'EqtEmail
    '
    Me.EqtEmail.AutoSize = True
    Me.EqtEmail.BackColor = System.Drawing.SystemColors.Control
    Me.EqtEmail.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtEmail.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtEmail.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtEmail.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtEmail.Location = New System.Drawing.Point(16, 184)
    Me.EqtEmail.Name = "EqtEmail"
    Me.EqtEmail.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtEmail.Size = New System.Drawing.Size(41, 14)
    Me.EqtEmail.TabIndex = 77
    Me.EqtEmail.Text = "E-mail :"
    '
    'TexTelefono
    '
    Me.TexTelefono.AcceptsReturn = True
    Me.TexTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexTelefono.BackColor = System.Drawing.SystemColors.Window
    Me.TexTelefono.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexTelefono.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexTelefono.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexTelefono.Location = New System.Drawing.Point(120, 152)
    Me.TexTelefono.MaxLength = 50
    Me.TexTelefono.Name = "TexTelefono"
    Me.TexTelefono.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexTelefono.Size = New System.Drawing.Size(297, 19)
    Me.TexTelefono.TabIndex = 13
    '
    'EqtTelefono
    '
    Me.EqtTelefono.AutoSize = True
    Me.EqtTelefono.BackColor = System.Drawing.SystemColors.Control
    Me.EqtTelefono.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtTelefono.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtTelefono.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtTelefono.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtTelefono.Location = New System.Drawing.Point(16, 152)
    Me.EqtTelefono.Name = "EqtTelefono"
    Me.EqtTelefono.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtTelefono.Size = New System.Drawing.Size(61, 14)
    Me.EqtTelefono.TabIndex = 75
    Me.EqtTelefono.Text = "Teléfonos :"
    '
    'TexLocalidad
    '
    Me.TexLocalidad.AcceptsReturn = True
    Me.TexLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexLocalidad.BackColor = System.Drawing.SystemColors.Window
    Me.TexLocalidad.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexLocalidad.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexLocalidad.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexLocalidad.Location = New System.Drawing.Point(120, 56)
    Me.TexLocalidad.MaxLength = 50
    Me.TexLocalidad.Name = "TexLocalidad"
    Me.TexLocalidad.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexLocalidad.Size = New System.Drawing.Size(297, 19)
    Me.TexLocalidad.TabIndex = 10
    '
    'EqtLocalidad
    '
    Me.EqtLocalidad.AutoSize = True
    Me.EqtLocalidad.BackColor = System.Drawing.SystemColors.Control
    Me.EqtLocalidad.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtLocalidad.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtLocalidad.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtLocalidad.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtLocalidad.Location = New System.Drawing.Point(16, 56)
    Me.EqtLocalidad.Name = "EqtLocalidad"
    Me.EqtLocalidad.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtLocalidad.Size = New System.Drawing.Size(77, 14)
    Me.EqtLocalidad.TabIndex = 73
    Me.EqtLocalidad.Text = "Localidad (R) :"
    '
    'TexDomicilio
    '
    Me.TexDomicilio.AcceptsReturn = True
    Me.TexDomicilio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexDomicilio.BackColor = System.Drawing.SystemColors.Window
    Me.TexDomicilio.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexDomicilio.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexDomicilio.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexDomicilio.Location = New System.Drawing.Point(120, 24)
    Me.TexDomicilio.MaxLength = 50
    Me.TexDomicilio.Name = "TexDomicilio"
    Me.TexDomicilio.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexDomicilio.Size = New System.Drawing.Size(297, 19)
    Me.TexDomicilio.TabIndex = 9
    '
    'EqtDireccion
    '
    Me.EqtDireccion.AutoSize = True
    Me.EqtDireccion.BackColor = System.Drawing.SystemColors.Control
    Me.EqtDireccion.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtDireccion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtDireccion.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtDireccion.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtDireccion.Location = New System.Drawing.Point(16, 24)
    Me.EqtDireccion.Name = "EqtDireccion"
    Me.EqtDireccion.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtDireccion.Size = New System.Drawing.Size(72, 14)
    Me.EqtDireccion.TabIndex = 71
    Me.EqtDireccion.Text = "Domicilio (R) :"
    '
    'EqtUsuario
    '
    Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtUsuario.AutoSize = True
    Me.EqtUsuario.Location = New System.Drawing.Point(32, 368)
    Me.EqtUsuario.Name = "EqtUsuario"
    Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
    Me.EqtUsuario.TabIndex = 124
    Me.EqtUsuario.Text = "Ultimo usuario modificó :"
    '
    'TexUsuario
    '
    Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
    Me.TexUsuario.Location = New System.Drawing.Point(168, 368)
    Me.TexUsuario.Name = "TexUsuario"
    Me.TexUsuario.ReadOnly = True
    Me.TexUsuario.Size = New System.Drawing.Size(264, 20)
    Me.TexUsuario.TabIndex = 123
    '
    'NEmpresa
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(600, 398)
    Me.Controls.Add(Me.EqtUsuario)
    Me.Controls.Add(Me.TexUsuario)
    Me.Controls.Add(Me.TexRaiz)
    Me.Controls.Add(Me.EqtCmbEmpresa)
    Me.Controls.Add(Me.OrejaEmpresa)
    Me.Controls.Add(Me.BtnEliminar)
    Me.Controls.Add(Me.BtnNuevo)
    Me.Controls.Add(Me.CmbEmpresa)
    Me.Controls.Add(Me.BtnModificar)
    Me.Controls.Add(Me.Imagen4)
    Me.Controls.Add(Me.Imagen3)
    Me.Controls.Add(Me.Imagen1)
    Me.MaximizeBox = False
    Me.Name = "NEmpresa"
    Me.Text = "Empresas"
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.OrejaEmpresa.ResumeLayout(False)
    Me.OrejaEmpresaDato.ResumeLayout(False)
    Me.OrejaEmpresaDato.PerformLayout()
    Me.DisDatoVariable.ResumeLayout(False)
    Me.OrejaEmpresaDomicilio.ResumeLayout(False)
    Me.OrejaEmpresaDomicilio.PerformLayout()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

    Dim SeleccionEmpresa As String
    Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean

  Private Sub NEmpresa_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
        ' Anular la salida
        e.Cancel = True
      End If
      'Else
    End If
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(13).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

    Private Sub Empresa_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Icono ventana
        SubIconVentana(Me, "argentina")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionEmpresa = ""
        ' combinada de provincias
        SubCargaCmb("Provincia", CmbProvincia)
    End Sub

    Private Sub NEmpresa_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBDGral("SELECT * FROM VEmpresas")
            SubAbrirTblBD5("SELECT * FROM VCondicionImpositiva")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada empresa
            CmbEmpresa.Items.Clear()
            For Ciclo = 0 To TTblGral.Rows.Count - 1
                Dim FTblGral As DataRow = TTblGral.Rows(Ciclo)
                CmbEmpresa.Items.Add(FTblGral("NombreEmpresa").ToString)
            Next
            ' combinada impositiva
            CmbImpositiva.Items.Clear()
            For Ciclo = 0 To TTbl5.Rows.Count - 1
                Dim FTbl5 As DataRow = TTbl5.Rows(Ciclo)
                CmbImpositiva.Items.Add(FTbl5("NombreCondicionImpositiva").ToString)
            Next
            ' documentos
            For Ciclo = 1 To 2
                SubAbrirTblBDGral2("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento" & Trim(Str(Ciclo)) & "'")
                Dim FTblGral2 As DataRow = TTblGral2.Rows(0)
                If Ciclo = 1 Then
                    EqtDocumento1.Text = FTblGral2("NombreDocumento").ToString
                Else
                    EqtDocumento2.Text = FTblGral2("NombreDocumento").ToString
                End If
                TexUsuario.Text = FTblGral2("Usuario").ToString
            Next
            If SeleccionEmpresa <> "" Then
                CambioInterno = True
                CmbEmpresa.Text = SeleccionEmpresa
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

  Private Sub CmbEmpresa_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbEmpresa.SelectedIndexChanged
    Dim Continuar As Boolean = True
    Try
      If CmbEmpresa.Text <> "" And Not CambioInterno Then
        ' Verifcar que no haya datos sin registrar
        If DatosNoGuardados Then
          If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
            Continuar = False
          Else
            Continuar = True
          End If
        End If
        If Continuar Then
          ' Al no querer salvar los cambios, traemos la nueva informacion
          Cursor = Cursors.WaitCursor
          ' Tbl de empresas registradas
          SubAbrirTblBDGral("SELECT * FROM VEmpresas WHERE NombreEmpresa = '" & CmbEmpresa.Text & "'")
          Dim FTblGral As DataRow = TTblGral.Rows(0)
          ' Establecer directorio de empresa y empresa raíz
          If FTblGral("Directorio").ToString = "0" Then
            Directorio = "\"
            TexRaiz.Text = "Empresa raíz"
            ContrasenPrincipalGral = Str((CLng(FTblGral("Valores").ToString) / 2) - 25187)
          Else
            Directorio = "\" & FTblGral("Directorio").ToString & "\"
            TexRaiz.Text = "Empresa no raíz"
          End If

          ' determinar contraseñas
          'SubAbrirTblBDGral("SELECT * FROM Empresas WHERE Directorio = " & FEmpresas("Directorio").ToString)
          'Dim FTEmpresas2 As DataRow = TEmpresas2.Rows(0)
          ContrasenPrincipal = Str((CLng(FTblGral("Valores").ToString) / 2) - 25187).Trim
          ContrasenActividad = Str((CLng(FTblGral("ValoresNumeros").ToString) / 2) - 25187).Trim

          ' Datos de la empresa seleccionada
          SubAbrirTblBD2("SELECT * FROM VEmpresa WHERE NombreEmpresa = '" & CmbEmpresa.Text & "'")
          Dim FTbl2 As DataRow = TTbl2.Rows(0)
          ' visualizar datos
          TexEmpresa.Text = FTbl2("NombreEmpresa").ToString
          TexActividad1.Text = FTbl2("Actividad1").ToString
          TexActividad2.Text = FTbl2("Actividad2").ToString
          TexInicioActividad.Text = FormatDateTime(CDate(FTbl2("InicioActividad").ToString), DateFormat.ShortDate)
          TexDocumento1.Text = FTbl2("ValorDocumento1").ToString
          TexDocumento2.Text = FTbl2("ValorDocumento2").ToString
          CmbImpositiva.Text = FTbl2("NombreCondicionImpositiva").ToString
          TexDomicilio.Text = FTbl2("Domicilio").ToString
          TexLocalidad.Text = FTbl2("Localidad").ToString
          CmbProvincia.Text = FTbl2("Provincia").ToString
          TexCodigoPostal.Text = FTbl2("CodigoPostal").ToString
          TexTelefono.Text = FTbl2("Telefono").ToString
          TexEmail.Text = FTbl2("Email").ToString
          TexPortal.Text = FTbl2("Portal").ToString
          TexObservacion.Text = FTbl2("Observacion").ToString
          TexUsuario.Text = FTbl2("Usuario").ToString
          ' Activar empresa en título programa
          CType(MdiParent, VentaTec).Text = CmtTitulo & FTbl2("NombreEmpresa").ToString
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
          ' Llevar foco a caja de texto
          TexEmpresa.Focus()
          Cursor = Cursors.Default
        End If
      End If
      ' Activar botón modificar en caso de haber algo seleccionado
      If CmbEmpresa.Text = "" Then
        BtnModificar.Enabled = False
        BtnEliminar.Enabled = False
      Else
        BtnModificar.Enabled = True
        BtnEliminar.Enabled = True
      End If
      ' Indicar selección
      SeleccionEmpresa = CmbEmpresa.Text
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaEmpresaDato.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        For Each c As Control In Me.OrejaEmpresaDomicilio.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
        CmbImpositiva.Text = ""
        CmbProvincia.Text = ""
    End Sub

  Private Sub TexActividad2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexActividad2.TextChanged
    DatosNoGuardados = True
  End Sub

    Private Sub CmbImpositiva_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpositiva.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexEmpleador_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexEmpresa.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDocumento1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDocumento1.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexActividad1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexActividad1.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDocumento2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDocumento2.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexInicioActividad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexInicioActividad.TextChanged
        DatosNoGuardados = True
    End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      If TexEmpresa.Text <> CmbEmpresa.Text Then
        MsgBox("Los datos de la Empresa no coinciden con una empresa incluida en la base de datos. No se puede completar el procedimiento.", MsgBoxStyle.Critical)
      Else
        If MessageBox.Show("ATENCION: ¿Desea eliminar los datos de la Empresa " & UCase(CmbEmpresa.Text), CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBDGral("SELECT * FROM VEmpresas WHERE NombreEmpresa = '" & CmbEmpresa.Text & "'")
          Dim FTblGral As DataRow = TTblGral.Rows(0)
          ' Saber si es la empresa raiz
          If FTblGral("Directorio").ToString = "0" Then
            ' Es raíz
            MsgBox("La Empresa seleccionada es ""Raiz"", y no se puede eliminar sus datos. Solo puede modificarse.", MsgBoxStyle.Critical)
          Else
            ' No es raíz
            ' ATENCION: Solo borramos registros en base general
            ' Borrar archivos de empresa
            ' Borrar registro en base general
            'RegistrosEmpresas.Delete()
            FTblGral.Delete()
            BDTblGral.Update(TTblGral)
            TTblGral.AcceptChanges()
            ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
            '' Informar el éxito de la operación
            'MessageBox.Show(CmtEliminado, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ' Reestablecer combinada
            CmbEmpresa.Items.RemoveAt((CmbEmpresa.SelectedIndex))
            ' inicialización no guardar
            DatosNoGuardados = False
            ' Limpiar pantalla
            SubLimpiarTex()
          End If
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
    Dim Continuar As Boolean = True
    Dim RutaDirectorioOrigen As String
    Dim RutaDirectorioDestino As String
    Try
      ' Si la combinada de seleccion de empresa no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      If CmbEmpresa.Text <> "" Then
        ' La combinada no está vacía
        If MessageBox.Show(CmtPreguntaCrearEmpresa, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          Continuar = True
        Else
          Continuar = False
        End If
      End If
      ' Si el usuario decidió continuar, se sigue con el proceso
      If Continuar Then
        Cursor = Cursors.WaitCursor
        ' Apertura de la tabla Empresas desde general
        SubAbrirTblBDGral("SELECT * FROM VEmpresas")
        ' Apertura de la tabla Empresa desde general para saber el dorectorio
        SubAbrirTblBDGral2("SELECT * FROM VEmpresa")
        Dim FNTblGral As DataRow = TTblGral.NewRow()
        Dim FTblGral2 As DataRow = TTblGral2.Rows(0)
        '  general
        FNTblGral("NombreEmpresa") = TexEmpresa.Text
        FNTblGral("Directorio") = CInt(FTblGral2("DirectorioContador").ToString) + 1
        FNTblGral("Valores") = "59442"
        FNTblGral("ValoresNumeros") = "57264"
        ' Sumar un valor al directorio
        FTblGral2("DirectorioContador") = CInt(FTblGral2("DirectorioContador").ToString) + 1
        ' nueva fila
        TTblGral.Rows.Add(FNTblGral)
        BDTblGral.Update(TTblGral)
        TTblGral.AcceptChanges()
        ' Cambiar el valor del directorio
        BDTblGral2.Update(TTblGral2)
        TTblGral2.AcceptChanges()
        ' El registro en empresas en base general ha sido creado con éxito
        ' El directorio ha sido modificado con éxito
        ' Crear el directorio y archivos
        ' Crear directorio
        MkDir(Ruta & "\" & FTblGral2("DirectorioContador").ToString)
        ' Copiar archivos
        RutaDirectorioOrigen = Ruta & "\"
        RutaDirectorioDestino = Ruta & "\" & FTblGral2("DirectorioContador").ToString & "\"
        FileCopy(RutaDirectorioOrigen & "venta.mdb", RutaDirectorioDestino & "ventatec.mdb")
        FileCopy(RutaDirectorioOrigen & "regis.mdb", RutaDirectorioDestino & "registro.mdb")
        ' El directorio y archivos de la nueva empresa fueron creados con éxito
        ' Hacer la nueva empresa activa
        ' Activar empresa en título programa
        CType(MdiParent, VentaTec).Text = CmtTitulo & TexEmpresa.Text
        ' Establecer directorio de empresa y empresa raíz
        Directorio = "\" & FTblGral2("DirectorioContador").ToString & "\"
        TexRaiz.Text = "Empresa no raíz"
        ' Cambiar contraseña
        ContrasenPrincipal = "4534"
        ContrasenActividad = "3445"
        ' Abrir la nueva empresa y colocar los datos de empresa
        SubAbrirTblBD2("SELECT * FROM VEmpresa")
        Dim FNTbl2 As DataRow = TTbl2.NewRow()
        FNTbl2("NombreEmpresa") = TexEmpresa.Text
        FNTbl2("Actividad1") = TexActividad1.Text
        FNTbl2("Actividad2") = TexActividad2.Text
        FNTbl2("InicioActividad") = TexInicioActividad.Text
        FNTbl2("ValorDocumento1") = TexDocumento1.Text
        FNTbl2("ValorDocumento2") = TexDocumento2.Text
        FNTbl2("NombreCondicionImpositiva") = CmbImpositiva.Text
        FNTbl2("Domicilio") = TexDomicilio.Text
        FNTbl2("Localidad") = TexLocalidad.Text
        FNTbl2("Provincia") = CmbProvincia.Text
        FNTbl2("CodigoPostal") = TexCodigoPostal.Text
        FNTbl2("Telefono") = TexTelefono.Text
        FNTbl2("Email") = TexEmail.Text
        FNTbl2("Portal") = TexPortal.Text
        FNTbl2("Observacion") = TexObservacion.Text
        FNTbl2("Usuario") = UsuarioActual
        ' nueva fila
        TTbl2.Rows.Add(FNTbl2)
        ' datos a base
        BDTbl2.Update(TTbl2)
        TTbl2.AcceptChanges()
        MessageBox.Show(CmtCreadaEmpresa, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        ' Ingresar valor a combinada
        CmbEmpresa.Items.Add(TexEmpresa.Text)
        ' Cambiar el nombre
        CambioInterno = True
        CmbEmpresa.Text = TexEmpresa.Text
        CambioInterno = False
        ' Deshabilitar la funcion no guardados
        DatosNoGuardados = False
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificar.Click
    Try
      ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
      If CmbEmpresa.Text = "" Then
        ' La combinada está vacía, no es posible modificar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        If MessageBox.Show(CmtPreguntaModificarEmpresa, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          ' Si el usuario decidió continuar, se sigue con el proceso
          Cursor = Cursors.WaitCursor
          ' Apertura de la tabla Empresas desde general
          SubAbrirTblBDGral("SELECT * FROM VEmpresas WHERE NombreEmpresa = '" & CmbEmpresa.Text & "'")
          ' Apertura de la tabla empresa desde la empresa
          SubAbrirTblBD2("SELECT * FROM VEmpresa WHERE NombreEmpresa = '" & CmbEmpresa.Text & "'")
          Dim FTblGral As DataRow = TTblGral.Rows(0)
          Dim FTbl2 As DataRow = TTbl2.Rows(0)
          ' Registrar las modificaciones
          ' Base de datos general en caso de no ser raíz
          FTblGral("NombreEmpresa") = TexEmpresa.Text
          ' Base de datos de la empresa
          FTbl2("NombreEmpresa") = TexEmpresa.Text
          FTbl2("Actividad1") = TexActividad1.Text
          FTbl2("Actividad2") = TexActividad2.Text
          FTbl2("InicioActividad") = TexInicioActividad.Text
          FTbl2("ValorDocumento1") = TexDocumento1.Text
          FTbl2("ValorDocumento2") = TexDocumento2.Text
          FTbl2("NombreCondicionImpositiva") = CmbImpositiva.Text
          FTbl2("Domicilio") = TexDomicilio.Text
          FTbl2("Localidad") = TexLocalidad.Text
          FTbl2("Provincia") = CmbProvincia.Text
          FTbl2("CodigoPostal") = TexCodigoPostal.Text
          FTbl2("Telefono") = TexTelefono.Text
          FTbl2("Email") = TexEmail.Text
          FTbl2("Portal") = TexPortal.Text
          FTbl2("Observacion") = TexObservacion.Text
          FTbl2("Usuario") = UsuarioActual
          ' Modificar título programa en caso necesario
          CType(MdiParent, VentaTec).Text = CmtTitulo & TexEmpresa.Text
          ' datos a base
          BDTbl2.Update(TTbl2)
          TTbl2.AcceptChanges()
          ' ATENCION: 29/01/2009 SI ES LA EMPRESA RAIZ NO HACE FALTA MODIFICAR LA TABLA EMPRESAS DE GENERAL
          ' SOLUCION: SE ELIMINA LA RELACION EN BD VENTATEC
          ' datos a base
          BDTblGral.Update(TTblGral)
          TTblGral.AcceptChanges()
          ' Indicar éxito
          MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Saber si se modificó la clave primaria
          If TexEmpresa.Text <> CmbEmpresa.Text Then
            ' Cambió el nombre
            ' Modificar la lista y seleccionar el nuevo
            CambioInterno = True
            With CmbEmpresa
              .Items.Add(TexEmpresa.Text)
              .Items.Remove(.Text)
              .Text = TexEmpresa.Text
            End With
            CambioInterno = False
          End If
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
          Cursor = Cursors.Default
        End If
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnModificar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnModificar.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtModificarRegistro
  End Sub

  Private Sub BtnNuevo_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNuevo.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtNuevoRegistro
  End Sub

  Private Sub BtnEliminar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnEliminar.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtEliminarRegistro
  End Sub

  Private Sub CmbEmpresa_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbEmpresa.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub NEmpresa_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub BtnImpositivaRapida_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImpositivaRapida.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NImpositiva") Then
      'Dim FrmNImpositiva As New NImpositiva
      'FrmNImpositiva.MdiParent = CType(MdiParent, VentaTec)
      'FrmNImpositiva.Visible = True
      Dim FrmNImpositiva As New NImpositiva
      FrmNImpositiva.MdiParent = CType(MdiParent, VentaTec)
      FrmNImpositiva.Visible = True
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(11).MenuItems(1).Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

End Class
