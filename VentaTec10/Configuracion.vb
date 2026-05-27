Public Class Configuracion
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
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabGeneral As System.Windows.Forms.TabPage
    Friend WithEvents DisComprobantes As System.Windows.Forms.GroupBox
    Friend WithEvents TexDecimal As System.Windows.Forms.TextBox
    Friend WithEvents EqtDecimal As System.Windows.Forms.Label
    Friend WithEvents DisAdministrador As System.Windows.Forms.GroupBox
  Public WithEvents ChcCambiarComaInterno As System.Windows.Forms.CheckBox
  Friend WithEvents DisPrograma As System.Windows.Forms.GroupBox
  Public WithEvents ChcIniciarMaestroVentana As System.Windows.Forms.CheckBox
  Public WithEvents DisDato As System.Windows.Forms.GroupBox
  Public WithEvents ChcPreguntarCrearModificar As System.Windows.Forms.CheckBox
  Public WithEvents ChcCambiarPunto As System.Windows.Forms.CheckBox
  Public WithEvents ChcNombresEnMayuscula As System.Windows.Forms.CheckBox
  Friend WithEvents TabActualizacion As System.Windows.Forms.TabPage
  Friend WithEvents BtnSoftware As System.Windows.Forms.Button
  Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Friend WithEvents BtnVersion As System.Windows.Forms.Button
  Friend WithEvents CheckVersion As System.Windows.Forms.CheckBox
  Friend WithEvents CheckSoftware As System.Windows.Forms.CheckBox
  Friend WithEvents EqtAutomatica As System.Windows.Forms.Label
  Friend WithEvents BtnAyuda As System.Windows.Forms.Button
  Friend WithEvents NUDConBloqueo As System.Windows.Forms.NumericUpDown
  Public WithEvents ChcConBloqueo As System.Windows.Forms.CheckBox
  Friend WithEvents EqtComentario2 As System.Windows.Forms.Label

  'Required by the Windows Form Designer
  Private components As System.ComponentModel.IContainer

  'NOTE: The following procedure is required by the Windows Form Designer
  'It can be modified using the Windows Form Designer.  
  'Do not modify it using the code editor.
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Configuracion))
    Me.TabControl1 = New System.Windows.Forms.TabControl()
    Me.TabGeneral = New System.Windows.Forms.TabPage()
    Me.DisComprobantes = New System.Windows.Forms.GroupBox()
    Me.TexDecimal = New System.Windows.Forms.TextBox()
    Me.EqtDecimal = New System.Windows.Forms.Label()
    Me.DisAdministrador = New System.Windows.Forms.GroupBox()
    Me.ChcCambiarComaInterno = New System.Windows.Forms.CheckBox()
    Me.DisPrograma = New System.Windows.Forms.GroupBox()
    Me.EqtComentario2 = New System.Windows.Forms.Label()
    Me.ChcConBloqueo = New System.Windows.Forms.CheckBox()
    Me.NUDConBloqueo = New System.Windows.Forms.NumericUpDown()
    Me.ChcIniciarMaestroVentana = New System.Windows.Forms.CheckBox()
    Me.DisDato = New System.Windows.Forms.GroupBox()
    Me.ChcPreguntarCrearModificar = New System.Windows.Forms.CheckBox()
    Me.ChcCambiarPunto = New System.Windows.Forms.CheckBox()
    Me.ChcNombresEnMayuscula = New System.Windows.Forms.CheckBox()
    Me.TabActualizacion = New System.Windows.Forms.TabPage()
    Me.BtnAyuda = New System.Windows.Forms.Button()
    Me.EqtAutomatica = New System.Windows.Forms.Label()
    Me.BtnSoftware = New System.Windows.Forms.Button()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.BtnVersion = New System.Windows.Forms.Button()
    Me.CheckVersion = New System.Windows.Forms.CheckBox()
    Me.CheckSoftware = New System.Windows.Forms.CheckBox()
    Me.TabControl1.SuspendLayout()
    Me.TabGeneral.SuspendLayout()
    Me.DisComprobantes.SuspendLayout()
    Me.DisAdministrador.SuspendLayout()
    Me.DisPrograma.SuspendLayout()
    CType(Me.NUDConBloqueo, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisDato.SuspendLayout()
    Me.TabActualizacion.SuspendLayout()
    Me.SuspendLayout()
    '
    'TabControl1
    '
    Me.TabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TabControl1.Controls.Add(Me.TabGeneral)
    Me.TabControl1.Controls.Add(Me.TabActualizacion)
    Me.TabControl1.Location = New System.Drawing.Point(12, 12)
    Me.TabControl1.Name = "TabControl1"
    Me.TabControl1.SelectedIndex = 0
    Me.TabControl1.Size = New System.Drawing.Size(458, 392)
    Me.TabControl1.TabIndex = 0
    '
    'TabGeneral
    '
    Me.TabGeneral.BackColor = System.Drawing.SystemColors.Control
    Me.TabGeneral.Controls.Add(Me.DisComprobantes)
    Me.TabGeneral.Controls.Add(Me.DisAdministrador)
    Me.TabGeneral.Controls.Add(Me.DisPrograma)
    Me.TabGeneral.Controls.Add(Me.DisDato)
    Me.TabGeneral.Location = New System.Drawing.Point(4, 22)
    Me.TabGeneral.Name = "TabGeneral"
    Me.TabGeneral.Padding = New System.Windows.Forms.Padding(3)
    Me.TabGeneral.Size = New System.Drawing.Size(450, 366)
    Me.TabGeneral.TabIndex = 0
    Me.TabGeneral.Text = "General"
    '
    'DisComprobantes
    '
    Me.DisComprobantes.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComprobantes.Controls.Add(Me.TexDecimal)
    Me.DisComprobantes.Controls.Add(Me.EqtDecimal)
    Me.DisComprobantes.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComprobantes.Location = New System.Drawing.Point(18, 229)
    Me.DisComprobantes.Name = "DisComprobantes"
    Me.DisComprobantes.Size = New System.Drawing.Size(413, 56)
    Me.DisComprobantes.TabIndex = 230
    Me.DisComprobantes.TabStop = False
    Me.DisComprobantes.Text = "Comprobantes"
    '
    'TexDecimal
    '
    Me.TexDecimal.Location = New System.Drawing.Point(224, 24)
    Me.TexDecimal.Name = "TexDecimal"
    Me.TexDecimal.Size = New System.Drawing.Size(72, 20)
    Me.TexDecimal.TabIndex = 1
    Me.TexDecimal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
    '
    'EqtDecimal
    '
    Me.EqtDecimal.AutoSize = True
    Me.EqtDecimal.Location = New System.Drawing.Point(16, 24)
    Me.EqtDecimal.Name = "EqtDecimal"
    Me.EqtDecimal.Size = New System.Drawing.Size(189, 13)
    Me.EqtDecimal.TabIndex = 0
    Me.EqtDecimal.Text = "Cantidad decimales en precio unitario :"
    '
    'DisAdministrador
    '
    Me.DisAdministrador.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisAdministrador.Controls.Add(Me.ChcCambiarComaInterno)
    Me.DisAdministrador.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisAdministrador.Location = New System.Drawing.Point(18, 301)
    Me.DisAdministrador.Name = "DisAdministrador"
    Me.DisAdministrador.Size = New System.Drawing.Size(413, 48)
    Me.DisAdministrador.TabIndex = 229
    Me.DisAdministrador.TabStop = False
    Me.DisAdministrador.Text = "Solo Administrador"
    '
    'ChcCambiarComaInterno
    '
    Me.ChcCambiarComaInterno.BackColor = System.Drawing.SystemColors.Control
    Me.ChcCambiarComaInterno.Cursor = System.Windows.Forms.Cursors.Default
    Me.ChcCambiarComaInterno.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcCambiarComaInterno.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ChcCambiarComaInterno.ForeColor = System.Drawing.SystemColors.ControlText
    Me.ChcCambiarComaInterno.Location = New System.Drawing.Point(16, 24)
    Me.ChcCambiarComaInterno.Name = "ChcCambiarComaInterno"
    Me.ChcCambiarComaInterno.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ChcCambiarComaInterno.Size = New System.Drawing.Size(264, 17)
    Me.ChcCambiarComaInterno.TabIndex = 11
    Me.ChcCambiarComaInterno.Text = "&El código interno no cambia coma por punto"
    Me.ChcCambiarComaInterno.UseVisualStyleBackColor = False
    '
    'DisPrograma
    '
    Me.DisPrograma.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisPrograma.Controls.Add(Me.EqtComentario2)
    Me.DisPrograma.Controls.Add(Me.ChcConBloqueo)
    Me.DisPrograma.Controls.Add(Me.NUDConBloqueo)
    Me.DisPrograma.Controls.Add(Me.ChcIniciarMaestroVentana)
    Me.DisPrograma.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisPrograma.Location = New System.Drawing.Point(17, 19)
    Me.DisPrograma.Name = "DisPrograma"
    Me.DisPrograma.Size = New System.Drawing.Size(413, 79)
    Me.DisPrograma.TabIndex = 228
    Me.DisPrograma.TabStop = False
    Me.DisPrograma.Text = "Programa"
    '
    'EqtComentario2
    '
    Me.EqtComentario2.AutoSize = True
    Me.EqtComentario2.Location = New System.Drawing.Point(303, 47)
    Me.EqtComentario2.Name = "EqtComentario2"
    Me.EqtComentario2.Size = New System.Drawing.Size(48, 13)
    Me.EqtComentario2.TabIndex = 14
    Me.EqtComentario2.Text = "minuto/s"
    '
    'ChcConBloqueo
    '
    Me.ChcConBloqueo.BackColor = System.Drawing.SystemColors.Control
    Me.ChcConBloqueo.Cursor = System.Windows.Forms.Cursors.Default
    Me.ChcConBloqueo.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcConBloqueo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ChcConBloqueo.ForeColor = System.Drawing.SystemColors.ControlText
    Me.ChcConBloqueo.Location = New System.Drawing.Point(16, 45)
    Me.ChcConBloqueo.Name = "ChcConBloqueo"
    Me.ChcConBloqueo.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ChcConBloqueo.Size = New System.Drawing.Size(209, 19)
    Me.ChcConBloqueo.TabIndex = 13
    Me.ChcConBloqueo.Text = "&Bloqueo automático de uso por tiempo"
    Me.ChcConBloqueo.UseVisualStyleBackColor = False
    '
    'NUDConBloqueo
    '
    Me.NUDConBloqueo.Location = New System.Drawing.Point(248, 45)
    Me.NUDConBloqueo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
    Me.NUDConBloqueo.Name = "NUDConBloqueo"
    Me.NUDConBloqueo.Size = New System.Drawing.Size(49, 20)
    Me.NUDConBloqueo.TabIndex = 12
    Me.NUDConBloqueo.Value = New Decimal(New Integer() {1, 0, 0, 0})
    '
    'ChcIniciarMaestroVentana
    '
    Me.ChcIniciarMaestroVentana.BackColor = System.Drawing.SystemColors.Control
    Me.ChcIniciarMaestroVentana.Cursor = System.Windows.Forms.Cursors.Default
    Me.ChcIniciarMaestroVentana.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcIniciarMaestroVentana.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ChcIniciarMaestroVentana.ForeColor = System.Drawing.SystemColors.ControlText
    Me.ChcIniciarMaestroVentana.Location = New System.Drawing.Point(16, 24)
    Me.ChcIniciarMaestroVentana.Name = "ChcIniciarMaestroVentana"
    Me.ChcIniciarMaestroVentana.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ChcIniciarMaestroVentana.Size = New System.Drawing.Size(264, 17)
    Me.ChcIniciarMaestroVentana.TabIndex = 11
    Me.ChcIniciarMaestroVentana.Text = "&Iniciar con Maestro de formularios"
    Me.ChcIniciarMaestroVentana.UseVisualStyleBackColor = False
    '
    'DisDato
    '
    Me.DisDato.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisDato.BackColor = System.Drawing.SystemColors.Control
    Me.DisDato.Controls.Add(Me.ChcPreguntarCrearModificar)
    Me.DisDato.Controls.Add(Me.ChcCambiarPunto)
    Me.DisDato.Controls.Add(Me.ChcNombresEnMayuscula)
    Me.DisDato.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisDato.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.DisDato.ForeColor = System.Drawing.SystemColors.ControlText
    Me.DisDato.Location = New System.Drawing.Point(18, 117)
    Me.DisDato.Name = "DisDato"
    Me.DisDato.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.DisDato.Size = New System.Drawing.Size(412, 104)
    Me.DisDato.TabIndex = 227
    Me.DisDato.TabStop = False
    Me.DisDato.Text = "Datos"
    '
    'ChcPreguntarCrearModificar
    '
    Me.ChcPreguntarCrearModificar.BackColor = System.Drawing.SystemColors.Control
    Me.ChcPreguntarCrearModificar.Cursor = System.Windows.Forms.Cursors.Default
    Me.ChcPreguntarCrearModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPreguntarCrearModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ChcPreguntarCrearModificar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.ChcPreguntarCrearModificar.Location = New System.Drawing.Point(16, 72)
    Me.ChcPreguntarCrearModificar.Name = "ChcPreguntarCrearModificar"
    Me.ChcPreguntarCrearModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ChcPreguntarCrearModificar.Size = New System.Drawing.Size(264, 17)
    Me.ChcPreguntarCrearModificar.TabIndex = 9
    Me.ChcPreguntarCrearModificar.Text = "&Preguntar antes de Modificar y Nuevo"
    Me.ChcPreguntarCrearModificar.UseVisualStyleBackColor = False
    '
    'ChcCambiarPunto
    '
    Me.ChcCambiarPunto.BackColor = System.Drawing.SystemColors.Control
    Me.ChcCambiarPunto.Cursor = System.Windows.Forms.Cursors.Default
    Me.ChcCambiarPunto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcCambiarPunto.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ChcCambiarPunto.ForeColor = System.Drawing.SystemColors.ControlText
    Me.ChcCambiarPunto.Location = New System.Drawing.Point(16, 48)
    Me.ChcCambiarPunto.Name = "ChcCambiarPunto"
    Me.ChcCambiarPunto.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ChcCambiarPunto.Size = New System.Drawing.Size(201, 17)
    Me.ChcCambiarPunto.TabIndex = 8
    Me.ChcCambiarPunto.Text = "&Cambiar punto por coma"
    Me.ChcCambiarPunto.UseVisualStyleBackColor = False
    '
    'ChcNombresEnMayuscula
    '
    Me.ChcNombresEnMayuscula.BackColor = System.Drawing.SystemColors.Control
    Me.ChcNombresEnMayuscula.Cursor = System.Windows.Forms.Cursors.Default
    Me.ChcNombresEnMayuscula.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcNombresEnMayuscula.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ChcNombresEnMayuscula.ForeColor = System.Drawing.SystemColors.ControlText
    Me.ChcNombresEnMayuscula.Location = New System.Drawing.Point(16, 24)
    Me.ChcNombresEnMayuscula.Name = "ChcNombresEnMayuscula"
    Me.ChcNombresEnMayuscula.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ChcNombresEnMayuscula.Size = New System.Drawing.Size(208, 17)
    Me.ChcNombresEnMayuscula.TabIndex = 6
    Me.ChcNombresEnMayuscula.Text = "&Nombres en mayúsculas"
    Me.ChcNombresEnMayuscula.UseVisualStyleBackColor = False
    '
    'TabActualizacion
    '
    Me.TabActualizacion.BackColor = System.Drawing.SystemColors.Control
    Me.TabActualizacion.Controls.Add(Me.BtnAyuda)
    Me.TabActualizacion.Controls.Add(Me.EqtAutomatica)
    Me.TabActualizacion.Controls.Add(Me.BtnSoftware)
    Me.TabActualizacion.Controls.Add(Me.EqtComentario)
    Me.TabActualizacion.Controls.Add(Me.BtnVersion)
    Me.TabActualizacion.Controls.Add(Me.CheckVersion)
    Me.TabActualizacion.Controls.Add(Me.CheckSoftware)
    Me.TabActualizacion.Location = New System.Drawing.Point(4, 22)
    Me.TabActualizacion.Name = "TabActualizacion"
    Me.TabActualizacion.Padding = New System.Windows.Forms.Padding(3)
    Me.TabActualizacion.Size = New System.Drawing.Size(450, 366)
    Me.TabActualizacion.TabIndex = 1
    Me.TabActualizacion.Text = "Actualizaciones"
    '
    'BtnAyuda
    '
    Me.BtnAyuda.Location = New System.Drawing.Point(25, 126)
    Me.BtnAyuda.Name = "BtnAyuda"
    Me.BtnAyuda.Size = New System.Drawing.Size(242, 23)
    Me.BtnAyuda.TabIndex = 16
    Me.BtnAyuda.Text = "Comprobar ahora actualización de la ""Ayuda"""
    Me.BtnAyuda.UseVisualStyleBackColor = True
    '
    'EqtAutomatica
    '
    Me.EqtAutomatica.Location = New System.Drawing.Point(25, 181)
    Me.EqtAutomatica.Name = "EqtAutomatica"
    Me.EqtAutomatica.Size = New System.Drawing.Size(406, 66)
    Me.EqtAutomatica.TabIndex = 15
    '
    'BtnSoftware
    '
    Me.BtnSoftware.Location = New System.Drawing.Point(25, 68)
    Me.BtnSoftware.Name = "BtnSoftware"
    Me.BtnSoftware.Size = New System.Drawing.Size(242, 23)
    Me.BtnSoftware.TabIndex = 14
    Me.BtnSoftware.Text = "Comprobar ahora actualizaciones de software"
    Me.BtnSoftware.UseVisualStyleBackColor = True
    '
    'EqtComentario
    '
    Me.EqtComentario.Location = New System.Drawing.Point(22, 260)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(409, 52)
    Me.EqtComentario.TabIndex = 13
    Me.EqtComentario.Text = resources.GetString("EqtComentario.Text")
    '
    'BtnVersion
    '
    Me.BtnVersion.Location = New System.Drawing.Point(25, 97)
    Me.BtnVersion.Name = "BtnVersion"
    Me.BtnVersion.Size = New System.Drawing.Size(242, 23)
    Me.BtnVersion.TabIndex = 12
    Me.BtnVersion.Text = "Comprobar ahora actualizaciones de versión "
    Me.BtnVersion.UseVisualStyleBackColor = True
    '
    'CheckVersion
    '
    Me.CheckVersion.AutoSize = True
    Me.CheckVersion.Location = New System.Drawing.Point(25, 44)
    Me.CheckVersion.Name = "CheckVersion"
    Me.CheckVersion.Size = New System.Drawing.Size(212, 17)
    Me.CheckVersion.TabIndex = 11
    Me.CheckVersion.Text = "Actualizaciones automáticas de versión"
    Me.CheckVersion.UseVisualStyleBackColor = True
    '
    'CheckSoftware
    '
    Me.CheckSoftware.AutoSize = True
    Me.CheckSoftware.Location = New System.Drawing.Point(25, 20)
    Me.CheckSoftware.Name = "CheckSoftware"
    Me.CheckSoftware.Size = New System.Drawing.Size(218, 17)
    Me.CheckSoftware.TabIndex = 10
    Me.CheckSoftware.Text = "Actualizaciones automáticas de software"
    Me.CheckSoftware.UseVisualStyleBackColor = True
    '
    'Configuracion
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(482, 416)
    Me.Controls.Add(Me.TabControl1)
    Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
    Me.Name = "Configuracion"
    Me.Text = "Configuración general por usuario"
    Me.TabControl1.ResumeLayout(False)
    Me.TabGeneral.ResumeLayout(False)
    Me.DisComprobantes.ResumeLayout(False)
    Me.DisComprobantes.PerformLayout()
    Me.DisAdministrador.ResumeLayout(False)
    Me.DisPrograma.ResumeLayout(False)
    Me.DisPrograma.PerformLayout()
    CType(Me.NUDConBloqueo, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisDato.ResumeLayout(False)
    Me.TabActualizacion.ResumeLayout(False)
    Me.TabActualizacion.PerformLayout()
    Me.ResumeLayout(False)

  End Sub

#End Region

  'Dim DentroLoad As Boolean
  Dim CantidadUpdateVersion As Int32 = 0
  Dim CantidadUpdateSoftware As Int32 = 0
  Dim CantidadUpdateAyuda As Int32 = 0
  Dim Tmp As Int32 = 0

  Private Sub Configuracion_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(0).MenuItems(1).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub Configuracion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    Try
      'DentroLoad = True
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      ' Check como base de datos de Configuración
      ChcPreguntarCrearModificar.Checked = CBool(FTblGral("PreguntarCrearModificar").ToString)
      ChcIniciarMaestroVentana.Checked = CBool(FTblGral("IniciarMaestroVentana").ToString)
      ChcCambiarPunto.Checked = CBool(FTblGral("CambiarPuntoPorComa").ToString)
      ChcCambiarComaInterno.Checked = CBool(FTblGral("CambiarComaPorPuntoInterno").ToString)
      ChcNombresEnMayuscula.Checked = CBool(FTblGral("NombresEnMayuscula").ToString)
      CheckSoftware.Checked = CBool(FTblGral("ActualizacionSoftware").ToString)
      CheckVersion.Checked = CBool(FTblGral("Actualizacionversion").ToString)

      If CInt(FTblGral("Bloqueo").ToString) > 0 Then
        ChcConBloqueo.Checked = True
        NUDConBloqueo.Enabled = True
        NUDConBloqueo.Value = CInt(FTblGral("Bloqueo").ToString)
      Else
        ChcConBloqueo.Checked = False
        NUDConBloqueo.Enabled = False
      End If

      If ActualizacionDeshabilitado Then
        EqtAutomatica.Text = CmtActualizacionDeshabilitado
        CheckSoftware.Enabled = False
        CheckVersion.Enabled = False
        'BtnSoftware.Enabled = False
        'BtnVersion.Enabled = False
        'BtnAyuda.Enabled = False
      Else
        If ActualizacionSoftwareSi Or ActualizacionVersionSi Then
          If EstadoPrograma = Profesional Then
            EqtAutomatica.Text = CmtEstadoActualizaciones & DateAdd(Microsoft.VisualBasic.DateInterval.Month, 1, CDate(FTblGral("FechaActualizacion").ToString))
          Else
            EqtAutomatica.Text = CmtEstadoActualizaciones & CmtEstadoActualizaciones2 & " La comprobaciones automáticas de actualizaciones se habilitan si Gestion se encuentra en ""estado Profesional""."
          End If
        Else
          EqtAutomatica.Text = CmtEstadoActualizaciones & CmtEstadoActualizaciones2
        End If
      End If

      ' Configuración decimales precio unitario sin impuestos
      TexDecimal.Text = FTblGral("CantidadDecimalPrecio").ToString
      'DentroLoad = False

    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub Configuracion_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub TexDecimal_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
    SubCondicionNumeroEntero(TexDecimal, e.KeyChar)
  End Sub

  Private Sub TexDecimal_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
    Dim Ciclo As Int32
    Try
      SubAbrirTblBDGral("SELECT * FROM Configuracion")
      For Ciclo = 0 To TTblGral.Rows.Count - 1
        Dim FTblGral As DataRow = TTblGral.Rows(Ciclo)
        FTblGral("CantidadDecimalPrecio") = CInt(TexDecimal.Text)
      Next
      ' No va la funcion cambiar coma por punto porque el número no tiene decimales
      CantidadDecimalPrecio = CInt(TexDecimal.Text)
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnSoftware_Click(sender As System.Object, e As System.EventArgs) Handles BtnSoftware.Click
    Dim ValorActualActualizacionSoftwareSi As Boolean = ActualizacionSoftwareSi
    Dim ValorActualActualizacionVersionSi As Boolean = ActualizacionVersionSi
    VentaTec.Cursor = Cursors.WaitCursor
    If Tmp = 0 Then Tmp = TimeOfDay.Minute
    ActualizacionSoftwareSi = True
    ActualizacionVersionSi = False
    SubVerificarActualizacion(True)
    ActualizacionSoftwareSi = ValorActualActualizacionSoftwareSi
    ActualizacionVersionSi = ValorActualActualizacionVersionSi
    CantidadUpdateSoftware += 1
    If CantidadUpdateSoftware = 5 And TimeOfDay.Minute - Tmp < 15 Then
      MessageBox.Show("Demasiadas consultas de ""actualización de software"" en un corto plazo de tiempo.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
      BtnSoftware.Enabled = False
    End If
    VentaTec.Cursor = Cursors.Default
  End Sub

  Private Sub BtnVersion_Click(sender As Object, e As System.EventArgs) Handles BtnVersion.Click
    Dim ValorActualActualizacionSoftwareSi As Boolean = ActualizacionSoftwareSi
    Dim ValorActualActualizacionVersionSi As Boolean = ActualizacionVersionSi
    VentaTec.Cursor = Cursors.WaitCursor
    If Tmp = 0 Then Tmp = TimeOfDay.Minute
    ActualizacionVersionSi = True
    ActualizacionSoftwareSi = False
    SubVerificarActualizacion(True)
    ActualizacionVersionSi = ValorActualActualizacionVersionSi
    ActualizacionSoftwareSi = ValorActualActualizacionSoftwareSi
    CantidadUpdateVersion += 1
    If CantidadUpdateVersion = 5 And TimeOfDay.Minute - Tmp < 15 Then
      MessageBox.Show("Demasiadas consultas de ""actualización de software"" en un corto plazo de tiempo.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
      BtnSoftware.Enabled = False
    End If
    VentaTec.Cursor = Cursors.Default
  End Sub

  Private Sub BtnAyuda_Click(sender As System.Object, e As System.EventArgs) Handles BtnAyuda.Click
    Dim VersionSoftwareActual As String
    Dim SoftwareSTHLP As String

    If Tmp = 0 Then Tmp = TimeOfDay.Minute

    VersionSoftwareActual = FnRetHTML("http://url.....com")
    SoftwareSTHLP = VersionSoftwareActual.Substring(VersionSoftwareActual.IndexOf("VT2008VB2010EXPHLP"), VersionSoftwareActual.IndexOf(";", 207) - VersionSoftwareActual.IndexOf("VT2008VB2010EXPHLP"))

    If CDate(FormatDateTime(FechaArchivoAyuda(), DateFormat.ShortDate)) < CDate(SoftwareSTHLP.Substring(19)) Then
      If MessageBox.Show(CmtActualizacion & "la información del archivo formato CHM de la ""Ayuda"" de Gestion." & vbCrLf & vbCrLf & CmtPreguntaActualizacion, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = Windows.Forms.DialogResult.Yes Then
        Process.Start("http://url.....com")
      End If
    Else
      MessageBox.Show(CmtNoActualizacion & "la información del archivo formato CHM de la ""Ayuda"" de Gestion.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If

    CantidadUpdateAyuda += 1
    If CantidadUpdateAyuda = 5 And TimeOfDay.Minute - Tmp < 15 Then
      MessageBox.Show("Demasiadas consultas de ""actualización de software"" en un corto plazo de tiempo.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
      BtnSoftware.Enabled = False
    End If
  End Sub

  Private Function FechaArchivoAyuda() As Date
    Dim ArchivoAyuda As System.IO.FileInfo
    ArchivoAyuda = My.Computer.FileSystem.GetFileInfo(Application.StartupPath & "\Ayuda.chm")
    FechaArchivoAyuda = ArchivoAyuda.LastWriteTime
  End Function

  Private Sub ChcNombresEnMayuscula_Click(sender As Object, e As System.EventArgs) Handles ChcNombresEnMayuscula.Click
    Try
      'If Not DentroLoad Then
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      If ChcNombresEnMayuscula.Checked Then
        FTblGral("NombresEnMayuscula") = True
        NombresEnMayuscula = True
      Else
        FTblGral("NombresEnMayuscula") = False
        NombresEnMayuscula = False
      End If
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcVersion_Click(sender As Object, e As System.EventArgs) Handles CheckVersion.Click
    Try
      'If Not DentroLoad Then
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      If CheckSoftware.CheckState = 1 Then
        FTblGral("ActualizacionVersion") = True
        ActualizacionSoftwareSi = True
      Else
        FTblGral("ActualizacionVersion") = False
        ActualizacionSoftwareSi = False
      End If
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcSoftware_Click(sender As Object, e As System.EventArgs) Handles CheckSoftware.Click
    Try
      'If Not DentroLoad Then
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      If CheckSoftware.CheckState = 1 Then
        FTblGral("ActualizacionSoftware") = True
        ActualizacionSoftwareSi = True
      Else
        FTblGral("ActualizacionSoftware") = False
        ActualizacionSoftwareSi = False
      End If
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcCambiarComaInterno_Click(sender As Object, e As System.EventArgs) Handles ChcCambiarComaInterno.Click
    Dim Ciclo As Int32
    Try
      'If Not DentroLoad Then
      If UsuarioActual.ToLower = "admin" Then
        If MessageBox.Show("ATENCION: Modificar el valor actual puede generar graves errores." & vbCrLf & "¿Desea continuar?", CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          ' base de datos general
          SubAbrirTblBDGral("SELECT * FROM Configuracion")
          For Ciclo = 0 To TTblGral.Rows.Count - 1
            Dim FTblGral As DataRow = TTblGral.Rows(Ciclo)
            If ChcCambiarComaInterno.Checked Then
              FTblGral("CambiarComaPorPuntoInterno") = True
              CambiarComaInterno = True
            Else
              FTblGral("CambiarComaPorPuntoInterno") = False
              CambiarComaInterno = False
            End If
          Next
          BDTblGral.Update(TTblGral)
          TTblGral.AcceptChanges()
        End If
      Else
        MessageBox.Show("ATENCION: Sólo el administrador puede modificar este valor.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        'DentroLoad = True
        ChcCambiarComaInterno.Checked = Not ChcCambiarComaInterno.Checked
        'DentroLoad = False
      End If
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcPreguntarCrearModificar_Click(sender As Object, e As System.EventArgs) Handles ChcPreguntarCrearModificar.Click
    Try
      'If Not DentroLoad Then
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      If ChcPreguntarCrearModificar.Checked Then
        FTblGral("PreguntarCrearModificar") = True
        PreguntarCrearModificar = True
      Else
        FTblGral("PreguntarCrearModificar") = False
        PreguntarCrearModificar = False
      End If
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcIniciarMaestroVentana_Click(sender As Object, e As System.EventArgs) Handles ChcIniciarMaestroVentana.Click
    Try
      'If Not DentroLoad Then
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      'If CheckIniciarMaestroVentana.Checked Then
      'FTblGral("IniciarMaestroVentana") = True
      'Else
      'FTblGral("IniciarMaestroVentana") = False
      'End If
      FTblGral("IniciarMaestroVentana") = ChcIniciarMaestroVentana.Checked
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcCambiarPunto_Click(sender As Object, e As System.EventArgs) Handles ChcCambiarPunto.Click
    Try
      'If Not DentroLoad Then
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      If ChcCambiarPunto.Checked Then
        FTblGral("CambiarPuntoPorComa") = True
        CambiarPunto = True
      Else
        FTblGral("CambiarPuntoPorComa") = False
        CambiarPunto = False
      End If
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcConBloqueo_Click(sender As Object, e As System.EventArgs) Handles ChcConBloqueo.Click
    Try
      'If Not DentroLoad Then
      ' base de datos general
      SubAbrirTblBDGral("SELECT * FROM Configuracion WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      If ChcConBloqueo.Checked Then
        NUDConBloqueo.Enabled = True
        FTblGral("Bloqueo") = NUDConBloqueo.Value
        VentaTec.TmrBloqueo.Enabled = True
        VentaTec.TmrBloqueo.Interval = CInt(NUDConBloqueo.Value) * 60 * 1000
        VentaTec.TmrBloqueo.Start()
      Else
        NUDConBloqueo.Enabled = False
        FTblGral("Bloqueo") = 0
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Enabled = False
      End If
      BDTblGral.Update(TTblGral)
      TTblGral.AcceptChanges()
      'End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub NUDConBloqueo_Click(sender As Object, e As System.EventArgs) Handles NUDConBloqueo.Click
    ChcConBloqueo_Click(ChcConBloqueo, New EventArgs)
  End Sub

End Class
