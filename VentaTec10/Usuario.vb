Public Class Usuario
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
    Public WithEvents BtnCancelar As System.Windows.Forms.Button
    Public WithEvents BtnAceptar As System.Windows.Forms.Button
    Public WithEvents TexClave As System.Windows.Forms.TextBox
    Public WithEvents EqtClave As System.Windows.Forms.Label
    Public WithEvents Image3 As System.Windows.Forms.PictureBox
    Public WithEvents Image2 As System.Windows.Forms.PictureBox
    Public WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents BtnCambioClave As System.Windows.Forms.Button
    Public WithEvents EtiqeutaNuevaClave As System.Windows.Forms.Label
    Public WithEvents TexUsuario As System.Windows.Forms.TextBox
    Public WithEvents TexNuevaClave As System.Windows.Forms.TextBox
    Public WithEvents TexNuevaClaveRepite As System.Windows.Forms.TextBox
    Public WithEvents EqtNuevaClaveRepite As System.Windows.Forms.Label
    Public WithEvents EqtClaveDefecto As System.Windows.Forms.Label
    Public WithEvents BtnNumero0 As System.Windows.Forms.Button
    Public WithEvents BtnNumero9 As System.Windows.Forms.Button
    Public WithEvents BtnNumero8 As System.Windows.Forms.Button
    Public WithEvents BtnNumero7 As System.Windows.Forms.Button
    Public WithEvents BtnNumero6 As System.Windows.Forms.Button
    Public WithEvents BtnNumero5 As System.Windows.Forms.Button
    Public WithEvents BtnNumero4 As System.Windows.Forms.Button
    Public WithEvents BtnNumero3 As System.Windows.Forms.Button
    Public WithEvents BtnNumero2 As System.Windows.Forms.Button
    Public WithEvents BtnNumero1 As System.Windows.Forms.Button
    Public WithEvents Image1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Usuario))
    Me.BtnCancelar = New System.Windows.Forms.Button()
    Me.BtnAceptar = New System.Windows.Forms.Button()
    Me.TexClave = New System.Windows.Forms.TextBox()
    Me.EqtClave = New System.Windows.Forms.Label()
    Me.Image3 = New System.Windows.Forms.PictureBox()
    Me.Image2 = New System.Windows.Forms.PictureBox()
    Me.TexUsuario = New System.Windows.Forms.TextBox()
    Me.EqtUsuario = New System.Windows.Forms.Label()
    Me.BtnCambioClave = New System.Windows.Forms.Button()
    Me.TexNuevaClave = New System.Windows.Forms.TextBox()
    Me.EtiqeutaNuevaClave = New System.Windows.Forms.Label()
    Me.TexNuevaClaveRepite = New System.Windows.Forms.TextBox()
    Me.EqtNuevaClaveRepite = New System.Windows.Forms.Label()
    Me.BtnNumero9 = New System.Windows.Forms.Button()
    Me.BtnNumero8 = New System.Windows.Forms.Button()
    Me.BtnNumero7 = New System.Windows.Forms.Button()
    Me.BtnNumero6 = New System.Windows.Forms.Button()
    Me.BtnNumero5 = New System.Windows.Forms.Button()
    Me.BtnNumero4 = New System.Windows.Forms.Button()
    Me.BtnNumero3 = New System.Windows.Forms.Button()
    Me.BtnNumero2 = New System.Windows.Forms.Button()
    Me.BtnNumero1 = New System.Windows.Forms.Button()
    Me.BtnNumero0 = New System.Windows.Forms.Button()
    Me.EqtClaveDefecto = New System.Windows.Forms.Label()
    Me.Image1 = New System.Windows.Forms.PictureBox()
    Me.EqtNumero = New System.Windows.Forms.Label()
    CType(Me.Image3, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Image2, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Image1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'BtnCancelar
    '
    Me.BtnCancelar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
    Me.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCancelar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnCancelar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnCancelar.Location = New System.Drawing.Point(240, 128)
    Me.BtnCancelar.Name = "BtnCancelar"
    Me.BtnCancelar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnCancelar.Size = New System.Drawing.Size(104, 25)
    Me.BtnCancelar.TabIndex = 16
    Me.BtnCancelar.Text = "&Salir"
    Me.BtnCancelar.UseVisualStyleBackColor = False
    '
    'BtnAceptar
    '
    Me.BtnAceptar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnAceptar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnAceptar.Enabled = False
    Me.BtnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnAceptar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnAceptar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnAceptar.Location = New System.Drawing.Point(240, 56)
    Me.BtnAceptar.Name = "BtnAceptar"
    Me.BtnAceptar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnAceptar.Size = New System.Drawing.Size(104, 25)
    Me.BtnAceptar.TabIndex = 15
    Me.BtnAceptar.Text = "&Aceptar"
    Me.BtnAceptar.UseVisualStyleBackColor = False
    '
    'TexClave
    '
    Me.TexClave.AcceptsReturn = True
    Me.TexClave.BackColor = System.Drawing.SystemColors.Window
    Me.TexClave.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexClave.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexClave.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexClave.Location = New System.Drawing.Point(120, 72)
    Me.TexClave.MaxLength = 4
    Me.TexClave.Name = "TexClave"
    Me.TexClave.PasswordChar = Global.Microsoft.VisualBasic.ChrW(35)
    Me.TexClave.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexClave.Size = New System.Drawing.Size(104, 20)
    Me.TexClave.TabIndex = 1
    '
    'EqtClave
    '
    Me.EqtClave.AutoSize = True
    Me.EqtClave.BackColor = System.Drawing.SystemColors.Control
    Me.EqtClave.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtClave.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtClave.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtClave.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtClave.Location = New System.Drawing.Point(5, 73)
    Me.EqtClave.Name = "EqtClave"
    Me.EqtClave.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtClave.Size = New System.Drawing.Size(116, 14)
    Me.EqtClave.TabIndex = 18
    Me.EqtClave.Text = "Contraseña numérica :"
    '
    'Image3
    '
    Me.Image3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Image3.Location = New System.Drawing.Point(280, 88)
    Me.Image3.Name = "Image3"
    Me.Image3.Size = New System.Drawing.Size(32, 32)
    Me.Image3.TabIndex = 21
    Me.Image3.TabStop = False
    '
    'Image2
    '
    Me.Image2.Cursor = System.Windows.Forms.Cursors.Default
    Me.Image2.Location = New System.Drawing.Point(280, 16)
    Me.Image2.Name = "Image2"
    Me.Image2.Size = New System.Drawing.Size(32, 32)
    Me.Image2.TabIndex = 22
    Me.Image2.TabStop = False
    '
    'TexUsuario
    '
    Me.TexUsuario.AcceptsReturn = True
    Me.TexUsuario.BackColor = System.Drawing.SystemColors.Window
    Me.TexUsuario.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexUsuario.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexUsuario.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexUsuario.Location = New System.Drawing.Point(120, 32)
    Me.TexUsuario.MaxLength = 20
    Me.TexUsuario.Name = "TexUsuario"
    Me.TexUsuario.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexUsuario.Size = New System.Drawing.Size(104, 20)
    Me.TexUsuario.TabIndex = 0
    '
    'EqtUsuario
    '
    Me.EqtUsuario.AutoSize = True
    Me.EqtUsuario.BackColor = System.Drawing.SystemColors.Control
    Me.EqtUsuario.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtUsuario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtUsuario.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtUsuario.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtUsuario.Location = New System.Drawing.Point(64, 33)
    Me.EqtUsuario.Name = "EqtUsuario"
    Me.EqtUsuario.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtUsuario.Size = New System.Drawing.Size(50, 14)
    Me.EqtUsuario.TabIndex = 24
    Me.EqtUsuario.Text = "Usuario :"
    '
    'BtnCambioClave
    '
    Me.BtnCambioClave.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCambioClave.Location = New System.Drawing.Point(16, 128)
    Me.BtnCambioClave.Name = "BtnCambioClave"
    Me.BtnCambioClave.Size = New System.Drawing.Size(177, 24)
    Me.BtnCambioClave.TabIndex = 12
    Me.BtnCambioClave.Text = "< Ca&mbiar contraseña de acceso"
    '
    'TexNuevaClave
    '
    Me.TexNuevaClave.AcceptsReturn = True
    Me.TexNuevaClave.BackColor = System.Drawing.SystemColors.Window
    Me.TexNuevaClave.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexNuevaClave.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexNuevaClave.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexNuevaClave.Location = New System.Drawing.Point(120, 165)
    Me.TexNuevaClave.MaxLength = 4
    Me.TexNuevaClave.Name = "TexNuevaClave"
    Me.TexNuevaClave.PasswordChar = Global.Microsoft.VisualBasic.ChrW(35)
    Me.TexNuevaClave.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexNuevaClave.Size = New System.Drawing.Size(104, 20)
    Me.TexNuevaClave.TabIndex = 13
    '
    'EtiqeutaNuevaClave
    '
    Me.EtiqeutaNuevaClave.AutoSize = True
    Me.EtiqeutaNuevaClave.BackColor = System.Drawing.SystemColors.Control
    Me.EtiqeutaNuevaClave.Cursor = System.Windows.Forms.Cursors.Default
    Me.EtiqeutaNuevaClave.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EtiqeutaNuevaClave.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EtiqeutaNuevaClave.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EtiqeutaNuevaClave.Location = New System.Drawing.Point(16, 168)
    Me.EtiqeutaNuevaClave.Name = "EtiqeutaNuevaClave"
    Me.EtiqeutaNuevaClave.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EtiqeutaNuevaClave.Size = New System.Drawing.Size(103, 14)
    Me.EtiqeutaNuevaClave.TabIndex = 27
    Me.EtiqeutaNuevaClave.Text = "Nueva Contraseña :"
    '
    'TexNuevaClaveRepite
    '
    Me.TexNuevaClaveRepite.AcceptsReturn = True
    Me.TexNuevaClaveRepite.BackColor = System.Drawing.SystemColors.Window
    Me.TexNuevaClaveRepite.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexNuevaClaveRepite.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexNuevaClaveRepite.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexNuevaClaveRepite.Location = New System.Drawing.Point(120, 205)
    Me.TexNuevaClaveRepite.MaxLength = 4
    Me.TexNuevaClaveRepite.Name = "TexNuevaClaveRepite"
    Me.TexNuevaClaveRepite.PasswordChar = Global.Microsoft.VisualBasic.ChrW(35)
    Me.TexNuevaClaveRepite.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexNuevaClaveRepite.Size = New System.Drawing.Size(104, 20)
    Me.TexNuevaClaveRepite.TabIndex = 14
    '
    'EqtNuevaClaveRepite
    '
    Me.EqtNuevaClaveRepite.AutoSize = True
    Me.EqtNuevaClaveRepite.BackColor = System.Drawing.SystemColors.Control
    Me.EqtNuevaClaveRepite.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtNuevaClaveRepite.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtNuevaClaveRepite.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtNuevaClaveRepite.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtNuevaClaveRepite.Location = New System.Drawing.Point(16, 208)
    Me.EqtNuevaClaveRepite.Name = "EqtNuevaClaveRepite"
    Me.EqtNuevaClaveRepite.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtNuevaClaveRepite.Size = New System.Drawing.Size(106, 14)
    Me.EqtNuevaClaveRepite.TabIndex = 29
    Me.EqtNuevaClaveRepite.Text = "Repetir Contraseña :"
    '
    'BtnNumero9
    '
    Me.BtnNumero9.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero9.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero9.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero9.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero9.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero9.Location = New System.Drawing.Point(208, 96)
    Me.BtnNumero9.Name = "BtnNumero9"
    Me.BtnNumero9.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero9.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero9.TabIndex = 11
    Me.BtnNumero9.Text = "&9"
    Me.BtnNumero9.UseVisualStyleBackColor = False
    '
    'BtnNumero8
    '
    Me.BtnNumero8.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero8.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero8.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero8.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero8.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero8.Location = New System.Drawing.Point(192, 96)
    Me.BtnNumero8.Name = "BtnNumero8"
    Me.BtnNumero8.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero8.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero8.TabIndex = 10
    Me.BtnNumero8.Text = "&8"
    Me.BtnNumero8.UseVisualStyleBackColor = False
    '
    'BtnNumero7
    '
    Me.BtnNumero7.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero7.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero7.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero7.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero7.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero7.Location = New System.Drawing.Point(176, 96)
    Me.BtnNumero7.Name = "BtnNumero7"
    Me.BtnNumero7.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero7.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero7.TabIndex = 9
    Me.BtnNumero7.Text = "&7"
    Me.BtnNumero7.UseVisualStyleBackColor = False
    '
    'BtnNumero6
    '
    Me.BtnNumero6.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero6.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero6.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero6.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero6.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero6.Location = New System.Drawing.Point(160, 96)
    Me.BtnNumero6.Name = "BtnNumero6"
    Me.BtnNumero6.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero6.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero6.TabIndex = 8
    Me.BtnNumero6.Text = "&6"
    Me.BtnNumero6.UseVisualStyleBackColor = False
    '
    'BtnNumero5
    '
    Me.BtnNumero5.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero5.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero5.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero5.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero5.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero5.Location = New System.Drawing.Point(144, 96)
    Me.BtnNumero5.Name = "BtnNumero5"
    Me.BtnNumero5.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero5.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero5.TabIndex = 7
    Me.BtnNumero5.Text = "&5"
    Me.BtnNumero5.UseVisualStyleBackColor = False
    '
    'BtnNumero4
    '
    Me.BtnNumero4.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero4.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero4.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero4.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero4.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero4.Location = New System.Drawing.Point(128, 96)
    Me.BtnNumero4.Name = "BtnNumero4"
    Me.BtnNumero4.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero4.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero4.TabIndex = 6
    Me.BtnNumero4.Text = "&4"
    Me.BtnNumero4.UseVisualStyleBackColor = False
    '
    'BtnNumero3
    '
    Me.BtnNumero3.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero3.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero3.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero3.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero3.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero3.Location = New System.Drawing.Point(112, 96)
    Me.BtnNumero3.Name = "BtnNumero3"
    Me.BtnNumero3.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero3.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero3.TabIndex = 5
    Me.BtnNumero3.Text = "&3"
    Me.BtnNumero3.UseVisualStyleBackColor = False
    '
    'BtnNumero2
    '
    Me.BtnNumero2.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero2.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero2.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero2.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero2.Location = New System.Drawing.Point(96, 96)
    Me.BtnNumero2.Name = "BtnNumero2"
    Me.BtnNumero2.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero2.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero2.TabIndex = 4
    Me.BtnNumero2.Text = "&2"
    Me.BtnNumero2.UseVisualStyleBackColor = False
    '
    'BtnNumero1
    '
    Me.BtnNumero1.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero1.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero1.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero1.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero1.Location = New System.Drawing.Point(80, 96)
    Me.BtnNumero1.Name = "BtnNumero1"
    Me.BtnNumero1.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero1.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero1.TabIndex = 3
    Me.BtnNumero1.Text = "&1"
    Me.BtnNumero1.UseVisualStyleBackColor = False
    '
    'BtnNumero0
    '
    Me.BtnNumero0.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNumero0.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNumero0.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNumero0.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNumero0.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNumero0.Location = New System.Drawing.Point(64, 96)
    Me.BtnNumero0.Name = "BtnNumero0"
    Me.BtnNumero0.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNumero0.Size = New System.Drawing.Size(17, 25)
    Me.BtnNumero0.TabIndex = 2
    Me.BtnNumero0.Text = "&0"
    Me.BtnNumero0.UseVisualStyleBackColor = False
    '
    'EqtClaveDefecto
    '
    Me.EqtClaveDefecto.AutoSize = True
    Me.EqtClaveDefecto.BackColor = System.Drawing.SystemColors.Control
    Me.EqtClaveDefecto.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtClaveDefecto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtClaveDefecto.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtClaveDefecto.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtClaveDefecto.Location = New System.Drawing.Point(8, 8)
    Me.EqtClaveDefecto.Name = "EqtClaveDefecto"
    Me.EqtClaveDefecto.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtClaveDefecto.Size = New System.Drawing.Size(263, 14)
    Me.EqtClaveDefecto.TabIndex = 30
    Me.EqtClaveDefecto.Text = "Usuario ""Admin"" Contraseña predeterminada : ""1234"""
    '
    'Image1
    '
    Me.Image1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Image1.Image = CType(resources.GetObject("Image1.Image"), System.Drawing.Image)
    Me.Image1.Location = New System.Drawing.Point(16, 32)
    Me.Image1.Name = "Image1"
    Me.Image1.Size = New System.Drawing.Size(32, 32)
    Me.Image1.TabIndex = 41
    Me.Image1.TabStop = False
    '
    'EqtNumero
    '
    Me.EqtNumero.Location = New System.Drawing.Point(8, 96)
    Me.EqtNumero.Name = "EqtNumero"
    Me.EqtNumero.Size = New System.Drawing.Size(56, 25)
    Me.EqtNumero.TabIndex = 42
    Me.EqtNumero.Text = "Números clave"
    '
    'Usuario
    '
    Me.AcceptButton = Me.BtnAceptar
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.CancelButton = Me.BtnCancelar
    Me.ClientSize = New System.Drawing.Size(354, 160)
    Me.Controls.Add(Me.EqtNumero)
    Me.Controls.Add(Me.Image1)
    Me.Controls.Add(Me.BtnNumero9)
    Me.Controls.Add(Me.BtnNumero8)
    Me.Controls.Add(Me.BtnNumero7)
    Me.Controls.Add(Me.BtnNumero6)
    Me.Controls.Add(Me.BtnNumero5)
    Me.Controls.Add(Me.BtnNumero4)
    Me.Controls.Add(Me.BtnNumero3)
    Me.Controls.Add(Me.BtnNumero2)
    Me.Controls.Add(Me.BtnNumero1)
    Me.Controls.Add(Me.BtnNumero0)
    Me.Controls.Add(Me.EqtClaveDefecto)
    Me.Controls.Add(Me.TexNuevaClaveRepite)
    Me.Controls.Add(Me.EqtNuevaClaveRepite)
    Me.Controls.Add(Me.TexNuevaClave)
    Me.Controls.Add(Me.EtiqeutaNuevaClave)
    Me.Controls.Add(Me.BtnCambioClave)
    Me.Controls.Add(Me.TexUsuario)
    Me.Controls.Add(Me.EqtUsuario)
    Me.Controls.Add(Me.BtnCancelar)
    Me.Controls.Add(Me.BtnAceptar)
    Me.Controls.Add(Me.TexClave)
    Me.Controls.Add(Me.EqtClave)
    Me.Controls.Add(Me.Image3)
    Me.Controls.Add(Me.Image2)
    Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
    Me.MaximizeBox = False
    Me.MinimizeBox = False
    Me.Name = "Usuario"
    Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
    Me.Text = "Usuarios - Gestion"
    CType(Me.Image3, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Image2, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Image1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Private Sub Usuario_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconRegistrar(Image2)
    SubIconSalir(Image3)
    'SubIconVentana(Me, "VentaTec10")
    ' ATENCION: ESTO ES PROVISORIO
    ' Colocar Admin por defecto si estamos en estado Demo
    ' ATENCION: ESTO EN REALIDAD NO FUNCIONA PORQUE NO ESTA ESTABLECIDO EL ESTADO DE PROGRAMA
    'If EstadoPrograma = Demo Or EstadoPrograma = "" Then TexUsuario.Text = "Admin"
  End Sub

  Private Sub BtnCambioClave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCambioClave.Click
    Const CmtAceptar As String = "&Aceptar"
    Const CmtCambioClave As String = " Ca&mbiar clave"
    ' Transforma la ventana para cambiar o no clave
    If Height = 272 Then
      ' Formato cambio de clave
      ' Cambiar a no clave
      Height = 192
      BtnAceptar.Text = CmtAceptar
      BtnCambioClave.Text = "<" & CmtCambioClave
    Else
      ' Formato no cambio de clave
      ' Cambiar a clave
      Height = 272
      BtnAceptar.Text = "Cambiar y " & CmtAceptar
      BtnCambioClave.Text = ">" & CmtCambioClave
    End If
  End Sub

  Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
    End
  End Sub

  Private Sub Usuario_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
    If UsuarioActual = "" Then End
  End Sub

  Private Sub TexUsuario_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexUsuario.TextChanged
    If TexUsuario.Text = "" Or TexClave.Text = "" Then
      BtnAceptar.Enabled = False
    Else
      BtnAceptar.Enabled = True
    End If
  End Sub

  Private Sub TexClave_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexClave.KeyPress
    SubCondicionNumeroEntero(TexClave, e.KeyChar)
  End Sub

  Private Sub TexNuevaClave_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNuevaClave.KeyPress
    SubCondicionNumeroEntero(TexNuevaClave, e.KeyChar)
  End Sub

  Private Sub TexNuevaClaveRepite_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNuevaClaveRepite.KeyPress
    SubCondicionNumeroEntero(TexNuevaClaveRepite, e.KeyChar)
  End Sub

  Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
    Try
      SubAbrirTblBDGral("SELECT * FROM VUsuarios WHERE Usuario = '" & Trim(TexUsuario.Text) & "'")
      ' Diferenciar entre cambiar clave y solo ingresar
      If BtnAceptar.Text = "&Aceptar" Then
        If TTblGral.Rows.Count = 0 Then
          ' Saber si hay registro
          'If CBool(Err.Number) Then
          ' No existe registro
          MessageBox.Show("El ""Nombre de usuario"" no es válido.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
          Dim FTblGral As DataRow = TTblGral.Rows(0)
          ' Verificar clave
          'ATENCION: CLAVE * 2 - 150
          ' ATENCION: NO VA CAMBIO COMA POR PUNTO PORQUE ES SIN DECIMALES
          'If Val(FTblGral("Clave").ToString) = CInt(TexClave.Text) * 2 - 150 Then
          If CInt(FTblGral("Clave").ToString) = CInt(TexClave.Text) * 2 - 150 Then
            ' La clave es correcta
            UsuarioActual = TexUsuario.Text
            Close()
          Else
            ' La clave no es correcta
            MessageBox.Show("La ""Contraseña de acceso"" no es válida, y/o el ""Nombre de usuario"" es incorrecto.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            UsuarioActual = ""
          End If
        End If
      Else
        If TTblGral.Rows.Count = 0 Then
          ' Cambiar clave e ingresar
          'Dim FTblGral As DataRow = TTblGral.Rows(0)
          '' Saber si hay registro
          'If CBool(Err.Number) Then
          ' No existe registro
          MessageBox.Show("El ""Nombre de usuario"" no es válido.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
          Dim FTblGral As DataRow = TTblGral.Rows(0)
          ' Verificar que la clave antigua es correcta
          ' ATENCION: NO VA CAMBIO COMA POR PUNTO PORQUE ES SIN DECIMALES
          If Val(FTblGral("Clave").ToString) = CInt(TexClave.Text) * 2 - 150 Then
            ' La clave es correcta
            ' Verificar que los dos claves son iguales
            ' ATENCION: NO VA CAMBIO COMA POR PUNTO PORQUE ES SIN DECIMALES
            If CInt(TexNuevaClave.Text) = CInt(TexNuevaClaveRepite.Text) Then
              ' Cambiar clave
              ' ATENCION: NO VA CAMBIO COMA POR PUNTO PORQUE ES SIN DECIMALES
              FTblGral("Clave") = CInt(TexNuevaClave.Text) * 2 - 150
              ' datos a base
              BDTblGral.Update(TTblGral)
              TTblGral.AcceptChanges()
              '' Todo correcto
              UsuarioActual = TexUsuario.Text
              Close()
            Else
              ' No son iguales las claves nuevas
              MessageBox.Show("Las nuevas ""Contraseña de acceso"" ingresadas no son coincidentes.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
              UsuarioActual = ""
            End If
          Else
            ' La clave no es correcta
            MessageBox.Show("El ""Contraseña de acceso"" actual es incorrecta.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            UsuarioActual = ""
          End If
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnNumero0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero0.Click, BtnNumero1.Click, BtnNumero2.Click, BtnNumero3.Click, BtnNumero4.Click, BtnNumero5.Click, BtnNumero6.Click, BtnNumero7.Click, BtnNumero8.Click, BtnNumero9.Click
    'If Len(TexClave.Text) < 4 Then TexClave.Text += "0"
    If TexClave.Text.Length < 4 Then TexClave.Text = TexClave.Text & sender.ToString.Substring(sender.ToString.Length - 1)
  End Sub
  'Private Sub BtnNumero4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero4.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "4"
  'End Sub
  'Private Sub BtnNumero5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero5.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "5"
  'End Sub
  'Private Sub BtnNumero6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero6.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "6"
  'End Sub
  'Private Sub BtnNumero7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero7.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "7"
  'End Sub
  'Private Sub BtnNumero8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero8.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "8"
  'End Sub
  'Private Sub BtnNumero9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero9.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "9"
  'End Sub
  'Private Sub BtnNumero1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero1.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "1"
  'End Sub
  'Private Sub BtnNumero2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero2.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "2"
  'End Sub
  'Private Sub BtnNumero3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNumero3.Click
  'If Len(TexClave.Text) < 4 Then TexClave.Text += "3"
  'End Sub

  Private Sub TexClave_TextChanged(sender As Object, e As System.EventArgs) Handles TexClave.TextChanged
    If TexUsuario.Text = "" Or TexClave.Text = "" Then
      BtnAceptar.Enabled = False
    Else
      BtnAceptar.Enabled = True
    End If
  End Sub

End Class
