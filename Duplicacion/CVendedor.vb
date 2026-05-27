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
    Friend WithEvents EtiquetaVendedor As System.Windows.Forms.Label
    Friend WithEvents CombinadaVendedor As System.Windows.Forms.ComboBox
    Friend WithEvents EtiquetaUsuario As System.Windows.Forms.Label
    Friend WithEvents TextoUsuario As System.Windows.Forms.TextBox
    Public WithEvents BotonEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Friend WithEvents DisenoVendedor As System.Windows.Forms.GroupBox
    Friend WithEvents EtiquetaComosion As System.Windows.Forms.Label
    Friend WithEvents TextoComision As System.Windows.Forms.TextBox
    Friend WithEvents EtiqetaEmail As System.Windows.Forms.Label
    Friend WithEvents TextoEmail As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaLocalidad As System.Windows.Forms.Label
    Friend WithEvents EtiquetaCodigo As System.Windows.Forms.Label
    Friend WithEvents TextoCodigo As System.Windows.Forms.TextBox
    Public WithEvents CombinadaProvincia As System.Windows.Forms.ComboBox
    Friend WithEvents EtiquetaProvincia As System.Windows.Forms.Label
    Friend WithEvents TextoLocalidad As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaCodigoPostal As System.Windows.Forms.Label
    Friend WithEvents TextoCodigoPostal As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaDomicilio As System.Windows.Forms.Label
    Friend WithEvents TextoDomicilio As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaNombre As System.Windows.Forms.Label
    Friend WithEvents TextoNombre As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaObervacion As System.Windows.Forms.Label
    Friend WithEvents EtiquetaPorcentaje As System.Windows.Forms.Label
    Friend WithEvents EtiquetaTelefono As System.Windows.Forms.Label
    Friend WithEvents TextoTelefono As System.Windows.Forms.TextBox
    Public WithEvents BotonModificar As System.Windows.Forms.Button
    Friend WithEvents TextoObservacion As System.Windows.Forms.TextBox
    Public WithEvents BotonNuevo As System.Windows.Forms.Button
    Public WithEvents BotonCerrar As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EtiquetaVendedor = New System.Windows.Forms.Label
        Me.CombinadaVendedor = New System.Windows.Forms.ComboBox
        Me.EtiquetaUsuario = New System.Windows.Forms.Label
        Me.TextoUsuario = New System.Windows.Forms.TextBox
        Me.BotonEliminar = New System.Windows.Forms.Button
        Me.BotonNuevo = New System.Windows.Forms.Button
        Me.BotonModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.BotonCerrar = New System.Windows.Forms.Button
        Me.Imagen2 = New System.Windows.Forms.PictureBox
        Me.DisenoVendedor = New System.Windows.Forms.GroupBox
        Me.EtiquetaTelefono = New System.Windows.Forms.Label
        Me.TextoTelefono = New System.Windows.Forms.TextBox
        Me.EtiquetaPorcentaje = New System.Windows.Forms.Label
        Me.EtiquetaObervacion = New System.Windows.Forms.Label
        Me.TextoObservacion = New System.Windows.Forms.TextBox
        Me.EtiquetaComosion = New System.Windows.Forms.Label
        Me.TextoComision = New System.Windows.Forms.TextBox
        Me.EtiqetaEmail = New System.Windows.Forms.Label
        Me.TextoEmail = New System.Windows.Forms.TextBox
        Me.EtiquetaLocalidad = New System.Windows.Forms.Label
        Me.EtiquetaCodigo = New System.Windows.Forms.Label
        Me.TextoCodigo = New System.Windows.Forms.TextBox
        Me.CombinadaProvincia = New System.Windows.Forms.ComboBox
        Me.EtiquetaProvincia = New System.Windows.Forms.Label
        Me.TextoLocalidad = New System.Windows.Forms.TextBox
        Me.EtiquetaCodigoPostal = New System.Windows.Forms.Label
        Me.TextoCodigoPostal = New System.Windows.Forms.TextBox
        Me.EtiquetaDomicilio = New System.Windows.Forms.Label
        Me.TextoDomicilio = New System.Windows.Forms.TextBox
        Me.EtiquetaNombre = New System.Windows.Forms.Label
        Me.TextoNombre = New System.Windows.Forms.TextBox
        Me.DisenoVendedor.SuspendLayout()
        Me.SuspendLayout()
        '
        'EtiquetaVendedor
        '
        Me.EtiquetaVendedor.AutoSize = True
        Me.EtiquetaVendedor.Location = New System.Drawing.Point(24, 16)
        Me.EtiquetaVendedor.Name = "EtiquetaVendedor"
        Me.EtiquetaVendedor.Size = New System.Drawing.Size(110, 16)
        Me.EtiquetaVendedor.TabIndex = 137
        Me.EtiquetaVendedor.Text = "Selección vendedor :"
        '
        'CombinadaVendedor
        '
        Me.CombinadaVendedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CombinadaVendedor.Location = New System.Drawing.Point(176, 16)
        Me.CombinadaVendedor.Name = "CombinadaVendedor"
        Me.CombinadaVendedor.Size = New System.Drawing.Size(296, 21)
        Me.CombinadaVendedor.Sorted = True
        Me.CombinadaVendedor.TabIndex = 0
        '
        'EtiquetaUsuario
        '
        Me.EtiquetaUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaUsuario.AutoSize = True
        Me.EtiquetaUsuario.Location = New System.Drawing.Point(24, 368)
        Me.EtiquetaUsuario.Name = "EtiquetaUsuario"
        Me.EtiquetaUsuario.Size = New System.Drawing.Size(117, 16)
        Me.EtiquetaUsuario.TabIndex = 135
        Me.EtiquetaUsuario.Text = "Ultimo usuario modif. :"
        '
        'TextoUsuario
        '
        Me.TextoUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TextoUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TextoUsuario.Location = New System.Drawing.Point(176, 368)
        Me.TextoUsuario.Name = "TextoUsuario"
        Me.TextoUsuario.ReadOnly = True
        Me.TextoUsuario.Size = New System.Drawing.Size(280, 20)
        Me.TextoUsuario.TabIndex = 134
        Me.TextoUsuario.Text = ""
        '
        'BotonEliminar
        '
        Me.BotonEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonEliminar.BackColor = System.Drawing.SystemColors.Control
        Me.BotonEliminar.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonEliminar.Enabled = False
        Me.BotonEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonEliminar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonEliminar.Location = New System.Drawing.Point(488, 256)
        Me.BotonEliminar.Name = "BotonEliminar"
        Me.BotonEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonEliminar.Size = New System.Drawing.Size(104, 24)
        Me.BotonEliminar.TabIndex = 13
        Me.BotonEliminar.Text = "&Eliminar vendedor"
        '
        'BotonNuevo
        '
        Me.BotonNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonNuevo.BackColor = System.Drawing.SystemColors.Control
        Me.BotonNuevo.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonNuevo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonNuevo.Location = New System.Drawing.Point(488, 176)
        Me.BotonNuevo.Name = "BotonNuevo"
        Me.BotonNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonNuevo.Size = New System.Drawing.Size(104, 24)
        Me.BotonNuevo.TabIndex = 12
        Me.BotonNuevo.Text = "&Nuevo vendedor"
        '
        'BotonModificar
        '
        Me.BotonModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonModificar.BackColor = System.Drawing.SystemColors.Control
        Me.BotonModificar.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonModificar.Enabled = False
        Me.BotonModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonModificar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonModificar.Location = New System.Drawing.Point(488, 56)
        Me.BotonModificar.Name = "BotonModificar"
        Me.BotonModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonModificar.Size = New System.Drawing.Size(104, 32)
        Me.BotonModificar.TabIndex = 11
        Me.BotonModificar.Text = "&Modificar vendedor"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(528, 216)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 131
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(528, 136)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 132
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(528, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 133
        Me.Imagen1.TabStop = False
        '
        'BotonCerrar
        '
        Me.BotonCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonCerrar.BackColor = System.Drawing.SystemColors.Control
        Me.BotonCerrar.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BotonCerrar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonCerrar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonCerrar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonCerrar.Location = New System.Drawing.Point(488, 344)
        Me.BotonCerrar.Name = "BotonCerrar"
        Me.BotonCerrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonCerrar.Size = New System.Drawing.Size(104, 24)
        Me.BotonCerrar.TabIndex = 14
        Me.BotonCerrar.Text = "&Cerrar ventana"
        '
        'Imagen2
        '
        Me.Imagen2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen2.Location = New System.Drawing.Point(528, 304)
        Me.Imagen2.Name = "Imagen2"
        Me.Imagen2.Size = New System.Drawing.Size(32, 32)
        Me.Imagen2.TabIndex = 127
        Me.Imagen2.TabStop = False
        '
        'DisenoVendedor
        '
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaTelefono)
        Me.DisenoVendedor.Controls.Add(Me.TextoTelefono)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaPorcentaje)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaObervacion)
        Me.DisenoVendedor.Controls.Add(Me.TextoObservacion)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaComosion)
        Me.DisenoVendedor.Controls.Add(Me.TextoComision)
        Me.DisenoVendedor.Controls.Add(Me.EtiqetaEmail)
        Me.DisenoVendedor.Controls.Add(Me.TextoEmail)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaLocalidad)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaCodigo)
        Me.DisenoVendedor.Controls.Add(Me.TextoCodigo)
        Me.DisenoVendedor.Controls.Add(Me.CombinadaProvincia)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaProvincia)
        Me.DisenoVendedor.Controls.Add(Me.TextoLocalidad)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaCodigoPostal)
        Me.DisenoVendedor.Controls.Add(Me.TextoCodigoPostal)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaDomicilio)
        Me.DisenoVendedor.Controls.Add(Me.TextoDomicilio)
        Me.DisenoVendedor.Controls.Add(Me.EtiquetaNombre)
        Me.DisenoVendedor.Controls.Add(Me.TextoNombre)
        Me.DisenoVendedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisenoVendedor.Location = New System.Drawing.Point(16, 48)
        Me.DisenoVendedor.Name = "DisenoVendedor"
        Me.DisenoVendedor.Size = New System.Drawing.Size(456, 312)
        Me.DisenoVendedor.TabIndex = 138
        Me.DisenoVendedor.TabStop = False
        Me.DisenoVendedor.Text = "Vendedor activo"
        '
        'EtiquetaTelefono
        '
        Me.EtiquetaTelefono.AutoSize = True
        Me.EtiquetaTelefono.Location = New System.Drawing.Point(16, 184)
        Me.EtiquetaTelefono.Name = "EtiquetaTelefono"
        Me.EtiquetaTelefono.Size = New System.Drawing.Size(54, 16)
        Me.EtiquetaTelefono.TabIndex = 182
        Me.EtiquetaTelefono.Text = "Teléfono :"
        '
        'TextoTelefono
        '
        Me.TextoTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoTelefono.Location = New System.Drawing.Point(160, 184)
        Me.TextoTelefono.MaxLength = 50
        Me.TextoTelefono.Name = "TextoTelefono"
        Me.TextoTelefono.Size = New System.Drawing.Size(280, 20)
        Me.TextoTelefono.TabIndex = 7
        Me.TextoTelefono.Text = ""
        '
        'EtiquetaPorcentaje
        '
        Me.EtiquetaPorcentaje.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaPorcentaje.AutoSize = True
        Me.EtiquetaPorcentaje.Location = New System.Drawing.Point(240, 248)
        Me.EtiquetaPorcentaje.Name = "EtiquetaPorcentaje"
        Me.EtiquetaPorcentaje.Size = New System.Drawing.Size(14, 16)
        Me.EtiquetaPorcentaje.TabIndex = 180
        Me.EtiquetaPorcentaje.Text = "%"
        '
        'EtiquetaObervacion
        '
        Me.EtiquetaObervacion.AutoSize = True
        Me.EtiquetaObervacion.Location = New System.Drawing.Point(16, 280)
        Me.EtiquetaObervacion.Name = "EtiquetaObervacion"
        Me.EtiquetaObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EtiquetaObervacion.TabIndex = 178
        Me.EtiquetaObervacion.Text = "Observaciones :"
        '
        'TextoObservacion
        '
        Me.TextoObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoObservacion.Location = New System.Drawing.Point(160, 280)
        Me.TextoObservacion.MaxLength = 150
        Me.TextoObservacion.Name = "TextoObservacion"
        Me.TextoObservacion.Size = New System.Drawing.Size(280, 20)
        Me.TextoObservacion.TabIndex = 10
        Me.TextoObservacion.Text = ""
        '
        'EtiquetaComosion
        '
        Me.EtiquetaComosion.AutoSize = True
        Me.EtiquetaComosion.Location = New System.Drawing.Point(16, 248)
        Me.EtiquetaComosion.Name = "EtiquetaComosion"
        Me.EtiquetaComosion.Size = New System.Drawing.Size(132, 16)
        Me.EtiquetaComosion.TabIndex = 177
        Me.EtiquetaComosion.Text = "Comisión porcentual (R) :"
        '
        'TextoComision
        '
        Me.TextoComision.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoComision.Location = New System.Drawing.Point(160, 248)
        Me.TextoComision.Name = "TextoComision"
        Me.TextoComision.Size = New System.Drawing.Size(72, 20)
        Me.TextoComision.TabIndex = 9
        Me.TextoComision.Text = ""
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
        'TextoEmail
        '
        Me.TextoEmail.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoEmail.Location = New System.Drawing.Point(160, 216)
        Me.TextoEmail.MaxLength = 50
        Me.TextoEmail.Name = "TextoEmail"
        Me.TextoEmail.Size = New System.Drawing.Size(280, 20)
        Me.TextoEmail.TabIndex = 8
        Me.TextoEmail.Text = ""
        '
        'EtiquetaLocalidad
        '
        Me.EtiquetaLocalidad.AutoSize = True
        Me.EtiquetaLocalidad.Location = New System.Drawing.Point(16, 120)
        Me.EtiquetaLocalidad.Name = "EtiquetaLocalidad"
        Me.EtiquetaLocalidad.Size = New System.Drawing.Size(59, 16)
        Me.EtiquetaLocalidad.TabIndex = 173
        Me.EtiquetaLocalidad.Text = "Localidad :"
        '
        'EtiquetaCodigo
        '
        Me.EtiquetaCodigo.AutoSize = True
        Me.EtiquetaCodigo.Location = New System.Drawing.Point(16, 56)
        Me.EtiquetaCodigo.Name = "EtiquetaCodigo"
        Me.EtiquetaCodigo.Size = New System.Drawing.Size(114, 16)
        Me.EtiquetaCodigo.TabIndex = 171
        Me.EtiquetaCodigo.Text = "Código alfanumérico :"
        '
        'TextoCodigo
        '
        Me.TextoCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoCodigo.Location = New System.Drawing.Point(160, 56)
        Me.TextoCodigo.MaxLength = 20
        Me.TextoCodigo.Name = "TextoCodigo"
        Me.TextoCodigo.Size = New System.Drawing.Size(88, 20)
        Me.TextoCodigo.TabIndex = 2
        Me.TextoCodigo.Text = ""
        '
        'CombinadaProvincia
        '
        Me.CombinadaProvincia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaProvincia.BackColor = System.Drawing.SystemColors.Window
        Me.CombinadaProvincia.Cursor = System.Windows.Forms.Cursors.Default
        Me.CombinadaProvincia.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CombinadaProvincia.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CombinadaProvincia.Location = New System.Drawing.Point(160, 152)
        Me.CombinadaProvincia.Name = "CombinadaProvincia"
        Me.CombinadaProvincia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CombinadaProvincia.Size = New System.Drawing.Size(280, 22)
        Me.CombinadaProvincia.Sorted = True
        Me.CombinadaProvincia.TabIndex = 6
        '
        'EtiquetaProvincia
        '
        Me.EtiquetaProvincia.AutoSize = True
        Me.EtiquetaProvincia.Location = New System.Drawing.Point(16, 152)
        Me.EtiquetaProvincia.Name = "EtiquetaProvincia"
        Me.EtiquetaProvincia.Size = New System.Drawing.Size(57, 16)
        Me.EtiquetaProvincia.TabIndex = 168
        Me.EtiquetaProvincia.Text = "Provincia :"
        '
        'TextoLocalidad
        '
        Me.TextoLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoLocalidad.Location = New System.Drawing.Point(160, 120)
        Me.TextoLocalidad.MaxLength = 50
        Me.TextoLocalidad.Name = "TextoLocalidad"
        Me.TextoLocalidad.Size = New System.Drawing.Size(280, 20)
        Me.TextoLocalidad.TabIndex = 5
        Me.TextoLocalidad.Text = ""
        '
        'EtiquetaCodigoPostal
        '
        Me.EtiquetaCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaCodigoPostal.AutoSize = True
        Me.EtiquetaCodigoPostal.Location = New System.Drawing.Point(264, 56)
        Me.EtiquetaCodigoPostal.Name = "EtiquetaCodigoPostal"
        Me.EtiquetaCodigoPostal.Size = New System.Drawing.Size(80, 16)
        Me.EtiquetaCodigoPostal.TabIndex = 166
        Me.EtiquetaCodigoPostal.Text = "Código postal :"
        '
        'TextoCodigoPostal
        '
        Me.TextoCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoCodigoPostal.Location = New System.Drawing.Point(352, 56)
        Me.TextoCodigoPostal.MaxLength = 10
        Me.TextoCodigoPostal.Name = "TextoCodigoPostal"
        Me.TextoCodigoPostal.Size = New System.Drawing.Size(88, 20)
        Me.TextoCodigoPostal.TabIndex = 3
        Me.TextoCodigoPostal.Text = ""
        '
        'EtiquetaDomicilio
        '
        Me.EtiquetaDomicilio.AutoSize = True
        Me.EtiquetaDomicilio.Location = New System.Drawing.Point(16, 88)
        Me.EtiquetaDomicilio.Name = "EtiquetaDomicilio"
        Me.EtiquetaDomicilio.Size = New System.Drawing.Size(57, 16)
        Me.EtiquetaDomicilio.TabIndex = 164
        Me.EtiquetaDomicilio.Text = "Domicilio :"
        '
        'TextoDomicilio
        '
        Me.TextoDomicilio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoDomicilio.Location = New System.Drawing.Point(160, 88)
        Me.TextoDomicilio.MaxLength = 50
        Me.TextoDomicilio.Name = "TextoDomicilio"
        Me.TextoDomicilio.Size = New System.Drawing.Size(280, 20)
        Me.TextoDomicilio.TabIndex = 4
        Me.TextoDomicilio.Text = ""
        '
        'EtiquetaNombre
        '
        Me.EtiquetaNombre.AutoSize = True
        Me.EtiquetaNombre.Location = New System.Drawing.Point(16, 24)
        Me.EtiquetaNombre.Name = "EtiquetaNombre"
        Me.EtiquetaNombre.Size = New System.Drawing.Size(69, 16)
        Me.EtiquetaNombre.TabIndex = 162
        Me.EtiquetaNombre.Text = "Nombre (R) :"
        '
        'TextoNombre
        '
        Me.TextoNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoNombre.Location = New System.Drawing.Point(160, 24)
        Me.TextoNombre.MaxLength = 50
        Me.TextoNombre.Name = "TextoNombre"
        Me.TextoNombre.Size = New System.Drawing.Size(280, 20)
        Me.TextoNombre.TabIndex = 1
        Me.TextoNombre.Text = ""
        '
        'NVendedor
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.CancelButton = Me.BotonCerrar
        Me.ClientSize = New System.Drawing.Size(608, 398)
        Me.Controls.Add(Me.DisenoVendedor)
        Me.Controls.Add(Me.EtiquetaVendedor)
        Me.Controls.Add(Me.EtiquetaUsuario)
        Me.Controls.Add(Me.TextoUsuario)
        Me.Controls.Add(Me.CombinadaVendedor)
        Me.Controls.Add(Me.BotonEliminar)
        Me.Controls.Add(Me.BotonNuevo)
        Me.Controls.Add(Me.BotonModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.BotonCerrar)
        Me.Controls.Add(Me.Imagen2)
        Me.MaximizeBox = False
        Me.Name = "NVendedor"
        Me.Text = "Nuevo/Modificar/Eliminar vendedor"
        Me.DisenoVendedor.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionVendedor As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NVendedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Carga combinada de provincias
        SubCargaCombinada("Provincia", CombinadaProvincia)
        ' Iconos
        SubIconNuevoModificarEliminar(Imagen2, Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionVendedor = ""

    End Sub

    Private Sub TextoComision_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextoComision.KeyPress
        Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TextoComision, KeyAscii)
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub

    Private Sub NVendedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        ' Declaración variables
        Dim Ciclo As Int32
        ' Abrir tabla
        On Error Resume Next
        SubAbrirTablaBD("SELECT * FROM VVendedor ORDER BY NombreVendedor")
        ' Saber si hubo error
        If Not FnErrorADONET(Me) Then
            ' Limpiar controles
            SubLimpiarTexto()
            ' Cargar combinada vendedor
            CombinadaVendedor.Items.Clear()
            For Ciclo = 0 To TTabla.Rows.Count - 1
                Dim FTabla As DataRow = TTabla.Rows(Ciclo)
                CombinadaVendedor.Items.Add(FTabla("NombreVendedor").ToString)
            Next
        End If
        On Error GoTo 0
        If SeleccionVendedor <> "" Then
            CambioInterno = True
            On Error Resume Next
            CombinadaVendedor.Text = SeleccionVendedor
            On Error GoTo 0
            CambioInterno = False
        End If
        ' Inicialización
        DatosNoGuardados = False
    End Sub

    Private Sub CombinadaVendedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaVendedor.SelectedIndexChanged
        Dim Continuar As Boolean
        ' En caso de no ser nulo, pasar valores a pantalla
        If CombinadaVendedor.Text <> "" And Not CambioInterno Then
            ' Verifcar que no haya datos sin registrar
            If DatosNoGuardados Then
                If MessageBox.Show(LeyendaNoGuardado, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    Continuar = False
                Else
                    Continuar = True
                End If
            Else
                Continuar = True
            End If
            If Continuar Then
                ' Al no querer salvar los cambios, traemos la nueva informacion
                Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
                On Error Resume Next
                ' Abrir tabla
                SubAbrirTablaBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & CombinadaVendedor.Text & "'")
                ' Saber si hubo error
                If Not FnErrorADONET(Me) Then
                    ' Si no hubo error se sigue
                    Dim FTabla As DataRow = TTabla.Rows(0)
                    If CBool(Err.Number) Then
                        MessageBox.Show(LeyendaRegistroNoExiste & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Pasar datos a pantalla
                        TextoNombre.Text = FTabla("NombreVendedor").ToString
                        TextoCodigo.Text = FTabla("CodigoVendedor").ToString
                        TextoCodigoPostal.Text = FTabla("CodigoPostal").ToString
                        TextoDomicilio.Text = FTabla("Domicilio").ToString
                        TextoLocalidad.Text = FTabla("Localidad").ToString
                        CombinadaProvincia.Text = FTabla("Provincia").ToString
                        TextoEmail.Text = FTabla("E-mail").ToString
                        TextoTelefono.Text = FTabla("Telefono").ToString
                        TextoComision.Text = FTabla("Comision").ToString
                        TextoObservacion.Text = FTabla("Observacion").ToString
                        TextoUsuario.Text = FTabla("Usuario").ToString
                        ' Deshabilitar la funcion no guardados
                        DatosNoGuardados = False
                        ' Llevar foco a caja de texto
                        TextoNombre.Focus()
                    End If
                End If
                On Error GoTo 0
                Me.Cursor = System.Windows.Forms.Cursors.Default
            End If
        End If
        ' Activar botón modificar en caso de haber algo seleccionado
        If CombinadaVendedor.Text = "" Then
            BotonModificar.Enabled = False
            BotonEliminar.Enabled = False
        Else
            BotonModificar.Enabled = True
            BotonEliminar.Enabled = True
        End If
        ' Indicar selección
        SeleccionVendedor = CombinadaVendedor.Text
    End Sub

    Private Sub SubLimpiarTexto()
        ' Limpiar los TextBox
        For Each c As Control In Me.DisenoVendedor.Controls
            ' Limpiar los textbox
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CombinadaProvincia.Text = ""
        TextoUsuario.Text = ""
    End Sub

    Private Sub NVendedor_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(LeyendaNoGuardado, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                ' Anular la salida
                e.Cancel = True
            End If
        End If
        ' Activamos menú en caso de salida
        If Not e.Cancel Then
            CType(Me.MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(1).MenuItems(1).Enabled = True
            CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        End If
    End Sub

    Private Sub TextoTelefono_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoTelefono.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CombinadaProvincia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaProvincia.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoCodigo.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoDomicilio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoDomicilio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoEmail.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoComision_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoComision.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoCodigoPostal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoCodigoPostal.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoLocalidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoLocalidad.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BotonEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonEliminar.Click
        ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
        If CombinadaVendedor.Text = "" Then
            ' La combinada está vacía, no es posible eliminar
            MessageBox.Show(LeyendaImposibleEliminar, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' Preguntar para confirmar la eliminación
            If MessageBox.Show(LeyendaEliminar & "el vendedor " & StrConv(CombinadaVendedor.Text, VbStrConv.UpperCase) & LeyendaPermanente, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                'If MsgBox(LeyendaEliminar & "el hijo   " & StrConv(GrillaHijo.get_TextMatrix(GrillaHijo.RowSel, 1), VbStrConv.UpperCase) & "   del empleado   " & StrConv(SeleccionEmpleado, VbStrConv.UpperCase) & LeyendaPermanente, MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question + MsgBoxStyle.ApplicationModal) = MsgBoxResult.Yes Then
                On Error Resume Next
                SubAbrirTablaBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & CombinadaVendedor.Text & "'")
                ' Saber si hubo error
                If Not FnErrorADONET(Me) Then
                    ' Saber existencia de registro
                    Dim FTabla As DataRow = TTabla.Rows(0)
                    If CBool(Err.Number) Then
                        MessageBox.Show(LeyendaRegistroNoExisteEliminar & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Eliminar registro
                        FTabla.Delete()
                        BDTabla.Update(TTabla)
                        TTabla.AcceptChanges()
                        If CBool(Err.Number) Then
                            ' Hubo error
                            MessageBox.Show(LeyendaNoEliminado & Err.Description, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            ' Borrar registro en pantalla
                            SubLimpiarTexto()
                            ' Borrar el banco en la combinada
                            CombinadaVendedor.Items.Remove(CombinadaVendedor.Text)
                            ' Indicar que fue con éxito
                            MessageBox.Show(LeyendaEliminado, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            ' Deshabilitar la funcion no guardados
                            DatosNoGuardados = False
                        End If
                    End If
                End If
                On Error GoTo 0
            End If
        End If

    End Sub

    Private Sub BotonNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonNuevo.Click
        Dim Continuar As Boolean
        ' Si la combinada de seleccion de vendedor no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
        ' Saber también si está configurado preguntar
        If CombinadaVendedor.Text <> "" And PreguntarCrearModificar Then
            ' La combinada no está vacía y configurado para preguntar
            ' Preguntar por las dudas
            If MessageBox.Show(LeyendaPreguntaCrear, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                Continuar = True
            Else
                Continuar = False
            End If
        Else
            Continuar = True
        End If
        ' Si el usuario decidió continuar, se sigue con el proceso
        If Continuar Then
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            On Error Resume Next
            ' Abrir tabla
            SubAbrirTablaBD("SELECT * FROM VVendedor")
            ' Saber si hubo error
            If Not FnErrorADONET(Me) Then
                ' Si no hubo error se sigue
                Dim FNTabla As DataRow = TTabla.NewRow()
                If CBool(Err.Number) Then
                    MessageBox.Show(LeyendaNoCrearRegistro & Err.Description, _
                                    LeyendaTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    FNTabla("NombreVendedor") = TextoNombre.Text
                    FNTabla("CodigoVendedor") = TextoCodigo.Text
                    FNTabla("CodigoPostal") = TextoCodigoPostal.Text
                    FNTabla("Domicilio") = TextoDomicilio.Text
                    FNTabla("Localidad") = TextoLocalidad.Text
                    FNTabla("Provincia") = CombinadaProvincia.Text
                    FNTabla("E-mail") = TextoEmail.Text
                    FNTabla("Telefono") = TextoTelefono.Text
                    FNTabla("Comision") = TextoComision.Text
                    FNTabla("Observacion") = TextoObservacion.Text
                    FNTabla("Usuario") = UsuarioActual
                    If Not CBool(Err.Number) Then
                        ' Añadir la nueva fila a la tabla
                        TTabla.Rows.Add(FNTabla)
                        ' Guardar físicamente los datos en la base
                        BDTabla.Update(TTabla)
                        TTabla.AcceptChanges()
                        If CBool(Err.Number) Then
                            MessageBox.Show(LeyendaNoCreado & Err.Description, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            MessageBox.Show(LeyendaCreado, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            ' Ingresar valor a combinada
                            CombinadaVendedor.Items.Add(TextoNombre.Text)
                            ' Cambiar el nombre
                            CambioInterno = True
                            CombinadaVendedor.Text = TextoNombre.Text
                            CambioInterno = False
                            ' Deshabilitar la funcion no guardados
                            DatosNoGuardados = False
                        End If
                    Else
                        MessageBox.Show(LeyendaErrorDato & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
            On Error GoTo 0
            Me.Cursor = System.Windows.Forms.Cursors.Default
        End If
    End Sub

    Private Sub BotonModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonModificar.Click
        Dim Continuar As Boolean
        ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
        If CombinadaVendedor.Text = "" Then
            ' La combinada está vacía, no es posible modificar
            MessageBox.Show(LeyendaImposibleModificar, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' En caso de estar configurado, confirmar modificación
            If PreguntarCrearModificar Then
                ' Preguntar por las dudas
                If MessageBox.Show(LeyendaPreguntaModificar, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    Continuar = True
                Else
                    Continuar = False
                End If
            Else
                Continuar = True
            End If
            ' Si el usuario decidió continuar, se sigue con el proceso
            If Continuar Then
                Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
                On Error Resume Next
                ' Abrir tabla
                SubAbrirTablaBD("SELECT * FROM VVendedor WHERE NombreVendedor = '" & CombinadaVendedor.Text & "'")
                ' Saber si hubo error
                If Not FnErrorADONET(Me) Then
                    ' Si no hubo error se sigue
                    Dim FTabla As DataRow = TTabla.Rows(0)
                    If CBool(Err.Number) Then
                        MessageBox.Show(LeyendaRegistroNoExisteModificar & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Registrar las modificaciones
                        FTabla("NombreVendedor") = TextoNombre.Text
                        FTabla("CodigoVendedor") = TextoCodigo.Text
                        FTabla("CodigoPostal") = TextoCodigoPostal.Text
                        FTabla("Domicilio") = TextoDomicilio.Text
                        FTabla("Localidad") = TextoLocalidad.Text
                        FTabla("Provincia") = CombinadaProvincia.Text
                        FTabla("E-mail") = TextoEmail.Text
                        FTabla("Telefono") = TextoTelefono.Text
                        FTabla("Comision") = TextoComision.Text
                        FTabla("Observacion") = TextoObservacion.Text
                        FTabla("Usuario") = UsuarioActual
                        If CBool(Err.Number) Then
                            MessageBox.Show(LeyendaErrorDato & Err.Description, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            ' Pasar datos a base
                            BDTabla.Update(TTabla)
                            TTabla.AcceptChanges()
                            If CBool(Err.Number) Then
                                ' Hubo error
                                MessageBox.Show(LeyendaNoModificado & Err.Description, _
                                                LeyendaTituloMensaje, _
                                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Else
                                ' Indicar que fue con éxito
                                MessageBox.Show(LeyendaModificado, _
                                                LeyendaTituloMensaje, _
                                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                ' Saber si se modificó la clave primaria
                                If TextoNombre.Text <> CombinadaVendedor.Text Then
                                    ' Cambió el nombre
                                    ' Modificar la lista y seleccionar el nuevo
                                    CambioInterno = True
                                    CombinadaVendedor.Items.Add(TextoNombre.Text)
                                    CombinadaVendedor.Items.Remove(CombinadaVendedor.Text)
                                    CombinadaVendedor.Text = TextoNombre.Text
                                    CambioInterno = False
                                End If
                                ' Deshabilitar la funcion no guardados
                                DatosNoGuardados = False
                            End If
                        End If
                    End If
                End If
                On Error GoTo 0
                Me.Cursor = System.Windows.Forms.Cursors.Default
            End If
        End If
    End Sub

    Private Sub BotonCerrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonCerrar.Click
        Me.Close()
    End Sub

    Private Sub BotonCerrar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonCerrar.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaCerrarVentana
    End Sub

    Private Sub BotonModificar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonModificar.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaModificarRegistro
    End Sub

    Private Sub BotonNuevo_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonNuevo.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaNuevoRegistro
    End Sub

    Private Sub BotonEliminar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonEliminar.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaEliminarRegistro
    End Sub

    Private Sub CombinadaVendedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CombinadaVendedor.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaSeleccionRegistro
    End Sub

    Private Sub NVendedor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        ' Borrar los posibles mensajes en barra de estado
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TextoNombre_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextoNombre.KeyPress
        SubNombresEnMayuscula(e)
    End Sub
End Class
