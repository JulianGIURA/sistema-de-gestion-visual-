Public Class NImpositiva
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
    Friend WithEvents DisImpositiva As System.Windows.Forms.GroupBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtImpositiva As System.Windows.Forms.Label
    Friend WithEvents CmbImpositiva As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents EqtNombreCorto As System.Windows.Forms.Label
    Friend WithEvents TexNombreCorto As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.DisImpositiva = New System.Windows.Forms.GroupBox
        Me.EqtNombreCorto = New System.Windows.Forms.Label
        Me.TexNombreCorto = New System.Windows.Forms.TextBox
        Me.EqtNombre = New System.Windows.Forms.Label
        Me.TexNombre = New System.Windows.Forms.TextBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtImpositiva = New System.Windows.Forms.Label
        Me.CmbImpositiva = New System.Windows.Forms.ComboBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.DisImpositiva.SuspendLayout()
        Me.SuspendLayout()
        '
        'DisImpositiva
        '
        Me.DisImpositiva.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisImpositiva.Controls.Add(Me.EqtNombreCorto)
        Me.DisImpositiva.Controls.Add(Me.TexNombreCorto)
        Me.DisImpositiva.Controls.Add(Me.EqtNombre)
        Me.DisImpositiva.Controls.Add(Me.TexNombre)
        Me.DisImpositiva.Controls.Add(Me.EqtObervacion)
        Me.DisImpositiva.Controls.Add(Me.TexObservacion)
        Me.DisImpositiva.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpositiva.Location = New System.Drawing.Point(16, 48)
        Me.DisImpositiva.Name = "DisImpositiva"
        Me.DisImpositiva.Size = New System.Drawing.Size(408, 304)
        Me.DisImpositiva.TabIndex = 197
        Me.DisImpositiva.TabStop = False
        Me.DisImpositiva.Text = "Condición impositiva activa"
        '
        'EqtNombreCorto
        '
        Me.EqtNombreCorto.AutoSize = True
        Me.EqtNombreCorto.Location = New System.Drawing.Point(24, 128)
        Me.EqtNombreCorto.Name = "EqtNombreCorto"
        Me.EqtNombreCorto.Size = New System.Drawing.Size(98, 16)
        Me.EqtNombreCorto.TabIndex = 105
        Me.EqtNombreCorto.Text = "Nombre corto (R) :"
        '
        'TexNombreCorto
        '
        Me.TexNombreCorto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombreCorto.Location = New System.Drawing.Point(160, 128)
        Me.TexNombreCorto.MaxLength = 7
        Me.TexNombreCorto.Name = "TexNombreCorto"
        Me.TexNombreCorto.Size = New System.Drawing.Size(112, 20)
        Me.TexNombreCorto.TabIndex = 104
        Me.TexNombreCorto.Text = ""
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(24, 80)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(123, 16)
        Me.EqtNombre.TabIndex = 103
        Me.EqtNombre.Text = "Nombre impositiva (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(160, 80)
        Me.TexNombre.MaxLength = 150
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.Size = New System.Drawing.Size(224, 20)
        Me.TexNombre.TabIndex = 1
        Me.TexNombre.Text = ""
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 224)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 101
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 240)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(376, 20)
        Me.TexObservacion.TabIndex = 2
        Me.TexObservacion.Text = ""
        '
        'EqtImpositiva
        '
        Me.EqtImpositiva.AutoSize = True
        Me.EqtImpositiva.Location = New System.Drawing.Point(16, 16)
        Me.EqtImpositiva.Name = "EqtImpositiva"
        Me.EqtImpositiva.Size = New System.Drawing.Size(113, 16)
        Me.EqtImpositiva.TabIndex = 196
        Me.EqtImpositiva.Text = "Selección impositiva :"
        '
        'CmbImpositiva
        '
        Me.CmbImpositiva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpositiva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpositiva.Location = New System.Drawing.Point(160, 16)
        Me.CmbImpositiva.Name = "CmbImpositiva"
        Me.CmbImpositiva.Size = New System.Drawing.Size(264, 21)
        Me.CmbImpositiva.Sorted = True
        Me.CmbImpositiva.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 368)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(117, 16)
        Me.EqtUsuario.TabIndex = 194
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(144, 368)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(264, 20)
        Me.TexUsuario.TabIndex = 193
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
        Me.BtnEliminar.Location = New System.Drawing.Point(440, 248)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(104, 24)
        Me.BtnEliminar.TabIndex = 5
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
        Me.BtnNuevo.Location = New System.Drawing.Point(440, 168)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(104, 24)
        Me.BtnNuevo.TabIndex = 4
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
        Me.BtnModificar.Location = New System.Drawing.Point(440, 48)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
        Me.BtnModificar.TabIndex = 3
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(480, 208)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 190
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(480, 128)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 191
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(480, 8)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 192
        Me.Imagen1.TabStop = False
        '
        'NImpositiva
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(560, 398)
        Me.Controls.Add(Me.DisImpositiva)
        Me.Controls.Add(Me.EqtImpositiva)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbImpositiva)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NImpositiva"
        Me.Text = "Nuevo/Modificar/Eliminar condición impositiva"
        Me.DisImpositiva.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionImpositiva As String
  Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean

  Private Sub NImpositiva_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
        e.Cancel = True
        Exit Sub
      End If
    End If
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(11).MenuItems(1).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    frmNCliente.BtnImpositivaRapido.Enabled = True
  End Sub

  Private Sub NImpositiva_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "27002")
    SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
    ' Manejo de datos combinada
    CambioInterno = False
    SeleccionImpositiva = ""
  End Sub

  Private Sub NImpositiva_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VCondicionImpositiva ORDER BY NombreCondicionImpositiva")
      ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
      '' Limpiar controles
      'SubLimpiarTex()
      ' combinada impositiva
      CmbImpositiva.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbImpositiva.Items.Add(FTbl("NombreCondicionImpositiva").ToString)
      Next
      If SeleccionImpositiva <> "" Then
        CambioInterno = True
        CmbImpositiva.Text = SeleccionImpositiva
        CambioInterno = False
      End If
      ' inicialización
      DatosNoGuardados = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbImpositiva_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbImpositiva.SelectedIndexChanged
    Dim Continuar As Boolean = True
    Try
      ' En caso de no ser nulo, pasar valores a pantalla
      If CmbImpositiva.Text <> "" And Not CambioInterno Then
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
          SubAbrirTblBD("SELECT * FROM VCondicionImpositiva WHERE NombreCondicionImpositiva = '" & CmbImpositiva.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' valores a pantalla
          TexNombre.Text = FTbl("NombreCondicionImpositiva").ToString
          TexNombreCorto.Text = FTbl("NombreCorto").ToString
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
      If CmbImpositiva.Text = "" Then
        BtnModificar.Enabled = False
        BtnEliminar.Enabled = False
      Else
        BtnModificar.Enabled = True
        BtnEliminar.Enabled = True
      End If
      ' Indicar selección
      SeleccionImpositiva = CmbImpositiva.Text
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.DisImpositiva.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    TexUsuario.Text = ""
  End Sub

  Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
      If CmbImpositiva.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "de la condición impositiva " & StrConv(CmbImpositiva.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VCondicionImpositiva WHERE NombreCondicionImpositiva = '" & CmbImpositiva.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar registro en pantalla
          SubLimpiarTex()
          ' Borrar el banco en la combinada
          CmbImpositiva.Items.Remove(CmbImpositiva.Text)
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
      ' Si la combinada de seleccion de impositivo no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      ' Saber también si está configurado preguntar
      If CmbImpositiva.Text <> "" And PreguntarCrearModificar Then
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
        SubAbrirTblBD("SELECT * FROM VCondicionImpositiva")
        Dim FNTbl As DataRow = TTbl.NewRow()
        FNTbl("NombreCondicionImpositiva") = TexNombre.Text
        FNTbl("NombreCorto") = TexNombreCorto.Text
        FNTbl("Observacion") = TexObservacion.Text
        FNTbl("Usuario") = UsuarioActual
        ' nueva fila a la tabla
        TTbl.Rows.Add(FNTbl)
        ' datos en la base
        BDTbl.Update(TTbl)
        TTbl.AcceptChanges()
        MessageBox.Show(CmtCreado, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        ' Ingresar valor a combinada
        CmbImpositiva.Items.Add(TexNombre.Text)
        ' Cambiar el nombre
        CambioInterno = True
        CmbImpositiva.Text = TexNombre.Text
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
      If CmbImpositiva.Text = "" Then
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
          ' Abrir tabla
          SubAbrirTblBD("SELECT * FROM VCondicionImpositiva WHERE NombreCondicionImpositiva = '" & CmbImpositiva.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Registrar las modificaciones
          FTbl("NombreCondicionImpositiva") = TexNombre.Text
          FTbl("NombreCorto") = TexNombreCorto.Text
          FTbl("Observacion") = TexObservacion.Text
          FTbl("Usuario") = UsuarioActual
          ' datos a base
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Indicar que fue con éxito
          MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Saber si se modificó la clave primaria
          If TexNombre.Text <> CmbImpositiva.Text Then
            ' Cambió el nombre
            ' Modificar la lista y seleccionar el nuevo
            CambioInterno = True
            With CmbImpositiva
              .Items.Add(TexNombre.Text)
              .Items.Remove(.Text)
              .Text = TexNombre.Text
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

  Private Sub CmbImpositiva_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbImpositiva.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub NImpositiva_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

End Class
