Public Class NImpuesto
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
    Friend WithEvents CmbImpuesto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents DisImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtValor As System.Windows.Forms.Label
    Friend WithEvents TexValor As System.Windows.Forms.TextBox
    Friend WithEvents OpnPorcentual As System.Windows.Forms.RadioButton
    Friend WithEvents OpnAbsoluto As System.Windows.Forms.RadioButton
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtDisValor As System.Windows.Forms.Label
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.CmbImpuesto = New System.Windows.Forms.ComboBox
        Me.EqtImpuesto = New System.Windows.Forms.Label
        Me.DisImpuesto = New System.Windows.Forms.GroupBox
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtValor = New System.Windows.Forms.Label
        Me.TexValor = New System.Windows.Forms.TextBox
        Me.DisValorImpuesto = New System.Windows.Forms.GroupBox
        Me.EqtDisValor = New System.Windows.Forms.Label
        Me.OpnPorcentual = New System.Windows.Forms.RadioButton
        Me.OpnAbsoluto = New System.Windows.Forms.RadioButton
        Me.EqtNombre = New System.Windows.Forms.Label
        Me.TexNombre = New System.Windows.Forms.TextBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.DisImpuesto.SuspendLayout()
        Me.DisValorImpuesto.SuspendLayout()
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
        Me.BtnEliminar.Location = New System.Drawing.Point(416, 240)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(104, 25)
        Me.BtnEliminar.TabIndex = 8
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
        Me.BtnNuevo.Location = New System.Drawing.Point(416, 160)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(104, 25)
        Me.BtnNuevo.TabIndex = 7
        Me.BtnNuevo.Text = "&Alta de datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(448, 200)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(33, 33)
        Me.Imagen4.TabIndex = 64
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(456, 120)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 65
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(456, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 66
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
        Me.BtnModificar.Location = New System.Drawing.Point(416, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
        Me.BtnModificar.TabIndex = 6
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'CmbImpuesto
        '
        Me.CmbImpuesto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpuesto.Location = New System.Drawing.Point(136, 24)
        Me.CmbImpuesto.Name = "CmbImpuesto"
        Me.CmbImpuesto.Size = New System.Drawing.Size(264, 21)
        Me.CmbImpuesto.Sorted = True
        Me.CmbImpuesto.TabIndex = 0
        '
        'EqtImpuesto
        '
        Me.EqtImpuesto.AutoSize = True
        Me.EqtImpuesto.Location = New System.Drawing.Point(16, 24)
        Me.EqtImpuesto.Name = "EqtImpuesto"
        Me.EqtImpuesto.Size = New System.Drawing.Size(109, 16)
        Me.EqtImpuesto.TabIndex = 75
        Me.EqtImpuesto.Text = "Selección impuesto :"
        '
        'DisImpuesto
        '
        Me.DisImpuesto.Controls.Add(Me.EqtObervacion)
        Me.DisImpuesto.Controls.Add(Me.TexObservacion)
        Me.DisImpuesto.Controls.Add(Me.EqtValor)
        Me.DisImpuesto.Controls.Add(Me.TexValor)
        Me.DisImpuesto.Controls.Add(Me.DisValorImpuesto)
        Me.DisImpuesto.Controls.Add(Me.EqtNombre)
        Me.DisImpuesto.Controls.Add(Me.TexNombre)
        Me.DisImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpuesto.Location = New System.Drawing.Point(16, 64)
        Me.DisImpuesto.Name = "DisImpuesto"
        Me.DisImpuesto.Size = New System.Drawing.Size(384, 256)
        Me.DisImpuesto.TabIndex = 76
        Me.DisImpuesto.TabStop = False
        Me.DisImpuesto.Text = "Impuesto activo"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 208)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 80
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 224)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(344, 20)
        Me.TexObservacion.TabIndex = 5
        Me.TexObservacion.Text = ""
        '
        'EqtValor
        '
        Me.EqtValor.AutoSize = True
        Me.EqtValor.Location = New System.Drawing.Point(16, 168)
        Me.EqtValor.Name = "EqtValor"
        Me.EqtValor.Size = New System.Drawing.Size(105, 16)
        Me.EqtValor.TabIndex = 78
        Me.EqtValor.Text = "Valor impuesto (R) :"
        '
        'TexValor
        '
        Me.TexValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValor.Location = New System.Drawing.Point(144, 168)
        Me.TexValor.Name = "TexValor"
        Me.TexValor.Size = New System.Drawing.Size(128, 20)
        Me.TexValor.TabIndex = 4
        Me.TexValor.Text = ""
        '
        'DisValorImpuesto
        '
        Me.DisValorImpuesto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValorImpuesto.Controls.Add(Me.EqtDisValor)
        Me.DisValorImpuesto.Controls.Add(Me.OpnPorcentual)
        Me.DisValorImpuesto.Controls.Add(Me.OpnAbsoluto)
        Me.DisValorImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValorImpuesto.Location = New System.Drawing.Point(128, 72)
        Me.DisValorImpuesto.Name = "DisValorImpuesto"
        Me.DisValorImpuesto.Size = New System.Drawing.Size(144, 72)
        Me.DisValorImpuesto.TabIndex = 76
        Me.DisValorImpuesto.TabStop = False
        '
        'EqtDisValor
        '
        Me.EqtDisValor.AutoSize = True
        Me.EqtDisValor.ForeColor = System.Drawing.SystemColors.ActiveCaption
        Me.EqtDisValor.Location = New System.Drawing.Point(8, 0)
        Me.EqtDisValor.Name = "EqtDisValor"
        Me.EqtDisValor.Size = New System.Drawing.Size(103, 16)
        Me.EqtDisValor.TabIndex = 2
        Me.EqtDisValor.Text = "Tipo valor impuesto"
        '
        'OpnPorcentual
        '
        Me.OpnPorcentual.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpnPorcentual.Checked = True
        Me.OpnPorcentual.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnPorcentual.Location = New System.Drawing.Point(16, 48)
        Me.OpnPorcentual.Name = "OpnPorcentual"
        Me.OpnPorcentual.Size = New System.Drawing.Size(120, 16)
        Me.OpnPorcentual.TabIndex = 3
        Me.OpnPorcentual.TabStop = True
        Me.OpnPorcentual.Text = "&Porcentual"
        '
        'OpnAbsoluto
        '
        Me.OpnAbsoluto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpnAbsoluto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnAbsoluto.Location = New System.Drawing.Point(16, 24)
        Me.OpnAbsoluto.Name = "OpnAbsoluto"
        Me.OpnAbsoluto.Size = New System.Drawing.Size(120, 16)
        Me.OpnAbsoluto.TabIndex = 2
        Me.OpnAbsoluto.Text = "&Absoluto"
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 32)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(118, 16)
        Me.EqtNombre.TabIndex = 75
        Me.EqtNombre.Text = "Nombre impuesto (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(144, 32)
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.Size = New System.Drawing.Size(216, 20)
        Me.TexNombre.TabIndex = 1
        Me.TexNombre.Text = ""
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 336)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 124
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(160, 336)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(216, 20)
        Me.TexUsuario.TabIndex = 123
        Me.TexUsuario.Text = ""
        '
        'NImpuesto
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(536, 382)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtImpuesto)
        Me.Controls.Add(Me.DisImpuesto)
        Me.Controls.Add(Me.CmbImpuesto)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NImpuesto"
        Me.Text = "Nuevo/Modficar/Eliminar impuesto"
        Me.DisImpuesto.ResumeLayout(False)
        Me.DisValorImpuesto.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionImpuesto As String
  Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean

  Private Sub NImpuesto_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    e.Cancel = True
    If DatosNoGuardados Then
      ' Hubo cambios y no se guardaron
      If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
        Exit Sub
      End If
    End If
    Me.Visible = False
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(8).MenuItems(1).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    frmNProducto.BtnImpuestoRapido.Enabled = True
    frmNComprobanteProducto.BtnImpuestoRapido.Enabled = True
    SubLimpiarTex()
  End Sub

  Private Sub NImpuesto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' inicializacion
    SubIconVentana(Me, "money")
    SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
    CambioInterno = False
    SeleccionImpuesto = ""
  End Sub

  Private Sub TexValor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexValor.KeyPress
    SubCondicionNumeroReal(TexValor, e.KeyChar)
  End Sub

  Private Sub NImpuesto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VImpuesto ORDER BY NombreImpuesto")
      ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
      '' Limpiar controles
      'SubLimpiarTex()
      ' combinada impuesto
      CmbImpuesto.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbImpuesto.Items.Add(FTbl("NombreImpuesto").ToString)
      Next
      If SeleccionImpuesto <> "" Then
        CambioInterno = True
        CmbImpuesto.Text = SeleccionImpuesto
        CambioInterno = False
      End If
      ' inicialización
      DatosNoGuardados = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbImpuesto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpuesto.SelectedIndexChanged
    Dim Continuar As Boolean = True
    Try
      ' En caso de no ser nulo, pasar valores a pantalla
      If CmbImpuesto.Text <> "" And Not CambioInterno Then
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
          ' Abrir tabla
          SubAbrirTblBD("SELECT * FROM VImpuesto WHERE NombreImpuesto = '" & CmbImpuesto.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' visualizar datos
          TexNombre.Text = FTbl("NombreImpuesto").ToString
          If CBool(FTbl("EsPorcentualNoAbsoluto").ToString) Then
            OpnPorcentual.Checked = True
          Else
            OpnAbsoluto.Checked = True
          End If
          TexValor.Text = FTbl("Valor").ToString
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
      If CmbImpuesto.Text = "" Then
        BtnModificar.Enabled = False
        BtnEliminar.Enabled = False
      Else
        BtnModificar.Enabled = True
        BtnEliminar.Enabled = True
      End If
      ' Indicar selección
      SeleccionImpuesto = CmbImpuesto.Text
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.DisImpuesto.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    OpnAbsoluto.Checked = False
    OpnPorcentual.Checked = False
    TexUsuario.Text = ""
  End Sub

  Private Sub TexValor_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexValor.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnAbsoluto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnAbsoluto.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub OpnPorcentual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnPorcentual.CheckedChanged
    DatosNoGuardados = True
  End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
      If CmbImpuesto.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      ElseIf CmbImpuesto.Text.Substring(0, 6) = "I.V.A." Then
        ' Los impuestos que tiene codificación no es posible borrar
        MessageBox.Show(CmtNoBorrarIVA, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "del impuesto " & StrConv(CmbImpuesto.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VImpuesto WHERE NombreImpuesto = '" & CmbImpuesto.Text & "'")
          ' Saber existencia de registro
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar registro en pantalla
          SubLimpiarTex()
          ' Borrar el banco en la combinada
          CmbImpuesto.Items.Remove(CmbImpuesto.Text)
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
      ' Si la combinada de seleccion de impuestos no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      ' Saber también si está configurado preguntar
      If CmbImpuesto.Text <> "" And PreguntarCrearModificar Then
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
        SubAbrirTblBD("SELECT * FROM VImpuesto")
        Dim FNTbl As DataRow = TTbl.NewRow()
        FNTbl("NombreImpuesto") = TexNombre.Text
        'If OpnPorcentual.Checked Then
        'FNTbl("EsPorcentualNoAbsoluto") = True
        'Else
        'FNTbl("EsPorcentualNoAbsoluto") = False
        'End If
        FNTbl("EsPorcentualNoAbsoluto") = OpnPorcentual.Checked
        FNTbl("Valor") = TexValor.Text
        FNTbl("Observacion") = TexObservacion.Text
        FNTbl("Usuario") = UsuarioActual
        ' nueva fila a la tabla
        TTbl.Rows.Add(FNTbl)
        BDTbl.Update(TTbl)
        TTbl.AcceptChanges()
        MessageBox.Show(CmtCreado, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        ' Ingresar valor a combinada
        CmbImpuesto.Items.Add(TexNombre.Text)
        ' Cambiar el nombre
        CambioInterno = True
        CmbImpuesto.Text = TexNombre.Text
        CambioInterno = False
        ' Deshabilitar la funcion no guardados
        DatosNoGuardados = False
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

    Private Sub BtnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificar.Click
        Dim Continuar As Boolean = True
        Try
            ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
            If CmbImpuesto.Text = "" Then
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
                    SubAbrirTblBD("SELECT * FROM VImpuesto WHERE NombreImpuesto = '" & CmbImpuesto.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Registrar las modificaciones
                    FTbl("NombreImpuesto") = TexNombre.Text
                    'If OpnPorcentual.Checked Then
                    'FTbl("EsPorcentualNoAbsoluto") = True
                    'Else
                    'FTbl("EsPorcentualNoAbsoluto") = False
                    'End If
                    FTbl("EsPorcentualNoAbsoluto") = OpnPorcentual.Checked
                    FTbl("Valor") = TexValor.Text
                    FTbl("Observacion") = TexObservacion.Text
                    FTbl("Usuario") = UsuarioActual
                    ' datos a base
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Indicar que fue con éxito
                    MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Saber si se modificó la clave primaria
                    If TexNombre.Text <> CmbImpuesto.Text Then
                        ' Cambió el nombre
                        ' Modificar la lista y seleccionar el nuevo
                        CambioInterno = True
                        With CmbImpuesto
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

    Private Sub CmbImpuesto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbImpuesto.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NImpuesto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
