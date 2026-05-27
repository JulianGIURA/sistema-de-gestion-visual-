Public Class NTransporte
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
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents DisTransporte As System.Windows.Forms.GroupBox
    Friend WithEvents EtiqetaEmail As System.Windows.Forms.Label
    Friend WithEvents TexEmail As System.Windows.Forms.TextBox
    Friend WithEvents EqtLocalidad As System.Windows.Forms.Label
    Friend WithEvents EqtCodigo As System.Windows.Forms.Label
    Friend WithEvents TexCodigo As System.Windows.Forms.TextBox
    Public WithEvents CmbProvincia As System.Windows.Forms.ComboBox
    Friend WithEvents EqtProvincia As System.Windows.Forms.Label
    Friend WithEvents TexLocalidad As System.Windows.Forms.TextBox
    Friend WithEvents EqtCodigoPostal As System.Windows.Forms.Label
    Friend WithEvents TexCodigoPostal As System.Windows.Forms.TextBox
    Friend WithEvents EqtDomicilio As System.Windows.Forms.Label
    Friend WithEvents TexDomicilio As System.Windows.Forms.TextBox
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtTransportista As System.Windows.Forms.Label
    Friend WithEvents CmbTransportista As System.Windows.Forms.ComboBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtTelefono As System.Windows.Forms.Label
    Friend WithEvents TexTelefono As System.Windows.Forms.TextBox
    Friend WithEvents EqtContacto As System.Windows.Forms.Label
    Friend WithEvents TexContacto As System.Windows.Forms.TextBox
    Public WithEvents EqtVariable1 As System.Windows.Forms.Label
    Public WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    Public WithEvents EqtDocumento1 As System.Windows.Forms.Label
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents BtnValidar As System.Windows.Forms.Button
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(NTransporte))
        Me.EqtTransportista = New System.Windows.Forms.Label
        Me.CmbTransportista = New System.Windows.Forms.ComboBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.DisTransporte = New System.Windows.Forms.GroupBox
        Me.BtnValidar = New System.Windows.Forms.Button
        Me.EqtVariable1 = New System.Windows.Forms.Label
        Me.TexDocumento1 = New System.Windows.Forms.TextBox
        Me.EqtDocumento1 = New System.Windows.Forms.Label
        Me.EqtContacto = New System.Windows.Forms.Label
        Me.TexContacto = New System.Windows.Forms.TextBox
        Me.EqtTelefono = New System.Windows.Forms.Label
        Me.TexTelefono = New System.Windows.Forms.TextBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EtiqetaEmail = New System.Windows.Forms.Label
        Me.TexEmail = New System.Windows.Forms.TextBox
        Me.EqtLocalidad = New System.Windows.Forms.Label
        Me.EqtCodigo = New System.Windows.Forms.Label
        Me.TexCodigo = New System.Windows.Forms.TextBox
        Me.CmbProvincia = New System.Windows.Forms.ComboBox
        Me.EqtProvincia = New System.Windows.Forms.Label
        Me.TexLocalidad = New System.Windows.Forms.TextBox
        Me.EqtCodigoPostal = New System.Windows.Forms.Label
        Me.TexCodigoPostal = New System.Windows.Forms.TextBox
        Me.EqtDomicilio = New System.Windows.Forms.Label
        Me.TexDomicilio = New System.Windows.Forms.TextBox
        Me.EqtNombre = New System.Windows.Forms.Label
        Me.TexNombre = New System.Windows.Forms.TextBox
        Me.DisTransporte.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtTransportista
        '
        Me.EqtTransportista.AutoSize = True
        Me.EqtTransportista.Location = New System.Drawing.Point(16, 16)
        Me.EqtTransportista.Name = "EqtTransportista"
        Me.EqtTransportista.Size = New System.Drawing.Size(125, 16)
        Me.EqtTransportista.TabIndex = 170
        Me.EqtTransportista.Text = "Selección transportista :"
        '
        'CmbTransportista
        '
        Me.CmbTransportista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbTransportista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTransportista.Location = New System.Drawing.Point(168, 16)
        Me.CmbTransportista.Name = "CmbTransportista"
        Me.CmbTransportista.Size = New System.Drawing.Size(296, 21)
        Me.CmbTransportista.Sorted = True
        Me.CmbTransportista.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 400)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(117, 16)
        Me.EqtUsuario.TabIndex = 168
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 400)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TexUsuario.TabIndex = 167
        Me.TexUsuario.Text = ""
        '
        'BtnEliminar
        '
        Me.BtnEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnEliminar.Cursor = Cursors.Default
        Me.BtnEliminar.Enabled = False
        Me.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnEliminar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnEliminar.Location = New System.Drawing.Point(480, 256)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(128, 24)
        Me.BtnEliminar.TabIndex = 14
        Me.BtnEliminar.Text = "&Eliminar datos"
        '
        'BtnNuevo
        '
        Me.BtnNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNuevo.BackColor = System.Drawing.SystemColors.Control
        Me.BtnNuevo.Cursor = Cursors.Default
        Me.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnNuevo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnNuevo.Location = New System.Drawing.Point(480, 176)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(128, 24)
        Me.BtnNuevo.TabIndex = 13
        Me.BtnNuevo.Text = "&Alta de datos"
        '
        'BtnModificar
        '
        Me.BtnModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnModificar.Cursor = Cursors.Default
        Me.BtnModificar.Enabled = False
        Me.BtnModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnModificar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnModificar.Location = New System.Drawing.Point(480, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(128, 32)
        Me.BtnModificar.TabIndex = 12
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(528, 216)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 164
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(528, 136)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 165
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(528, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 166
        Me.Imagen1.TabStop = False
        '
        'DisTransporte
        '
        Me.DisTransporte.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisTransporte.Controls.Add(Me.BtnValidar)
        Me.DisTransporte.Controls.Add(Me.EqtVariable1)
        Me.DisTransporte.Controls.Add(Me.TexDocumento1)
        Me.DisTransporte.Controls.Add(Me.EqtDocumento1)
        Me.DisTransporte.Controls.Add(Me.EqtContacto)
        Me.DisTransporte.Controls.Add(Me.TexContacto)
        Me.DisTransporte.Controls.Add(Me.EqtTelefono)
        Me.DisTransporte.Controls.Add(Me.TexTelefono)
        Me.DisTransporte.Controls.Add(Me.EqtObervacion)
        Me.DisTransporte.Controls.Add(Me.TexObservacion)
        Me.DisTransporte.Controls.Add(Me.EtiqetaEmail)
        Me.DisTransporte.Controls.Add(Me.TexEmail)
        Me.DisTransporte.Controls.Add(Me.EqtLocalidad)
        Me.DisTransporte.Controls.Add(Me.EqtCodigo)
        Me.DisTransporte.Controls.Add(Me.TexCodigo)
        Me.DisTransporte.Controls.Add(Me.CmbProvincia)
        Me.DisTransporte.Controls.Add(Me.EqtProvincia)
        Me.DisTransporte.Controls.Add(Me.TexLocalidad)
        Me.DisTransporte.Controls.Add(Me.EqtCodigoPostal)
        Me.DisTransporte.Controls.Add(Me.TexCodigoPostal)
        Me.DisTransporte.Controls.Add(Me.EqtDomicilio)
        Me.DisTransporte.Controls.Add(Me.TexDomicilio)
        Me.DisTransporte.Controls.Add(Me.EqtNombre)
        Me.DisTransporte.Controls.Add(Me.TexNombre)
        Me.DisTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisTransporte.Location = New System.Drawing.Point(8, 48)
        Me.DisTransporte.Name = "DisTransporte"
        Me.DisTransporte.Size = New System.Drawing.Size(456, 344)
        Me.DisTransporte.TabIndex = 171
        Me.DisTransporte.TabStop = False
        Me.DisTransporte.Text = "Transportista activo"
        '
        'BtnValidar
        '
        Me.BtnValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnValidar.Location = New System.Drawing.Point(352, 280)
        Me.BtnValidar.Name = "BtnValidar"
        Me.BtnValidar.Size = New System.Drawing.Size(88, 24)
        Me.BtnValidar.TabIndex = 209
        Me.BtnValidar.Text = "&Validar C.U.I.T."
        '
        'EqtVariable1
        '
        Me.EqtVariable1.AutoSize = True
        Me.EqtVariable1.BackColor = System.Drawing.SystemColors.Control
        Me.EqtVariable1.Cursor = Cursors.Default
        Me.EqtVariable1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtVariable1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtVariable1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtVariable1.Location = New System.Drawing.Point(112, 280)
        Me.EqtVariable1.Name = "EqtVariable1"
        Me.EqtVariable1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtVariable1.Size = New System.Drawing.Size(37, 16)
        Me.EqtVariable1.TabIndex = 208
        Me.EqtVariable1.Text = "(V) (R)"
        '
        'TexDocumento1
        '
        Me.TexDocumento1.AcceptsReturn = True
        Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento1.AutoSize = False
        Me.TexDocumento1.BackColor = System.Drawing.SystemColors.Window
        Me.TexDocumento1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TexDocumento1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TexDocumento1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TexDocumento1.Location = New System.Drawing.Point(160, 280)
        Me.TexDocumento1.MaxLength = 35
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TexDocumento1.Size = New System.Drawing.Size(176, 19)
        Me.TexDocumento1.TabIndex = 10
        Me.TexDocumento1.Text = ""
        '
        'EqtDocumento1
        '
        Me.EqtDocumento1.AutoSize = True
        Me.EqtDocumento1.BackColor = System.Drawing.SystemColors.Control
        Me.EqtDocumento1.Cursor = Cursors.Default
        Me.EqtDocumento1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtDocumento1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EqtDocumento1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EqtDocumento1.Location = New System.Drawing.Point(16, 280)
        Me.EqtDocumento1.Name = "EqtDocumento1"
        Me.EqtDocumento1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EqtDocumento1.Size = New System.Drawing.Size(0, 16)
        Me.EqtDocumento1.TabIndex = 207
        '
        'EqtContacto
        '
        Me.EqtContacto.AutoSize = True
        Me.EqtContacto.Location = New System.Drawing.Point(16, 120)
        Me.EqtContacto.Name = "EqtContacto"
        Me.EqtContacto.Size = New System.Drawing.Size(56, 16)
        Me.EqtContacto.TabIndex = 205
        Me.EqtContacto.Text = "Contacto :"
        '
        'TexContacto
        '
        Me.TexContacto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexContacto.Location = New System.Drawing.Point(160, 120)
        Me.TexContacto.MaxLength = 50
        Me.TexContacto.Name = "TexContacto"
        Me.TexContacto.Size = New System.Drawing.Size(280, 20)
        Me.TexContacto.TabIndex = 5
        Me.TexContacto.Text = ""
        '
        'EqtTelefono
        '
        Me.EqtTelefono.AutoSize = True
        Me.EqtTelefono.Location = New System.Drawing.Point(16, 248)
        Me.EqtTelefono.Name = "EqtTelefono"
        Me.EqtTelefono.Size = New System.Drawing.Size(54, 16)
        Me.EqtTelefono.TabIndex = 203
        Me.EqtTelefono.Text = "Teléfono :"
        '
        'TexTelefono
        '
        Me.TexTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTelefono.Location = New System.Drawing.Point(160, 248)
        Me.TexTelefono.MaxLength = 50
        Me.TexTelefono.Name = "TexTelefono"
        Me.TexTelefono.Size = New System.Drawing.Size(280, 20)
        Me.TexTelefono.TabIndex = 9
        Me.TexTelefono.Text = ""
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 312)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 200
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(112, 312)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(328, 20)
        Me.TexObservacion.TabIndex = 11
        Me.TexObservacion.Text = ""
        '
        'EtiqetaEmail
        '
        Me.EtiqetaEmail.AutoSize = True
        Me.EtiqetaEmail.Location = New System.Drawing.Point(16, 216)
        Me.EtiqetaEmail.Name = "EtiqetaEmail"
        Me.EtiqetaEmail.Size = New System.Drawing.Size(43, 16)
        Me.EtiqetaEmail.TabIndex = 198
        Me.EtiqetaEmail.Text = "E-mail :"
        '
        'TexEmail
        '
        Me.TexEmail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexEmail.Location = New System.Drawing.Point(160, 216)
        Me.TexEmail.MaxLength = 50
        Me.TexEmail.Name = "TexEmail"
        Me.TexEmail.Size = New System.Drawing.Size(280, 20)
        Me.TexEmail.TabIndex = 8
        Me.TexEmail.Text = ""
        '
        'EqtLocalidad
        '
        Me.EqtLocalidad.AutoSize = True
        Me.EqtLocalidad.Location = New System.Drawing.Point(16, 152)
        Me.EqtLocalidad.Name = "EqtLocalidad"
        Me.EqtLocalidad.Size = New System.Drawing.Size(59, 16)
        Me.EqtLocalidad.TabIndex = 196
        Me.EqtLocalidad.Text = "Localidad :"
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 56)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(114, 16)
        Me.EqtCodigo.TabIndex = 195
        Me.EqtCodigo.Text = "Código alfanumérico :"
        '
        'TexCodigo
        '
        Me.TexCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigo.Location = New System.Drawing.Point(160, 56)
        Me.TexCodigo.MaxLength = 20
        Me.TexCodigo.Name = "TexCodigo"
        Me.TexCodigo.Size = New System.Drawing.Size(88, 20)
        Me.TexCodigo.TabIndex = 2
        Me.TexCodigo.Text = ""
        '
        'CmbProvincia
        '
        Me.CmbProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProvincia.BackColor = System.Drawing.SystemColors.Window
        Me.CmbProvincia.Cursor = Cursors.Default
        Me.CmbProvincia.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbProvincia.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CmbProvincia.ItemHeight = 14
        Me.CmbProvincia.Location = New System.Drawing.Point(160, 184)
        Me.CmbProvincia.Name = "CmbProvincia"
        Me.CmbProvincia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmbProvincia.Size = New System.Drawing.Size(280, 22)
        Me.CmbProvincia.Sorted = True
        Me.CmbProvincia.TabIndex = 7
        '
        'EqtProvincia
        '
        Me.EqtProvincia.AutoSize = True
        Me.EqtProvincia.Location = New System.Drawing.Point(16, 184)
        Me.EqtProvincia.Name = "EqtProvincia"
        Me.EqtProvincia.Size = New System.Drawing.Size(57, 16)
        Me.EqtProvincia.TabIndex = 192
        Me.EqtProvincia.Text = "Provincia :"
        '
        'TexLocalidad
        '
        Me.TexLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLocalidad.Location = New System.Drawing.Point(160, 152)
        Me.TexLocalidad.MaxLength = 50
        Me.TexLocalidad.Name = "TexLocalidad"
        Me.TexLocalidad.Size = New System.Drawing.Size(280, 20)
        Me.TexLocalidad.TabIndex = 6
        Me.TexLocalidad.Text = ""
        '
        'EqtCodigoPostal
        '
        Me.EqtCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCodigoPostal.AutoSize = True
        Me.EqtCodigoPostal.Location = New System.Drawing.Point(264, 56)
        Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
        Me.EqtCodigoPostal.Size = New System.Drawing.Size(80, 16)
        Me.EqtCodigoPostal.TabIndex = 190
        Me.EqtCodigoPostal.Text = "Código postal :"
        '
        'TexCodigoPostal
        '
        Me.TexCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigoPostal.Location = New System.Drawing.Point(352, 56)
        Me.TexCodigoPostal.MaxLength = 10
        Me.TexCodigoPostal.Name = "TexCodigoPostal"
        Me.TexCodigoPostal.Size = New System.Drawing.Size(88, 20)
        Me.TexCodigoPostal.TabIndex = 3
        Me.TexCodigoPostal.Text = ""
        '
        'EqtDomicilio
        '
        Me.EqtDomicilio.AutoSize = True
        Me.EqtDomicilio.Location = New System.Drawing.Point(16, 88)
        Me.EqtDomicilio.Name = "EqtDomicilio"
        Me.EqtDomicilio.Size = New System.Drawing.Size(57, 16)
        Me.EqtDomicilio.TabIndex = 188
        Me.EqtDomicilio.Text = "Domicilio :"
        '
        'TexDomicilio
        '
        Me.TexDomicilio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDomicilio.Location = New System.Drawing.Point(160, 88)
        Me.TexDomicilio.MaxLength = 50
        Me.TexDomicilio.Name = "TexDomicilio"
        Me.TexDomicilio.Size = New System.Drawing.Size(280, 20)
        Me.TexDomicilio.TabIndex = 4
        Me.TexDomicilio.Text = ""
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 24)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(69, 16)
        Me.EqtNombre.TabIndex = 186
        Me.EqtNombre.Text = "Nombre (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(160, 24)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.Size = New System.Drawing.Size(280, 20)
        Me.TexNombre.TabIndex = 1
        Me.TexNombre.Text = ""
        '
        'NTransporte
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(624, 430)
        Me.Controls.Add(Me.DisTransporte)
        Me.Controls.Add(Me.EqtTransportista)
        Me.Controls.Add(Me.CmbTransportista)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "NTransporte"
        Me.Text = "Nuevo/Modificar/Eliminar transportista"
        Me.DisTransporte.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionTransporte As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NTransporte_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        ' Activamos menú en caso de salida
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(2).MenuItems(1).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmNProveedor.BtnTransproteRapido.Enabled = True
        frmNCliente.BtnTransproteRapido.Enabled = True
    End Sub

    Private Sub NTransporte_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' inicializacion
        SubCargaCmb("Provincia", CmbProvincia)
        SubIconVentana(Me, "colectiv")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        CambioInterno = False
        SeleccionTransporte = ""
    End Sub

    Private Sub NTransporte_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTransporte")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada transportista
            CmbTransportista.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreTransporte").ToString = SinTransporte Then CmbTransportista.Items.Add(FTbl("NombreTransporte").ToString)
            Next
            ' documento
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            EqtDocumento1.Text = FTblGral("NombreDocumento").ToString
            If SeleccionTransporte <> "" Then
                CambioInterno = True
                CmbTransportista.Text = SeleccionTransporte
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbTransportista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbTransportista.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbTransportista.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & CmbTransportista.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    TexNombre.Text = FTbl("NombreTransporte").ToString
                    TexCodigo.Text = FTbl("CodigoTransporte").ToString
                    TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
                    TexDomicilio.Text = FTbl("Domicilio").ToString
                    TexContacto.Text = FTbl("Contacto").ToString
                    TexLocalidad.Text = FTbl("Localidad").ToString
                    CmbProvincia.Text = FTbl("Provincia").ToString
                    TexEmail.Text = FTbl("Email").ToString
                    TexTelefono.Text = FTbl("Telefono").ToString
                    TexDocumento1.Text = FTbl("ValorDocumento1").ToString
                    TexObservacion.Text = FTbl("Observacion").ToString
                    TexUsuario.Text = FTbl("Usuario").ToString
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                    ' Llevar foco a caja de texto
                    TexNombre.Focus()
                    Cursor = Cursors.Default
                End If
            End If
            ' Activar botón modificar en caso de haber algo seleccionado
            If CmbTransportista.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionTransporte = CmbTransportista.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisTransporte.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CmbProvincia.Text = ""
        TexUsuario.Text = ""
    End Sub

    Private Sub TexContacto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexContacto.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbProvincia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProvincia.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigo.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexEmail.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDomicilio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDomicilio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexCodigoPostal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigoPostal.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexTelefono_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexTelefono.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexDocumento1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDocumento1.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexLocalidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexLocalidad.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
            If CmbTransportista.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del transporte " & StrConv(CmbTransportista.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & CmbTransportista.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Eliminar registro
                    FTbl.Delete()
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Borrar registro en pantalla
                    SubLimpiarTex()
                    ' Borrar el banco en la combinada
                    CmbTransportista.Items.Remove(CmbTransportista.Text)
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

    Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
        Dim Continuar As Boolean = True
        Try
            ' Si la combinada de seleccion de transporte no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
            ' Saber también si está configurado preguntar
            If CmbTransportista.Text <> "" And PreguntarCrearModificar Then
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
                ' Abrir tabla
                SubAbrirTblBD("SELECT * FROM VTransporte")
                ' Si no hubo error se sigue
                Dim FNTbl As DataRow = TTbl.NewRow()
                FNTbl("NombreTransporte") = TexNombre.Text
                FNTbl("CodigoTransporte") = TexCodigo.Text
                FNTbl("CodigoPostal") = TexCodigoPostal.Text
                FNTbl("Domicilio") = TexDomicilio.Text
                FNTbl("Contacto") = TexContacto.Text
                FNTbl("Localidad") = TexLocalidad.Text
                FNTbl("Provincia") = CmbProvincia.Text
                FNTbl("Email") = TexEmail.Text
                FNTbl("Telefono") = TexTelefono.Text
                FNTbl("ValorDocumento1") = TexDocumento1.Text
                FNTbl("Observacion") = TexObservacion.Text
                FNTbl("Usuario") = UsuarioActual
                ' nueva fila a la tabla
                TTbl.Rows.Add(FNTbl)
                BDTbl.Update(TTbl)
                TTbl.AcceptChanges()
                MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                ' Ingresar valor a combinada
                CmbTransportista.Items.Add(TexNombre.Text)
                ' Cambiar el nombre
                CambioInterno = True
                CmbTransportista.Text = TexNombre.Text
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
        Dim Continuar As Boolean = True
        Try
            ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
            If CmbTransportista.Text = "" Then
                ' La combinada está vacía, no es posible modificar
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
                    SubAbrirTblBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & CmbTransportista.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Registrar las modificaciones
                    FTbl("NombreTransporte") = TexNombre.Text
                    FTbl("CodigoTransporte") = TexCodigo.Text
                    FTbl("CodigoPostal") = TexCodigoPostal.Text
                    FTbl("Domicilio") = TexDomicilio.Text
                    FTbl("Contacto") = TexContacto.Text
                    FTbl("Localidad") = TexLocalidad.Text
                    FTbl("Provincia") = CmbProvincia.Text
                    FTbl("Email") = TexEmail.Text
                    FTbl("Telefono") = TexTelefono.Text
                    FTbl("ValorDocumento1") = TexDocumento1.Text
                    FTbl("Observacion") = TexObservacion.Text
                    FTbl("Usuario") = UsuarioActual
                    ' datos a base
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Indicar que fue con éxito
                    MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Saber si se modificó la clave primaria
                    If TexNombre.Text <> CmbTransportista.Text Then
                        ' Cambió el nombre
                        ' Modificar la lista y seleccionar el nuevo
                        CambioInterno = True
                        CmbTransportista.Items.Add(TexNombre.Text)
                        CmbTransportista.Items.Remove(CmbTransportista.Text)
                        CmbTransportista.Text = TexNombre.Text
                        CambioInterno = False
                    End If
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

    Private Sub BtnModificar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnModificar.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtModificarRegistro
    End Sub

    Private Sub BtnNuevo_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNuevo.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtNuevoRegistro
    End Sub

    Private Sub BtnEliminar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnEliminar.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtEliminarRegistro
    End Sub

    Private Sub CmbTransportista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbTransportista.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NTransporte_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TexNombre_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNombre.KeyPress
        SubNombresEnMayuscula(e)
    End Sub

    Private Sub BtnValidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnValidar.Click
        SubCUITValido(TexDocumento1.Text)
    End Sub

End Class
