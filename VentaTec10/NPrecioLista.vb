Public Class NPrecioLista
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
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents DisPrecioLista As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents EqtLista As System.Windows.Forms.Label
    Friend WithEvents EqtPrecio As System.Windows.Forms.Label
    Friend WithEvents CmbLista As System.Windows.Forms.ComboBox
    Friend WithEvents TexPrecio As System.Windows.Forms.TextBox
    Friend WithEvents EqtDuplaPrecioLista As System.Windows.Forms.Label
    Friend WithEvents CmbDuplaPrecioLista As System.Windows.Forms.ComboBox
    Friend WithEvents CmbProducto As System.Windows.Forms.ComboBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Public WithEvents BtnNuevo As System.Windows.Forms.Button
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnEliminar = New System.Windows.Forms.Button
        Me.BtnNuevo = New System.Windows.Forms.Button
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.DisPrecioLista = New System.Windows.Forms.GroupBox
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtProducto = New System.Windows.Forms.Label
        Me.CmbProducto = New System.Windows.Forms.ComboBox
        Me.EqtLista = New System.Windows.Forms.Label
        Me.EqtPrecio = New System.Windows.Forms.Label
        Me.CmbLista = New System.Windows.Forms.ComboBox
        Me.TexPrecio = New System.Windows.Forms.TextBox
        Me.EqtDuplaPrecioLista = New System.Windows.Forms.Label
        Me.CmbDuplaPrecioLista = New System.Windows.Forms.ComboBox
        Me.DisPrecioLista.SuspendLayout()
        Me.DisComentario.SuspendLayout()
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
        Me.BtnEliminar.Location = New System.Drawing.Point(504, 224)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEliminar.Size = New System.Drawing.Size(104, 25)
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
        Me.BtnNuevo.Location = New System.Drawing.Point(504, 144)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnNuevo.Size = New System.Drawing.Size(104, 25)
        Me.BtnNuevo.TabIndex = 6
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
        Me.BtnModificar.Location = New System.Drawing.Point(504, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
        Me.BtnModificar.TabIndex = 5
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(544, 184)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 33)
        Me.Imagen4.TabIndex = 88
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(544, 104)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 89
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(544, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 90
        Me.Imagen1.TabStop = False
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 304)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 126
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(200, 304)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TexUsuario.TabIndex = 125
        Me.TexUsuario.Text = ""
        '
        'DisPrecioLista
        '
        Me.DisPrecioLista.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisPrecioLista.Controls.Add(Me.DisComentario)
        Me.DisPrecioLista.Controls.Add(Me.EqtObervacion)
        Me.DisPrecioLista.Controls.Add(Me.TexObservacion)
        Me.DisPrecioLista.Controls.Add(Me.EqtProducto)
        Me.DisPrecioLista.Controls.Add(Me.CmbProducto)
        Me.DisPrecioLista.Controls.Add(Me.EqtLista)
        Me.DisPrecioLista.Controls.Add(Me.EqtPrecio)
        Me.DisPrecioLista.Controls.Add(Me.CmbLista)
        Me.DisPrecioLista.Controls.Add(Me.TexPrecio)
        Me.DisPrecioLista.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisPrecioLista.Location = New System.Drawing.Point(16, 48)
        Me.DisPrecioLista.Name = "DisPrecioLista"
        Me.DisPrecioLista.Size = New System.Drawing.Size(472, 240)
        Me.DisPrecioLista.TabIndex = 127
        Me.DisPrecioLista.TabStop = False
        Me.DisPrecioLista.Text = "Precio por lista activa"
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(16, 168)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(440, 64)
        Me.DisComentario.TabIndex = 140
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(16, 24)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(416, 32)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Los precios se ingresan sin impuestos, y con los decimales configurados en la con" & _
        "figuración general del software de cada usuario."
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 128)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 136
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 144)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(440, 20)
        Me.TexObservacion.TabIndex = 4
        Me.TexObservacion.Text = ""
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(16, 64)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(125, 16)
        Me.EqtProducto.TabIndex = 134
        Me.EqtProducto.Text = "Selección producto (R) :"
        '
        'CmbProducto
        '
        Me.CmbProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProducto.Location = New System.Drawing.Point(184, 64)
        Me.CmbProducto.Name = "CmbProducto"
        Me.CmbProducto.Size = New System.Drawing.Size(272, 21)
        Me.CmbProducto.Sorted = True
        Me.CmbProducto.TabIndex = 2
        '
        'EqtLista
        '
        Me.EqtLista.AutoSize = True
        Me.EqtLista.Location = New System.Drawing.Point(16, 24)
        Me.EqtLista.Name = "EqtLista"
        Me.EqtLista.Size = New System.Drawing.Size(157, 16)
        Me.EqtLista.TabIndex = 132
        Me.EqtLista.Text = "Selección lista de precios (R) :"
        '
        'EqtPrecio
        '
        Me.EqtPrecio.AutoSize = True
        Me.EqtPrecio.Location = New System.Drawing.Point(16, 104)
        Me.EqtPrecio.Name = "EqtPrecio"
        Me.EqtPrecio.Size = New System.Drawing.Size(160, 16)
        Me.EqtPrecio.TabIndex = 130
        Me.EqtPrecio.Text = "Precio en moneda de lista (R) :"
        '
        'CmbLista
        '
        Me.CmbLista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbLista.Location = New System.Drawing.Point(184, 24)
        Me.CmbLista.Name = "CmbLista"
        Me.CmbLista.Size = New System.Drawing.Size(272, 21)
        Me.CmbLista.Sorted = True
        Me.CmbLista.TabIndex = 1
        '
        'TexPrecio
        '
        Me.TexPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrecio.Location = New System.Drawing.Point(184, 104)
        Me.TexPrecio.Name = "TexPrecio"
        Me.TexPrecio.Size = New System.Drawing.Size(112, 20)
        Me.TexPrecio.TabIndex = 3
        Me.TexPrecio.Text = ""
        Me.TexPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtDuplaPrecioLista
        '
        Me.EqtDuplaPrecioLista.AutoSize = True
        Me.EqtDuplaPrecioLista.Location = New System.Drawing.Point(16, 16)
        Me.EqtDuplaPrecioLista.Name = "EqtDuplaPrecioLista"
        Me.EqtDuplaPrecioLista.Size = New System.Drawing.Size(136, 16)
        Me.EqtDuplaPrecioLista.TabIndex = 134
        Me.EqtDuplaPrecioLista.Text = "Selección precio por lista :"
        '
        'CmbDuplaPrecioLista
        '
        Me.CmbDuplaPrecioLista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDuplaPrecioLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDuplaPrecioLista.Location = New System.Drawing.Point(152, 16)
        Me.CmbDuplaPrecioLista.Name = "CmbDuplaPrecioLista"
        Me.CmbDuplaPrecioLista.Size = New System.Drawing.Size(336, 21)
        Me.CmbDuplaPrecioLista.Sorted = True
        Me.CmbDuplaPrecioLista.TabIndex = 0
        '
        'NPrecioLista
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(624, 350)
        Me.Controls.Add(Me.EqtDuplaPrecioLista)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbDuplaPrecioLista)
        Me.Controls.Add(Me.DisPrecioLista)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NPrecioLista"
        Me.Text = "Nuevo/Modificar/Eliminar precios por lista"
        Me.DisPrecioLista.ResumeLayout(False)
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionPrecioLista As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NPrecioLista_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                e.Cancel = True
                Exit Sub
            End If
        End If
        frmMaestro.BtnNPrecioLista.Enabled = True
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(4).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub PLista_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Iconos
        SubIconVentana(Me, "Money-2")
        SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionPrecioLista = ""
    End Sub

    Private Sub NPrecioLista_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista")
            SubAbrirTblBD2("SELECT * FROM VListaPrecio")
            SubAbrirTblBD3("SELECT * FROM VProducto")
            ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
            '' Limpiar controles
            'SubLimpiarTex()
            ' combinada precios por lista
            CmbDuplaPrecioLista.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbDuplaPrecioLista.Items.Add(FTbl("NombreListaPrecio").ToString & Separador & FTbl("NombreProducto").ToString)
            Next
            ' combinada de listas
            CmbLista.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                If Not ListaPrecio = FTbl2("NombreListaPrecio").ToString Then CmbLista.Items.Add(FTbl2("NombreListaPrecio").ToString)
            Next
            ' combinada de productos
            CmbProducto.Items.Clear()
            For Ciclo = 0 To TTbl3.Rows.Count - 1
                Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                CmbProducto.Items.Add(FTbl3("NombreProducto").ToString)
            Next
            If SeleccionPrecioLista <> "" Then
                CambioInterno = True
                CmbDuplaPrecioLista.Text = SeleccionPrecioLista
                CambioInterno = False
            End If
            ' inicialización
            DatosNoGuardados = False
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbDuplaPrecioLista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbDuplaPrecioLista.SelectedIndexChanged
        Dim Continuar As Boolean = True
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbDuplaPrecioLista.Text <> "" And Not CambioInterno Then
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
                    SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & Mid(CmbDuplaPrecioLista.Text, 1, InStr(CmbDuplaPrecioLista.Text, Separador) - 1) & "' AND NombreProducto = '" & Mid(CmbDuplaPrecioLista.Text, InStr(CmbDuplaPrecioLista.Text, Separador) + 3, Len(CmbDuplaPrecioLista.Text) - InStr(CmbDuplaPrecioLista.Text, Separador)) & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' visualizar datos
                    CmbLista.Text = FTbl("NombreListaPrecio").ToString
                    CmbProducto.Text = FTbl("NombreProducto").ToString
                    TexPrecio.Text = FormatNumber(FTbl("Precio").ToString, CantidadDecimalPrecio)
                    TexObservacion.Text = FTbl("Observacion").ToString
                    TexUsuario.Text = FTbl("Usuario").ToString
                    ' Deshabilitar la funcion no guardados
                    DatosNoGuardados = False
                    ' Llevar foco a caja de texto
                    CmbLista.Focus()
                    Cursor = Cursors.Default
                End If
            End If
            ' Activar botón modificar en caso de haber algo seleccionado
            If CmbDuplaPrecioLista.Text = "" Then
                BtnModificar.Enabled = False
                BtnEliminar.Enabled = False
            Else
                BtnModificar.Enabled = True
                BtnEliminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionPrecioLista = CmbDuplaPrecioLista.Text
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        ' Limpiar los controles
        CmbLista.Text = ""
        CmbProducto.Text = ""
        TexPrecio.Text = ""
        TexObservacion.Text = ""
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProducto.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbLista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbLista.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexPrecio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexPrecio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObservacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Try
            ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
            If CmbDuplaPrecioLista.Text = "" Then
                ' La combinada está vacía, no es posible eliminar
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del precio de la lista " & StrConv(CmbLista.Text, VbStrConv.Uppercase) & " y el producto " & StrConv(CmbProducto.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & CmbLista.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Eliminar registro
                    FTbl.Delete()
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Borrar registro en pantalla
                    SubLimpiarTex()
                    ' Borrar el banco en la combinada
                    CmbDuplaPrecioLista.Items.Remove(CmbDuplaPrecioLista.Text)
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
            ' Si la combinada de seleccion de precio por lista no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
            ' Saber también si está configurado preguntar
            If CmbDuplaPrecioLista.Text <> "" And PreguntarCrearModificar Then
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
                SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista")
                Dim FNTbl As DataRow = TTbl.NewRow()
                FNTbl("NombreListaPrecio") = CmbLista.Text
                FNTbl("NombreProducto") = CmbProducto.Text
                FNTbl("Precio") = FormatNumber(TexPrecio.Text, CantidadDecimalPrecio)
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
                CmbDuplaPrecioLista.Items.Add(CmbLista.Text & Separador & CmbProducto.Text)
                ' Cambiar el nombre
                CambioInterno = True
                CmbDuplaPrecioLista.Text = CmbLista.Text & Separador & CmbProducto.Text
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
            If CmbDuplaPrecioLista.Text = "" Then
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
                    SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & CmbLista.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Registrar las modificaciones
                    FTbl("NombreListaPrecio") = CmbLista.Text
                    FTbl("NombreProducto") = CmbProducto.Text
                    FTbl("Precio") = FormatNumber(TexPrecio.Text, CantidadDecimalPrecio)
                    FTbl("Observacion") = TexObservacion.Text
                    FTbl("Usuario") = UsuarioActual
                    ' datos a base
                    BDTbl.Update(TTbl)
                    TTbl.AcceptChanges()
                    ' Indicar que fue con éxito
                    MessageBox.Show(CmtModificado, CmtTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' Saber si se modificó la clave primaria
                    If CmbLista.Text & Separador & CmbProducto.Text <> CmbDuplaPrecioLista.Text Then
                        ' Cambió el nombre
                        ' Modificar la lista y seleccionar el nuevo
                        CambioInterno = True
                        CmbDuplaPrecioLista.Items.Add(CmbLista.Text & Separador & CmbProducto.Text)
                        CmbDuplaPrecioLista.Items.Remove(CmbDuplaPrecioLista.Text)
                        CmbDuplaPrecioLista.Text = CmbLista.Text & Separador & CmbProducto.Text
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

    Private Sub CmbDuplaPrecioLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbDuplaPrecioLista.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NPrecioLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TexPrecio_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPrecio.KeyPress
        SubCondicionNumeroReal(TexPrecio, e.KeyChar)
    End Sub

    Private Sub CmbProducto_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProducto.KeyUp
        Dim Ciclo As Int32
        Try
            If CmbProducto.Text <> "" Then
                ' tabla por selección
                SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto LIKE '%" & CmbProducto.Text & "%'")
            Else
                ' Todos
                SubAbrirTblBD("SELECT * FROM VProducto")
            End If
            ' combinada producto
            CmbProducto.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbProducto.Items.Add(FTbl("NombreProducto").ToString)
            Next
            CmbProducto.SelectionStart = CmbProducto.Text.Length
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
