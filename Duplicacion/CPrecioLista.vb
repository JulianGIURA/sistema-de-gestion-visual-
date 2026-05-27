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
    Public WithEvents BotonEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Friend WithEvents EtiquetaUsuario As System.Windows.Forms.Label
    Friend WithEvents TextoUsuario As System.Windows.Forms.TextBox
    Friend WithEvents DisenoPrecioLista As System.Windows.Forms.GroupBox
    Friend WithEvents EtiquetaObervacion As System.Windows.Forms.Label
    Friend WithEvents EtiquetaProducto As System.Windows.Forms.Label
    Friend WithEvents EtiquetaLista As System.Windows.Forms.Label
    Friend WithEvents EtiquetaPrecio As System.Windows.Forms.Label
    Friend WithEvents CombinadaLista As System.Windows.Forms.ComboBox
    Friend WithEvents TextoPrecio As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaDuplaPrecioLista As System.Windows.Forms.Label
    Friend WithEvents CombinadaDuplaPrecioLista As System.Windows.Forms.ComboBox
    Friend WithEvents CombinadaProducto As System.Windows.Forms.ComboBox
    Friend WithEvents TextoObservacion As System.Windows.Forms.TextBox
    Public WithEvents BotonModificar As System.Windows.Forms.Button
    Public WithEvents BotonNuevo As System.Windows.Forms.Button
    Public WithEvents BotonCerrar As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BotonEliminar = New System.Windows.Forms.Button
        Me.BotonNuevo = New System.Windows.Forms.Button
        Me.BotonModificar = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.BotonCerrar = New System.Windows.Forms.Button
        Me.Imagen2 = New System.Windows.Forms.PictureBox
        Me.EtiquetaUsuario = New System.Windows.Forms.Label
        Me.TextoUsuario = New System.Windows.Forms.TextBox
        Me.DisenoPrecioLista = New System.Windows.Forms.GroupBox
        Me.EtiquetaObervacion = New System.Windows.Forms.Label
        Me.TextoObservacion = New System.Windows.Forms.TextBox
        Me.EtiquetaProducto = New System.Windows.Forms.Label
        Me.CombinadaProducto = New System.Windows.Forms.ComboBox
        Me.EtiquetaLista = New System.Windows.Forms.Label
        Me.EtiquetaPrecio = New System.Windows.Forms.Label
        Me.CombinadaLista = New System.Windows.Forms.ComboBox
        Me.TextoPrecio = New System.Windows.Forms.TextBox
        Me.EtiquetaDuplaPrecioLista = New System.Windows.Forms.Label
        Me.CombinadaDuplaPrecioLista = New System.Windows.Forms.ComboBox
        Me.DisenoPrecioLista.SuspendLayout()
        Me.SuspendLayout()
        '
        'BotonEliminar
        '
        Me.BotonEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonEliminar.BackColor = System.Drawing.SystemColors.Control
        Me.BotonEliminar.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonEliminar.Enabled = False
        Me.BotonEliminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonEliminar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonEliminar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonEliminar.Location = New System.Drawing.Point(504, 224)
        Me.BotonEliminar.Name = "BotonEliminar"
        Me.BotonEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonEliminar.Size = New System.Drawing.Size(104, 25)
        Me.BotonEliminar.TabIndex = 7
        Me.BotonEliminar.Text = "&Eliminar precio"
        '
        'BotonNuevo
        '
        Me.BotonNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonNuevo.BackColor = System.Drawing.SystemColors.Control
        Me.BotonNuevo.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonNuevo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonNuevo.Location = New System.Drawing.Point(504, 144)
        Me.BotonNuevo.Name = "BotonNuevo"
        Me.BotonNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonNuevo.Size = New System.Drawing.Size(104, 25)
        Me.BotonNuevo.TabIndex = 6
        Me.BotonNuevo.Text = "&Nuevo precio"
        '
        'BotonModificar
        '
        Me.BotonModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonModificar.BackColor = System.Drawing.SystemColors.Control
        Me.BotonModificar.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonModificar.Enabled = False
        Me.BotonModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonModificar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonModificar.Location = New System.Drawing.Point(504, 56)
        Me.BotonModificar.Name = "BotonModificar"
        Me.BotonModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonModificar.Size = New System.Drawing.Size(104, 32)
        Me.BotonModificar.TabIndex = 5
        Me.BotonModificar.Text = "&Modificar precio"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(544, 184)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 33)
        Me.Imagen4.TabIndex = 88
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(544, 104)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 89
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(544, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 90
        Me.Imagen1.TabStop = False
        '
        'BotonCerrar
        '
        Me.BotonCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonCerrar.BackColor = System.Drawing.SystemColors.Control
        Me.BotonCerrar.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BotonCerrar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonCerrar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonCerrar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonCerrar.Location = New System.Drawing.Point(504, 312)
        Me.BotonCerrar.Name = "BotonCerrar"
        Me.BotonCerrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonCerrar.Size = New System.Drawing.Size(104, 25)
        Me.BotonCerrar.TabIndex = 8
        Me.BotonCerrar.Text = "&Cerrar ventana"
        '
        'Imagen2
        '
        Me.Imagen2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen2.Location = New System.Drawing.Point(544, 272)
        Me.Imagen2.Name = "Imagen2"
        Me.Imagen2.Size = New System.Drawing.Size(32, 32)
        Me.Imagen2.TabIndex = 84
        Me.Imagen2.TabStop = False
        '
        'EtiquetaUsuario
        '
        Me.EtiquetaUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaUsuario.AutoSize = True
        Me.EtiquetaUsuario.Location = New System.Drawing.Point(16, 304)
        Me.EtiquetaUsuario.Name = "EtiquetaUsuario"
        Me.EtiquetaUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EtiquetaUsuario.TabIndex = 126
        Me.EtiquetaUsuario.Text = "Ultimo usuario modificó :"
        '
        'TextoUsuario
        '
        Me.TextoUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TextoUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TextoUsuario.Location = New System.Drawing.Point(192, 304)
        Me.TextoUsuario.Name = "TextoUsuario"
        Me.TextoUsuario.ReadOnly = True
        Me.TextoUsuario.Size = New System.Drawing.Size(280, 20)
        Me.TextoUsuario.TabIndex = 125
        Me.TextoUsuario.Text = ""
        '
        'DisenoPrecioLista
        '
        Me.DisenoPrecioLista.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisenoPrecioLista.Controls.Add(Me.EtiquetaObervacion)
        Me.DisenoPrecioLista.Controls.Add(Me.TextoObservacion)
        Me.DisenoPrecioLista.Controls.Add(Me.EtiquetaProducto)
        Me.DisenoPrecioLista.Controls.Add(Me.CombinadaProducto)
        Me.DisenoPrecioLista.Controls.Add(Me.EtiquetaLista)
        Me.DisenoPrecioLista.Controls.Add(Me.EtiquetaPrecio)
        Me.DisenoPrecioLista.Controls.Add(Me.CombinadaLista)
        Me.DisenoPrecioLista.Controls.Add(Me.TextoPrecio)
        Me.DisenoPrecioLista.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisenoPrecioLista.Location = New System.Drawing.Point(16, 48)
        Me.DisenoPrecioLista.Name = "DisenoPrecioLista"
        Me.DisenoPrecioLista.Size = New System.Drawing.Size(472, 240)
        Me.DisenoPrecioLista.TabIndex = 127
        Me.DisenoPrecioLista.TabStop = False
        Me.DisenoPrecioLista.Text = "Precio por lista activa"
        '
        'EtiquetaObervacion
        '
        Me.EtiquetaObervacion.AutoSize = True
        Me.EtiquetaObervacion.Location = New System.Drawing.Point(24, 152)
        Me.EtiquetaObervacion.Name = "EtiquetaObervacion"
        Me.EtiquetaObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EtiquetaObervacion.TabIndex = 136
        Me.EtiquetaObervacion.Text = "Observaciones :"
        '
        'TextoObservacion
        '
        Me.TextoObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoObservacion.Location = New System.Drawing.Point(16, 168)
        Me.TextoObservacion.MaxLength = 150
        Me.TextoObservacion.Name = "TextoObservacion"
        Me.TextoObservacion.Size = New System.Drawing.Size(440, 20)
        Me.TextoObservacion.TabIndex = 4
        Me.TextoObservacion.Text = ""
        '
        'EtiquetaProducto
        '
        Me.EtiquetaProducto.AutoSize = True
        Me.EtiquetaProducto.Location = New System.Drawing.Point(16, 80)
        Me.EtiquetaProducto.Name = "EtiquetaProducto"
        Me.EtiquetaProducto.Size = New System.Drawing.Size(125, 16)
        Me.EtiquetaProducto.TabIndex = 134
        Me.EtiquetaProducto.Text = "Selección producto (R) :"
        '
        'CombinadaProducto
        '
        Me.CombinadaProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaProducto.Location = New System.Drawing.Point(176, 80)
        Me.CombinadaProducto.Name = "CombinadaProducto"
        Me.CombinadaProducto.Size = New System.Drawing.Size(280, 21)
        Me.CombinadaProducto.Sorted = True
        Me.CombinadaProducto.TabIndex = 2
        '
        'EtiquetaLista
        '
        Me.EtiquetaLista.AutoSize = True
        Me.EtiquetaLista.Location = New System.Drawing.Point(16, 40)
        Me.EtiquetaLista.Name = "EtiquetaLista"
        Me.EtiquetaLista.Size = New System.Drawing.Size(157, 16)
        Me.EtiquetaLista.TabIndex = 132
        Me.EtiquetaLista.Text = "Selección lista de precios (R) :"
        '
        'EtiquetaPrecio
        '
        Me.EtiquetaPrecio.AutoSize = True
        Me.EtiquetaPrecio.Location = New System.Drawing.Point(16, 120)
        Me.EtiquetaPrecio.Name = "EtiquetaPrecio"
        Me.EtiquetaPrecio.Size = New System.Drawing.Size(61, 16)
        Me.EtiquetaPrecio.TabIndex = 130
        Me.EtiquetaPrecio.Text = "Precio (R) :"
        '
        'CombinadaLista
        '
        Me.CombinadaLista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CombinadaLista.Location = New System.Drawing.Point(176, 40)
        Me.CombinadaLista.Name = "CombinadaLista"
        Me.CombinadaLista.Size = New System.Drawing.Size(280, 21)
        Me.CombinadaLista.Sorted = True
        Me.CombinadaLista.TabIndex = 1
        '
        'TextoPrecio
        '
        Me.TextoPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoPrecio.Location = New System.Drawing.Point(176, 120)
        Me.TextoPrecio.Name = "TextoPrecio"
        Me.TextoPrecio.Size = New System.Drawing.Size(112, 20)
        Me.TextoPrecio.TabIndex = 3
        Me.TextoPrecio.Text = ""
        '
        'EtiquetaDuplaPrecioLista
        '
        Me.EtiquetaDuplaPrecioLista.AutoSize = True
        Me.EtiquetaDuplaPrecioLista.Location = New System.Drawing.Point(16, 16)
        Me.EtiquetaDuplaPrecioLista.Name = "EtiquetaDuplaPrecioLista"
        Me.EtiquetaDuplaPrecioLista.Size = New System.Drawing.Size(136, 16)
        Me.EtiquetaDuplaPrecioLista.TabIndex = 134
        Me.EtiquetaDuplaPrecioLista.Text = "Selección precio por lista :"
        '
        'CombinadaDuplaPrecioLista
        '
        Me.CombinadaDuplaPrecioLista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaDuplaPrecioLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CombinadaDuplaPrecioLista.Location = New System.Drawing.Point(152, 16)
        Me.CombinadaDuplaPrecioLista.Name = "CombinadaDuplaPrecioLista"
        Me.CombinadaDuplaPrecioLista.Size = New System.Drawing.Size(336, 21)
        Me.CombinadaDuplaPrecioLista.Sorted = True
        Me.CombinadaDuplaPrecioLista.TabIndex = 0
        '
        'NPrecioLista
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.CancelButton = Me.BotonCerrar
        Me.ClientSize = New System.Drawing.Size(624, 350)
        Me.Controls.Add(Me.EtiquetaDuplaPrecioLista)
        Me.Controls.Add(Me.EtiquetaUsuario)
        Me.Controls.Add(Me.TextoUsuario)
        Me.Controls.Add(Me.CombinadaDuplaPrecioLista)
        Me.Controls.Add(Me.DisenoPrecioLista)
        Me.Controls.Add(Me.BotonEliminar)
        Me.Controls.Add(Me.BotonNuevo)
        Me.Controls.Add(Me.BotonModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.BotonCerrar)
        Me.Controls.Add(Me.Imagen2)
        Me.MaximizeBox = False
        Me.Name = "NPrecioLista"
        Me.Text = "Nuevo/Modificar/Eliminar Precios por lista"
        Me.DisenoPrecioLista.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionPrecioLista As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub TextoPrecio_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TextoPrecio, KeyAscii)
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub

    Private Sub PLista_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Iconos
        SubIconVentana(Me, "Money-2")
        SubIconNuevoModificarEliminar(Imagen2, Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionPrecioLista = ""

    End Sub

    Private Sub NPrecioLista_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        ' Declaración variables
        Dim Ciclo As Int32
        ' Abrir tabla
        On Error Resume Next
        SubAbrirTablaBD("SELECT * FROM VListaPrecioPorLista")
        SubAbrirTablaBD2("SELECT * FROM VListaPrecio")
        SubAbrirTablaBD3("SELECT * FROM VProducto")
        ' Saber si hubo error
        If FnErrorADONET(Me) Then Exit Sub
        ' Limpiar controles
        SubLimpiarTexto()
        ' Cargar combinada precios por lista
        CombinadaDuplaPrecioLista.Items.Clear()
        For Ciclo = 0 To TTabla.Rows.Count - 1
            Dim FTabla As DataRow = TTabla.Rows(Ciclo)
            CombinadaDuplaPrecioLista.Items.Add(FTabla("NombreListaPrecio").ToString & Separador & FTabla("NombreProducto").ToString)
        Next
        ' Cargar combinada de listas
        CombinadaLista.Items.Clear()
        For Ciclo = 0 To TTabla2.Rows.Count - 1
            Dim FTabla2 As DataRow = TTabla2.Rows(Ciclo)
            CombinadaLista.Items.Add(FTabla2("NombreListaPrecio").ToString)
        Next
        ' Cargar combinada de productos
        CombinadaProducto.Items.Clear()
        For Ciclo = 0 To TTabla3.Rows.Count - 1
            Dim FTabla3 As DataRow = TTabla3.Rows(Ciclo)
            CombinadaProducto.Items.Add(FTabla3("NombreProducto").ToString)
        Next
        On Error GoTo 0
        If SeleccionPrecioLista <> "" Then
            CambioInterno = True
            On Error Resume Next
            CombinadaDuplaPrecioLista.Text = SeleccionPrecioLista
            On Error GoTo 0
            CambioInterno = False
        End If
        ' Inicialización
        DatosNoGuardados = False
    End Sub

    Private Sub CombinadaDuplaPrecioLista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaDuplaPrecioLista.SelectedIndexChanged
        Dim Continuar As Boolean
        ' En caso de no ser nulo, pasar valores a pantalla
        If CombinadaDuplaPrecioLista.Text <> "" And Not CambioInterno Then
            ' Verifcar que no haya datos sin registrar
            If DatosNoGuardados Then
                If MessageBox.Show(LeyendaNoGuardado, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    Continuar = False
                Else
                    Continuar = True
                End If
            Else
                Continuar = True
            End If
            If Continuar Then
                ' Al no querer salvar los cambios, traemos la nueva informacion
                Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
                On Error Resume Next
                ' Abrir tabla
                SubAbrirTablaBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & Mid(CombinadaDuplaPrecioLista.Text, 1, InStr(CombinadaDuplaPrecioLista.Text, Separador) - 1) & "' AND NombreProducto = '" & Mid(CombinadaDuplaPrecioLista.Text, InStr(CombinadaDuplaPrecioLista.Text, Separador) + 3, Len(CombinadaDuplaPrecioLista.Text) - InStr(CombinadaDuplaPrecioLista.Text, Separador)) & "'")
                ' Saber si hubo error
                If Not FnErrorADONET(Me) Then
                    ' Si no hubo error se sigue
                    Dim FTabla As DataRow = TTabla.Rows(0)
                    If CBool(Err.Number) Then
                        MessageBox.Show(LeyendaRegistroNoExiste & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Pasar datos a pantalla
                        CombinadaLista.Text = FTabla("NombreListaPrecio").ToString
                        CombinadaProducto.Text = FTabla("NombreProducto").ToString
                        TextoPrecio.Text = FTabla("Precio").ToString
                        TextoObservacion.Text = FTabla("Observacion").ToString
                        TextoUsuario.Text = FTabla("Usuario").ToString
                        ' Deshabilitar la funcion no guardados
                        DatosNoGuardados = False
                        ' Llevar foco a caja de texto
                        CombinadaLista.Focus()
                    End If
                End If
                On Error GoTo 0
                Me.Cursor = System.Windows.Forms.Cursors.Default
            End If
        End If
        ' Activar botón modificar en caso de haber algo seleccionado
        If CombinadaDuplaPrecioLista.Text = "" Then
            BotonModificar.Enabled = False
            BotonEliminar.Enabled = False
        Else
            BotonModificar.Enabled = True
            BotonEliminar.Enabled = True
        End If
        ' Indicar selección
        SeleccionPrecioLista = CombinadaDuplaPrecioLista.Text
    End Sub

    Private Sub SubLimpiarTexto()
        ' Limpiar los controles
        CombinadaLista.Text = ""
        CombinadaProducto.Text = ""
        TextoPrecio.Text = ""
        TextoObservacion.Text = ""
        TextoUsuario.Text = ""
    End Sub

    Private Sub NPrecioLista_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(LeyendaNoGuardado, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                ' Anular la salida
                e.Cancel = True
            End If
        End If
        If Not e.Cancel Then
            CType(Me.MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(4).Enabled = True
            CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        End If
    End Sub

    Private Sub CombinadaProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaProducto.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CombinadaLista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaLista.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoPrecio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoPrecio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TextoObservacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextoObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub BotonEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonEliminar.Click
        ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
        If CombinadaDuplaPrecioLista.Text = "" Then
            ' La combinada está vacía, no es posible eliminar
            MessageBox.Show(LeyendaImposibleEliminar, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' Preguntar para confirmar la eliminación
            If MessageBox.Show(LeyendaEliminar & "el precio de la lista " & StrConv(CombinadaLista.Text, VbStrConv.UpperCase) & " y el producto " & StrConv(CombinadaProducto.Text, VbStrConv.UpperCase) & LeyendaPermanente, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                'If MsgBox(LeyendaEliminar & "el hijo   " & StrConv(GrillaHijo.get_TextMatrix(GrillaHijo.RowSel, 1), VbStrConv.UpperCase) & "   del empleado   " & StrConv(SeleccionEmpleado, VbStrConv.UpperCase) & LeyendaPermanente, MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question + MsgBoxStyle.ApplicationModal) = MsgBoxResult.Yes Then
                On Error Resume Next
                SubAbrirTablaBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & CombinadaLista.Text & "' AND NombreProducto = '" & CombinadaProducto.Text & "'")
                ' Saber si hubo error
                If Not FnErrorADONET(Me) Then
                    ' Saber existencia de registro
                    Dim FTabla As DataRow = TTabla.Rows(0)
                    If CBool(Err.Number) Then
                        MessageBox.Show(LeyendaRegistroNoExisteEliminar & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Eliminar registro
                        FTabla.Delete()
                        BDTabla.Update(TTabla)
                        TTabla.AcceptChanges()
                        If CBool(Err.Number) Then
                            ' Hubo error
                            MessageBox.Show(LeyendaNoEliminado & Err.Description, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            ' Borrar registro en pantalla
                            SubLimpiarTexto()
                            ' Borrar el banco en la combinada
                            CombinadaDuplaPrecioLista.Items.Remove(CombinadaDuplaPrecioLista.Text)
                            ' Indicar que fue con éxito
                            MessageBox.Show(LeyendaEliminado, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            ' Deshabilitar la funcion no guardados
                            DatosNoGuardados = False
                        End If
                    End If
                End If
                On Error GoTo 0
            End If
        End If
    End Sub

    Private Sub BotonNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonNuevo.Click
        Dim Continuar As Boolean
        ' Si la combinada de seleccion de precio por lista no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
        ' Saber también si está configurado preguntar
        If CombinadaDuplaPrecioLista.Text <> "" And PreguntarCrearModificar Then
            ' La combinada no está vacía y configurado para preguntar
            ' Preguntar por las dudas
            If MessageBox.Show(LeyendaPreguntaCrear, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                Continuar = True
            Else
                Continuar = False
            End If
        Else
            Continuar = True
        End If
        ' Si el usuario decidió continuar, se sigue con el proceso
        If Continuar Then
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            On Error Resume Next
            ' Abrir tabla
            SubAbrirTablaBD("SELECT * FROM VListaPrecioPorLista")
            ' Saber si hubo error
            If Not FnErrorADONET(Me) Then
                ' Si no hubo error se sigue
                Dim FNTabla As DataRow = TTabla.NewRow()
                If CBool(Err.Number) Then
                    MessageBox.Show(LeyendaNoCrearRegistro & Err.Description, _
                                    LeyendaTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    FNTabla("NombreListaPrecio") = CombinadaLista.Text
                    FNTabla("NombreProducto") = CombinadaProducto.Text
                    FNTabla("Precio") = TextoPrecio.Text
                    FNTabla("Observacion") = TextoObservacion.Text
                    FNTabla("Usuario") = UsuarioActual
                    If Not CBool(Err.Number) Then
                        ' Añadir la nueva fila a la tabla
                        TTabla.Rows.Add(FNTabla)
                        ' Guardar físicamente los datos en la base
                        BDTabla.Update(TTabla)
                        TTabla.AcceptChanges()
                        If CBool(Err.Number) Then
                            MessageBox.Show(LeyendaNoCreado & Err.Description, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            MessageBox.Show(LeyendaCreado, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                            ' Ingresar valor a combinada
                            CombinadaDuplaPrecioLista.Items.Add(CombinadaLista.Text & Separador & CombinadaProducto.Text)
                            ' Cambiar el nombre
                            CambioInterno = True
                            CombinadaDuplaPrecioLista.Text = CombinadaLista.Text & Separador & CombinadaProducto.Text
                            CambioInterno = False
                            ' Deshabilitar la funcion no guardados
                            DatosNoGuardados = False
                        End If
                    Else
                        MessageBox.Show(LeyendaErrorDato & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
            On Error GoTo 0
            Me.Cursor = System.Windows.Forms.Cursors.Default
        End If
    End Sub

    Private Sub BotonModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonModificar.Click
        Dim Continuar As Boolean
        ' Si la combinada de seleccion está vacía, no es posible grabar la modificación
        If CombinadaDuplaPrecioLista.Text = "" Then
            ' La combinada está vacía, no es posible modificar
            MessageBox.Show(LeyendaImposibleModificar, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' En caso de estar configurado, confirmar modificación
            If PreguntarCrearModificar Then
                ' Preguntar por las dudas
                If MessageBox.Show(LeyendaPreguntaModificar, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    Continuar = True
                Else
                    Continuar = False
                End If
            Else
                Continuar = True
            End If
            ' Si el usuario decidió continuar, se sigue con el proceso
            If Continuar Then
                Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
                On Error Resume Next
                ' Abrir tabla
                SubAbrirTablaBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & CombinadaLista.Text & "' AND NombreProducto = '" & CombinadaProducto.Text & "'")
                ' Saber si hubo error
                If Not FnErrorADONET(Me) Then
                    ' Si no hubo error se sigue
                    Dim FTabla As DataRow = TTabla.Rows(0)
                    If CBool(Err.Number) Then
                        MessageBox.Show(LeyendaRegistroNoExisteModificar & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Registrar las modificaciones
                        FTabla("NombreListaPrecio") = CombinadaLista.Text
                        FTabla("NombreProducto") = CombinadaProducto.Text
                        FTabla("Precio") = TextoPrecio.Text
                        FTabla("Observacion") = TextoObservacion.Text
                        FTabla("Usuario") = UsuarioActual
                        If CBool(Err.Number) Then
                            MessageBox.Show(LeyendaErrorDato & Err.Description, _
                                            LeyendaTituloMensaje, _
                                            MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Else
                            ' Pasar datos a base
                            BDTabla.Update(TTabla)
                            TTabla.AcceptChanges()
                            If CBool(Err.Number) Then
                                ' Hubo error
                                MessageBox.Show(LeyendaNoModificado & Err.Description, _
                                                LeyendaTituloMensaje, _
                                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Else
                                ' Indicar que fue con éxito
                                MessageBox.Show(LeyendaModificado, _
                                                LeyendaTituloMensaje, _
                                                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                                ' Saber si se modificó la clave primaria
                                If CombinadaLista.Text & Separador & CombinadaProducto.Text <> CombinadaDuplaPrecioLista.Text Then
                                    ' Cambió el nombre
                                    ' Modificar la lista y seleccionar el nuevo
                                    CambioInterno = True
                                    CombinadaDuplaPrecioLista.Items.Add(CombinadaLista.Text & Separador & CombinadaProducto.Text)
                                    CombinadaDuplaPrecioLista.Items.Remove(CombinadaDuplaPrecioLista.Text)
                                    CombinadaDuplaPrecioLista.Text = CombinadaLista.Text & Separador & CombinadaProducto.Text
                                    CambioInterno = False
                                End If
                                ' Deshabilitar la funcion no guardados
                                DatosNoGuardados = False
                            End If
                        End If
                    End If
                End If
                On Error GoTo 0
                Me.Cursor = System.Windows.Forms.Cursors.Default
            End If
        End If
    End Sub

    Private Sub BotonCerrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonCerrar.Click
        Me.Close()
    End Sub

    Private Sub BotonCerrar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonCerrar.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaCerrarVentana
    End Sub

    Private Sub BotonModificar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonModificar.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaModificarRegistro
    End Sub

    Private Sub BotonNuevo_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonNuevo.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaNuevoRegistro
    End Sub

    Private Sub BotonEliminar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BotonEliminar.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaPresione & LeyendaEliminarRegistro
    End Sub

    Private Sub CombinadaDuplaPrecioLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CombinadaDuplaPrecioLista.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaSeleccionRegistro
    End Sub

    Private Sub NPrecioLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        ' Borrar los posibles mensajes en barra de estado
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TextoPrecio_KeyPress1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextoPrecio.KeyPress
        Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TextoPrecio, KeyAscii)
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub

    Private Sub CombinadaProducto_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CombinadaProducto.KeyUp
        ' En este sub se coloca la lista de productos que coinciden con las palabras ingresadas
        Dim Ciclo As Int32
        If CombinadaProducto.Text <> "" Then
            On Error Resume Next
            ' Abrir tabla
            SubAbrirTablaBD("SELECT * FROM VProducto WHERE NombreProducto LIKE '%" & CombinadaProducto.Text & "%'")
            ' Saber si hubo error
            If Not FnErrorADONET(Me) Then
                ' Cargar combinada producto
                CombinadaProducto.Items.Clear()
                For Ciclo = 0 To TTabla.Rows.Count - 1
                    Dim FTabla As DataRow = TTabla.Rows(Ciclo)
                    CombinadaProducto.Items.Add(FTabla("NombreProducto").ToString)
                Next
            End If
            On Error GoTo 0
        End If
    End Sub
End Class
