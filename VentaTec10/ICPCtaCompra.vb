Public Class ICPCtaCompra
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
        Me.TblCuentaImputar.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents BtnTerminar As System.Windows.Forms.Button
    Friend WithEvents BtnModificarCuenta As System.Windows.Forms.Button
    Friend WithEvents EqtImporteFaltante As System.Windows.Forms.Label
    Friend WithEvents TexImporteFaltante As System.Windows.Forms.TextBox
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen4 As System.Windows.Forms.PictureBox
    Friend WithEvents BtnEliminarCuenta As System.Windows.Forms.Button
    Friend WithEvents BtnImputarCuenta As System.Windows.Forms.Button
    Friend WithEvents EqtCuentaImputado As System.Windows.Forms.Label
    Friend WithEvents TblCuentaImputar As System.Windows.Forms.ListView
    Friend WithEvents DisCuentaCompra As System.Windows.Forms.GroupBox
    Friend WithEvents TexImporte As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporte As System.Windows.Forms.Label
    Friend WithEvents EqtCuentaCompra As System.Windows.Forms.Label
    Friend WithEvents CmbCuentaCompra As System.Windows.Forms.ComboBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnTerminar = New System.Windows.Forms.Button
        Me.BtnModificarCuenta = New System.Windows.Forms.Button
        Me.EqtImporteFaltante = New System.Windows.Forms.Label
        Me.TexImporteFaltante = New System.Windows.Forms.TextBox
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.Imagen4 = New System.Windows.Forms.PictureBox
        Me.BtnEliminarCuenta = New System.Windows.Forms.Button
        Me.BtnImputarCuenta = New System.Windows.Forms.Button
        Me.EqtCuentaImputado = New System.Windows.Forms.Label
        Me.TblCuentaImputar = New System.Windows.Forms.ListView
        Me.DisCuentaCompra = New System.Windows.Forms.GroupBox
        Me.TexImporte = New System.Windows.Forms.TextBox
        Me.EqtImporte = New System.Windows.Forms.Label
        Me.EqtCuentaCompra = New System.Windows.Forms.Label
        Me.CmbCuentaCompra = New System.Windows.Forms.ComboBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.DisCuentaCompra.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnTerminar
        '
        Me.BtnTerminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnTerminar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnTerminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnTerminar.Location = New System.Drawing.Point(504, 224)
        Me.BtnTerminar.Name = "BtnTerminar"
        Me.BtnTerminar.Size = New System.Drawing.Size(104, 32)
        Me.BtnTerminar.TabIndex = 240
        Me.BtnTerminar.Text = "&Terminar"
        '
        'BtnModificarCuenta
        '
        Me.BtnModificarCuenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificarCuenta.Enabled = False
        Me.BtnModificarCuenta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificarCuenta.Location = New System.Drawing.Point(504, 120)
        Me.BtnModificarCuenta.Name = "BtnModificarCuenta"
        Me.BtnModificarCuenta.Size = New System.Drawing.Size(104, 24)
        Me.BtnModificarCuenta.TabIndex = 241
        Me.BtnModificarCuenta.Text = "&Modificar datos"
        '
        'EqtImporteFaltante
        '
        Me.EqtImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImporteFaltante.AutoSize = True
        Me.EqtImporteFaltante.Location = New System.Drawing.Point(24, 232)
        Me.EqtImporteFaltante.Name = "EqtImporteFaltante"
        Me.EqtImporteFaltante.Size = New System.Drawing.Size(139, 16)
        Me.EqtImporteFaltante.TabIndex = 239
        Me.EqtImporteFaltante.Text = "Importe faltante a imputar :"
        '
        'TexImporteFaltante
        '
        Me.TexImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImporteFaltante.Location = New System.Drawing.Point(184, 232)
        Me.TexImporteFaltante.Name = "TexImporteFaltante"
        Me.TexImporteFaltante.ReadOnly = True
        Me.TexImporteFaltante.Size = New System.Drawing.Size(216, 20)
        Me.TexImporteFaltante.TabIndex = 238
        Me.TexImporteFaltante.Text = ""
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(544, 88)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 236
        Me.Imagen3.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(544, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 237
        Me.Imagen1.TabStop = False
        '
        'Imagen4
        '
        Me.Imagen4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen4.Cursor = Cursors.Default
        Me.Imagen4.Location = New System.Drawing.Point(544, 192)
        Me.Imagen4.Name = "Imagen4"
        Me.Imagen4.Size = New System.Drawing.Size(32, 32)
        Me.Imagen4.TabIndex = 235
        Me.Imagen4.TabStop = False
        '
        'BtnEliminarCuenta
        '
        Me.BtnEliminarCuenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminarCuenta.Enabled = False
        Me.BtnEliminarCuenta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminarCuenta.Location = New System.Drawing.Point(504, 152)
        Me.BtnEliminarCuenta.Name = "BtnEliminarCuenta"
        Me.BtnEliminarCuenta.Size = New System.Drawing.Size(104, 24)
        Me.BtnEliminarCuenta.TabIndex = 232
        Me.BtnEliminarCuenta.Text = "&Eliminar datos"
        '
        'BtnImputarCuenta
        '
        Me.BtnImputarCuenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnImputarCuenta.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImputarCuenta.Location = New System.Drawing.Point(504, 48)
        Me.BtnImputarCuenta.Name = "BtnImputarCuenta"
        Me.BtnImputarCuenta.Size = New System.Drawing.Size(104, 24)
        Me.BtnImputarCuenta.TabIndex = 231
        Me.BtnImputarCuenta.Text = "&Alta de Imputación"
        '
        'EqtCuentaImputado
        '
        Me.EqtCuentaImputado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCuentaImputado.AutoSize = True
        Me.EqtCuentaImputado.Location = New System.Drawing.Point(32, 112)
        Me.EqtCuentaImputado.Name = "EqtCuentaImputado"
        Me.EqtCuentaImputado.Size = New System.Drawing.Size(170, 16)
        Me.EqtCuentaImputado.TabIndex = 234
        Me.EqtCuentaImputado.Text = "Cuentas de compras imputadas :"
        '
        'TblCuentaImputar
        '
        Me.TblCuentaImputar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblCuentaImputar.Location = New System.Drawing.Point(16, 128)
        Me.TblCuentaImputar.MultiSelect = False
        Me.TblCuentaImputar.Name = "TblCuentaImputar"
        Me.TblCuentaImputar.Size = New System.Drawing.Size(472, 88)
        Me.TblCuentaImputar.TabIndex = 233
        Me.TblCuentaImputar.View = System.Windows.Forms.View.Details
        '
        'DisCuentaCompra
        '
        Me.DisCuentaCompra.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisCuentaCompra.Controls.Add(Me.TexImporte)
        Me.DisCuentaCompra.Controls.Add(Me.EqtImporte)
        Me.DisCuentaCompra.Controls.Add(Me.EqtCuentaCompra)
        Me.DisCuentaCompra.Controls.Add(Me.CmbCuentaCompra)
        Me.DisCuentaCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisCuentaCompra.Location = New System.Drawing.Point(16, 16)
        Me.DisCuentaCompra.Name = "DisCuentaCompra"
        Me.DisCuentaCompra.Size = New System.Drawing.Size(472, 88)
        Me.DisCuentaCompra.TabIndex = 242
        Me.DisCuentaCompra.TabStop = False
        Me.DisCuentaCompra.Text = "Imputar cuentas de compras"
        '
        'TexImporte
        '
        Me.TexImporte.Location = New System.Drawing.Point(176, 56)
        Me.TexImporte.Name = "TexImporte"
        Me.TexImporte.Size = New System.Drawing.Size(96, 20)
        Me.TexImporte.TabIndex = 233
        Me.TexImporte.Text = ""
        Me.TexImporte.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtImporte
        '
        Me.EqtImporte.AutoSize = True
        Me.EqtImporte.Location = New System.Drawing.Point(24, 56)
        Me.EqtImporte.Name = "EqtImporte"
        Me.EqtImporte.Size = New System.Drawing.Size(127, 16)
        Me.EqtImporte.TabIndex = 234
        Me.EqtImporte.Text = "Importe a imputar $ (R) :"
        '
        'EqtCuentaCompra
        '
        Me.EqtCuentaCompra.AutoSize = True
        Me.EqtCuentaCompra.Location = New System.Drawing.Point(16, 24)
        Me.EqtCuentaCompra.Name = "EqtCuentaCompra"
        Me.EqtCuentaCompra.Size = New System.Drawing.Size(159, 16)
        Me.EqtCuentaCompra.TabIndex = 232
        Me.EqtCuentaCompra.Text = "Selección cuenta de compras :"
        '
        'CmbCuentaCompra
        '
        Me.CmbCuentaCompra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCuentaCompra.ItemHeight = 13
        Me.CmbCuentaCompra.Location = New System.Drawing.Point(176, 24)
        Me.CmbCuentaCompra.Name = "CmbCuentaCompra"
        Me.CmbCuentaCompra.Size = New System.Drawing.Size(280, 21)
        Me.CmbCuentaCompra.Sorted = True
        Me.CmbCuentaCompra.TabIndex = 231
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.AutoSize = True
        Me.EqtComentario.Location = New System.Drawing.Point(408, 232)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(75, 16)
        Me.EqtComentario.TabIndex = 243
        Me.EqtComentario.Text = "Sin impuestos"
        '
        'ICPCtaCompra
        '
        Me.AcceptButton = Me.BtnImputarCuenta
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.CancelButton = Me.BtnTerminar
        Me.ClientSize = New System.Drawing.Size(624, 270)
        Me.ControlBox = False
        Me.Controls.Add(Me.EqtComentario)
        Me.Controls.Add(Me.DisCuentaCompra)
        Me.Controls.Add(Me.BtnTerminar)
        Me.Controls.Add(Me.BtnModificarCuenta)
        Me.Controls.Add(Me.EqtImporteFaltante)
        Me.Controls.Add(Me.TexImporteFaltante)
        Me.Controls.Add(Me.EqtCuentaImputado)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.Imagen4)
        Me.Controls.Add(Me.TblCuentaImputar)
        Me.Controls.Add(Me.BtnEliminarCuenta)
        Me.Controls.Add(Me.BtnImputarCuenta)
        Me.Name = "ICPCtaCompra"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Imputar cuentas de compras"
        Me.DisCuentaCompra.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub ICPCtaCompra_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Ciclo As Int32
        Try
            SubIconRegistrar(Imagen1)
            SubIcon(Imagen4, "023cdr")
            SubIcon(Imagen3, "Documents")
            ' inicializar
            With TblCuentaImputar
                .FullRowSelect = True
                With .Columns
                    .Add("Nombre cuenta", 160, HorizontalAlignment.Left)
                    .Add("Valor", 80, HorizontalAlignment.Right)
                End With
            End With
            SubAbrirTblBD("SELECT * FROM VCuentaCompra")
            ' combinada cuentasde compras
            CmbCuentaCompra.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbCuentaCompra.Items.Add(FTbl("NombreCuentaCompra").ToString)
            Next
            ' valor a imputar
            TexImporteFaltante.Text = FormatNumber(GlbTotalComprobanteProducto, 2)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnTerminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnTerminar.Click
        Close()
    End Sub

    Private Sub BtnCuentaCompra_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImputarCuenta.Click
        Dim Fila As Int32
        Try
            ' Registrar el valor en caso de haber un tipo de valor seleccionado
            If CmbCuentaCompra.Text = "" Then
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                If BtnImputarCuenta.Text = "&Habilitar imputar" Then
                    BtnEliminarCuenta.Enabled = False
                    BtnModificarCuenta.Enabled = False
                    CmbCuentaCompra.Enabled = True
                    BtnImputarCuenta.Text = "&Alta de Imputación"
                Else
                    Cursor = Cursors.WaitCursor
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoCuentaCompra")
                    SubAbrirTblBD("SELECT * FROM VCuentaCompra WHERE NombreCuentaCompra= '" & CmbCuentaCompra.Text & "'")
                    Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' Saber si no supera el importe total del comprobante
                    If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) - Val(FnFormulaNumeroComaPorPunto(TexImporte.Text)) < 0 Then
                        ' El valor es mayor, no registrar
                        MessageBox.Show(CmtSuperaImputar, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Registrar ya que el valor no es mayor al faltante
                        FNTblRgt("NombreComprobanteProducto") = GlbNombreComprobanteProducto
                        FNTblRgt("Referencia") = GlbReferenciaComprobanteProducto
                        FNTblRgt("PtoVtaComprobante") = GlbPtoVtaComprobanteProducto
                        FNTblRgt("NumeroComprobante") = GlbNumeroComprobanteProducto
                        FNTblRgt("ClienteProveedor") = GlbClienteProveedor
                        FNTblRgt("Fecha") = GlbFechaComprobanteProducto
                        FNTblRgt("NombreCuentaCompra") = CmbCuentaCompra.Text
                        FNTblRgt("CodigoCuentaCompra") = FTbl("CodigoCuentaCompra").ToString
                        FNTblRgt("Valor") = Val(FnFormulaNumeroComaPorPunto(TexImporte.Text))
                        FNTblRgt("DeduccionCtaCompra") = GlbDeduccionCtaCte
                        ' nueva fila a la tabla
                        TTblRgt.Rows.Add(FNTblRgt)
                        ' datos en la base
                        BDTblRgt.Update(TTblRgt)
                        TTblRgt.AcceptChanges()
                        ' Ingresar valor a lista
                        With TblCuentaImputar
                            With .Items
                                Fila = .Count - 1
                                .Add(CmbCuentaCompra.Text, Fila)
                            End With
                            .Items(Fila + 1).SubItems.Add(TexImporte.Text)
                        End With
                        ' Descontar de valor a imputar
                        TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) - Val(FnFormulaNumeroComaPorPunto(TexImporte.Text)), 2)
                        ' Si el valor es cero, ejecutar siguiente paso
                        If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) = 0 Then BtnTerminar_Click(sender, e)
                    End If
                    Cursor = Cursors.Default
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblCuentaImputar_ColumnClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblCuentaImputar.ColumnClick
        Dim TipoVariable As String
        If e.Column = 1 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblCuentaImputar, e, TipoVariable, lvwColumnSorter)
    End Sub

    'Private Sub TblCuentaImputar_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblCuentaImputar.SelectedIndexChanged
    '    ' Traer el registro y habilitar controles
    '    If TblCuentaImputar.SelectedItems.Count > 0 Then
    '        ' datos seleccionados a las caja de texto
    '        TexImporte.Text = TblCuentaImputar.Items(TblCuentaImputar.FocusedItem.Index).SubItems(1).Text
    '        ' Activar y desactivar controles
    '        BtnEliminarCuenta.Enabled = True
    '        BtnModificarCuenta.Enabled = True
    '        CmbCuentaCompra.Enabled = False
    '        BtnImputarCuenta.Text = "&Habilitar imputar"
    '    Else
    '        ' Activar y desactivar controles
    '        BtnEliminarCuenta.Enabled = False
    '        BtnModificarCuenta.Enabled = False
    '        CmbCuentaCompra.Enabled = True
    '        BtnImputarCuenta.Text = "&Imputar cuenta"
    '    End If
    'End Sub

    Private Sub BtnModificarCuenta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificarCuenta.Click
        Dim ImporteAntiguo As Double
        Try
            If TblCuentaImputar.SelectedItems.Count > 0 Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoCuentaCompra WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "' AND NombreCuentaCompra = '" & TblCuentaImputar.Items(TblCuentaImputar.FocusedItem.Index).SubItems(0).Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                ' Saber valor antiguo de importe
                ImporteAntiguo = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Valor").ToString))
                ' Saber si no supera el importe total del comprobante
                If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ImporteAntiguo - Val(FnFormulaNumeroComaPorPunto(TexImporte.Text)) < 0 Then
                    ' El valor es mayor, no registrar
                    MessageBox.Show(CmtSuperaImputar, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    ' Registrar ya que el valor no es mayor al faltante
                    ' No hubo error, registrar modificaciones
                    FTblRgt("Valor") = Val(FnFormulaNumeroComaPorPunto(TexImporte.Text))
                    ' datos a base
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    ' Indicar éxito
                    MessageBox.Show(CmtModificado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    ' En caso de modificar el importe cambiar el valor faltante
                    TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ImporteAntiguo - Val(FnFormulaNumeroComaPorPunto(TexImporte.Text)), 2)
                    ' Cambiar el valor en la lista
                    TblCuentaImputar.Items(TblCuentaImputar.FocusedItem.Index).SubItems(1).Text = TexImporte.Text
                    ' Deshabilitar Btnes
                    BtnEliminarCuenta.Enabled = False
                    BtnModificarCuenta.Enabled = False
                    CmbCuentaCompra.Enabled = True
                    BtnImputarCuenta.Text = "&Alta de Imputación"
                End If
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnEliminarCuenta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminarCuenta.Click
        Dim ValorFaltante As Double
        Try
            ' Verificar que hay un valor seleccionado
            If TblCuentaImputar.SelectedItems.Count > 0 Then
                ' Preguntar para confirmar la eliminación
                If MessageBox.Show(CmtEliminar & "de la imputación de cuenta de compras " & TblCuentaImputar.Items(TblCuentaImputar.FocusedItem.Index).SubItems(0).Text & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoCuentaCompra WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "' AND NombreCuentaCompra = '" & TblCuentaImputar.Items(TblCuentaImputar.FocusedItem.Index).SubItems(0).Text & "'")
                    ' Saber existencia de registro
                    Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                    ' valor imputado en caso que se elimine
                    ValorFaltante = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Valor").ToString))
                    ' Eliminar registro
                    FTblRgt.Delete()
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    ' Borrar registro en pantalla
                    TexImporte.Text = ""
                    ' Borrar valor en la lista
                    Dim Item As System.Windows.Forms.ListViewItem
                    For Each Item In TblCuentaImputar.SelectedItems
                        TblCuentaImputar.Items.Remove(Item)
                    Next
                    ' Deshabilitar Btnes
                    BtnEliminarCuenta.Enabled = False
                    BtnModificarCuenta.Enabled = False
                    CmbCuentaCompra.Enabled = True
                    BtnImputarCuenta.Text = "&Alta de Imputación"
                    ' Restar valor faltante de comprobantes
                    TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ValorFaltante, 2)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbCuentaCompra_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbCuentaCompra.SelectedIndexChanged
        If CmbCuentaCompra.Text <> "" Then
            TexImporte.Text = ""
            TexImporte.Focus()
        End If
    End Sub

    Private Sub TexImporte_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexImporte.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexImporte, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub TblCuentaImputar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblCuentaImputar.Click
        ' Traer el registro y habilitar controles
        If TblCuentaImputar.SelectedItems.Count > 0 Then
            ' datos seleccionados a las caja de texto
            TexImporte.Text = TblCuentaImputar.Items(TblCuentaImputar.FocusedItem.Index).SubItems(1).Text
            ' activar y desactivar controles
            BtnEliminarCuenta.Enabled = True
            BtnModificarCuenta.Enabled = True
            CmbCuentaCompra.Enabled = False
            BtnImputarCuenta.Text = "&Habilitar imputar"
        Else
            ' activar y desactivar controles
            BtnEliminarCuenta.Enabled = False
            BtnModificarCuenta.Enabled = False
            CmbCuentaCompra.Enabled = True
            BtnImputarCuenta.Text = "&Alta de Imputación"
        End If
    End Sub

End Class
