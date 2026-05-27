Public Class ICDValorCartera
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
        Me.TblValorCartera.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents EqtValorCartera As System.Windows.Forms.Label
    Public WithEvents BtnEgreso As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents TblValorCartera As System.Windows.Forms.ListView
    Friend WithEvents EqtValorExtraido As System.Windows.Forms.Label
    Friend WithEvents TblValorExtraido As System.Windows.Forms.ListView
    Friend WithEvents EqtNumeroValor As System.Windows.Forms.Label
    Friend WithEvents TexNumeroValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporteValor As System.Windows.Forms.Label
    Friend WithEvents TexImporteValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtFechaPagoValor As System.Windows.Forms.Label
    Friend WithEvents TexFechaPagoValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporteFaltante As System.Windows.Forms.Label
    Friend WithEvents TexImporteFaltante As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.TblValorCartera = New System.Windows.Forms.ListView
        Me.EqtValorCartera = New System.Windows.Forms.Label
        Me.BtnEgreso = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtValorExtraido = New System.Windows.Forms.Label
        Me.TblValorExtraido = New System.Windows.Forms.ListView
        Me.EqtNumeroValor = New System.Windows.Forms.Label
        Me.TexNumeroValor = New System.Windows.Forms.TextBox
        Me.EqtImporteValor = New System.Windows.Forms.Label
        Me.TexImporteValor = New System.Windows.Forms.TextBox
        Me.EqtFechaPagoValor = New System.Windows.Forms.Label
        Me.TexFechaPagoValor = New System.Windows.Forms.TextBox
        Me.EqtImporteFaltante = New System.Windows.Forms.Label
        Me.TexImporteFaltante = New System.Windows.Forms.TextBox
        Me.SuspendLayout()
        '
        'TblValorCartera
        '
        Me.TblValorCartera.Location = New System.Drawing.Point(16, 32)
        Me.TblValorCartera.Name = "TblValorCartera"
        Me.TblValorCartera.Size = New System.Drawing.Size(432, 152)
        Me.TblValorCartera.TabIndex = 0
        Me.TblValorCartera.View = System.Windows.Forms.View.Details
        '
        'EqtValorCartera
        '
        Me.EqtValorCartera.AutoSize = True
        Me.EqtValorCartera.Location = New System.Drawing.Point(32, 16)
        Me.EqtValorCartera.Name = "EqtValorCartera"
        Me.EqtValorCartera.Size = New System.Drawing.Size(211, 16)
        Me.EqtValorCartera.TabIndex = 1
        Me.EqtValorCartera.Text = "Seleccionar valores en cartera a extraer :"
        '
        'BtnEgreso
        '
        Me.BtnEgreso.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEgreso.BackColor = System.Drawing.SystemColors.Control
        Me.BtnEgreso.Cursor = Cursors.Default
        Me.BtnEgreso.Enabled = False
        Me.BtnEgreso.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEgreso.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnEgreso.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnEgreso.Location = New System.Drawing.Point(464, 56)
        Me.BtnEgreso.Name = "BtnEgreso"
        Me.BtnEgreso.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnEgreso.Size = New System.Drawing.Size(112, 32)
        Me.BtnEgreso.TabIndex = 1
        Me.BtnEgreso.Text = "&Realizar egreso de valores"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(504, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 212
        Me.Imagen1.TabStop = False
        '
        'EqtValorExtraido
        '
        Me.EqtValorExtraido.AutoSize = True
        Me.EqtValorExtraido.Location = New System.Drawing.Point(32, 240)
        Me.EqtValorExtraido.Name = "EqtValorExtraido"
        Me.EqtValorExtraido.Size = New System.Drawing.Size(199, 16)
        Me.EqtValorExtraido.TabIndex = 214
        Me.EqtValorExtraido.Text = "Lista de valores egresados de cartera :"
        '
        'TblValorExtraido
        '
        Me.TblValorExtraido.Location = New System.Drawing.Point(16, 256)
        Me.TblValorExtraido.MultiSelect = False
        Me.TblValorExtraido.Name = "TblValorExtraido"
        Me.TblValorExtraido.Size = New System.Drawing.Size(432, 112)
        Me.TblValorExtraido.TabIndex = 3
        Me.TblValorExtraido.View = System.Windows.Forms.View.Details
        '
        'EqtNumeroValor
        '
        Me.EqtNumeroValor.AutoSize = True
        Me.EqtNumeroValor.Location = New System.Drawing.Point(24, 192)
        Me.EqtNumeroValor.Name = "EqtNumeroValor"
        Me.EqtNumeroValor.Size = New System.Drawing.Size(125, 16)
        Me.EqtNumeroValor.TabIndex = 216
        Me.EqtNumeroValor.Text = "Número alternativo (R) :"
        '
        'TexNumeroValor
        '
        Me.TexNumeroValor.Location = New System.Drawing.Point(160, 192)
        Me.TexNumeroValor.MaxLength = 50
        Me.TexNumeroValor.Name = "TexNumeroValor"
        Me.TexNumeroValor.Size = New System.Drawing.Size(96, 20)
        Me.TexNumeroValor.TabIndex = 215
        Me.TexNumeroValor.Text = ""
        '
        'EqtImporteValor
        '
        Me.EqtImporteValor.AutoSize = True
        Me.EqtImporteValor.Location = New System.Drawing.Point(272, 192)
        Me.EqtImporteValor.Name = "EqtImporteValor"
        Me.EqtImporteValor.Size = New System.Drawing.Size(67, 16)
        Me.EqtImporteValor.TabIndex = 218
        Me.EqtImporteValor.Text = "Importe (R) :"
        '
        'TexImporteValor
        '
        Me.TexImporteValor.Location = New System.Drawing.Point(352, 192)
        Me.TexImporteValor.MaxLength = 20
        Me.TexImporteValor.Name = "TexImporteValor"
        Me.TexImporteValor.Size = New System.Drawing.Size(96, 20)
        Me.TexImporteValor.TabIndex = 217
        Me.TexImporteValor.Text = ""
        '
        'EqtFechaPagoValor
        '
        Me.EqtFechaPagoValor.AutoSize = True
        Me.EqtFechaPagoValor.Location = New System.Drawing.Point(248, 224)
        Me.EqtFechaPagoValor.Name = "EqtFechaPagoValor"
        Me.EqtFechaPagoValor.Size = New System.Drawing.Size(89, 16)
        Me.EqtFechaPagoValor.TabIndex = 220
        Me.EqtFechaPagoValor.Text = "Fecha pago (R) :"
        '
        'TexFechaPagoValor
        '
        Me.TexFechaPagoValor.Location = New System.Drawing.Point(352, 224)
        Me.TexFechaPagoValor.MaxLength = 11
        Me.TexFechaPagoValor.Name = "TexFechaPagoValor"
        Me.TexFechaPagoValor.Size = New System.Drawing.Size(96, 20)
        Me.TexFechaPagoValor.TabIndex = 219
        Me.TexFechaPagoValor.Text = ""
        '
        'EqtImporteFaltante
        '
        Me.EqtImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImporteFaltante.AutoSize = True
        Me.EqtImporteFaltante.Location = New System.Drawing.Point(24, 376)
        Me.EqtImporteFaltante.Name = "EqtImporteFaltante"
        Me.EqtImporteFaltante.Size = New System.Drawing.Size(139, 16)
        Me.EqtImporteFaltante.TabIndex = 227
        Me.EqtImporteFaltante.Text = "Importe faltante a imputar :"
        '
        'TexImporteFaltante
        '
        Me.TexImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImporteFaltante.Location = New System.Drawing.Point(184, 376)
        Me.TexImporteFaltante.Name = "TexImporteFaltante"
        Me.TexImporteFaltante.ReadOnly = True
        Me.TexImporteFaltante.Size = New System.Drawing.Size(264, 20)
        Me.TexImporteFaltante.TabIndex = 226
        Me.TexImporteFaltante.Text = ""
        '
        'ICDValorCartera
        '
        Me.AcceptButton = Me.BtnEgreso
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(592, 414)
        Me.Controls.Add(Me.EqtImporteFaltante)
        Me.Controls.Add(Me.TexImporteFaltante)
        Me.Controls.Add(Me.EqtFechaPagoValor)
        Me.Controls.Add(Me.TexFechaPagoValor)
        Me.Controls.Add(Me.EqtImporteValor)
        Me.Controls.Add(Me.TexImporteValor)
        Me.Controls.Add(Me.EqtNumeroValor)
        Me.Controls.Add(Me.TexNumeroValor)
        Me.Controls.Add(Me.EqtValorExtraido)
        Me.Controls.Add(Me.TblValorExtraido)
        Me.Controls.Add(Me.BtnEgreso)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.EqtValorCartera)
        Me.Controls.Add(Me.TblValorCartera)
        Me.Name = "ICDValorCartera"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Egreso de tipo de valores en cartera"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub BtnCerrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Close()
    End Sub

    Private Sub ICDValorCartera_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Ciclo As Int32
        Dim Fila As Int32
        Try
            SubIconVentana(Me, "Pretty Checkbook")
            SubIconRegistrar(Imagen1)
            ' Configurar tablas
            Cursor = Cursors.WaitCursor
            With TblValorCartera
                .FullRowSelect = True
                .Columns.Add("Comprobante", 125, HorizontalAlignment.Left)
                .Columns.Add("Recibido de", 100, HorizontalAlignment.Left)
                .Columns.Add("Número", 70, HorizontalAlignment.Left)
                .Columns.Add("Fecha pago", 80, HorizontalAlignment.Left)
                .Columns.Add("Tipo valor", 100, HorizontalAlignment.Left)
                .Columns.Add("Importe", 90, HorizontalAlignment.Right)
                .Columns.Add("Banco", 100, HorizontalAlignment.Left)
            End With
            With TblValorExtraido
                .FullRowSelect = True
                .Columns.Add("Comprobante", 125, HorizontalAlignment.Left)
                .Columns.Add("Recibido de", 100, HorizontalAlignment.Left)
                .Columns.Add("Número", 70, HorizontalAlignment.Left)
                .Columns.Add("Fecha pago", 80, HorizontalAlignment.Left)
                .Columns.Add("Tipo valor", 100, HorizontalAlignment.Left)
                .Columns.Add("Importe", 90, HorizontalAlignment.Right)
                .Columns.Add("Banco", 100, HorizontalAlignment.Left)
                .Columns.Add("Egreso Total", 80, HorizontalAlignment.Left)
            End With
            ' valor faltante
            TexImporteFaltante.Text = Str(GlbImporteFaltanteCDIV)
            ' valores
            SubAbrirTblBDRgt("SELECT * FROM VTipoValorCarteraVigente")
            ' tabla
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                ' valor a tabla
                With TblValorCartera
                    Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
                    Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
                    Fila = .Items.Count - 1
                    .Items.Add(FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString, Fila)
                    .Items(Fila + 1).SubItems.Add(FTblRgt("ClienteProveedorBancoES").ToString)
                    .Items(Fila + 1).SubItems.Add(FTblRgt("Numero").ToString)
                    .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(FTblRgt("FechaPago").ToString), DateFormat.ShortDate))
                    .Items(Fila + 1).SubItems.Add(FTblRgt("NombreTipoValor").ToString)
                    .Items(Fila + 1).SubItems.Add(FTblRgt("Importe").ToString)
                    .Items(Fila + 1).SubItems.Add(FTblRgt("Banco").ToString)
                End With
            Next
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblValorCartera_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblValorCartera.ColumnClick
        Dim TipoVariable As String
        If e.Column = 3 Then
            TipoVariable = Dates
        ElseIf e.Column = 5 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblValorCartera, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub BtnEgreso_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEgreso.Click
        Dim Fila As Int32
        Try
            ' ATENCION: Los valores en cartera se restan o suman en el momento de terminar el ingreso/egreso de valores
            ' Aquí hay que registrar los valores elegidos en el comprobante de dinero
            If TblValorCartera.SelectedItems.Count > 0 Then
                Cursor = Cursors.WaitCursor
                ' valores para registrar el valor
                SubAbrirTblBDRgt("SELECT * FROM VTipoValorComprobanteDinero")
                ' comprobante para saber sus datos
                SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
                ' valor en cartera para saber sus datos
                SubAbrirTblBDRgt3("SELECT * FROM VTipoValorCarteraVigente WHERE Referencia = '" & TblValorCartera.SelectedItems(0).Text.Substring(0, 3) & "' AND PtoVtaComprobante = " & Val(Mid(TblValorCartera.SelectedItems(0).Text, 7, 4)) & " AND NumeroComprobante = " & Val(Mid(TblValorCartera.SelectedItems(0).Text, 12, 8)) & " AND ClienteProveedorBancoES = '" & TblValorCartera.SelectedItems(0).SubItems(1).Text & "' AND Numero = '" & TblValorCartera.SelectedItems(0).SubItems(2).Text & "'")
                Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
                Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
                ' Saber si no supera el importe total del comprobante
                If Val(GlbImporteFaltanteCDIV) - Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Importe").ToString)) < 0 And Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Importe").ToString)) > Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text)) Then
                    ' El valor es mayor, no registrar
                    MessageBox.Show(CmtSuperaImputar, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    ' Registrar ya que el valor no es mayor al faltante
                    FNTblRgt("NombreComprobanteDinero") = GlbNombreComprobanteDinero
                    FNTblRgt("ClienteProveedorBancoES") = GlbClienteProveedorBancoES
                    FNTblRgt("PtoVtaComprobante") = GlbPtoVtaComprobanteDinero
                    FNTblRgt("NumeroComprobante") = GlbNumeroComprobanteDinero
                    FNTblRgt("Referencia") = GlbReferenciaComprobanteDinero
                    FNTblRgt("MovimientoConCartera") = FTblRgt2("MovimientoConCartera").ToString
                    FNTblRgt("ClienteProveedorBancoES") = FTblRgt2("ClienteProveedorBancoES").ToString
                    FNTblRgt("NombreTipoValor") = TblValorCartera.SelectedItems(0).SubItems(4).Text
                    FNTblRgt("Importe") = Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text))
                    If Not CBool(FTblRgt3("ConFecha").ToString) Then
                        FNTblRgt("ConFecha") = False
                        FNTblRgt("FechaEmision") = CDate(TexFechaPagoValor.Text)
                    Else
                        FNTblRgt("ConFecha") = True
                        FNTblRgt("FechaEmision") = FTblRgt3("FechaEmision").ToString
                    End If
                    FNTblRgt("FechaPago") = CDate(TexFechaPagoValor.Text)
                    If Not CBool(FTblRgt3("ConBanco").ToString) Then
                        FNTblRgt("ConBanco") = False
                    Else
                        FNTblRgt("ConBanco") = True
                        FNTblRgt("Banco") = FTblRgt3("Banco").ToString
                    End If
                    If Not CBool(FTblRgt3("ConValorDocumento1").ToString) Then
                        FNTblRgt("ConValorDocumento1") = False
                    Else
                        FNTblRgt("ConValorDocumento1") = True
                        FNTblRgt("ValorDocumento1") = FTblRgt3("ValorDocumento1").ToString
                    End If
                    FNTblRgt("Numero") = TexNumeroValor.Text
                    If Not CBool(FTblRgt3("ConValorDocumento1").ToString) Then
                        FNTblRgt("ConCuenta") = False
                    Else
                        FNTblRgt("ConCuenta") = True
                        FNTblRgt("Cuenta") = FTblRgt3("ConValorDocumento1").ToString
                    End If
                    If Not CBool(FTblRgt3("ConFirmante").ToString) Then
                        FNTblRgt("ConFirmante") = False
                    Else
                        FNTblRgt("ConFirmante") = True
                        FNTblRgt("Firmante") = FTblRgt3("Firmante").ToString
                    End If
                    FNTblRgt("Usuario") = UsuarioActual
                    FNTblRgt("Observacion") = FTblRgt3("Observacion").ToString
                    ' nueva fila a la tabla
                    TTblRgt.Rows.Add(FNTblRgt)
                    ' datos en la base
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    ' valor a tabla
                    With TblValorExtraido
                        Fila = .Items.Count - 1
                        Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt3("PtoVtaComprobante").ToString.Length)
                        Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt3("NumeroComprobante").ToString.Length)
                        .Items.Add(FTblRgt3("Referencia").ToString & Separador & CeroPtoVta & FTblRgt3("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt3("NumeroComprobante").ToString, Fila)
                        .Items(Fila + 1).SubItems.Add(FTblRgt3("ClienteProveedorBancoES").ToString)
                        .Items(Fila + 1).SubItems.Add(TexNumeroValor.Text)
                        .Items(Fila + 1).SubItems.Add(FormatDateTime(CDate(TexFechaPagoValor.Text), DateFormat.ShortDate))
                        .Items(Fila + 1).SubItems.Add(FNTblRgt("NombreTipoValor").ToString)
                        .Items(Fila + 1).SubItems.Add(TexImporteValor.Text)
                        .Items(Fila + 1).SubItems.Add(FNTblRgt("Banco").ToString)
                        If Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Importe").ToString)) = Val(FnFormulaNumeroComaPorPunto(TexImporteValor.Text)) Then
                            .Items(Fila + 1).SubItems.Add("Sí")
                        Else
                            .Items(Fila + 1).SubItems.Add("No")
                        End If
                    End With
                    ' Descontar de valor a imputar
                    GlbImporteFaltanteCDIV = GlbImporteFaltanteCDIV - Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Importe").ToString))
                    TexImporteFaltante.Text = Str(GlbImporteFaltanteCDIV)
                End If
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblValorCartera_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblValorCartera.SelectedIndexChanged
        ' Traer el registro y habilitar controles
        If TblValorCartera.SelectedItems.Count > 0 Then
            ' datos seleccionados a las caja de texto
            TexImporteValor.Text = TblValorCartera.SelectedItems(0).SubItems(5).Text
            TexFechaPagoValor.Text = TblValorCartera.SelectedItems(0).SubItems(3).Text
            TexNumeroValor.Text = TblValorCartera.SelectedItems(0).SubItems(2).Text
            ' Activar y desactivar controles
            BtnEgreso.Enabled = True
        Else
            BtnEgreso.Enabled = False
        End If
    End Sub

    Private Sub TblValorExtraido_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblValorExtraido.ColumnClick
        Dim TipoVariable As String
        If e.Column = 3 Then
            TipoVariable = Dates
        ElseIf e.Column = 5 Or e.Column = 7 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblValorExtraido, e, TipoVariable, lvwColumnSorter)
    End Sub

End Class
