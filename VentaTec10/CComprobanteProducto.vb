Public Class CComprobanteProducto
    Inherits System.Windows.Forms.Form
    Private lvwColumnSorter As ListViewColumnSorter

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

        ' Crear una instancia de una ordenación de columna ListView y asignarla 
        ' al control ListView. 
        lvwColumnSorter = New ListViewColumnSorter
        Me.TblImpuesto.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents EqtSeleccionComprobante As System.Windows.Forms.Label
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents DisImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents DisDeduccion As System.Windows.Forms.GroupBox
    Friend WithEvents DisImpresión As System.Windows.Forms.GroupBox
    Friend WithEvents DisExistencia As System.Windows.Forms.GroupBox
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexCopia As System.Windows.Forms.TextBox
    Friend WithEvents EqtCopia As System.Windows.Forms.Label
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents DisDeducible As System.Windows.Forms.GroupBox
    Friend WithEvents ETiquetaComentarioImpresion As System.Windows.Forms.Label
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtUsuarioImpuesto As System.Windows.Forms.Label
    Friend WithEvents TexUsuarioImpuesto As System.Windows.Forms.TextBox
    Friend WithEvents TblImpuesto As System.Windows.Forms.ListView
    Friend WithEvents DisMedida As System.Windows.Forms.GroupBox
    Friend WithEvents DisImpresoras As System.Windows.Forms.GroupBox
    Friend WithEvents EqtPuertoCOM As System.Windows.Forms.Label
    Friend WithEvents OrejaCP As System.Windows.Forms.TabControl
    Friend WithEvents OrejaCPDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCPCuenta As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCPImpuesto As System.Windows.Forms.TabPage
    Friend WithEvents TexImpositiva As System.Windows.Forms.TextBox
    Friend WithEvents TexUnidad As System.Windows.Forms.TextBox
    Friend WithEvents TexLetra As System.Windows.Forms.TextBox
    Friend WithEvents TexValorizable As System.Windows.Forms.TextBox
    Friend WithEvents TexTransporte As System.Windows.Forms.TextBox
    Friend WithEvents TexCtaCpra As System.Windows.Forms.TextBox
    Friend WithEvents TexImputar As System.Windows.Forms.TextBox
    Friend WithEvents TexConfiguracionDeduccion As System.Windows.Forms.TextBox
    Friend WithEvents TexDeduccionCtaCte As System.Windows.Forms.TextBox
    Friend WithEvents TexConfiguracionExistencia As System.Windows.Forms.TextBox
    Friend WithEvents TexConfiguracionImpresion As System.Windows.Forms.TextBox
    Friend WithEvents TexImpresora As System.Windows.Forms.TextBox
    Friend WithEvents TexPrevisualizar As System.Windows.Forms.TextBox
    Friend WithEvents TexTipoImpresora As System.Windows.Forms.TextBox
    Friend WithEvents TexPuertoCOM As System.Windows.Forms.TextBox
    Friend WithEvents TexTitulo As System.Windows.Forms.TextBox
    Friend WithEvents EqtTitulo As System.Windows.Forms.Label
    Friend WithEvents TexRepetido As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CComprobanteProducto))
    Me.CmbComprobante = New System.Windows.Forms.ComboBox()
    Me.EqtSeleccionComprobante = New System.Windows.Forms.Label()
    Me.OrejaCP = New System.Windows.Forms.TabControl()
    Me.OrejaCPDato = New System.Windows.Forms.TabPage()
    Me.TexRepetido = New System.Windows.Forms.TextBox()
    Me.TexTitulo = New System.Windows.Forms.TextBox()
    Me.EqtTitulo = New System.Windows.Forms.Label()
    Me.TexImputar = New System.Windows.Forms.TextBox()
    Me.TexCtaCpra = New System.Windows.Forms.TextBox()
    Me.TexTransporte = New System.Windows.Forms.TextBox()
    Me.TexValorizable = New System.Windows.Forms.TextBox()
    Me.TexLetra = New System.Windows.Forms.TextBox()
    Me.DisMedida = New System.Windows.Forms.GroupBox()
    Me.TexUnidad = New System.Windows.Forms.TextBox()
    Me.ETiquetaComentarioImpresion = New System.Windows.Forms.Label()
    Me.TexReferencia = New System.Windows.Forms.TextBox()
    Me.EqtReferencia = New System.Windows.Forms.Label()
    Me.TexCopia = New System.Windows.Forms.TextBox()
    Me.EqtCopia = New System.Windows.Forms.Label()
    Me.DisImpuesto = New System.Windows.Forms.GroupBox()
    Me.TexImpositiva = New System.Windows.Forms.TextBox()
    Me.EqtObervacion = New System.Windows.Forms.Label()
    Me.TexObservacion = New System.Windows.Forms.TextBox()
    Me.EqtLetra = New System.Windows.Forms.Label()
    Me.TexNombre = New System.Windows.Forms.TextBox()
    Me.EqtNombre = New System.Windows.Forms.Label()
    Me.OrejaCPCuenta = New System.Windows.Forms.TabPage()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.DisImpresoras = New System.Windows.Forms.GroupBox()
    Me.TexTipoImpresora = New System.Windows.Forms.TextBox()
    Me.TexPrevisualizar = New System.Windows.Forms.TextBox()
    Me.TexImpresora = New System.Windows.Forms.TextBox()
    Me.TexPuertoCOM = New System.Windows.Forms.TextBox()
    Me.EqtPuertoCOM = New System.Windows.Forms.Label()
    Me.DisDeduccion = New System.Windows.Forms.GroupBox()
    Me.TexDeduccionCtaCte = New System.Windows.Forms.TextBox()
    Me.DisImpresión = New System.Windows.Forms.GroupBox()
    Me.TexConfiguracionImpresion = New System.Windows.Forms.TextBox()
    Me.DisExistencia = New System.Windows.Forms.GroupBox()
    Me.TexConfiguracionExistencia = New System.Windows.Forms.TextBox()
    Me.DisDeducible = New System.Windows.Forms.GroupBox()
    Me.TexConfiguracionDeduccion = New System.Windows.Forms.TextBox()
    Me.OrejaCPImpuesto = New System.Windows.Forms.TabPage()
    Me.DisValorImpuesto = New System.Windows.Forms.GroupBox()
    Me.EqtUsuarioImpuesto = New System.Windows.Forms.Label()
    Me.TexUsuarioImpuesto = New System.Windows.Forms.TextBox()
    Me.EqtImpuesto = New System.Windows.Forms.Label()
    Me.TblImpuesto = New System.Windows.Forms.ListView()
    Me.EqtUsuario = New System.Windows.Forms.Label()
    Me.TexUsuario = New System.Windows.Forms.TextBox()
    Me.OrejaCP.SuspendLayout()
    Me.OrejaCPDato.SuspendLayout()
    Me.DisMedida.SuspendLayout()
    Me.DisImpuesto.SuspendLayout()
    Me.OrejaCPCuenta.SuspendLayout()
    Me.DisComentario.SuspendLayout()
    Me.DisImpresoras.SuspendLayout()
    Me.DisDeduccion.SuspendLayout()
    Me.DisImpresión.SuspendLayout()
    Me.DisExistencia.SuspendLayout()
    Me.DisDeducible.SuspendLayout()
    Me.OrejaCPImpuesto.SuspendLayout()
    Me.DisValorImpuesto.SuspendLayout()
    Me.SuspendLayout()
    '
    'CmbComprobante
    '
    Me.CmbComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
    Me.CmbComprobante.Location = New System.Drawing.Point(200, 16)
    Me.CmbComprobante.Name = "CmbComprobante"
    Me.CmbComprobante.Size = New System.Drawing.Size(311, 21)
    Me.CmbComprobante.Sorted = True
    Me.CmbComprobante.TabIndex = 0
    '
    'EqtSeleccionComprobante
    '
    Me.EqtSeleccionComprobante.AutoSize = True
    Me.EqtSeleccionComprobante.Location = New System.Drawing.Point(8, 16)
    Me.EqtSeleccionComprobante.Name = "EqtSeleccionComprobante"
    Me.EqtSeleccionComprobante.Size = New System.Drawing.Size(185, 13)
    Me.EqtSeleccionComprobante.TabIndex = 35
    Me.EqtSeleccionComprobante.Text = "Selección comprobante de producto :"
    '
    'OrejaCP
    '
    Me.OrejaCP.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.OrejaCP.Controls.Add(Me.OrejaCPDato)
    Me.OrejaCP.Controls.Add(Me.OrejaCPCuenta)
    Me.OrejaCP.Controls.Add(Me.OrejaCPImpuesto)
    Me.OrejaCP.Location = New System.Drawing.Point(8, 48)
    Me.OrejaCP.Name = "OrejaCP"
    Me.OrejaCP.SelectedIndex = 0
    Me.OrejaCP.Size = New System.Drawing.Size(506, 320)
    Me.OrejaCP.TabIndex = 11
    '
    'OrejaCPDato
    '
    Me.OrejaCPDato.Controls.Add(Me.TexRepetido)
    Me.OrejaCPDato.Controls.Add(Me.TexTitulo)
    Me.OrejaCPDato.Controls.Add(Me.EqtTitulo)
    Me.OrejaCPDato.Controls.Add(Me.TexImputar)
    Me.OrejaCPDato.Controls.Add(Me.TexCtaCpra)
    Me.OrejaCPDato.Controls.Add(Me.TexTransporte)
    Me.OrejaCPDato.Controls.Add(Me.TexValorizable)
    Me.OrejaCPDato.Controls.Add(Me.TexLetra)
    Me.OrejaCPDato.Controls.Add(Me.DisMedida)
    Me.OrejaCPDato.Controls.Add(Me.ETiquetaComentarioImpresion)
    Me.OrejaCPDato.Controls.Add(Me.TexReferencia)
    Me.OrejaCPDato.Controls.Add(Me.EqtReferencia)
    Me.OrejaCPDato.Controls.Add(Me.TexCopia)
    Me.OrejaCPDato.Controls.Add(Me.EqtCopia)
    Me.OrejaCPDato.Controls.Add(Me.DisImpuesto)
    Me.OrejaCPDato.Controls.Add(Me.EqtObervacion)
    Me.OrejaCPDato.Controls.Add(Me.TexObservacion)
    Me.OrejaCPDato.Controls.Add(Me.EqtLetra)
    Me.OrejaCPDato.Controls.Add(Me.TexNombre)
    Me.OrejaCPDato.Controls.Add(Me.EqtNombre)
    Me.OrejaCPDato.Location = New System.Drawing.Point(4, 22)
    Me.OrejaCPDato.Name = "OrejaCPDato"
    Me.OrejaCPDato.Size = New System.Drawing.Size(498, 294)
    Me.OrejaCPDato.TabIndex = 3
    Me.OrejaCPDato.Text = "Datos de comprobante"
    '
    'TexRepetido
    '
    Me.TexRepetido.Location = New System.Drawing.Point(352, 216)
    Me.TexRepetido.Name = "TexRepetido"
    Me.TexRepetido.ReadOnly = True
    Me.TexRepetido.Size = New System.Drawing.Size(96, 20)
    Me.TexRepetido.TabIndex = 166
    '
    'TexTitulo
    '
    Me.TexTitulo.Location = New System.Drawing.Point(224, 40)
    Me.TexTitulo.MaxLength = 20
    Me.TexTitulo.Name = "TexTitulo"
    Me.TexTitulo.ReadOnly = True
    Me.TexTitulo.Size = New System.Drawing.Size(248, 20)
    Me.TexTitulo.TabIndex = 164
    '
    'EqtTitulo
    '
    Me.EqtTitulo.AutoSize = True
    Me.EqtTitulo.Location = New System.Drawing.Point(16, 40)
    Me.EqtTitulo.Name = "EqtTitulo"
    Me.EqtTitulo.Size = New System.Drawing.Size(185, 13)
    Me.EqtTitulo.TabIndex = 165
    Me.EqtTitulo.Text = "Título del comprobante en impresión :"
    '
    'TexImputar
    '
    Me.TexImputar.Location = New System.Drawing.Point(208, 216)
    Me.TexImputar.Name = "TexImputar"
    Me.TexImputar.ReadOnly = True
    Me.TexImputar.Size = New System.Drawing.Size(96, 20)
    Me.TexImputar.TabIndex = 163
    '
    'TexCtaCpra
    '
    Me.TexCtaCpra.Location = New System.Drawing.Point(352, 104)
    Me.TexCtaCpra.Name = "TexCtaCpra"
    Me.TexCtaCpra.ReadOnly = True
    Me.TexCtaCpra.Size = New System.Drawing.Size(96, 20)
    Me.TexCtaCpra.TabIndex = 162
    '
    'TexTransporte
    '
    Me.TexTransporte.Location = New System.Drawing.Point(208, 104)
    Me.TexTransporte.Name = "TexTransporte"
    Me.TexTransporte.ReadOnly = True
    Me.TexTransporte.Size = New System.Drawing.Size(96, 20)
    Me.TexTransporte.TabIndex = 161
    '
    'TexValorizable
    '
    Me.TexValorizable.Location = New System.Drawing.Point(40, 104)
    Me.TexValorizable.Name = "TexValorizable"
    Me.TexValorizable.ReadOnly = True
    Me.TexValorizable.Size = New System.Drawing.Size(96, 20)
    Me.TexValorizable.TabIndex = 160
    '
    'TexLetra
    '
    Me.TexLetra.Location = New System.Drawing.Point(256, 144)
    Me.TexLetra.Name = "TexLetra"
    Me.TexLetra.ReadOnly = True
    Me.TexLetra.Size = New System.Drawing.Size(48, 20)
    Me.TexLetra.TabIndex = 159
    '
    'DisMedida
    '
    Me.DisMedida.Controls.Add(Me.TexUnidad)
    Me.DisMedida.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisMedida.Location = New System.Drawing.Point(336, 136)
    Me.DisMedida.Name = "DisMedida"
    Me.DisMedida.Size = New System.Drawing.Size(136, 72)
    Me.DisMedida.TabIndex = 157
    Me.DisMedida.TabStop = False
    Me.DisMedida.Text = "Configuración u. medida"
    '
    'TexUnidad
    '
    Me.TexUnidad.Location = New System.Drawing.Point(20, 32)
    Me.TexUnidad.Name = "TexUnidad"
    Me.TexUnidad.ReadOnly = True
    Me.TexUnidad.Size = New System.Drawing.Size(96, 20)
    Me.TexUnidad.TabIndex = 3
    '
    'ETiquetaComentarioImpresion
    '
    Me.ETiquetaComentarioImpresion.AutoSize = True
    Me.ETiquetaComentarioImpresion.Location = New System.Drawing.Point(328, 72)
    Me.ETiquetaComentarioImpresion.Name = "ETiquetaComentarioImpresion"
    Me.ETiquetaComentarioImpresion.Size = New System.Drawing.Size(138, 13)
    Me.ETiquetaComentarioImpresion.TabIndex = 156
    Me.ETiquetaComentarioImpresion.Text = "Si está configurado imprimir."
    '
    'TexReferencia
    '
    Me.TexReferencia.Location = New System.Drawing.Point(256, 184)
    Me.TexReferencia.MaxLength = 3
    Me.TexReferencia.Name = "TexReferencia"
    Me.TexReferencia.ReadOnly = True
    Me.TexReferencia.Size = New System.Drawing.Size(48, 20)
    Me.TexReferencia.TabIndex = 9
    '
    'EqtReferencia
    '
    Me.EqtReferencia.AutoSize = True
    Me.EqtReferencia.Location = New System.Drawing.Point(168, 184)
    Me.EqtReferencia.Name = "EqtReferencia"
    Me.EqtReferencia.Size = New System.Drawing.Size(82, 13)
    Me.EqtReferencia.TabIndex = 150
    Me.EqtReferencia.Text = "Referencia (R) :"
    '
    'TexCopia
    '
    Me.TexCopia.Location = New System.Drawing.Point(224, 72)
    Me.TexCopia.Name = "TexCopia"
    Me.TexCopia.ReadOnly = True
    Me.TexCopia.Size = New System.Drawing.Size(96, 20)
    Me.TexCopia.TabIndex = 2
    '
    'EqtCopia
    '
    Me.EqtCopia.AutoSize = True
    Me.EqtCopia.Location = New System.Drawing.Point(16, 72)
    Me.EqtCopia.Name = "EqtCopia"
    Me.EqtCopia.Size = New System.Drawing.Size(99, 13)
    Me.EqtCopia.TabIndex = 148
    Me.EqtCopia.Text = "Número de copias :"
    '
    'DisImpuesto
    '
    Me.DisImpuesto.Controls.Add(Me.TexImpositiva)
    Me.DisImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisImpuesto.Location = New System.Drawing.Point(16, 136)
    Me.DisImpuesto.Name = "DisImpuesto"
    Me.DisImpuesto.Size = New System.Drawing.Size(136, 72)
    Me.DisImpuesto.TabIndex = 147
    Me.DisImpuesto.TabStop = False
    Me.DisImpuesto.Text = "Configuración impositiva"
    '
    'TexImpositiva
    '
    Me.TexImpositiva.Location = New System.Drawing.Point(20, 32)
    Me.TexImpositiva.Name = "TexImpositiva"
    Me.TexImpositiva.ReadOnly = True
    Me.TexImpositiva.Size = New System.Drawing.Size(96, 20)
    Me.TexImpositiva.TabIndex = 3
    '
    'EqtObervacion
    '
    Me.EqtObervacion.AutoSize = True
    Me.EqtObervacion.Location = New System.Drawing.Point(24, 232)
    Me.EqtObervacion.Name = "EqtObervacion"
    Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
    Me.EqtObervacion.TabIndex = 145
    Me.EqtObervacion.Text = "Observaciones :"
    '
    'TexObservacion
    '
    Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexObservacion.Location = New System.Drawing.Point(16, 248)
    Me.TexObservacion.MaxLength = 150
    Me.TexObservacion.Name = "TexObservacion"
    Me.TexObservacion.ReadOnly = True
    Me.TexObservacion.Size = New System.Drawing.Size(456, 20)
    Me.TexObservacion.TabIndex = 10
    '
    'EqtLetra
    '
    Me.EqtLetra.AutoSize = True
    Me.EqtLetra.Location = New System.Drawing.Point(184, 144)
    Me.EqtLetra.Name = "EqtLetra"
    Me.EqtLetra.Size = New System.Drawing.Size(37, 13)
    Me.EqtLetra.TabIndex = 140
    Me.EqtLetra.Text = "Letra :"
    '
    'TexNombre
    '
    Me.TexNombre.Location = New System.Drawing.Point(224, 8)
    Me.TexNombre.MaxLength = 50
    Me.TexNombre.Name = "TexNombre"
    Me.TexNombre.ReadOnly = True
    Me.TexNombre.Size = New System.Drawing.Size(248, 20)
    Me.TexNombre.TabIndex = 1
    '
    'EqtNombre
    '
    Me.EqtNombre.AutoSize = True
    Me.EqtNombre.Location = New System.Drawing.Point(16, 8)
    Me.EqtNombre.Name = "EqtNombre"
    Me.EqtNombre.Size = New System.Drawing.Size(192, 13)
    Me.EqtNombre.TabIndex = 136
    Me.EqtNombre.Text = "Nombre comprobante de producto (R) :"
    '
    'OrejaCPCuenta
    '
    Me.OrejaCPCuenta.Controls.Add(Me.DisComentario)
    Me.OrejaCPCuenta.Controls.Add(Me.DisImpresoras)
    Me.OrejaCPCuenta.Controls.Add(Me.DisDeduccion)
    Me.OrejaCPCuenta.Controls.Add(Me.DisImpresión)
    Me.OrejaCPCuenta.Controls.Add(Me.DisExistencia)
    Me.OrejaCPCuenta.Controls.Add(Me.DisDeducible)
    Me.OrejaCPCuenta.Location = New System.Drawing.Point(4, 22)
    Me.OrejaCPCuenta.Name = "OrejaCPCuenta"
    Me.OrejaCPCuenta.Size = New System.Drawing.Size(498, 294)
    Me.OrejaCPCuenta.TabIndex = 1
    Me.OrejaCPCuenta.Text = "Datos de cuenta"
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(16, 112)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(474, 64)
    Me.DisComentario.TabIndex = 232
    Me.DisComentario.TabStop = False
    '
    'EqtComentario
    '
    Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(458, 40)
    Me.EqtComentario.TabIndex = 0
    Me.EqtComentario.Text = resources.GetString("EqtComentario.Text")
    '
    'DisImpresoras
    '
    Me.DisImpresoras.Controls.Add(Me.TexTipoImpresora)
    Me.DisImpresoras.Controls.Add(Me.TexPrevisualizar)
    Me.DisImpresoras.Controls.Add(Me.TexImpresora)
    Me.DisImpresoras.Controls.Add(Me.TexPuertoCOM)
    Me.DisImpresoras.Controls.Add(Me.EqtPuertoCOM)
    Me.DisImpresoras.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisImpresoras.Location = New System.Drawing.Point(160, 184)
    Me.DisImpresoras.Name = "DisImpresoras"
    Me.DisImpresoras.Size = New System.Drawing.Size(328, 96)
    Me.DisImpresoras.TabIndex = 139
    Me.DisImpresoras.TabStop = False
    Me.DisImpresoras.Text = "Configuración tipo impresoras"
    '
    'TexTipoImpresora
    '
    Me.TexTipoImpresora.Location = New System.Drawing.Point(16, 16)
    Me.TexTipoImpresora.Name = "TexTipoImpresora"
    Me.TexTipoImpresora.ReadOnly = True
    Me.TexTipoImpresora.Size = New System.Drawing.Size(168, 20)
    Me.TexTipoImpresora.TabIndex = 240
    '
    'TexPrevisualizar
    '
    Me.TexPrevisualizar.Location = New System.Drawing.Point(16, 48)
    Me.TexPrevisualizar.Name = "TexPrevisualizar"
    Me.TexPrevisualizar.ReadOnly = True
    Me.TexPrevisualizar.Size = New System.Drawing.Size(168, 20)
    Me.TexPrevisualizar.TabIndex = 239
    '
    'TexImpresora
    '
    Me.TexImpresora.Location = New System.Drawing.Point(16, 72)
    Me.TexImpresora.Name = "TexImpresora"
    Me.TexImpresora.ReadOnly = True
    Me.TexImpresora.Size = New System.Drawing.Size(168, 20)
    Me.TexImpresora.TabIndex = 238
    '
    'TexPuertoCOM
    '
    Me.TexPuertoCOM.Location = New System.Drawing.Point(216, 64)
    Me.TexPuertoCOM.Name = "TexPuertoCOM"
    Me.TexPuertoCOM.ReadOnly = True
    Me.TexPuertoCOM.Size = New System.Drawing.Size(72, 20)
    Me.TexPuertoCOM.TabIndex = 237
    '
    'EqtPuertoCOM
    '
    Me.EqtPuertoCOM.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.EqtPuertoCOM.AutoSize = True
    Me.EqtPuertoCOM.Location = New System.Drawing.Point(216, 40)
    Me.EqtPuertoCOM.Name = "EqtPuertoCOM"
    Me.EqtPuertoCOM.Size = New System.Drawing.Size(96, 13)
    Me.EqtPuertoCOM.TabIndex = 236
    Me.EqtPuertoCOM.Text = "Puerto serie COM :"
    '
    'DisDeduccion
    '
    Me.DisDeduccion.Controls.Add(Me.TexDeduccionCtaCte)
    Me.DisDeduccion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisDeduccion.Location = New System.Drawing.Point(184, 8)
    Me.DisDeduccion.Name = "DisDeduccion"
    Me.DisDeduccion.Size = New System.Drawing.Size(136, 96)
    Me.DisDeduccion.TabIndex = 138
    Me.DisDeduccion.TabStop = False
    Me.DisDeduccion.Text = "Deducción de Cta. Cte."
    '
    'TexDeduccionCtaCte
    '
    Me.TexDeduccionCtaCte.Location = New System.Drawing.Point(20, 38)
    Me.TexDeduccionCtaCte.Name = "TexDeduccionCtaCte"
    Me.TexDeduccionCtaCte.ReadOnly = True
    Me.TexDeduccionCtaCte.Size = New System.Drawing.Size(96, 20)
    Me.TexDeduccionCtaCte.TabIndex = 3
    '
    'DisImpresión
    '
    Me.DisImpresión.Controls.Add(Me.TexConfiguracionImpresion)
    Me.DisImpresión.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisImpresión.Location = New System.Drawing.Point(16, 184)
    Me.DisImpresión.Name = "DisImpresión"
    Me.DisImpresión.Size = New System.Drawing.Size(136, 96)
    Me.DisImpresión.TabIndex = 137
    Me.DisImpresión.TabStop = False
    Me.DisImpresión.Text = "Configuración impresión"
    '
    'TexConfiguracionImpresion
    '
    Me.TexConfiguracionImpresion.Location = New System.Drawing.Point(20, 38)
    Me.TexConfiguracionImpresion.Name = "TexConfiguracionImpresion"
    Me.TexConfiguracionImpresion.ReadOnly = True
    Me.TexConfiguracionImpresion.Size = New System.Drawing.Size(96, 20)
    Me.TexConfiguracionImpresion.TabIndex = 3
    '
    'DisExistencia
    '
    Me.DisExistencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisExistencia.Controls.Add(Me.TexConfiguracionExistencia)
    Me.DisExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisExistencia.Location = New System.Drawing.Point(354, 8)
    Me.DisExistencia.Name = "DisExistencia"
    Me.DisExistencia.Size = New System.Drawing.Size(136, 96)
    Me.DisExistencia.TabIndex = 136
    Me.DisExistencia.TabStop = False
    Me.DisExistencia.Text = "Configuración existencia"
    '
    'TexConfiguracionExistencia
    '
    Me.TexConfiguracionExistencia.Location = New System.Drawing.Point(20, 38)
    Me.TexConfiguracionExistencia.Name = "TexConfiguracionExistencia"
    Me.TexConfiguracionExistencia.ReadOnly = True
    Me.TexConfiguracionExistencia.Size = New System.Drawing.Size(96, 20)
    Me.TexConfiguracionExistencia.TabIndex = 3
    '
    'DisDeducible
    '
    Me.DisDeducible.Controls.Add(Me.TexConfiguracionDeduccion)
    Me.DisDeducible.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisDeducible.Location = New System.Drawing.Point(16, 8)
    Me.DisDeducible.Name = "DisDeducible"
    Me.DisDeducible.Size = New System.Drawing.Size(136, 96)
    Me.DisDeducible.TabIndex = 135
    Me.DisDeducible.TabStop = False
    Me.DisDeducible.Text = "Configuración deducción"
    '
    'TexConfiguracionDeduccion
    '
    Me.TexConfiguracionDeduccion.Location = New System.Drawing.Point(20, 38)
    Me.TexConfiguracionDeduccion.Name = "TexConfiguracionDeduccion"
    Me.TexConfiguracionDeduccion.ReadOnly = True
    Me.TexConfiguracionDeduccion.Size = New System.Drawing.Size(96, 20)
    Me.TexConfiguracionDeduccion.TabIndex = 3
    '
    'OrejaCPImpuesto
    '
    Me.OrejaCPImpuesto.Controls.Add(Me.DisValorImpuesto)
    Me.OrejaCPImpuesto.Location = New System.Drawing.Point(4, 22)
    Me.OrejaCPImpuesto.Name = "OrejaCPImpuesto"
    Me.OrejaCPImpuesto.Size = New System.Drawing.Size(498, 294)
    Me.OrejaCPImpuesto.TabIndex = 2
    Me.OrejaCPImpuesto.Text = "Condición de impuestos"
    '
    'DisValorImpuesto
    '
    Me.DisValorImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisValorImpuesto.Controls.Add(Me.EqtUsuarioImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.TexUsuarioImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.EqtImpuesto)
    Me.DisValorImpuesto.Controls.Add(Me.TblImpuesto)
    Me.DisValorImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisValorImpuesto.Location = New System.Drawing.Point(16, 24)
    Me.DisValorImpuesto.Name = "DisValorImpuesto"
    Me.DisValorImpuesto.Size = New System.Drawing.Size(525, 256)
    Me.DisValorImpuesto.TabIndex = 122
    Me.DisValorImpuesto.TabStop = False
    Me.DisValorImpuesto.Text = "Configuración de valores predeterminados de impuestos"
    '
    'EqtUsuarioImpuesto
    '
    Me.EqtUsuarioImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtUsuarioImpuesto.AutoSize = True
    Me.EqtUsuarioImpuesto.Location = New System.Drawing.Point(16, 224)
    Me.EqtUsuarioImpuesto.Name = "EqtUsuarioImpuesto"
    Me.EqtUsuarioImpuesto.Size = New System.Drawing.Size(166, 13)
    Me.EqtUsuarioImpuesto.TabIndex = 186
    Me.EqtUsuarioImpuesto.Text = "Ultimo usuario modificó impuesto :"
    '
    'TexUsuarioImpuesto
    '
    Me.TexUsuarioImpuesto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.TexUsuarioImpuesto.BackColor = System.Drawing.SystemColors.Control
    Me.TexUsuarioImpuesto.Location = New System.Drawing.Point(216, 224)
    Me.TexUsuarioImpuesto.Name = "TexUsuarioImpuesto"
    Me.TexUsuarioImpuesto.Size = New System.Drawing.Size(224, 20)
    Me.TexUsuarioImpuesto.TabIndex = 185
    '
    'EqtImpuesto
    '
    Me.EqtImpuesto.AutoSize = True
    Me.EqtImpuesto.Location = New System.Drawing.Point(24, 24)
    Me.EqtImpuesto.Name = "EqtImpuesto"
    Me.EqtImpuesto.Size = New System.Drawing.Size(188, 13)
    Me.EqtImpuesto.TabIndex = 68
    Me.EqtImpuesto.Text = "Impuestos enlazados al comprobante :"
    '
    'TblImpuesto
    '
    Me.TblImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TblImpuesto.Location = New System.Drawing.Point(16, 40)
    Me.TblImpuesto.Name = "TblImpuesto"
    Me.TblImpuesto.Size = New System.Drawing.Size(493, 168)
    Me.TblImpuesto.TabIndex = 33
    Me.TblImpuesto.UseCompatibleStateImageBehavior = False
    Me.TblImpuesto.View = System.Windows.Forms.View.Details
    '
    'EqtUsuario
    '
    Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.EqtUsuario.AutoSize = True
    Me.EqtUsuario.Location = New System.Drawing.Point(16, 376)
    Me.EqtUsuario.Name = "EqtUsuario"
    Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
    Me.EqtUsuario.TabIndex = 144
    Me.EqtUsuario.Text = "Ultimo usuario modificó :"
    '
    'TexUsuario
    '
    Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
    Me.TexUsuario.Location = New System.Drawing.Point(208, 376)
    Me.TexUsuario.Name = "TexUsuario"
    Me.TexUsuario.ReadOnly = True
    Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
    Me.TexUsuario.TabIndex = 143
    '
    'CComprobanteProducto
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(523, 406)
    Me.Controls.Add(Me.EqtUsuario)
    Me.Controls.Add(Me.TexUsuario)
    Me.Controls.Add(Me.EqtSeleccionComprobante)
    Me.Controls.Add(Me.OrejaCP)
    Me.Controls.Add(Me.CmbComprobante)
    Me.MaximizeBox = False
    Me.Name = "CComprobanteProducto"
    Me.Text = "Consultar configuración comprobante de producto"
    Me.OrejaCP.ResumeLayout(False)
    Me.OrejaCPDato.ResumeLayout(False)
    Me.OrejaCPDato.PerformLayout()
    Me.DisMedida.ResumeLayout(False)
    Me.DisMedida.PerformLayout()
    Me.DisImpuesto.ResumeLayout(False)
    Me.DisImpuesto.PerformLayout()
    Me.OrejaCPCuenta.ResumeLayout(False)
    Me.DisComentario.ResumeLayout(False)
    Me.DisImpresoras.ResumeLayout(False)
    Me.DisImpresoras.PerformLayout()
    Me.DisDeduccion.ResumeLayout(False)
    Me.DisDeduccion.PerformLayout()
    Me.DisImpresión.ResumeLayout(False)
    Me.DisImpresión.PerformLayout()
    Me.DisExistencia.ResumeLayout(False)
    Me.DisExistencia.PerformLayout()
    Me.DisDeducible.ResumeLayout(False)
    Me.DisDeducible.PerformLayout()
    Me.OrejaCPImpuesto.ResumeLayout(False)
    Me.DisValorImpuesto.ResumeLayout(False)
    Me.DisValorImpuesto.PerformLayout()
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

    Dim SeleccionComprobanteProducto As String
    Const Porcentaje As String = "%"
    Const Absoluto As String = "Abs"

    Private Sub CComprobanteProducto_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(9).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CComprobanteProducto_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "PENS03")
        ' datos combinada
        SeleccionComprobanteProducto = ""
        ' inicializar
        SubColumnasTblImpuesto()
    End Sub

    Private Sub SubColumnasTblImpuesto()
        With TblImpuesto
            .FullRowSelect = True
            With .Columns
                .Add("Nombre impuesto", 180, HorizontalAlignment.Left)
                .Add("Tipo valor", 100, HorizontalAlignment.Right)
                .Add("Valor", 100, HorizontalAlignment.Right)
            End With
        End With
    End Sub

    Private Sub CComprobanteProducto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto")
            ' Limpiar controles
            SubLimpiarTex()
            ' combinada comprobante de producto
            CmbComprobante.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbComprobante.Items.Add(FTbl("NombreComprobanteProducto").ToString)
            Next
            If SeleccionComprobanteProducto <> "" Then CmbComprobante.Text = SeleccionComprobanteProducto
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
        Dim Ciclo As Int32
        Dim Fila As Int32
        Try
            If CmbComprobante.Text <> "" Then
                ' Al no querer salvar los cambios, traemos la nueva informacion
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
                SubAbrirTblBD2("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & CmbComprobante.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' visualizar datos
                TexNombre.Text = FTbl("NombreComprobanteProducto").ToString
                TexReferencia.Text = FTbl("Referencia").ToString
                TexTitulo.Text = FTbl("Titulo").ToString
                TexCopia.Text = FTbl("Copias").ToString
                If CBool(FTbl("ConTransporte").ToString) Then
                    TexTransporte.Text = "Transporte Sí"
                Else
                    TexTransporte.Text = "Transporte No"
                End If
                If CBool(FTbl("ConCtaCompra").ToString) Then
                    TexCtaCpra.Text = "Cuenta compra Sí"
                Else
                    TexCtaCpra.Text = "Cuenta compra No"
                End If
                If CBool(FTbl("ConImputarProducto").ToString) Then
                    TexImputar.Text = "Imputar Sí"
                Else
                    TexImputar.Text = "Imputar No"
                End If
                TexLetra.Text = FTbl("Letra").ToString
                If CBool(FTbl("Valorizable").ToString) Then
                    TexValorizable.Text = "Valorizable Sí"
                Else
                    TexValorizable.Text = "Valorizable No"
                End If
                If CBool(FTbl("Descriminado").ToString) Then
                    TexImpositiva.Text = "Descriminado"
                Else
                    TexImpositiva.Text = "Incluido"
                End If
                If CBool(FTbl("MedidaVenta").ToString) Then
                    TexUnidad.Text = "U. medida Venta"
                Else
                    TexUnidad.Text = "U medida Compra"
                End If
                If CBool(FTbl("ConNumeracionRepetida").ToString) Then
                    TexRepetido.Text = "Nº repetido Sí"
                Else
                    TexRepetido.Text = "Nº repetido No"
                End If
                TexConfiguracionDeduccion.Text = FTbl("ConfiguracionDeduccion").ToString
                TexConfiguracionExistencia.Text = FTbl("ConfiguracionExistencia").ToString
                TexDeduccionCtaCte.Text = FTbl("DeduccionCtaCte").ToString
                TexConfiguracionImpresion.Text = FTbl("ConfiguracionImpresion").ToString
                TexTipoImpresora.Text = FTbl("ConfiguracionImpresora").ToString
                TexImpresora.Text = FTbl("TipoImpresora").ToString
                TexPuertoCOM.Text = FTbl("ImpresoraFiscalCOM").ToString
                If CBool(FTbl("ConPrevisualizar").ToString) Then
                    TexPrevisualizar.Text = "Previsualizar Sí"
                Else
                    TexPrevisualizar.Text = "Previsualizar No"
                End If
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                ' ATENCION: Ingresar impuestos incluidos: HECHO
                ' Borrar tabla impuestos
                TblImpuesto.Clear()
                ' Inicializar lista
                SubColumnasTblImpuesto()
                ' Ingresar impuestos del comprobante de producto
                For Ciclo = 0 To TTbl.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    With TblImpuesto
                        Fila = .Items.Count - 1
                        .Items.Add(FTbl2("NombreImpuesto").ToString, Fila)
                        If CBool(FTbl2("EsPorcentualNoAbsoluto").ToString) Then
                            .Items(Fila + 1).SubItems.Add(Porcentaje)
                        Else
                            .Items(Fila + 1).SubItems.Add(Absoluto)
                        End If
                        .Items(Fila + 1).SubItems.Add(FormatNumber(FTbl2("Valor").ToString, 2))
                    End With
                Next
                ' Inicializar controles
                SubControlesImpuesto()
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionComprobanteProducto = CmbComprobante.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaCPDato.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        For Each c As Control In Me.OrejaCPCuenta.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TblImpuesto.Items.Clear()
        TexUsuario.Text = ""
        TexUsuarioImpuesto.Text = ""
    End Sub

    Private Sub CmbComprobante_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbComprobante.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CComprobanteProducto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TblImpuesto_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblImpuesto.ColumnClick
        Dim TipoVariable As String
        If e.Column = 2 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblImpuesto, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub TblImpuesto_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblImpuesto.SelectedIndexChanged
        Try
            ' Traer el registro y habilitar controles
            If TblImpuesto.SelectedItems.Count > 0 Then
                ' datos seleccionados a las caja de texto
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & TexNombre.Text & "' AND NombreImpuesto = '" & TblImpuesto.SelectedItems(0).Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexUsuarioImpuesto.Text = FTbl("Usuario").ToString
                ' Activar y desactivar controles
                Cursor = Cursors.Default
            Else
                SubControlesImpuesto()
            End If
            SubLimpiarTex()
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubControlesImpuesto()
        TexUsuarioImpuesto.Text = ""
    End Sub

End Class
