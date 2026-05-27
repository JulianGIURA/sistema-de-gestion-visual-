Imports System.Data
Imports System.Data.OleDb

Public Class CompactarBD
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
  Public WithEvents EqtEmpresa As System.Windows.Forms.Label
  Public WithEvents Image1 As System.Windows.Forms.PictureBox
  Public WithEvents ChcEmpresa As System.Windows.Forms.CheckBox
  Public WithEvents ListaEmpresa As System.Windows.Forms.ListBox
  Friend WithEvents EtqComentario As System.Windows.Forms.Label
  Friend WithEvents DisenoContrasena As System.Windows.Forms.GroupBox
  Friend WithEvents ChcContrasen As System.Windows.Forms.CheckBox
  Friend WithEvents EtqComentario2 As System.Windows.Forms.Label
  Friend WithEvents OpnBDActividad As System.Windows.Forms.RadioButton
  Friend WithEvents OpnBDGeneral As System.Windows.Forms.RadioButton
  Friend WithEvents TexContrasenaNueva As System.Windows.Forms.TextBox
  Friend WithEvents TexContrasenaNueva2 As System.Windows.Forms.TextBox
  Friend WithEvents EtqContrasenaNueva As System.Windows.Forms.Label
  Friend WithEvents EtqContrasenaNueva2 As System.Windows.Forms.Label
  Friend WithEvents EtqCotraseñaActual As System.Windows.Forms.Label
  Friend WithEvents TexContrasenaActual As System.Windows.Forms.TextBox
  Public WithEvents BtnCompactar As System.Windows.Forms.Button
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CompactarBD))
    Me.EqtEmpresa = New System.Windows.Forms.Label()
    Me.Image1 = New System.Windows.Forms.PictureBox()
    Me.ChcEmpresa = New System.Windows.Forms.CheckBox()
    Me.ListaEmpresa = New System.Windows.Forms.ListBox()
    Me.BtnCompactar = New System.Windows.Forms.Button()
    Me.EtqComentario = New System.Windows.Forms.Label()
    Me.DisenoContrasena = New System.Windows.Forms.GroupBox()
    Me.ChcContrasen = New System.Windows.Forms.CheckBox()
    Me.EtqComentario2 = New System.Windows.Forms.Label()
    Me.OpnBDActividad = New System.Windows.Forms.RadioButton()
    Me.OpnBDGeneral = New System.Windows.Forms.RadioButton()
    Me.TexContrasenaNueva = New System.Windows.Forms.TextBox()
    Me.TexContrasenaNueva2 = New System.Windows.Forms.TextBox()
    Me.EtqContrasenaNueva = New System.Windows.Forms.Label()
    Me.EtqContrasenaNueva2 = New System.Windows.Forms.Label()
    Me.EtqCotraseñaActual = New System.Windows.Forms.Label()
    Me.TexContrasenaActual = New System.Windows.Forms.TextBox()
    CType(Me.Image1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisenoContrasena.SuspendLayout()
    Me.SuspendLayout()
    '
    'EqtEmpresa
    '
    Me.EqtEmpresa.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtEmpresa.AutoSize = True
    Me.EqtEmpresa.BackColor = System.Drawing.SystemColors.Control
    Me.EqtEmpresa.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtEmpresa.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtEmpresa.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtEmpresa.Location = New System.Drawing.Point(16, 16)
    Me.EqtEmpresa.Name = "EqtEmpresa"
    Me.EqtEmpresa.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtEmpresa.Size = New System.Drawing.Size(214, 14)
    Me.EqtEmpresa.TabIndex = 18
    Me.EqtEmpresa.Text = "Seleccionar bases de datos de empresas :"
    '
    'Image1
    '
    Me.Image1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Image1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Image1.Image = CType(resources.GetObject("Image1.Image"), System.Drawing.Image)
    Me.Image1.Location = New System.Drawing.Point(383, 19)
    Me.Image1.Name = "Image1"
    Me.Image1.Size = New System.Drawing.Size(32, 32)
    Me.Image1.TabIndex = 19
    Me.Image1.TabStop = False
    '
    'ChcEmpresa
    '
    Me.ChcEmpresa.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcEmpresa.BackColor = System.Drawing.SystemColors.Control
    Me.ChcEmpresa.Cursor = System.Windows.Forms.Cursors.Default
    Me.ChcEmpresa.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcEmpresa.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ChcEmpresa.ForeColor = System.Drawing.SystemColors.ControlText
    Me.ChcEmpresa.Location = New System.Drawing.Point(19, 238)
    Me.ChcEmpresa.Name = "ChcEmpresa"
    Me.ChcEmpresa.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ChcEmpresa.Size = New System.Drawing.Size(263, 25)
    Me.ChcEmpresa.TabIndex = 15
    Me.ChcEmpresa.Text = "&Todas las bases de datos de empresas"
    Me.ChcEmpresa.UseVisualStyleBackColor = False
    '
    'ListaEmpresa
    '
    Me.ListaEmpresa.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaEmpresa.BackColor = System.Drawing.SystemColors.Window
    Me.ListaEmpresa.Cursor = System.Windows.Forms.Cursors.Default
    Me.ListaEmpresa.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.ListaEmpresa.ForeColor = System.Drawing.SystemColors.WindowText
    Me.ListaEmpresa.ItemHeight = 14
    Me.ListaEmpresa.Location = New System.Drawing.Point(16, 32)
    Me.ListaEmpresa.Name = "ListaEmpresa"
    Me.ListaEmpresa.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.ListaEmpresa.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaEmpresa.Size = New System.Drawing.Size(301, 200)
    Me.ListaEmpresa.TabIndex = 14
    '
    'BtnCompactar
    '
    Me.BtnCompactar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCompactar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnCompactar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnCompactar.Enabled = False
    Me.BtnCompactar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCompactar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnCompactar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnCompactar.Location = New System.Drawing.Point(343, 57)
    Me.BtnCompactar.Name = "BtnCompactar"
    Me.BtnCompactar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnCompactar.Size = New System.Drawing.Size(107, 40)
    Me.BtnCompactar.TabIndex = 16
    Me.BtnCompactar.Text = "&Compactar/Cambiar contraseña BD"
    Me.BtnCompactar.UseVisualStyleBackColor = False
    '
    'EtqComentario
    '
    Me.EtqComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EtqComentario.Location = New System.Drawing.Point(333, 346)
    Me.EtqComentario.Name = "EtqComentario"
    Me.EtqComentario.Size = New System.Drawing.Size(117, 151)
    Me.EtqComentario.TabIndex = 21
    Me.EtqComentario.Text = "ATENCION: Los usuarios tienen que recordar los cambios de numeros de contraseñas," & _
    " de lo contrario, podría generar inconvenientes el olvido de la contraseña en el" & _
    " futuro."
    '
    'DisenoContrasena
    '
    Me.DisenoContrasena.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisenoContrasena.Controls.Add(Me.ChcContrasen)
    Me.DisenoContrasena.Controls.Add(Me.EtqComentario2)
    Me.DisenoContrasena.Controls.Add(Me.OpnBDActividad)
    Me.DisenoContrasena.Controls.Add(Me.OpnBDGeneral)
    Me.DisenoContrasena.Controls.Add(Me.TexContrasenaNueva)
    Me.DisenoContrasena.Controls.Add(Me.TexContrasenaNueva2)
    Me.DisenoContrasena.Controls.Add(Me.EtqContrasenaNueva)
    Me.DisenoContrasena.Controls.Add(Me.EtqContrasenaNueva2)
    Me.DisenoContrasena.Controls.Add(Me.EtqCotraseñaActual)
    Me.DisenoContrasena.Controls.Add(Me.TexContrasenaActual)
    Me.DisenoContrasena.Location = New System.Drawing.Point(16, 279)
    Me.DisenoContrasena.Name = "DisenoContrasena"
    Me.DisenoContrasena.Size = New System.Drawing.Size(301, 249)
    Me.DisenoContrasena.TabIndex = 20
    Me.DisenoContrasena.TabStop = False
    '
    'ChcContrasen
    '
    Me.ChcContrasen.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcContrasen.AutoSize = True
    Me.ChcContrasen.Enabled = False
    Me.ChcContrasen.Location = New System.Drawing.Point(8, -1)
    Me.ChcContrasen.Name = "ChcContrasen"
    Me.ChcContrasen.Size = New System.Drawing.Size(205, 17)
    Me.ChcContrasen.TabIndex = 23
    Me.ChcContrasen.Text = "Cambiar contraseña de base de datos"
    Me.ChcContrasen.UseVisualStyleBackColor = True
    '
    'EtqComentario2
    '
    Me.EtqComentario2.Location = New System.Drawing.Point(16, 164)
    Me.EtqComentario2.Name = "EtqComentario2"
    Me.EtqComentario2.Size = New System.Drawing.Size(227, 71)
    Me.EtqComentario2.TabIndex = 22
    Me.EtqComentario2.Text = "Claves predeterminadas" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Base de datos principales : ""4534""" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Base de datos de su" & _
    "eldos : ""3445"""
    '
    'OpnBDActividad
    '
    Me.OpnBDActividad.AutoSize = True
    Me.OpnBDActividad.Enabled = False
    Me.OpnBDActividad.Location = New System.Drawing.Point(10, 42)
    Me.OpnBDActividad.Name = "OpnBDActividad"
    Me.OpnBDActividad.Size = New System.Drawing.Size(154, 17)
    Me.OpnBDActividad.TabIndex = 21
    Me.OpnBDActividad.TabStop = True
    Me.OpnBDActividad.Text = "Base de datos de actividad"
    Me.OpnBDActividad.UseVisualStyleBackColor = True
    '
    'OpnBDGeneral
    '
    Me.OpnBDGeneral.AutoSize = True
    Me.OpnBDGeneral.Enabled = False
    Me.OpnBDGeneral.Location = New System.Drawing.Point(10, 21)
    Me.OpnBDGeneral.Name = "OpnBDGeneral"
    Me.OpnBDGeneral.Size = New System.Drawing.Size(146, 17)
    Me.OpnBDGeneral.TabIndex = 20
    Me.OpnBDGeneral.TabStop = True
    Me.OpnBDGeneral.Text = "Base de datos principales"
    Me.OpnBDGeneral.UseVisualStyleBackColor = True
    '
    'TexContrasenaNueva
    '
    Me.TexContrasenaNueva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexContrasenaNueva.Enabled = False
    Me.TexContrasenaNueva.Location = New System.Drawing.Point(150, 102)
    Me.TexContrasenaNueva.MaxLength = 4
    Me.TexContrasenaNueva.Name = "TexContrasenaNueva"
    Me.TexContrasenaNueva.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
    Me.TexContrasenaNueva.Size = New System.Drawing.Size(120, 20)
    Me.TexContrasenaNueva.TabIndex = 15
    '
    'TexContrasenaNueva2
    '
    Me.TexContrasenaNueva2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexContrasenaNueva2.Enabled = False
    Me.TexContrasenaNueva2.Location = New System.Drawing.Point(150, 128)
    Me.TexContrasenaNueva2.MaxLength = 4
    Me.TexContrasenaNueva2.Name = "TexContrasenaNueva2"
    Me.TexContrasenaNueva2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
    Me.TexContrasenaNueva2.Size = New System.Drawing.Size(120, 20)
    Me.TexContrasenaNueva2.TabIndex = 16
    '
    'EtqContrasenaNueva
    '
    Me.EtqContrasenaNueva.AutoSize = True
    Me.EtqContrasenaNueva.Location = New System.Drawing.Point(6, 105)
    Me.EtqContrasenaNueva.Name = "EtqContrasenaNueva"
    Me.EtqContrasenaNueva.Size = New System.Drawing.Size(100, 13)
    Me.EtqContrasenaNueva.TabIndex = 17
    Me.EtqContrasenaNueva.Text = "Contraseña nueva :"
    '
    'EtqContrasenaNueva2
    '
    Me.EtqContrasenaNueva2.AutoSize = True
    Me.EtqContrasenaNueva2.Location = New System.Drawing.Point(6, 131)
    Me.EtqContrasenaNueva2.Name = "EtqContrasenaNueva2"
    Me.EtqContrasenaNueva2.Size = New System.Drawing.Size(136, 13)
    Me.EtqContrasenaNueva2.TabIndex = 16
    Me.EtqContrasenaNueva2.Text = "Repetir contraseña nueva :"
    '
    'EtqCotraseñaActual
    '
    Me.EtqCotraseñaActual.AutoSize = True
    Me.EtqCotraseñaActual.Location = New System.Drawing.Point(7, 75)
    Me.EtqCotraseñaActual.Name = "EtqCotraseñaActual"
    Me.EtqCotraseñaActual.Size = New System.Drawing.Size(99, 13)
    Me.EtqCotraseñaActual.TabIndex = 15
    Me.EtqCotraseñaActual.Text = "Contraseña actual :"
    '
    'TexContrasenaActual
    '
    Me.TexContrasenaActual.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexContrasenaActual.Enabled = False
    Me.TexContrasenaActual.Location = New System.Drawing.Point(150, 72)
    Me.TexContrasenaActual.MaxLength = 4
    Me.TexContrasenaActual.Name = "TexContrasenaActual"
    Me.TexContrasenaActual.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
    Me.TexContrasenaActual.Size = New System.Drawing.Size(120, 20)
    Me.TexContrasenaActual.TabIndex = 14
    '
    'CompactarBD
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(466, 549)
    Me.Controls.Add(Me.EtqComentario)
    Me.Controls.Add(Me.DisenoContrasena)
    Me.Controls.Add(Me.EqtEmpresa)
    Me.Controls.Add(Me.Image1)
    Me.Controls.Add(Me.ChcEmpresa)
    Me.Controls.Add(Me.ListaEmpresa)
    Me.Controls.Add(Me.BtnCompactar)
    Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
    Me.Name = "CompactarBD"
    Me.Text = "Compactar BDs"
    CType(Me.Image1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisenoContrasena.ResumeLayout(False)
    Me.DisenoContrasena.PerformLayout()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim ContrasenPrincipalLocal As String
  Dim ContrasenActividadLocal As String
  Dim CambioContrasenBDPrincipal As Boolean
  Dim NombreEmpresaActivaPrincipal As Boolean

  Private Sub SubCompactar(ByRef ContarLocal As Integer)
    Dim jro As JRO.JetEngine
    jro = New JRO.JetEngine
    Const BaseVentaTec As String = "ventatec.mdb"
    Const BaseVentaTecc As String = "ventatecc.mdb"
    Const BaseVentaTec2 As String = "ventatec2.mdb"
    Const BaseRegistro As String = "registro.mdb"
    Const BaseRegistroc As String = "registroc.mdb"
    Const BaseRegistro2 As String = "registro2.mdb"
    Const CmtExito As String = "Se compactó con éxito la base de datos "
    Const CmtEmpresa As String = " de la empresa "
    Dim Empresa As String = ""
    Dim Empleador As String = ""
    Dim ContrasenPrincipalOrig As String = ""
    Try

      ' Saber que base de datos se compacta
      SubAperturaEmpresas(Empresa, Empleador, ContarLocal)

      If ChcContrasen.Checked And TexContrasenaNueva.Text <> TexContrasenaNueva2.Text Then
        MessageBox.Show("Las nuevas ""Contraseñas"" son diferentes.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else

        ' Borar base VentaTec de seguridad en tal caso
        If Dir(Ruta & Empresa & BaseVentaTec2).Length <> 0 Then Kill(Ruta & Empresa & BaseVentaTec2)
        If Dir(Ruta & Empresa & BaseVentaTecc).Length <> 0 Then Kill(Ruta & Empresa & BaseVentaTecc)
        If Not ChcContrasen.Checked Or (ChcContrasen.Checked And OpnBDActividad.Checked) Then
          jro.CompactDatabase("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseVentaTec & ";Jet OLEDB:Database Password=" & ContrasenPrincipalLocal.Trim, _
                              "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseVentaTecc & ";Jet OLEDB:Engine Type=4;Jet OLEDB:Database Password=" & ContrasenPrincipalLocal.Trim)

          ' Copia de seguridad
          Rename(Ruta & Empresa & BaseVentaTec, Ruta & Empresa & BaseVentaTec2)
          ' Reemplazar
          Rename(Ruta & Empresa & BaseVentaTecc, Ruta & Empresa & BaseVentaTec)
        ElseIf TexContrasenaActual.Text = ContrasenPrincipalLocal.Trim Then
          jro.CompactDatabase("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseVentaTec & ";Jet OLEDB:Database Password=" & ContrasenPrincipalLocal.Trim, _
                              "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseVentaTecc & ";Jet OLEDB:Engine Type=4;Jet OLEDB:Database Password=" & TexContrasenaNueva.Text)

          ' Copia de seguridad
          Rename(Ruta & Empresa & BaseVentaTec, Ruta & Empresa & BaseVentaTec2)
          ' Reemplazar
          Rename(Ruta & Empresa & BaseVentaTecc, Ruta & Empresa & BaseVentaTec)

          If CambioContrasenBDPrincipal Then
            ContrasenPrincipalOrig = ContrasenPrincipal
            ContrasenPrincipal = TexContrasenaNueva.Text
          End If
          SubAbrirEmpresasGral("SELECT * FROM VEmpresas WHERE NombreEmpresa = '" & ListaEmpresa.Items(ContarLocal).ToString & "'")
          Dim FTEmpresas As DataRow = TTEmpresas.Rows(0)
          'If FTblGral2("Directorio").ToString <> "0" Then
          FTEmpresas("Valores") = Str((CLng(TexContrasenaNueva.Text.Trim) + 25187) * 2).Trim
          BDEmpresas.Update(TTEmpresas)
          TTEmpresas.AcceptChanges()
          'Else
          If FTEmpresas("Directorio").ToString = "0" Then
            SubAbrirTblBDValores("SELECT * FROM Valores")
            Dim FTvalores As DataRow = TTValores.Rows(0)
            FTvalores("Valores") = Str((CLng(TexContrasenaNueva.Text.Trim) + 25187) * 2).Trim
            BDValores.Update(TTValores)
            TTValores.AcceptChanges()
          End If
          ' ATENCION: VOLVER A LA CONTRASEÑA VIGENTE
          '   TIENE QUE CAMBIAR AL NUEVO VALOR SI ES LA EMPRESA ACTIVA
          If NombreEmpresaActivaPrincipal Then
            ContrasenPrincipal = TexContrasenaNueva.Text
            ContrasenPrincipalGral = TexContrasenaNueva.Text
          Else
            ContrasenPrincipalGral = ContrasenPrincipalOrig
            ContrasenPrincipal = TexContrasenaNueva.Text
          End If

        Else
          MessageBox.Show(CmtContrasenError, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Mensaje
        MessageBox.Show(CmtExito & BaseVentaTec & CmtEmpresa & Empleador, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Borrar base Registros de seguridad en tal caso
        If Dir(Ruta & Empresa & BaseRegistro2).Length <> 0 Then Kill(Ruta & Empresa & BaseRegistro2)
        If Dir(Ruta & Empresa & BaseRegistroc).Length <> 0 Then Kill(Ruta & Empresa & BaseRegistroc)

        If Not ChcContrasen.Checked Or (ChcContrasen.Checked And OpnBDGeneral.Checked) Then
          jro.CompactDatabase("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseRegistro & ";Jet OLEDB:Database Password=" & ContrasenActividadLocal.Trim, _
                              "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseRegistroc & ";Jet OLEDB:Engine Type=4;Jet OLEDB:Database Password=" & ContrasenActividadLocal.Trim)

          ' Copia de seguridad
          Rename(Ruta & Empresa & BaseRegistro, Ruta & Empresa & BaseRegistro2)
          ' Reemplazar
          Rename(Ruta & Empresa & BaseRegistroc, Ruta & Empresa & BaseRegistro)
        ElseIf TexContrasenaActual.Text = ContrasenActividadLocal.Trim Then
          jro.CompactDatabase("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseRegistro & ";Jet OLEDB:Database Password=" & ContrasenActividadLocal.Trim, _
                              "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" & Ruta & Empresa & BaseRegistroc & ";Jet OLEDB:Engine Type=4;Jet OLEDB:Database Password=" & TexContrasenaNueva.Text)

          ' Copia de seguridad
          Rename(Ruta & Empresa & BaseRegistro, Ruta & Empresa & BaseRegistro2)
          ' Reemplazar
          Rename(Ruta & Empresa & BaseRegistroc, Ruta & Empresa & BaseRegistro)

          ' ATENCION: SERIA EL VALOR INDICADO
          If CambioContrasenBDPrincipal Then
            ContrasenPrincipalOrig = ContrasenPrincipal
            ContrasenPrincipal = TexContrasenaNueva.Text.Trim
          End If
          SubAbrirTblBDGral3("SELECT * FROM VEmpresas WHERE Empleador = '" & ListaEmpresa.Items(ContarLocal).ToString & "'")
          Dim FTbl3 As DataRow = TTbl3.Rows(0)
          FTbl3("ValoresNumeros") = Str((CLng(TexContrasenaNueva.Text.Trim) + 25187) * 2).Trim
          BDTblGral3.Update(TTblGral3)
          TTblRgt3.AcceptChanges()
          '' ATENCION: VOLVER A LA CONTRASEÑA VIGENTE
          '   TIENE QUE CAMBIAR AL NUEVO VALOR SI ES LA EMPRESA ACTIVA
          If NombreEmpresaActivaPrincipal Then
            ContrasenActividad = TexContrasenaNueva.Text
            ContrasenPrincipal = ContrasenPrincipalOrig
            ContrasenPrincipalGral = ContrasenPrincipalOrig
          End If

        Else
          MessageBox.Show(CmtContrasenError, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' mensaje
        MessageBox.Show(CmtExito & BaseRegistro & CmtEmpresa & Empleador, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub SubAperturaEmpresas(ByRef EmpresaLocal As String, ByRef EmpleadorLocal As String, ByRef ContarLocal As Integer)
    Try
      SubAbrirTblBDGral("SELECT * FROM VEmpresas WHERE NombreEmpresa = '" & ListaEmpresa.Items(ContarLocal).ToString & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      ' Determinar directorio y empresa
      EmpleadorLocal = FTblGral("NombreEmpresa").ToString
      ContrasenPrincipalLocal = Str((CInt(FTblGral("Valores").ToString) / 2) - 25187)
      ContrasenActividadLocal = Str((CInt(FTblGral("ValoresNumeros").ToString) / 2) - 25187)
      'ContrasenPrincipalLocal = ContrasenPrincipal.Trim
      'ContrasenActividadLocal = ContrasenActividadLocal.Trim
      If FTblGral("Directorio").ToString = "0" Then
        EmpresaLocal = "\"
        CambioContrasenBDPrincipal = True
        NombreEmpresaActivaPrincipal = True
      Else
        EmpresaLocal = "\" & FTblGral("Directorio").ToString & "\"
        CambioContrasenBDPrincipal = False
        NombreEmpresaActivaPrincipal = False
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CompactarBD_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub BtnCompactar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnCompactar.Click
    Dim Contar As Integer
    Cursor = Cursors.WaitCursor
    If ChcEmpresa.Checked Then
      For Contar = 0 To ListaEmpresa.Items.Count - 1
        ' La empresa fue seleccionada
        SubCompactar(Contar)
      Next
    Else
      ' Reparar las bases de datos seleccionadas
      For Contar = 0 To ListaEmpresa.Items.Count - 1
        If ListaEmpresa.GetSelected(Contar) Then
          ' La empresa fue seleccionada
          SubCompactar(Contar)
        End If
      Next
    End If
    Cursor = Cursors.Default
  End Sub

  Private Sub CompactarBD_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(18).Enabled = True
  End Sub

  Private Sub CompactarBD_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBDGral("SELECT * FROM VEmpresas")
      ' Colocar todas las empresas en la lista
      For Ciclo = 0 To TTblGral.Rows.Count - 1
        Dim FTblGral As DataRow = TTblGral.Rows(Ciclo)
        ListaEmpresa.Items.Add(FTblGral("NombreEmpresa").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ListaEmpresa_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListaEmpresa.SelectedIndexChanged
    If ListaEmpresa.SelectedIndex <> -1 Then
      BtnCompactar.Enabled = True
      If ListaEmpresa.SelectedItems.Count > 1 Then
        ChcContrasen.Checked = False
        ChcContrasen.Enabled = False
      Else
        ChcContrasen.Enabled = True
      End If
    Else
      BtnCompactar.Enabled = False
      ChcContrasen.Checked = False
      ChcContrasen.Enabled = False
    End If
  End Sub

  Private Sub ChcEmpresa_CheckStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChcEmpresa.CheckStateChanged
    If ChcEmpresa.Checked Then
      ListaEmpresa.Enabled = False
      BtnCompactar.Enabled = True
    Else
      ListaEmpresa.Enabled = True
      ListaEmpresa_SelectedIndexChanged(ListaEmpresa, New System.EventArgs)
    End If
  End Sub

  Private Sub ChcContraseña_CheckedChanged(sender As Object, e As System.EventArgs) Handles ChcContrasen.CheckedChanged
    If ChcContrasen.Checked Then
      OpnBDGeneral.Enabled = True
      OpnBDActividad.Enabled = True
      'TexContrasenaActual.Enabled = True
      'TexContrasenaNueva.Enabled = True
      'TexContrasenaNueva2.Enabled = True
    Else
      OpnBDGeneral.Enabled = False
      OpnBDActividad.Enabled = False
      'TexContrasenaActual.Enabled = False
      'TexContrasenaNueva.Enabled = False
      'TexContrasenaNueva2.Enabled = False
    End If
  End Sub

  Private Sub OpnBDActividad_CheckedChanged(sender As Object, e As System.EventArgs) Handles OpnBDActividad.CheckedChanged, OpnBDGeneral.CheckedChanged
    If OpnBDActividad.Checked Or OpnBDGeneral.Checked Then
      TexContrasenaActual.Enabled = True
      TexContrasenaNueva.Enabled = True
      TexContrasenaNueva2.Enabled = True
    End If
  End Sub

End Class
