Public Class NPrecioCliente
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
    Friend WithEvents DisPrecioCliente As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents EqtCliente As System.Windows.Forms.Label
    Friend WithEvents EqtPrecio As System.Windows.Forms.Label
    Friend WithEvents CmbCliente As System.Windows.Forms.ComboBox
    Friend WithEvents TexPrecio As System.Windows.Forms.TextBox
    Friend WithEvents EqtDuplaPrecioCliente As System.Windows.Forms.Label
    Friend WithEvents CmbDuplaPrecioCliente As System.Windows.Forms.ComboBox
    Friend WithEvents CmbProducto As System.Windows.Forms.ComboBox
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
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
        Me.DisPrecioCliente = New System.Windows.Forms.GroupBox
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacion = New System.Windows.Forms.TextBox
        Me.EqtProducto = New System.Windows.Forms.Label
        Me.CmbProducto = New System.Windows.Forms.ComboBox
        Me.EqtCliente = New System.Windows.Forms.Label
        Me.EqtPrecio = New System.Windows.Forms.Label
        Me.CmbCliente = New System.Windows.Forms.ComboBox
        Me.TexPrecio = New System.Windows.Forms.TextBox
        Me.EqtDuplaPrecioCliente = New System.Windows.Forms.Label
        Me.CmbDuplaPrecioCliente = New System.Windows.Forms.ComboBox
        Me.DisPrecioCliente.SuspendLayout()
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
        Me.BtnEliminar.Location = New System.Drawing.Point(472, 224)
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
        Me.BtnNuevo.Location = New System.Drawing.Point(472, 144)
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
        Me.BtnModificar.Location = New System.Drawing.Point(472, 56)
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
        Me.Imagen4.Location = New System.Drawing.Point(512, 184)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 33)
        Me.Imagen4.TabIndex = 102
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(512, 104)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 103
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(512, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 104
        Me.Imagen1.TabStop = False
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 312)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 124
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 312)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(264, 20)
        Me.TexUsuario.TabIndex = 123
        Me.TexUsuario.Text = ""
        '
        'DisPrecioCliente
        '
        Me.DisPrecioCliente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisPrecioCliente.Controls.Add(Me.DisComentario)
        Me.DisPrecioCliente.Controls.Add(Me.EqtObervacion)
        Me.DisPrecioCliente.Controls.Add(Me.TexObservacion)
        Me.DisPrecioCliente.Controls.Add(Me.EqtProducto)
        Me.DisPrecioCliente.Controls.Add(Me.CmbProducto)
        Me.DisPrecioCliente.Controls.Add(Me.EqtCliente)
        Me.DisPrecioCliente.Controls.Add(Me.EqtPrecio)
        Me.DisPrecioCliente.Controls.Add(Me.CmbCliente)
        Me.DisPrecioCliente.Controls.Add(Me.TexPrecio)
        Me.DisPrecioCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisPrecioCliente.Location = New System.Drawing.Point(16, 56)
        Me.DisPrecioCliente.Name = "DisPrecioCliente"
        Me.DisPrecioCliente.Size = New System.Drawing.Size(440, 248)
        Me.DisPrecioCliente.TabIndex = 125
        Me.DisPrecioCliente.TabStop = False
        Me.DisPrecioCliente.Text = "Precios por cliente activo"
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(16, 176)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(408, 64)
        Me.DisComentario.TabIndex = 139
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(16, 24)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(384, 32)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Los precios se ingresan sin impuestos, y con los decimales configurados en la con" & _
        "figuración general del software de cada usuario."
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 136)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EqtObervacion.TabIndex = 138
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 152)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(408, 20)
        Me.TexObservacion.TabIndex = 4
        Me.TexObservacion.Text = ""
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(16, 64)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(125, 16)
        Me.EqtProducto.TabIndex = 136
        Me.EqtProducto.Text = "Selección producto (R) :"
        '
        'CmbProducto
        '
        Me.CmbProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProducto.Location = New System.Drawing.Point(176, 64)
        Me.CmbProducto.Name = "CmbProducto"
        Me.CmbProducto.Size = New System.Drawing.Size(248, 21)
        Me.CmbProducto.Sorted = True
        Me.CmbProducto.TabIndex = 2
        '
        'EqtCliente
        '
        Me.EqtCliente.AutoSize = True
        Me.EqtCliente.Location = New System.Drawing.Point(16, 24)
        Me.EqtCliente.Name = "EqtCliente"
        Me.EqtCliente.Size = New System.Drawing.Size(114, 16)
        Me.EqtCliente.TabIndex = 134
        Me.EqtCliente.Text = "Selección cliente (R) :"
        '
        'EqtPrecio
        '
        Me.EqtPrecio.AutoSize = True
        Me.EqtPrecio.Location = New System.Drawing.Point(16, 104)
        Me.EqtPrecio.Name = "EqtPrecio"
        Me.EqtPrecio.Size = New System.Drawing.Size(61, 16)
        Me.EqtPrecio.TabIndex = 132
        Me.EqtPrecio.Text = "Precio (R) :"
        '
        'CmbCliente
        '
        Me.CmbCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbCliente.Location = New System.Drawing.Point(176, 24)
        Me.CmbCliente.Name = "CmbCliente"
        Me.CmbCliente.Size = New System.Drawing.Size(248, 21)
        Me.CmbCliente.Sorted = True
        Me.CmbCliente.TabIndex = 1
        '
        'TexPrecio
        '
        Me.TexPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrecio.Location = New System.Drawing.Point(176, 104)
        Me.TexPrecio.Name = "TexPrecio"
        Me.TexPrecio.Size = New System.Drawing.Size(112, 20)
        Me.TexPrecio.TabIndex = 3
        Me.TexPrecio.Text = ""
        Me.TexPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtDuplaPrecioCliente
        '
        Me.EqtDuplaPrecioCliente.AutoSize = True
        Me.EqtDuplaPrecioCliente.Location = New System.Drawing.Point(16, 16)
        Me.EqtDuplaPrecioCliente.Name = "EqtDuplaPrecioCliente"
        Me.EqtDuplaPrecioCliente.Size = New System.Drawing.Size(149, 16)
        Me.EqtDuplaPrecioCliente.TabIndex = 136
        Me.EqtDuplaPrecioCliente.Text = "Selección precio por cliente :"
        '
        'CmbDuplaPrecioCliente
        '
        Me.CmbDuplaPrecioCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDuplaPrecioCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDuplaPrecioCliente.Location = New System.Drawing.Point(168, 16)
        Me.CmbDuplaPrecioCliente.Name = "CmbDuplaPrecioCliente"
        Me.CmbDuplaPrecioCliente.Size = New System.Drawing.Size(288, 21)
        Me.CmbDuplaPrecioCliente.Sorted = True
        Me.CmbDuplaPrecioCliente.TabIndex = 0
        '
        'NPrecioCliente
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(592, 350)
        Me.Controls.Add(Me.EqtDuplaPrecioCliente)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbDuplaPrecioCliente)
        Me.Controls.Add(Me.DisPrecioCliente)
        Me.Controls.Add(Me.BtnEliminar)
        Me.Controls.Add(Me.BtnNuevo)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "NPrecioCliente"
        Me.Text = "Nuevo/Modificar/Eliminar precios por cliente"
        Me.DisPrecioCliente.ResumeLayout(False)
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Dim SeleccionPrecioCliente As String
  Dim CambioInterno As Boolean
  Dim DatosNoGuardados As Boolean

  Private Sub NPrecioCliente_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    ' Icono ventana
    SubIconVentana(Me, "Money-2")
    SubIconNuevoModificarEliminar(Imagen1, Imagen4, Imagen3)
    ' Manejo de datos combinada
    CambioInterno = False
    SeleccionPrecioCliente = ""

  End Sub

  Private Sub NPrecioCliente_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try

      If VentaTec.TmrBloqueo.Enabled Then
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Start()
      End If

      SubAbrirTblBD("SELECT * FROM VListaPrecioPorCliente")
      SubAbrirTblBD2("SELECT * FROM VCliente")
      SubAbrirTblBD3("SELECT * FROM VProducto")
      ' ATENCION: SI LIMPIAMOS LOS CONTROLES, QUEDA SELECCION Y NO LOS DATOS
      '' Limpiar controles
      'SubLimpiarTex()
      ' combinada de precios por cliente
      CmbDuplaPrecioCliente.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbDuplaPrecioCliente.Items.Add(FTbl("NombreCliente").ToString & Separador & FTbl("NombreProducto").ToString)
      Next
      ' combinada de clientes
      CmbCliente.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        CmbCliente.Items.Add(FTbl2("NombreCliente").ToString)
      Next
      ' combinada de producto
      CmbProducto.Items.Clear()
      For Ciclo = 0 To TTbl3.Rows.Count - 1
        Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
        CmbProducto.Items.Add(FTbl3("NombreProducto").ToString)
      Next
      If SeleccionPrecioCliente <> "" Then
        CambioInterno = True
        CmbDuplaPrecioCliente.Text = SeleccionPrecioCliente
        CambioInterno = False
      End If
      ' inicialización
      DatosNoGuardados = False
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbDuplaPrecioCliente_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbDuplaPrecioCliente.SelectedIndexChanged
    Dim Continuar As Boolean = True
    Try
      ' En caso de no ser nulo, pasar valores a pantalla
      If CmbDuplaPrecioCliente.Text <> "" And Not CambioInterno Then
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
          SubAbrirTblBD("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & Mid(CmbDuplaPrecioCliente.Text, 1, InStr(CmbDuplaPrecioCliente.Text, Separador) - 1) & "' AND NombreProducto = '" & Mid(CmbDuplaPrecioCliente.Text, InStr(CmbDuplaPrecioCliente.Text, Separador) + 3, Len(CmbDuplaPrecioCliente.Text) - InStr(CmbDuplaPrecioCliente.Text, Separador)) & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' visualizar datos
          CmbCliente.Text = FTbl("NombreCliente").ToString
          CmbProducto.Text = FTbl("NombreProducto").ToString
          TexPrecio.Text = FormatNumber(FTbl("Precio").ToString, CantidadDecimalPrecio)
          TexObservacion.Text = FTbl("Observacion").ToString
          TexUsuario.Text = FTbl("Usuario").ToString
          ' Deshabilitar la funcion no guardados
          DatosNoGuardados = False
          ' Llevar foco a caja de texto
          CmbCliente.Focus()
          Cursor = Cursors.Default
        End If
      End If
      ' Activar botón modificar en caso de haber algo seleccionado
      If CmbDuplaPrecioCliente.Text = "" Then
        BtnModificar.Enabled = False
        BtnEliminar.Enabled = False
      Else
        BtnModificar.Enabled = True
        BtnEliminar.Enabled = True
      End If
      ' Indicar selección
      SeleccionPrecioCliente = CmbDuplaPrecioCliente.Text
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisPrecioCliente.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CmbCliente.Text = ""
        CmbProducto.Text = ""
        TexUsuario.Text = ""
    End Sub

    Private Sub NPrecioCliente_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(CmtNoGuardado, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                e.Cancel = True
            End If
        Else
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(7).Enabled = True
            CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        End If
    End Sub

    Private Sub CmbProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProducto.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexObservacion.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub TexPrecio_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexPrecio.TextChanged
        DatosNoGuardados = True
    End Sub

    Private Sub CmbCliente_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbCliente.SelectedIndexChanged
        DatosNoGuardados = True
    End Sub

  Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
    Try
      ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
      If CmbDuplaPrecioCliente.Text = "" Then
        ' La combinada está vacía, no es posible eliminar
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la eliminación
        If MessageBox.Show(CmtEliminar & "del precio del cliente " & StrConv(CmbCliente.Text, VbStrConv.Uppercase) & " y del producto " & StrConv(CmbProducto.Text, VbStrConv.Uppercase) & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          SubAbrirTblBD("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & CmbCliente.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Eliminar registro
          FTbl.Delete()
          BDTbl.Update(TTbl)
          TTbl.AcceptChanges()
          ' Borrar registro en pantalla
          SubLimpiarTex()
          ' Borrar el banco en la combinada
          CmbDuplaPrecioCliente.Items.Remove(CmbDuplaPrecioCliente.Text)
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
      ' Si la combinada de seleccion de precio por cliente no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
      ' Saber también si está configurado preguntar
      If CmbDuplaPrecioCliente.Text <> "" And PreguntarCrearModificar Then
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
        SubAbrirTblBD("SELECT * FROM VListaPrecioPorCliente")
        Dim FNTbl As DataRow = TTbl.NewRow()
        FNTbl("NombreCliente") = CmbCliente.Text
        FNTbl("NombreProducto") = CmbProducto.Text
        FNTbl("Precio") = FormatNumber(TexPrecio.Text, CantidadDecimalPrecio)
        FNTbl("Observacion") = TexObservacion.Text
        FNTbl("Usuario") = UsuarioActual
        ' nueva fila a la tabla
        TTbl.Rows.Add(FNTbl)
        BDTbl.Update(TTbl)
        TTbl.AcceptChanges()
        MessageBox.Show(CmtCreado, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        ' valor a combinada
        CmbDuplaPrecioCliente.Items.Add(CmbCliente.Text & Separador & CmbProducto.Text)
        ' Cambiar el nombre
        CambioInterno = True
        CmbDuplaPrecioCliente.Text = CmbCliente.Text & Separador & CmbProducto.Text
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
      If CmbDuplaPrecioCliente.Text = "" Then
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
          SubAbrirTblBD("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & CmbCliente.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
          Dim FTbl As DataRow = TTbl.Rows(0)
          ' Registrar las modificaciones
          FTbl("NombreCliente") = CmbCliente.Text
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
          If CmbCliente.Text & Separador & CmbProducto.Text <> CmbDuplaPrecioCliente.Text Then
            ' Cambió el nombre
            ' Modificar la lista y seleccionar el nuevo
            CambioInterno = True
            CmbDuplaPrecioCliente.Items.Add(CmbCliente.Text & Separador & CmbProducto.Text)
            CmbDuplaPrecioCliente.Items.Remove(CmbDuplaPrecioCliente.Text)
            CmbDuplaPrecioCliente.Text = CmbCliente.Text & Separador & CmbProducto.Text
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

    Private Sub CmbDuplaPrecioCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbDuplaPrecioCliente.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub NPrecioCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TexPrecio_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPrecio.KeyPress
        SubCondicionNumeroReal(TexPrecio, e.KeyChar)
    End Sub

    Private Sub CmbProducto_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbProducto.KeyUp
        Try
            ' En este sub se coloca la lista de productos que coinciden con las palabras ingresadas
            Dim Ciclo As Int32
            If CmbProducto.Text <> "" Then
                ' tabla selección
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

    Private Sub CmbCliente_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbCliente.KeyUp
        Dim Ciclo As Int32
        Try
            If CmbCliente.Text <> "" Then
                ' clientes seleccionados
                SubAbrirTblBD2("SELECT * FROM VCliente WHERE NombreCliente LIKE '%" & CmbCliente.Text & "%'")
            Else
                ' Todos
                SubAbrirTblBD2("SELECT * FROM VCliente")
            End If
            CmbCliente.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbCliente.Items.Add(FTbl2("NombreCliente").ToString)
            Next
            CmbCliente.SelectionStart = CmbCliente.Text.Length
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
