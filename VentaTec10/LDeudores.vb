Imports System.Drawing.Printing

Public Class LDeudores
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
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtCliente As System.Windows.Forms.Label
    Friend WithEvents ListaCliente As System.Windows.Forms.ListBox
  Friend WithEvents ChcCliente As System.Windows.Forms.CheckBox
  Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
  Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
  Friend WithEvents EqtComentario As System.Windows.Forms.Label
  Public WithEvents BtnImprimir As System.Windows.Forms.Button
  Friend WithEvents ChcPrevisualizar As System.Windows.Forms.CheckBox
  Friend WithEvents EqtComprobante As System.Windows.Forms.Label
  Friend WithEvents ListaComprobante As System.Windows.Forms.ListBox
  <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.BtnCImpresion = New System.Windows.Forms.Button()
    Me.BtnImprimir = New System.Windows.Forms.Button()
    Me.Imagen1 = New System.Windows.Forms.PictureBox()
    Me.EqtCliente = New System.Windows.Forms.Label()
    Me.ListaCliente = New System.Windows.Forms.ListBox()
    Me.ChcCliente = New System.Windows.Forms.CheckBox()
    Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
    Me.DisComentario = New System.Windows.Forms.GroupBox()
    Me.EqtComentario = New System.Windows.Forms.Label()
    Me.ChcPrevisualizar = New System.Windows.Forms.CheckBox()
    Me.EqtComprobante = New System.Windows.Forms.Label()
    Me.ListaComprobante = New System.Windows.Forms.ListBox()
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.DisComentario.SuspendLayout()
    Me.SuspendLayout()
    '
    'BtnCImpresion
    '
    Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnCImpresion.Location = New System.Drawing.Point(320, 48)
    Me.BtnCImpresion.Name = "BtnCImpresion"
    Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
    Me.BtnCImpresion.TabIndex = 40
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
    Me.BtnImprimir.Location = New System.Drawing.Point(320, 64)
    Me.BtnImprimir.Name = "BtnImprimir"
    Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
    Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
    Me.BtnImprimir.TabIndex = 39
    Me.BtnImprimir.Text = "&Imprimir"
    Me.BtnImprimir.UseVisualStyleBackColor = False
    '
    'Imagen1
    '
    Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
    Me.Imagen1.Location = New System.Drawing.Point(352, 8)
    Me.Imagen1.Name = "Imagen1"
    Me.Imagen1.Size = New System.Drawing.Size(32, 32)
    Me.Imagen1.TabIndex = 42
    Me.Imagen1.TabStop = False
    '
    'EqtCliente
    '
    Me.EqtCliente.AutoSize = True
    Me.EqtCliente.Location = New System.Drawing.Point(24, 168)
    Me.EqtCliente.Name = "EqtCliente"
    Me.EqtCliente.Size = New System.Drawing.Size(183, 13)
    Me.EqtCliente.TabIndex = 37
    Me.EqtCliente.Text = "Selección de clientes solo deudores :"
    '
    'ListaCliente
    '
    Me.ListaCliente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ListaCliente.HorizontalScrollbar = True
    Me.ListaCliente.Location = New System.Drawing.Point(16, 184)
    Me.ListaCliente.Name = "ListaCliente"
    Me.ListaCliente.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
    Me.ListaCliente.Size = New System.Drawing.Size(288, 186)
    Me.ListaCliente.Sorted = True
    Me.ListaCliente.TabIndex = 44
    '
    'ChcCliente
    '
    Me.ChcCliente.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
    Me.ChcCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcCliente.Location = New System.Drawing.Point(24, 376)
    Me.ChcCliente.Name = "ChcCliente"
    Me.ChcCliente.Size = New System.Drawing.Size(272, 16)
    Me.ChcCliente.TabIndex = 45
    Me.ChcCliente.Text = "&Todos los clientes"
    '
    'PrintDocumento
    '
    '
    'DisComentario
    '
    Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.DisComentario.Controls.Add(Me.EqtComentario)
    Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.DisComentario.Location = New System.Drawing.Point(320, 184)
    Me.DisComentario.Name = "DisComentario"
    Me.DisComentario.Size = New System.Drawing.Size(96, 88)
    Me.DisComentario.TabIndex = 155
    Me.DisComentario.TabStop = False
    '
    'EqtComentario
    '
    Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
    Me.EqtComentario.Name = "EqtComentario"
    Me.EqtComentario.Size = New System.Drawing.Size(80, 64)
    Me.EqtComentario.TabIndex = 0
    Me.EqtComentario.Text = "Si no se realiza selección, se consideran todos los datos."
    '
    'ChcPrevisualizar
    '
    Me.ChcPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.ChcPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.ChcPrevisualizar.Location = New System.Drawing.Point(328, 88)
    Me.ChcPrevisualizar.Name = "ChcPrevisualizar"
    Me.ChcPrevisualizar.Size = New System.Drawing.Size(80, 16)
    Me.ChcPrevisualizar.TabIndex = 160
    Me.ChcPrevisualizar.Text = "&Previsualizar"
    '
    'EqtComprobante
    '
    Me.EqtComprobante.AutoSize = True
    Me.EqtComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.EqtComprobante.Location = New System.Drawing.Point(24, 8)
    Me.EqtComprobante.Name = "EqtComprobante"
    Me.EqtComprobante.Size = New System.Drawing.Size(190, 13)
    Me.EqtComprobante.TabIndex = 163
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
    Me.ListaComprobante.TabIndex = 164
    '
    'LDeudores
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(440, 406)
    Me.Controls.Add(Me.ListaComprobante)
    Me.Controls.Add(Me.EqtComprobante)
    Me.Controls.Add(Me.EqtCliente)
    Me.Controls.Add(Me.ChcPrevisualizar)
    Me.Controls.Add(Me.DisComentario)
    Me.Controls.Add(Me.ChcCliente)
    Me.Controls.Add(Me.ListaCliente)
    Me.Controls.Add(Me.BtnCImpresion)
    Me.Controls.Add(Me.BtnImprimir)
    Me.Controls.Add(Me.Imagen1)
    Me.Name = "LDeudores"
    Me.Text = "Listado clientes deudores"
    CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
    Me.DisComentario.ResumeLayout(False)
    Me.ResumeLayout(False)
    Me.PerformLayout()

  End Sub

#End Region

  Dim InformacionImpresion As String

  Private Sub LDeudores_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(0).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub LDeudores_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "MundoTec")
    SubIconImprimir(Imagen1)
  End Sub

  Private Sub LDeudores_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub LDeudores_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try

      If VentaTec.TmrBloqueo.Enabled Then
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Start()
      End If

      SubAbrirTblBD("SELECT * FROM VCliente")
      SubAbrirTblBD2("SELECT * FROM VTipoComprobanteProducto WHERE ConfiguracionDeduccion = 'Cliente' AND Valorizable = True")
      ' combinada de datos
      ListaCliente.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        ' ATENCION: SOLO DEBEN APARECER LOS CLIENTES DEUDORES
        ' Abrimos tabla de cta cte del cliente para saber último saldo
        SubAbrirTblBDRgt4("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & FTbl("NombreCliente").ToString & "' ORDER BY Fecha DESC, Hora DESC")
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
        ' Si el saldo es deudor se ingresa el cliente
        If Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) > 0 Then ListaCliente.Items.Add(FTbl("NombreCliente").ToString)
      Next
      ' combinada comprobante de producto
      ListaComprobante.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        ListaComprobante.Items.Add(FTbl2("NombreComprobanteProducto").ToString)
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

  Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
    Dim Ciclo As Int32
    Dim CicloComprobante As Int32
    Dim Continuar As Boolean = True
    Dim TotalCliente As Double
    Dim ClienteActual As String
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
        ' ATENCION: COMPENSAR SALDOS CLIENTES: HECHO
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtCompensacion
        SubCompensacionSaldoCliente()
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        ' ATENCION: SOBRE COMPENSACION DE SALDOS DE CTAS CTES
        '           SI HAY DEBITOS(NOTAS DE DEBITO) NO COMPENSADOS, NO APARECEN
        '           DE LA MISMA MANERA, SI HAY CREDITOS NO COMPENSADOS, NO APARECEN
        '           PUEDE SUCEDER CUANDO NO HAY FACTURAS A IMPUTAR
        ' RESPUESTA: SE LA INCLUYE EN SubTotalCliente EL SUB SubNoComensado
        'On Error Resume Next
        If ChcCliente.Checked Or ListaCliente.SelectedItems.Count = 0 Then
          ' Selección por control lista con todos los clientes de la lista sin selección
          ' Imprimir proveedores seleccionados
          For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
            CondicionComprobanteLista += ListaComprobante.SelectedItems(CicloComprobante).ToString & Space(2)
          Next
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += "Selección tipos comprobante de producto : " & CondicionComprobanteLista & " Ordenado por : Fecha" & vbCrLf & vbTab
          For Ciclo = 0 To ListaCliente.Items.Count - 1
            ' ATENCION: LOS CLIENTES QUE NO SON DEUDORES NO DEBEN APARECER
            '           APARECEN EN LA LISTA SOLO LOS CLIENTES DEUDORES
            ' Inicializar
            CondicionComprobanteSQL = ""
            ' Establcer que comorobantes van según selección
            For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
              If CondicionComprobanteSQL = "" Then
                CondicionComprobanteSQL = " (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
              Else
                CondicionComprobanteSQL += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
              End If
            Next
            CondicionComprobanteSQL += ") AND ClienteProveedor = '" & ListaCliente.Items.Item(Ciclo).ToString & "' AND TotalAPagar <> 0 ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
            ' Abrir tabla
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE " & CondicionComprobanteSQL)

            ' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
            ' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO 
            ' ATENCION: SI EL CLIENTE ES TOMADO ES DEUDOR
            '           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM
            '           SE HACE GENERADO EL ERROR

            If TTblRgt.Rows.Count > 0 Then
              Dim FTblRgt As DataRow = TTblRgt.Rows(0)
              '' Saber si hubo error
              'If Not CBool(Err.Number) Then
              TotalCliente = 0
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += "Cliente : " & FTblRgt("ClienteProveedor").ToString & vbCrLf & vbTab
              InformacionImpresion += vbCrLf & vbTab
              For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgtB As DataRow = TTblRgt.Rows(CicloComprobante)
                ' datos de impresión
                Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
                Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
                ' ATENCION: DIFERENCIAR SI ES CREDITO O DEBITO: HECHO
                If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                  ' Es débito, se suma
                  InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgtB("Referencia").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(FTblRgtB("Total").ToString, 2).Length) & FormatNumber(FTblRgtB("Total").ToString, 2) & Space(14 - FormatNumber(FTblRgtB("TotalAPagar").ToString, 2).Length) & FormatNumber(FTblRgtB("TotalAPagar").ToString, 2) & vbCrLf & vbTab
                  ' Sumar total
                  TotalCliente += Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                Else
                  ' Es crédito, se resta
                  InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgtB("Referencia").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2) & Space(14 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2) & vbCrLf & vbTab
                  ' Restar total
                  TotalCliente -= Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                End If
                ' Actualizar cliente
                ClienteActual = FTblRgtB("ClienteProveedor").ToString
                ' Imprimir pie cliente en caso necesario
                'On Error GoTo 0
                SubTotalCliente(CicloComprobante, ClienteActual, TotalCliente, FTblRgtB)
                'On Error Resume Next
              Next
            Else

              ' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
              ' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO 
              ' ATENCION: SI EL CLIENTE ES TOMADO ES DEUDOR
              '           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM
              '  CONTROLADO POR TRY:END TRY

              'If Err.Number = 9 Then
              ' El error fue porque no hay registros
              ' El saldo del cliente es deudor sino no se hubiera llegado hasta aca
              ' Tiene que haber SIM que no pudieron ser imputados
              '' Limpiar error
              'Err.Clear()
              ' Inicializar
              TotalCliente = 0
              ' Encabezado cliente
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += "Cliente : " & ListaCliente.Items.Item(Ciclo).ToString & vbCrLf & vbTab
              InformacionImpresion += vbCrLf & vbTab
              ' Actualizar cliente
              ClienteActual = ListaCliente.Items.Item(Ciclo).ToString
              ' Calcular deuda
              'On Error GoTo 0
              SubNoCompensado(ClienteActual, TotalCliente)
              'On Error Resume Next
              ' Imprimir pie cliente en caso necesario
              SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & ClienteActual & "'")
              Dim FTbl As DataRow = TTbl.Rows(0)
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += CmtLDeudores & ClienteActual & " : " & Space(20 - FormatNumber(TotalCliente, 2).Length) & FormatNumber(TotalCliente, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
              InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
              'Else
              '' Hubo error no esperado
              '' Cancelar
              'MessageBox.Show(CmtErrorListadoNoRegistro & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'End If
            End If
          Next
        Else
          ' Selección por control lista con la selección de clientes
          ' Imprimir proveedores seleccionados
          For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
            CondicionComprobanteLista += ListaComprobante.SelectedItems(CicloComprobante).ToString & Space(2)
          Next
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += "Selección tipos comprobante de producto : " & CondicionComprobanteLista & " Ordenado por : Fecha" & vbCrLf & vbTab
          For Ciclo = 0 To ListaCliente.SelectedItems.Count - 1
            ' ATENCION: LOS CLIENTES QUE NO SON DEUDORES NO DEBEN APARECER
            '           APARECEN EN LA LISTA SOLO LOS CLIENTES DEUDORES
            ' Inicializar
            CondicionComprobanteSQL = ""
            ' Establcer que comprobantes van según selección
            For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
              If CondicionComprobanteSQL = "" Then
                CondicionComprobanteSQL = " (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
              Else
                CondicionComprobanteSQL += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
              End If
            Next
            CondicionComprobanteSQL += ") AND ClienteProveedor = '" & ListaCliente.SelectedItems.Item(Ciclo).ToString & "' AND TotalAPagar <> 0 ORDER BY Fecha, PtoVtaComprobante, NumeroComprobante"
            ' Abrir tabla
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE " & CondicionComprobanteSQL)

            ' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
            ' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO 
            ' ATENCION: SI EL CLIENTE ES TOMADO ES DEUDOR
            '           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM
            '           SE HACE GENERADO EL ERROR

            If TTblRgt.Rows.Count > 0 Then
              Dim FTblRgt As DataRow = TTblRgt.Rows(0)
              '' Saber si hubo error
              'If Not CBool(Err.Number) Then
              TotalCliente = 0
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += "Cliente : " & FTblRgt("ClienteProveedor").ToString & vbCrLf & vbTab
              InformacionImpresion += vbCrLf & vbTab
              For CicloComprobante = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgtB As DataRow = TTblRgt.Rows(CicloComprobante)
                ' datos de impresión
                Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobante").ToString.Length)
                Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobante").ToString.Length)
                ' ATENCION: DIFERENCIAR SI ES CREDITO O DEBITO: HECHO
                If FTblRgt("DeduccionCtaCte").ToString = "Debito" Then
                  ' Es débito, se suma
                  InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgtB("Referencia").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(FTblRgtB("Total").ToString, 2).Length) & FormatNumber(FTblRgtB("Total").ToString, 2) & Space(14 - FormatNumber(FTblRgtB("TotalAPagar").ToString, 2).Length) & FormatNumber(FTblRgtB("TotalAPagar").ToString, 2) & vbCrLf & vbTab
                  ' Sumar total
                  TotalCliente += Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                Else
                  ' Es crédito, se resta
                  InformacionImpresion += FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgtB("Referencia").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobante").ToString & Space(20 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("Total").ToString)), 2) & Space(14 - FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2).Length) & FormatNumber(-Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString)), 2) & vbCrLf & vbTab
                  ' Restar total
                  TotalCliente -= Val(FnFormulaNumeroComaPorPunto(FTblRgtB("TotalAPagar").ToString))
                End If
                ' Actualizar cliente
                ClienteActual = FTblRgtB("ClienteProveedor").ToString
                ' Imprimir pie cliente en caso necesario
                'On Error GoTo 0
                SubTotalCliente(CicloComprobante, ClienteActual, TotalCliente, FTblRgtB)
                'On Error Resume Next
              Next
            Else

              ' ATENCION: PUEDE SUCEDER QUE NO HAY COMPROBONATES A PAGAR Y NO ES UN ERROR, YA QUE PUEDE HABER DEBITOS NO COMPENSADOS
              ' ATENCION: VERIFICAR SI TIENE NOTAS DE DEBITO 
              ' ATENCION: SI EL CLIENTE ES TOMADO ES DEUDOR
              '           VERIFICAR QUE NO HAYA REGISTROS EN LOS CP Y TOMAR REGISTROS SIM

              'If Err.Number = 9 Then
              ' El error fue porque no hay registros
              ' El saldo del cliente es deudor sino no se hubiera llegado hasta aca
              ' Tiene que haber SIM que no pudieron ser imputados
              '' Limpiar error
              'Err.Clear()
              ' Inicializar
              TotalCliente = 0
              ' Encabezado cliente
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += "Cliente : " & ListaCliente.SelectedItems.Item(Ciclo).ToString & vbCrLf & vbTab
              InformacionImpresion += vbCrLf & vbTab
              ' Actualizar cliente
              ClienteActual = ListaCliente.SelectedItems.Item(Ciclo).ToString
              ' Calcular deuda
              'On Error GoTo 0
              SubNoCompensado(ClienteActual, TotalCliente)
              'On Error Resume Next
              ' Imprimir pie cliente en caso necesario
              SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & ClienteActual & "'")
              Dim FTbl As DataRow = TTbl.Rows(0)
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += CmtLDeudores & ClienteActual & " : " & Space(20 - FormatNumber(TotalCliente, 2).Length) & FormatNumber(TotalCliente, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
              InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
              'Else
              '' No es error controlado
              'MessageBox.Show(CmtErrorListadoNoRegistro & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'End If
            End If
          Next
        End If
        ' Imprimir en caso de no haber error
        If Continuar Then
          If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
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
          If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
        End If
        'On Error GoTo 0
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
      Continuar = False
    End Try
  End Sub

  Private Sub SubTotalCliente(ByVal Ciclo As Int32, ByVal ClienteActual As String, ByRef TotalCliente As Double, ByVal FTblRgtB As DataRow)
    Try
      'On Error Resume Next
      SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & ClienteActual & "'")
      Dim FTbl As DataRow = TTbl.Rows(0)
      If Ciclo + 1 < TTblRgt.Rows.Count - 1 Then
        ' ATENCION: Esta sentencia puede dar error
        'Dim FTblRgtC As DataRow = TTblRgt.Rows(Ciclo + 1)
        'If CBool(Err.Number) Then
        ' ATENCION: INCLUIR DEBITOS NO COMPENSADOS: HECHO
        'On Error GoTo 0
        SubNoCompensado(ClienteActual, TotalCliente)
        'On Error Resume Next
        InformacionImpresion += LineaImpresion & vbCrLf & vbTab
        InformacionImpresion += CmtLDeudores & FTblRgtB("ClienteProveedor").ToString & " : " & Space(20 - FormatNumber(TotalCliente, 2).Length) & FormatNumber(TotalCliente, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
        InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
      Else
        Dim FTblRgtC As DataRow = TTblRgt.Rows(Ciclo + 1)
        If FTblRgtC("ClienteProveedor").ToString <> FTblRgtB("ClienteProveedor").ToString Then
          ' ATENCION: INCLUIR DEBITOS NO COMPENSADOS: HECHO
          'On Error GoTo 0
          SubNoCompensado(ClienteActual, TotalCliente)
          'On Error Resume Next
          InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          InformacionImpresion += CmtLDeudores & FTblRgtB("ClienteProveedor").ToString & " : " & Space(20 - FormatNumber(TotalCliente, 2).Length) & FormatNumber(TotalCliente, 2) & "  Tel. : " & FTbl("Telefono").ToString & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab & vbCrLf & vbTab
        End If
      End If
      'On Error GoTo 0
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub SubNoCompensado(ByVal ClienteActual As String, ByRef TotalCliente As Double)
    Dim Ciclo As Int32
    Dim ImporteCompensacion As Double
    Try
      ' Obtener débitos no compensados, nota de débitos con total sin imputar
      ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son débito(Nota de débito) del cliente actual que no fueron compensados ordenado por fecha
      SubAbrirTblBDRgt4("SELECT * FROM VCtaCteCliente WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Debito > 0 AND Debito > ImporteImputadoSIM AND NombreClienteDineroProducto = '" & ClienteActual & "' ORDER BY Fecha, Hora")
      For Ciclo = 0 To TTblRgt4.Rows.Count - 1
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(Ciclo)
        ' Calcular importe deuda
        ImporteCompensacion = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Debito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt4("ImporteImputadoSIM").ToString))
        ' datos de impresión
        Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt4("PtoVtaComprobanteDineroProducto").ToString.Length)
        Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt4("NumeroComprobanteDineroProducto").ToString.Length)
        InformacionImpresion += FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt4("ReferenciaDineroProducto").ToString & Space(1) & CeroPtoVta & FTblRgt4("PtoVtaComprobanteDineroProducto").ToString & Guion & CeroNumero & FTblRgt4("NumeroComprobanteDineroProducto").ToString & Space(34 - FormatNumber(ImporteCompensacion, 2).Length) & FormatNumber(ImporteCompensacion, 2) & vbCrLf & vbTab
        ' Acumular importe total cliente
        TotalCliente += ImporteCompensacion
      Next
      ' Obtener creditos no compensados, recibos y notas de crédito con total sin imputar
      ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son crédito(Recibos, Nota crédito), del mismo cliente
      SubAbrirTblBDRgt4("SELECT * FROM VCtaCteCliente WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Credito > 0 AND NombreClienteDineroProducto = '" & ClienteActual & "' AND Credito > ImporteImputadoSIM ORDER BY Fecha, Hora")
      For Ciclo = 0 To TTblRgt4.Rows.Count - 1
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(Ciclo)
        ' Calcular importe deuda
        ImporteCompensacion = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("Credito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt4("ImporteImputadoSIM").ToString))
        ' datos de impresión
        Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt4("PtoVtaComprobanteDineroProducto").ToString.Length)
        Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt4("NumeroComprobanteDineroProducto").ToString.Length)
        InformacionImpresion += FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt4("ReferenciaDineroProducto").ToString & Space(1) & CeroPtoVta & FTblRgt4("PtoVtaComprobanteDineroProducto").ToString & Guion & CeroNumero & FTblRgt4("NumeroComprobanteDineroProducto").ToString & Space(34 - FormatNumber(-ImporteCompensacion, 2).Length) & FormatNumber(-ImporteCompensacion, 2) & vbCrLf & vbTab
        ' Acumular importe total cliente
        TotalCliente -= ImporteCompensacion
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnImprimir_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
  End Sub

  Private Sub ChcCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChcCliente.CheckedChanged
    'If CheckCliente.Checked Then
    'ListaCliente.Enabled = False
    'Else
    'ListaCliente.Enabled = True
    'End If
    ListaCliente.Enabled = Not ChcCliente.Checked
  End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32
        Static intCurrentChar As Int32
        Dim font8 As New Font("Courier New", 8)
        Dim font25 As New Font("Times New Roman", 25, FontStyle.Bold)
        Dim intPrintAreaHeight, intPrintAreaWidth, marginLeft, marginTop As Int32

        Try
            With PrintDocumento.DefaultPageSettings
                .Margins.Left = 35
                .Margins.Right = 5
                .Margins.Top = 170
                intPrintAreaHeight = .PaperSize.Height - .Margins.Top - .Margins.Bottom
                intPrintAreaWidth = .PaperSize.Width - .Margins.Left - .Margins.Right

                marginLeft = .Margins.Left ' X coordinate
                marginTop = .Margins.Top ' Y coordinate
            End With

            If PrintDocumento.DefaultPageSettings.Landscape Then
                Dim intTemp As Int32
                intTemp = intPrintAreaHeight
                intPrintAreaHeight = intPrintAreaWidth
                intPrintAreaWidth = intTemp
            End If

            Dim intLineCount As Int32 = CInt(intPrintAreaHeight / Font.Height)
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
                    e.Graphics.DrawString("Listado de clientes deudores", font25, Brushes.Blue, 215, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString & Space(40) & "Página : " & Pagina, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString("     Fecha       Número              Total comp.   Total Deudor", font8, Brushes.Black, 35, 135)
                    ' Print the text to the page.
                    e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)

                    ' ATENCION: ESTO SE REPITE PORQUE NO SE EJECUTA DESPUES DEL EXIT DO
                    intCurrentChar += intCharsFitted

                    Exit Do

                End If
                intCurrentChar += intCharsFitted

            Loop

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
