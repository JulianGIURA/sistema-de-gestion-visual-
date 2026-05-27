Public Class NFamilia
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
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtFamilia As System.Windows.Forms.Label
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents DisFamilia As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtCoeficiente As System.Windows.Forms.Label
    Friend WithEvents TexCoeficiente As System.Windows.Forms.TextBox
    Friend WithEvents EqtProductoHijo As System.Windows.Forms.Label
    Friend WithEvents CmbProductoHijo As System.Windows.Forms.ComboBox
    Friend WithEvents EqtProductoMadre As System.Windows.Forms.Label
    Friend WithEvents CmbProductoMadre As System.Windows.Forms.ComboBox
    Friend WithEvents EqtSeleccionFamilia As System.Windows.Forms.Label
    Friend WithEvents CmbSeleccionFamilia As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtFamilia = New System.Windows.Forms.Label
        Me.DisFamilia = New System.Windows.Forms.GroupBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtCoeficiente = New System.Windows.Forms.Label
        Me.TexCoeficiente = New System.Windows.Forms.TextBox
        Me.EqtProductoHijo = New System.Windows.Forms.Label
        Me.CmbProductoHijo = New System.Windows.Forms.ComboBox
        Me.EqtProductoMadre = New System.Windows.Forms.Label
        Me.CmbProductoMadre = New System.Windows.Forms.ComboBox
        Me.EqtSeleccionFamilia = New System.Windows.Forms.Label
        Me.CmbSeleccionFamilia = New System.Windows.Forms.ComboBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.DisComentario.SuspendLayout()
        Me.DisFamilia.SuspendLayout()
        Me.SuspendLayout()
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
        Me.BtnEliminar.Location = New System.Drawing.Point(488, 224)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(104, 24)
        Me.BtnEliminar.TabIndex = 7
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
        Me.BtnNuevo.Location = New System.Drawing.Point(488, 144)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(104, 24)
        Me.BtnNuevo.TabIndex = 6
        Me.BtnNuevo.Text = "&Alta de datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(528, 184)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 87
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(528, 104)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 88
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(528, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 89
        Me.Imagen1.TabStop = False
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
        Me.BtnModificar.TabIndex = 5
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtFamilia)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(24, 224)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(440, 128)
        Me.DisComentario.TabIndex = 97
        Me.DisComentario.TabStop = False
        '
        'EqtFamilia
        '
        Me.EqtFamilia.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtFamilia.Location = New System.Drawing.Point(16, 24)
        Me.EqtFamilia.Name = "EqtFamilia"
        Me.EqtFamilia.Size = New System.Drawing.Size(416, 96)
        Me.EqtFamilia.TabIndex = 0
        Me.EqtFamilia.Text = "Cuando un producto esté formado por el conjunto de mas productos, pueden crearse " & _
        "familias de productos. Donde el producto final es el madre, y los componentes so" & _
        "n los hijos. El coeficiente de uso indica la cantidad de producto componente que" & _
        " es utilizado para construir el producto final. Cuando se genera una salida/entr" & _
        "ada de existencia se cuentan el producto madre según cantidad, y los productos h" & _
        "ijos según coeficiente, si la opción llevar existencia está activada en el madre" & _
        " y en cada uno de los productos."
        '
        'DisFamilia
        '
        Me.DisFamilia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisFamilia.Controls.Add(Me.EqtObervacion)
        Me.DisFamilia.Controls.Add(Me.TexObservacion)
        Me.DisFamilia.Controls.Add(Me.EqtCoeficiente)
        Me.DisFamilia.Controls.Add(Me.TexCoeficiente)
        Me.DisFamilia.Controls.Add(Me.EqtProductoHijo)
        Me.DisFamilia.Controls.Add(Me.CmbProductoHijo)
        Me.DisFamilia.Controls.Add(Me.EqtProductoMadre)
        Me.DisFamilia.Controls.Add(Me.CmbProductoMadre)
        Me.DisFamilia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisFamilia.Location = New System.Drawing.Point(24, 48)
        Me.DisFamilia.Name = "DisFamilia"
        Me.DisFamilia.Size = New System.Drawing.Size(440, 160)
        Me.DisFamilia.TabIndex = 98
        Me.DisFamilia.TabStop = False
        Me.DisFamilia.Text = "Familia activa"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(8, 118)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 192
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(152, 120)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(272, 20)
        Me.TexObservacion.TabIndex = 4
        Me.TexObservacion.Text = ""
        '
        'EqtCoeficiente
        '
        Me.EqtCoeficiente.AutoSize = True
        Me.EqtCoeficiente.Location = New System.Drawing.Point(8, 86)
        Me.EqtCoeficiente.Name = "EqtCoeficiente"
        Me.EqtCoeficiente.Size = New System.Drawing.Size(104, 16)
        Me.EqtCoeficiente.TabIndex = 188
        Me.EqtCoeficiente.Text = "Coeficiente de uso :"
        '
        'TexCoeficiente
        '
        Me.TexCoeficiente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCoeficiente.Location = New System.Drawing.Point(152, 88)
        Me.TexCoeficiente.Name = "TexCoeficiente"
        Me.TexCoeficiente.Size = New System.Drawing.Size(120, 20)
        Me.TexCoeficiente.TabIndex = 3
        Me.TexCoeficiente.Text = ""
        Me.TexCoeficiente.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtProductoHijo
        '
        Me.EqtProductoHijo.AutoSize = True
        Me.EqtProductoHijo.Location = New System.Drawing.Point(8, 54)
        Me.EqtProductoHijo.Name = "EqtProductoHijo"
        Me.EqtProductoHijo.Size = New System.Drawing.Size(127, 16)
        Me.EqtProductoHijo.TabIndex = 186
        Me.EqtProductoHijo.Text = "Selección producto hijo :"
        '
        'CmbProductoHijo
        '
        Me.CmbProductoHijo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProductoHijo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProductoHijo.ItemHeight = 13
        Me.CmbProductoHijo.Items.AddRange(New Object() {"Lo usual es producido"})
        Me.CmbProductoHijo.Location = New System.Drawing.Point(152, 56)
        Me.CmbProductoHijo.Name = "CmbProductoHijo"
        Me.CmbProductoHijo.Size = New System.Drawing.Size(272, 21)
        Me.CmbProductoHijo.TabIndex = 2
        '
        'EqtProductoMadre
        '
        Me.EqtProductoMadre.AutoSize = True
        Me.EqtProductoMadre.Location = New System.Drawing.Point(8, 22)
        Me.EqtProductoMadre.Name = "EqtProductoMadre"
        Me.EqtProductoMadre.Size = New System.Drawing.Size(142, 16)
        Me.EqtProductoMadre.TabIndex = 184
        Me.EqtProductoMadre.Text = "Selección producto madre :"
        '
        'CmbProductoMadre
        '
        Me.CmbProductoMadre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProductoMadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProductoMadre.ItemHeight = 13
        Me.CmbProductoMadre.Items.AddRange(New Object() {"Lo usual es producido"})
        Me.CmbProductoMadre.Location = New System.Drawing.Point(152, 24)
        Me.CmbProductoMadre.Name = "CmbProductoMadre"
        Me.CmbProductoMadre.Size = New System.Drawing.Size(272, 21)
        Me.CmbProductoMadre.TabIndex = 1
        '
        'EqtSeleccionFamilia
        '
        Me.EqtSeleccionFamilia.AutoSize = True
        Me.EqtSeleccionFamilia.Location = New System.Drawing.Point(24, 16)
        Me.EqtSeleccionFamilia.Name = "EqtSeleccionFamilia"
        Me.EqtSeleccionFamilia.Size = New System.Drawing.Size(96, 16)
        Me.EqtSeleccionFamilia.TabIndex = 186
        Me.EqtSeleccionFamilia.Text = "Selección familia :"
        '
        'CmbSeleccionFamilia
        '
        Me.CmbSeleccionFamilia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbSeleccionFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbSeleccionFamilia.ItemHeight = 13
        Me.CmbSeleccionFamilia.Items.AddRange(New Object() {"Lo usual es producido"})
        Me.CmbSeleccionFamilia.Location = New System.Drawing.Point(120, 16)
        Me.CmbSeleccionFamilia.Name = "CmbSeleccionFamilia"
        Me.CmbSeleccionFamilia.Size = New System.Drawing.Size(344, 21)
        Me.CmbSeleccionFamilia.Sorted = True
        Me.CmbSeleccionFamilia.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 360)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 192
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 360)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TexUsuario.TabIndex = 191
        Me.TexUsuario.Text = ""
        '
        'NFamilia
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(608, 390)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtSeleccionFamilia)
        Me.Controls.Add(Me.CmbSeleccionFamilia)
        Me.Controls.Add(Me.DisFamilia)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Name = "NFamilia"
        Me.Text = "Nueva/Modificar/Eliminar familia de productos"
        Me.DisComentario.ResumeLayout(False)
        Me.DisFamilia.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionFamilia As String
  Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean

  Private Sub NFamilia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Icono ventana
    SubIconVentana(Me, "GRAPH14")
    SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
    ' Manejo de datos combinada
    CambioInterno = False
    SeleccionFamilia = ""
  End Sub

  Private Sub NFamilia_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VProducto ORDER BY NombreProducto")
      SubAbrirTblBD2("SELECT * FROM VFamiliaProducto ORDER BY NombreProductoMadre, NombreProductoHijo")
      ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
      '' Limpiar controles
      'SubLimpiarTex()
      ' combinada familia
      CmbSeleccionFamilia.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        CmbSeleccionFamilia.Items.Add(FTbl2("NombreProductoMadre").ToString & Separador & FTbl2("NombreProductoHijo").ToString)
      Next
      ' combinada producto madre
      CmbProductoMadre.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbProductoMadre.Items.Add(FTbl("NombreProducto").ToString)
      Next
      ' combinada producto hijo
      CmbProductoHijo.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbProductoHijo.Items.Add(FTbl("NombreProducto").ToString)
      Next
      If SeleccionFamilia <> "" Then
        CambioInterno = True
        CmbSeleccionFamilia.Text = SeleccionFamilia
        CambioInterno = False
      End If
      ' inicialización
      DatosNoGuardados = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.DisFamilia.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    CmbProductoMadre.SelectedIndex = -1
    CmbProductoHijo.SelectedIndex = -1
    TexUsuario.Text = ""
  End Sub

  Private Sub NFamilia_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
        e.Cancel = True
      End If
    Else
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(7).Enabled = True
      CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End If
  End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
      If CmbSeleccionFamilia.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "de la familia " & StrConv(CmbSeleccionFamilia.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & CmbProductoMadre.Text & "' AND NombreProductoHijo = '" & CmbProductoHijo.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar registro en pantalla
          SubLimpiarTex()
          ' Borrar el banco en la combinada
          CmbSeleccionFamilia.Items.Remove(CmbSeleccionFamilia.Text)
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

  Private Sub CmbSeleccionFamilia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbSeleccionFamilia.SelectedIndexChanged
    Dim Continuar As Boolean
    Try
      ' En caso de no ser nulo, pasar valores a pantalla
      If CmbSeleccionFamilia.Text <> "" And Not CambioInterno Then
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
          SubAbrirTblBD("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & CmbSeleccionFamilia.Text.Substring(0, CmbSeleccionFamilia.Text.LastIndexOf(Separador)) & "' AND NombreProductoHijo = '" & CmbSeleccionFamilia.Text.Substring(CmbSeleccionFamilia.Text.LastIndexOf(Separador) + 3, CmbSeleccionFamilia.Text.Length - CmbSeleccionFamilia.Text.LastIndexOf(Separador) - 3) & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' valores a pantalla
          CmbProductoMadre.Text = FTbl("NombreProductoMadre").ToString
          CmbProductoHijo.Text = FTbl("NombreProductoHijo").ToString
          TexCoeficiente.Text = FTbl("Coeficiente").ToString
          TexObservacion.Text = FTbl("Observacion").ToString
          TexUsuario.Text = FTbl("Usuario").ToString
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
          ' Llevar foco a caja de texto
          CmbProductoMadre.Focus()
          Cursor = Cursors.Default
        End If
      End If
      ' Activar botón modificar en caso de haber algo seleccionado
      If CmbSeleccionFamilia.Text = "" Then
        BtnModificar.Enabled = False
        BtnEliminar.Enabled = False
      Else
        BtnModificar.Enabled = True
        BtnEliminar.Enabled = True
      End If
      ' Indicar selección
      SeleccionFamilia = CmbSeleccionFamilia.Text
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
    Dim Continuar As Boolean = True
    ' Si la combinada de seleccion de familia no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
    ' Saber también si está configurado preguntar
    Try
      If CmbSeleccionFamilia.Text <> "" And PreguntarCrearModificar Then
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
        SubAbrirTblBD("SELECT * FROM VFamiliaProducto")
        Dim FNTbl As DataRow = TTbl.NewRow()
        FNTbl("NombreProductoMadre") = CmbProductoMadre.Text
        FNTbl("NombreProductoHijo") = CmbProductoHijo.Text
        FNTbl("Coeficiente") = TexCoeficiente.Text
        FNTbl("Observacion") = TexObservacion.Text
        FNTbl("Usuario") = UsuarioActual
        ' nueva fila a la tabla
        TTbl.Rows.Add(FNTbl)
        BDTbl.Update(TTbl)
        TTbl.AcceptChanges()
        MessageBox.Show(CmtCreado, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        ' Ingresar valor a combinada
        CmbSeleccionFamilia.Items.Add(CmbProductoMadre.Text & Separador & CmbProductoHijo.Text)
        ' Cambiar el nombre
        CambioInterno = True
        CmbSeleccionFamilia.Text = CmbProductoMadre.Text & Separador & CmbProductoHijo.Text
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
      If CmbSeleccionFamilia.Text = "" Then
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
          SubAbrirTblBD("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & CmbSeleccionFamilia.Text.Substring(0, CmbSeleccionFamilia.Text.LastIndexOf(Separador)) & "' AND NombreProductoHijo = '" & CmbSeleccionFamilia.Text.Substring(CmbSeleccionFamilia.Text.LastIndexOf(Separador) + 3, CmbSeleccionFamilia.Text.Length - CmbSeleccionFamilia.Text.LastIndexOf(Separador) - 3) & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Registrar las modificaciones
          FTbl("NombreProductoMadre") = CmbProductoMadre.Text
          FTbl("NombreProductoHijo") = CmbProductoHijo.Text
          FTbl("Coeficiente") = TexCoeficiente.Text
          FTbl("Observacion") = TexObservacion.Text
          FTbl("Usuario") = UsuarioActual
          ' datos a base
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Indicar éxito
          MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
          ' Saber si se modificó la clave primaria
          If CmbProductoMadre.Text & Separador & CmbProductoHijo.Text <> CmbSeleccionFamilia.Text Then
            ' Cambió el nombre
            ' Modificar la lista y seleccionar el nuevo
            CambioInterno = True
            With CmbSeleccionFamilia
              .Items.Add(CmbProductoMadre.Text & Separador & CmbProductoHijo.Text)
              .Items.Remove(.Text)
              .Text = CmbProductoMadre.Text & Separador & CmbProductoHijo.Text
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

  Private Sub CmbSeleccionFamilia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbSeleccionFamilia.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub NFamilia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub TexCoeficiente_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexCoeficiente.KeyPress
    SubCondicionNumeroReal(TexCoeficiente, e.KeyChar)
  End Sub

  Private Sub TexObservacion_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexCoeficiente_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TexCoeficiente.TextChanged
    DatosNoGuardados = True
  End Sub

End Class
