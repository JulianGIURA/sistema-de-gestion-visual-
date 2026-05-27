Public Class NUsuario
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
    Friend WithEvents DisUsuario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtSeleccionUsuario As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtClave As System.Windows.Forms.Label
    Friend WithEvents TexClave As System.Windows.Forms.TextBox
    Friend WithEvents CmbUsuario As System.Windows.Forms.ComboBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NUsuario))
    Me.BtnEliminar = New System.Windows.Forms.Button()
    Me.BtnNuevo = New System.Windows.Forms.Button()
    Me.Imagen4 = New System.Windows.Forms.PictureBox()
    Me.Imagen3 = New System.Windows.Forms.PictureBox()
    Me.DisUsuario = New System.Windows.Forms.GroupBox()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.EqtClave = New System.Windows.Forms.Label()
    Me.TexClave = New System.Windows.Forms.TextBox()
    Me.EqtNombre = New System.Windows.Forms.Label()
    Me.TexNombre = New System.Windows.Forms.TextBox()
    Me.EqtObervacion = New System.Windows.Forms.Label()
    Me.TexObservacion = New System.Windows.Forms.TextBox()
    Me.EqtSeleccionUsuario = New System.Windows.Forms.Label()
    Me.CmbUsuario = New System.Windows.Forms.ComboBox()
    Me.EqtUsuario = New System.Windows.Forms.Label()
    Me.TexUsuario = New System.Windows.Forms.TextBox()
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).BeginInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisUsuario.SuspendLayout()
    Me.DisComentario.SuspendLayout()
    Me.SuspendLayout()
    '
    'BtnEliminar
    '
    Me.BtnEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnEliminar.BackColor = System.Drawing.SystemColors.Control
    Me.BtnEliminar.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnEliminar.Enabled = False
    Me.BtnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnEliminar.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnEliminar.Location = New System.Drawing.Point(440, 136)
    Me.BtnEliminar.Name = "BtnEliminar"
    Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnEliminar.Size = New System.Drawing.Size(104, 24)
    Me.BtnEliminar.TabIndex = 5
    Me.BtnEliminar.Text = "&Baja de datos"
    Me.BtnEliminar.UseVisualStyleBackColor = False
    '
    'BtnNuevo
    '
    Me.BtnNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnNuevo.BackColor = System.Drawing.SystemColors.Control
    Me.BtnNuevo.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnNuevo.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnNuevo.Location = New System.Drawing.Point(440, 56)
    Me.BtnNuevo.Name = "BtnNuevo"
    Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnNuevo.Size = New System.Drawing.Size(104, 24)
    Me.BtnNuevo.TabIndex = 4
    Me.BtnNuevo.Text = "&Alta de usuario"
    Me.BtnNuevo.UseVisualStyleBackColor = False
    '
    'Imagen4
    '
    Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen4.Location = New System.Drawing.Point(480, 96)
    Me.Imagen4.Name = "Imagen4"
    Me.Imagen4.Size = New System.Drawing.Size(32, 32)
    Me.Imagen4.TabIndex = 209
    Me.Imagen4.TabStop = False
    '
    'Imagen3
    '
    Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen3.Location = New System.Drawing.Point(480, 16)
    Me.Imagen3.Name = "Imagen3"
    Me.Imagen3.Size = New System.Drawing.Size(32, 32)
    Me.Imagen3.TabIndex = 210
    Me.Imagen3.TabStop = False
    '
    'DisUsuario
    '
    Me.DisUsuario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisUsuario.Controls.Add(Me.DisComentario)
    Me.DisUsuario.Controls.Add(Me.EqtClave)
    Me.DisUsuario.Controls.Add(Me.TexClave)
    Me.DisUsuario.Controls.Add(Me.EqtNombre)
    Me.DisUsuario.Controls.Add(Me.TexNombre)
    Me.DisUsuario.Controls.Add(Me.EqtObervacion)
    Me.DisUsuario.Controls.Add(Me.TexObservacion)
    Me.DisUsuario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisUsuario.Location = New System.Drawing.Point(16, 48)
    Me.DisUsuario.Name = "DisUsuario"
    Me.DisUsuario.Size = New System.Drawing.Size(408, 272)
    Me.DisUsuario.TabIndex = 215
    Me.DisUsuario.TabStop = False
    Me.DisUsuario.Text = "Usuario activo"
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(16, 160)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(368, 96)
    Me.DisComentario.TabIndex = 217
    Me.DisComentario.TabStop = False
    '
    'EqtComentario
    '
    Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtComentario.Location = New System.Drawing.Point(16, 24)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(336, 56)
    Me.EqtComentario.TabIndex = 0
    Me.EqtComentario.Text = resources.GetString("EqtComentario.Text")
    '
    'EqtClave
    '
    Me.EqtClave.AutoSize = True
    Me.EqtClave.Location = New System.Drawing.Point(24, 80)
    Me.EqtClave.Name = "EqtClave"
    Me.EqtClave.Size = New System.Drawing.Size(94, 13)
    Me.EqtClave.TabIndex = 105
    Me.EqtClave.Text = "Clave usuario (R) :"
    '
    'TexClave
    '
    Me.TexClave.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexClave.Location = New System.Drawing.Point(160, 80)
    Me.TexClave.MaxLength = 4
    Me.TexClave.Name = "TexClave"
    Me.TexClave.Size = New System.Drawing.Size(104, 20)
    Me.TexClave.TabIndex = 2
    '
    'EqtNombre
    '
    Me.EqtNombre.AutoSize = True
    Me.EqtNombre.Location = New System.Drawing.Point(24, 40)
    Me.EqtNombre.Name = "EqtNombre"
    Me.EqtNombre.Size = New System.Drawing.Size(104, 13)
    Me.EqtNombre.TabIndex = 103
    Me.EqtNombre.Text = "Nombre usuario (R) :"
    '
    'TexNombre
    '
    Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexNombre.Location = New System.Drawing.Point(160, 40)
    Me.TexNombre.MaxLength = 150
    Me.TexNombre.Name = "TexNombre"
    Me.TexNombre.Size = New System.Drawing.Size(224, 20)
    Me.TexNombre.TabIndex = 1
    '
    'EqtObervacion
    '
    Me.EqtObervacion.AutoSize = True
    Me.EqtObervacion.Location = New System.Drawing.Point(16, 112)
    Me.EqtObervacion.Name = "EqtObervacion"
    Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
    Me.EqtObervacion.TabIndex = 101
    Me.EqtObervacion.Text = "Observaciones :"
    '
    'TexObservacion
    '
    Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexObservacion.Location = New System.Drawing.Point(16, 128)
    Me.TexObservacion.MaxLength = 150
    Me.TexObservacion.Name = "TexObservacion"
    Me.TexObservacion.Size = New System.Drawing.Size(368, 20)
    Me.TexObservacion.TabIndex = 3
    '
    'EqtSeleccionUsuario
    '
    Me.EqtSeleccionUsuario.AutoSize = True
    Me.EqtSeleccionUsuario.Location = New System.Drawing.Point(16, 16)
    Me.EqtSeleccionUsuario.Name = "EqtSeleccionUsuario"
    Me.EqtSeleccionUsuario.Size = New System.Drawing.Size(97, 13)
    Me.EqtSeleccionUsuario.TabIndex = 214
    Me.EqtSeleccionUsuario.Text = "Selección usuario :"
    '
    'CmbUsuario
    '
    Me.CmbUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbUsuario.Location = New System.Drawing.Point(160, 16)
    Me.CmbUsuario.Name = "CmbUsuario"
    Me.CmbUsuario.Size = New System.Drawing.Size(264, 21)
    Me.CmbUsuario.Sorted = True
    Me.CmbUsuario.TabIndex = 0
    '
    'EqtUsuario
    '
    Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtUsuario.AutoSize = True
    Me.EqtUsuario.Location = New System.Drawing.Point(24, 328)
    Me.EqtUsuario.Name = "EqtUsuario"
    Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
    Me.EqtUsuario.TabIndex = 212
    Me.EqtUsuario.Text = "Ultimo usuario modif. :"
    '
    'TexUsuario
    '
    Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
    Me.TexUsuario.Location = New System.Drawing.Point(176, 328)
    Me.TexUsuario.Name = "TexUsuario"
    Me.TexUsuario.ReadOnly = True
    Me.TexUsuario.Size = New System.Drawing.Size(224, 20)
    Me.TexUsuario.TabIndex = 211
    '
    'NUsuario
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(560, 358)
    Me.Controls.Add(Me.DisUsuario)
    Me.Controls.Add(Me.EqtSeleccionUsuario)
    Me.Controls.Add(Me.CmbUsuario)
    Me.Controls.Add(Me.EqtUsuario)
    Me.Controls.Add(Me.TexUsuario)
    Me.Controls.Add(Me.BtnEliminar)
    Me.Controls.Add(Me.BtnNuevo)
    Me.Controls.Add(Me.Imagen4)
    Me.Controls.Add(Me.Imagen3)
    Me.Name = "NUsuario"
    Me.Text = "Nuevo/Elimnar usuario"
    CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).EndInit()
    CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisUsuario.ResumeLayout(False)
    Me.DisUsuario.PerformLayout()
    Me.DisComentario.ResumeLayout(False)
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

    Dim SeleccionUsuario As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NUsuario_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' inicializacion
        SubIconVentana(Me, "ma_smile 006")
        SubIconRegistrar(Imagen3)
        SubIconEliminar(Imagen4)
        CambioInterno = False
        SeleccionUsuario = ""
    End Sub

    Private Sub NUsuario_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VUsuarios ORDER BY Usuario")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada usuario
            CmbUsuario.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbUsuario.Items.Add(FTbl("Usuario").ToString)
            Next
            If SeleccionUsuario <> "" Then
                CambioInterno = True
                CmbUsuario.Text = SeleccionUsuario
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbUsuario_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbUsuario.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbUsuario.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VUsuarios WHERE Usuario = '" & CmbUsuario.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    TexNombre.Text = FTbl("Usuario").ToString
                    TexObservacion.Text = FTbl("Observacion").ToString
                    TexUsuario.Text = FTbl("UsuarioActivo").ToString
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                    ' Llevar foco a caja de texto
                    TexNombre.Focus()
                End If
                Cursor = Cursors.Default
            End If
            ' Activar botón modificar en caso de haber algo seleccionado
            If CmbUsuario.Text = "" Then
                BtnEliminar.Enabled = False
            Else
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionUsuario = CmbUsuario.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisUsuario.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub NUsuario_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                ' Anular la salida
                e.Cancel = True
            End If
        Else
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(16).MenuItems(0).Enabled = True
            CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        End If
    End Sub

    Private Sub TexClave_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexClave.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            ' Si la combinada de seleccion de usuario está vacía, no es posible eliminar
            If CmbUsuario.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Si el usuario es el adminstrador no borrar
                If CmbUsuario.Text.ToLower = "admin" Then
                    MessageBox.Show(CmtNoBorrarUsuarioAdmin, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    ' Preguntar para confirmar la eliminación
                    If MessageBox.Show(CmtEliminar & "del usuario " & StrConv(CmbUsuario.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                        ' ATENCION: EL REGISTRO DE LOS PERMISOS DE VENTANAS SE BORRA AUTOMATICAMENTE POR RELACION BD
                        SubAbrirTblBD("SELECT * FROM VUsuarios WHERE Usuario = '" & CmbUsuario.Text & "'")
                        Dim FTbl As DataRow = TTbl.Rows(0)
                        ' Eliminar registro
                        FTbl.Delete()
                        BDTbl.Update(TTbl)
                        TTbl.AcceptChanges()
                        ' Borrar registro en pantalla
                        SubLimpiarTex()
                        ' Borrar el banco en la combinada
                        CmbUsuario.Items.Remove(CmbUsuario.Text)
                        ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
                        '' Indicar que fue con éxito
                        'MessageBox.Show(CmtEliminado, _
                        '                CmtTituloMensaje, _
                        '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        ' Deshabilitar la funcion no guardados
                        DatosNoGuardados = False
                    End If
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevo.Click
        Dim Continuar As Boolean = True
        Try
            ' Si la combinada de seleccion de usuario no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
            ' Saber también si está configurado preguntar
            If CmbUsuario.Text <> "" And PreguntarCrearModificar Then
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
                SubAbrirTblBD("SELECT * FROM VUsuarios")
                SubAbrirTblBD2("SELECT * FROM VUsuariosPermisos")
                SubAbrirTblBD3("SELECT * FROM Configuracion")
                Dim FNTbl As DataRow = TTbl.NewRow()
                Dim FNTbl2 As DataRow = TTbl2.NewRow()
                Dim FNTbl3 As DataRow = TTbl3.NewRow()
                Dim FTbl3 As DataRow = TTbl3.Rows(0)
                ' usuario
                FNTbl("Usuario") = TexNombre.Text
                ' ATENCION: NO VA CAMBIO COMA POR PUNTO PORQUE ES SIN DECIMALES
                FNTbl("Clave") = Str(CInt(TexClave.Text) * 2 - 150)
                FNTbl("Observacion") = TexObservacion.Text
                FNTbl("UsuarioActivo") = UsuarioActual
                ' permisos
                FNTbl2("Usuario") = TexNombre.Text
                FNTbl2("AExistencia") = True
                FNTbl2("BValorEconomico") = True
                FNTbl2("CComisionVendedor") = True
                FNTbl2("LComisionVendedor") = True
                FNTbl2("CEComprobanteDinero") = True
                FNTbl2("CEComprobanteProducto") = True
                FNTbl2("CExistencia") = True
                FNTbl2("CompactarBD") = True
                FNTbl2("CResumenBanco") = True
                FNTbl2("LResumenBanco") = True
                FNTbl2("CSaldoBanco") = True
                FNTbl2("CSaldoCliente") = True
                FNTbl2("LSaldoCliente") = True
                FNTbl2("CSaldoProveedor") = True
                FNTbl2("LSaldoProveedor") = True
                FNTbl2("EComprobanteDinero") = True
                FNTbl2("EComprobanteProducto") = True
                FNTbl2("EValorBanco") = True
                FNTbl2("LAcreedores") = True
                FNTbl2("LBanco") = True
                FNTbl2("LCheque") = True
                FNTbl2("LCliente") = True
                FNTbl2("LComprobanteDinero") = True
                FNTbl2("LComprobanteProducto") = True
                FNTbl2("LCtaCompra") = True
                FNTbl2("LDeposito") = True
                FNTbl2("LDeudores") = True
                FNTbl2("LExistenciaProducto") = True
                FNTbl2("LPtoPdoProducto") = True
                FNTbl2("LLibroIVACompra") = True
                FNTbl2("LLibroIVAVenta") = True
                FNTbl2("LProducto") = True
                FNTbl2("LProveedor") = True
                FNTbl2("LResumenAcreedor") = True
                FNTbl2("LResumenDeudor") = True
                FNTbl2("LRubro") = True
                FNTbl2("LTransporte") = True
                FNTbl2("LVendedor") = True
                FNTbl2("MDocumento") = True
                FNTbl2("MExistencia") = True
                FNTbl2("MImpuesto") = True
                FNTbl2("MPrecio") = True
                FNTbl2("NActivacion") = True
                FNTbl2("NBanco") = True
                FNTbl2("CBanco") = True
                FNTbl2("NCliente") = True
                FNTbl2("CCliente") = True
                FNTbl2("NComprobanteDinero") = True
                FNTbl2("CComprobanteDinero") = True
                FNTbl2("NComprobanteProducto") = True
                FNTbl2("CComprobanteProducto") = True
                FNTbl2("NCuentaCompra") = True
                FNTbl2("CCuentaCompra") = True
                FNTbl2("NDeposito") = True
                FNTbl2("CDeposito") = True
                FNTbl2("NEmpresa") = True
                FNTbl2("NFamilia") = True
                FNTbl2("CFamilia") = True
                FNTbl2("NImpositiva") = True
                FNTbl2("CImpositiva") = True
                FNTbl2("NImpuesto") = True
                FNTbl2("CImpuesto") = True
                FNTbl2("NListaPrecio") = True
                FNTbl2("CListaPrecio") = True
                FNTbl2("NNumeracion") = True
                FNTbl2("CNumeracion") = True
                FNTbl2("NPrecioCliente") = True
                FNTbl2("CPrecioCliente") = True
                FNTbl2("NPrecioLista") = True
                FNTbl2("CPrecioLista") = True
                FNTbl2("NProducto") = True
                FNTbl2("CProducto") = True
                FNTbl2("NProveedor") = True
                FNTbl2("CProveedor") = True
                FNTbl2("NRubroProducto") = True
                FNTbl2("CRubroProducto") = True
                FNTbl2("NTipoValor") = True
                FNTbl2("CTipoValor") = True
                FNTbl2("NTransporte") = True
                FNTbl2("CTransporte") = True
                FNTbl2("NVendedor") = True
                FNTbl2("CVendedor") = True
                FNTbl2("RComprobanteDinero") = True
                FNTbl2("RComprobanteProducto") = True
                FNTbl2("TableroControl") = True
                ' Configuración
                FNTbl3("Usuario") = TexNombre.Text
                FNTbl3("PreguntarCrearModificar") = True
                FNTbl3("IniciarMaestroVentana") = True
                FNTbl3("CambiarPuntoPorComa") = True
                FNTbl3("CambiarComaPorPuntoInterno") = True
                FNTbl3("CantidadDecimalPrecio") = FTbl3("CantidadDecimalPrecio").ToString
                ' nueva fila a la tabla
                TTbl.Rows.Add(FNTbl)
                BDTbl.Update(TTbl)
                TTbl.AcceptChanges()
                ' nueva fila a la tabla
                TTbl2.Rows.Add(FNTbl2)
                BDTbl2.Update(TTbl2)
                TTbl2.AcceptChanges()
                ' nueva fila a la tabla
                TTbl3.Rows.Add(FNTbl3)
                BDTbl3.Update(TTbl3)
                TTbl3.AcceptChanges()
                MessageBox.Show(CmtCreado & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                ' Ingresar valor a combinada
                CmbUsuario.Items.Add(TexNombre.Text)
                ' Cambiar el nombre
                CambioInterno = True
                CmbUsuario.Text = TexNombre.Text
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

    Private Sub BtnNuevo_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnNuevo.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtNuevoRegistro
    End Sub

    Private Sub BtnEliminar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnEliminar.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtEliminarRegistro
    End Sub

    Private Sub CmbUsuario_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbUsuario.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NUsuario_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TexClave_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexClave.KeyPress
        SubCondicionNumeroEntero(TexClave, e.KeyChar)
    End Sub

End Class
