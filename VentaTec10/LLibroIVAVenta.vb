Imports System.Drawing.Printing

Public Class LLibroIVAVenta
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
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
  Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
  Friend WithEvents EqtComprobante As System.Windows.Forms.Label
  Friend WithEvents ListaComprobante As System.Windows.Forms.ListBox
  Friend WithEvents TexPagina As System.Windows.Forms.TextBox
  Friend WithEvents ChcPagina As System.Windows.Forms.CheckBox
  Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
  Friend WithEvents EqtHasta As System.Windows.Forms.Label
  Friend WithEvents EqtDesde As System.Windows.Forms.Label
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.GroupBox1 = New System.Windows.Forms.GroupBox()
    Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker()
    Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker()
    Me.EqtHasta = New System.Windows.Forms.Label()
    Me.EqtDesde = New System.Windows.Forms.Label()
    Me.EqtComprobante = New System.Windows.Forms.Label()
    Me.ListaComprobante = New System.Windows.Forms.ListBox()
    Me.TexPagina = New System.Windows.Forms.TextBox()
    Me.ChcPagina = New System.Windows.Forms.CheckBox()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.GroupBox1.SuspendLayout()
    Me.SuspendLayout()
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(424, 96)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 172
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(416, 56)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 168
    Me.BtnCImpresion.Text = "Config. Imp."
    '
    'BtnImprimir
    '
    Me.BtnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnImprimir.BackColor = System.Drawing.SystemColors.Control
    Me.BtnImprimir.Cursor = System.Windows.Forms.Cursors.Default
    Me.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnImprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    Me.BtnImprimir.ForeColor = System.Drawing.SystemColors.ControlText
    Me.BtnImprimir.Location = New System.Drawing.Point(416, 72)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 167
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(448, 16)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 170
    Me.Imagen1.TabStop = False
    '
    'GroupBox1
    '
    Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.GroupBox1.Controls.Add(Me.DiaHastaFecha)
    Me.GroupBox1.Controls.Add(Me.DiaDesdeFecha)
    Me.GroupBox1.Controls.Add(Me.EqtHasta)
    Me.GroupBox1.Controls.Add(Me.EqtDesde)
    Me.GroupBox1.Controls.Add(Me.EqtComprobante)
    Me.GroupBox1.Controls.Add(Me.ListaComprobante)
    Me.GroupBox1.Controls.Add(Me.TexPagina)
    Me.GroupBox1.Controls.Add(Me.ChcPagina)
    Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.GroupBox1.Location = New System.Drawing.Point(16, 16)
    Me.GroupBox1.Name = "GroupBox1"
    Me.GroupBox1.Size = New System.Drawing.Size(384, 256)
    Me.GroupBox1.TabIndex = 173
    Me.GroupBox1.TabStop = False
    Me.GroupBox1.Text = "Datos del listado del Libro IVA venta"
    '
    'DiaHastaFecha
    '
    Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaHastaFecha.Location = New System.Drawing.Point(144, 56)
    Me.DiaHastaFecha.Name = "DiaHastaFecha"
    Me.DiaHastaFecha.Size = New System.Drawing.Size(224, 20)
    Me.DiaHastaFecha.TabIndex = 186
    '
    'DiaDesdeFecha
    '
    Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DiaDesdeFecha.Location = New System.Drawing.Point(144, 24)
    Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
    Me.DiaDesdeFecha.Size = New System.Drawing.Size(224, 20)
    Me.DiaDesdeFecha.TabIndex = 185
    '
    'EqtHasta
    '
    Me.EqtHasta.AutoSize = True
    Me.EqtHasta.Location = New System.Drawing.Point(16, 56)
    Me.EqtHasta.Name = "EqtHasta"
    Me.EqtHasta.Size = New System.Drawing.Size(82, 13)
    Me.EqtHasta.TabIndex = 184
    Me.EqtHasta.Text = "Hasta la fecha :"
    '
    'EqtDesde
    '
    Me.EqtDesde.AutoSize = True
    Me.EqtDesde.Location = New System.Drawing.Point(16, 24)
    Me.EqtDesde.Name = "EqtDesde"
    Me.EqtDesde.Size = New System.Drawing.Size(85, 13)
    Me.EqtDesde.TabIndex = 183
    Me.EqtDesde.Text = "Desde la fecha :"
    '
    'EqtComprobante
    '
    Me.EqtComprobante.AutoSize = True
    Me.EqtComprobante.Location = New System.Drawing.Point(40, 128)
    Me.EqtComprobante.Name = "EqtComprobante"
    Me.EqtComprobante.Size = New System.Drawing.Size(210, 13)
    Me.EqtComprobante.TabIndex = 180
    Me.EqtComprobante.Text = "Selección de comprobantes de productos :"
    '
    'ListaComprobante
    '
    Me.ListaComprobante.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaComprobante.HorizontalScrollbar = True
    Me.ListaComprobante.Location = New System.Drawing.Point(24, 144)
    Me.ListaComprobante.Name = "ListaComprobante"
    Me.ListaComprobante.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaComprobante.Size = New System.Drawing.Size(336, 95)
    Me.ListaComprobante.Sorted = True
    Me.ListaComprobante.TabIndex = 179
    '
    'TexPagina
    '
    Me.TexPagina.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.TexPagina.Location = New System.Drawing.Point(232, 96)
    Me.TexPagina.MaxLength = 50
    Me.TexPagina.Name = "TexPagina"
    Me.TexPagina.ReadOnly = True
    Me.TexPagina.Size = New System.Drawing.Size(136, 20)
    Me.TexPagina.TabIndex = 178
    '
    'ChcPagina
    '
    Me.ChcPagina.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPagina.Location = New System.Drawing.Point(16, 96)
    Me.ChcPagina.Name = "ChcPagina"
    Me.ChcPagina.Size = New System.Drawing.Size(216, 16)
    Me.ChcPagina.TabIndex = 177
    Me.ChcPagina.Text = "Imprimir con número de página a partir :"
    '
    'PrintDocumento
    '
    '
    'LLibroIVAVenta
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(528, 286)
    Me.Controls.Add(Me.GroupBox1)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LLibroIVAVenta"
    Me.Text = "Listado Libro IVA ventas"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.GroupBox1.ResumeLayout(False)
    Me.GroupBox1.PerformLayout()
    Me.ResumeLayout(False)

  End Sub

#End Region

  Dim InformacionImpresion As String
  Dim NumeroPaginaLibro As Int32

  Private Sub LLibroIVAVenta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "Files")
    SubIconImprimir(Imagen1)
    ' Retroceder la fecha inicial 30 días
    DiaDesdeFecha.Value = Today.Date.AddDays(-30)
  End Sub

  Private Sub ChcPagina_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcPagina.CheckedChanged
    'If CheckPagina.Checked Then
    'TexPagina.ReadOnly = False
    'Else
    'TexPagina.ReadOnly = True
    'End If
    TexPagina.ReadOnly = ChcPagina.Checked
  End Sub

  Private Sub LLibroIVAVenta_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE Valorizable = True")
      ' combinada comprobante de producto
      ListaComprobante.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        ListaComprobante.Items.Add(FTbl("NombreComprobanteProducto").ToString)
      Next
      ' Seleccionar los comprobates de producto factura por defecto
      For Ciclo = 0 To ListaComprobante.Items.Count - 1
        If ListaComprobante.Items(Ciclo).ToString.ToLower.LastIndexOf("cliente") <> -1 Then ListaComprobante.SetSelected(Ciclo, True)
        If EstadoPrograma = Demo Then
          If ListaComprobante.Items(Ciclo).ToString.ToLower.LastIndexOf("venta") <> -1 Then ListaComprobante.SetSelected(Ciclo, True)
        End If
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Continuar As Boolean = True
    Dim CondicionComprobante As String
    Dim Ciclo As Int32
    Dim CicloComprobante As Int32
    Dim CicloImpuesto As Int32
    Dim CicloProducto As Int32
    Dim FechaHasta As Date
    Dim FechaDesde As Date
    ' Variables IVA
    Dim NombreIVA As New ArrayList
    Dim ValorIVAPorcentaje As New ArrayList
    Dim HayIVAPorcentaje As Boolean = False
    Dim ValorIVAImporteGravado As New ArrayList
    ' Variables Percepcion
    Dim NombrePerc As New ArrayList
    Dim ValorPercPorcentaje As New ArrayList
    Dim HayPercPorcentaje As Boolean = False
    Dim ValorPercImporteGravado As New ArrayList
    ' Variables resto impuestos
    Dim ValorImpuestoPorcentaje As New ArrayList
    Dim HayImpuestoPorcentaje As Boolean = False
    Dim NombreImpuesto As New ArrayList
    Dim ImpuestoEsPorcentualNoAbsoluto As New ArrayList
    Dim ValorImpuestoImporteGravado As New ArrayList
    ' Variables totales listado de libro iva ventas
    Dim SujetoTipoImpositiva As New ArrayList
    Dim SujetoIVATotal As New ArrayList
    Dim HayIVASujeto As Boolean = False
    Dim ValorIVA As Double
    Dim SujetoPercTotal As New ArrayList
    Dim HayPercSujeto As Boolean = False
    Dim ValorPerc As Double
    Dim SujetoImpuestoTotal As New ArrayList
    Dim HayImpuestoSujeto As Boolean = False
    Dim ValorImpuesto As Double
    Dim SujetoTotalGravado As New ArrayList
    Dim HayTotalGravadoSujeto As Boolean = False
    'Dim ValorTotalGravado As Double
    Dim SujetoTotalExento As New ArrayList
    Dim HayTotalExentoSujeto As Boolean = False
    'Dim ValorTotalExento As Double

    Dim ValorSubTotal As Double
    Dim ValorTotal As Double

    Try
      If DiaDesdeFecha.Value = Nothing Or DiaHastaFecha.Value = Nothing Or ListaComprobante.Text = "" Or (ChcPagina.Checked And TexPagina.Text = "") Then
        ' Falta dato requerido
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        Cursor = Cursors.WaitCursor
        ' tabla comprobantes de producto según período de fechas y tipo de comprobantes
        ' Establecer que comprobantes van según selección
        CondicionComprobante = ""
        InformacionImpresion = ""
        SujetoTipoImpositiva.Clear()
        SujetoIVATotal.Clear()
        SujetoPercTotal.Clear()
        SujetoImpuestoTotal.Clear()
        SujetoTotalGravado.Clear()
        SujetoTotalExento.Clear()
        For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
          If CondicionComprobante = "" Then
            CondicionComprobante = " AND (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
          Else
            CondicionComprobante += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
          End If
        Next
        CondicionComprobante += ") ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
        ' Abrir tabla
        If EstadoPrograma = Demo Then
          ' Indicar que se mostrar datos modelo
          MessageBox.Show(CmtEstadoDemo, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Fecha >= #10/01/2008# AND Fecha <= #10/31/2008# AND NombreComprobanteProducto = 'Comprobante de producto de prueba venta'")
        Else
          FechaDesde = DiaDesdeFecha.Value
          FechaHasta = DiaHastaFecha.Value
          SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "#" & CondicionComprobante)
        End If
        For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
          If TTblRgt.Rows.Count <> 0 Then
            Dim FTblRgt As DataRow = TTblRgt.Rows(CicloComprobante)
            'If Not FnErrorADONET(Me) Then
            ' Imprimir el comprobante con cliente y sus datos
            Dim CeroPtoVta As New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
            Dim CeroNumero As New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)

            ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
            '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
            If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
              ValorSubTotal = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Subtotal").ToString))
            Else
              ValorSubTotal = -Val(FnFormulaNumeroComaPorPunto(FTblRgt("Subtotal").ToString))
            End If

            InformacionImpresion += FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt("Referencia").ToString & Space(1) & FTblRgt("Letra").ToString & Space(1) & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString & Space(1) & FTblRgt("ClienteProveedor").ToString & Space(44 - FTblRgt("ClienteProveedor").ToString.Length - FTblRgt("NombreCortoImpositiva").ToString.Length) & FTblRgt("NombreCortoImpositiva").ToString & Space(8 - FTblRgt("NombreCortoImpositiva").ToString.Length) & FTblRgt("ValorDocumento1").ToString & Space(15 - FormatNumber(ValorSubTotal, 2).Length) & FormatNumber(ValorSubTotal, 2) & vbCrLf & vbTab
            ' Inicializar impuestos comprobante
            NombreIVA.Clear()
            ValorIVAPorcentaje.Clear()
            ValorIVAImporteGravado.Clear()
            NombrePerc.Clear()
            ValorPercPorcentaje.Clear()
            ValorPercImporteGravado.Clear()
            NombreImpuesto.Clear()
            ValorImpuestoPorcentaje.Clear()
            ImpuestoEsPorcentualNoAbsoluto.Clear()
            ValorImpuestoImporteGravado.Clear()
            ' tabla productos e impuestos de productos y comprobantes

            ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
            'On Error Resume Next

            SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "'")
            If TTblRgt2.Rows.Count <> 0 Then
              Dim FTblRgtCero As DataRow = TTblRgt2.Rows(0)
              ' ATENCION: SI NO TIENE IMPUESTOS ES EXENTO
              ' Si hay error no tiene impuestos
              'If Not CBool(Err.Number) Then

              ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
              'On Error GoTo 0

              SubAbrirTblBDRgt3("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "'")
              For CicloImpuesto = 0 To TTblRgt2.Rows.Count - 1
                Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloImpuesto)
                ' Buscar en cada producto el valor del impuesto si es IVA o percepcion
                ' ATENCION: FALTA PERCEPCION: HECHO
                If FTblRgt2("NombreImpuesto").ToString.Substring(0, 6).ToLower = "i.v.a." Then
                  ' Estamos con un IVA
                  ' Saber porcentajes en productos
                  For CicloProducto = 0 To TTblRgt3.Rows.Count - 1
                    Dim FTblRgt3 As DataRow = TTblRgt3.Rows(CicloProducto)

                    ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                    'On Error Resume Next

                    SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "' AND NombreImpuesto = '" & FTblRgt2("NombreImpuesto").ToString & "' AND NombreProducto = '" & FTblRgt3("NombreProducto").ToString & "'")
                    If TTblRgt4.Rows.Count <> 0 Then
                      Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                      ' Agrupar por valor porcentual de IVA
                      HayIVAPorcentaje = False
                      ' Si el registro existe se toma ese valor, sino el del comprobante
                      'If Not CBool(Err.Number) Then

                      ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                      'On Error GoTo 0

                      ' No hubo error, se toma el producto
                      ' Saber si ya hay un iva con ese porcentaje
                      SubAgregarIvaExistente(NombreIVA, ValorIVAPorcentaje, ValorIVAImporteGravado, FTblRgt3, FTblRgt4, FTblRgt, HayIVAPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayIVAPorcentaje Then
                        ' ATENCION: EL I.V.A. SE TOMA COMO PORCENTUAL
                        NombreIVA.Add(FTblRgt4("NombreImpuesto").ToString)
                        ValorIVAPorcentaje.Add(FTblRgt4("Valor").ToString)
                        ' ATENCION: CALCULO CON DESCUENTO DE PRODUCTO TRAIDO DE IMPRESION CP
                        'CantidadPrecioDescuentoProducto = (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString))) * ((Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1)
                        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
                        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
                        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                          ValorIVAImporteGravado.Add(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        Else
                          ValorIVAImporteGravado.Add(-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        End If
                      End If
                    Else
                      '' Hubo error, se toma el comprobante
                      'Err.Clear()

                      ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                      'On Error GoTo 0

                      ' Saber si ya hay un iva con ese porcentaje
                      SubAgregarIvaExistente(NombreIVA, ValorIVAPorcentaje, ValorIVAImporteGravado, FTblRgt3, FTblRgt2, FTblRgt, HayIVAPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayIVAPorcentaje Then
                        ' ATENCION: EL I.V.A. SE TOMA COMO PORCENTUAL
                        NombreIVA.Add(FTblRgt2("NombreImpuesto").ToString)
                        ValorIVAPorcentaje.Add(FTblRgt2("Valor").ToString)
                        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
                        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
                        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                          ValorIVAImporteGravado.Add(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        Else
                          ValorIVAImporteGravado.Add(-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        End If
                      End If
                    End If
                  Next
                ElseIf FTblRgt2("NombreImpuesto").ToString.Substring(0, 6).ToLower = "percep" Then
                  ' Es una percepción
                  ' Saber porcentajes en productos
                  For CicloProducto = 0 To TTblRgt3.Rows.Count - 1

                    ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                    'On Error Resume Next

                    Dim FTblRgt3 As DataRow = TTblRgt3.Rows(CicloProducto)
                    SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "' AND NombreImpuesto = '" & FTblRgt2("NombreImpuesto").ToString & " AND NombreProducto = '" & FTblRgt3("NombreProducto").ToString & "'")
                    If TTblRgt4.Rows.Count <> 0 Then
                      Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                      ' Agrupar por valor porcentual de percepcion
                      HayPercPorcentaje = False
                      ' Si el registro existe se toma ese valor, sino el del comprobante
                      'If Not CBool(Err.Number) Then

                      ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                      'On Error GoTo 0

                      ' No hubo error, se toma el producto
                      ' Saber si ya hay un percepción con ese porcentaje
                      SubAgregarPercExistente(NombrePerc, ValorPercPorcentaje, ValorPercImporteGravado, FTblRgt3, FTblRgt4, FTblRgt, HayPercPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayPercPorcentaje Then
                        ' ATENCION: LA PERC SE TOMA COMO PORCENTUAL
                        NombrePerc.Add(FTblRgt4("NombreImpuesto").ToString)
                        ValorPercPorcentaje.Add(FTblRgt4("Valor").ToString)
                        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
                        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
                        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                          ValorPercImporteGravado.Add(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        Else
                          ValorPercImporteGravado.Add(-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        End If
                      End If
                    Else
                      '' Hubo error, se toma el comprobante
                      'Err.Clear()

                      ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                      'On Error GoTo 0

                      ' Saber si ya hay un percepción con ese porcentaje
                      SubAgregarPercExistente(NombrePerc, ValorPercPorcentaje, ValorPercImporteGravado, FTblRgt3, FTblRgt2, FTblRgt, HayPercPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayPercPorcentaje Then
                        ' ATENCION: LA PERC SE TOMA COMO PORCENTUAL
                        NombrePerc.Add(FTblRgt2("NombreImpuesto").ToString)
                        ValorPercPorcentaje.Add(FTblRgt2("Valor").ToString)
                        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
                        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
                        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                          ValorPercImporteGravado.Add(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        Else
                          ValorPercImporteGravado.Add(-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        End If
                      End If
                    End If
                  Next
                Else
                  ' Impuestos que no son IVA ni percepcion
                  ' Saber porcentajes en productos
                  For CicloProducto = 0 To TTblRgt3.Rows.Count - 1

                    ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                    'On Error Resume Next

                    Dim FTblRgt3 As DataRow = TTblRgt3.Rows(CicloProducto)
                    SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & FTblRgt("NombreComprobanteProducto").ToString & "' AND PtoVtaComprobante = " & FTblRgt("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt("NumeroComprobante").ToString & " AND ClienteProveedor = '" & FTblRgt("ClienteProveedor").ToString & "' AND NombreImpuesto = '" & FTblRgt2("NombreImpuesto").ToString & " AND NombreProducto = '" & FTblRgt3("NombreProducto").ToString & "'")
                    If TTblRgt4.Rows.Count <> 0 Then
                      Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                      ' Agrupar por valor porcentual de percepcion
                      HayImpuestoPorcentaje = False
                      ' Si el registro existe se toma ese valor, sino el del comprobante
                      'If Not CBool(Err.Number) Then

                      ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                      'On Error GoTo 0

                      ' No hubo error, se toma el producto
                      ' Saber si ya hay un impuesto igual con ese porcentaje
                      SubAgregarImpuestoExistente(NombreImpuesto, ValorImpuestoPorcentaje, ValorImpuestoImporteGravado, FTblRgt3, FTblRgt4, FTblRgt, HayImpuestoPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayImpuestoPorcentaje Then
                        ' ATENCION: PUEDE SER ABSOLUTO O PORCENTUAL: HECHO
                        NombreImpuesto.Add(FTblRgt4("NombreImpuesto").ToString)
                        ValorImpuestoPorcentaje.Add(FTblRgt4("Valor").ToString)
                        ImpuestoEsPorcentualNoAbsoluto.Add(CBool(FTblRgt4("EsPorcentualNoAbsoluto").ToString))
                        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
                        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
                        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                          ValorImpuestoImporteGravado.Add(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        Else
                          ValorImpuestoImporteGravado.Add(-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        End If
                      End If
                    Else
                      '' Hubo error, se toma el comprobante
                      'Err.Clear()

                      ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
                      'On Error GoTo 0

                      SubAgregarImpuestoExistente(NombreImpuesto, ValorImpuestoPorcentaje, ValorImpuestoImporteGravado, FTblRgt3, FTblRgt2, FTblRgt, HayImpuestoPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayImpuestoPorcentaje Then
                        ' ATENCION: PUEDE SER ABSOLUTO O PORCENTUAL: HECHO
                        NombreImpuesto.Add(FTblRgt2("NombreImpuesto").ToString)
                        ValorImpuestoPorcentaje.Add(FTblRgt2("Valor").ToString)
                        ImpuestoEsPorcentualNoAbsoluto.Add(CBool(FTblRgt2("EsPorcentualNoAbsoluto").ToString))
                        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
                        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
                        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                          ValorImpuestoImporteGravado.Add(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        Else
                          ValorImpuestoImporteGravado.Add(-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1))
                        End If
                      End If
                    End If
                  Next
                End If
              Next

              ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
              'On Error GoTo 0

              ' Imprimir impuestos
              ' Imprimir IVA
              ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
              '           EL TOTAL YA VIENE NEGATIVO DE LA SUMA
              For Ciclo = 0 To ValorIVAPorcentaje.Count - 1
                ValorIVA = Val(FnFormulaNumeroComaPorPunto(FormatNumber(ValorIVAImporteGravado(Ciclo), 2))) * Val(FnFormulaNumeroComaPorPunto(FormatNumber(ValorIVAPorcentaje(Ciclo), 2))) / 100
                ' ATENCION: 06/04/2010 SE ELIMINA LOS ESPACIOS AUTOMATICOS DEL TOTAL DE IVA YA QUE NO SON NECESARIOS
                'InformacionImpresion += Space(20) & "Tasa % : " & FormatNumber(ValorIVAPorcentaje(Ciclo), 2) & Space(7 - FormatNumber(ValorIVAPorcentaje(Ciclo), 2).Length) & "Total I.V.A. : " & Space(14 - FormatNumber(ValorIVA, 2).Length) & FormatNumber(ValorIVA, 2) & vbCrLf & vbTab
                InformacionImpresion += Space(20) & "Tasa % : " & FormatNumber(ValorIVAPorcentaje(Ciclo), 2) & Space(7 - FormatNumber(ValorIVAPorcentaje(Ciclo), 2).Length) & "Total I.V.A. : " & FormatNumber(ValorIVA, 2) & vbCrLf & vbTab
                ' Ingresar valor en gran total
                ' Saber si el tipo impositivo del sujeto ya existe
                HayIVASujeto = False
                SubAgregarGranTotalIVAExistente(SujetoTipoImpositiva, SujetoIVATotal, FTblRgt("NombreCortoImpositiva").ToString, ValorIVA, HayIVASujeto)
                ' Saber si fue sumado el iva
                If Not HayIVASujeto Then
                  ' El registro no fue sumado, agregarlo
                  SujetoTipoImpositiva.Add(FTblRgt("NombreCortoImpositiva").ToString)
                  SujetoIVATotal.Add(ValorIVA)
                  SujetoPercTotal.Add(0)
                  SujetoImpuestoTotal.Add(0)
                  SujetoTotalGravado.Add(0)
                  SujetoTotalExento.Add(0)
                End If
              Next
              ' Imprimir percepción
              ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
              '           EL TOTAL YA VIENE NEGATIVO DE LA SUMA
              For Ciclo = 0 To ValorPercPorcentaje.Count - 1
                ValorPerc = Val(FnFormulaNumeroComaPorPunto(FormatNumber(ValorPercImporteGravado(Ciclo), 2))) * Val(FnFormulaNumeroComaPorPunto(FormatNumber(ValorPercPorcentaje(Ciclo), 2))) / 100
                ' ATENCION: 06/04/2010 SE ELIMINA LOS ESPACIOS AUTOMATICOS DEL TOTAL DE LA PERCEPCION YA QUE NO SON NECESARIOS
                'InformacionImpresion += Space(20) & "Tasa % : " & FormatNumber(ValorPercPorcentaje(Ciclo), 2) & Space(7 - FormatNumber(ValorPercPorcentaje(Ciclo), 2).Length) & "Total Perc. : " & Space(7 - FormatNumber(ValorPerc, 2).Length) & FormatNumber(ValorPerc, 2) & vbCrLf & vbTab
                InformacionImpresion += Space(20) & "Tasa % : " & FormatNumber(ValorPercPorcentaje(Ciclo), 2) & Space(7 - FormatNumber(ValorPercPorcentaje(Ciclo), 2).Length) & "Total Perc. : " & FormatNumber(ValorPerc, 2) & vbCrLf & vbTab
                ' Ingresar valor en gran total
                ' Saber si el tipo impositivo del sujeto ya existe
                HayPercSujeto = False
                SubAgregarGranTotalPercExistente(SujetoTipoImpositiva, SujetoPercTotal, FTblRgt("NombreCortoImpositiva").ToString, ValorPerc, HayPercSujeto)
                ' Saber si fue sumado el percepcion
                If Not HayPercSujeto Then
                  ' El registro no fue sumado, agregarlo
                  SujetoTipoImpositiva.Add(FTblRgt("NombreCortoImpositiva").ToString)
                  SujetoIVATotal.Add(0)
                  SujetoPercTotal.Add(ValorPerc)
                  SujetoImpuestoTotal.Add(0)
                  SujetoTotalGravado.Add(0)
                  SujetoTotalExento.Add(0)
                End If
              Next
              ' Imprimir resto de impuestos
              ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
              '           EL TOTAL YA VIENE NEGATIVO DE LA SUMA
              For Ciclo = 0 To ValorImpuestoPorcentaje.Count - 1
                ' ATENCION: PUEDE SER ABSOLUTO O PORCENTUAL: HECHO
                If CBool(ImpuestoEsPorcentualNoAbsoluto(Ciclo).ToString) Then
                  ' Es porcentual
                  ValorImpuesto = Val(FnFormulaNumeroComaPorPunto(FormatNumber(ValorImpuestoImporteGravado(Ciclo), 2))) * Val(FnFormulaNumeroComaPorPunto(FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2))) / 100
                Else
                  ' Es absoluto
                  ValorImpuesto = Val(FnFormulaNumeroComaPorPunto(FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2)))
                End If
                ' ATENCION: 06/04/2010 SE ELIMINA LOS ESPACIOS AUTOMATICOS DEL TOTAL DE IVA YA QUE NO SON NECESARIOS
                'InformacionImpresion += Space(51 - NombreImpuesto(Ciclo).ToString.Length) & "Nombre impuesto : " & NombreImpuesto(Ciclo).ToString & " Tasa % : " & FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2) & Space(7 - FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2).Length) & "Total : " & Space(7 - FormatNumber(ValorImpuesto, 2).Length) & FormatNumber(ValorImpuesto, 2) & vbCrLf & vbTab
                InformacionImpresion += Space(51 - NombreImpuesto(Ciclo).ToString.Length) & "Nombre impuesto : " & NombreImpuesto(Ciclo).ToString & " Tasa % : " & FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2) & Space(7 - FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2).Length) & "Total : " & FormatNumber(ValorImpuesto, 2) & vbCrLf & vbTab
                ' Ingresar valor en gran total
                ' Saber si el tipo impositivo del sujeto ya existe
                HayImpuestoSujeto = False
                SubAgregarGranTotalImpuestoExistente(SujetoTipoImpositiva, SujetoImpuestoTotal, FTblRgt("NombreCortoImpositiva").ToString, ValorImpuesto, HayImpuestoSujeto)
                ' Saber si fue sumado el impuestos
                If Not HayImpuestoSujeto Then
                  ' El registro no fue sumado, agregarlo
                  SujetoTipoImpositiva.Add(FTblRgt("NombreCortoImpositiva").ToString)
                  SujetoIVATotal.Add(0)
                  SujetoPercTotal.Add(0)
                  SujetoImpuestoTotal.Add(ValorImpuesto)
                  SujetoTotalGravado.Add(0)
                  SujetoTotalExento.Add(0)
                End If
              Next
              ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
              '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
              If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                ValorTotal = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
              Else
                ValorTotal = -Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
              End If
              InformacionImpresion += Space(20) & "Total comprobante : " & FormatNumber(ValorTotal, 2) & vbCrLf & vbTab
              ' Ingresar valor en gran total gravado
              HayTotalGravadoSujeto = False
              SubAgregarGranTotalGravadoExistente(SujetoTipoImpositiva, SujetoTotalGravado, FTblRgt("NombreCortoImpositiva").ToString, ValorTotal, HayTotalGravadoSujeto)
              ' Si no existe el sujeto crearlo
              If Not HayTotalGravadoSujeto Then
                ' El registro no fue sumado, agregarlo
                SujetoTipoImpositiva.Add(FTblRgt("NombreCortoImpositiva").ToString)
                SujetoIVATotal.Add(0)
                SujetoPercTotal.Add(0)
                SujetoImpuestoTotal.Add(0)
                SujetoTotalGravado.Add(ValorTotal)
                SujetoTotalExento.Add(0)
              End If
            Else
              '' Comprobante sin impuestos
              'Err.Clear()

              ' ATENCION: 06/04/2010 PARA DETECTAR ERRORES SI COLOCARON ESTOS ON ERROR
              'On Error GoTo 0

              ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
              '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
              If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                ValorTotal = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
              Else
                ValorTotal = -Val(FnFormulaNumeroComaPorPunto(FTblRgt("Total").ToString))
              End If
              InformacionImpresion += Space(20) & "Total comprobante exento : " & FormatNumber(ValorTotal, 2) & vbCrLf & vbTab
              ' Ingresar valor en gran total exento
              HayTotalExentoSujeto = False
              SubAgregarGranTotalExentoExistente(SujetoTipoImpositiva, SujetoTotalExento, FTblRgt("NombreCortoImpositiva").ToString, ValorTotal, HayTotalExentoSujeto)
              ' Si no existe el sujeto crearlo
              If Not HayTotalExentoSujeto Then
                ' El registro no fue sumado, agregarlo
                SujetoTipoImpositiva.Add(FTblRgt("NombreCortoImpositiva").ToString)
                SujetoIVATotal.Add(0)
                SujetoPercTotal.Add(0)
                SujetoImpuestoTotal.Add(0)
                SujetoTotalGravado.Add(0)
                SujetoTotalExento.Add(ValorTotal)
              End If
            End If
          Else
            Continuar = False
          End If
        Next
        ' Imprimir totales del listado
        ' Los gran totales del listado se diferencian por tipo de sujeto facturado
        For Ciclo = 0 To SujetoTipoImpositiva.Count - 1
          ' Imprimir cada uno de los totales por sujeto impositivo
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += "Totales " & SujetoTipoImpositiva(Ciclo).ToString & " I.V.A. : " & FormatNumber(SujetoIVATotal(Ciclo), 2) & " Percepción : " & FormatNumber(SujetoPercTotal(Ciclo), 2) & " Otros impuestos : " & FormatNumber(SujetoImpuestoTotal(Ciclo), 2) & vbCrLf & vbTab
          InformacionImpresion += "Totales " & SujetoTipoImpositiva(Ciclo).ToString & " Total comprobates exento : " & FormatNumber(SujetoTotalExento(Ciclo), 2) & " Total comprobantes gravado : " & FormatNumber(SujetoTotalGravado(Ciclo), 2) & vbCrLf & vbTab
        Next
        ' Configurar si va o no con número de pagina
        If ChcPagina.Checked Then NumeroPaginaLibro = CInt(TexPagina.Text)
        ' Imprimir
        If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
        If Continuar Then
          If ChcPrevisualizar.Checked Then
            ' Previsualización
            Dim ppd As New PrintPreviewDialog
            With ppd
              .Document = PrintDocumento
              .Text = CmtTituloMensaje
              .Icon = New System.Drawing.Icon(Application.StartupPath & "\MundoTec.ico")
              .ShowDialog()
            End With
          Else
            ' Impresión directa
            Dim pd As New PrintDialog
            With pd
              .Document = PrintDocumento
              .AllowSomePages = True
              If .ShowDialog = DialogResult.OK Then PrintDocumento.Print()
            End With
          End If
        End If
        If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
    End Try
  End Sub

  Private Sub SubAgregarIvaExistente(ByRef NombreIVA As ArrayList, ByRef ValorIVAPorcentaje As ArrayList, ByRef ValorIVAImporteGravado As ArrayList, ByVal FTblRgt3 As DataRow, ByVal FTblRgt4 As DataRow, ByVal FTblRgt As DataRow, ByRef HayIVAPorcentaje As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To ValorIVAPorcentaje.Count - 1
      ' Buscamos igualdad de porcentaje
      If Val(ValorIVAPorcentaje(Ciclo)) = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Valor").ToString)) And FTblRgt4("NombreImpuesto").ToString = NombreIVA(Ciclo).ToString Then
        ' Ya hay un valor de IVA con ese porcentaje
        ' Adicionar al total gravado
        HayIVAPorcentaje = True
        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
          ValorIVAImporteGravado(Ciclo) = Val(ValorIVAImporteGravado(Ciclo)) + Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1)
        Else
          ValorIVAImporteGravado(Ciclo) = Val(ValorIVAImporteGravado(Ciclo)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1)
        End If
        Exit For
      End If
    Next
  End Sub

  Private Sub SubAgregarPercExistente(ByRef NombrePerc As ArrayList, ByRef ValorPercPorcentaje As ArrayList, ByRef ValorPercImporteGravado As ArrayList, ByVal FTblRgt3 As DataRow, ByVal FTblRgt4 As DataRow, ByVal FTblRgt As DataRow, ByRef HayPercPorcentaje As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To ValorPercPorcentaje.Count - 1
      ' Buscamos igualdad de porcentaje
      If Val(ValorPercPorcentaje(Ciclo)) = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Valor").ToString)) And FTblRgt4("NombreImpuesto").ToString = NombrePerc(Ciclo).ToString Then
        ' Ya hay un valor de percepción con ese porcentaje
        ' Adicionar al total gravado
        HayPercPorcentaje = True
        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
          ValorPercImporteGravado(Ciclo) = Val(ValorPercImporteGravado(Ciclo)) + Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1)
        Else
          ValorPercImporteGravado(Ciclo) = Val(ValorPercImporteGravado(Ciclo)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1)
        End If
        Exit For
      End If
    Next
  End Sub

  Private Sub SubAgregarImpuestoExistente(ByVal NombreImpuesto As ArrayList, ByRef ValorImpuestoPorcentaje As ArrayList, ByRef ValorImpuestoImporteGravado As ArrayList, ByVal FTblRgt3 As DataRow, ByVal FTblRgt4 As DataRow, ByVal FTblRgt As DataRow, ByRef HayImpuestoPorcentaje As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To ValorImpuestoPorcentaje.Count - 1
      ' Buscamos igualdad de porcentaje y nombre
      If Val(ValorImpuestoPorcentaje(Ciclo)) = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Valor").ToString)) And NombreImpuesto(Ciclo).ToString = FTblRgt4("NombreImpuesto").ToString Then
        ' Ya hay un valor de impuesto con ese nombre y porcentaje
        ' Adicionar al total gravado
        HayImpuestoPorcentaje = True
        ' ATENCION: LAS NOTAS DE DEBITO DE CLIENTE, QUE SON UN DEBITO, DEBEN SER UNA SUMA, Y LAS NOTAS DE CREDITO CLIENTE, QUE SON CREDITOS, RESTA
        '           SI EN CTA CTE ES DEBITO, POSITIVO, SI ES CREDITO, NEGATIVO
        If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
          ValorImpuestoImporteGravado(Ciclo) = Val(ValorImpuestoImporteGravado(Ciclo)) + Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1)
        Else
          ValorImpuestoImporteGravado(Ciclo) = Val(ValorImpuestoImporteGravado(Ciclo)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString)) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt("DescuentoPorcentajeGlobal").ToString)) / 100) + 1)
        End If
        Exit For
      End If
    Next
  End Sub

  Private Sub SubAgregarGranTotalIVAExistente(ByVal SujetoTipoImpositiva As ArrayList, ByRef SujetoIVATotal As ArrayList, ByVal TipoImpositivo As String, ByVal ValorIVA As Double, ByRef HayIVASujeto As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To SujetoTipoImpositiva.Count - 1
      ' Buscamos igualdad de tipo impositivo
      If SujetoTipoImpositiva(Ciclo).ToString = TipoImpositivo Then
        ' Ya hay un tipo mismo impostivo creado
        ' Adicionar al gran total IVA del listado
        HayIVASujeto = True
        SujetoIVATotal(Ciclo) = Val(SujetoIVATotal(Ciclo)) + ValorIVA
        Exit For
      End If
    Next
  End Sub

  Private Sub SubAgregarGranTotalPercExistente(ByVal SujetoTipoImpositiva As ArrayList, ByRef SujetoPercTotal As ArrayList, ByVal TipoImpositivo As String, ByVal ValorPerc As Double, ByRef HayPercSujeto As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To SujetoTipoImpositiva.Count - 1
      ' Buscamos igualdad de tipo impositivo
      If SujetoTipoImpositiva(Ciclo).ToString = TipoImpositivo Then
        ' Ya hay un tipo mismo impostivo creado
        ' Adicionar al gran total IVA del listado
        HayPercSujeto = True
        SujetoPercTotal(Ciclo) = Val(SujetoPercTotal(Ciclo)) + ValorPerc
        Exit For
      End If
    Next
  End Sub

  Private Sub SubAgregarGranTotalImpuestoExistente(ByVal SujetoTipoImpositiva As ArrayList, ByRef SujetoImpuestoTotal As ArrayList, ByVal TipoImpositivo As String, ByVal ValorImpuesto As Double, ByRef HayImpuestoSujeto As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To SujetoTipoImpositiva.Count - 1
      ' Buscamos igualdad de tipo impositivo
      If SujetoTipoImpositiva(Ciclo).ToString = TipoImpositivo Then
        ' Ya hay un tipo mismo impostivo creado
        ' Adicionar al gran total IVA del listado
        HayImpuestoSujeto = True
        SujetoImpuestoTotal(Ciclo) = Val(SujetoImpuestoTotal(Ciclo)) + ValorImpuesto
        Exit For
      End If
    Next
  End Sub

  Private Sub SubAgregarGranTotalGravadoExistente(ByVal SujetoTipoImpositiva As ArrayList, ByRef SujetoTotalGravado As ArrayList, ByVal TipoImpositivo As String, ByVal ValorGravado As Double, ByRef HayTotalGravadoSujeto As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To SujetoTipoImpositiva.Count - 1
      ' Buscamos igualdad de tipo impositivo
      If SujetoTipoImpositiva(Ciclo).ToString = TipoImpositivo Then
        ' Ya hay un tipo mismo impostivo creado
        ' Adicionar al gran total IVA del listado
        HayTotalGravadoSujeto = True
        SujetoTotalGravado(Ciclo) = Val(SujetoTotalGravado(Ciclo)) + ValorGravado
        Exit For
      End If
    Next
  End Sub

  Private Sub SubAgregarGranTotalExentoExistente(ByVal SujetoTipoImpositiva As ArrayList, ByRef SujetoTotalExento As ArrayList, ByVal TipoImpositivo As String, ByVal ValorTotalExento As Double, ByRef HayTotalExentoSujeto As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To SujetoTipoImpositiva.Count - 1
      ' Buscamos igualdad de tipo impositivo
      If SujetoTipoImpositiva(Ciclo).ToString = TipoImpositivo Then
        ' Ya hay un tipo mismo impostivo creado
        ' Adicionar al gran total IVA del listado
        HayTotalExentoSujeto = True
        SujetoTotalExento(Ciclo) = Val(SujetoTotalExento(Ciclo)) + ValorTotalExento
        Exit For
      End If
    Next
  End Sub

  Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
    ' Control de selección de impresión de páginas
    Dim CmtPagina As String
    Static Pagina As Int32
    ' Declare a variable to hold the position of the last printed char. Declare
    ' as static so that subsequent PrintPage events can reference it.
    Static intCurrentChar As Int32
    ' Initialize the font to be used for printing.
    Dim font8 As New Font("Courier New", 8)

    Dim intPrintAreaHeight, intPrintAreaWidth, marginLeft, marginTop As Int32
    Try
      With PrintDocumento.DefaultPageSettings
        .Margins.Left = 35
        .Margins.Right = 5
        .Margins.Top = 70
        ' Initialize local variables that contain the bounds of the printing 
        ' area rectangle.
        intPrintAreaHeight = .PaperSize.Height - .Margins.Top - .Margins.Bottom
        intPrintAreaWidth = .PaperSize.Width - .Margins.Left - .Margins.Right

        ' Initialize local variables to hold margin values that will serve
        ' as the X and Y coordinates for the upper left corner of the printing 
        ' area rectangle.
        marginLeft = .Margins.Left ' X coordinate
        marginTop = .Margins.Top ' Y coordinate
      End With

      ' If the user selected Landscape mode, swap the printing area height 
      ' and width.
      If PrintDocumento.DefaultPageSettings.Landscape Then
        Dim intTemp As Int32
        intTemp = intPrintAreaHeight
        intPrintAreaHeight = intPrintAreaWidth
        intPrintAreaWidth = intTemp
      End If

      ' Calculate the total number of lines in the document based on the height of
      ' the printing area and the height of the font.
      Dim intLineCount As Int32 = CInt(intPrintAreaHeight / Font.Height)
      ' Initialize the rectangle structure that defines the printing area.
      Dim rectPrintingArea As New RectangleF(marginLeft, marginTop, intPrintAreaWidth, intPrintAreaHeight)

      Dim fmt As New StringFormat(StringFormatFlags.LineLimit)
      Dim intLinesFilled, intCharsFitted As Int32

      Do While intCurrentChar < InformacionImpresion.Length

        Pagina += 1

        e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1), font8, _
                           New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
                           intCharsFitted, intLinesFilled)

        If (Pagina >= PrintDocumento.PrinterSettings.FromPage And Pagina <= PrintDocumento.PrinterSettings.ToPage) Or PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then

          ' Imprimir encabezado
          SubAbrirTblBD3("SELECT * FROM VEmpresa")
          SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
          Dim FTbl3 As DataRow = TTbl3.Rows(0)
          Dim FTblGral As DataRow = TTblGral.Rows(0)
          e.Graphics.DrawString(FTbl3("NombreEmpresa").ToString & FTblGral("NombreDocumento").ToString & " : " & FTbl3("ValorDocumento1").ToString & Space(1) & FTbl3("NombreCondicionImpositiva").ToString, font8, Brushes.Black, 40, 30)

          ' Determinar si va numerado o no
          If ChcPagina.Checked Then
            CmtPagina = " Página Nº :" & Str(NumeroPaginaLibro)
          Else
            CmtPagina = ""
          End If
          If EstadoPrograma = Demo Then
            e.Graphics.DrawString("LIBRO de I.V.A. VENTAS - Desde el : 01/01/2008 hasta el : 31/01/2008" & CmtPagina, font8, Brushes.Black, 35, 40)
          Else
            e.Graphics.DrawString("LIBRO de I.V.A. VENTAS - Desde el : " & FormatDateTime(DiaDesdeFecha.Value, DateFormat.ShortDate) & " hasta el : " & FormatDateTime(DiaHastaFecha.Value, DateFormat.ShortDate) & CmtPagina, font8, Brushes.Black, 35, 40)
          End If
          e.Graphics.DrawString(Space(2) & "Fecha      Número comprobante" & Space(10) & "Cliente" & Space(24) & FTblGral("NombreDocumento").ToString & Space(22 - FTblGral("NombreDocumento").ToString.Length) & "Neto gravado", font8, Brushes.Black, 35, 50)

          NumeroPaginaLibro += 1

          ' Print the text to the page.
          e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)

          intCurrentChar += intCharsFitted

          Exit Do

        End If
        intCurrentChar += intCharsFitted

      Loop

      ' HasMorePages tells the printing module whether another PrintPage event
      ' should be fired.
      If PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
        If intCurrentChar < InformacionImpresion.Length Then
          e.HasMorePages = True
        Else
          e.HasMorePages = False
          ' You must explicitly reset intCurrentChar as it is static.
          intCurrentChar = 0
          Pagina = 0
        End If
      Else
        If intCurrentChar < InformacionImpresion.Length And Pagina < PrintDocumento.PrinterSettings.ToPage Then
          e.HasMorePages = True
        Else
          e.HasMorePages = False
          ' You must explicitly reset intCurrentChar as it is static.
          intCurrentChar = 0
          Pagina = 0
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

    Private Sub TexPagina_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPagina.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroEntero(TexPagina, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub LLibroIVAVenta_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(9).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
    End Sub

    Private Sub LLibroIVAVenta_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub BtnCImpresion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCImpresion.Click
        Try
            Dim psd As New PageSetupDialog
            With psd
                .Document = PrintDocumento
                .PageSettings = PrintDocumento.DefaultPageSettings
            End With

            If psd.ShowDialog = DialogResult.OK Then
                PrintDocumento.DefaultPageSettings = psd.PageSettings
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
