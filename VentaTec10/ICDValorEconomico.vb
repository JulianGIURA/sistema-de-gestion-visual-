Public Class ICDValorEconomico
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
        Me.TblTipoValor.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents DisValor As System.Windows.Forms.GroupBox
    Friend WithEvents EqtCuenta As System.Windows.Forms.Label
    Friend WithEvents TexCuenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtFechaPago As System.Windows.Forms.Label
    Friend WithEvents TexFechaPago As System.Windows.Forms.TextBox
    Friend WithEvents EqtFirmante As System.Windows.Forms.Label
    Friend WithEvents TexFirmante As System.Windows.Forms.TextBox
    Friend WithEvents EqtValorDocumento1 As System.Windows.Forms.Label
    Friend WithEvents TexValorDocumento1 As System.Windows.Forms.TextBox
    Friend WithEvents EqtBanco As System.Windows.Forms.Label
    Friend WithEvents TexBanco As System.Windows.Forms.TextBox
    Friend WithEvents EqtFechaEmision As System.Windows.Forms.Label
    Friend WithEvents TexFechaEmision As System.Windows.Forms.TextBox
    Friend WithEvents EqtNumeroValor As System.Windows.Forms.Label
    Friend WithEvents TexNumeroValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporteValor As System.Windows.Forms.Label
    Friend WithEvents TexImporteValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtTipoValor As System.Windows.Forms.Label
    Friend WithEvents CmbTipoValor As System.Windows.Forms.ComboBox
    Friend WithEvents BtnEliminarValor As System.Windows.Forms.Button
    Friend WithEvents EqtRegistrado As System.Windows.Forms.Label
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents BtnValorCartera As System.Windows.Forms.Button
    Friend WithEvents CheckConPromedio As System.Windows.Forms.CheckBox
    Friend WithEvents EqtImporteFaltante As System.Windows.Forms.Label
    Friend WithEvents TexImporteFaltante As System.Windows.Forms.TextBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtObservacion As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TblTipoValor As System.Windows.Forms.ListView
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents BtnSiguienteTerminar As System.Windows.Forms.Button
    Friend WithEvents BtnNuevoValor As System.Windows.Forms.Button
    Friend WithEvents BtnModificarValor As System.Windows.Forms.Button
    Friend WithEvents BtnValidar As System.Windows.Forms.Button
    Friend WithEvents CheckPromedio As System.Windows.Forms.CheckBox
    Friend WithEvents EqtComentario2 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.DisValor = New System.Windows.Forms.GroupBox()
        Me.EqtComentario2 = New System.Windows.Forms.Label()
        Me.CheckPromedio = New System.Windows.Forms.CheckBox()
        Me.BtnValidar = New System.Windows.Forms.Button()
        Me.EqtObservacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtCuenta = New System.Windows.Forms.Label()
        Me.TexCuenta = New System.Windows.Forms.TextBox()
        Me.EqtFechaPago = New System.Windows.Forms.Label()
        Me.TexFechaPago = New System.Windows.Forms.TextBox()
        Me.EqtFirmante = New System.Windows.Forms.Label()
        Me.TexFirmante = New System.Windows.Forms.TextBox()
        Me.EqtValorDocumento1 = New System.Windows.Forms.Label()
        Me.TexValorDocumento1 = New System.Windows.Forms.TextBox()
        Me.EqtBanco = New System.Windows.Forms.Label()
        Me.TexBanco = New System.Windows.Forms.TextBox()
        Me.EqtFechaEmision = New System.Windows.Forms.Label()
        Me.TexFechaEmision = New System.Windows.Forms.TextBox()
        Me.EqtNumeroValor = New System.Windows.Forms.Label()
        Me.TexNumeroValor = New System.Windows.Forms.TextBox()
        Me.EqtImporteValor = New System.Windows.Forms.Label()
        Me.TexImporteValor = New System.Windows.Forms.TextBox()
        Me.EqtTipoValor = New System.Windows.Forms.Label()
        Me.CmbTipoValor = New System.Windows.Forms.ComboBox()
        Me.BtnValorCartera = New System.Windows.Forms.Button()
        Me.BtnEliminarValor = New System.Windows.Forms.Button()
        Me.BtnNuevoValor = New System.Windows.Forms.Button()
        Me.TblTipoValor = New System.Windows.Forms.ListView()
        Me.EqtRegistrado = New System.Windows.Forms.Label()
        Me.CheckConPromedio = New System.Windows.Forms.CheckBox()
        Me.Imagen3 = New System.Windows.Forms.PictureBox()
        Me.Imagen2 = New System.Windows.Forms.PictureBox()
        Me.Imagen1 = New System.Windows.Forms.PictureBox()
        Me.Imagen4 = New System.Windows.Forms.PictureBox()
        Me.EqtImporteFaltante = New System.Windows.Forms.Label()
        Me.TexImporteFaltante = New System.Windows.Forms.TextBox()
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.BtnSiguienteTerminar = New System.Windows.Forms.Button()
        Me.BtnModificarValor = New System.Windows.Forms.Button()
        Me.DisValor.SuspendLayout()
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Imagen2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'DisValor
        '
        Me.DisValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValor.Controls.Add(Me.EqtComentario2)
        Me.DisValor.Controls.Add(Me.CheckPromedio)
        Me.DisValor.Controls.Add(Me.BtnValidar)
        Me.DisValor.Controls.Add(Me.EqtObservacion)
        Me.DisValor.Controls.Add(Me.TexObservacion)
        Me.DisValor.Controls.Add(Me.EqtCuenta)
        Me.DisValor.Controls.Add(Me.TexCuenta)
        Me.DisValor.Controls.Add(Me.EqtFechaPago)
        Me.DisValor.Controls.Add(Me.TexFechaPago)
        Me.DisValor.Controls.Add(Me.EqtFirmante)
        Me.DisValor.Controls.Add(Me.TexFirmante)
        Me.DisValor.Controls.Add(Me.EqtValorDocumento1)
        Me.DisValor.Controls.Add(Me.TexValorDocumento1)
        Me.DisValor.Controls.Add(Me.EqtBanco)
        Me.DisValor.Controls.Add(Me.TexBanco)
        Me.DisValor.Controls.Add(Me.EqtFechaEmision)
        Me.DisValor.Controls.Add(Me.TexFechaEmision)
        Me.DisValor.Controls.Add(Me.EqtNumeroValor)
        Me.DisValor.Controls.Add(Me.TexNumeroValor)
        Me.DisValor.Controls.Add(Me.EqtImporteValor)
        Me.DisValor.Controls.Add(Me.TexImporteValor)
        Me.DisValor.Controls.Add(Me.EqtTipoValor)
        Me.DisValor.Controls.Add(Me.CmbTipoValor)
        Me.DisValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValor.Location = New System.Drawing.Point(16, 16)
        Me.DisValor.Name = "DisValor"
        Me.DisValor.Size = New System.Drawing.Size(496, 280)
        Me.DisValor.TabIndex = 192
        Me.DisValor.TabStop = False
        Me.DisValor.Text = "Ingreso/Egreso de valores"
        '
        'EqtComentario2
        '
        Me.EqtComentario2.Location = New System.Drawing.Point(16, 240)
        Me.EqtComentario2.Name = "EqtComentario2"
        Me.EqtComentario2.Size = New System.Drawing.Size(464, 32)
        Me.EqtComentario2.TabIndex = 228
        Me.EqtComentario2.Text = "El dato ""Número"" es un valor de identificación, que puede corresponder al número " & _
    "del cheque sin letra, o un número correlativo."
        '
        'CheckPromedio
        '
        Me.CheckPromedio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPromedio.Checked = True
        Me.CheckPromedio.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckPromedio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPromedio.Location = New System.Drawing.Point(336, 48)
        Me.CheckPromedio.Name = "CheckPromedio"
        Me.CheckPromedio.Size = New System.Drawing.Size(144, 16)
        Me.CheckPromedio.TabIndex = 215
        Me.CheckPromedio.Text = "&Cuenta valor promedio"
        '
        'BtnValidar
        '
        Me.BtnValidar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnValidar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnValidar.Location = New System.Drawing.Point(392, 176)
        Me.BtnValidar.Name = "BtnValidar"
        Me.BtnValidar.Size = New System.Drawing.Size(88, 24)
        Me.BtnValidar.TabIndex = 214
        Me.BtnValidar.Text = "&Validar C.U.I.T."
        '
        'EqtObservacion
        '
        Me.EqtObservacion.AutoSize = True
        Me.EqtObservacion.Location = New System.Drawing.Point(16, 208)
        Me.EqtObservacion.Name = "EqtObservacion"
        Me.EqtObservacion.Size = New System.Drawing.Size(73, 13)
        Me.EqtObservacion.TabIndex = 213
        Me.EqtObservacion.Text = "Observación :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Location = New System.Drawing.Point(96, 208)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.Size = New System.Drawing.Size(384, 20)
        Me.TexObservacion.TabIndex = 9
        '
        'EqtCuenta
        '
        Me.EqtCuenta.AutoSize = True
        Me.EqtCuenta.Location = New System.Drawing.Point(16, 112)
        Me.EqtCuenta.Name = "EqtCuenta"
        Me.EqtCuenta.Size = New System.Drawing.Size(47, 13)
        Me.EqtCuenta.TabIndex = 211
        Me.EqtCuenta.Text = "Cuenta :"
        '
        'TexCuenta
        '
        Me.TexCuenta.Location = New System.Drawing.Point(96, 112)
        Me.TexCuenta.Name = "TexCuenta"
        Me.TexCuenta.Size = New System.Drawing.Size(160, 20)
        Me.TexCuenta.TabIndex = 4
        '
        'EqtFechaPago
        '
        Me.EqtFechaPago.AutoSize = True
        Me.EqtFechaPago.Location = New System.Drawing.Point(264, 80)
        Me.EqtFechaPago.Name = "EqtFechaPago"
        Me.EqtFechaPago.Size = New System.Drawing.Size(66, 13)
        Me.EqtFechaPago.TabIndex = 209
        Me.EqtFechaPago.Text = "F. pago (R) :"
        '
        'TexFechaPago
        '
        Me.TexFechaPago.Location = New System.Drawing.Point(336, 80)
        Me.TexFechaPago.Name = "TexFechaPago"
        Me.TexFechaPago.Size = New System.Drawing.Size(144, 20)
        Me.TexFechaPago.TabIndex = 3
        '
        'EqtFirmante
        '
        Me.EqtFirmante.AutoSize = True
        Me.EqtFirmante.Location = New System.Drawing.Point(264, 112)
        Me.EqtFirmante.Name = "EqtFirmante"
        Me.EqtFirmante.Size = New System.Drawing.Size(53, 13)
        Me.EqtFirmante.TabIndex = 207
        Me.EqtFirmante.Text = "Firmante :"
        '
        'TexFirmante
        '
        Me.TexFirmante.Location = New System.Drawing.Point(336, 112)
        Me.TexFirmante.Name = "TexFirmante"
        Me.TexFirmante.Size = New System.Drawing.Size(144, 20)
        Me.TexFirmante.TabIndex = 5
        '
        'EqtValorDocumento1
        '
        Me.EqtValorDocumento1.AutoSize = True
        Me.EqtValorDocumento1.Location = New System.Drawing.Point(16, 176)
        Me.EqtValorDocumento1.Name = "EqtValorDocumento1"
        Me.EqtValorDocumento1.Size = New System.Drawing.Size(0, 13)
        Me.EqtValorDocumento1.TabIndex = 205
        '
        'TexValorDocumento1
        '
        Me.TexValorDocumento1.Location = New System.Drawing.Point(96, 176)
        Me.TexValorDocumento1.Name = "TexValorDocumento1"
        Me.TexValorDocumento1.Size = New System.Drawing.Size(232, 20)
        Me.TexValorDocumento1.TabIndex = 8
        '
        'EqtBanco
        '
        Me.EqtBanco.AutoSize = True
        Me.EqtBanco.Location = New System.Drawing.Point(272, 144)
        Me.EqtBanco.Name = "EqtBanco"
        Me.EqtBanco.Size = New System.Drawing.Size(44, 13)
        Me.EqtBanco.TabIndex = 203
        Me.EqtBanco.Text = "Banco :"
        '
        'TexBanco
        '
        Me.TexBanco.Location = New System.Drawing.Point(336, 144)
        Me.TexBanco.Name = "TexBanco"
        Me.TexBanco.Size = New System.Drawing.Size(144, 20)
        Me.TexBanco.TabIndex = 7
        '
        'EqtFechaEmision
        '
        Me.EqtFechaEmision.AutoSize = True
        Me.EqtFechaEmision.Location = New System.Drawing.Point(16, 80)
        Me.EqtFechaEmision.Name = "EqtFechaEmision"
        Me.EqtFechaEmision.Size = New System.Drawing.Size(60, 13)
        Me.EqtFechaEmision.TabIndex = 196
        Me.EqtFechaEmision.Text = "F. emisión :"
        '
        'TexFechaEmision
        '
        Me.TexFechaEmision.Location = New System.Drawing.Point(96, 80)
        Me.TexFechaEmision.Name = "TexFechaEmision"
        Me.TexFechaEmision.Size = New System.Drawing.Size(160, 20)
        Me.TexFechaEmision.TabIndex = 2
        '
        'EqtNumeroValor
        '
        Me.EqtNumeroValor.AutoSize = True
        Me.EqtNumeroValor.Location = New System.Drawing.Point(16, 144)
        Me.EqtNumeroValor.Name = "EqtNumeroValor"
        Me.EqtNumeroValor.Size = New System.Drawing.Size(67, 13)
        Me.EqtNumeroValor.TabIndex = 194
        Me.EqtNumeroValor.Text = "Número (R) :"
        '
        'TexNumeroValor
        '
        Me.TexNumeroValor.Location = New System.Drawing.Point(96, 144)
        Me.TexNumeroValor.Name = "TexNumeroValor"
        Me.TexNumeroValor.Size = New System.Drawing.Size(160, 20)
        Me.TexNumeroValor.TabIndex = 6
        '
        'EqtImporteValor
        '
        Me.EqtImporteValor.AutoSize = True
        Me.EqtImporteValor.Location = New System.Drawing.Point(16, 48)
        Me.EqtImporteValor.Name = "EqtImporteValor"
        Me.EqtImporteValor.Size = New System.Drawing.Size(74, 13)
        Me.EqtImporteValor.TabIndex = 192
        Me.EqtImporteValor.Text = "Importe $ (R) :"
        '
        'TexImporteValor
        '
        Me.TexImporteValor.Location = New System.Drawing.Point(96, 48)
        Me.TexImporteValor.Name = "TexImporteValor"
        Me.TexImporteValor.Size = New System.Drawing.Size(160, 20)
        Me.TexImporteValor.TabIndex = 1
        Me.TexImporteValor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtTipoValor
        '
        Me.EqtTipoValor.AutoSize = True
        Me.EqtTipoValor.Location = New System.Drawing.Point(16, 16)
        Me.EqtTipoValor.Name = "EqtTipoValor"
        Me.EqtTipoValor.Size = New System.Drawing.Size(60, 13)
        Me.EqtTipoValor.TabIndex = 186
        Me.EqtTipoValor.Text = "Tipo valor :"
        '
        'CmbTipoValor
        '
        Me.CmbTipoValor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoValor.Location = New System.Drawing.Point(96, 16)
        Me.CmbTipoValor.Name = "CmbTipoValor"
        Me.CmbTipoValor.Size = New System.Drawing.Size(384, 21)
        Me.CmbTipoValor.Sorted = True
        Me.CmbTipoValor.TabIndex = 0
        '
        'BtnValorCartera
        '
        Me.BtnValorCartera.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnValorCartera.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnValorCartera.Location = New System.Drawing.Point(528, 120)
        Me.BtnValorCartera.Name = "BtnValorCartera"
        Me.BtnValorCartera.Size = New System.Drawing.Size(104, 24)
        Me.BtnValorCartera.TabIndex = 12
        Me.BtnValorCartera.Text = "&Valor en cartera"
        '
        'BtnEliminarValor
        '
        Me.BtnEliminarValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminarValor.Enabled = False
        Me.BtnEliminarValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminarValor.Location = New System.Drawing.Point(528, 224)
        Me.BtnEliminarValor.Name = "BtnEliminarValor"
        Me.BtnEliminarValor.Size = New System.Drawing.Size(104, 24)
        Me.BtnEliminarValor.TabIndex = 14
        Me.BtnEliminarValor.Text = "&Eliminar datos"
        '
        'BtnNuevoValor
        '
        Me.BtnNuevoValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnNuevoValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnNuevoValor.Location = New System.Drawing.Point(528, 48)
        Me.BtnNuevoValor.Name = "BtnNuevoValor"
        Me.BtnNuevoValor.Size = New System.Drawing.Size(104, 24)
        Me.BtnNuevoValor.TabIndex = 11
        Me.BtnNuevoValor.Text = "&Alta de valor"
        '
        'TblTipoValor
        '
        Me.TblTipoValor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblTipoValor.Location = New System.Drawing.Point(16, 320)
        Me.TblTipoValor.MultiSelect = False
        Me.TblTipoValor.Name = "TblTipoValor"
        Me.TblTipoValor.Size = New System.Drawing.Size(496, 104)
        Me.TblTipoValor.TabIndex = 10
        Me.TblTipoValor.UseCompatibleStateImageBehavior = False
        Me.TblTipoValor.View = System.Windows.Forms.View.Details
        '
        'EqtRegistrado
        '
        Me.EqtRegistrado.AutoSize = True
        Me.EqtRegistrado.Location = New System.Drawing.Point(24, 304)
        Me.EqtRegistrado.Name = "EqtRegistrado"
        Me.EqtRegistrado.Size = New System.Drawing.Size(141, 13)
        Me.EqtRegistrado.TabIndex = 218
        Me.EqtRegistrado.Text = "Lista de valores ingresados :"
        '
        'CheckConPromedio
        '
        Me.CheckConPromedio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckConPromedio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckConPromedio.Location = New System.Drawing.Point(528, 336)
        Me.CheckConPromedio.Name = "CheckConPromedio"
        Me.CheckConPromedio.Size = New System.Drawing.Size(104, 16)
        Me.CheckConPromedio.TabIndex = 16
        Me.CheckConPromedio.Text = "&Calcular promedio"
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(560, 160)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 221
        Me.Imagen3.TabStop = False
        '
        'Imagen2
        '
        Me.Imagen2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen2.Location = New System.Drawing.Point(560, 88)
        Me.Imagen2.Name = "Imagen2"
        Me.Imagen2.Size = New System.Drawing.Size(32, 32)
        Me.Imagen2.TabIndex = 222
        Me.Imagen2.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(560, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 223
        Me.Imagen1.TabStop = False
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(560, 264)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 220
        Me.Imagen4.TabStop = False
        '
        'EqtImporteFaltante
        '
        Me.EqtImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImporteFaltante.AutoSize = True
        Me.EqtImporteFaltante.Location = New System.Drawing.Point(16, 432)
        Me.EqtImporteFaltante.Name = "EqtImporteFaltante"
        Me.EqtImporteFaltante.Size = New System.Drawing.Size(132, 13)
        Me.EqtImporteFaltante.TabIndex = 225
        Me.EqtImporteFaltante.Text = "Importe faltante a imputar :"
        '
        'TexImporteFaltante
        '
        Me.TexImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImporteFaltante.Location = New System.Drawing.Point(176, 432)
        Me.TexImporteFaltante.Name = "TexImporteFaltante"
        Me.TexImporteFaltante.ReadOnly = True
        Me.TexImporteFaltante.Size = New System.Drawing.Size(336, 20)
        Me.TexImporteFaltante.TabIndex = 224
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(520, 360)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(120, 90)
        Me.DisComentario.TabIndex = 226
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(104, 65)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Si desea editar valores ya ingresados, puede seleccionarlos de la lista de valore" & _
    "s."
        '
        'BtnSiguienteTerminar
        '
        Me.BtnSiguienteTerminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSiguienteTerminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnSiguienteTerminar.Location = New System.Drawing.Point(528, 296)
        Me.BtnSiguienteTerminar.Name = "BtnSiguienteTerminar"
        Me.BtnSiguienteTerminar.Size = New System.Drawing.Size(104, 32)
        Me.BtnSiguienteTerminar.TabIndex = 15
        Me.BtnSiguienteTerminar.Text = "&Siguiente/Terminar"
        '
        'BtnModificarValor
        '
        Me.BtnModificarValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificarValor.Enabled = False
        Me.BtnModificarValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificarValor.Location = New System.Drawing.Point(528, 192)
        Me.BtnModificarValor.Name = "BtnModificarValor"
        Me.BtnModificarValor.Size = New System.Drawing.Size(104, 24)
        Me.BtnModificarValor.TabIndex = 13
        Me.BtnModificarValor.Text = "&Modificar datos"
        '
        'ICDValorEconomico
        '
        Me.AcceptButton = Me.BtnNuevoValor
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(648, 462)
        Me.ControlBox = False
        Me.Controls.Add(Me.BtnModificarValor)
        Me.Controls.Add(Me.BtnSiguienteTerminar)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.EqtImporteFaltante)
        Me.Controls.Add(Me.TexImporteFaltante)
        Me.Controls.Add(Me.EqtRegistrado)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen2)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.CheckConPromedio)
        Me.Controls.Add(Me.TblTipoValor)
        Me.Controls.Add(Me.BtnValorCartera)
        Me.Controls.Add(Me.BtnEliminarValor)
        Me.Controls.Add(Me.BtnNuevoValor)
        Me.Controls.Add(Me.DisValor)
        Me.Name = "ICDValorEconomico"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Ingreso/Egreso de tipo de valores"
        Me.DisValor.ResumeLayout(False)
        Me.DisValor.PerformLayout()
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Imagen2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Imagen4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Private Sub ESValores_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Ciclo As Int32
        Try
            ' Icono ventana
            SubIconVentana(Me, "money")
            SubIcon(Imagen1, "Hard Drive")
            SubIcon(Imagen2, "Pretty Checkbook")
            SubIcon(Imagen3, "Documents")
            SubIcon(Imagen4, "Money")
            ' Inicializar
            With TblTipoValor
                .FullRowSelect = True
                .Columns.Add("Número", 95, HorizontalAlignment.Left)
                .Columns.Add("Tipo valor", 160, HorizontalAlignment.Left)
                .Columns.Add("Importe", 100, HorizontalAlignment.Right)
                .Columns.Add("¿En cartera?", 90, HorizontalAlignment.Left)
                .Columns.Add("Comprobante cartera", 125, HorizontalAlignment.Left)
                .Columns.Add("Cliente/Proveedor/Banco cartera", 160, HorizontalAlignment.Left)
                .Columns.Add("Número cartera", 90, HorizontalAlignment.Left)
                .Columns.Add("Egreso Total", 80, HorizontalAlignment.Left)
            End With
            SubAbrirTblBD("SELECT * FROM VTipoValor ORDER BY NombreTipoValor")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            ' combinada tipo valor
            CmbTipoValor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbTipoValor.Items.Add(FTbl("NombreTipoValor").ToString)
            Next
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            ' Colocar por defecto con calculo o no
            If CBool(FTblRgt("ConCalculoPromedio").ToString) Then
                CheckConPromedio.Checked = True
            Else
                CheckConPromedio.Checked = False
            End If
            ' Habilitar valores cartera en caso necesario
            If FTblRgt("OperacionEnCartera").ToString = "Suma" Then
                BtnValorCartera.Enabled = False
            Else
                BtnValorCartera.Enabled = True
            End If
            ' documento
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            EqtValorDocumento1.Text = FTblGral("NombreDocumento").ToString
            ' Indicar valor a imputar
            TexImporteFaltante.Text = FTblRgt("ImporteTotal").ToString
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbTipoValor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbTipoValor.SelectedIndexChanged
        Try
            If CmbTipoValor.Text <> "" Then
                SubAbrirTblBD("SELECT * FROM VTipoValor WHERE NombreTipoValor = '" & CmbTipoValor.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                If CBool(FTbl("ConFecha").ToString) Then
                    TexFechaEmision.ReadOnly = False
                Else
                    TexFechaEmision.Text = ""
                    TexFechaEmision.ReadOnly = True
                End If
                If Not CBool(FTbl("ConBanco").ToString) Then
                    TexBanco.Text = ""
                    TexBanco.ReadOnly = True
                Else
                    TexBanco.ReadOnly = False
                End If
                If Not CBool(FTbl("ConCuenta").ToString) Then
                    TexCuenta.Text = ""
                    TexCuenta.ReadOnly = True
                Else
                    TexCuenta.ReadOnly = False
                End If
                If Not CBool(FTbl("ConValorDocumento1").ToString) Then
                    TexValorDocumento1.Text = ""
                    TexValorDocumento1.ReadOnly = True
                Else
                    TexValorDocumento1.ReadOnly = False
                End If
                BtnValidar.Enabled = CBool(FTbl("ConValorDocumento1").ToString)
                If Not CBool(FTbl("ConFirmante").ToString) Then
                    TexFirmante.Text = ""
                    TexFirmante.ReadOnly = True
                Else
                    TexFirmante.ReadOnly = False
                End If
                CheckPromedio.Checked = CBool(FTbl("CuentaCalculoPromedio").ToString)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexFechaEmision_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFechaEmision.KeyUp
        SubCondicionFecha(TexFechaEmision, e.KeyCode)
    End Sub

    Private Sub TexFechaPago_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFechaPago.KeyUp
        SubCondicionFecha(TexFechaPago, e.KeyCode)
    End Sub

    Private Sub BtnNuevoValor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnNuevoValor.Click
        Dim Fila As Int32
        Try
            ' Registrar el valor en caso de haber un tipo de valor seleccionado
            If CmbTipoValor.Text = "" And Not BtnNuevoValor.Text = "&Alta de valor" Then
                MessageBox.Show(CmtFaltaDatoRequerido, _
                                CmtTituloMensaje, _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                If BtnNuevoValor.Text = "&Habilitar alta" Then
                    BtnEliminarValor.Enabled = False
                    BtnModificarValor.Enabled = False
                    CmbTipoValor.Enabled = True
                    CmbTipoValor.SelectedIndex = -1
                    BtnNuevoValor.Text = "&Alta de valor"
                    SubLimpiarTex()
                Else
                    Cursor = Cursors.WaitCursor
                    SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero")
                    SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
                    Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                    Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
                    ' Saber si no supera el importe total del comprobante
                    If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) - Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text)) < 0 Then
                        ' El valor es mayor, no registrar
                        MessageBox.Show(CmtSuperaImputar, _
                                        CmtTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Registrar ya que el valor no es mayor al faltante
                        FNTblRgt("NombreComprobanteDinero") = GlbNombreComprobanteDinero
                        FNTblRgt("ClienteProveedorBancoES") = GlbClienteProveedorBancoES
                        FNTblRgt("PtoVtaComprobante") = GlbPtoVtaComprobanteDinero
                        FNTblRgt("NumeroComprobante") = GlbNumeroComprobanteDinero
                        FNTblRgt("Referencia") = GlbReferenciaComprobanteDinero
                        FNTblRgt("MovimientoConCartera") = FTblRgt2("MovimientoConCartera").ToString
                        FNTblRgt("ClienteProveedorBancoES") = FTblRgt2("ClienteProveedorBancoES").ToString
                        FNTblRgt("NombreTipoValor") = CmbTipoValor.Text
                        FNTblRgt("Importe") = Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                        If TexFechaEmision.ReadOnly Or TexFechaEmision.Text = "" Then
                            FNTblRgt("ConFecha") = False
                            FNTblRgt("FechaEmision") = TexFechaPago.Text
                        Else
                            FNTblRgt("ConFecha") = True
                            FNTblRgt("FechaEmision") = TexFechaEmision.Text
                        End If
                        FNTblRgt("FechaPago") = TexFechaPago.Text
                        If TexBanco.ReadOnly Then
                            FNTblRgt("ConBanco") = False
                        Else
                            FNTblRgt("ConBanco") = True
                            FNTblRgt("Banco") = TexBanco.Text
                        End If
                        If TexValorDocumento1.ReadOnly Then
                            FNTblRgt("ConValorDocumento1") = False
                        Else
                            FNTblRgt("ConValorDocumento1") = True
                            FNTblRgt("ValorDocumento1") = TexValorDocumento1.Text
                        End If
                        FNTblRgt("Numero") = TexNumeroValor.Text
                        If TexCuenta.ReadOnly Then
                            FNTblRgt("ConCuenta") = False
                        Else
                            FNTblRgt("ConCuenta") = True
                            FNTblRgt("Cuenta") = TexCuenta.Text
                        End If
                        If TexFirmante.ReadOnly Then
                            FNTblRgt("ConFirmante") = False
                        Else
                            FNTblRgt("ConFirmante") = True
                            FNTblRgt("Firmante") = TexFirmante.Text
                        End If
                        FNTblRgt("CuentaCalculoPromedio") = CheckPromedio.Checked
                        FNTblRgt("Usuario") = UsuarioActual
                        FNTblRgt("Observacion") = TexObservacion.Text
                        ' nueva fila a la tabla
                        TTblRgt.Rows.Add(FNTblRgt)
                        ' datos en base
                        BDTblRgt.Update(TTblRgt)
                        TTblRgt.AcceptChanges()
                        ' valor a lista
                        With TblTipoValor
                            Fila = .Items.Count - 1
                            .Items.Add(TexNumeroValor.Text, Fila)
                            .Items(Fila + 1).SubItems.Add(CmbTipoValor.Text)
                            .Items(Fila + 1).SubItems.Add(TexImporteValor.Text)
                            .Items(Fila + 1).SubItems.Add("No")
                        End With
                        ' Descontar de valor a imputar
                        TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) - Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text)), 2)
                        ' Si el valor es cero, ejecutar siguiente paso
                        If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) = 0 Then BtnSiguienteTerminar_Click(sender, e)
                    End If
                    Cursor = Cursors.Default
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexImporteValor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexImporteValor.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexImporteValor, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub BtnSiguienteTerminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSiguienteTerminar.Click
        Dim Ciclo As Int32
        Try
            ' Verificar que el faltante a imputar sea cero
            If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) > 0 Then
                ' Faltan valores a informar
                MessageBox.Show(CmtFaltaValor, _
                                   CmtTituloMensaje, _
                                   MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' siguiente paso
                ' ATENCION: Saber si hay que hacer calculo promedio
                If CheckConPromedio.Checked Then
                    ' Calcular promedio
                    Dim FrmCFechaPromedio As New CFechaPromedio
                    FrmCFechaPromedio.ShowDialog()
                End If
                ' ATENCION: SI SE SUMA EN CARTERA SUMAR VALORES A TABLA DE VALORES CARTERA DE LO CONTRARIO RESTAR
                ' Diferenciar entre suma o resta
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                If FTblRgt("OperacionEnCartera").ToString = "Suma" Then
                    ' Suma en cartera, ingresar valores
                    ' base registro
                    SubAbrirTblBDRgt2("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
                    SubAbrirTblBDRgt3("SELECT * FROM VTipoValorCarteraVigente")
                    ' Ingresar cada uno de los valores en cartera
                    For Ciclo = 0 To TTblRgt2.Rows.Count - 1
                        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(Ciclo)
                        Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
                        ' Saber si está configurado ingresar a la cartera o no
                        SubAbrirTblBD("SELECT * FROM VTipoValor WHERE NombreTipoValor = '" & FTblRgt2("NombreTipoValor").ToString & "'")
                        Dim FTbl As DataRow = TTbl.Rows(0)
                        If CBool(Err.Number) Then
                            Err.Clear()
                        Else
                            If CBool(FTbl("IngresaEnCartera").ToString) Then
                                FNTblRgt3("NombreComprobanteDinero") = FTblRgt2("NombreComprobanteDinero").ToString
                                FNTblRgt3("PtoVtaComprobante") = FTblRgt2("PtoVtaComprobante").ToString
                                FNTblRgt3("NumeroComprobante") = FTblRgt2("NumeroComprobante").ToString
                                FNTblRgt3("Referencia") = FTblRgt2("Referencia").ToString
                                FNTblRgt3("MovimientoConCartera") = FTblRgt2("MovimientoConCartera").ToString
                                FNTblRgt3("ClienteProveedorBancoES") = FTblRgt2("ClienteProveedorBancoES").ToString
                                FNTblRgt3("NombreTipoValor") = FTblRgt2("NombreTipoValor").ToString
                                FNTblRgt3("Importe") = FTblRgt2("Importe").ToString
                                FNTblRgt3("ConFecha") = FTblRgt2("ConFecha").ToString
                                FNTblRgt3("FechaEmision") = FTblRgt2("FechaEmision").ToString
                                FNTblRgt3("FechaPago") = FTblRgt2("FechaPago").ToString
                                FNTblRgt3("ConBanco") = FTblRgt2("ConBanco").ToString
                                FNTblRgt3("Banco") = FTblRgt2("Banco").ToString
                                FNTblRgt3("ConValorDocumento1") = FTblRgt2("ConValorDocumento1").ToString
                                FNTblRgt3("ValorDocumento1") = FTblRgt2("ValorDocumento1").ToString
                                FNTblRgt3("Numero") = FTblRgt2("Numero").ToString
                                FNTblRgt3("ConCuenta") = FTblRgt2("ConCuenta").ToString
                                FNTblRgt3("Cuenta") = FTblRgt2("Cuenta").ToString
                                FNTblRgt3("ConFirmante") = FTblRgt2("ConFirmante").ToString
                                FNTblRgt3("Firmante") = FTblRgt2("Firmante").ToString
                                FNTblRgt3("Usuario") = FTblRgt2("Usuario").ToString
                                FNTblRgt3("Observacion") = FTblRgt2("Observacion").ToString
                                ' nueva fila a la tabla
                                TTblRgt3.Rows.Add(FNTblRgt3)
                                BDTblRgt3.Update(TTblRgt3)
                                TTblRgt3.AcceptChanges()
                            End If
                        End If
                    Next
                Else
                    ' Resta en cartera
                    ' Restar en cartera aquelos valores económicos que fueron seleccionados de la cartera
                    ' Recorremos cada valor registrado
                    For Ciclo = 0 To TblTipoValor.Items.Count - 1
                        ' Descontar aquellos quwe son de la cartera
                        If TblTipoValor.Items(Ciclo).SubItems(3).Text = "Sí" Then
                            ' El valor fue descontado de la cartera
                            ' Borrarlo de la tabla
                            SubAbrirTblBDRgt3("SELECT * FROM VTipoValorCarteraVigente WHERE Referencia = '" & TblTipoValor.Items(0).SubItems(4).Text.Substring(0, 3) & "' AND PtoVtaComprobante = " & Val(Mid(TblTipoValor.Items(0).SubItems(4).Text, 7, 4)) & " AND NumeroComprobante = " & Val(Mid(TblTipoValor.Items(0).SubItems(4).Text, 12, 8)) & " AND ClienteProveedorBancoES = '" & TblTipoValor.Items(0).SubItems(5).Text & "' AND Numero = '" & TblTipoValor.Items(0).SubItems(6).Text & "'")
                            Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
                            ' ATENCION: SABER SI EL RETIRO ES PARCIAL: HECHO
                            If TblTipoValor.Items(Ciclo).SubItems(7).Text = "Sí" Then
                                ' El retiro es total
                                ' Eliminar registro
                                FTblRgt3.Delete()
                                BDTblRgt3.Update(TTblRgt3)
                                TTblRgt3.AcceptChanges()
                            Else
                                ' El retiro es parcial
                                ' Descontar el importe
                                FTblRgt3("Importe") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Importe").ToString)) - Val(FnFormulaNumeroComaPorPunto(TblTipoValor.Items(Ciclo).SubItems(2).Text))
                                ' datos a base
                                BDTblRgt3.Update(TTblRgt3)
                                TTblRgt3.AcceptChanges()
                            End If
                        End If
                    Next
                End If
                ' ATENCION: 14/06/2008 SE EVALUA ADJUDICACION DE COMPROBANTES DE PRODUCTO, Y EL COMPROBANTE SE IMPRIME EN EComprobanteDinero
                ' Cerramos
                Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            GlbCancelar = True
        End Try
    End Sub

    Private Sub BtnEliminarValor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminarValor.Click
        Dim ValorFaltante As Double
        Try
            ' Verificar que hay un valor seleccionado
            If TblTipoValor.SelectedItems.Count > 0 Then
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "del tipo de valor número " & TexNumeroValor.Text & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "' AND Numero = '" & TblTipoValor.SelectedItems(0).Text & "'")
                    ' Saber existencia de registro
                    Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                    ' Registrar valor imputado en caso que se elimine
                    ValorFaltante = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Importe").ToString))
                    ' Eliminar registro
                    FTblRgt.Delete()
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    ' Borrar registro en pantalla
                    SubLimpiarTex()
                    ' Borrar valor en la lista
                    Dim Item As System.Windows.Forms.ListViewItem
                    For Each Item In TblTipoValor.SelectedItems
                        TblTipoValor.Items.Remove(Item)
                    Next
                    ' Activar y desactivar controles
                    BtnEliminarValor.Enabled = False
                    BtnModificarValor.Enabled = False
                    BtnNuevoValor.Text = "&Alta de valor"
                    ' Restar valor faltante de comprobantes
                    TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ValorFaltante, 2)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisValor.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
    End Sub

    Private Sub BtnModificarValor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnModificarValor.Click
        Dim ImporteAntiguo As Double
        Try
            If TblTipoValor.SelectedItems.Count > 0 Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "' AND Numero = '" & TblTipoValor.SelectedItems(0).Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                ' Saber valor antiguo de importe
                ImporteAntiguo = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Importe").ToString))
                ' Saber si no supera el importe total del comprobante
                If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ImporteAntiguo - Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text)) < 0 Then
                    ' El valor es mayor, no registrar
                    MessageBox.Show(CmtSuperaImputar, _
                                    CmtTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    ' Registrar ya que el valor no es mayor al faltante
                    ' No hubo error, registrar modificaciones
                    FTblRgt("Importe") = Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                    FTblRgt("FechaPago") = TexFechaPago.Text
                    If Not TexFechaEmision.ReadOnly Then
                        FTblRgt("FechaEmision") = TexFechaEmision.Text
                    Else
                        FTblRgt("FechaEmision") = TexFechaPago.Text
                    End If
                    If Not TexBanco.ReadOnly Then FTblRgt("Banco") = TexBanco.Text
                    If Not TexValorDocumento1.ReadOnly Then FTblRgt("ValorDocumento1") = TexValorDocumento1.Text
                    If Not TexCuenta.ReadOnly Then FTblRgt("Cuenta") = TexCuenta.Text
                    If Not TexFirmante.ReadOnly Then FTblRgt("Firmante") = TexFirmante.Text
                    FTblRgt("CuentaCalculoPromedio") = CheckPromedio.Checked
                    FTblRgt("Observacion") = TexObservacion.Text
                    ' datos a base
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    ' ATENCION: CUANTO MENOS CLICK MEJOR, ASI QUE ANULAMOS EL MENSAJE Y SE NOTA EL CAMBIO POR EL CAMBIO EN CONTROL TABLA
                    '' Indicar que fue con éxito
                    'MessageBox.Show(CmtModificado, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' En caso de modificar el importe cambiar el valor faltante
                    TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ImporteAntiguo - Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text)), 2)
                    ' Cambiar el valor en la lista
                    TblTipoValor.Items(TblTipoValor.FocusedItem.Index).SubItems(2).Text = TexImporteValor.Text
                    ' Activar y desactivar controles
                    BtnEliminarValor.Enabled = False
                    BtnModificarValor.Enabled = False
                    BtnNuevoValor.Text = "&Alta de valor"
                End If
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblTipoValor_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblTipoValor.ColumnClick
        Dim TipoVariable As String
        If e.Column = 2 Or e.Column = 7 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblTipoValor, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub BtnValorCartera_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnValorCartera.Click
        Dim Ciclo As Int32
        Dim Fila As Int32
        ' variables globales
        GlbImporteFaltanteCDIV = Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text))
        ' LLamar ventana
        Dim FrmICDValorCartera As New ICDValorCartera
        FrmICDValorCartera.ShowDialog()
        ' ATENCION: SABER QUE VALORES FUERON TRASLADADOS
        ' De acuerdo a lo ingresado en la tabla de productos trasladados pasar los datos a pantalla
        With TblTipoValor
            For Ciclo = 0 To FrmICDValorCartera.TblValorExtraido.Items.Count - 1
                Fila = .Items.Count - 1
                .Items.Add(FrmICDValorCartera.TblValorExtraido.Items(Ciclo).SubItems(2).Text, Fila)
                .Items(Fila + 1).SubItems.Add(FrmICDValorCartera.TblValorExtraido.Items(Ciclo).SubItems(4).Text)
                .Items(Fila + 1).SubItems.Add(FrmICDValorCartera.TblValorExtraido.Items(Ciclo).SubItems(5).Text)
                .Items(Fila + 1).SubItems.Add("Sí")
                .Items(Fila + 1).SubItems.Add(FrmICDValorCartera.TblValorExtraido.Items(Ciclo).Text)
                .Items(Fila + 1).SubItems.Add(FrmICDValorCartera.TblValorExtraido.Items(Ciclo).SubItems(1).Text)
                .Items(Fila + 1).SubItems.Add(FrmICDValorCartera.TblValorExtraido.Items(Ciclo).SubItems(2).Text)
                .Items(Fila + 1).SubItems.Add(FrmICDValorCartera.TblValorExtraido.Items(Ciclo).SubItems(7).Text)
                ' Actualizar el importe faltante
                TexImporteFaltante.Text = Str(GlbImporteFaltanteCDIV)
            Next
        End With
    End Sub

    Private Sub BtnValidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnValidar.Click
        SubCUITValido(TexValorDocumento1.Text)
        'If FnCUITValido(TexValorDocumento1.Text) Then
        'MessageBox.Show(CmtCUITValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        'Else
        'MessageBox.Show(CmtCUITNoValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End If
    End Sub

    Private Sub ListaTipoValor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTipoValor.Click
        Try
            ' Traer el registro y habilitar controles
            If TblTipoValor.SelectedItems.Count > 0 Then
                ' datos seleccionados a las caja de texto
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "' AND Numero = '" & TblTipoValor.SelectedItems(0).Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                CmbTipoValor.Text = FTblRgt("NombreComprobanteDinero").ToString
                CmbTipoValor.Enabled = False
                TexNumeroValor.Text = FTblRgt("Numero").ToString
                TexImporteValor.Text = FTblRgt("Importe").ToString
                TexFechaPago.Text = FormatDateTime(CDate(FTblRgt("FechaPago").ToString), DateFormat.ShortDate)
                If CBool(FTblRgt("ConFecha").ToString) Then
                    TexFechaEmision.ReadOnly = False
                    TexFechaEmision.Text = FormatDateTime(CDate(FTblRgt("FechaEmision").ToString), DateFormat.ShortDate)
                Else
                    TexFechaEmision.Text = ""
                    TexFechaEmision.ReadOnly = True
                End If
                If CBool(FTblRgt("ConBanco").ToString) Then
                    TexBanco.ReadOnly = False
                    TexBanco.Text = FTblRgt("Banco").ToString
                Else
                    TexBanco.Text = ""
                    TexBanco.ReadOnly = True
                End If
                If CBool(FTblRgt("ConValorDocumento1").ToString) Then
                    TexValorDocumento1.Text = FTblRgt("ValorDocumento1").ToString
                    TexValorDocumento1.ReadOnly = False
                    BtnValidar.Enabled = True
                Else
                    TexValorDocumento1.Text = ""
                    TexValorDocumento1.ReadOnly = True
                    BtnValidar.Enabled = False
                End If
                If CBool(FTblRgt("ConCuenta").ToString) Then
                    TexCuenta.ReadOnly = False
                    TexCuenta.Text = FTblRgt("Cuenta").ToString
                Else
                    TexCuenta.Text = ""
                    TexCuenta.ReadOnly = True
                End If
                If CBool(FTblRgt("ConFirmante").ToString) Then
                    TexFirmante.ReadOnly = False
                    TexFirmante.Text = FTblRgt("Firmante").ToString
                Else
                    TexFirmante.Text = ""
                    TexFirmante.ReadOnly = True
                End If
                CheckPromedio.Checked = CBool(FTblRgt("CuentaCalculoPromedio").ToString)
                TexObservacion.Text = FTblRgt("Observacion").ToString
                ' Activar y desactivar controles
                BtnEliminarValor.Enabled = True
                BtnModificarValor.Enabled = True
                BtnNuevoValor.Text = "&Alta de valor"
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Activar y desactivar controles
            BtnEliminarValor.Enabled = False
            BtnModificarValor.Enabled = False
            CmbTipoValor.Enabled = True
            CmbTipoValor.SelectedIndex = -1
            BtnNuevoValor.Text = "&Habilitar Alta"
            SubLimpiarTex()
        End Try
    End Sub

End Class
