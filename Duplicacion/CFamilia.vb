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
    Public WithEvents BotonEliminar As System.Windows.Forms.Button
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Friend WithEvents EtiquetaFamilia As System.Windows.Forms.Label
    Public WithEvents BotonModificar As System.Windows.Forms.Button
    Friend WithEvents DisenoComentario As System.Windows.Forms.GroupBox
    Friend WithEvents DisenoFamilia As System.Windows.Forms.GroupBox
    Friend WithEvents EtiquetaObervacion As System.Windows.Forms.Label
    Friend WithEvents EtiquetaCoeficiente As System.Windows.Forms.Label
    Friend WithEvents TextoCoeficiente As System.Windows.Forms.TextBox
    Friend WithEvents EtiquetaProductoHijo As System.Windows.Forms.Label
    Friend WithEvents CombinadaProductoHijo As System.Windows.Forms.ComboBox
    Friend WithEvents EtiquetaProductoMadre As System.Windows.Forms.Label
    Friend WithEvents CombinadaProductoMadre As System.Windows.Forms.ComboBox
    Friend WithEvents EtiquetaSeleccionFamilia As System.Windows.Forms.Label
    Friend WithEvents CombinadaSeleccionFamilia As System.Windows.Forms.ComboBox
    Friend WithEvents EtiquetaUsuario As System.Windows.Forms.Label
    Friend WithEvents TextoUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TextoObservacion As System.Windows.Forms.TextBox
    Public WithEvents BotonNuevo As System.Windows.Forms.Button
    Public WithEvents BotonCerrar As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BotonEliminar = New System.Windows.Forms.Button
        Me.BotonNuevo = New System.Windows.Forms.Button
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.BotonCerrar = New System.Windows.Forms.Button
        Me.Imagen2 = New System.Windows.Forms.PictureBox
        Me.BotonModificar = New System.Windows.Forms.Button
        Me.DisenoComentario = New System.Windows.Forms.GroupBox
        Me.EtiquetaFamilia = New System.Windows.Forms.Label
        Me.DisenoFamilia = New System.Windows.Forms.GroupBox
        Me.EtiquetaObervacion = New System.Windows.Forms.Label
        Me.TextoObservacion = New System.Windows.Forms.TextBox
        Me.EtiquetaCoeficiente = New System.Windows.Forms.Label
        Me.TextoCoeficiente = New System.Windows.Forms.TextBox
        Me.EtiquetaProductoHijo = New System.Windows.Forms.Label
        Me.CombinadaProductoHijo = New System.Windows.Forms.ComboBox
        Me.EtiquetaProductoMadre = New System.Windows.Forms.Label
        Me.CombinadaProductoMadre = New System.Windows.Forms.ComboBox
        Me.EtiquetaSeleccionFamilia = New System.Windows.Forms.Label
        Me.CombinadaSeleccionFamilia = New System.Windows.Forms.ComboBox
        Me.EtiquetaUsuario = New System.Windows.Forms.Label
        Me.TextoUsuario = New System.Windows.Forms.TextBox
        Me.DisenoComentario.SuspendLayout()
        Me.DisenoFamilia.SuspendLayout()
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
        Me.BotonEliminar.Location = New System.Drawing.Point(488, 224)
        Me.BotonEliminar.Name = "BotonEliminar"
        Me.BotonEliminar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonEliminar.Size = New System.Drawing.Size(104, 24)
        Me.BotonEliminar.TabIndex = 7
        Me.BotonEliminar.Text = "&Eliminar familia"
        '
        'BotonNuevo
        '
        Me.BotonNuevo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BotonNuevo.BackColor = System.Drawing.SystemColors.Control
        Me.BotonNuevo.Cursor = System.Windows.Forms.Cursors.Default
        Me.BotonNuevo.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BotonNuevo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BotonNuevo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BotonNuevo.Location = New System.Drawing.Point(488, 144)
        Me.BotonNuevo.Name = "BotonNuevo"
        Me.BotonNuevo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonNuevo.Size = New System.Drawing.Size(104, 24)
        Me.BotonNuevo.TabIndex = 6
        Me.BotonNuevo.Text = "&Nueva familia"
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(528, 184)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 87
        Me.Imagen4.TabStop = False
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(528, 104)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 88
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(528, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 89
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
        Me.BotonCerrar.Location = New System.Drawing.Point(488, 312)
        Me.BotonCerrar.Name = "BotonCerrar"
        Me.BotonCerrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonCerrar.Size = New System.Drawing.Size(104, 24)
        Me.BotonCerrar.TabIndex = 8
        Me.BotonCerrar.Text = "&Cerrar ventana"
        '
        'Imagen2
        '
        Me.Imagen2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen2.Location = New System.Drawing.Point(528, 272)
        Me.Imagen2.Name = "Imagen2"
        Me.Imagen2.Size = New System.Drawing.Size(32, 32)
        Me.Imagen2.TabIndex = 84
        Me.Imagen2.TabStop = False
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
        Me.BotonModificar.Location = New System.Drawing.Point(488, 56)
        Me.BotonModificar.Name = "BotonModificar"
        Me.BotonModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BotonModificar.Size = New System.Drawing.Size(104, 32)
        Me.BotonModificar.TabIndex = 5
        Me.BotonModificar.Text = "&Modificar familia"
        '
        'DisenoComentario
        '
        Me.DisenoComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisenoComentario.Controls.Add(Me.EtiquetaFamilia)
        Me.DisenoComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisenoComentario.Location = New System.Drawing.Point(24, 224)
        Me.DisenoComentario.Name = "DisenoComentario"
        Me.DisenoComentario.Size = New System.Drawing.Size(440, 128)
        Me.DisenoComentario.TabIndex = 97
        Me.DisenoComentario.TabStop = False
        '
        'EtiquetaFamilia
        '
        Me.EtiquetaFamilia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaFamilia.Location = New System.Drawing.Point(16, 24)
        Me.EtiquetaFamilia.Name = "EtiquetaFamilia"
        Me.EtiquetaFamilia.Size = New System.Drawing.Size(416, 96)
        Me.EtiquetaFamilia.TabIndex = 0
        Me.EtiquetaFamilia.Text = "En el caso que un producto esté formado por las partes de otros productos, pueden" & _
        " crearse familias de productos. Donde el producto final es el madre, y los compo" & _
        "nentes son los hijos. El coeficiente de uso indica la cantidad de producto compo" & _
        "nente que es utilizado para construir el madre. Cuando se genera una salida/entr" & _
        "ada de existencia se cuentan el producto madre según cantidad, y los productos h" & _
        "ijos según coeficiente, si la opción llevar existencia está activada en el madre" & _
        " y en cada uno de los productos."
        '
        'DisenoFamilia
        '
        Me.DisenoFamilia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisenoFamilia.Controls.Add(Me.EtiquetaObervacion)
        Me.DisenoFamilia.Controls.Add(Me.TextoObservacion)
        Me.DisenoFamilia.Controls.Add(Me.EtiquetaCoeficiente)
        Me.DisenoFamilia.Controls.Add(Me.TextoCoeficiente)
        Me.DisenoFamilia.Controls.Add(Me.EtiquetaProductoHijo)
        Me.DisenoFamilia.Controls.Add(Me.CombinadaProductoHijo)
        Me.DisenoFamilia.Controls.Add(Me.EtiquetaProductoMadre)
        Me.DisenoFamilia.Controls.Add(Me.CombinadaProductoMadre)
        Me.DisenoFamilia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisenoFamilia.Location = New System.Drawing.Point(24, 48)
        Me.DisenoFamilia.Name = "DisenoFamilia"
        Me.DisenoFamilia.Size = New System.Drawing.Size(440, 160)
        Me.DisenoFamilia.TabIndex = 98
        Me.DisenoFamilia.TabStop = False
        Me.DisenoFamilia.Text = "Familia activa"
        '
        'EtiquetaObervacion
        '
        Me.EtiquetaObervacion.AutoSize = True
        Me.EtiquetaObervacion.Location = New System.Drawing.Point(8, 118)
        Me.EtiquetaObervacion.Name = "EtiquetaObervacion"
        Me.EtiquetaObervacion.Size = New System.Drawing.Size(86, 16)
        Me.EtiquetaObervacion.TabIndex = 192
        Me.EtiquetaObervacion.Text = "Observaciones :"
        '
        'TextoObservacion
        '
        Me.TextoObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoObservacion.Location = New System.Drawing.Point(152, 120)
        Me.TextoObservacion.MaxLength = 150
        Me.TextoObservacion.Name = "TextoObservacion"
        Me.TextoObservacion.Size = New System.Drawing.Size(272, 20)
        Me.TextoObservacion.TabIndex = 4
        Me.TextoObservacion.Text = ""
        '
        'EtiquetaCoeficiente
        '
        Me.EtiquetaCoeficiente.AutoSize = True
        Me.EtiquetaCoeficiente.Location = New System.Drawing.Point(8, 86)
        Me.EtiquetaCoeficiente.Name = "EtiquetaCoeficiente"
        Me.EtiquetaCoeficiente.Size = New System.Drawing.Size(104, 16)
        Me.EtiquetaCoeficiente.TabIndex = 188
        Me.EtiquetaCoeficiente.Text = "Coeficiente de uso :"
        '
        'TextoCoeficiente
        '
        Me.TextoCoeficiente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoCoeficiente.Location = New System.Drawing.Point(152, 88)
        Me.TextoCoeficiente.Name = "TextoCoeficiente"
        Me.TextoCoeficiente.Size = New System.Drawing.Size(120, 20)
        Me.TextoCoeficiente.TabIndex = 3
        Me.TextoCoeficiente.Text = ""
        '
        'EtiquetaProductoHijo
        '
        Me.EtiquetaProductoHijo.AutoSize = True
        Me.EtiquetaProductoHijo.Location = New System.Drawing.Point(8, 54)
        Me.EtiquetaProductoHijo.Name = "EtiquetaProductoHijo"
        Me.EtiquetaProductoHijo.Size = New System.Drawing.Size(127, 16)
        Me.EtiquetaProductoHijo.TabIndex = 186
        Me.EtiquetaProductoHijo.Text = "Selección producto hijo :"
        '
        'CombinadaProductoHijo
        '
        Me.CombinadaProductoHijo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaProductoHijo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CombinadaProductoHijo.ItemHeight = 13
        Me.CombinadaProductoHijo.Items.AddRange(New Object() {"Producto usualmente producido"})
        Me.CombinadaProductoHijo.Location = New System.Drawing.Point(152, 56)
        Me.CombinadaProductoHijo.Name = "CombinadaProductoHijo"
        Me.CombinadaProductoHijo.Size = New System.Drawing.Size(272, 21)
        Me.CombinadaProductoHijo.TabIndex = 2
        '
        'EtiquetaProductoMadre
        '
        Me.EtiquetaProductoMadre.AutoSize = True
        Me.EtiquetaProductoMadre.Location = New System.Drawing.Point(8, 22)
        Me.EtiquetaProductoMadre.Name = "EtiquetaProductoMadre"
        Me.EtiquetaProductoMadre.Size = New System.Drawing.Size(142, 16)
        Me.EtiquetaProductoMadre.TabIndex = 184
        Me.EtiquetaProductoMadre.Text = "Selección producto madre :"
        '
        'CombinadaProductoMadre
        '
        Me.CombinadaProductoMadre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaProductoMadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CombinadaProductoMadre.ItemHeight = 13
        Me.CombinadaProductoMadre.Items.AddRange(New Object() {"Producto usualmente producido"})
        Me.CombinadaProductoMadre.Location = New System.Drawing.Point(152, 24)
        Me.CombinadaProductoMadre.Name = "CombinadaProductoMadre"
        Me.CombinadaProductoMadre.Size = New System.Drawing.Size(272, 21)
        Me.CombinadaProductoMadre.TabIndex = 1
        '
        'EtiquetaSeleccionFamilia
        '
        Me.EtiquetaSeleccionFamilia.AutoSize = True
        Me.EtiquetaSeleccionFamilia.Location = New System.Drawing.Point(24, 16)
        Me.EtiquetaSeleccionFamilia.Name = "EtiquetaSeleccionFamilia"
        Me.EtiquetaSeleccionFamilia.Size = New System.Drawing.Size(96, 16)
        Me.EtiquetaSeleccionFamilia.TabIndex = 186
        Me.EtiquetaSeleccionFamilia.Text = "Selección familia :"
        '
        'CombinadaSeleccionFamilia
        '
        Me.CombinadaSeleccionFamilia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CombinadaSeleccionFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CombinadaSeleccionFamilia.ItemHeight = 13
        Me.CombinadaSeleccionFamilia.Items.AddRange(New Object() {"Producto usualmente producido"})
        Me.CombinadaSeleccionFamilia.Location = New System.Drawing.Point(120, 16)
        Me.CombinadaSeleccionFamilia.Name = "CombinadaSeleccionFamilia"
        Me.CombinadaSeleccionFamilia.Size = New System.Drawing.Size(344, 21)
        Me.CombinadaSeleccionFamilia.Sorted = True
        Me.CombinadaSeleccionFamilia.TabIndex = 0
        '
        'EtiquetaUsuario
        '
        Me.EtiquetaUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EtiquetaUsuario.AutoSize = True
        Me.EtiquetaUsuario.Location = New System.Drawing.Point(32, 360)
        Me.EtiquetaUsuario.Name = "EtiquetaUsuario"
        Me.EtiquetaUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EtiquetaUsuario.TabIndex = 192
        Me.EtiquetaUsuario.Text = "Ultimo usuario modificó :"
        '
        'TextoUsuario
        '
        Me.TextoUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextoUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TextoUsuario.Location = New System.Drawing.Point(176, 360)
        Me.TextoUsuario.Name = "TextoUsuario"
        Me.TextoUsuario.ReadOnly = True
        Me.TextoUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TextoUsuario.TabIndex = 191
        Me.TextoUsuario.Text = ""
        '
        'NFamilia
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.CancelButton = Me.BotonCerrar
        Me.ClientSize = New System.Drawing.Size(608, 390)
        Me.Controls.Add(Me.EtiquetaUsuario)
        Me.Controls.Add(Me.TextoUsuario)
        Me.Controls.Add(Me.EtiquetaSeleccionFamilia)
        Me.Controls.Add(Me.CombinadaSeleccionFamilia)
        Me.Controls.Add(Me.DisenoFamilia)
        Me.Controls.Add(Me.DisenoComentario)
        Me.Controls.Add(Me.BotonModificar)
        Me.Controls.Add(Me.BotonEliminar)
        Me.Controls.Add(Me.BotonNuevo)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.BotonCerrar)
        Me.Controls.Add(Me.Imagen2)
        Me.Name = "NFamilia"
        Me.Text = "Nueva/Modificar/Eliminar familia de productos"
        Me.DisenoComentario.ResumeLayout(False)
        Me.DisenoFamilia.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionFamilia As String
    Dim CambioInterno As Boolean
    Dim DatosNoGuardados As Boolean

    Private Sub NFamilia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Icono ventana
        SubIconVentana(Me, "GRAPH14")
        SubIconNuevoModificarEliminar(Imagen2, Imagen1, Imagen4, Imagen3)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionFamilia = ""

    End Sub

    Private Sub NFamilia_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        ' Declaración variables
        Dim Ciclo As Int32
        ' Abrir tabla
        On Error Resume Next
        SubAbrirTablaBD("SELECT * FROM VProducto ORDER BY NombreProducto")
        SubAbrirTablaBD2("SELECT * FROM VFamiliaProducto ORDER BY NombreProductoMadre, NombreProductoHijo")
        ' Saber si hubo error
        If FnErrorADONET(Me) Then Exit Sub
        ' Limpiar controles
        SubLimpiarTexto()
        ' Cargar combinada familia
        CombinadaSeleccionFamilia.Items.Clear()
        For Ciclo = 0 To TTabla2.Rows.Count - 1
            Dim FTabla2 As DataRow = TTabla2.Rows(Ciclo)
            CombinadaSeleccionFamilia.Items.Add(FTabla2("NombreProductoMadre").ToString & Separador & FTabla2("NombreProductoHijo").ToString)
        Next
        If SeleccionFamilia <> "" Then
            CambioInterno = True
            On Error Resume Next
            CombinadaSeleccionFamilia.Text = SeleccionFamilia
            On Error GoTo 0
            CambioInterno = False
        End If
        ' Cargar combinada producto hijo
        CombinadaProductoHijo.Items.Clear()
        For Ciclo = 0 To TTabla.Rows.Count - 1
            Dim FTabla As DataRow = TTabla.Rows(Ciclo)
            CombinadaProductoHijo.Items.Add(FTabla("NombreProducto").ToString)
        Next
        On Error GoTo 0
        ' Cargar combinada producto madre
        CombinadaProductoMadre.Items.Clear()
        For Ciclo = 0 To TTabla.Rows.Count - 1
            Dim FTabla As DataRow = TTabla.Rows(Ciclo)
            CombinadaProductoMadre.Items.Add(FTabla("NombreProducto").ToString)
        Next
        On Error GoTo 0
        ' Inicialización
        DatosNoGuardados = False
    End Sub

    Private Sub SubLimpiarTexto()
        ' Limpiar los TextBox
        For Each c As Control In Me.Controls
            ' Limpiar los textbox
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CombinadaProductoMadre.Text = ""
        CombinadaProductoHijo.Text = ""
        'TextoUsuario.Text = ""
    End Sub

    Private Sub NFamilia_Closing(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing
        If DatosNoGuardados Then
            ' Hubo cambios y no se guardaron
            If MessageBox.Show(LeyendaNoGuardado, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) = DialogResult.Yes Then
                ' Anular la salida
                e.Cancel = True
            End If
        End If
        If Not e.Cancel Then
            CType(Me.MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(7).Enabled = True
            CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        End If
    End Sub

    Private Sub TextoCoeficiente_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DatosNoGuardados = True
    End Sub

    Private Sub TextoObervacion_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DatosNoGuardados = True
    End Sub

    Private Sub BotonEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonEliminar.Click
        ' Si la combinada de seleccion de banco está vacía, no es posible eliminar
        If CombinadaSeleccionFamilia.Text = "" Then
            ' La combinada está vacía, no es posible eliminar
            MessageBox.Show(LeyendaImposibleEliminar, _
                            LeyendaTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' Preguntar para confirmar la eliminación
            If MessageBox.Show(LeyendaEliminar & "el familia " & StrConv(CombinadaSeleccionFamilia.Text, VbStrConv.UpperCase) & LeyendaPermanente, LeyendaTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                'If MsgBox(LeyendaEliminar & "el hijo   " & StrConv(GrillaHijo.get_TextMatrix(GrillaHijo.RowSel, 1), VbStrConv.UpperCase) & "   del empleado   " & StrConv(SeleccionEmpleado, VbStrConv.UpperCase) & LeyendaPermanente, MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2 + MsgBoxStyle.Question + MsgBoxStyle.ApplicationModal) = MsgBoxResult.Yes Then
                On Error Resume Next
                SubAbrirTablaBD("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & CombinadaProductoMadre.Text & "' AND NombreProductoHijo = '" & CombinadaProductoHijo.Text & "'")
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
                            CombinadaSeleccionFamilia.Items.Remove(CombinadaSeleccionFamilia.Text)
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

    Private Sub CombinadaSeleccionFamilia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CombinadaSeleccionFamilia.SelectedIndexChanged
        Dim Continuar As Boolean
        ' En caso de no ser nulo, pasar valores a pantalla
        If CombinadaSeleccionFamilia.Text <> "" And Not CambioInterno Then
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
                SubAbrirTablaBD("SELECT * FROM VFamiliaProducto WHERE  NombreProductoMadre = '" & CombinadaProductoMadre.Text & "' AND NombreProductoHijo = '" & CombinadaProductoHijo.Text & "'")
                ' Saber si hubo error
                If Not FnErrorADONET(Me) Then
                    ' Si no hubo error se sigue
                    Dim FTabla As DataRow = TTabla.Rows(0)
                    If CBool(Err.Number) Then
                        MessageBox.Show(LeyendaRegistroNoExiste & Err.Description, _
                                        LeyendaTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Pasar valores a pantalla
                        CombinadaProductoMadre.Text = FTabla("NombreProductoMadre").ToString
                        CombinadaProductoHijo.Text = FTabla("NombreProductoMadre").ToString
                        TextoCoeficiente.Text = FTabla("Coeficiente").ToString
                        TextoObservacion.Text = FTabla("Observacion").ToString
                        TextoUsuario.Text = FTabla("Usuario").ToString
                        ' Deshabilitar la funcion no guardados
                        DatosNoGuardados = False
                        ' Llevar foco a caja de texto
                        CombinadaProductoMadre.Focus()
                    End If
                End If
                On Error GoTo 0
                Me.Cursor = System.Windows.Forms.Cursors.Default
            End If
        End If
        ' Activar botón modificar en caso de haber algo seleccionado
        If CombinadaSeleccionFamilia.Text = "" Then
            BotonModificar.Enabled = False
            BotonEliminar.Enabled = False
        Else
            BotonModificar.Enabled = True
            BotonEliminar.Enabled = True
        End If
        ' Indicar selección
        SeleccionFamilia = CombinadaSeleccionFamilia.Text
    End Sub

    Private Sub BotonNuevo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BotonNuevo.Click
        Dim Continuar As Boolean
        ' Si la combinada de seleccion de familia no está vacía, puede suceder que deba hacer modifcar en vez de nuevo
        ' Saber también si está configurado preguntar
        If CombinadaSeleccionFamilia.Text <> "" And PreguntarCrearModificar Then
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
            SubAbrirTablaBD("SELECT * FROM VFamiliaProducto")
            ' Saber si hubo error
            If Not FnErrorADONET(Me) Then
                ' Si no hubo error se sigue
                Dim FNTabla As DataRow = TTabla.NewRow()
                If CBool(Err.Number) Then
                    MessageBox.Show(LeyendaNoCrearRegistro & Err.Description, _
                                    LeyendaTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    FNTabla("NombreProductoMadre") = CombinadaProductoMadre.Text
                    FNTabla("NombreProductoMadre") = CombinadaProductoHijo.Text
                    FNTabla("Coeficiente") = TextoCoeficiente.Text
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
                            CombinadaSeleccionFamilia.Items.Add(CombinadaProductoMadre.Text & Separador & CombinadaProductoHijo.Text)
                            ' Cambiar el nombre
                            CambioInterno = True
                            CombinadaSeleccionFamilia.Text = CombinadaProductoMadre.Text & Separador & CombinadaProductoHijo.Text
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
        If CombinadaSeleccionFamilia.Text = "" Then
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
                SubAbrirTablaBD("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & CombinadaProductoMadre.Text & "' AND NombreProductoHijo = '" & CombinadaProductoHijo.Text & "'")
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
                        FTabla("NombreProductoMadre") = CombinadaProductoMadre.Text
                        FTabla("NombreProductoMadre") = CombinadaProductoHijo.Text
                        FTabla("Coeficiente") = TextoCoeficiente.Text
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
                                If CombinadaProductoMadre.Text & Separador & CombinadaProductoHijo.Text <> CombinadaSeleccionFamilia.Text Then
                                    ' Cambió el nombre
                                    ' Modificar la lista y seleccionar el nuevo
                                    CambioInterno = True
                                    With CombinadaSeleccionFamilia
                                        .Items.Add(CombinadaProductoMadre.Text & Separador & CombinadaProductoHijo.Text)
                                        .Items.Remove(.Text)
                                        .Text = CombinadaProductoMadre.Text & Separador & CombinadaProductoHijo.Text
                                    End With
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

    Private Sub CombinadaSeleccionFamilia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CombinadaSeleccionFamilia.MouseMove
        ' Indicar en barra de estado lo que hace el botón
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = LeyendaSeleccionRegistro
    End Sub

    Private Sub NFamilia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        ' Borrar los posibles mensajes en barra de estado
        CType(Me.MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TextoCoeficiente_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextoCoeficiente.KeyPress
        Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TextoCoeficiente, KeyAscii)
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
End Class
