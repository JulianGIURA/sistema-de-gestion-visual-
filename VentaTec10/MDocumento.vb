Public Class MDocumento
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
    Public WithEvents BtnRegistrar As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents DisDocumento As System.Windows.Forms.GroupBox
    Friend WithEvents EqtDocumento1 As System.Windows.Forms.Label
    Friend WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    Friend WithEvents TexDocumento2 As System.Windows.Forms.TextBox
    Friend WithEvents EqtDocumento2 As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnRegistrar = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.DisDocumento = New System.Windows.Forms.GroupBox
        Me.TexDocumento2 = New System.Windows.Forms.TextBox
        Me.EqtDocumento2 = New System.Windows.Forms.Label
        Me.TexDocumento1 = New System.Windows.Forms.TextBox
        Me.EqtDocumento1 = New System.Windows.Forms.Label
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.DisDocumento.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnRegistrar
        '
        Me.BtnRegistrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnRegistrar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnRegistrar.Cursor = Cursors.Default
        Me.BtnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnRegistrar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnRegistrar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnRegistrar.Location = New System.Drawing.Point(416, 56)
        Me.BtnRegistrar.Name = "BtnRegistrar"
        Me.BtnRegistrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnRegistrar.Size = New System.Drawing.Size(120, 32)
        Me.BtnRegistrar.TabIndex = 2
        Me.BtnRegistrar.Text = "&Guardar datos"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(464, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 204
        Me.Imagen1.TabStop = False
        '
        'DisDocumento
        '
        Me.DisDocumento.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisDocumento.Controls.Add(Me.TexDocumento2)
        Me.DisDocumento.Controls.Add(Me.EqtDocumento2)
        Me.DisDocumento.Controls.Add(Me.TexDocumento1)
        Me.DisDocumento.Controls.Add(Me.EqtDocumento1)
        Me.DisDocumento.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisDocumento.Location = New System.Drawing.Point(16, 16)
        Me.DisDocumento.Name = "DisDocumento"
        Me.DisDocumento.Size = New System.Drawing.Size(384, 176)
        Me.DisDocumento.TabIndex = 205
        Me.DisDocumento.TabStop = False
        Me.DisDocumento.Text = "Documentación"
        '
        'TexDocumento2
        '
        Me.TexDocumento2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento2.Location = New System.Drawing.Point(112, 88)
        Me.TexDocumento2.MaxLength = 20
        Me.TexDocumento2.Name = "TexDocumento2"
        Me.TexDocumento2.Size = New System.Drawing.Size(256, 20)
        Me.TexDocumento2.TabIndex = 1
        Me.TexDocumento2.Text = ""
        '
        'EqtDocumento2
        '
        Me.EqtDocumento2.AutoSize = True
        Me.EqtDocumento2.Location = New System.Drawing.Point(16, 88)
        Me.EqtDocumento2.Name = "EqtDocumento2"
        Me.EqtDocumento2.Size = New System.Drawing.Size(78, 16)
        Me.EqtDocumento2.TabIndex = 2
        Me.EqtDocumento2.Text = "Documento 2 :"
        '
        'TexDocumento1
        '
        Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento1.Location = New System.Drawing.Point(112, 48)
        Me.TexDocumento1.MaxLength = 20
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.Size = New System.Drawing.Size(256, 20)
        Me.TexDocumento1.TabIndex = 0
        Me.TexDocumento1.Text = ""
        '
        'EqtDocumento1
        '
        Me.EqtDocumento1.AutoSize = True
        Me.EqtDocumento1.Location = New System.Drawing.Point(16, 48)
        Me.EqtDocumento1.Name = "EqtDocumento1"
        Me.EqtDocumento1.Size = New System.Drawing.Size(78, 16)
        Me.EqtDocumento1.TabIndex = 0
        Me.EqtDocumento1.Text = "Documento 1 :"
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 208)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 209
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(168, 208)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(224, 20)
        Me.TexUsuario.TabIndex = 208
        Me.TexUsuario.Text = ""
        '
        'MDocumento
        '
        Me.AcceptButton = Me.BtnRegistrar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(552, 246)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.DisDocumento)
        Me.Controls.Add(Me.BtnRegistrar)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "MDocumento"
        Me.Text = "Modificar documentación"
        Me.DisDocumento.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim DatosNoGuardados As Boolean

  Private Sub MDocumento_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    Dim Ciclo As Int32
    Try
      SubIconVentana(Me, "MundoTec")
      SubIconRegistrar(Imagen1)
      ' documentos
      For Ciclo = 1 To 2
        SubAbrirTblBD("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento" & Trim(Str(Ciclo)) & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        If Ciclo = 1 Then
          TexDocumento1.Text = FTbl("NombreDocumento").ToString
        Else
          TexDocumento2.Text = FTbl("NombreDocumento").ToString
        End If
        TexUsuario.Text = FTbl("Usuario").ToString
      Next
      ' Inicializar datos no guardados
      DatosNoGuardados = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub MDocumento_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
        e.Cancel = True
      End If
    Else
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(14).Enabled = True
      CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End If
  End Sub

  Private Sub TexDocumento1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexDocumento1.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexDocumento2_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexDocumento2.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub BtnRegistrar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnRegistrar.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & "guardar los datos"
  End Sub

  Private Sub BtnRegistrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRegistrar.Click
    Dim Ciclo As Int32
    Dim HayError As Boolean = False
    Try
      ' documentos
      For Ciclo = 1 To 2
        SubAbrirTblBD("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento" & Trim(Str(Ciclo)) & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        If Ciclo = 1 Then
          FTbl("NombreDocumento") = TexDocumento1.Text
        Else
          FTbl("NombreDocumento") = TexDocumento2.Text
        End If
        FTbl("Usuario") = UsuarioActual
        ' datos a base
        BDTbl.Update(TTbl)
        TTbl.AcceptChanges()
      Next
      ' Indicar éxito
      MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      HayError = True
    End Try
  End Sub

End Class
