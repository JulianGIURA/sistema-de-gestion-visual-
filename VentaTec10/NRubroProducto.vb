Public Class NRubroProducto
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
    Friend WithEvents EqtRubro As System.Windows.Forms.Label
    Friend WithEvents CmbRubro As System.Windows.Forms.ComboBox
    Friend WithEvents DisRubro As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObservacion As System.Windows.Forms.Label
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtRubro = New System.Windows.Forms.Label
        Me.CmbRubro = New System.Windows.Forms.ComboBox
        Me.DisRubro = New System.Windows.Forms.GroupBox
        Me.EqtObservacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtNombre = New System.Windows.Forms.Label
        Me.TexNombre = New System.Windows.Forms.TextBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.DisRubro.SuspendLayout()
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
        Me.BtnEliminar.Location = New System.Drawing.Point(440, 224)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(104, 25)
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
        Me.BtnNuevo.Location = New System.Drawing.Point(440, 144)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(104, 25)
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
        Me.BtnModificar.Location = New System.Drawing.Point(440, 56)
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
        Me.Imagen4.Location = New System.Drawing.Point(480, 184)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 33)
        Me.Imagen4.TabIndex = 113
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(480, 104)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 114
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(480, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 115
        Me.Imagen1.TabStop = False
        '
        'EqtRubro
        '
        Me.EqtRubro.AutoSize = True
        Me.EqtRubro.Location = New System.Drawing.Point(16, 16)
        Me.EqtRubro.Name = "EqtRubro"
        Me.EqtRubro.Size = New System.Drawing.Size(89, 16)
        Me.EqtRubro.TabIndex = 121
        Me.EqtRubro.Text = "Selección rubro :"
        '
        'CmbRubro
        '
        Me.CmbRubro.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbRubro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbRubro.Location = New System.Drawing.Point(152, 16)
        Me.CmbRubro.Name = "CmbRubro"
        Me.CmbRubro.Size = New System.Drawing.Size(264, 21)
        Me.CmbRubro.Sorted = True
        Me.CmbRubro.TabIndex = 0
        '
        'DisRubro
        '
        Me.DisRubro.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisRubro.Controls.Add(Me.EqtObservacion)
        Me.DisRubro.Controls.Add(Me.TexObservacion)
        Me.DisRubro.Controls.Add(Me.EqtNombre)
        Me.DisRubro.Controls.Add(Me.TexNombre)
        Me.DisRubro.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisRubro.Location = New System.Drawing.Point(16, 64)
        Me.DisRubro.Name = "DisRubro"
        Me.DisRubro.Size = New System.Drawing.Size(400, 232)
        Me.DisRubro.TabIndex = 122
        Me.DisRubro.TabStop = False
        Me.DisRubro.Text = "Rubro activo"
        '
        'EqtObservacion
        '
        Me.EqtObservacion.AutoSize = True
        Me.EqtObservacion.Location = New System.Drawing.Point(20, 96)
        Me.EqtObservacion.Name = "EqtObservacion"
        Me.EqtObservacion.Size = New System.Drawing.Size(74, 16)
        Me.EqtObservacion.TabIndex = 122
        Me.EqtObservacion.Text = "Observación :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(12, 112)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(376, 20)
        Me.TexObservacion.TabIndex = 2
        Me.TexObservacion.Text = ""
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(12, 56)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(99, 16)
        Me.EqtNombre.TabIndex = 120
        Me.EqtNombre.Text = "Nombre rubro (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(136, 56)
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.Size = New System.Drawing.Size(248, 20)
        Me.TexNombre.TabIndex = 1
        Me.TexNombre.Text = ""
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 312)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 128
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(152, 312)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(264, 20)
        Me.TexUsuario.TabIndex = 127
        Me.TexUsuario.Text = ""
        '
        'NRubroProducto
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(560, 350)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.DisRubro)
        Me.Controls.Add(Me.EqtRubro)
        Me.Controls.Add(Me.CmbRubro)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NRubroProducto"
        Me.Text = "Nuevo/Modificar/Eliminar rubro de productos"
        Me.DisRubro.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionRubroProducto As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NRubroProducto_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(4).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmNProducto.BtnRubroRapido.Enabled = True
    End Sub

    Private Sub NRubroProducto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "PENS01")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionRubroProducto = ""
    End Sub

    Private Sub NRubroProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VRubro")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada rubro
            CmbRubro.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbRubro.Items.Add(FTbl("NombreRubro").ToString)
            Next
            If SeleccionRubroProducto <> "" Then
                CambioInterno = True
                CmbRubro.Text = SeleccionRubroProducto
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbRubro_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbRubro.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbRubro.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VRubro WHERE NombreRubro = '" & CmbRubro.Text & "'")
                    ' Si no hubo error se sigue
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    TexNombre.Text = FTbl("NombreRubro").ToString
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
            If CmbRubro.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionRubroProducto = CmbRubro.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisRubro.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexRubro_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
            If CmbRubro.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del rubro de productos " & StrConv(CmbRubro.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBD("SELECT * FROM VRubro WHERE NombreRubro = '" & CmbRubro.Text & "'")
                    ' Saber existencia de registro
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Eliminar registro
                    FTbl.Delete()
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Borrar registro en pantalla
                    SubLimpiarTex()
                    ' Borrar el banco en la combinada
                    CmbRubro.Items.Remove(CmbRubro.Text)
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
            ' Si la combinada de seleccion de rubro no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
            ' Saber también si está configurado preguntar
            If CmbRubro.Text <> "" And PreguntarCrearModificar Then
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
                SubAbrirTblBD("SELECT * FROM VRubro")
                ' Si no hubo error se sigue
                Dim FNTbl As DataRow = TTbl.NewRow()
                FNTbl("NombreRubro") = TexNombre.Text
                FNTbl("Observacion") = TexObservacion.Text
                FNTbl("Usuario") = UsuarioActual
                ' nueva fila a la tabla
                TTbl.Rows.Add(FNTbl)
                BDTbl.Update(TTbl)
                TTbl.AcceptChanges()
                MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                ' Ingresar valor a combinada
                CmbRubro.Items.Add(TexNombre.Text)
                ' Cambiar el nombre
                CambioInterno = True
                CmbRubro.Text = TexNombre.Text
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
            If CmbRubro.Text = "" Then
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
                    SubAbrirTblBD("SELECT * FROM VRubro WHERE NombreRubro = '" & CmbRubro.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Registrar las modificaciones
                    FTbl("NombreRubro") = TexNombre.Text
                    FTbl("Observacion") = TexObservacion.Text
                    FTbl("Usuario") = UsuarioActual
                    ' datos a base
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Indicar que fue con éxito
                    MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Saber si se modificó la clave primaria
                    If TexNombre.Text <> CmbRubro.Text Then
                        ' Cambió el nombre
                        ' Modificar la lista y seleccionar el nuevo
                        CambioInterno = True
                        CmbRubro.Items.Add(TexNombre.Text)
                        CmbRubro.Items.Remove(CmbRubro.Text)
                        CmbRubro.Text = TexNombre.Text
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

    Private Sub CmbRubro_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbRubro.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NRubroProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
