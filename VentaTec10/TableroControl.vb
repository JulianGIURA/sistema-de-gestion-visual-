Public Class TableroControl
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
    Friend WithEvents OrejaTablero As System.Windows.Forms.TabControl
    Friend WithEvents OrejaTableroDato As System.Windows.Forms.TabPage
    Friend WithEvents OrejaTableroResultado As System.Windows.Forms.TabPage
    Friend WithEvents ListaComprobanteProductoCompra As System.Windows.Forms.ListBox
    Friend WithEvents EqtComprobanteProductoCompra As System.Windows.Forms.Label
    Friend WithEvents ListaComprobanteProductoVenta As System.Windows.Forms.ListBox
    Friend WithEvents EqtComprobanteProductoVenta As System.Windows.Forms.Label
    Friend WithEvents TexIVAVenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtIVAVenta As System.Windows.Forms.Label
    Friend WithEvents EqtIVACompra As System.Windows.Forms.Label
    Friend WithEvents TexIVACompra As System.Windows.Forms.TextBox
    Friend WithEvents EqtCompra As System.Windows.Forms.Label
    Friend WithEvents TexCompra As System.Windows.Forms.TextBox
    Friend WithEvents EqtVenta As System.Windows.Forms.Label
    Friend WithEvents TexVenta As System.Windows.Forms.TextBox
    Friend WithEvents ListaComprobanteDineroPago As System.Windows.Forms.ListBox
    Friend WithEvents EqtComprobanteDineroPago As System.Windows.Forms.Label
    Friend WithEvents ListaComprobanteDineroCobro As System.Windows.Forms.ListBox
    Friend WithEvents EqtComprobanteDineroCobro As System.Windows.Forms.Label
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtPago As System.Windows.Forms.Label
    Friend WithEvents TexPago As System.Windows.Forms.TextBox
    Friend WithEvents EqtCobro As System.Windows.Forms.Label
    Friend WithEvents TexCobro As System.Windows.Forms.TextBox
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents Grafico As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series5 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Series6 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Series7 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim Series8 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.OrejaTablero = New System.Windows.Forms.TabControl()
        Me.OrejaTableroDato = New System.Windows.Forms.TabPage()
        Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
        Me.EqtDesdeFecha = New System.Windows.Forms.Label()
        Me.EqtHastaFecha = New System.Windows.Forms.Label()
        Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
        Me.ListaComprobanteDineroPago = New System.Windows.Forms.ListBox()
        Me.EqtComprobanteDineroPago = New System.Windows.Forms.Label()
        Me.ListaComprobanteDineroCobro = New System.Windows.Forms.ListBox()
        Me.EqtComprobanteDineroCobro = New System.Windows.Forms.Label()
        Me.ListaComprobanteProductoCompra = New System.Windows.Forms.ListBox()
        Me.EqtComprobanteProductoCompra = New System.Windows.Forms.Label()
        Me.ListaComprobanteProductoVenta = New System.Windows.Forms.ListBox()
        Me.EqtComprobanteProductoVenta = New System.Windows.Forms.Label()
        Me.OrejaTableroResultado = New System.Windows.Forms.TabPage()
        Me.Grafico = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.EqtCobro = New System.Windows.Forms.Label()
        Me.TexCobro = New System.Windows.Forms.TextBox()
        Me.EqtPago = New System.Windows.Forms.Label()
        Me.TexPago = New System.Windows.Forms.TextBox()
        Me.EqtCompra = New System.Windows.Forms.Label()
        Me.TexCompra = New System.Windows.Forms.TextBox()
        Me.EqtVenta = New System.Windows.Forms.Label()
        Me.TexVenta = New System.Windows.Forms.TextBox()
        Me.EqtIVACompra = New System.Windows.Forms.Label()
        Me.TexIVACompra = New System.Windows.Forms.TextBox()
        Me.EqtIVAVenta = New System.Windows.Forms.Label()
        Me.TexIVAVenta = New System.Windows.Forms.TextBox()
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.OrejaTablero.SuspendLayout()
        Me.OrejaTableroDato.SuspendLayout()
        Me.OrejaTableroResultado.SuspendLayout()
        CType(Me.Grafico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'OrejaTablero
        '
        Me.OrejaTablero.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OrejaTablero.Controls.Add(Me.OrejaTableroDato)
        Me.OrejaTablero.Controls.Add(Me.OrejaTableroResultado)
        Me.OrejaTablero.Location = New System.Drawing.Point(16, 16)
        Me.OrejaTablero.Name = "OrejaTablero"
        Me.OrejaTablero.SelectedIndex = 0
        Me.OrejaTablero.Size = New System.Drawing.Size(616, 408)
        Me.OrejaTablero.TabIndex = 185
        '
        'OrejaTableroDato
        '
        Me.OrejaTableroDato.Controls.Add(Me.DiaHastaFecha)
        Me.OrejaTableroDato.Controls.Add(Me.EqtDesdeFecha)
        Me.OrejaTableroDato.Controls.Add(Me.EqtHastaFecha)
        Me.OrejaTableroDato.Controls.Add(Me.DiaDesdeFecha)
        Me.OrejaTableroDato.Controls.Add(Me.ListaComprobanteDineroPago)
        Me.OrejaTableroDato.Controls.Add(Me.EqtComprobanteDineroPago)
        Me.OrejaTableroDato.Controls.Add(Me.ListaComprobanteDineroCobro)
        Me.OrejaTableroDato.Controls.Add(Me.EqtComprobanteDineroCobro)
        Me.OrejaTableroDato.Controls.Add(Me.ListaComprobanteProductoCompra)
        Me.OrejaTableroDato.Controls.Add(Me.EqtComprobanteProductoCompra)
        Me.OrejaTableroDato.Controls.Add(Me.ListaComprobanteProductoVenta)
        Me.OrejaTableroDato.Controls.Add(Me.EqtComprobanteProductoVenta)
        Me.OrejaTableroDato.Location = New System.Drawing.Point(4, 22)
        Me.OrejaTableroDato.Name = "OrejaTableroDato"
        Me.OrejaTableroDato.Size = New System.Drawing.Size(608, 382)
        Me.OrejaTableroDato.TabIndex = 0
        Me.OrejaTableroDato.Text = "Datos"
        '
        'DiaHastaFecha
        '
        Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DiaHastaFecha.Location = New System.Drawing.Point(336, 16)
        Me.DiaHastaFecha.Name = "DiaHastaFecha"
        Me.DiaHastaFecha.Size = New System.Drawing.Size(248, 20)
        Me.DiaHastaFecha.TabIndex = 199
        '
        'EqtDesdeFecha
        '
        Me.EqtDesdeFecha.AutoSize = True
        Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtDesdeFecha.Location = New System.Drawing.Point(8, 16)
        Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
        Me.EqtDesdeFecha.Size = New System.Drawing.Size(55, 13)
        Me.EqtDesdeFecha.TabIndex = 201
        Me.EqtDesdeFecha.Text = "Desde el :"
        '
        'EqtHastaFecha
        '
        Me.EqtHastaFecha.AutoSize = True
        Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtHastaFecha.Location = New System.Drawing.Point(280, 16)
        Me.EqtHastaFecha.Name = "EqtHastaFecha"
        Me.EqtHastaFecha.Size = New System.Drawing.Size(52, 13)
        Me.EqtHastaFecha.TabIndex = 200
        Me.EqtHastaFecha.Text = "Hasta el :"
        '
        'DiaDesdeFecha
        '
        Me.DiaDesdeFecha.Location = New System.Drawing.Point(64, 16)
        Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
        Me.DiaDesdeFecha.Size = New System.Drawing.Size(208, 20)
        Me.DiaDesdeFecha.TabIndex = 198
        '
        'ListaComprobanteDineroPago
        '
        Me.ListaComprobanteDineroPago.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaComprobanteDineroPago.HorizontalScrollbar = True
        Me.ListaComprobanteDineroPago.Location = New System.Drawing.Point(312, 240)
        Me.ListaComprobanteDineroPago.Name = "ListaComprobanteDineroPago"
        Me.ListaComprobanteDineroPago.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaComprobanteDineroPago.Size = New System.Drawing.Size(280, 121)
        Me.ListaComprobanteDineroPago.Sorted = True
        Me.ListaComprobanteDineroPago.TabIndex = 191
        '
        'EqtComprobanteDineroPago
        '
        Me.EqtComprobanteDineroPago.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtComprobanteDineroPago.AutoSize = True
        Me.EqtComprobanteDineroPago.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobanteDineroPago.Location = New System.Drawing.Point(320, 224)
        Me.EqtComprobanteDineroPago.Name = "EqtComprobanteDineroPago"
        Me.EqtComprobanteDineroPago.Size = New System.Drawing.Size(224, 13)
        Me.EqtComprobanteDineroPago.TabIndex = 190
        Me.EqtComprobanteDineroPago.Text = "Selección comprobantes de dinero de pagos :"
        '
        'ListaComprobanteDineroCobro
        '
        Me.ListaComprobanteDineroCobro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ListaComprobanteDineroCobro.HorizontalScrollbar = True
        Me.ListaComprobanteDineroCobro.Location = New System.Drawing.Point(8, 240)
        Me.ListaComprobanteDineroCobro.Name = "ListaComprobanteDineroCobro"
        Me.ListaComprobanteDineroCobro.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaComprobanteDineroCobro.Size = New System.Drawing.Size(280, 121)
        Me.ListaComprobanteDineroCobro.Sorted = True
        Me.ListaComprobanteDineroCobro.TabIndex = 189
        '
        'EqtComprobanteDineroCobro
        '
        Me.EqtComprobanteDineroCobro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtComprobanteDineroCobro.AutoSize = True
        Me.EqtComprobanteDineroCobro.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobanteDineroCobro.Location = New System.Drawing.Point(16, 224)
        Me.EqtComprobanteDineroCobro.Name = "EqtComprobanteDineroCobro"
        Me.EqtComprobanteDineroCobro.Size = New System.Drawing.Size(227, 13)
        Me.EqtComprobanteDineroCobro.TabIndex = 188
        Me.EqtComprobanteDineroCobro.Text = "Selección comprobantes de dinero de cobros :"
        '
        'ListaComprobanteProductoCompra
        '
        Me.ListaComprobanteProductoCompra.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaComprobanteProductoCompra.HorizontalScrollbar = True
        Me.ListaComprobanteProductoCompra.Location = New System.Drawing.Point(312, 64)
        Me.ListaComprobanteProductoCompra.Name = "ListaComprobanteProductoCompra"
        Me.ListaComprobanteProductoCompra.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaComprobanteProductoCompra.Size = New System.Drawing.Size(280, 147)
        Me.ListaComprobanteProductoCompra.Sorted = True
        Me.ListaComprobanteProductoCompra.TabIndex = 187
        '
        'EqtComprobanteProductoCompra
        '
        Me.EqtComprobanteProductoCompra.AutoSize = True
        Me.EqtComprobanteProductoCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobanteProductoCompra.Location = New System.Drawing.Point(320, 48)
        Me.EqtComprobanteProductoCompra.Name = "EqtComprobanteProductoCompra"
        Me.EqtComprobanteProductoCompra.Size = New System.Drawing.Size(248, 13)
        Me.EqtComprobanteProductoCompra.TabIndex = 186
        Me.EqtComprobanteProductoCompra.Text = "Selección comprobantes de producto de compras :"
        '
        'ListaComprobanteProductoVenta
        '
        Me.ListaComprobanteProductoVenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ListaComprobanteProductoVenta.HorizontalScrollbar = True
        Me.ListaComprobanteProductoVenta.Location = New System.Drawing.Point(8, 64)
        Me.ListaComprobanteProductoVenta.Name = "ListaComprobanteProductoVenta"
        Me.ListaComprobanteProductoVenta.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaComprobanteProductoVenta.Size = New System.Drawing.Size(280, 147)
        Me.ListaComprobanteProductoVenta.Sorted = True
        Me.ListaComprobanteProductoVenta.TabIndex = 185
        '
        'EqtComprobanteProductoVenta
        '
        Me.EqtComprobanteProductoVenta.AutoSize = True
        Me.EqtComprobanteProductoVenta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobanteProductoVenta.Location = New System.Drawing.Point(16, 48)
        Me.EqtComprobanteProductoVenta.Name = "EqtComprobanteProductoVenta"
        Me.EqtComprobanteProductoVenta.Size = New System.Drawing.Size(240, 13)
        Me.EqtComprobanteProductoVenta.TabIndex = 184
        Me.EqtComprobanteProductoVenta.Text = "Selección comprobantes de producto de ventas :"
        '
        'OrejaTableroResultado
        '
        Me.OrejaTableroResultado.Controls.Add(Me.Grafico)
        Me.OrejaTableroResultado.Controls.Add(Me.EqtCobro)
        Me.OrejaTableroResultado.Controls.Add(Me.TexCobro)
        Me.OrejaTableroResultado.Controls.Add(Me.EqtPago)
        Me.OrejaTableroResultado.Controls.Add(Me.TexPago)
        Me.OrejaTableroResultado.Controls.Add(Me.EqtCompra)
        Me.OrejaTableroResultado.Controls.Add(Me.TexCompra)
        Me.OrejaTableroResultado.Controls.Add(Me.EqtVenta)
        Me.OrejaTableroResultado.Controls.Add(Me.TexVenta)
        Me.OrejaTableroResultado.Controls.Add(Me.EqtIVACompra)
        Me.OrejaTableroResultado.Controls.Add(Me.TexIVACompra)
        Me.OrejaTableroResultado.Controls.Add(Me.EqtIVAVenta)
        Me.OrejaTableroResultado.Controls.Add(Me.TexIVAVenta)
        Me.OrejaTableroResultado.Location = New System.Drawing.Point(4, 22)
        Me.OrejaTableroResultado.Name = "OrejaTableroResultado"
        Me.OrejaTableroResultado.Size = New System.Drawing.Size(608, 382)
        Me.OrejaTableroResultado.TabIndex = 1
        Me.OrejaTableroResultado.Text = "Resultados"
        '
        'Grafico
        '
        ChartArea2.Name = "ChartArea1"
        Me.Grafico.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        Me.Grafico.Legends.Add(Legend2)
        Me.Grafico.Location = New System.Drawing.Point(19, 18)
        Me.Grafico.Name = "Grafico"
        Series5.ChartArea = "ChartArea1"
        Series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series5.Color = System.Drawing.Color.Red
        Series5.Legend = "Legend1"
        Series5.Name = "Compras"
        Series5.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Series5.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Series6.ChartArea = "ChartArea1"
        Series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series6.Color = System.Drawing.Color.Lime
        Series6.Legend = "Legend1"
        Series6.Name = "Ventas"
        Series6.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Series6.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Series7.ChartArea = "ChartArea1"
        Series7.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series7.Color = System.Drawing.Color.Yellow
        Series7.Legend = "Legend1"
        Series7.Name = "Pagos"
        Series7.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Series7.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Series8.ChartArea = "ChartArea1"
        Series8.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series8.Color = System.Drawing.Color.Blue
        Series8.Legend = "Legend1"
        Series8.Name = "Cobros"
        Series8.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Series8.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.[Double]
        Me.Grafico.Series.Add(Series5)
        Me.Grafico.Series.Add(Series6)
        Me.Grafico.Series.Add(Series7)
        Me.Grafico.Series.Add(Series8)
        Me.Grafico.Size = New System.Drawing.Size(573, 286)
        Me.Grafico.TabIndex = 200
        Me.Grafico.Text = "Chart1"
        '
        'EqtCobro
        '
        Me.EqtCobro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtCobro.Location = New System.Drawing.Point(432, 320)
        Me.EqtCobro.Name = "EqtCobro"
        Me.EqtCobro.Size = New System.Drawing.Size(64, 16)
        Me.EqtCobro.TabIndex = 199
        Me.EqtCobro.Text = "Cobros ($) :"
        '
        'TexCobro
        '
        Me.TexCobro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexCobro.BackColor = System.Drawing.Color.Blue
        Me.TexCobro.ForeColor = System.Drawing.Color.White
        Me.TexCobro.Location = New System.Drawing.Point(504, 320)
        Me.TexCobro.Name = "TexCobro"
        Me.TexCobro.ReadOnly = True
        Me.TexCobro.Size = New System.Drawing.Size(88, 20)
        Me.TexCobro.TabIndex = 198
        Me.TexCobro.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtPago
        '
        Me.EqtPago.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtPago.Location = New System.Drawing.Point(432, 352)
        Me.EqtPago.Name = "EqtPago"
        Me.EqtPago.Size = New System.Drawing.Size(64, 16)
        Me.EqtPago.TabIndex = 195
        Me.EqtPago.Text = "Pagos  ($) :"
        '
        'TexPago
        '
        Me.TexPago.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexPago.BackColor = System.Drawing.Color.Yellow
        Me.TexPago.Location = New System.Drawing.Point(504, 352)
        Me.TexPago.Name = "TexPago"
        Me.TexPago.ReadOnly = True
        Me.TexPago.Size = New System.Drawing.Size(88, 20)
        Me.TexPago.TabIndex = 194
        Me.TexPago.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtCompra
        '
        Me.EqtCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtCompra.Location = New System.Drawing.Point(216, 352)
        Me.EqtCompra.Name = "EqtCompra"
        Me.EqtCompra.Size = New System.Drawing.Size(120, 16)
        Me.EqtCompra.TabIndex = 193
        Me.EqtCompra.Text = "Compras sin imp. ($) :"
        '
        'TexCompra
        '
        Me.TexCompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexCompra.BackColor = System.Drawing.Color.Red
        Me.TexCompra.Location = New System.Drawing.Point(336, 352)
        Me.TexCompra.Name = "TexCompra"
        Me.TexCompra.ReadOnly = True
        Me.TexCompra.Size = New System.Drawing.Size(88, 20)
        Me.TexCompra.TabIndex = 192
        Me.TexCompra.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtVenta
        '
        Me.EqtVenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtVenta.Location = New System.Drawing.Point(224, 320)
        Me.EqtVenta.Name = "EqtVenta"
        Me.EqtVenta.Size = New System.Drawing.Size(104, 16)
        Me.EqtVenta.TabIndex = 191
        Me.EqtVenta.Text = "Ventas sin imp. ($) :"
        '
        'TexVenta
        '
        Me.TexVenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexVenta.BackColor = System.Drawing.Color.Lime
        Me.TexVenta.Location = New System.Drawing.Point(336, 320)
        Me.TexVenta.Name = "TexVenta"
        Me.TexVenta.ReadOnly = True
        Me.TexVenta.Size = New System.Drawing.Size(88, 20)
        Me.TexVenta.TabIndex = 190
        Me.TexVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtIVACompra
        '
        Me.EqtIVACompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtIVACompra.Location = New System.Drawing.Point(16, 352)
        Me.EqtIVACompra.Name = "EqtIVACompra"
        Me.EqtIVACompra.Size = New System.Drawing.Size(96, 16)
        Me.EqtIVACompra.TabIndex = 189
        Me.EqtIVACompra.Text = "IVA compras ($) :"
        '
        'TexIVACompra
        '
        Me.TexIVACompra.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexIVACompra.Location = New System.Drawing.Point(112, 352)
        Me.TexIVACompra.Name = "TexIVACompra"
        Me.TexIVACompra.ReadOnly = True
        Me.TexIVACompra.Size = New System.Drawing.Size(88, 20)
        Me.TexIVACompra.TabIndex = 188
        Me.TexIVACompra.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtIVAVenta
        '
        Me.EqtIVAVenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtIVAVenta.Location = New System.Drawing.Point(16, 320)
        Me.EqtIVAVenta.Name = "EqtIVAVenta"
        Me.EqtIVAVenta.Size = New System.Drawing.Size(88, 16)
        Me.EqtIVAVenta.TabIndex = 187
        Me.EqtIVAVenta.Text = "IVA ventas ($) :"
        '
        'TexIVAVenta
        '
        Me.TexIVAVenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexIVAVenta.Location = New System.Drawing.Point(112, 320)
        Me.TexIVAVenta.Name = "TexIVAVenta"
        Me.TexIVAVenta.ReadOnly = True
        Me.TexIVAVenta.Size = New System.Drawing.Size(88, 20)
        Me.TexIVAVenta.TabIndex = 186
        Me.TexIVAVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(648, 40)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(104, 111)
        Me.DisComentario.TabIndex = 186
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(88, 86)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Cada vez que se selecciona ""Resultados"" se calculan los datos nuevamente."
        '
        'TableroControl
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(768, 446)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.OrejaTablero)
        Me.Name = "TableroControl"
        Me.Text = "Tablero de control"
        Me.OrejaTablero.ResumeLayout(False)
        Me.OrejaTableroDato.ResumeLayout(False)
        Me.OrejaTableroDato.PerformLayout()
        Me.OrejaTableroResultado.ResumeLayout(False)
        Me.OrejaTableroResultado.PerformLayout()
        CType(Me.Grafico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub TableroControl_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        ' Borrar barra de estado
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub TableroControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Icons
        SubIconVentana(Me, "MundoTec")
        '' Inicializar
        'SubPuestaCeroResultado()
    End Sub

    Private Sub TableroControl_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE ConfiguracionDeduccion = 'Proveedor' AND Valorizable = True")
            SubAbrirTblBD2("SELECT * FROM VTipoComprobanteProducto WHERE ConfiguracionDeduccion = 'Cliente' AND Valorizable = True")
            SubAbrirTblBD3("SELECT * FROM VTipoComprobanteDinero WHERE MovimientoConCartera = 'Proveedor'")
            SubAbrirTblBD4("SELECT * FROM VTipoComprobanteDinero WHERE MovimientoConCartera = 'Cliente'")
            ' combinada de datos
            ' combinada comprobante de producto compras
            ListaComprobanteProductoCompra.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                ListaComprobanteProductoCompra.Items.Add(FTbl("NombreComprobanteProducto").ToString)
            Next
            ' combinada comprobante de producto ventas
            ListaComprobanteProductoVenta.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                ListaComprobanteProductoVenta.Items.Add(FTbl2("NombreComprobanteProducto").ToString)
            Next
            ' combinada comprobante de dinero compras
            ListaComprobanteDineroPago.Items.Clear()
            For Ciclo = 0 To TTbl3.Rows.Count - 1
                Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                ListaComprobanteDineroPago.Items.Add(FTbl3("NombreComprobanteDinero").ToString)
            Next
            ' combinada comprobante de dinero ventas
            ListaComprobanteDineroCobro.Items.Clear()
            For Ciclo = 0 To TTbl4.Rows.Count - 1
                Dim FTbl4 As DataRow = TTbl4.Rows(Ciclo)
                ListaComprobanteDineroCobro.Items.Add(FTbl4("NombreComprobanteDinero").ToString)
            Next
            ' Seleccionar los comprobates de producto factura venta por defecto
            For Ciclo = 0 To ListaComprobanteProductoVenta.Items.Count - 1
                If ListaComprobanteProductoVenta.Items(Ciclo).ToString.ToLower.LastIndexOf("cliente") <> -1 Then ListaComprobanteProductoVenta.SetSelected(Ciclo, True)
            Next
            ' Seleccionar los comprobates de producto factura compra por defecto
            For Ciclo = 0 To ListaComprobanteProductoCompra.Items.Count - 1
                If ListaComprobanteProductoCompra.Items(Ciclo).ToString.ToLower.LastIndexOf("proveedor") <> -1 Then ListaComprobanteProductoCompra.SetSelected(Ciclo, True)
            Next
            ' Seleccionar los comprobates de dinero cobro por defecto
            For Ciclo = 0 To ListaComprobanteDineroCobro.Items.Count - 1
                If ListaComprobanteDineroCobro.Items(Ciclo).ToString.ToLower.LastIndexOf("cliente") <> -1 Then ListaComprobanteDineroCobro.SetSelected(Ciclo, True)
            Next
            ' Seleccionar los comprobates de dinero pago por defecto
            For Ciclo = 0 To ListaComprobanteDineroPago.Items.Count - 1
                If ListaComprobanteDineroPago.Items(Ciclo).ToString.ToLower.LastIndexOf("proveedor") <> -1 Then ListaComprobanteDineroPago.SetSelected(Ciclo, True)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCalculoResultados()
        Const Uno As Byte = 1
        Dim Continuar As Boolean = True
        Dim CondicionComprobante As String
        Dim Ciclo As Int32
        Dim Fila As Short
        Dim CicloComprobante As Int32
        Dim CicloImpuesto As Int32
        Dim CicloProducto As Int32
        Dim DiasTotalesPeriodo As Long
        Dim FechaInicio As Date
        Dim FechaFinal As Date
        Dim FechaGrafico1 As Date
        ' ATENCION: FALTARIA COLOCAR UNA FECHA MAS EN EL GRAFICO Y NO LO PERMITE, PARA QUE SEA COHERENTE LA INFORMACION DEL GRAFICO
        'Dim FechaGrafico2 As Date
        'Dim FechaGrafico3 As Date
        'Dim FechaGrafico4 As Date
        Dim FechaGrafico5 As Date
        ' Variables I.V.A.
        Dim ImporteIVAVenta As Double
        Dim ImporteIVACompra As Double
        ' Variable comprobante
        Dim ImporteTotalVenta As Double
        Dim ImporteTotalVentaPeriodo As Double
        Dim ImportePuntoGraficoVenta(10) As Double
        Dim ImporteTotalCompra As Double
        Dim ImporteTotalCompraPeriodo As Double
        Dim ImportePuntoGraficoCompra(10) As Double
        Dim ImporteTotalCobro As Double
        Dim ImporteTotalCobroPeriodo As Double
        Dim ImportePuntoGraficoCobro(10) As Double
        Dim ImporteTotalPago As Double
        Dim ImporteTotalPagoPeriodo As Double
        Dim ImportePuntoGraficoPago(10) As Double
        Try
            If DiaDesdeFecha.Value = Nothing Or DiaHastaFecha.Value = Nothing Or ListaComprobanteProductoVenta.Text = "" Or ListaComprobanteProductoCompra.Text = "" Or ListaComprobanteDineroCobro.Text = "" Or ListaComprobanteDineroPago.Text = "" Then
                ' Falta dato requerido
                MessageBox.Show(CmtFaltaDatoRequerido, _
                                CmtTituloMensaje, _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Cursor = Cursors.WaitCursor
                'On Error Resume Next
                ' Inicializacion
                ImporteIVAVenta = 0
                ImporteTotalVenta = 0
                CondicionComprobante = ""
                DiasTotalesPeriodo = DateDiff(DateInterval.Day, DiaDesdeFecha.Value, DiaHastaFecha.Value)
                ' Calcular comprobantes de producto venta
                For CicloComprobante = 0 To ListaComprobanteProductoVenta.SelectedItems.Count - 1
                    If CondicionComprobante = "" Then
                        CondicionComprobante = " AND (NombreComprobanteProducto = '" & ListaComprobanteProductoVenta.SelectedItems(CicloComprobante).ToString & "'"
                    Else
                        CondicionComprobante += " OR NombreComprobanteProducto = '" & ListaComprobanteProductoVenta.SelectedItems(CicloComprobante).ToString & "'"
                    End If
                Next
                CondicionComprobante += ") ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
                ' ATENCION: FALTA CADA UNO DE LOS VALORES DEL GRAFICO: HECHO
                ' Fechas inical y final del gráfico
                FechaGrafico1 = DiaDesdeFecha.Value
                FechaGrafico5 = DiaHastaFecha.Value
                For Ciclo = 2 To 10 Step 2
                    ' Inicializacion
                    ImporteTotalVentaPeriodo = 0
                    ' Definir fecha inicial y final según los puntos del gráfico
                    FechaInicio = DiaDesdeFecha.Value.AddDays(DiasTotalesPeriodo * ((Ciclo - 2) / 10))
                    FechaFinal = DiaHastaFecha.Value.AddDays(-(DiasTotalesPeriodo * ((10 - Ciclo) / 10)))
                    ' Abrir tabla
                    ' ATENCION: EXISTE UN TEMA EL = DE SQL EN LOS PERIODOS DE FECHA, NO SEA COSA DE QUE TOME UN DIA DOS VECES
                    ' Saber que perído está
                    If FechaInicio = DiaDesdeFecha.Value Then
                        ' Primer período
                        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Fecha >= #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                    Else
                        ' Resto de períodos
                        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Fecha > #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                    End If
                    For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                        'Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
                        'If Not FnErrorADONET(Me) Then
                        If TTblRgt.Rows.Count <> 0 Then
                            Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
                            ' tabla ComprobantesImpuestos solo para impuestos I.V.A.
                            SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "' AND (NombreImpuesto LIKE '%I.V.A.%' OR NombreImpuesto LIKE '%i.v.a.%')")
                            'Dim FTblRgtCero As DataRow = TTblRgt2.Rows(0)
                            ' ATENCION: Si hay error no tiene impuestos de I.V.A.
                            'If Not CBool(Err.Number) Then
                            If TTblRgt2.Rows.Count <> 0 Then
                                Dim FTblRgtCero As DataRow = TTblRgt2.Rows(0)
                                ' No hubo error. Tiene algún I.V.A.
                                ' Abrimos la tabla de ComprobantesProductos para saber los productos incluidos en ese comprobante
                                SubAbrirTblBDRgt3("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "'")
                                ' recorremos los impuestos de I.V.A.
                                For CicloImpuesto = 0 To TTblRgt2.Rows.Count - 1
                                    Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloImpuesto)
                                    ' Buscar en cada producto el valor del impuesto I.V.A.
                                    ' Saber porcentajes en productos
                                    For CicloProducto = 0 To TTblRgt3.Rows.Count - 1
                                        Dim FTblRgt3 As DataRow = TTblRgt3.Rows(CicloProducto)
                                        SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "' AND NombreImpuesto = '" & FTblRgt2("NombreImpuesto").ToString & "' AND NombreProducto = '" & FTblRgt3("NombreProducto").ToString & "'")
                                        If TTblRgt4.Rows.Count <> 0 Then
                                            Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                                            ' Si el registro existe se toma ese valor, sino el del comprobante
                                            ' ATENCION: LA SUMA SE HACE PORCENTUAL PORQUE I.V.A. ES ASI, PERO PUEDE SER ABSOLUTO
                                            'If Not CBool(Err.Number) Then
                                            ' No hubo error, se toma el producto
                                            ' ATENCION: FALTA DESCUENTO DE CP
                                            ImporteIVAVenta += Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Valor").ToString)) / 100)
                                        Else
                                            '' Hubo error, se toma el comprobante
                                            'Err.Clear()
                                            ' ATENCION: FALTA DESCUENTO DE CP
                                            ImporteIVAVenta += Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt2("Valor").ToString)) / 100)
                                        End If
                                    Next
                                Next
                            Else
                                '' Hubo error
                                'Err.Clear()
                            End If
                            ' Sumar el total del comprobante sin impuestos
                            ImporteTotalVenta += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("Subtotal").ToString))
                            ImporteTotalVentaPeriodo += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("Subtotal").ToString))
                        Else
                            Continuar = False
                            Exit For
                        End If
                    Next
                    ' Si hubo error salir de For
                    If Not Continuar Then Exit For
                    ' Establecer parciales para el gráfico
                    ' El índice salte de 2 en 2
                    ' ATENCION: HACE EL NUMERO ACUMULADO, Y CADA PERIODO DEBE SER POR SEPARADO
                    ImportePuntoGraficoVenta(Ciclo) = ImporteTotalVentaPeriodo
                Next
                ' En caso de no haber error continuar
                If Continuar Then
                    ' Calcular comprobantes de producto compra
                    ' inicialización
                    ImporteIVACompra = 0
                    ImporteTotalCompra = 0
                    CondicionComprobante = ""
                    DiasTotalesPeriodo = DateDiff(DateInterval.Day, DiaDesdeFecha.Value, DiaHastaFecha.Value)
                    ' Calcular comprobantes de producto compra
                    For CicloComprobante = 0 To ListaComprobanteProductoCompra.SelectedItems.Count - 1
                        If CondicionComprobante = "" Then
                            CondicionComprobante = " AND (NombreComprobanteProducto = '" & ListaComprobanteProductoCompra.SelectedItems(CicloComprobante).ToString & "'"
                        Else
                            CondicionComprobante += " OR NombreComprobanteProducto = '" & ListaComprobanteProductoCompra.SelectedItems(CicloComprobante).ToString & "'"
                        End If
                    Next
                    CondicionComprobante += ") ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
                    ' ATENCION: FALTA CADA UNO DE LOS VALORES DEL GRAFICO: HECHO
                    For Ciclo = 2 To 10 Step 2
                        ' inicialización
                        ImporteTotalCompraPeriodo = 0
                        ' Definir fecha inicial y final según los puntos del gráfico
                        FechaInicio = DiaDesdeFecha.Value.AddDays(DiasTotalesPeriodo * ((Ciclo - 2) / 10))
                        FechaFinal = DiaHastaFecha.Value.AddDays(-(DiasTotalesPeriodo * ((10 - Ciclo) / 10)))
                        ' Abrir tabla
                        ' ATENCION: EXISTE UN TEMA EL = DE SQL EN LOS PERIODOS DE FECHA, NO SEA COSA DE QUE TOME UN DIA DOS VECES
                        ' Saber que perído está
                        If FechaInicio = DiaDesdeFecha.Value Then
                            ' Primer período
                            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Fecha >= #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                        Else
                            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Fecha > #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                        End If
                        For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                            If TTblRgt.Rows.Count <> 0 Then
                                Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
                                'If Not FnErrorADONET(Me) Then
                                ' tabla ComprobantesImpuestos solo para impuestos I.V.A.
                                SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "' AND (NombreImpuesto LIKE '%I.V.A.%' OR NombreImpuesto LIKE '%i.v.a.%')")
                                If TTblRgt2.Rows.Count <> 0 Then
                                    Dim FTblRgtCero As DataRow = TTblRgt2.Rows(0)
                                    ' ATENCION: Si hay error no tiene impuestos de I.V.A.
                                    'If Not CBool(Err.Number) Then
                                    ' No hubo error. Tiene algún I.V.A.
                                    ' Abrimos la tabla de ComprobantesProductos para saber los productos incluidos en ese comprobante
                                    SubAbrirTblBDRgt3("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "'")
                                    ' recorremos los impuestos de I.V.A.
                                    For CicloImpuesto = 0 To TTblRgt2.Rows.Count - 1
                                        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloImpuesto)
                                        ' Buscar en cada producto el valor del impuesto I.V.A.
                                        ' Saber porcentajes en productos
                                        For CicloProducto = 0 To TTblRgt3.Rows.Count - 1
                                            Dim FTblRgt3 As DataRow = TTblRgt3.Rows(CicloProducto)
                                            SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "' AND NombreImpuesto = '" & FTblRgt2("NombreImpuesto").ToString & "' AND NombreProducto = '" & FTblRgt3("NombreProducto").ToString & "'")
                                            If TTblRgt4.Rows.Count <> 0 Then
                                                Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                                                ' Si el registro existe se toma ese valor, sino el del comprobante
                                                ' ATENCION: LA SUMA SE HACE PORCENTUAL PORQUE I.V.A. ES ASI, PERO PUEDE SER ABSOLUTO
                                                'If Not CBool(Err.Number) Then
                                                ' No hubo error, se toma el producto
                                                ' ATENCION: FALTA DESCUENTO DE CP
                                                ImporteIVACompra += Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Valor").ToString)) / 100)
                                            Else
                                                '' Hubo error, se toma el comprobante
                                                'Err.Clear()
                                                ' ATENCION: FALTA DESCUENTO DE CP
                                                ImporteIVACompra += Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt2("Valor").ToString)) / 100)
                                            End If
                                        Next
                                    Next
                                Else
                                    '' Hubo error
                                    'Err.Clear()
                                End If
                                ' Sumar el total del comprobante sin impuestos
                                ImporteTotalCompra += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("Subtotal").ToString))
                                ImporteTotalCompraPeriodo += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("Subtotal").ToString))
                            Else
                                Continuar = False
                                Exit For
                            End If
                        Next
                        ' Si hubo error salir de For
                        If Not Continuar Then Exit For
                        ' Establecer parciales para el gráfico
                        ' El índice salta de 2 en 2
                        ' ATENCION: HACE EL NUMERO ACUMULADO, Y CADA PERIODO DEBE SER POR SEPARADO
                        ImportePuntoGraficoCompra(Ciclo) = ImporteTotalCompraPeriodo
                    Next
                    ' En caso de no haber error continuar
                    If Continuar Then
                        ' Calcular comprobantes de dinero cobro
                        ' inicialización
                        ImporteTotalCobro = 0
                        CondicionComprobante = ""
                        DiasTotalesPeriodo = DateDiff(DateInterval.Day, DiaDesdeFecha.Value, DiaHastaFecha.Value)
                        ' Calcular comprobantes de dinero cobro
                        For CicloComprobante = 0 To ListaComprobanteDineroCobro.SelectedItems.Count - 1
                            If CondicionComprobante = "" Then
                                CondicionComprobante = " AND (NombreComprobanteDinero = '" & ListaComprobanteDineroCobro.SelectedItems(CicloComprobante).ToString & "'"
                            Else
                                CondicionComprobante += " OR NombreComprobanteDinero = '" & ListaComprobanteDineroCobro.SelectedItems(CicloComprobante).ToString & "'"
                            End If
                        Next
                        CondicionComprobante += ") ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
                        ' ATENCION: FALTA CADA UNO DE LOS VALORES DEL GRAFICO: HECHO
                        For Ciclo = 2 To 10 Step 2
                            ' inicialización
                            ImporteTotalCobroPeriodo = 0
                            ' Definir fecha inicial y final según los puntos del gráfico
                            FechaInicio = DiaDesdeFecha.Value.AddDays(DiasTotalesPeriodo * ((Ciclo - 2) / 10))
                            FechaFinal = DiaHastaFecha.Value.AddDays(-(DiasTotalesPeriodo * ((10 - Ciclo) / 10)))
                            ' Abrir tabla
                            ' ATENCION: EXISTE UN TEMA EL = DE SQL EN LOS PERIODOS DE FECHA, NO SEA COSA DE QUE TOME UN DIA DOS VECES
                            ' Saber que perído está
                            If FechaInicio = DiaDesdeFecha.Value Then
                                ' Primer período
                                SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE Fecha >= #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                            Else
                                SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE Fecha > #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                            End If
                            For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                                If TTblRgt.Rows.Count <> 0 Then
                                    Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
                                    'If Not FnErrorADONET(Me) Then
                                    ' Sumar el total del comprobante a total cobros
                                    ImporteTotalCobro += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteTotal").ToString))
                                    ImporteTotalCobroPeriodo += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteTotal").ToString))
                                Else
                                    Continuar = False
                                    Exit For
                                End If
                            Next
                            ' Si hubo error salir de For
                            If Not Continuar Then Exit For
                            ' Establecer parciales para el gráfico
                            ' El índice salta de 2 en 2
                            ' ATENCION: HACE EL NUMERO ACUMULADO, Y CADA PERIODO DEBE SER POR SEPARADO
                            ImportePuntoGraficoCobro(Ciclo) = ImporteTotalCobroPeriodo
                        Next
                        ' En caso de no haber error continuar
                        If Continuar Then
                            ' Calcular comprobantes de dinero pago
                            ' inicialización
                            ImporteTotalPago = 0
                            CondicionComprobante = ""
                            DiasTotalesPeriodo = DateDiff(DateInterval.Day, DiaDesdeFecha.Value, DiaHastaFecha.Value)
                            ' Calcular comprobantes de dinero pago
                            For CicloComprobante = 0 To ListaComprobanteDineroPago.SelectedItems.Count - 1
                                If CondicionComprobante = "" Then
                                    CondicionComprobante = " AND (NombreComprobanteDinero = '" & ListaComprobanteDineroPago.SelectedItems(CicloComprobante).ToString & "'"
                                Else
                                    CondicionComprobante += " OR NombreComprobanteDinero = '" & ListaComprobanteDineroPago.SelectedItems(CicloComprobante).ToString & "'"
                                End If
                            Next
                            CondicionComprobante += ") ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
                            ' ATENCION: FALTA CADA UNO DE LOS VALORES DEL GRAFICO: HECHO
                            For Ciclo = 2 To 10 Step 2
                                ' inicialización
                                ImporteTotalPagoPeriodo = 0
                                ' Definir fecha inicial y final según los puntos del gráfico
                                FechaInicio = DiaDesdeFecha.Value.AddDays(DiasTotalesPeriodo * ((Ciclo - 2) / 10))
                                FechaFinal = DiaHastaFecha.Value.AddDays(-(DiasTotalesPeriodo * ((10 - Ciclo) / 10)))
                                ' Abrir tabla
                                ' ATENCION: EXISTE UN TEMA EL = DE SQL EN LOS PERIODOS DE FECHA, NO SEA COSA DE QUE TOME UN DIA DOS VECES
                                ' Saber que perído está
                                If FechaInicio = DiaDesdeFecha.Value Then
                                    ' Primer período
                                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE Fecha >= #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                                Else
                                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero WHERE Fecha > #" & FechaInicio.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaFinal.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
                                End If
                                For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                                    If TTblRgt.Rows.Count <> 0 Then
                                        Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
                                        'If Not FnErrorADONET(Me) Then
                                        ' Sumar el total del comprobante a total cobros
                                        ImporteTotalPago += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteTotal").ToString))
                                        ImporteTotalPagoPeriodo += +Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteTotal").ToString))
                                    Else
                                        Continuar = False
                                        Exit For
                                    End If
                                Next
                                ' Si hubo error salir de For
                                If Not Continuar Then Exit For
                                ' Establecer parciales para el gráfico
                                ' El índice salta de 2 en 2
                                ' ATENCION: HACE EL NUMERO ACUMULADO, Y CADA PERIODO DEBE SER POR SEPARADO
                                ImportePuntoGraficoPago(Ciclo) = ImporteTotalPagoPeriodo
                            Next
                        End If
                    End If
                End If
                ' Visualizar resultados en pantalla en caso de no haber error
                If Continuar Then
                    ' Visualizar en pantalla
                    ' Mostrar compras de productos a proveedores
                    Fila = 0
                    'For Ciclo = 2 To 10 Step 2
                    'Fila += +Uno

                    'Grafico.Series("Series1").Points(Fila).SetValueY(FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoCompra(Ciclo))))
                    'Grafico.Series("Series1").Points(Fila).YValues(0) = Val(FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoCompra(Ciclo))))
                    'Grafico.Series("Series1").Points(Fila).YValues(0) = ImportePuntoGraficoCompra(Ciclo)

                    'Grafico.Series("Series1").Points.DataBindY(ImportePuntoGraficoCompra(Ciclo))


                    'Dim returnSeries As New Series(Name)
                    For Ciclo = 2 To 10 Step 2
                        Grafico.Series("Compras").Points.Add(ImportePuntoGraficoCompra(Ciclo))
                    Next


                    'Grafico.Row = Fila
                    'Grafico.Column = 1
                    'Grafico.Data = FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoCompra(Ciclo)))
                    ' Colocar fechas en gráfico
                    ' ATENCION: FALTARIA COLOCAR UNA FECHA MAS EN EL GRAFICO Y NO LO PERMITE, PARA QUE SEA COHERENTE LA INFORMACION DEL GRAFICO

                    'Grafico.Series("Series1").LegendText = FormatDateTime(FechaGrafico1, DateFormat.ShortDate)
                    'Grafico.Series("Series2").LegendText = "Período 2"
                    'Grafico.Series("Series3").LegendText = "Período 3"
                    'Grafico.Series("Series4").LegendText = "Período 4"
                    'Grafico.Series("Series5").LegendText = FormatDateTime(FechaGrafico5, DateFormat.ShortDate)

                    'If Ciclo = 2 Then
                    'Grafico.RowLabel = FormatDateTime(FechaGrafico1, DateFormat.ShortDate)
                    'Grafico.ColumnLabel = "$"
                    'ElseIf Ciclo = 4 Then
                    'Grafico.RowLabel = "Período 2"
                    'ElseIf Ciclo = 6 Then
                    'Grafico.RowLabel = "Período 3"
                    'ElseIf Ciclo = 8 Then
                    'Grafico.RowLabel = "Período 4"
                    'ElseIf Ciclo = 10 Then
                    'Grafico.RowLabel = FormatDateTime(FechaGrafico5, DateFormat.ShortDate)
                    'End If
                    'Next
                    ' Mostrar ventas de productos a clientes
                    Fila = 0
                    For Ciclo = 2 To 10 Step 2
                        Fila += +Uno
                        'Grafico.Series("Series2").Points(Fila).SetValueY(FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoVenta(Ciclo))))
                        'Grafico.Series("Series2").Points(Fila).YValues(0) = ImportePuntoGraficoVenta(Ciclo)
                        Grafico.Series("Ventas").Points.Add(ImportePuntoGraficoVenta(Ciclo))
                        'Grafico.Row = Fila
                        'Grafico.Column = 2
                        'Grafico.Data = FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoVenta(Ciclo)))
                    Next
                    ' Mostrar pagos de comprobantes productos a proveedores
                    Fila = 0
                    For Ciclo = 2 To 10 Step 2
                        Fila += +Uno
                        'Grafico.Series("Series3").Points(Fila).SetValueY(FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoPago(Ciclo))))
                        'Grafico.Series("Series3").Points(Fila).YValues(0) = ImportePuntoGraficoPago(Ciclo)
                        Grafico.Series("Pagos").Points.Add(ImportePuntoGraficoPago(Ciclo))
                        'Grafico.Row = Fila
                        'Grafico.Column = 4
                        'Grafico.Data = FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoPago(Ciclo)))
                    Next
                    ' Mostrar cobros de comprobantes productos a clientes
                    Fila = 0
                    For Ciclo = 2 To 10 Step 2
                        Fila += +Uno
                        'Grafico.Series("Series3").Points(Fila).SetValueY(FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoCobro(Ciclo))))
                        'Grafico.Series("Series4").Points(Fila).YValues(0) = ImportePuntoGraficoCobro(Ciclo)
                        Grafico.Series("Cobros").Points.Add(ImportePuntoGraficoCobro(Ciclo))
                        'Grafico.Row = Fila
                        'Grafico.Column = 3
                        'Grafico.Data = FnFormulaNumeroPuntoPorComa(Str(ImportePuntoGraficoCobro(Ciclo)))
                    Next
                    ' Mostrar en pantalla totales I.V.A. y facturaciones
                    TexVenta.Text = FormatNumber(ImporteTotalVenta, 2)
                    TexCobro.Text = FormatNumber(ImporteTotalCobro, 2)
                    TexCompra.Text = FormatNumber(ImporteTotalCompra, 2)
                    TexPago.Text = FormatNumber(ImporteTotalPago, 2)
                    TexIVAVenta.Text = FormatNumber(ImporteIVAVenta, 2)
                    TexIVACompra.Text = FormatNumber(ImporteIVACompra, 2)
                    ' Eqt Y
                Else
                    ' Hubo error
                    MessageBox.Show(CmtNoTableroControl & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'SubPuestaCeroResultado()
                End If
                'On Error GoTo 0
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Function FnFormulaNumeroPuntoPorComa(ByVal FormulaNumero As String) As String
        Dim PosicionNumero As Int32
        ' Cambiar las comas de la parte decimal de formula por puntos
        PosicionNumero = InStr(1, FormulaNumero, ".")
        Do While PosicionNumero <> 0
            'FormulaNumero = Left(FormulaNumero, PosicionNumero - 1) & "," & Right(FormulaNumero, Len(FormulaNumero) - PosicionNumero)
            FormulaNumero = FormulaNumero.Substring(0, PosicionNumero - 1) & "," & FormulaNumero.Substring(PosicionNumero)
            PosicionNumero = InStr(1, FormulaNumero, ".")
        Loop
        FnFormulaNumeroPuntoPorComa = FormulaNumero
    End Function

    Private Sub TableroControl_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(16).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub OrejaTablero_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OrejaTablero.SelectedIndexChanged
        ' Si se cambia al tab Resultado, calcular nuevamente los resultados
        If OrejaTablero.SelectedIndex = 1 Then SubCalculoResultados()
    End Sub

    'Private Sub SubPuestaCeroResultado()
    'Const Uno As byte = 1
    'Dim Ciclo As Int32
    'Dim Fila As Short
    '' Visualizar en pantalla
    '' Mostrar compras de productos a proveedores
    'Fila = 0
    'For Ciclo = 2 To 10 Step 2
    'Fila += +Uno
    'Grafico.Series("Series1").Points(Fila).SetValueY(Str(0))
    ''Grafico.Row = Fila
    ''Grafico.Column = 1
    ''Grafico.Data = Str(0)
    'Next
    '' Mostrar ventas de productos a clientes
    'Fila = 0
    'For Ciclo = 2 To 10 Step 2
    'Fila += +Uno
    'Grafico.Series("Series2").Points(Fila).SetValueY(Str(0))
    ''Grafico.Row = Fila
    ''Grafico.Column = 2
    ''Grafico.Data = Str(0)
    'Next
    '' Mostrar pagos de comprobantes productos a proveedores
    'Fila = 0
    'For Ciclo = 2 To 10 Step 2
    'Fila += +Uno
    'Grafico.Series("Series3").Points(Fila).SetValueY(Str(0))
    ''Grafico.Row = Fila
    ''Grafico.Column = 3
    ''Grafico.Data = Str(0)
    'Next
    '' Mostrar cobros de comprobantes productos a clientes
    'Fila = 0
    'For Ciclo = 2 To 10 Step 2
    'Fila += +Uno
    'Grafico.Series("Series4").Points(Fila).SetValueY(Str(0))
    ''Grafico.Row = Fila
    ''Grafico.Column = 4
    ''Grafico.Data = Str(0)
    'Next
    '' Mostrar en pantalla totales I.V.A. y facturaciones
    'TexVenta.Text = ""
    'TexCobro.Text = ""
    'TexCompra.Text = ""
    'TexPago.Text = ""
    'TexIVAVenta.Text = ""
    'TexIVACompra.Text = ""
    'End Sub
End Class
