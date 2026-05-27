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
    Friend WithEvents EtiquetaUsuario As System.Windows.Forms.Label
    Friend WithEvents TextoUsuario As System.Windows.Forms.TextBox
    Public WithEvents BotonEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Friend WithEvents DisenoTransporte As System.Windows.Forms.GroupBox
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
    Friend WithEvents TextoNombre As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaTransportista As System.Windows.Forms.Label
    Friend WithEvents CombinadaTransportista As System.Windows.Forms.ComboBox
    Friend WithEvents EtiquetaObervacion As System.Windows.Forms.Label
    Friend WithEvents EtiquetaTelefono As System.Windows.Forms.Label
    Friend WithEvents TextoTelefono As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaContacto As System.Windows.Forms.Label
    Friend WithEvents TextoContacto As System.Windows.Forms.TextBox
    Public WithEvents EtiquetaVariable1 As System.Windows.Forms.Label
    Public WithEvents TextoDocumento1 As System.Windows.Forms.TextBox
    Public WithEvents EtiquetaDocumento1 As System.Windows.Forms.Label
    Friend WithEvents EtiquetaNombre As System.Windows.Forms.Label
    Friend WithEvents BotonValidar As System.Windows.Forms.Button
    Public WithEvents BotonModificar As System.Windows.Forms.Button
    Friend WithEvents TextoObservacion As System.Windows.Forms.TextBox
    Public WithEvents BotonNuevo As System.Windows.Forms.Button
    Public WithEvents BotonCerrar As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(NTransporte))
        Me.EtiquetaTransportista = New System.Windows.Forms.Label
        Me.CombinadaTransportista = New System.Windows.Forms.ComboBox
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
        Me.DisenoTransporte = New System.Windows.Forms.GroupBox
        Me.BotonValidar = New System.Windows.Forms.Button
        Me.EtiquetaVariable1 = New System.Windows.Forms.Label
        Me.TextoDocumento1 = New System.Windows.Forms.TextBox
        Me.EtiquetaDocumento1 = New System.Windows.Forms.Label
        Me.EtiquetaContacto = New System.Windows.Forms.Label
        Me.TextoContacto = New System.Windows.Forms.TextBox
        Me.EtiquetaTelefono = New System.Windows.Forms.Label
        Me.TextoTelefono = New System.Windows.Forms.TextBox
        Me.EtiquetaObervacion = New System.Windows.Forms.Label
        Me.TextoObservacion = New System.Windows.Forms.TextBox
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
        Me.DisenoTransporte.SuspendLayout()
        Me.SuspendLayout()
        '
        'EtiquetaTransportista
        '
        Me.EtiquetaTransportista.AutoSize = True
        Me.EtiquetaTransportista.Location = New System.Drawing.Point(16, 16)
        Me.EtiquetaTransportista.Name = "EtiquetaTransportista"
        Me.EtiquetaTransportista.Size = New System.Drawing.Size(125, 16)
        Me.EtiquetaTransportista.TabIndex = 170
        Me.EtiquetaTransportista.Text = "Selección transportista :"
        '
        'CombinadaTransportista
        '
        Me.CombinadaTransportista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaTransportista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CombinadaTransportista.Location = New System.Drawing.Point(168, 16)
        Me.CombinadaTransportista.Name = "CombinadaTransportista"
        Me.CombinadaTransportista.Size = New System.Drawing.Size(296, 21)
        Me.CombinadaTransportista.Sorted = True
        Me.CombinadaTransportista.TabIndex = 0
        '
        'EtiquetaUsuario
        '
        Me.EtiquetaUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaUsuario.AutoSize = True
        Me.EtiquetaUsuario.Location = New System.Drawing.Point(16, 400)
        Me.EtiquetaUsuario.Name = "EtiquetaUsuario"
        Me.EtiquetaUsuario.Size = New System.Drawing.Size(117, 16)
        Me.EtiquetaUsuario.TabIndex = 168
        Me.EtiquetaUsuario.Text = "Ultimo usuario modif. :"
        '
        'TextoUsuario
        '
        Me.TextoUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TextoUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TextoUsuario.Location = New System.Drawing.Point(176, 400)
        Me.TextoUsuario.Name = "TextoUsuario"
        Me.TextoUsuario.ReadOnly = True
        Me.TextoUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TextoUsuario.TabIndex = 167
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
        Me.BotonEliminar.Location = New System.Drawing.Point(480, 256)
        Me.BotonEliminar.Name = "BotonEliminar"
        Me.BotonEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonEliminar.Size = New System.Drawing.Size(128, 24)
        Me.BotonEliminar.TabIndex = 14
        Me.BotonEliminar.Text = "&Eliminar transportista"
        '
        'BotonNuevo
        '
        Me.BotonNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonNuevo.BackColor = System.Drawing.SystemColors.Control
        Me.BotonNuevo.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonNuevo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonNuevo.Location = New System.Drawing.Point(480, 176)
        Me.BotonNuevo.Name = "BotonNuevo"
        Me.BotonNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonNuevo.Size = New System.Drawing.Size(128, 24)
        Me.BotonNuevo.TabIndex = 13
        Me.BotonNuevo.Text = "&Nuevo transportista"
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
        Me.BotonModificar.Location = New System.Drawing.Point(480, 56)
        Me.BotonModificar.Name = "BotonModificar"
        Me.BotonModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonModificar.Size = New System.Drawing.Size(128, 32)
        Me.BotonModificar.TabIndex = 12
        Me.BotonModificar.Text = "&Modificar transportista"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(528, 216)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 164
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(528, 136)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 165
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(528, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 166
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
        Me.BotonCerrar.Location = New System.Drawing.Point(480, 344)
        Me.BotonCerrar.Name = "BotonCerrar"
        Me.BotonCerrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonCerrar.Size = New System.Drawing.Size(128, 24)
        Me.BotonCerrar.TabIndex = 15
        Me.BotonCerrar.Text = "&Cerrar ventana"
        '
        'Imagen2
        '
        Me.Imagen2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen2.Location = New System.Drawing.Point(528, 304)
        Me.Imagen2.Name = "Imagen2"
        Me.Imagen2.Size = New System.Drawing.Size(32, 32)
        Me.Imagen2.TabIndex = 160
        Me.Imagen2.TabStop = False
        '
        'DisenoTransporte
        '
        Me.DisenoTransporte.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisenoTransporte.Controls.Add(Me.BotonValidar)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaVariable1)
        Me.DisenoTransporte.Controls.Add(Me.TextoDocumento1)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaDocumento1)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaContacto)
        Me.DisenoTransporte.Controls.Add(Me.TextoContacto)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaTelefono)
        Me.DisenoTransporte.Controls.Add(Me.TextoTelefono)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaObervacion)
        Me.DisenoTransporte.Controls.Add(Me.TextoObservacion)
        Me.DisenoTransporte.Controls.Add(Me.EtiqetaEmail)
        Me.DisenoTransporte.Controls.Add(Me.TextoEmail)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaLocalidad)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaCodigo)
        Me.DisenoTransporte.Controls.Add(Me.TextoCodigo)
        Me.DisenoTransporte.Controls.Add(Me.CombinadaProvincia)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaProvincia)
        Me.DisenoTransporte.Controls.Add(Me.TextoLocalidad)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaCodigoPostal)
        Me.DisenoTransporte.Controls.Add(Me.TextoCodigoPostal)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaDomicilio)
        Me.DisenoTransporte.Controls.Add(Me.TextoDomicilio)
        Me.DisenoTransporte.Controls.Add(Me.EtiquetaNombre)
        Me.DisenoTransporte.Controls.Add(Me.TextoNombre)
        Me.DisenoTransporte.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisenoTransporte.Location = New System.Drawing.Point(8, 48)
        Me.DisenoTransporte.Name = "DisenoTransporte"
        Me.DisenoTransporte.Size = New System.Drawing.Size(456, 344)
        Me.DisenoTransporte.TabIndex = 171
        Me.DisenoTransporte.TabStop = False
        Me.DisenoTransporte.Text = "Transportista activo"
        '
        'BotonValidar
        '
        Me.BotonValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonValidar.Location = New System.Drawing.Point(352, 280)
        Me.BotonValidar.Name = "BotonValidar"
        Me.BotonValidar.Size = New System.Drawing.Size(88, 24)
        Me.BotonValidar.TabIndex = 209
        Me.BotonValidar.Text = "&Validar C.U.I.T."
        '
        'EtiquetaVariable1
        '
        Me.EtiquetaVariable1.AutoSize = True
        Me.EtiquetaVariable1.BackColor = System.Drawing.SystemColors.Control
        Me.EtiquetaVariable1.Cursor = System.Windows.Forms.Cursors.Default
        Me.EtiquetaVariable1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EtiquetaVariable1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EtiquetaVariable1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EtiquetaVariable1.Location = New System.Drawing.Point(112, 280)
        Me.EtiquetaVariable1.Name = "EtiquetaVariable1"
        Me.EtiquetaVariable1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EtiquetaVariable1.Size = New System.Drawing.Size(37, 16)
        Me.EtiquetaVariable1.TabIndex = 208
        Me.EtiquetaVariable1.Text = "(V) (R)"
        '
        'TextoDocumento1
        '
        Me.TextoDocumento1.AcceptsReturn = True
        Me.TextoDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoDocumento1.AutoSize = False
        Me.TextoDocumento1.BackColor = System.Drawing.SystemColors.Window
        Me.TextoDocumento1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TextoDocumento1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextoDocumento1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TextoDocumento1.Location = New System.Drawing.Point(160, 280)
        Me.TextoDocumento1.MaxLength = 35
        Me.TextoDocumento1.Name = "TextoDocumento1"
        Me.TextoDocumento1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TextoDocumento1.Size = New System.Drawing.Size(176, 19)
        Me.TextoDocumento1.TabIndex = 10
        Me.TextoDocumento1.Text = ""
        '
        'EtiquetaDocumento1
        '
        Me.EtiquetaDocumento1.AutoSize = True
        Me.EtiquetaDocumento1.BackColor = System.Drawing.SystemColors.Control
        Me.EtiquetaDocumento1.Cursor = System.Windows.Forms.Cursors.Default
        Me.EtiquetaDocumento1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EtiquetaDocumento1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EtiquetaDocumento1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.EtiquetaDocumento1.Location = New System.Drawing.Point(16, 280)
        Me.EtiquetaDocumento1.Name = "EtiquetaDocumento1"
        Me.EtiquetaDocumento1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.EtiquetaDocumento1.Size = New System.Drawing.Size(0, 16)
        Me.EtiquetaDocumento1.TabIndex = 207
        '
        'EtiquetaContacto
        '
        Me.EtiquetaContacto.AutoSize = True
        Me.EtiquetaContacto.Location = New System.Drawing.Point(16, 120)
        Me.EtiquetaContacto.Name = "EtiquetaContacto"
        Me.EtiquetaContacto.Size = New System.Drawing.Size(56, 16)
        Me.EtiquetaContacto.TabIndex = 205
        Me.EtiquetaContacto.Text = "Contacto :"
        '
        'TextoContacto
        '
        Me.TextoContacto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoContacto.Location = New System.Drawing.Point(160, 120)
        Me.TextoContacto.MaxLength = 50
        Me.TextoContacto.Name = "TextoContacto"
        Me.TextoContacto.Size = New System.Drawing.Size(280, 20)
        Me.TextoContacto.TabIndex = 5
        Me.TextoContacto.Text = ""
        '
        'EtiquetaTelefono
        '
        Me.EtiquetaTelefono.AutoSize = True
        Me.EtiquetaTelefono.Location = New System.Drawing.Point(16, 248)
        Me.EtiquetaTelefono.Name = "EtiquetaTelefono"
        Me.EtiquetaTelefono.Size = New System.Drawing.Size(54, 16)
        Me.EtiquetaTelefono.TabIndex = 203
        Me.EtiquetaTelefono.Text = "Teléfono :"
        '
        'TextoTelefono
        '
        Me.TextoTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoTelefono.Location = New System.Drawing.Point(160, 248)
        Me.TextoTelefono.MaxLength = 50
        Me.TextoTelefono.Name = "TextoTelefono"
        Me.TextoTelefono.Size = New System.Drawing.Size(280, 20)
        Me.TextoTelefono.TabIndex = 9
        Me.TextoTelefono.Text = ""
        '
        'EtiquetaObervacion
        '
        Me.EtiquetaObervacion.AutoSize = True
        Me.EtiquetaObervacion.Location = New System.Drawing.Point(16, 312)
        Me.EtiquetaObervacion.Name = "EtiquetaObervacion"
        Me.EtiquetaObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EtiquetaObervacion.TabIndex = 200
        Me.EtiquetaObervacion.Text = "Observaciones :"
        '
        'TextoObservacion
        '
        Me.TextoObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoObservacion.Location = New System.Drawing.Point(112, 312)
        Me.TextoObservacion.MaxLength = 150
        Me.TextoObservacion.Name = "TextoObservacion"
        Me.TextoObservacion.Size = New System.Drawing.Size(328, 20)
        Me.TextoObservacion.TabIndex = 11
        Me.TextoObservacion.Text = ""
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
        Me.EtiquetaLocalidad.Location = New System.Drawing.Point(16, 152)
        Me.EtiquetaLocalidad.Name = "EtiquetaLocalidad"
        Me.EtiquetaLocalidad.Size = New System.Drawing.Size(59, 16)
        Me.EtiquetaLocalidad.TabIndex = 196
        Me.EtiquetaLocalidad.Text = "Localidad :"
        '
        'EtiquetaCodigo
        '
        Me.EtiquetaCodigo.AutoSize = True
        Me.EtiquetaCodigo.Location = New System.Drawing.Point(16, 56)
        Me.EtiquetaCodigo.Name = "EtiquetaCodigo"
        Me.EtiquetaCodigo.Size = New System.Drawing.Size(114, 16)
        Me.EtiquetaCodigo.TabIndex = 195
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
        Me.CombinadaProvincia.ItemHeight = 14
        Me.CombinadaProvincia.Location = New System.Drawing.Point(160, 184)
        Me.CombinadaProvincia.Name = "CombinadaProvincia"
        Me.CombinadaProvincia.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CombinadaProvincia.Size = New System.Drawing.Size(280, 22)
        Me.CombinadaProvincia.Sorted = True
        Me.CombinadaProvincia.TabIndex = 7
        '
        'EtiquetaProvincia
        '
        Me.EtiquetaProvincia.AutoSize = True
        Me.EtiquetaProvincia.Location = New System.Drawing.Point(16, 184)
        Me.EtiquetaProvincia.Name = "EtiquetaProvincia"
        Me.EtiquetaProvincia.Size = New System.Drawing.Size(57, 16)
        Me.EtiquetaProvincia.TabIndex = 192
        Me.EtiquetaProvincia.Text = "Provincia :"
        '
        'TextoLocalidad
        '
        Me.TextoLocalidad.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoLocalidad.Location = New System.Drawing.Point(160, 152)
        Me.TextoLocalidad.MaxLength = 50
        Me.TextoLocalidad.Name = "TextoLocalidad"
        Me.TextoLocalidad.Size = New System.Drawing.Size(280, 20)
        Me.TextoLocalidad.TabIndex = 6
        Me.TextoLocalidad.Text = ""
        '
        'EtiquetaCodigoPostal
        '
        Me.EtiquetaCodigoPostal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaCodigoPostal.AutoSize = True
        Me.EtiquetaCodigoPostal.Location = New System.Drawing.Point(264, 56)
        Me.EtiquetaCodigoPostal.Name = "EtiquetaCodigoPostal"
        Me.EtiquetaCodigoPostal.Size = New System.Drawing.Size(80, 16)
        Me.EtiquetaCodigoPostal.TabIndex = 190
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
        Me.EtiquetaDomicilio.TabIndex = 188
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
        Me.EtiquetaNombre.TabIndex = 186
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
        'NTransporte
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.CancelButton = Me.BotonCerrar
        Me.ClientSize = New System.Drawing.Size(624, 430)
        Me.Controls.Add(Me.DisenoTransporte)
        Me.Controls.Add(Me.EtiquetaTransportista)
        Me.Controls.Add(Me.CombinadaTransportista)
        Me.Controls.Add(Me.EtiquetaUsuario)
        Me.Controls.Add(Me.TextoUsuario)
        Me.Controls.Add(Me.BotonEliminar)
        Me.Controls.Add(Me.BotonNuevo)
        Me.Controls.Add(Me.BotonModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.BotonCerrar)
        Me.Controls.Add(Me.Imagen2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "NTransporte"
        Me.Text = "Nuevo/Modificar/Eliminar transportista"
        Me.DisenoTransporte.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionTransporte As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NTransporte_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Carga combinada de provincias
        SubCargaCombinada("Provincia", CombinadaProvincia)
        ' Iconos
        SubIconVentana(Me, "colectiv")
        SubIconNuevoModificarEliminar(Imagen2, Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionTransporte = ""

    End Sub

    Private Sub NTransporte_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        ' Declaración variables
        Dim Ciclo As Int32
        ' Abrir tabla
        On Error Resume Next
        SubAbrirTablaBD("SELECT * FROM VTransporte")
        SubAbrirTablaBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
        ' Saber si hubo error
        If Not FnErrorADONET(Me) Then
            ' Limpiar controles
            SubLimpiarTexto()
            ' Cargar combinada transportista
            CombinadaTransportista.Items.Clear()
            For Ciclo = 0 To TTabla.Rows.Count - 1
                Dim FTabla As DataRow = TTabla.Rows(Ciclo)
                CombinadaTransportista.Items.Add(FTabla("NombreTransporte").ToString)
            Next
            ' Cargar documento
            Dim FTablaGral As DataRow = TTablaGral.Rows(0)
            EtiquetaDocumento1.Text = FTablaGral("NombreDocumento").ToString
        End If
        On Error GoTo 0
        If SeleccionTransporte <> "" Then
            CambioInterno = True
            On Error Resume Next
            CombinadaTransportista.Text = SeleccionTransporte
            On Error GoTo 0
            CambioInterno = False
        End If
        ' Inicialización
        DatosNoGuardados = False
    End Sub

    Private Sub CombinadaTransportista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaTransportista.SelectedIndexChanged
        Dim Continuar As Boolean
        ' En caso de no ser nulo, pasar valores a pantalla
        If CombinadaTransportista.Text <> "" And Not CambioInterno Then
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
                SubAbrirTablaBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & CombinadaTransportista.Text & "'")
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
                        TextoNombre.Text = FTabla("NombreTransporte").ToString
                        TextoCodigo.Text = FTabla("CodigoTransporte").ToString
                        TextoCodigoPostal.Text = FTabla("CodigoPostal").ToString
                        TextoDomicilio.Text = FTabla("Domicilio").ToString
                        TextoContacto.Text = FTabla("Contacto").ToString
                        TextoLocalidad.Text = FTabla("Localidad").ToString
                        CombinadaProvincia.Text = FTabla("Provincia").ToString
                        TextoEmail.Text = FTabla("E-mail").ToString
                        TextoTelefono.Text = FTabla("Telefono").ToString
                        TextoDocumento1.Text = FTabla("ValorDocumento1").ToString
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
        If CombinadaTransportista.Text = "" Then
            BotonModificar.Enabled = False
            BotonEliminar.Enabled = False
        Else
            BotonModificar.Enabled = True
            BotonEliminar.Enabled = True
        End If
        ' Indicar selección
        SeleccionTransporte = CombinadaTransportista.Text
    End Sub

    Private Sub SubLimpiarTexto()
        ' Limpiar los TextBox
        For Each c As Control In Me.DisenoTransporte.Controls
            ' Limpiar los textbox
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CombinadaProvincia.Text = ""
        TextoUsuario.Text = ""
    End Sub

    Private Sub NTransporte_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(LeyendaNoGuardado, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                ' Anular la salida
                e.Cancel = True
            End If
        End If
        ' Activamos menú en caso de salida
        If Not e.Cancel Then
            CType(Me.MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(2).MenuItems(1).Enabled = True
            CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        End If
    End Sub

    Private Sub TextoContacto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoContacto.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CombinadaProvincia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaProvincia.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoCodigo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoCodigo.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoEmail_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoEmail.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoDomicilio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoDomicilio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoCodigoPostal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoCodigoPostal.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoTelefono_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoTelefono.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoDocumento1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoDocumento1.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoLocalidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoLocalidad.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BotonEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonEliminar.Click
        ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
        If CombinadaTransportista.Text = "" Then
            ' La combinada está vacía, no es posible eliminar
            MessageBox.Show(LeyendaImposibleEliminar, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' Preguntar para confirmar la eliminación
            If MessageBox.Show(LeyendaEliminar & "el transporte " & StrConv(CombinadaTransportista.Text, VbStrConv.UpperCase) & LeyendaPermanente, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                'If MsgBox(LeyendaEliminar & "el hijo   " & StrConv(GrillaHijo.get_TextMatrix(GrillaHijo.RowSel, 1), VbStrConv.UpperCase) & "   del empleado   " & StrConv(SeleccionEmpleado, VbStrConv.UpperCase) & LeyendaPermanente, MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question + MsgBoxStyle.ApplicationModal) = MsgBoxResult.Yes Then
                On Error Resume Next
                SubAbrirTablaBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & CombinadaTransportista.Text & "'")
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
                            CombinadaTransportista.Items.Remove(CombinadaTransportista.Text)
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
        ' Si la combinada de seleccion de transporte no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
        ' Saber también si está configurado preguntar
        If CombinadaTransportista.Text <> "" And PreguntarCrearModificar Then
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
            SubAbrirTablaBD("SELECT * FROM VTransporte")
            ' Saber si hubo error
            If Not FnErrorADONET(Me) Then
                ' Si no hubo error se sigue
                Dim FNTabla As DataRow = TTabla.NewRow()
                If CBool(Err.Number) Then
                    MessageBox.Show(LeyendaNoCrearRegistro & Err.Description, _
                                    LeyendaTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    FNTabla("NombreTransporte") = TextoNombre.Text
                    FNTabla("CodigoTransporte") = TextoCodigo.Text
                    FNTabla("CodigoPostal") = TextoCodigoPostal.Text
                    FNTabla("Domicilio") = TextoDomicilio.Text
                    FNTabla("Contacto") = TextoContacto.Text
                    FNTabla("Localidad") = TextoLocalidad.Text
                    FNTabla("Provincia") = CombinadaProvincia.Text
                    FNTabla("E-mail") = TextoEmail.Text
                    FNTabla("Telefono") = TextoTelefono.Text
                    FNTabla("ValorDocumento1") = TextoDocumento1.Text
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
                            CombinadaTransportista.Items.Add(TextoNombre.Text)
                            ' Cambiar el nombre
                            CambioInterno = True
                            CombinadaTransportista.Text = TextoNombre.Text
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
        If CombinadaTransportista.Text = "" Then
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
                SubAbrirTablaBD("SELECT * FROM VTransporte WHERE NombreTransporte = '" & CombinadaTransportista.Text & "'")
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
                        FTabla("NombreTransporte") = TextoNombre.Text
                        FTabla("CodigoTransporte") = TextoCodigo.Text
                        FTabla("CodigoPostal") = TextoCodigoPostal.Text
                        FTabla("Domicilio") = TextoDomicilio.Text
                        FTabla("Contacto") = TextoContacto.Text
                        FTabla("Localidad") = TextoLocalidad.Text
                        FTabla("Provincia") = CombinadaProvincia.Text
                        FTabla("E-mail") = TextoEmail.Text
                        FTabla("Telefono") = TextoTelefono.Text
                        FTabla("ValorDocumento1") = TextoDocumento1.Text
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
                                If TextoNombre.Text <> CombinadaTransportista.Text Then
                                    ' Cambió el nombre
                                    ' Modificar la lista y seleccionar el nuevo
                                    CambioInterno = True
                                    CombinadaTransportista.Items.Add(TextoNombre.Text)
                                    CombinadaTransportista.Items.Remove(CombinadaTransportista.Text)
                                    CombinadaTransportista.Text = TextoNombre.Text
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

    Private Sub CombinadaTransportista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CombinadaTransportista.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaSeleccionRegistro
    End Sub

    Private Sub NTransporte_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        ' Borrar los posibles mensajes en barra de estado
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TextoNombre_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextoNombre.KeyPress
        SubNombresEnMayuscula(e)
    End Sub

    Private Sub BotonValidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonValidar.Click
        If FnCUITValido(TextoDocumento1.Text) Then
            MessageBox.Show(LeyendaCUITValido, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show(LeyendaCUITNoValido, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
End Class
