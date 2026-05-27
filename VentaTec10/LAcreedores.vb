Imports System.Drawing.Printing

Public Class LAcreedores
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
    Friend WithEvents CheckProveedor As System.Windows.Forms.CheckBox
    Friend WithEvents ListaProveedor As System.Windows.Forms.ListBox
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Public WithEvents BtnImprimir As System.Windows.Forms.Button
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents ListaComprobante As System.Windows.Forms.ListBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CheckProveedor = New System.Windows.Forms.CheckBox
        Me.ListaProveedor = New System.Windows.Forms.ListBox
        Me.BtnCImpresion = New System.Windows.Forms.Button
        Me.BtnImprimir = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtProveedor = New System.Windows.Forms.Label
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox
        Me.EqtComprobante = New System.Windows.Forms.Label
        Me.ListaComprobante = New System.Windows.Forms.ListBox
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'CheckProveedor
        '
        Me.CheckProveedor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CheckProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckProveedor.Location = New System.Drawing.Point(24, 344)
        Me.CheckProveedor.Name = "CheckProveedor"
        Me.CheckProveedor.Size = New System.Drawing.Size(280, 16)
        Me.CheckProveedor.TabIndex = 53
        Me.CheckProveedor.Text = "&Todos los proveedores"
        '
        'ListaProveedor
        '
        Me.ListaProveedor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaProveedor.HorizontalScrollbar = True
        Me.ListaProveedor.Location = New System.Drawing.Point(16, 184)
        Me.ListaProveedor.Name = "ListaProveedor"
        Me.ListaProveedor.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaProveedor.Size = New System.Drawing.Size(288, 147)
        Me.ListaProveedor.Sorted = True
        Me.ListaProveedor.TabIndex = 52
        '
        'BtnCImpresion
        '
        Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCImpresion.Location = New System.Drawing.Point(320, 48)
        Me.BtnCImpresion.Name = "BtnCImpresion"
        Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
        Me.BtnCImpresion.TabIndex = 48
        Me.BtnCImpresion.Text = "Config. Imp."
        '
        'BtnImprimir
        '
        Me.BtnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnImprimir.BackColor = System.Drawing.SystemColors.Control
        Me.BtnImprimir.Cursor = Cursors.Default
        Me.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnImprimir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnImprimir.Location = New System.Drawing.Point(320, 64)
        Me.BtnImprimir.Name = "BtnImprimir"
        Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
        Me.BtnImprimir.TabIndex = 47
        Me.BtnImprimir.Text = "&Imprimir"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(352, 8)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 50
        Me.Imagen1.TabStop = False
        '
        'EqtProveedor
        '
        Me.EqtProveedor.AutoSize = True
        Me.EqtProveedor.Location = New System.Drawing.Point(24, 168)
        Me.EqtProveedor.Name = "EqtProveedor"
        Me.EqtProveedor.Size = New System.Drawing.Size(225, 16)
        Me.EqtProveedor.TabIndex = 46
        Me.EqtProveedor.Text = "Selección de proveedores solo acreedores :"
        '
        'PrintDocumento
        '
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(320, 176)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(104, 80)
        Me.DisComentario.TabIndex = 155
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(88, 56)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Si no se realiza selección, se consideran todos los datos."
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(328, 88)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(80, 16)
        Me.CheckPrevisualizar.TabIndex = 160
        Me.CheckPrevisualizar.Text = "&Previsualizar"
        '
        'EqtComprobante
        '
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtComprobante.Location = New System.Drawing.Point(24, 8)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(197, 16)
        Me.EqtComprobante.TabIndex = 161
        Me.EqtComprobante.Text = "Selección comprobantes de producto :"
        '
        'ListaComprobante
        '
        Me.ListaComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaComprobante.HorizontalScrollbar = True
        Me.ListaComprobante.Location = New System.Drawing.Point(16, 24)
        Me.ListaComprobante.Name = "ListaComprobante"
        Me.ListaComprobante.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaComprobante.Size = New System.Drawing.Size(288, 134)
        Me.ListaComprobante.Sorted = True
        Me.ListaComprobante.TabIndex = 165
        '
        'LAcreedores
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(440, 374)
        Me.Controls.Add(Me.ListaComprobante)
        Me.Controls.Add(Me.EqtComprobante)
        Me.Controls.Add(Me.CheckPrevisualizar)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.CheckProveedor)
        Me.Controls.Add(Me.ListaProveedor)
        Me.Controls.Add(Me.BtnCImpresion)
        Me.Controls.Add(Me.BtnImprimir)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.EqtProveedor)
        Me.Name = "LAcreedores"
        Me.Text = "Listado proveedores acreedores"
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim InformacionImpresion As String

    Private Sub LAcreedores_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "$1579")
        SubIconImprimir(Imagen1)
    End Sub

    Private Sub LAcreedores_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
        Dim Ciclo As Int32
        Dim CicloComprobante As Int32
        Dim ProveedorActual As String
        Dim TotalProveedor As Double
        Dim CondicionComprobanteSQL As String
        Dim CondicionComprobanteLista As String
        Try
            If ListaComprobante.Text = "" Then
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                InformacionImpresion = ""
                'CondicionComprobanteSQL = ""
                CondicionComprobanteLista = ""
                Cursor = Cursors.Default
                ' ATENCION: COMPENSAR SALDOS PROVEEDORES: HECHO
                CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtCompensacion
                SubCompensacionSaldoProveedor()
                CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
                If CheckProveedor.Checked Or ListaProveedor.SelectedItems.Count = 0 Then
                    ' Selección por control lista con todos los proveedores de la lista
                    ' Imprimir proveedores seleccionados
                    For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
                        CondicionComprobanteLista += ListaComprobante.SelectedItems(CicloComprobante).ToString & Space(2)
                    Next
                    InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                    InformacionImpresion += "Tipo comprobante de producto : " & CondicionComprobanteLista & vbCrLf & vbTab
                    InformacionImpresion += "Ordenado por : Fecha" & vbCrLf & vbTab
                    For Ciclo = 0 To ListaProveedor.Items.Count - 1
                        ' Inicializar
                        CondicionComprobanteSQL = ""
                        ' Establecer que comprobantes van según selección
                        For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
                            If CondicionComprobanteSQL = "" Then
                                CondicionComprobanteSQL = " (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
                            Else
                                CondicionComprobanteSQL += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
                            End If
                        Next
                        CondicionComprobanteSQL += ") AND ClienteProveedor = '" & ListaProveedor.Items.Item(Ciclo).ToString & "' AND TotalAPagar <> 0 ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
                        ' Abrir tabla
                        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE " & CondicionComprobanteSQL)
                        'Dim FTblRgt As DataRow = TTblRgt.Rows(0)

                        ' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR POR CLIENTE VENTATEC Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
                        ' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO DEL PROVEEDOR
                        ' ATENCION: SI EL PROVEEDOR ES TOMADO ES ACREEDOR
                        '           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM
                        '           SE HACE GENERADO EL ERROR

                        If TTblRgt.Rows.Count = 0 Then
                            ' El error fue porque no hay registros
                            ' El saldo del cliente es deudor sino no se hubiera llegado hasta aca
                            ' Tiene que haber SIM que no pudieron ser imputados
                            '' Limpiar error
                            'Err.Clear()
                            ' Inicializar
                            TotalProveedor = 0
                            ' Encabezado cliente
                            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            InformacionImpresion += "Proveedor : " & ListaProveedor.Items.Item(Ciclo).ToString & vbCrLf & vbTab
                            InformacionImpresion += vbCrLf & vbTab
                            ' Actualizar cliente
                            ProveedorActual = ListaProveedor.Items.Item(Ciclo).ToString
                            ' Calcular deuda
                            SubNoCompensado(ProveedorActual, TotalProveedor)
                            ' Imprimir pie cliente en caso necesario
                            SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & ProveedorActual & "'")
                            Dim FTbl As DataRow = TTbl.Rows(0)
                            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            InformacionImpresion += "Total Acreedor proveedor " & ProveedorActual & " : " & Space(20 - FormatNumber(TotalProveedor, 2).Length) & FormatNumber(TotalProveedor, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
                            InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
                        Else
                            'If Not CBool(Err.Number) Then
                            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                            TotalProveedor = 0
                            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            InformacionImpresion += "Proveedor : " & FTblRgt("ClienteProveedor").ToString & vbCrLf & vbTab
                            InformacionImpresion += vbCrLf & vbTab
                            For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                                Dim FTblRgtB As DataRow = TTblRgt.Rows(CicloComprobante)
                                ' datos de impresión
                                Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
                                Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
                                If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                                    ' Es débito, sumar
                                    InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(FTblRgtB("Total").ToString, 2).Length) & FormatNumber(FTblRgtB("Total").ToString, 2) & Space(14 - FormatNumber(FTblRgtB("TotalAPagar").ToString, 2).Length) & FormatNumber(FTblRgtB("TotalAPagar").ToString, 2) & vbCrLf & vbTab
                                    ' Sumar total
                                    TotalProveedor += Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                                Else
                                    ' Es crédito, restar
                                    InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2) & Space(14 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2) & vbCrLf & vbTab
                                    ' Sumar total
                                    TotalProveedor -= Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                                End If
                                ' Actualizar Proveedor
                                ProveedorActual = FTblRgtB("ClienteProveedor").ToString
                                ' Imprimir pie proveedor en caso necesario
                                SubTotalProveedor(CicloComprobante, ProveedorActual, TotalProveedor, FTblRgtB)
                            Next
                        End If

                        'Else
                        '' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR POR CLIENTE VENTATEC Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
                        '' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO DEL PROVEEDOR
                        '' ATENCION: SI EL PROVEEDOR ES TOMADO ES ACREEDOR
                        ''           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM

                        'If Err.Number = 9 Then
                        '' El error fue porque no hay registros
                        '' El saldo del cliente es deudor sino no se hubiera llegado hasta aca
                        '' Tiene que haber SIM que no pudieron ser imputados
                        '' Limpiar error
                        'Err.Clear()
                        '' Inicializar
                        'TotalProveedor = 0
                        '' Encabezado cliente
                        'InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                        'InformacionImpresion += "Proveedor : " & ListaProveedor.Items.Item(Ciclo).ToString & vbCrLf & vbTab
                        'InformacionImpresion += vbCrLf & vbTab
                        '' Actualizar cliente
                        'ProveedorActual = ListaProveedor.Items.Item(Ciclo).ToString
                        '' Calcular deuda
                        'SubNoCompensado(ProveedorActual, TotalProveedor)
                        '' Imprimir pie cliente en caso necesario
                        'SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & ProveedorActual & "'")
                        'Dim FTbl As DataRow = TTbl.Rows(0)
                        'InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                        'InformacionImpresion += "Total Acreedor proveedor " & ProveedorActual & " : " & Space(20 - FormatNumber(TotalProveedor, 2).Length) & FormatNumber(TotalProveedor, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
                        'InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
                        'Else
                        'MessageBox.Show(CmtErrorListadoNoRegistro & Err.Description, _
                        '                                       CmtTituloMensaje, _
                        '                                       MessageBoxButtons.OK, MessageBoxIcon.Error)
                        'Continuar = False
                        'End If
                        'End If
                    Next
                Else
                    ' Selección por control lista con la selección de proveedores
                    ' Imprimir proveedores seleccionados
                    For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
                        CondicionComprobanteLista += ListaComprobante.SelectedItems(CicloComprobante).ToString & Space(2)
                    Next
                    InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                    InformacionImpresion += "Tipo comprobante de producto : " & CondicionComprobanteLista & vbCrLf & vbTab
                    InformacionImpresion += "Ordenado por : Fecha" & vbCrLf & vbTab
                    For Ciclo = 0 To ListaProveedor.SelectedItems.Count - 1
                        ' Inicializar
                        CondicionComprobanteSQL = ""
                        ' Establcer que comorobantes van selgún selección
                        For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
                            If CondicionComprobanteSQL = "" Then
                                CondicionComprobanteSQL = " (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
                            Else
                                CondicionComprobanteSQL += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
                            End If
                        Next
                        CondicionComprobanteSQL += ") AND ClienteProveedor = '" & ListaProveedor.SelectedItems.Item(Ciclo).ToString & "' AND TotalAPagar <> 0 ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
                        ' Abrir tabla
                        SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE " & CondicionComprobanteSQL)

                        ' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR POR CLIENTE VENTATEC Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
                        ' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO DEL PROVEEDOR
                        ' ATENCION: SI EL PROVEEDOR ES TOMADO ES ACREEDOR
                        '           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM
                        '           SE HACE GENERADO EL ERROR

                        'Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                        ' Saber si hubo error
                        If TTblRgt.Rows.Count = 0 Then
                            ' El error fue porque no hay registros
                            ' El saldo del cliente es deudor sino no se hubiera llegado hasta aca
                            ' Tiene que haber SIM que no pudieron ser imputados
                            '' Limpiar error
                            'Err.Clear()
                            ' Inicializar
                            TotalProveedor = 0
                            ' Encabezado cliente
                            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            InformacionImpresion += "Proveedor : " & ListaProveedor.SelectedItems.Item(Ciclo).ToString & vbCrLf & vbTab
                            InformacionImpresion += vbCrLf & vbTab
                            ' Actualizar cliente
                            ProveedorActual = ListaProveedor.SelectedItems.Item(Ciclo).ToString
                            ' Calcular deuda
                            SubNoCompensado(ProveedorActual, TotalProveedor)
                            ' Imprimir pie cliente en caso necesario
                            SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & ProveedorActual & "'")
                            Dim FTbl As DataRow = TTbl.Rows(0)
                            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            InformacionImpresion += "Total Acreedor proveedor " & ProveedorActual & " : " & Space(20 - FormatNumber(TotalProveedor, 2).Length) & FormatNumber(TotalProveedor, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
                            InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
                        Else
                            'If Not CBool(Err.Number) Then
                            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                            TotalProveedor = 0
                            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            InformacionImpresion += "Proveedor : " & FTblRgt("ClienteProveedor").ToString & vbCrLf & vbTab
                            InformacionImpresion += vbCrLf & vbTab
                            For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                                Dim FTblRgtB As DataRow = TTblRgt.Rows(CicloComprobante)
                                ' datos de impresión
                                Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
                                Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
                                If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                                    ' Es débito, sumar
                                    InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(FTblRgtB("Total").ToString, 2).Length) & FormatNumber(FTblRgtB("Total").ToString, 2) & Space(14 - FormatNumber(FTblRgtB("TotalAPagar").ToString, 2).Length) & FormatNumber(FTblRgtB("TotalAPagar").ToString, 2) & vbCrLf & vbTab
                                    ' Sumar total
                                    TotalProveedor += Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                                Else
                                    ' Es crédito, restar
                                    InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2) & Space(14 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2) & vbCrLf & vbTab
                                    ' Sumar total
                                    TotalProveedor -= Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                                End If
                                ' Actualizar Proveedor
                                ProveedorActual = FTblRgtB("ClienteProveedor").ToString
                                ' Imprimir pie proveedor en caso necesario
                                SubTotalProveedor(CicloComprobante, ProveedorActual, TotalProveedor, FTblRgtB)
                            Next
                            'Else

                            '' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR POR CLIENTE VENTATEC Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
                            '' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO DEL PROVEEDOR
                            '' ATENCION: SI EL PROVEEDOR ES TOMADO ES ACREEDOR
                            ''           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM

                            'If Err.Number = 9 Then
                            '' El error fue porque no hay registros
                            '' El saldo del cliente es deudor sino no se hubiera llegado hasta aca
                            '' Tiene que haber SIM que no pudieron ser imputados
                            '' Limpiar error
                            'Err.Clear()
                            '' Inicializar
                            'TotalProveedor = 0
                            '' Encabezado cliente
                            'InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            'InformacionImpresion += "Proveedor : " & ListaProveedor.SelectedItems.Item(Ciclo).ToString & vbCrLf & vbTab
                            'InformacionImpresion += vbCrLf & vbTab
                            '' Actualizar cliente
                            'ProveedorActual = ListaProveedor.SelectedItems.Item(Ciclo).ToString
                            '' Calcular deuda
                            'SubNoCompensado(ProveedorActual, TotalProveedor)
                            '' Imprimir pie cliente en caso necesario
                            'SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & ProveedorActual & "'")
                            'Dim FTbl As DataRow = TTbl.Rows(0)
                            'InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                            'InformacionImpresion += "Total Acreedor proveedor " & ProveedorActual & " : " & Space(20 - FormatNumber(TotalProveedor, 2).Length) & FormatNumber(TotalProveedor, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
                            'InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
                            'Else
                            '' Error no controlado
                            'MessageBox.Show(CmtErrorListadoNoRegistro & Err.Description, _
                            '                                   CmtTituloMensaje, _
                            '                                   MessageBoxButtons.OK, MessageBoxIcon.Error)
                            'Continuar = False
                            'End If
                        End If
                    Next
                End If
                ' Realizar la impresion
                If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
                If CheckPrevisualizar.Checked Then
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
                If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
        End Try
    End Sub

    Private Sub SubTotalProveedor(ByVal Ciclo As Int32, ByVal ProveedorActual As String, ByVal TotalProveedor As Double, ByVal FTblRgtB As DataRow)
        Try
            'On Error Resume Next
            SubAbrirTblBD("SELECT * FROM VProveedor WHERE NombreProveedor = '" & ProveedorActual & "'")
            Dim FTbl As DataRow = TTbl.Rows(0)
            ' ATENCION: Esta sentencia puede dar error
            Dim FTblRgtC As DataRow = TTblRgt.Rows(Ciclo + 1)
            If Ciclo + 1 < TTblRgt.Rows.Count - 1 Then
                'If CBool(Err.Number) Then
                ' ATENCION: INCLUIR DEBITOS NO COMPENSADOS: HECHO
                'On Error GoTo 0
                SubNoCompensado(ProveedorActual, TotalProveedor)
                'On Error Resume Next
                InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                InformacionImpresion += "Total Acreedor proveedor " & FTblRgtB("ClienteProveedor").ToString & " : " & Space(20 - FormatNumber(TotalProveedor, 2).Length) & FormatNumber(TotalProveedor, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
                InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
            Else
                If FTblRgtC("ClienteProveedor").ToString <> FTblRgtB("ClienteProveedor").ToString Then
                    ' ATENCION: INCLUIR DEBITOS NO COMPENSADOS: HECHO
                    'On Error GoTo 0
                    SubNoCompensado(ProveedorActual, TotalProveedor)
                    'On Error Resume Next
                    InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                    InformacionImpresion += "Total Acreedor proveedor " & FTblRgtB("ClienteProveedor").ToString & " : " & Space(20 - FormatNumber(TotalProveedor, 2).Length) & FormatNumber(TotalProveedor, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
                    InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
                End If
            End If
            'On Error GoTo 0
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubNoCompensado(ByVal ProveedorActual As String, ByRef TotalProveedor As Double)
        Dim Ciclo As Int32
        Dim ImporteCompensacion As Double
        Try
            ' Obtener créditos no compensados, nota de débitos de proveedor con total sin imputar
            ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son crédito(Nota de débito) ordenado por proveedor
            SubAbrirTblBDRgt4("SELECT * FROM VCtaCteProveedor WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Credito > 0 AND Credito > ImporteImputadoSIM AND NombreProveedorDineroProducto = '" & ProveedorActual & "' ORDER BY Fecha, Hora")
            For Ciclo = 0 To TTblRgt4.Rows.Count - 1
                Dim FTblRgt4 As DataRow = TTblRgt4.Rows(Ciclo)
                ' Calcular importe deuda
                ImporteCompensacion = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Credito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt4("ImporteImputadoSIM").ToString))
                ' datos de impresión
                Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt4("PtoVtaComprobanteDineroProducto").ToString.Length)
                Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt4("NumeroComprobanteDineroProducto").ToString.Length)
                InformacionImpresion += FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt4("ReferenciaDineroProducto").ToString & Space(1) & CeroPtoVta & FTblRgt4("PtoVtaComprobanteDineroProducto").ToString & Guion & CeroNumero & FTblRgt4("NumeroComprobanteDineroProducto").ToString & Space(34 - FormatNumber(-ImporteCompensacion, 2).Length) & FormatNumber(-ImporteCompensacion, 2) & vbCrLf & vbTab
                ' Acumular importe total cliente
                TotalProveedor -= ImporteCompensacion
            Next
            ' Obtener débitos no compensados, recibos y notas de crédito de proveedor con total sin imputar
            ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son débito(Orden de pago, Nota crédito), del mismo proveedor
            ' ATENCION: FALTA COLOCAR LA CONDICION DE QUE FUE USADO PARA COMPENSAR, CREAR LA NUEVA VARIABLE: HECHO
            SubAbrirTblBDRgt4("SELECT * FROM VCtaCteProveedor WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Debito > 0 AND NombreProveedorDineroProducto = '" & ProveedorActual & "' AND Debito > ImporteImputadoSIM ORDER BY Fecha, Hora")
            For Ciclo = 0 To TTblRgt4.Rows.Count - 1
                Dim FTblRgt4 As DataRow = TTblRgt4.Rows(Ciclo)
                ' Calcular importe deuda
                ImporteCompensacion = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Debito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt4("ImporteImputadoSIM").ToString))
                ' datos de impresión
                Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt4("PtoVtaComprobanteDineroProducto").ToString.Length)
                Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt4("NumeroComprobanteDineroProducto").ToString.Length)
                InformacionImpresion += FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt4("ReferenciaDineroProducto").ToString & Space(1) & CeroPtoVta & FTblRgt4("PtoVtaComprobanteDineroProducto").ToString & Guion & CeroNumero & FTblRgt4("NumeroComprobanteDineroProducto").ToString & Space(34 - FormatNumber(ImporteCompensacion, 2).Length) & FormatNumber(ImporteCompensacion, 2) & vbCrLf & vbTab
                ' Acumular importe total cliente
                TotalProveedor += ImporteCompensacion
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
    End Sub

    Private Sub LAcreedores_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(3).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

  Private Sub ChcProveedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckProveedor.CheckedChanged
    'If CheckProveedor.Checked Then
    'ListaProveedor.Enabled = False
    'Else
    'ListaProveedor.Enabled = True
    'End If
    ListaProveedor.Enabled = Not CheckProveedor.Checked
  End Sub

    Private Sub LAcreedores_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VProveedor")
            SubAbrirTblBD2("SELECT * FROM VTipoComprobanteProducto WHERE ConfiguracionDeduccion = 'Proveedor' AND Valorizable = True")
            ' combinada proveedor
            ListaProveedor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                ' ATENCION: SOLO COLOCAR LOS PROVEEDORES QUE SON ACREEDORES
                ' Abrimos tabla de cta cte del proveedor para saber último saldo
                SubAbrirTblBDRgt4("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & FTbl("NombreProveedor").ToString & "' ORDER BY Fecha DESC, Hora DESC")
                Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                ' Si el saldo es acreedor se ingresa el proveedor
                If Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) < 0 And Not (FTbl("NombreProveedor").ToString = SinProveedor Or FTbl("NombreProveedor").ToString = UsualmenteProducido) Then ListaProveedor.Items.Add(FTbl("NombreProveedor").ToString)
            Next
            ' combinada comprobante de producto
            ListaComprobante.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                ListaComprobante.Items.Add(FTbl2("NombreComprobanteProducto").ToString)
            Next
            ' Seleccionar los comprobates de producto factura por defecto
            For Ciclo = 0 To ListaComprobante.Items.Count - 1
                If ListaComprobante.Items(Ciclo).ToString.ToLower.LastIndexOf("proveedor") <> -1 Then ListaComprobante.SetSelected(Ciclo, True)
                If EstadoPrograma = Demo Then
                    If ListaComprobante.Items(Ciclo).ToString.ToLower.LastIndexOf("compra") <> -1 Then ListaComprobante.SetSelected(Ciclo, True)
                End If
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32
        ' Declare a variable to hold the position of the last printed char. Declare
        ' as static so that subsequent PrintPage events can reference it.
        Static intCurrentChar As Int32
        ' Initialize the font to be used for printing.
        Dim font8 As New Font("Courier New", 8)
        Dim font25 As New Font("Times New Roman", 25, FontStyle.Bold)
        Dim intPrintAreaHeight, intPrintAreaWidth, marginLeft, marginTop As Int32

        Try
            With PrintDocumento.DefaultPageSettings
                .Margins.Left = 35
                .Margins.Right = 5
                .Margins.Top = 170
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
                    'SueldoTec.DefInstance.Cursor =Cursors.WaitCursor
                    SubAbrirTblBD3("SELECT * FROM VEmpresa")
                    Dim FTbl3 As DataRow = TTbl3.Rows(0)
                    e.Graphics.DrawString("Listado de acreedores", font25, Brushes.Blue, 215, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString("     Fecha       Número              Total comp.   Total Acreed.", font8, Brushes.Black, 35, 135)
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

End Class
