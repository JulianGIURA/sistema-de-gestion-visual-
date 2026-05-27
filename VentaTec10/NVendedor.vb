Public Class NVendedor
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
    Friend WithEvents EqtVendedor As System.Windows.Forms.Label
    Friend WithEvents CmbVendedor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents DisVendedor As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComosion As System.Windows.Forms.Label
    Friend WithEvents TexComision As System.Windows.Forms.TextBox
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
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtPorcentaje As System.Windows.Forms.Label
    Friend WithEvents EqtTelefono As System.Windows.Forms.Label
    Friend WithEvents TexTelefono As System.Windows.Forms.TextBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtVendedor = New System.Windows.Forms.Label
        Me.CmbVendedor = New System.Windows.Forms.ComboBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.DisVendedor = New System.Windows.Forms.GroupBox
        Me.EqtTelefono = New System.Windows.Forms.Label
        Me.TexTelefono = New System.Windows.Forms.TextBox
        Me.EqtPorcentaje = New System.Windows.Forms.Label
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtComosion = New System.Windows.Forms.Label
        Me.TexComision = New System.Windows.Forms.TextBox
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
        Me.DisVendedor.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtVendedor
        '
        Me.EqtVendedor.AutoSize = True
        Me.EqtVendedor.Location = New System.Drawing.Point(24, 16)
        Me.EqtVendedor.Name = "EqtVendedor"
        Me.EqtVendedor.Size = New System.Drawing.Size(110, 16)
        Me.EqtVendedor.TabIndex = 137
        Me.EqtVendedor.Text = "Selección vendedor :"
        '
        'CmbVendedor
        '
        Me.CmbVendedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbVendedor.Location = New System.Drawing.Point(176, 16)
        Me.CmbVendedor.Name = "CmbVendedor"
        Me.CmbVendedor.Size = New System.Drawing.Size(296, 21)
        Me.CmbVendedor.Sorted = True
        Me.CmbVendedor.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 368)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(117, 16)
        Me.EqtUsuario.TabIndex = 135
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 368)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(280, 20)
        Me.TexUsuario.TabIndex = 134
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
        Me.BtnEliminar.Location = New System.Drawing.Point(488, 256)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(104, 24)
        Me.BtnEliminar.TabIndex = 13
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
        Me.BtnNuevo.Location = New System.Drawing.Point(488, 176)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(104, 24)
        Me.BtnNuevo.TabIndex = 12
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
        Me.BtnModificar.Location = New System.Drawing.Point(488, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
        Me.BtnModificar.TabIndex = 11
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(528, 216)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 131
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(528, 136)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 132
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(528, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 133
        Me.Imagen1.TabStop = False
        '
        'DisVendedor
        '
        Me.DisVendedor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisVendedor.Controls.Add(Me.EqtTelefono)
        Me.DisVendedor.Controls.Add(Me.TexTelefono)
        Me.DisVendedor.Controls.Add(Me.EqtPorcentaje)
        Me.DisVendedor.Controls.Add(Me.EqtObervacion)
        Me.DisVendedor.Controls.Add(Me.TexObservacion)
        Me.DisVendedor.Controls.Add(Me.EqtComosion)
        Me.DisVendedor.Controls.Add(Me.TexComision)
        Me.DisVendedor.Controls.Add(Me.EtiqetaEmail)
        Me.DisVendedor.Controls.Add(Me.TexEmail)
        Me.DisVendedor.Controls.Add(Me.EqtLocalidad)
        Me.DisVendedor.Controls.Add(Me.EqtCodigo)
        Me.DisVendedor.Controls.Add(Me.TexCodigo)
        Me.DisVendedor.Controls.Add(Me.CmbProvincia)
        Me.DisVendedor.Controls.Add(Me.EqtProvincia)
        Me.DisVendedor.Controls.Add(Me.TexLocalidad)
        Me.DisVendedor.Controls.Add(Me.EqtCodigoPostal)
        Me.DisVendedor.Controls.Add(Me.TexCodigoPostal)
        Me.DisVendedor.Controls.Add(Me.EqtDomicilio)
        Me.DisVendedor.Controls.Add(Me.TexDomicilio)
        Me.DisVendedor.Controls.Add(Me.EqtNombre)
        Me.DisVendedor.Controls.Add(Me.TexNombre)
        Me.DisVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisVendedor.Location = New System.Drawing.Point(16, 48)
        Me.DisVendedor.Name = "DisVendedor"
        Me.DisVendedor.Size = New System.Drawing.Size(456, 312)
        Me.DisVendedor.TabIndex = 138
        Me.DisVendedor.TabStop = False
        Me.DisVendedor.Text = "Vendedor activo"
        '
        'EqtTelefono
        '
        Me.EqtTelefono.AutoSize = True
        Me.EqtTelefono.Location = New System.Drawing.Point(16, 184)
        Me.EqtTelefono.Name = "EqtTelefono"
        Me.EqtTelefono.Size = New System.Drawing.Size(54, 16)
        Me.EqtTelefono.TabIndex = 182
        Me.EqtTelefono.Text = "Teléfono :"
        '
        'TexTelefono
        '
        Me.TexTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTelefono.Location = New System.Drawing.Point(160, 184)
        Me.TexTelefono.MaxLength = 50
        Me.TexTelefono.Name = "TexTelefono"
        Me.TexTelefono.Size = New System.Drawing.Size(280, 20)
        Me.TexTelefono.TabIndex = 7
        Me.TexTelefono.Text = ""
        '
        'EqtPorcentaje
        '
        Me.EqtPorcentaje.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtPorcentaje.AutoSize = True
        Me.EqtPorcentaje.Location = New System.Drawing.Point(240, 248)
        Me.EqtPorcentaje.Name = "EqtPorcentaje"
        Me.EqtPorcentaje.Size = New System.Drawing.Size(14, 16)
        Me.EqtPorcentaje.TabIndex = 180
        Me.EqtPorcentaje.Text = "%"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 280)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 178
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(160, 280)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(280, 20)
        Me.TexObservacion.TabIndex = 10
        Me.TexObservacion.Text = ""
        '
        'EqtComosion
        '
        Me.EqtComosion.AutoSize = True
        Me.EqtComosion.Location = New System.Drawing.Point(16, 248)
        Me.EqtComosion.Name = "EqtComosion"
        Me.EqtComosion.Size = New System.Drawing.Size(132, 16)
        Me.EqtComosion.TabIndex = 177
        Me.EqtComosion.Text = "Comisión porcentual (R) :"
        '
        'TexComision
        '
        Me.TexComision.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexComision.Location = New System.Drawing.Point(160, 248)
        Me.TexComision.Name = "TexComision"
        Me.TexComision.Size = New System.Drawing.Size(72, 20)
        Me.TexComision.TabIndex = 9
        Me.TexComision.Text = ""
        '
        'EtiqetaEmail
        '
        Me.EtiqetaEmail.AutoSize = True
        Me.EtiqetaEmail.Location = New System.Drawing.Point(16, 216)
        Me.EtiqetaEmail.Name = "EtiqetaEmail"
        Me.EtiqetaEmail.Size = New System.Drawing.Size(43, 16)
        Me.EtiqetaEmail.TabIndex = 175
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
        Me.EqtLocalidad.Location = New System.Drawing.Point(16, 120)
        Me.EqtLocalidad.Name = "EqtLocalidad"
        Me.EqtLocalidad.Size = New System.Drawing.Size(59, 16)
        Me.EqtLocalidad.TabIndex = 173
        Me.EqtLocalidad.Text = "Localidad :"
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 56)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(114, 16)
        Me.EqtCodigo.TabIndex = 171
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
        Me.CmbProvincia.Location = New System.Drawing.Point(160, 152)
        Me.CmbProvincia.Name = "CmbProvincia"
        Me.CmbProvincia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmbProvincia.Size = New System.Drawing.Size(280, 22)
        Me.CmbProvincia.Sorted = True
        Me.CmbProvincia.TabIndex = 6
        '
        'EqtProvincia
        '
        Me.EqtProvincia.AutoSize = True
        Me.EqtProvincia.Location = New System.Drawing.Point(16, 152)
        Me.EqtProvincia.Name = "EqtProvincia"
        Me.EqtProvincia.Size = New System.Drawing.Size(57, 16)
        Me.EqtProvincia.TabIndex = 168
        Me.EqtProvincia.Text = "Provincia :"
        '
        'TexLocalidad
        '
        Me.TexLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLocalidad.Location = New System.Drawing.Point(160, 120)
        Me.TexLocalidad.MaxLength = 50
        Me.TexLocalidad.Name = "TexLocalidad"
        Me.TexLocalidad.Size = New System.Drawing.Size(280, 20)
        Me.TexLocalidad.TabIndex = 5
        Me.TexLocalidad.Text = ""
        '
        'EqtCodigoPostal
        '
        Me.EqtCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCodigoPostal.AutoSize = True
        Me.EqtCodigoPostal.Location = New System.Drawing.Point(264, 56)
        Me.EqtCodigoPostal.Name = "EqtCodigoPostal"
        Me.EqtCodigoPostal.Size = New System.Drawing.Size(80, 16)
        Me.EqtCodigoPostal.TabIndex = 166
        Me.EqtCodigoPostal.Text = "Código postal :"
        '
        'TexCodigoPostal
        '
        Me.TexCodigoPostal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.EqtDomicilio.TabIndex = 164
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
        Me.EqtNombre.TabIndex = 162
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
        'NVendedor
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(608, 398)
        Me.Controls.Add(Me.DisVendedor)
        Me.Controls.Add(Me.EqtVendedor)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbVendedor)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NVendedor"
        Me.Text = "Nuevo/Modificar/Eliminar vendedor"
        Me.DisVendedor.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionVendedor As String
  Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean

  Private Sub NVendedor_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
        e.Cancel = True
        Exit Sub
      End If
    End If
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(1).MenuItems(1).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    frmNCliente.BtnVendedorRapido.Enabled = True
  End Sub

  Private Sub NVendedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' inicializacion
    SubIconVentana(Me, "Argentina")
    SubCargaCmb("Provincia", CmbProvincia)
    SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
    CambioInterno = False
    SeleccionVendedor = ""
  End Sub

  Private Sub TexComision_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexComision.KeyPress
    SubCondicionNumeroReal(TexComision, e.KeyChar)
  End Sub

  Private Sub NVendedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VVendedor")
      ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
      '' Limpiar controles
      'SubLimpiarTex()
      ' combinada vendedor
      CmbVendedor.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        If Not FTbl("NombreVendedor").ToString = SinVendedor Then CmbVendedor.Items.Add(FTbl("NombreVendedor").ToString)
      Next
      If SeleccionVendedor <> "" Then
        CambioInterno = True
        CmbVendedor.Text = SeleccionVendedor
        CambioInterno = False
      End If
      ' inicialización
      DatosNoGuardados = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbVendedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbVendedor.SelectedIndexChanged
    Dim Continuar As Boolean
    Try
      ' En caso de no ser nulo, pasar valores a pantalla
      If CmbVendedor.Text <> "" And Not CambioInterno Then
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
          SubAbrirTblBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & CmbVendedor.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' visualizar datos
          TexNombre.Text = FTbl("NombreVendedor").ToString
          TexCodigo.Text = FTbl("CodigoVendedor").ToString
          TexCodigoPostal.Text = FTbl("CodigoPostal").ToString
          TexDomicilio.Text = FTbl("Domicilio").ToString
          TexLocalidad.Text = FTbl("Localidad").ToString
          CmbProvincia.Text = FTbl("Provincia").ToString
          TexEmail.Text = FTbl("Email").ToString
          TexTelefono.Text = FTbl("Telefono").ToString
          TexComision.Text = FTbl("Comision").ToString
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
      If CmbVendedor.Text = "" Then
        BtnModificar.Enabled = False
        BtnEliminar.Enabled = False
      Else
        BtnModificar.Enabled = True
        BtnEliminar.Enabled = True
      End If
      ' Indicar selección
      SeleccionVendedor = CmbVendedor.Text
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.DisVendedor.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    CmbProvincia.Text = ""
    TexUsuario.Text = ""
  End Sub

  Private Sub TexTelefono_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexTelefono.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub CmbProvincia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProvincia.SelectedIndexChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigo.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexDomicilio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDomicilio.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexEmail.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexComision_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexComision.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexCodigoPostal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCodigoPostal.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexLocalidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexLocalidad.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de vendedor está vacía, no es posible eliminar
      If CmbVendedor.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "del vendedor " & StrConv(CmbVendedor.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & CmbVendedor.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar registro en pantalla
          SubLimpiarTex()
          ' Borrar el vendedor en la combinada
          CmbVendedor.Items.Remove(CmbVendedor.Text)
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
      ' Si la combinada de seleccion de vendedor no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      ' Saber también si está configurado preguntar
      If CmbVendedor.Text <> "" And PreguntarCrearModificar Then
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
        SubAbrirTblBD("SELECT * FROM VVendedor")
        Dim FNTbl As DataRow = TTbl.NewRow()
        FNTbl("NombreVendedor") = TexNombre.Text
        FNTbl("CodigoVendedor") = TexCodigo.Text
        FNTbl("CodigoPostal") = TexCodigoPostal.Text
        FNTbl("Domicilio") = TexDomicilio.Text
        FNTbl("Localidad") = TexLocalidad.Text
        FNTbl("Provincia") = CmbProvincia.Text
        FNTbl("Email") = TexEmail.Text
        FNTbl("Telefono") = TexTelefono.Text
        FNTbl("Comision") = TexComision.Text
        FNTbl("Observacion") = TexObservacion.Text
        FNTbl("Usuario") = UsuarioActual
        ' nueva fila a la tabla
        TTbl.Rows.Add(FNTbl)
        BDTbl.Update(TTbl)
        TTbl.AcceptChanges()
        MessageBox.Show(CmtCreado, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        ' Ingresar valor a combinada
        CmbVendedor.Items.Add(TexNombre.Text)
        ' Cambiar el nombre
        CambioInterno = True
        CmbVendedor.Text = TexNombre.Text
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
      If CmbVendedor.Text = "" Then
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
          SubAbrirTblBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & CmbVendedor.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Registrar las modificaciones
          FTbl("NombreVendedor") = TexNombre.Text
          FTbl("CodigoVendedor") = TexCodigo.Text
          FTbl("CodigoPostal") = TexCodigoPostal.Text
          FTbl("Domicilio") = TexDomicilio.Text
          FTbl("Localidad") = TexLocalidad.Text
          FTbl("Provincia") = CmbProvincia.Text
          FTbl("Email") = TexEmail.Text
          FTbl("Telefono") = TexTelefono.Text
          FTbl("Comision") = TexComision.Text
          FTbl("Observacion") = TexObservacion.Text
          FTbl("Usuario") = UsuarioActual
          ' datos a base
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Indicar que fue con éxito
          MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Saber si se modificó la clave primaria
          If TexNombre.Text <> CmbVendedor.Text Then
            ' Cambió el nombre
            ' Modificar la lista y seleccionar el nuevo
            CambioInterno = True
            CmbVendedor.Items.Add(TexNombre.Text)
            CmbVendedor.Items.Remove(CmbVendedor.Text)
            CmbVendedor.Text = TexNombre.Text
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

  Private Sub CmbVendedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbVendedor.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub NVendedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub TexNombre_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNombre.KeyPress
    SubNombresEnMayuscula(e)
  End Sub

End Class
