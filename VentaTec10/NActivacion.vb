Public Class NActivacion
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
    Public WithEvents DisDato As System.Windows.Forms.GroupBox
    Public WithEvents EqtClave As System.Windows.Forms.Label
    Public WithEvents EqtCodigo As System.Windows.Forms.Label
    Public WithEvents BtnRegistrar As System.Windows.Forms.Button
    Public WithEvents Image3 As System.Windows.Forms.PictureBox
    Public WithEvents EqtNota As System.Windows.Forms.Label
    Public WithEvents EqtPrueba As System.Windows.Forms.Label
    Public WithEvents TexCodigo As System.Windows.Forms.TextBox
    Public WithEvents TexVersion As System.Windows.Forms.TextBox
  Friend WithEvents VnlEmailMundoTec As System.Windows.Forms.LinkLabel
  Public WithEvents BotonCerrar As System.Windows.Forms.Button
  Public WithEvents Image1 As System.Windows.Forms.PictureBox
  Public WithEvents EqtTelefono As System.Windows.Forms.Label
  Friend WithEvents EqtEmpresaRaiz As System.Windows.Forms.Label
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.DisDato = New System.Windows.Forms.GroupBox()
    Me.EqtTelefono = New System.Windows.Forms.Label()
    Me.VnlEmailMundoTec = New System.Windows.Forms.LinkLabel()
    Me.EqtEmpresaRaiz = New System.Windows.Forms.Label()
    Me.TexVersion = New System.Windows.Forms.TextBox()
    Me.TexCodigo = New System.Windows.Forms.TextBox()
    Me.EqtPrueba = New System.Windows.Forms.Label()
    Me.EqtNota = New System.Windows.Forms.Label()
    Me.EqtClave = New System.Windows.Forms.Label()
    Me.EqtCodigo = New System.Windows.Forms.Label()
    Me.BtnRegistrar = New System.Windows.Forms.Button()
    Me.Image3 = New System.Windows.Forms.PictureBox()
    Me.BotonCerrar = New System.Windows.Forms.Button()
    Me.Image1 = New System.Windows.Forms.PictureBox()
    Me.DisDato.SuspendLayout()
    CType(Me.Image3, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Image1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'DisDato
    '
    Me.DisDato.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisDato.BackColor = System.Drawing.SystemColors.Control
    Me.DisDato.Controls.Add(Me.EqtTelefono)
    Me.DisDato.Controls.Add(Me.VnlEmailMundoTec)
    Me.DisDato.Controls.Add(Me.EqtEmpresaRaiz)
    Me.DisDato.Controls.Add(Me.TexVersion)
    Me.DisDato.Controls.Add(Me.TexCodigo)
    Me.DisDato.Controls.Add(Me.EqtPrueba)
    Me.DisDato.Controls.Add(Me.EqtNota)
    Me.DisDato.Controls.Add(Me.EqtClave)
    Me.DisDato.Controls.Add(Me.EqtCodigo)
    Me.DisDato.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisDato.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.DisDato.ForeColor = System.Drawing.SystemColors.ControlText
    Me.DisDato.Location = New System.Drawing.Point(8, 16)
    Me.DisDato.Name = "DisDato"
    Me.DisDato.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.DisDato.Size = New System.Drawing.Size(321, 264)
    Me.DisDato.TabIndex = 15
    Me.DisDato.TabStop = False
    Me.DisDato.Text = "Datos"
    '
    'EqtTelefono
    '
    Me.EqtTelefono.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtTelefono.BackColor = System.Drawing.Color.Transparent
    Me.EqtTelefono.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtTelefono.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtTelefono.ForeColor = System.Drawing.Color.Black
    Me.EqtTelefono.Location = New System.Drawing.Point(8, 179)
    Me.EqtTelefono.Name = "EqtTelefono"
    Me.EqtTelefono.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtTelefono.Size = New System.Drawing.Size(130, 14)
    Me.EqtTelefono.TabIndex = 34
    Me.EqtTelefono.Text = "Tel.: -----------"
    Me.EqtTelefono.TextAlign = System.Drawing.ContentAlignment.TopCenter
    '
    'VnlEmailMundoTec
    '
    Me.VnlEmailMundoTec.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.VnlEmailMundoTec.BackColor = System.Drawing.Color.Transparent
    Me.VnlEmailMundoTec.Location = New System.Drawing.Point(45, 158)
    Me.VnlEmailMundoTec.Name = "VnlEmailMundoTec"
    Me.VnlEmailMundoTec.Size = New System.Drawing.Size(119, 14)
    Me.VnlEmailMundoTec.TabIndex = 33
    Me.VnlEmailMundoTec.TabStop = True
    Me.VnlEmailMundoTec.Text = "info@email.com"
    Me.VnlEmailMundoTec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
    '
    'EqtEmpresaRaiz
    '
    Me.EqtEmpresaRaiz.Location = New System.Drawing.Point(16, 24)
    Me.EqtEmpresaRaiz.Name = "EqtEmpresaRaiz"
    Me.EqtEmpresaRaiz.Size = New System.Drawing.Size(288, 32)
    Me.EqtEmpresaRaiz.TabIndex = 14
    '
    'TexVersion
    '
    Me.TexVersion.AcceptsReturn = True
    Me.TexVersion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexVersion.BackColor = System.Drawing.SystemColors.Window
    Me.TexVersion.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexVersion.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexVersion.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexVersion.Location = New System.Drawing.Point(128, 104)
    Me.TexVersion.MaxLength = 0
    Me.TexVersion.Name = "TexVersion"
    Me.TexVersion.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexVersion.Size = New System.Drawing.Size(177, 20)
    Me.TexVersion.TabIndex = 0
    '
    'TexCodigo
    '
    Me.TexCodigo.AcceptsReturn = True
    Me.TexCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexCodigo.BackColor = System.Drawing.SystemColors.Control
    Me.TexCodigo.Cursor = System.Windows.Forms.Cursors.IBeam
    Me.TexCodigo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.TexCodigo.ForeColor = System.Drawing.SystemColors.WindowText
    Me.TexCodigo.Location = New System.Drawing.Point(128, 64)
    Me.TexCodigo.MaxLength = 0
    Me.TexCodigo.Name = "TexCodigo"
    Me.TexCodigo.ReadOnly = True
    Me.TexCodigo.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.TexCodigo.Size = New System.Drawing.Size(177, 20)
    Me.TexCodigo.TabIndex = 3
    '
    'EqtPrueba
    '
    Me.EqtPrueba.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtPrueba.BackColor = System.Drawing.SystemColors.Control
    Me.EqtPrueba.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtPrueba.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtPrueba.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtPrueba.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtPrueba.Location = New System.Drawing.Point(8, 200)
    Me.EqtPrueba.Name = "EqtPrueba"
    Me.EqtPrueba.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtPrueba.Size = New System.Drawing.Size(305, 41)
    Me.EqtPrueba.TabIndex = 13
    Me.EqtPrueba.Text = "Puede evaluar gratis Gestion con todas las funciones habilitadas en ""estado Profe" & _
        "sional modo de prueba"" por un 1 mes."
    '
    'EqtNota
    '
    Me.EqtNota.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtNota.BackColor = System.Drawing.SystemColors.Control
    Me.EqtNota.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtNota.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtNota.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtNota.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtNota.Location = New System.Drawing.Point(8, 144)
    Me.EqtNota.Name = "EqtNota"
    Me.EqtNota.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtNota.Size = New System.Drawing.Size(305, 32)
    Me.EqtNota.TabIndex = 7
    Me.EqtNota.Text = "Puede adquirir el ""estado Profesional"" del software enviando un e-mail a info@mun" & _
        "dotec.com.ar con el ""Código de estado""."
    '
    'EqtClave
    '
    Me.EqtClave.AutoSize = True
    Me.EqtClave.BackColor = System.Drawing.SystemColors.Control
    Me.EqtClave.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtClave.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtClave.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtClave.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtClave.Location = New System.Drawing.Point(16, 104)
    Me.EqtClave.Name = "EqtClave"
    Me.EqtClave.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtClave.Size = New System.Drawing.Size(99, 14)
    Me.EqtClave.TabIndex = 6
    Me.EqtClave.Text = """Clave de estado"" :"
    '
    'EqtCodigo
    '
    Me.EqtCodigo.AutoSize = True
    Me.EqtCodigo.BackColor = System.Drawing.SystemColors.Control
    Me.EqtCodigo.Cursor = System.Windows.Forms.Cursors.Default
    Me.EqtCodigo.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtCodigo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.EqtCodigo.ForeColor = System.Drawing.SystemColors.ControlText
    Me.EqtCodigo.Location = New System.Drawing.Point(16, 64)
    Me.EqtCodigo.Name = "EqtCodigo"
    Me.EqtCodigo.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.EqtCodigo.Size = New System.Drawing.Size(105, 14)
    Me.EqtCodigo.TabIndex = 4
    Me.EqtCodigo.Text = """Código de estado"" :"
    '
    'BtnRegistrar
    '
    Me.BtnRegistrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnRegistrar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnRegistrar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnRegistrar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnRegistrar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnRegistrar.Location = New System.Drawing.Point(344, 48)
    Me.BtnRegistrar.Name = "BtnRegistrar"
    Me.BtnRegistrar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnRegistrar.Size = New System.Drawing.Size(97, 25)
    Me.BtnRegistrar.TabIndex = 2
    Me.BtnRegistrar.Text = "&Aceptar"
    Me.BtnRegistrar.UseVisualStyleBackColor = False
    '
    'Image3
    '
    Me.Image3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Image3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Image3.Location = New System.Drawing.Point(376, 8)
    Me.Image3.Name = "Image3"
    Me.Image3.Size = New System.Drawing.Size(32, 32)
    Me.Image3.TabIndex = 17
    Me.Image3.TabStop = False
    '
    'BotonCerrar
    '
    Me.BotonCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BotonCerrar.BackColor = System.Drawing.SystemColors.Control
    Me.BotonCerrar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BotonCerrar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BotonCerrar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BotonCerrar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BotonCerrar.Location = New System.Drawing.Point(344, 130)
    Me.BotonCerrar.Name = "BotonCerrar"
    Me.BotonCerrar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BotonCerrar.Size = New System.Drawing.Size(97, 25)
    Me.BotonCerrar.TabIndex = 18
    Me.BotonCerrar.Text = "&Cerrar formulario"
    Me.BotonCerrar.UseVisualStyleBackColor = False
    '
    'Image1
    '
    Me.Image1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Image1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Image1.Location = New System.Drawing.Point(376, 90)
    Me.Image1.Name = "Image1"
    Me.Image1.Size = New System.Drawing.Size(32, 32)
    Me.Image1.TabIndex = 19
    Me.Image1.TabStop = False
    '
    'NActivacion
    '
    Me.AcceptButton = Me.BtnRegistrar
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(456, 294)
    Me.Controls.Add(Me.BotonCerrar)
    Me.Controls.Add(Me.Image1)
    Me.Controls.Add(Me.DisDato)
    Me.Controls.Add(Me.BtnRegistrar)
    Me.Controls.Add(Me.Image3)
    Me.MaximizeBox = False
    Me.Name = "NActivacion"
    Me.Text = "Activación software Gestion"
    Me.DisDato.ResumeLayout(False)
    Me.DisDato.PerformLayout()
    CType(Me.Image3, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Image1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)

  End Sub

#End Region

  Private Sub NActivacion_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(19).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub NEstado_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    Try
      SubIconVentana(Me, "argentina")
      SubIconRegistrar(Image3)
      SubIconSalir(Image1)
      ' código
      SubAbrirTblBDGral("SELECT * FROM VEmpresa")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      ' Indicar cual es la empres raiz
      EqtEmpresaRaiz.Text = "Empresa raíz con datos definitivos : " & FTblGral("NombreEmpresa").ToString
      TexCodigo.Text = FnCalculoCodigo(FTblGral)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Function FnCalculoCodigo(ByVal FEmpresa As DataRow) As String
    Dim ValorAleatorioVerificar As Single
    Dim ValorAleatorioVerificado As Single
    '' inicialización de variables
    'Randomize((VB.Timer()))
    'VBMath.Randomize()
    'VBMath.Randomize(DateTime.Now.Millisecond)

    ValorAleatorioVerificar = CSng(System.Math.Sqrt(Val(FEmpresa("DocEmpleado").ToString) - 315))
    If ValorAleatorioVerificar.ToString.Length < 4 Then
      Select Case ValorAleatorioVerificar.ToString.Length
        Case 3
          ValorAleatorioVerificado = CSng(ValorAleatorioVerificar.ToString & "2")
        Case 2
          ValorAleatorioVerificado = CSng(ValorAleatorioVerificar.ToString & "12")
        Case 1
          ValorAleatorioVerificado = CSng(ValorAleatorioVerificar.ToString & "220")
      End Select
    Else
      ValorAleatorioVerificado = ValorAleatorioVerificar
    End If

    Select Case Rnd()
      Case Is < 0.25
        'FnCalculoCodigo = Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & Trim(Str(System.Math.Sqrt(Val(FEmpresa("DocEmpleado").ToString) - 315))) & Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & "1"
        FnCalculoCodigo = Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & Trim(Str(ValorAleatorioVerificado)) & Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & "1"
      Case 0.25 To 0.5
        'FnCalculoCodigo = Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & Trim(Str(System.Math.Sqrt(Val(FEmpresa("DocEmpleado").ToString) - 315))) & Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & "2"
        FnCalculoCodigo = Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & Trim(Str(ValorAleatorioVerificado)) & Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & "2"
      Case 0.5 To 0.75
        'FnCalculoCodigo = Trim(Str(System.Math.Sqrt(Val(FEmpresa("DocEmpleado").ToString) - 315))) & Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & "3"
        FnCalculoCodigo = Trim(Str(ValorAleatorioVerificado)) & Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & "3"
        ' ATENCION: SIN "ELSE" PODRIA NO TENER VALOR
        'Case 0.75 To 1
      Case Else
        'FnCalculoCodigo = Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & Trim(Str(System.Math.Sqrt(Val(FEmpresa("DocEmpleado").ToString) - 315))) & "4"
        FnCalculoCodigo = Trim(Str(Len(FEmpresa("NombreEmpresa").ToString) + 13)) & Mid(FEmpresa("ValorDocumento1").ToString, 7, 2) & Trim(Str(ValorAleatorioVerificado)) & "4"
    End Select

  End Function

  Private Sub NEstado_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub BtnRegistrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRegistrar.Click
    Try
      ' Saber si hay una empresa seleccionada
      If TexVersion.Text = "" Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        SubAbrirTblBDGral("SELECT * FROM VEmpresa")
        ' Cartel de Atención
        If MessageBox.Show("ATENCION: Los datos que se modificarán en la base de datos pueden modificar el funcionamiento del software. ¿Desea continuar?", CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          ' Registrar el valor ingresado
          Dim FTblGral As DataRow = TTblGral.Rows(0)
          ' ATENCION: NO VA CAMBIO COMA POR PUNTO PORQUE ES SIN DECIMALES
          FTblGral("DocEmpleador") = Val(TexVersion.Text) + 1436258
          ' datos a base
          BDTblGral.Update(TTblGral)
          TTblGral.AcceptChanges()
          MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Verificar Estado nuevo
          SubDeterminarEstado(TTblGral)
          If EstadoPrograma = Profesional And Not Evaluacion Then
            ' Deshabilitar menú Estado
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(19).Enabled = False
          Else
            ' Habilitar menú Estado
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(19).Enabled = True
          End If
          ' Comunicar estado
          If Evaluacion Then
            MessageBox.Show(CmtEstado & """" & EstadoPrograma & """" & CmtModoPrueba, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          Else
            MessageBox.Show(CmtEstado & """" & EstadoPrograma & """", CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub VnlEmailMundoTec_LinkClicked(sender As Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles VnlEmailMundoTec.LinkClicked
    Try
      SubAbrirTblBDGral("SELECT * FROM VEmpresa")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      Process.Start(CmtMailto & VnlEmailMundoTec.Text & "?subject=Activar software Gestion&body=""Código estado"" : " & FnCalculoCodigo(FTblGral))
    Catch ex As Exception
      MsgBox(CmtEnlazarEmailError & vbCrLf & vbCrLf & ex.Message, MsgBoxStyle.Critical)
    End Try
  End Sub

  Private Sub BotonCerrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonCerrar.Click
    Close()
  End Sub

End Class
