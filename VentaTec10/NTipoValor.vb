Public Class NTipoValor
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
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtTipoValor As System.Windows.Forms.Label
    Friend WithEvents CmbTipoValor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Public WithEvents BtnEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents DisValor As System.Windows.Forms.GroupBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents CheckFirmante As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBanco As System.Windows.Forms.CheckBox
    Friend WithEvents CheckFecha As System.Windows.Forms.CheckBox
    Friend WithEvents CheckDocumento1 As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCuenta As System.Windows.Forms.CheckBox
    Friend WithEvents CheckCartera As System.Windows.Forms.CheckBox
    Friend WithEvents CheckPromedio As System.Windows.Forms.CheckBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.DisValor = New System.Windows.Forms.GroupBox()
        Me.CheckPromedio = New System.Windows.Forms.CheckBox()
        Me.CheckCartera = New System.Windows.Forms.CheckBox()
        Me.CheckCuenta = New System.Windows.Forms.CheckBox()
        Me.CheckFirmante = New System.Windows.Forms.CheckBox()
        Me.CheckDocumento1 = New System.Windows.Forms.CheckBox()
        Me.CheckFecha = New System.Windows.Forms.CheckBox()
        Me.CheckBanco = New System.Windows.Forms.CheckBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtTipoValor = New System.Windows.Forms.Label()
        Me.CmbTipoValor = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.BtnEliminar = New System.Windows.Forms.Button()
        Me.BtnNuevo = New System.Windows.Forms.Button()
        Me.BtnModificar = New System.Windows.Forms.Button()
        Me.Imagen4 = New System.Windows.Forms.PictureBox()
        Me.Imagen3 = New System.Windows.Forms.PictureBox()
        Me.Imagen1 = New System.Windows.Forms.PictureBox()
        Me.DisValor.SuspendLayout()
        CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DisValor
        '
        Me.DisValor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValor.Controls.Add(Me.CheckPromedio)
        Me.DisValor.Controls.Add(Me.CheckCartera)
        Me.DisValor.Controls.Add(Me.CheckCuenta)
        Me.DisValor.Controls.Add(Me.CheckFirmante)
        Me.DisValor.Controls.Add(Me.CheckDocumento1)
        Me.DisValor.Controls.Add(Me.CheckFecha)
        Me.DisValor.Controls.Add(Me.CheckBanco)
        Me.DisValor.Controls.Add(Me.EqtNombre)
        Me.DisValor.Controls.Add(Me.TexNombre)
        Me.DisValor.Controls.Add(Me.EqtObervacion)
        Me.DisValor.Controls.Add(Me.TexObservacion)
        Me.DisValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValor.Location = New System.Drawing.Point(16, 48)
        Me.DisValor.Name = "DisValor"
        Me.DisValor.Size = New System.Drawing.Size(408, 304)
        Me.DisValor.TabIndex = 210
        Me.DisValor.TabStop = False
        Me.DisValor.Text = "Valor activo"
        '
        'CheckPromedio
        '
        Me.CheckPromedio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPromedio.Checked = True
        Me.CheckPromedio.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckPromedio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPromedio.Location = New System.Drawing.Point(136, 232)
        Me.CheckPromedio.Name = "CheckPromedio"
        Me.CheckPromedio.Size = New System.Drawing.Size(224, 16)
        Me.CheckPromedio.TabIndex = 105
        Me.CheckPromedio.Text = "&Cuenta para valor fecha promedio"
        '
        'CheckCartera
        '
        Me.CheckCartera.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckCartera.Checked = True
        Me.CheckCartera.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckCartera.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCartera.Location = New System.Drawing.Point(136, 208)
        Me.CheckCartera.Name = "CheckCartera"
        Me.CheckCartera.Size = New System.Drawing.Size(224, 16)
        Me.CheckCartera.TabIndex = 104
        Me.CheckCartera.Text = "&Ingresa en cartera"
        '
        'CheckCuenta
        '
        Me.CheckCuenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckCuenta.Checked = True
        Me.CheckCuenta.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckCuenta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCuenta.Location = New System.Drawing.Point(160, 136)
        Me.CheckCuenta.Name = "CheckCuenta"
        Me.CheckCuenta.Size = New System.Drawing.Size(224, 16)
        Me.CheckCuenta.TabIndex = 4
        Me.CheckCuenta.Text = "&Cuenta"
        '
        'CheckFirmante
        '
        Me.CheckFirmante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckFirmante.Checked = True
        Me.CheckFirmante.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckFirmante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckFirmante.Location = New System.Drawing.Point(160, 184)
        Me.CheckFirmante.Name = "CheckFirmante"
        Me.CheckFirmante.Size = New System.Drawing.Size(224, 16)
        Me.CheckFirmante.TabIndex = 6
        Me.CheckFirmante.Text = "&Firmante"
        '
        'CheckDocumento1
        '
        Me.CheckDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckDocumento1.Checked = True
        Me.CheckDocumento1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckDocumento1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckDocumento1.Location = New System.Drawing.Point(160, 160)
        Me.CheckDocumento1.Name = "CheckDocumento1"
        Me.CheckDocumento1.Size = New System.Drawing.Size(224, 16)
        Me.CheckDocumento1.TabIndex = 5
        '
        'CheckFecha
        '
        Me.CheckFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckFecha.Checked = True
        Me.CheckFecha.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckFecha.Location = New System.Drawing.Point(160, 88)
        Me.CheckFecha.Name = "CheckFecha"
        Me.CheckFecha.Size = New System.Drawing.Size(224, 16)
        Me.CheckFecha.TabIndex = 2
        Me.CheckFecha.Text = "F&echa"
        '
        'CheckBanco
        '
        Me.CheckBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckBanco.Checked = True
        Me.CheckBanco.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckBanco.Location = New System.Drawing.Point(160, 112)
        Me.CheckBanco.Name = "CheckBanco"
        Me.CheckBanco.Size = New System.Drawing.Size(224, 16)
        Me.CheckBanco.TabIndex = 3
        Me.CheckBanco.Text = "&Banco"
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(24, 48)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(128, 13)
        Me.EqtNombre.TabIndex = 103
        Me.EqtNombre.Text = "Nombre tipo de valor (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(160, 48)
        Me.TexNombre.MaxLength = 150
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.Size = New System.Drawing.Size(224, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 256)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 101
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 272)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(368, 20)
        Me.TexObservacion.TabIndex = 7
        '
        'EqtTipoValor
        '
        Me.EqtTipoValor.AutoSize = True
        Me.EqtTipoValor.Location = New System.Drawing.Point(16, 16)
        Me.EqtTipoValor.Name = "EqtTipoValor"
        Me.EqtTipoValor.Size = New System.Drawing.Size(121, 13)
        Me.EqtTipoValor.TabIndex = 209
        Me.EqtTipoValor.Text = "Selección tipo de valor :"
        '
        'CmbTipoValor
        '
        Me.CmbTipoValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbTipoValor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoValor.Location = New System.Drawing.Point(160, 16)
        Me.CmbTipoValor.Name = "CmbTipoValor"
        Me.CmbTipoValor.Size = New System.Drawing.Size(264, 21)
        Me.CmbTipoValor.Sorted = True
        Me.CmbTipoValor.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 368)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
        Me.EqtUsuario.TabIndex = 207
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(144, 368)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(256, 20)
        Me.TexUsuario.TabIndex = 206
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
        Me.BtnEliminar.TabIndex = 10
        Me.BtnEliminar.Text = "&Eliminar valor"
        Me.BtnEliminar.UseVisualStyleBackColor = False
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
        Me.BtnNuevo.TabIndex = 9
        Me.BtnNuevo.Text = "&Alta de datos"
        Me.BtnNuevo.UseVisualStyleBackColor = False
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
        Me.BtnModificar.TabIndex = 8
        Me.BtnModificar.Text = "&Modificar valor"
        Me.BtnModificar.UseVisualStyleBackColor = False
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(480, 208)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 203
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(480, 128)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 204
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(480, 8)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 205
        Me.Imagen1.TabStop = False
        '
        'NTipoValor
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(560, 406)
        Me.Controls.Add(Me.DisValor)
        Me.Controls.Add(Me.EqtTipoValor)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbTipoValor)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NTipoValor"
        Me.Text = "Nuevo/Modificar/Eliminar tipo de valores económicos"
        Me.DisValor.ResumeLayout(False)
        Me.DisValor.PerformLayout()
        CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionTipoValor As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NTipoValor_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                e.Cancel = True
            End If
        Else
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(15).Enabled = True
            CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        End If
    End Sub

    Private Sub NTipoValor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "$1508")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionTipoValor = ""
    End Sub

    Private Sub NTipoValor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTipoValor ORDER BY NombreTipoValor")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada tipo valor
            CmbTipoValor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbTipoValor.Items.Add(FTbl("NombreTipoValor").ToString)
            Next
            ' documento
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            CheckDocumento1.Text = FTblGral("NombreDocumento").ToString
            If SeleccionTipoValor <> "" Then
                CambioInterno = True
                CmbTipoValor.Text = SeleccionTipoValor
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisValor.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbTipoValor_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbTipoValor.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbTipoValor.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VTipoValor WHERE NombreTipoValor = '" & CmbTipoValor.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    TexNombre.Text = FTbl("NombreTipoValor").ToString
                    CheckFecha.Checked = CBool(FTbl("ConFecha").ToString)
                    CheckBanco.Checked = CBool(FTbl("ConBanco").ToString)
                    CheckCuenta.Checked = CBool(FTbl("ConCuenta").ToString)
                    CheckDocumento1.Checked = CBool(FTbl("ConValorDocumento1").ToString)
                    CheckFirmante.Checked = CBool(FTbl("ConFirmante").ToString)
                    CheckCartera.Checked = CBool(FTbl("IngresaEnCartera").ToString)
                    CheckPromedio.Checked = CBool(FTbl("CuentaCalculoPromedio").ToString)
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
            If CmbTipoValor.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionTipoValor = CmbTipoValor.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub TexNombre_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexNombre.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
            If CmbTipoValor.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del tipo de valor " & StrConv(CmbTipoValor.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBD("SELECT * FROM VTipoValor WHERE NombreTipoValor = '" & CmbTipoValor.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Eliminar registro
                    FTbl.Delete()
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Borrar registro en pantalla
                    SubLimpiarTex()
                    ' Borrar el banco en la combinada
                    CmbTipoValor.Items.Remove(CmbTipoValor.Text)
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
            ' Si la combinada de seleccion de tipo de valor no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
            ' Saber también si está configurado preguntar
            If CmbTipoValor.Text <> "" And PreguntarCrearModificar Then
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
                SubAbrirTblBD("SELECT * FROM VTipoValor")
                Dim FNTbl As DataRow = TTbl.NewRow()
                FNTbl("NombreTipoValor") = TexNombre.Text
                FNTbl("ConFecha") = CheckFecha.Checked
                FNTbl("ConBanco") = CheckBanco.Checked
                FNTbl("ConCuenta") = CheckCuenta.Checked
                FNTbl("ConValorDocumento1") = CheckDocumento1.Checked
                FNTbl("ConFirmante") = CheckFirmante.Checked
                FNTbl("IngresaEnCartera") = CheckCartera.Checked
                FNTbl("CuentaCalculoPromedio") = CheckPromedio.Checked
                FNTbl("Observacion") = TexObservacion.Text
                FNTbl("Usuario") = UsuarioActual
                ' nueva fila a la tabla
                TTbl.Rows.Add(FNTbl)
                BDTbl.Update(TTbl)
                TTbl.AcceptChanges()
                MessageBox.Show(CmtCreado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                ' Ingresar valor a combinada
                CmbTipoValor.Items.Add(TexNombre.Text)
                ' Cambiar el nombre
                CambioInterno = True
                CmbTipoValor.Text = TexNombre.Text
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
            If CmbTipoValor.Text = "" Then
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
                    SubAbrirTblBD("SELECT * FROM VTipoValor WHERE NombreTipoValor = '" & CmbTipoValor.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Registrar las modificaciones
                    FTbl("NombreTipoValor") = TexNombre.Text
                    FTbl("ConFecha") = CheckFecha.Checked
                    FTbl("ConBanco") = CheckBanco.Checked
                    FTbl("ConCuenta") = CheckCuenta.Checked
                    FTbl("ConValorDocumento1") = CheckDocumento1.Checked
                    FTbl("ConFirmante") = CheckFirmante.Checked
                    FTbl("IngresaEnCartera") = CheckCartera.Checked
                    FTbl("CuentaCalculoPromedio") = CheckPromedio.Checked
                    FTbl("Observacion") = TexObservacion.Text
                    FTbl("Usuario") = UsuarioActual
                    ' datos a base
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Indicar que fue con éxito
                    MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Saber si se modificó la clave primaria
                    If TexNombre.Text <> CmbTipoValor.Text Then
                        ' Cambió el nombre
                        ' Modificar la lista y seleccionar el nuevo
                        CambioInterno = True
                        CmbTipoValor.Items.Add(TexNombre.Text)
                        CmbTipoValor.Items.Remove(CmbTipoValor.Text)
                        CmbTipoValor.Text = TexNombre.Text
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

    Private Sub CmbTipoValor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbTipoValor.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NTipoValor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
