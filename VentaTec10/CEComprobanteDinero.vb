Public Class CEComprobanteDinero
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
        Me.TblImputarCP.ListViewItemSorter = lvwColumnSorter

        ' Crear una instancia de una ordenación de columna ListView y asignarla 
        ' al control ListView. 
        lvwColumnSorter = New ListViewColumnSorter
        Me.TblValor.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents CmbClienteProveedorBanco As System.Windows.Forms.ComboBox
    Friend WithEvents EqtClienteProveedorBanco As System.Windows.Forms.Label
    Friend WithEvents CmbNumero As System.Windows.Forms.ComboBox
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents OrejaCD As System.Windows.Forms.TabControl
    Friend WithEvents OrejaCDDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCDValor As System.Windows.Forms.TabPage
    Friend WithEvents OrejaCDImputarCP As System.Windows.Forms.TabPage
    Friend WithEvents TexImputarCP As System.Windows.Forms.TextBox
    Friend WithEvents EqtImputarCP As System.Windows.Forms.Label
    Friend WithEvents TblImputarCP As System.Windows.Forms.ListView
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexLetra As System.Windows.Forms.TextBox
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents TexObservacionGral As System.Windows.Forms.TextBox
    Friend WithEvents TexTipoImpresora As System.Windows.Forms.TextBox
    Friend WithEvents EqtTipoImpresora As System.Windows.Forms.Label
    Friend WithEvents TexConfigImpresion As System.Windows.Forms.TextBox
    Friend WithEvents EqtConfigImpresion As System.Windows.Forms.Label
    Friend WithEvents TexPrevisualizar As System.Windows.Forms.TextBox
    Friend WithEvents EqtPrevisualizar As System.Windows.Forms.Label
    Friend WithEvents TexPromedio As System.Windows.Forms.TextBox
    Friend WithEvents EqtPromedio As System.Windows.Forms.Label
    Friend WithEvents TblValor As System.Windows.Forms.ListView
    Friend WithEvents TexValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtValor As System.Windows.Forms.Label
    Friend WithEvents TexCopia As System.Windows.Forms.TextBox
    Friend WithEvents EqtCopia As System.Windows.Forms.Label
    Friend WithEvents EqtImporte As System.Windows.Forms.Label
    Friend WithEvents TexMovimientoCartera As System.Windows.Forms.TextBox
    Friend WithEvents EqtMovimientoCartera As System.Windows.Forms.Label
    Friend WithEvents TexOperacionCartera As System.Windows.Forms.TextBox
    Friend WithEvents EqtOperacionCartera As System.Windows.Forms.Label
    Friend WithEvents TexImporte As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbClienteProveedorBanco = New System.Windows.Forms.ComboBox
        Me.EqtClienteProveedorBanco = New System.Windows.Forms.Label
        Me.CmbNumero = New System.Windows.Forms.ComboBox
        Me.EqtNumero = New System.Windows.Forms.Label
        Me.CmbComprobante = New System.Windows.Forms.ComboBox
        Me.EqtComprobante = New System.Windows.Forms.Label
        Me.OrejaCD = New System.Windows.Forms.TabControl
        Me.OrejaCDDato = New System.Windows.Forms.TabPage
        Me.TexOperacionCartera = New System.Windows.Forms.TextBox
        Me.EqtOperacionCartera = New System.Windows.Forms.Label
        Me.TexMovimientoCartera = New System.Windows.Forms.TextBox
        Me.EqtMovimientoCartera = New System.Windows.Forms.Label
        Me.TexImporte = New System.Windows.Forms.TextBox
        Me.EqtImporte = New System.Windows.Forms.Label
        Me.TexCopia = New System.Windows.Forms.TextBox
        Me.EqtCopia = New System.Windows.Forms.Label
        Me.TexPromedio = New System.Windows.Forms.TextBox
        Me.EqtPromedio = New System.Windows.Forms.Label
        Me.TexTipoImpresora = New System.Windows.Forms.TextBox
        Me.EqtTipoImpresora = New System.Windows.Forms.Label
        Me.TexConfigImpresion = New System.Windows.Forms.TextBox
        Me.EqtConfigImpresion = New System.Windows.Forms.Label
        Me.TexPrevisualizar = New System.Windows.Forms.TextBox
        Me.EqtPrevisualizar = New System.Windows.Forms.Label
        Me.EqtObervacion = New System.Windows.Forms.Label
        Me.TexObservacionGral = New System.Windows.Forms.TextBox
        Me.TexLetra = New System.Windows.Forms.TextBox
        Me.TexReferencia = New System.Windows.Forms.TextBox
        Me.EqtReferencia = New System.Windows.Forms.Label
        Me.EqtLetra = New System.Windows.Forms.Label
        Me.OrejaCDValor = New System.Windows.Forms.TabPage
        Me.TexValor = New System.Windows.Forms.TextBox
        Me.EqtValor = New System.Windows.Forms.Label
        Me.TblValor = New System.Windows.Forms.ListView
        Me.OrejaCDImputarCP = New System.Windows.Forms.TabPage
        Me.TexImputarCP = New System.Windows.Forms.TextBox
        Me.EqtImputarCP = New System.Windows.Forms.Label
        Me.TblImputarCP = New System.Windows.Forms.ListView
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.OrejaCD.SuspendLayout()
        Me.OrejaCDDato.SuspendLayout()
        Me.OrejaCDValor.SuspendLayout()
        Me.OrejaCDImputarCP.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmbClienteProveedorBanco
        '
        Me.CmbClienteProveedorBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbClienteProveedorBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbClienteProveedorBanco.Enabled = False
        Me.CmbClienteProveedorBanco.Location = New System.Drawing.Point(200, 48)
        Me.CmbClienteProveedorBanco.Name = "CmbClienteProveedorBanco"
        Me.CmbClienteProveedorBanco.Size = New System.Drawing.Size(312, 21)
        Me.CmbClienteProveedorBanco.Sorted = True
        Me.CmbClienteProveedorBanco.TabIndex = 142
        '
        'EqtClienteProveedorBanco
        '
        Me.EqtClienteProveedorBanco.AutoSize = True
        Me.EqtClienteProveedorBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtClienteProveedorBanco.Location = New System.Drawing.Point(16, 48)
        Me.EqtClienteProveedorBanco.Name = "EqtClienteProveedorBanco"
        Me.EqtClienteProveedorBanco.Size = New System.Drawing.Size(0, 16)
        Me.EqtClienteProveedorBanco.TabIndex = 147
        '
        'CmbNumero
        '
        Me.CmbNumero.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbNumero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbNumero.Enabled = False
        Me.CmbNumero.Location = New System.Drawing.Point(200, 80)
        Me.CmbNumero.Name = "CmbNumero"
        Me.CmbNumero.Size = New System.Drawing.Size(312, 21)
        Me.CmbNumero.TabIndex = 143
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtNumero.Location = New System.Drawing.Point(16, 80)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(177, 16)
        Me.EqtNumero.TabIndex = 146
        Me.EqtNumero.Text = "Fecha y número de comprobante :"
        '
        'CmbComprobante
        '
        Me.CmbComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobante.Location = New System.Drawing.Point(200, 16)
        Me.CmbComprobante.Name = "CmbComprobante"
        Me.CmbComprobante.Size = New System.Drawing.Size(312, 21)
        Me.CmbComprobante.Sorted = True
        Me.CmbComprobante.TabIndex = 141
        '
        'EqtComprobante
        '
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobante.Location = New System.Drawing.Point(16, 16)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(152, 16)
        Me.EqtComprobante.TabIndex = 145
        Me.EqtComprobante.Text = "Tipo comprobante de dinero :"
        '
        'OrejaCD
        '
        Me.OrejaCD.Controls.Add(Me.OrejaCDDato)
        Me.OrejaCD.Controls.Add(Me.OrejaCDValor)
        Me.OrejaCD.Controls.Add(Me.OrejaCDImputarCP)
        Me.OrejaCD.Location = New System.Drawing.Point(16, 120)
        Me.OrejaCD.Name = "OrejaCD"
        Me.OrejaCD.SelectedIndex = 0
        Me.OrejaCD.Size = New System.Drawing.Size(616, 320)
        Me.OrejaCD.TabIndex = 149
        '
        'OrejaCDDato
        '
        Me.OrejaCDDato.Controls.Add(Me.TexOperacionCartera)
        Me.OrejaCDDato.Controls.Add(Me.EqtOperacionCartera)
        Me.OrejaCDDato.Controls.Add(Me.TexMovimientoCartera)
        Me.OrejaCDDato.Controls.Add(Me.EqtMovimientoCartera)
        Me.OrejaCDDato.Controls.Add(Me.TexImporte)
        Me.OrejaCDDato.Controls.Add(Me.EqtImporte)
        Me.OrejaCDDato.Controls.Add(Me.TexCopia)
        Me.OrejaCDDato.Controls.Add(Me.EqtCopia)
        Me.OrejaCDDato.Controls.Add(Me.TexPromedio)
        Me.OrejaCDDato.Controls.Add(Me.EqtPromedio)
        Me.OrejaCDDato.Controls.Add(Me.TexTipoImpresora)
        Me.OrejaCDDato.Controls.Add(Me.EqtTipoImpresora)
        Me.OrejaCDDato.Controls.Add(Me.TexConfigImpresion)
        Me.OrejaCDDato.Controls.Add(Me.EqtConfigImpresion)
        Me.OrejaCDDato.Controls.Add(Me.TexPrevisualizar)
        Me.OrejaCDDato.Controls.Add(Me.EqtPrevisualizar)
        Me.OrejaCDDato.Controls.Add(Me.EqtObervacion)
        Me.OrejaCDDato.Controls.Add(Me.TexObservacionGral)
        Me.OrejaCDDato.Controls.Add(Me.TexLetra)
        Me.OrejaCDDato.Controls.Add(Me.TexReferencia)
        Me.OrejaCDDato.Controls.Add(Me.EqtReferencia)
        Me.OrejaCDDato.Controls.Add(Me.EqtLetra)
        Me.OrejaCDDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCDDato.Name = "OrejaCDDato"
        Me.OrejaCDDato.Size = New System.Drawing.Size(608, 294)
        Me.OrejaCDDato.TabIndex = 0
        Me.OrejaCDDato.Text = "Datos generales"
        '
        'TexOperacionCartera
        '
        Me.TexOperacionCartera.Location = New System.Drawing.Point(16, 32)
        Me.TexOperacionCartera.Name = "TexOperacionCartera"
        Me.TexOperacionCartera.ReadOnly = True
        Me.TexOperacionCartera.Size = New System.Drawing.Size(240, 20)
        Me.TexOperacionCartera.TabIndex = 322
        Me.TexOperacionCartera.Text = ""
        '
        'EqtOperacionCartera
        '
        Me.EqtOperacionCartera.AutoSize = True
        Me.EqtOperacionCartera.Location = New System.Drawing.Point(24, 16)
        Me.EqtOperacionCartera.Name = "EqtOperacionCartera"
        Me.EqtOperacionCartera.Size = New System.Drawing.Size(117, 16)
        Me.EqtOperacionCartera.TabIndex = 321
        Me.EqtOperacionCartera.Text = "Operación en cartera :"
        '
        'TexMovimientoCartera
        '
        Me.TexMovimientoCartera.Location = New System.Drawing.Point(16, 80)
        Me.TexMovimientoCartera.Name = "TexMovimientoCartera"
        Me.TexMovimientoCartera.ReadOnly = True
        Me.TexMovimientoCartera.Size = New System.Drawing.Size(240, 20)
        Me.TexMovimientoCartera.TabIndex = 320
        Me.TexMovimientoCartera.Text = ""
        '
        'EqtMovimientoCartera
        '
        Me.EqtMovimientoCartera.AutoSize = True
        Me.EqtMovimientoCartera.Location = New System.Drawing.Point(24, 64)
        Me.EqtMovimientoCartera.Name = "EqtMovimientoCartera"
        Me.EqtMovimientoCartera.Size = New System.Drawing.Size(128, 16)
        Me.EqtMovimientoCartera.TabIndex = 319
        Me.EqtMovimientoCartera.Text = "Movimiento con cartera :"
        '
        'TexImporte
        '
        Me.TexImporte.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImporte.Location = New System.Drawing.Point(496, 232)
        Me.TexImporte.MaxLength = 20
        Me.TexImporte.Name = "TexImporte"
        Me.TexImporte.ReadOnly = True
        Me.TexImporte.Size = New System.Drawing.Size(96, 20)
        Me.TexImporte.TabIndex = 318
        Me.TexImporte.Text = ""
        '
        'EqtImporte
        '
        Me.EqtImporte.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImporte.AutoSize = True
        Me.EqtImporte.Location = New System.Drawing.Point(400, 232)
        Me.EqtImporte.Name = "EqtImporte"
        Me.EqtImporte.Size = New System.Drawing.Size(83, 16)
        Me.EqtImporte.TabIndex = 317
        Me.EqtImporte.Text = "Importe total $ :"
        '
        'TexCopia
        '
        Me.TexCopia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCopia.Location = New System.Drawing.Point(352, 32)
        Me.TexCopia.MaxLength = 3
        Me.TexCopia.Name = "TexCopia"
        Me.TexCopia.ReadOnly = True
        Me.TexCopia.Size = New System.Drawing.Size(48, 20)
        Me.TexCopia.TabIndex = 316
        Me.TexCopia.Text = ""
        '
        'EqtCopia
        '
        Me.EqtCopia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCopia.AutoSize = True
        Me.EqtCopia.Location = New System.Drawing.Point(304, 32)
        Me.EqtCopia.Name = "EqtCopia"
        Me.EqtCopia.Size = New System.Drawing.Size(46, 16)
        Me.EqtCopia.TabIndex = 315
        Me.EqtCopia.Text = "Copias :"
        '
        'TexPromedio
        '
        Me.TexPromedio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPromedio.Location = New System.Drawing.Point(352, 160)
        Me.TexPromedio.MaxLength = 3
        Me.TexPromedio.Name = "TexPromedio"
        Me.TexPromedio.ReadOnly = True
        Me.TexPromedio.Size = New System.Drawing.Size(48, 20)
        Me.TexPromedio.TabIndex = 313
        Me.TexPromedio.Text = ""
        '
        'EqtPromedio
        '
        Me.EqtPromedio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtPromedio.AutoSize = True
        Me.EqtPromedio.Location = New System.Drawing.Point(280, 160)
        Me.EqtPromedio.Name = "EqtPromedio"
        Me.EqtPromedio.Size = New System.Drawing.Size(67, 16)
        Me.EqtPromedio.TabIndex = 314
        Me.EqtPromedio.Text = "¿C. Prom.? :"
        '
        'TexTipoImpresora
        '
        Me.TexTipoImpresora.Location = New System.Drawing.Point(16, 176)
        Me.TexTipoImpresora.Name = "TexTipoImpresora"
        Me.TexTipoImpresora.ReadOnly = True
        Me.TexTipoImpresora.Size = New System.Drawing.Size(240, 20)
        Me.TexTipoImpresora.TabIndex = 312
        Me.TexTipoImpresora.Text = ""
        '
        'EqtTipoImpresora
        '
        Me.EqtTipoImpresora.AutoSize = True
        Me.EqtTipoImpresora.Location = New System.Drawing.Point(24, 160)
        Me.EqtTipoImpresora.Name = "EqtTipoImpresora"
        Me.EqtTipoImpresora.Size = New System.Drawing.Size(86, 16)
        Me.EqtTipoImpresora.TabIndex = 311
        Me.EqtTipoImpresora.Text = "Tipo impresora :"
        '
        'TexConfigImpresion
        '
        Me.TexConfigImpresion.Location = New System.Drawing.Point(16, 128)
        Me.TexConfigImpresion.Name = "TexConfigImpresion"
        Me.TexConfigImpresion.ReadOnly = True
        Me.TexConfigImpresion.Size = New System.Drawing.Size(240, 20)
        Me.TexConfigImpresion.TabIndex = 310
        Me.TexConfigImpresion.Text = ""
        '
        'EqtConfigImpresion
        '
        Me.EqtConfigImpresion.AutoSize = True
        Me.EqtConfigImpresion.Location = New System.Drawing.Point(24, 112)
        Me.EqtConfigImpresion.Name = "EqtConfigImpresion"
        Me.EqtConfigImpresion.Size = New System.Drawing.Size(133, 16)
        Me.EqtConfigImpresion.TabIndex = 309
        Me.EqtConfigImpresion.Text = "Configuración impresión :"
        '
        'TexPrevisualizar
        '
        Me.TexPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrevisualizar.Location = New System.Drawing.Point(352, 128)
        Me.TexPrevisualizar.MaxLength = 5
        Me.TexPrevisualizar.Name = "TexPrevisualizar"
        Me.TexPrevisualizar.ReadOnly = True
        Me.TexPrevisualizar.Size = New System.Drawing.Size(48, 20)
        Me.TexPrevisualizar.TabIndex = 308
        Me.TexPrevisualizar.Text = ""
        '
        'EqtPrevisualizar
        '
        Me.EqtPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtPrevisualizar.AutoSize = True
        Me.EqtPrevisualizar.Location = New System.Drawing.Point(280, 128)
        Me.EqtPrevisualizar.Name = "EqtPrevisualizar"
        Me.EqtPrevisualizar.Size = New System.Drawing.Size(64, 16)
        Me.EqtPrevisualizar.TabIndex = 307
        Me.EqtPrevisualizar.Text = "¿Previsu.? :"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 216)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(173, 16)
        Me.EqtObervacion.TabIndex = 284
        Me.EqtObervacion.Text = "Observaciones del comprobante :"
        '
        'TexObservacionGral
        '
        Me.TexObservacionGral.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacionGral.Location = New System.Drawing.Point(16, 232)
        Me.TexObservacionGral.MaxLength = 255
        Me.TexObservacionGral.Multiline = True
        Me.TexObservacionGral.Name = "TexObservacionGral"
        Me.TexObservacionGral.ReadOnly = True
        Me.TexObservacionGral.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TexObservacionGral.Size = New System.Drawing.Size(352, 40)
        Me.TexObservacionGral.TabIndex = 283
        Me.TexObservacionGral.Text = ""
        '
        'TexLetra
        '
        Me.TexLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexLetra.Location = New System.Drawing.Point(352, 64)
        Me.TexLetra.MaxLength = 3
        Me.TexLetra.Name = "TexLetra"
        Me.TexLetra.ReadOnly = True
        Me.TexLetra.Size = New System.Drawing.Size(48, 20)
        Me.TexLetra.TabIndex = 282
        Me.TexLetra.Text = ""
        '
        'TexReferencia
        '
        Me.TexReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexReferencia.Location = New System.Drawing.Point(352, 96)
        Me.TexReferencia.MaxLength = 3
        Me.TexReferencia.Name = "TexReferencia"
        Me.TexReferencia.ReadOnly = True
        Me.TexReferencia.Size = New System.Drawing.Size(48, 20)
        Me.TexReferencia.TabIndex = 280
        Me.TexReferencia.Text = ""
        '
        'EqtReferencia
        '
        Me.EqtReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtReferencia.AutoSize = True
        Me.EqtReferencia.Location = New System.Drawing.Point(280, 96)
        Me.EqtReferencia.Name = "EqtReferencia"
        Me.EqtReferencia.Size = New System.Drawing.Size(65, 16)
        Me.EqtReferencia.TabIndex = 281
        Me.EqtReferencia.Text = "Referencia :"
        '
        'EqtLetra
        '
        Me.EqtLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtLetra.AutoSize = True
        Me.EqtLetra.Location = New System.Drawing.Point(312, 64)
        Me.EqtLetra.Name = "EqtLetra"
        Me.EqtLetra.Size = New System.Drawing.Size(36, 16)
        Me.EqtLetra.TabIndex = 279
        Me.EqtLetra.Text = "Letra :"
        '
        'OrejaCDValor
        '
        Me.OrejaCDValor.Controls.Add(Me.TexValor)
        Me.OrejaCDValor.Controls.Add(Me.EqtValor)
        Me.OrejaCDValor.Controls.Add(Me.TblValor)
        Me.OrejaCDValor.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCDValor.Name = "OrejaCDValor"
        Me.OrejaCDValor.Size = New System.Drawing.Size(608, 294)
        Me.OrejaCDValor.TabIndex = 1
        Me.OrejaCDValor.Text = "Valores económicos"
        '
        'TexValor
        '
        Me.TexValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValor.Location = New System.Drawing.Point(264, 32)
        Me.TexValor.MaxLength = 5
        Me.TexValor.Name = "TexValor"
        Me.TexValor.ReadOnly = True
        Me.TexValor.Size = New System.Drawing.Size(48, 20)
        Me.TexValor.TabIndex = 301
        Me.TexValor.Text = ""
        '
        'EqtValor
        '
        Me.EqtValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtValor.AutoSize = True
        Me.EqtValor.Location = New System.Drawing.Point(104, 32)
        Me.EqtValor.Name = "EqtValor"
        Me.EqtValor.Size = New System.Drawing.Size(151, 16)
        Me.EqtValor.TabIndex = 300
        Me.EqtValor.Text = "¿Con recepción de valores? :"
        '
        'TblValor
        '
        Me.TblValor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblValor.Location = New System.Drawing.Point(84, 64)
        Me.TblValor.Name = "TblValor"
        Me.TblValor.Size = New System.Drawing.Size(440, 176)
        Me.TblValor.TabIndex = 298
        Me.TblValor.View = System.Windows.Forms.View.Details
        '
        'OrejaCDImputarCP
        '
        Me.OrejaCDImputarCP.Controls.Add(Me.TexImputarCP)
        Me.OrejaCDImputarCP.Controls.Add(Me.EqtImputarCP)
        Me.OrejaCDImputarCP.Controls.Add(Me.TblImputarCP)
        Me.OrejaCDImputarCP.Location = New System.Drawing.Point(4, 22)
        Me.OrejaCDImputarCP.Name = "OrejaCDImputarCP"
        Me.OrejaCDImputarCP.Size = New System.Drawing.Size(608, 294)
        Me.OrejaCDImputarCP.TabIndex = 2
        Me.OrejaCDImputarCP.Text = "Imputaciones Comp. productos"
        '
        'TexImputarCP
        '
        Me.TexImputarCP.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImputarCP.Location = New System.Drawing.Point(192, 40)
        Me.TexImputarCP.MaxLength = 5
        Me.TexImputarCP.Name = "TexImputarCP"
        Me.TexImputarCP.ReadOnly = True
        Me.TexImputarCP.Size = New System.Drawing.Size(48, 20)
        Me.TexImputarCP.TabIndex = 299
        Me.TexImputarCP.Text = ""
        '
        'EqtImputarCP
        '
        Me.EqtImputarCP.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImputarCP.AutoSize = True
        Me.EqtImputarCP.Location = New System.Drawing.Point(80, 40)
        Me.EqtImputarCP.Name = "EqtImputarCP"
        Me.EqtImputarCP.Size = New System.Drawing.Size(103, 16)
        Me.EqtImputarCP.TabIndex = 298
        Me.EqtImputarCP.Text = "¿Con imputar CP? :"
        '
        'TblImputarCP
        '
        Me.TblImputarCP.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblImputarCP.Location = New System.Drawing.Point(80, 72)
        Me.TblImputarCP.Name = "TblImputarCP"
        Me.TblImputarCP.Size = New System.Drawing.Size(440, 176)
        Me.TblImputarCP.TabIndex = 297
        Me.TblImputarCP.View = System.Windows.Forms.View.Details
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 448)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 200
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(200, 448)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(288, 20)
        Me.TexUsuario.TabIndex = 199
        Me.TexUsuario.Text = ""
        '
        'CEComprobanteDinero
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(648, 478)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtNumero)
        Me.Controls.Add(Me.EqtComprobante)
        Me.Controls.Add(Me.OrejaCD)
        Me.Controls.Add(Me.CmbClienteProveedorBanco)
        Me.Controls.Add(Me.EqtClienteProveedorBanco)
        Me.Controls.Add(Me.CmbNumero)
        Me.Controls.Add(Me.CmbComprobante)
        Me.Name = "CEComprobanteDinero"
        Me.Text = "Consultar comprobante de dinero emitidos"
        Me.OrejaCD.ResumeLayout(False)
        Me.OrejaCDDato.ResumeLayout(False)
        Me.OrejaCDValor.ResumeLayout(False)
        Me.OrejaCDImputarCP.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim SeleccionComprobanteDinero As String
    Dim CambioInterno As Boolean
    Dim InformacionImpresion As String

    Private Sub CEComprobanteDinero_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(7).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CEComprobanteDinero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Icons
        SubIconVentana(Me, "money")
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionComprobanteDinero = ""
        ' Inicializar tabla
        With TblImputarCP
            .FullRowSelect = True
            With .Columns
                .Add("Tipo comprobante", 160, HorizontalAlignment.Left)
                .Add("Fecha y número", 95, HorizontalAlignment.Left)
                .Add("Importe", 100, HorizontalAlignment.Right)
            End With
        End With
        ' Inicializar lista
        With TblValor
            .FullRowSelect = True
            With .Columns
                .Add("Número", 95, HorizontalAlignment.Left)
                .Add("Tipo valor", 160, HorizontalAlignment.Left)
                .Add("Importe", 100, HorizontalAlignment.Right)
            End With
        End With
    End Sub

    Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
        Dim Ciclo As Int32
        Try
            Cursor = Cursors.WaitCursor
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
            Dim FTbl As DataRow = TTbl.Rows(0)
            ' Manejar controles
            CmbNumero.Items.Clear()
            CmbNumero.Enabled = False
            CmbClienteProveedorBanco.Enabled = True
            ' De acuerdo al movimiento en cartera llenar combinada
            If FTbl("MovimientoConCartera").ToString = "Cliente" Then
                EqtClienteProveedorBanco.Text = "Cliente :"
                ' clientes
                SubAbrirTblBD2("SELECT * FROM VCliente ORDER BY NombreCliente")
                ' combinada
                CmbClienteProveedorBanco.Enabled = True
                CmbClienteProveedorBanco.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    CmbClienteProveedorBanco.Items.Add(FTbl2("NombreCliente").ToString)
                Next
            ElseIf FTbl("MovimientoConCartera").ToString = "Proveedor" Then
                EqtClienteProveedorBanco.Text = "Proveedor :"
                ' proveedores
                SubAbrirTblBD2("SELECT * FROM VProveedor ORDER BY NombreProveedor")
                ' combinada
                CmbClienteProveedorBanco.Enabled = True
                CmbClienteProveedorBanco.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbClienteProveedorBanco.Items.Add(FTbl2("NombreProveedor").ToString)
                Next
            ElseIf FTbl("MovimientoConCartera").ToString = "Banco" Then
                EqtClienteProveedorBanco.Text = "Banco :"
                ' banco
                SubAbrirTblBD2("SELECT * FROM VBanco ORDER BY NombreBanco")
                ' combinada
                CmbClienteProveedorBanco.Enabled = True
                CmbClienteProveedorBanco.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    CmbClienteProveedorBanco.Items.Add(FTbl2("NombreBanco").ToString)
                Next
            Else
                ' Es Entrada/Salida
                ' Desactivar combinada e indicar situación
                EqtClienteProveedorBanco.Text = "Entrada/Salida"
                CmbClienteProveedorBanco.Enabled = False
                ' numeración
                SubCmbNumero()
            End If
            ' Indicar selección
            SeleccionComprobanteDinero = CmbComprobante.Text
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub CmbClienteProveedorBanco_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbClienteProveedorBanco.SelectedIndexChanged
        ' Ingresar la numeración en caso de haber seleccionado cliente/proveedor/banco
        If CmbClienteProveedorBanco.Text <> "" Then SubCmbNumero()
    End Sub

    Private Sub SubCmbNumero()
        Dim Ciclo As Int32
        Try
            ' combinada de clientes o proveedores
            Cursor = Cursors.WaitCursor
            If CmbClienteProveedorBanco.Enabled Then
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "' ORDER BY Fecha DESC, PtoVtaComprobante DESC, NumeroComprobante DESC")
            Else
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND ClienteProveedorBancoES = 'Entrada/Salida' ORDER BY Fecha DESC, PtoVtaComprobante DESC, NumeroComprobante DESC")
            End If
            ' Activar combinada
            CmbNumero.Enabled = True
            ' combinada
            CmbNumero.Items.Clear()
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
                Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
                CmbNumero.Items.Add(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
            Next
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub CmbNumero_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbNumero.SelectedIndexChanged
        Dim Ciclo As Int32
        Dim Fila As Int32
        Try
            ' valores a pantalla
            If CmbComprobante.Text <> "" And CmbClienteProveedorBanco.Text <> "" And CmbNumero.Text <> "" Then
                Cursor = Cursors.WaitCursor
                If CmbClienteProveedorBanco.Enabled Then
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "' AND PtoVtaComprobante = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobante = " & CmbNumero.Text.Substring(18, 8))
                Else
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND ClienteProveedorBancoES = 'Entrada/Salida' AND PtoVtaComprobante = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobante = " & CmbNumero.Text.Substring(18, 8))
                End If
                SubAbrirTblBDRgt2("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobante = " & CmbNumero.Text.Substring(18, 8) & " AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                TexImporte.Text = FormatNumber(FTblRgt("ImporteTotal").ToString, 2)
                TexTipoImpresora.Text = FTblRgt("TipoImpresora").ToString
                TexConfigImpresion.Text = FTblRgt("ConfiguracionImpresion").ToString
                TexOperacionCartera.Text = FTblRgt("OperacionEnCartera").ToString
                TexMovimientoCartera.Text = FTblRgt("MovimientoConCartera").ToString
                TexLetra.Text = FTblRgt("Letra").ToString
                TexReferencia.Text = FTblRgt("Referencia").ToString
                TexCopia.Text = FTblRgt("Copias").ToString
                TexObservacionGral.Text = FTblRgt("ObservacionGral").ToString
                TexUsuario.Text = FTblRgt("Usuario").ToString
                If CBool(FTblRgt("ConPrevisualizar").ToString) Then
                    TexPrevisualizar.Text = "Sí"
                Else
                    TexPrevisualizar.Text = "No"
                End If
                If CBool(FTblRgt("ConImputarProducto").ToString) Then
                    TexImputarCP.Text = "Sí"
                    ' Ingresar comprobantes imputados
                    ' cta cte segun cliente o proveedor
                    If FTblRgt("ConfiguracionDeduccion").ToString = "Cliente" Then
                        ' Con clientes
                        ' base registro para cuenta corriente
                        SubAbrirTblBDRgt4("SELECT * FROM VCtaCteCliente WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobanteDineroProducto = " & CmbNumero.Text.Substring(18, 8) & " AND NombreClienteDineroProducto = '" & CmbClienteProveedorBanco.Text & "' AND ReferenciaImputar <> 'SIM'")
                    ElseIf FTblRgt("ConfiguracionDeduccion").ToString = "Proveedor" Then
                        ' Con proveedores
                        ' base registro para cuenta corriente
                        SubAbrirTblBDRgt4("SELECT * FROM VCtaCteProveedor WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & CmbNumero.Text.Substring(13, 4) & " AND NumeroComprobanteDineroProducto = " & CmbNumero.Text.Substring(18, 8) & " AND NombreProveedorDineroProducto = '" & CmbClienteProveedorBanco.Text & "' AND ReferenciaImputar <> 'SIM'")
                    End If
                    With TblImputarCP
                        .Enabled = True
                        .Items.Clear()
                        For Ciclo = 0 To TTblRgt4.Rows.Count - 1
                            Dim FTblRgt4 As DataRow = TTblRgt4.Rows(Ciclo)
                            With .Items
                                Fila = .Count - 1
                                .Add(FTblRgt4("NombreComprobanteProductoImputar").ToString, Fila)
                            End With
                            Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt4("PtoVtaComprobanteImputar").ToString.Length)
                            Dim CeroNumero As New String(Chr(48), 8 - FTblRgt4("NumeroComprobanteImputar").ToString.Length)
                            .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & Separador & CeroPtoVta & FTblRgt4("PtoVtaComprobanteImputar").ToString & CeroNumero & FTblRgt4("NumeroComprobanteImputar").ToString)
                            If Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Credito").ToString)) <> 0 Then
                                .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt4("Credito").ToString, 2))
                            Else
                                .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt4("Debito").ToString, 2))
                            End If
                        Next
                    End With
                Else
                    TexImputarCP.Text = "No"
                    TblImputarCP.Enabled = False
                End If
                If CBool(FTblRgt("ConCalculoPromedio").ToString) Then
                    TexPromedio.Text = "Venta"
                Else
                    TexPromedio.Text = "Compra"
                End If
                If CBool(FTblRgt("ConRecepciónValores").ToString) Then
                    TexValor.Text = "Sí"
                    With TblValor
                        .Enabled = True
                        .Items.Clear()
                        For Ciclo = 0 To TTblRgt2.Rows.Count - 1
                            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(Ciclo)
                            With .Items
                                Fila = .Count - 1
                                .Add(FTblRgt2("Numero").ToString, Fila)
                            End With
                            .Items(Fila + 1).SubItems.Add(FTblRgt2("NombreTipoValor").ToString)
                            .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt2("Importe").ToString, 2))
                        Next
                    End With
                Else
                    TexValor.Text = "No"
                    TblValor.Enabled = False
                End If
                Cursor = Cursors.Default
            Else
                ' Hubo error, no se pueden mostrar los datos
                ' Borrar lo que hay en pantalla
                SubLimpiarTex()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.OrejaCD.TabPages.Item(0).Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TblImputarCP.Items.Clear()
        TexImputarCP.Text = ""
        TblValor.Items.Clear()
        TexValor.Text = ""
        TexUsuario.Text = ""
    End Sub

    Private Sub CEComprobanteDinero_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero")
            ' combinada comprobante de dinero
            CmbComprobante.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbComprobante.Items.Add(FTbl("NombreComprobanteDinero").ToString)
            Next
            If SeleccionComprobanteDinero <> "" Then
                CambioInterno = True
                CmbComprobante.Text = SeleccionComprobanteDinero
                CambioInterno = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblImputarCP_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblImputarCP.ColumnClick
        Dim TipoVariable As String
        If e.Column = 2 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblImputarCP, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub TblValor_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblValor.ColumnClick
        Dim TipoVariable As String
        If e.Column = 2 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblValor, e, TipoVariable, lvwColumnSorter)
    End Sub

End Class
