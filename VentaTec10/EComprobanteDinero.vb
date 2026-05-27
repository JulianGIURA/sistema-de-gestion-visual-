Imports System.Drawing.Printing

Public Class EComprobanteDinero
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
    Friend WithEvents EqtComprobante As System.Windows.Forms.Label
    Friend WithEvents CmbComprobante As System.Windows.Forms.ComboBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtClienteProveedorBanco As System.Windows.Forms.Label
    Friend WithEvents CmbClienteProveedorBanco As System.Windows.Forms.ComboBox
    Friend WithEvents TexFecha As System.Windows.Forms.TextBox
    Friend WithEvents EqtFecha As System.Windows.Forms.Label
    Friend WithEvents TexImporteTotal As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporteTotal As System.Windows.Forms.Label
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents TexNumero As System.Windows.Forms.TextBox
    Friend WithEvents EqtGuion As System.Windows.Forms.Label
    Friend WithEvents TexPuntoVenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents BtnSiguienteTerminar As System.Windows.Forms.Button
    Friend WithEvents EqtLetra As System.Windows.Forms.Label
    Friend WithEvents CmbLetra As System.Windows.Forms.ComboBox
    Friend WithEvents TexReferencia As System.Windows.Forms.TextBox
    Friend WithEvents EqtReferencia As System.Windows.Forms.Label
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtClienteProveedorBanco = New System.Windows.Forms.Label()
        Me.CmbClienteProveedorBanco = New System.Windows.Forms.ComboBox()
        Me.EqtComprobante = New System.Windows.Forms.Label()
        Me.CmbComprobante = New System.Windows.Forms.ComboBox()
        Me.BtnSiguienteTerminar = New System.Windows.Forms.Button()
        Me.Imagen1 = New System.Windows.Forms.PictureBox()
        Me.TexFecha = New System.Windows.Forms.TextBox()
        Me.EqtFecha = New System.Windows.Forms.Label()
        Me.TexImporteTotal = New System.Windows.Forms.TextBox()
        Me.EqtImporteTotal = New System.Windows.Forms.Label()
        Me.EqtNumero = New System.Windows.Forms.Label()
        Me.TexNumero = New System.Windows.Forms.TextBox()
        Me.EqtGuion = New System.Windows.Forms.Label()
        Me.TexPuntoVenta = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtLetra = New System.Windows.Forms.Label()
        Me.CmbLetra = New System.Windows.Forms.ComboBox()
        Me.TexReferencia = New System.Windows.Forms.TextBox()
        Me.EqtReferencia = New System.Windows.Forms.Label()
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EqtClienteProveedorBanco
        '
        Me.EqtClienteProveedorBanco.AutoSize = True
        Me.EqtClienteProveedorBanco.Location = New System.Drawing.Point(16, 56)
        Me.EqtClienteProveedorBanco.Name = "EqtClienteProveedorBanco"
        Me.EqtClienteProveedorBanco.Size = New System.Drawing.Size(0, 13)
        Me.EqtClienteProveedorBanco.TabIndex = 186
        '
        'CmbClienteProveedorBanco
        '
        Me.CmbClienteProveedorBanco.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbClienteProveedorBanco.Location = New System.Drawing.Point(160, 56)
        Me.CmbClienteProveedorBanco.Name = "CmbClienteProveedorBanco"
        Me.CmbClienteProveedorBanco.Size = New System.Drawing.Size(264, 21)
        Me.CmbClienteProveedorBanco.Sorted = True
        Me.CmbClienteProveedorBanco.TabIndex = 1
        '
        'EqtComprobante
        '
        Me.EqtComprobante.AutoSize = True
        Me.EqtComprobante.Location = New System.Drawing.Point(16, 24)
        Me.EqtComprobante.Name = "EqtComprobante"
        Me.EqtComprobante.Size = New System.Drawing.Size(139, 13)
        Me.EqtComprobante.TabIndex = 184
        Me.EqtComprobante.Text = "Selección comprob. dinero :"
        '
        'CmbComprobante
        '
        Me.CmbComprobante.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobante.Location = New System.Drawing.Point(160, 24)
        Me.CmbComprobante.Name = "CmbComprobante"
        Me.CmbComprobante.Size = New System.Drawing.Size(264, 21)
        Me.CmbComprobante.Sorted = True
        Me.CmbComprobante.TabIndex = 0
        '
        'BtnSiguienteTerminar
        '
        Me.BtnSiguienteTerminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSiguienteTerminar.Enabled = False
        Me.BtnSiguienteTerminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnSiguienteTerminar.Location = New System.Drawing.Point(440, 56)
        Me.BtnSiguienteTerminar.Name = "BtnSiguienteTerminar"
        Me.BtnSiguienteTerminar.Size = New System.Drawing.Size(128, 32)
        Me.BtnSiguienteTerminar.TabIndex = 7
        Me.BtnSiguienteTerminar.Text = "&Siguiente/Terminar"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(488, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 179
        Me.Imagen1.TabStop = False
        '
        'TexFecha
        '
        Me.TexFecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexFecha.Location = New System.Drawing.Point(160, 120)
        Me.TexFecha.MaxLength = 11
        Me.TexFecha.Name = "TexFecha"
        Me.TexFecha.Size = New System.Drawing.Size(163, 20)
        Me.TexFecha.TabIndex = 4
        Me.TexFecha.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtFecha
        '
        Me.EqtFecha.AutoSize = True
        Me.EqtFecha.Location = New System.Drawing.Point(16, 120)
        Me.EqtFecha.Name = "EqtFecha"
        Me.EqtFecha.Size = New System.Drawing.Size(60, 13)
        Me.EqtFecha.TabIndex = 188
        Me.EqtFecha.Text = "Fecha (R) :"
        '
        'TexImporteTotal
        '
        Me.TexImporteTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImporteTotal.Location = New System.Drawing.Point(160, 152)
        Me.TexImporteTotal.Name = "TexImporteTotal"
        Me.TexImporteTotal.Size = New System.Drawing.Size(163, 20)
        Me.TexImporteTotal.TabIndex = 5
        Me.TexImporteTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtImporteTotal
        '
        Me.EqtImporteTotal.AutoSize = True
        Me.EqtImporteTotal.Location = New System.Drawing.Point(16, 152)
        Me.EqtImporteTotal.Name = "EqtImporteTotal"
        Me.EqtImporteTotal.Size = New System.Drawing.Size(97, 13)
        Me.EqtImporteTotal.TabIndex = 190
        Me.EqtImporteTotal.Text = "Importe total $ (R) :"
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.Location = New System.Drawing.Point(16, 88)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(132, 13)
        Me.EqtNumero.TabIndex = 194
        Me.EqtNumero.Text = "Número comprobante (R) :"
        '
        'TexNumero
        '
        Me.TexNumero.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNumero.Location = New System.Drawing.Point(256, 88)
        Me.TexNumero.MaxLength = 8
        Me.TexNumero.Name = "TexNumero"
        Me.TexNumero.Size = New System.Drawing.Size(168, 20)
        Me.TexNumero.TabIndex = 3
        Me.TexNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtGuion
        '
        Me.EqtGuion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtGuion.AutoSize = True
        Me.EqtGuion.Location = New System.Drawing.Point(243, 91)
        Me.EqtGuion.Name = "EqtGuion"
        Me.EqtGuion.Size = New System.Drawing.Size(10, 13)
        Me.EqtGuion.TabIndex = 196
        Me.EqtGuion.Text = "-"
        '
        'TexPuntoVenta
        '
        Me.TexPuntoVenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPuntoVenta.Location = New System.Drawing.Point(160, 88)
        Me.TexPuntoVenta.MaxLength = 4
        Me.TexPuntoVenta.Name = "TexPuntoVenta"
        Me.TexPuntoVenta.Size = New System.Drawing.Size(80, 20)
        Me.TexPuntoVenta.TabIndex = 2
        Me.TexPuntoVenta.Text = "0"
        Me.TexPuntoVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 184)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 208
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 200)
        Me.TexObservacion.MaxLength = 255
        Me.TexObservacion.Multiline = True
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TexObservacion.Size = New System.Drawing.Size(552, 48)
        Me.TexObservacion.TabIndex = 6
        '
        'EqtLetra
        '
        Me.EqtLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtLetra.AutoSize = True
        Me.EqtLetra.Location = New System.Drawing.Point(334, 123)
        Me.EqtLetra.Name = "EqtLetra"
        Me.EqtLetra.Size = New System.Drawing.Size(37, 13)
        Me.EqtLetra.TabIndex = 210
        Me.EqtLetra.Text = "Letra :"
        '
        'CmbLetra
        '
        Me.CmbLetra.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbLetra.Items.AddRange(New Object() {"Sin", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "Ñ", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"})
        Me.CmbLetra.Location = New System.Drawing.Point(376, 120)
        Me.CmbLetra.Name = "CmbLetra"
        Me.CmbLetra.Size = New System.Drawing.Size(48, 21)
        Me.CmbLetra.TabIndex = 209
        '
        'TexReferencia
        '
        Me.TexReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexReferencia.Location = New System.Drawing.Point(376, 152)
        Me.TexReferencia.MaxLength = 3
        Me.TexReferencia.Name = "TexReferencia"
        Me.TexReferencia.ReadOnly = True
        Me.TexReferencia.Size = New System.Drawing.Size(48, 20)
        Me.TexReferencia.TabIndex = 211
        '
        'EqtReferencia
        '
        Me.EqtReferencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtReferencia.AutoSize = True
        Me.EqtReferencia.Location = New System.Drawing.Point(338, 155)
        Me.EqtReferencia.Name = "EqtReferencia"
        Me.EqtReferencia.Size = New System.Drawing.Size(33, 13)
        Me.EqtReferencia.TabIndex = 212
        Me.EqtReferencia.Text = "Ref. :"
        '
        'PrintDocumento
        '
        '
        'EComprobanteDinero
        '
        Me.AcceptButton = Me.BtnSiguienteTerminar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(584, 262)
        Me.Controls.Add(Me.TexReferencia)
        Me.Controls.Add(Me.EqtReferencia)
        Me.Controls.Add(Me.EqtLetra)
        Me.Controls.Add(Me.EqtObervacion)
        Me.Controls.Add(Me.TexObservacion)
        Me.Controls.Add(Me.EqtGuion)
        Me.Controls.Add(Me.TexPuntoVenta)
        Me.Controls.Add(Me.EqtNumero)
        Me.Controls.Add(Me.TexNumero)
        Me.Controls.Add(Me.EqtImporteTotal)
        Me.Controls.Add(Me.TexImporteTotal)
        Me.Controls.Add(Me.EqtFecha)
        Me.Controls.Add(Me.TexFecha)
        Me.Controls.Add(Me.EqtComprobante)
        Me.Controls.Add(Me.CmbLetra)
        Me.Controls.Add(Me.EqtClienteProveedorBanco)
        Me.Controls.Add(Me.CmbClienteProveedorBanco)
        Me.Controls.Add(Me.CmbComprobante)
        Me.Controls.Add(Me.BtnSiguienteTerminar)
        Me.Controls.Add(Me.Imagen1)
        Me.Name = "EComprobanteDinero"
        Me.Text = "Emitir comprobante de dinero"
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionComprobanteDinero As String
    Dim CambioInterno As Boolean
    Dim InformacionImpresion As String

    Private Sub TexFecha_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexFecha.KeyUp
        SubCondicionFecha(TexFecha, e.KeyCode)
    End Sub

    Private Sub TexImporteTotal_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexImporteTotal.KeyPress
        SubCondicionNumeroReal(TexImporteTotal, e.KeyChar)
    End Sub

    Private Sub EComprobanteDinero_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(5).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnEComprobanteDinero.Enabled = True
    End Sub

    Private Sub EComprobanteDinero_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "money")
        SubIcon(Imagen1, "Money")
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionComprobanteDinero = ""
    End Sub

    Private Sub EComprobanteDinero_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub BtnSiguienteTerminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSiguienteTerminar.Click
        Dim Continuar As Boolean = True
        Try
            ' Saber que comprobante de dinero fue seleccionado y según configuración, ejecutar
            If CmbComprobante.Text = "" Or TexImporteTotal.Text = "" Or TexNumero.Text = "" Then
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Si el importe total es cero no seguir
                If Val(FnFormulaNumeroComaPorPunto(TexImporteTotal.Text)) = 0 Then
                    MessageBox.Show("El importe total no puede ser cero.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    Cursor = Cursors.WaitCursor
                    SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    ' comprobante
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteDinero")
                    SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text)
                    Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                    ' Verificar que pueda o no repetir numeración
                    If Not CBool(FTbl("ConNumeracionRepetida").ToString) And TTblRgt4.Rows.Count > 0 Then
                        ' No permite numeración repetida y hay un comprobante con ese número
                        MessageBox.Show(CmtNumeroRepetido, _
                                        CmtTituloMensaje, _
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                        ' Si es Demo no permitir fechas de comprobantes fuera de ese rango
                    ElseIf Evaluacion Then
                        ' ATENCION: 10/02/2009 SI NO ESTA EN DEMO EL ARCHIVO NO ESTA Y DA ERROR, DEBE HABER DOS IF
                        If FnDiasPrueba(CDate(TexFecha.Text)) <= 0 Or FnDiasPrueba(CDate(TexFecha.Text)) > 32 Then
                            ' Está en Demo
                            ' La fecha está fuera de rango
                            MessageBox.Show(CmtFueraFechaCDCP, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    Else
                        ' valores
                        FNTblRgt("NombreComprobanteDinero") = CmbComprobante.Text
                        If CmbClienteProveedorBanco.Enabled Then
                            FNTblRgt("ClienteProveedorBancoES") = CmbClienteProveedorBanco.Text
                        Else
                            FNTblRgt("ClienteProveedorBancoES") = "Entrada/Salida"
                        End If
                        FNTblRgt("PtoVtaComprobante") = CInt(TexPuntoVenta.Text)
                        FNTblRgt("NumeroComprobante") = CLng(TexNumero.Text)
                        FNTblRgt("MovimientoConCartera") = FTbl("MovimientoConCartera").ToString
                        FNTblRgt("Fecha") = TexFecha.Text
                        FNTblRgt("Letra") = CmbLetra.Text
                        FNTblRgt("Referencia") = TexReferencia.Text
                        FNTblRgt("Titulo") = FTbl("Titulo").ToString
                        FNTblRgt("ConRecepciónValores") = FTbl("ConRecepciónValores").ToString
                        FNTblRgt("ConCalculoPromedio") = FTbl("ConCalculoPromedio").ToString
                        FNTblRgt("ConImputarProducto") = FTbl("ConImputarProducto").ToString
                        FNTblRgt("OperacionEnCartera") = FTbl("OperacionEnCartera").ToString
                        FNTblRgt("ConfiguracionImpresion") = FTbl("ConfiguracionImpresion").ToString
                        FNTblRgt("TipoImpresora") = FTbl("TipoImpresora").ToString
                        FNTblRgt("ConPrevisualizar") = FTbl("ConPrevisualizar").ToString
                        FNTblRgt("Copias") = FTbl("Copias").ToString
                        FNTblRgt("ImporteTotal") = Val(FnFormulaNumeroComaPorPunto(TexImporteTotal.Text))
                        FNTblRgt("Usuario") = UsuarioActual
                        FNTblRgt("ObservacionGral") = TexObservacion.Text
                        ' nueva fila a la tabla
                        TTblRgt.Rows.Add(FNTblRgt)
                        ' datos en la base
                        BDTblRgt.Update(TTblRgt)
                        TTblRgt.AcceptChanges()
                        ' El registro del comprobate fue creado
                        ' Registrar en saldos en caso necesario
                        ' ATENCION: EN CASO DE TENER IMPUTAR COMPROBANTE DE PRODUCTO, NO SE REGISTRA EN CTA CTE, SINO CADA COMPROBANTE IMPUTADO POR SEPARADO
                        If Not CBool(FTbl("ConImputarProducto").ToString) Then
                            ' Imputar CD ya que no tiene imputacion con CP
                            If CmbClienteProveedorBanco.Enabled Then
                                GlbClienteProveedorBancoES = CmbClienteProveedorBanco.Text
                            Else
                                GlbClienteProveedorBancoES = "Entrada/Salida"
                            End If
                            GlbPtoVtaComprobanteDinero = CInt(TexPuntoVenta.Text)
                            GlbNumeroComprobanteDinero = CLng(TexNumero.Text)
                            GlbReferenciaComprobanteDinero = TexReferencia.Text
                            GlbNombreComprobanteDinero = CmbComprobante.Text
                            GlbConImputarComprobanteDinero = CBool(FTbl("ConImputarProducto").ToString)
                            GlbLetraComprobanteDinero = CmbLetra.Text
                            SubRegistrarCDCtaCteSinCP(FTbl, Val(FnFormulaNumeroComaPorPunto(TexImporteTotal.Text)), CDate(TexFecha.Text), Continuar)
                        End If
                        ' ATENCION: 14/06/2008 NO CONTINUAR EN CASO DE ERROR MAS ARRIBA: HECHO
                        If Continuar Then
                            ' Diferenciar entre Recepcion de valores o no, y imputación de comprobantes de productos o no
                            GlbCancelar = False
                            If CBool(FTbl("ConRecepciónValores").ToString) Then
                                ' Tiene recepción de valores
                                ' Llamar vantana ESValores
                                Dim FrmIDValorEconomico As New ICDValorEconomico
                                ' variables a ventana
                                GlbNombreComprobanteDinero = CmbComprobante.Text
                                If CmbClienteProveedorBanco.Enabled Then
                                    GlbClienteProveedorBancoES = CmbClienteProveedorBanco.Text
                                Else
                                    GlbClienteProveedorBancoES = "Entrada/Salida"
                                End If
                                GlbPtoVtaComprobanteDinero = CInt(TexPuntoVenta.Text)
                                GlbNumeroComprobanteDinero = CLng(TexNumero.Text)
                                GlbReferenciaComprobanteDinero = TexReferencia.Text
                                ' Llamar ventana
                                FrmIDValorEconomico.ShowDialog()
                            End If
                            ' ATENCION: CANCELAR EN CASO DE HABER SALIDO MAL RECEPCION DE VALORES
                            If GlbCancelar Then
                                ' Hubo error en los datos de cuentas corrientes. Estamos en problemas
                                ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
                                MessageBox.Show(CmtFalloCreado & Err.Description, _
                                                CmtTituloMensaje, _
                                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                                ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                                SubCancelarComprobanteDinero()
                            Else
                                If CBool(FTbl("ConImputarProducto").ToString) Then
                                    ' Tiene imputar producto
                                    ' Llamar IComprobanteProducto
                                    Dim FrmICDComprobanteProducto As New ICDComprobanteProducto
                                    ' variables a ventana
                                    GlbNombreComprobanteDinero = CmbComprobante.Text
                                    GlbConImputarComprobanteDinero = CBool(FTbl("ConImputarProducto").ToString)
                                    GlbClienteProveedorBancoES = CmbClienteProveedorBanco.Text
                                    GlbPtoVtaComprobanteDinero = CInt(TexPuntoVenta.Text)
                                    GlbNumeroComprobanteDinero = CLng(TexNumero.Text)
                                    GlbLetraComprobanteDinero = CmbLetra.Text
                                    GlbReferenciaComprobanteDinero = TexReferencia.Text
                                    GlbFechaComprobanteDinero = CDate(TexFecha.Text)
                                    ' ventana
                                    FrmICDComprobanteProducto.ShowDialog()
                                End If
                                ' ATENCION: CANCELAR EN CASO DE HABER SALIDO MAL IMPUTAR CP
                                If GlbCancelar Then
                                    ' Hubo error en los datos de cuentas corrientes. Estamos en problemas
                                    ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
                                    ' ATENCION: EL MENSAJE DE ERROR APARECE EN FrmICDComprobanteProducto
                                    'MessageBox.Show(CmtFalloCreado & Err.Description, _
                                    '                CmtTituloMensaje, _
                                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                                    SubCancelarComprobanteDinero()
                                Else
                                    ' El proceso de cambio de numeración se lo deja como última acción ya que si sale mal algo antes no se cambia la numeración
                                    ' En caso de tener numeración automática cambiar por un número mas
                                    SubIncrementarNumeracionCD(CmbComprobante.Text, Continuar)
                                    ' Imprimir las copias configuradas en caso de no haber error en numeración
                                    If Continuar Then
                                        ' Imprimir según configuración
                                        If FTbl("ConfiguracionImpresion").ToString = "Pregunta" Then
                                            ' Pregunta si se imprime o no comprobante
                                            If MessageBox.Show(CmtImprimirComprobante, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                                                ' Imprimir comprobante
                                                GlbPtoVtaComprobanteDinero = CInt(TexPuntoVenta.Text)
                                                GlbNumeroComprobanteDinero = CLng(TexNumero.Text)
                                                SubConfigurarImpresionCD(InformacionImpresion, CmbClienteProveedorBanco, CmbComprobante)
                                                If Not GlbCancelar Then
                                                    SubImprimirComprobante()
                                                Else
                                                    ' Hubo error en la ventana llamada FrmICPComprobanteProducto
                                                    MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                                                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                    ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                                                    SubCancelarComprobanteDinero()
                                                End If
                                            End If
                                        ElseIf FTbl("ConfiguracionImpresion").ToString = "Imprime" Then
                                            ' Imprimir comprobante
                                            GlbPtoVtaComprobanteDinero = CInt(TexPuntoVenta.Text)
                                            GlbNumeroComprobanteDinero = CLng(TexNumero.Text)
                                            SubConfigurarImpresionCD(InformacionImpresion, CmbClienteProveedorBanco, CmbComprobante)
                                            If Not GlbCancelar Then
                                                SubImprimirComprobante()
                                            Else
                                                ' Hubo error en la ventana llamada FrmICPComprobanteProducto
                                                MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                                                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
                                                SubCancelarComprobanteDinero()
                                            End If
                                        End If
                                        ' Cerrar
                                        Close()
                                    End If
                                End If
                            End If
                        End If
                    End If
                    Cursor = Cursors.Default
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Cancelar el comprobante
            SubCancelarComprobanteDinero()
        End Try
    End Sub

    Private Sub SubCancelarComprobanteDinero()
        Try
            ' comprobante
            'On Error Resume Next
            ' Borrar valores
            If CmbClienteProveedorBanco.Enabled Then
                SubAbrirTblBDRgt4("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            Else
                SubAbrirTblBDRgt4("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = 'Entrada/Salida'")
            End If
            'On Error GoTo 0
            SubEliminarRegistrosTbl(TTblRgt4, BDTblRgt4)
            'On Error Resume Next
            ' Borrar valores en cartera
            If CmbClienteProveedorBanco.Enabled Then
                SubAbrirTblBDRgt4("SELECT * FROM VTipoValorCarteraVigente WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            Else
                SubAbrirTblBDRgt4("SELECT * FROM VTipoValorCarteraVigente WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = 'Entrada/Salida'")
            End If
            'On Error GoTo 0
            SubEliminarRegistrosTbl(TTblRgt4, BDTblRgt4)
            'On Error Resume Next
            If CmbClienteProveedorBanco.Enabled Then
                ' Saber si el movimiento es con banco, cliente, o proveedor
                SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "'")
                Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
                If FTblRgt4("MovimientoConCartera").ToString = "Cliente" Then
                    ' Con clientes
                    ' base registro para cuenta corriente
                    SubAbrirTblBDRgt3("SELECT * FROM VCtaCteCliente WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & TexPuntoVenta.Text & " AND NumeroComprobanteDineroProducto = " & TexNumero.Text & " AND NombreClienteDineroProducto = '" & GlbClienteProveedorBancoES & "'")
                ElseIf FTblRgt4("MovimientoConCartera").ToString = "Proveedor" Then
                    ' Con proveedores
                    ' base registro para cuenta corriente
                    SubAbrirTblBDRgt3("SELECT * FROM VCtaCteProveedor WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & TexPuntoVenta.Text & " AND NumeroComprobanteDineroProducto = " & TexNumero.Text & " AND NombreProveedorDineroProducto = '" & GlbClienteProveedorBancoES & "'")
                ElseIf FTblRgt4("MovimientoConCartera").ToString = "Banco" Then
                    ' Con bancos
                    ' base registro para cuenta corriente
                    SubAbrirTblBDRgt3("SELECT * FROM VCtaCteBanco WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND NombreBanco = '" & GlbClienteProveedorBancoES & "'")
                End If
                'On Error GoTo 0
                SubEliminarRegistrosTbl(TTblRgt3, BDTblRgt3)
                'On Error Resume Next
            End If
            ' Borrar el comorobante de dinero
            If CmbClienteProveedorBanco.Enabled Then
                SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "'")
            Else
                SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND ClienteProveedorBancoES = 'Entrada/Salida'")
            End If
            'On Error GoTo 0
            SubEliminarRegistrosTbl(TTblRgt4, BDTblRgt4)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubImprimirComprobante()
        Try
            ' comprobante
            If CmbClienteProveedorBanco.Enabled Then
                SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "'")
            Else
                SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & TexPuntoVenta.Text & " AND NumeroComprobante = " & TexNumero.Text & " AND ClienteProveedorBancoES = 'Entrada/Salida'")
            End If
            ' Generar registro
            Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
            ' impresora configurada
            PrintDocumento.PrinterSettings.PrinterName = FTblRgt4("TipoImpresora").ToString
            ' Saber si hay o no previsualización
            If CBool(FTblRgt4("ConPrevisualizar").ToString) Then
                ' Con previsualización
                Dim ppd As New PrintPreviewDialog
                With ppd
                    .Document = PrintDocumento
                    .Text = CmtTituloMensaje
                    .Icon = New System.Drawing.Icon(Application.StartupPath & "\MundoTec.ico")
                    .ShowDialog()
                End With
            Else
                ' Sin previsualización
                Dim pd As New PrintDialog
                With pd
                    .Document = PrintDocumento
                    .AllowSomePages = True
                    If .ShowDialog = DialogResult.OK Then PrintDocumento.Print()
                End With
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub EComprobanteDinero_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero ORDER BY NombreComprobanteDinero")
            ' combinada comprobante de dinero
            CmbComprobante.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreComprobanteDinero").ToString = CmtCDCompensacion Then CmbComprobante.Items.Add(FTbl("NombreComprobanteDinero").ToString)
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

    Private Sub SubLimpiarTexComprobanteDinero()
        CmbLetra.SelectedIndex = -1
        TexReferencia.Text = ""
        TexNumero.Text = ""
        TexPuntoVenta.Text = "0"
    End Sub

    Private Sub CmbComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobante.SelectedIndexChanged
        Dim Fecha As DateTime = Now
        Dim Ciclo As Int32
        Try
            ' En caso de no ser nulo, pasar valores a pantalla
            If CmbComprobante.Text <> "" And Not CambioInterno Then
                ' De acuerdo al comprobante seleccionado configurar clientes, proveedores, bancos, entradas/salidas
                ' Inicializar datos controles
                SubLimpiarTexComprobanteDinero()
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                CmbClienteProveedorBanco.Text = ""
                ' De acuerdo al movimiento en cartera llenar combinada
                If FTbl("MovimientoConCartera").ToString = "Cliente" Then
                    EqtClienteProveedorBanco.Text = "Cliente :"
                    ' clientes
                    SubAbrirTblBD2("SELECT * FROM VCliente")
                    ' combinada
                    CmbClienteProveedorBanco.Items.Clear()
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        CmbClienteProveedorBanco.Items.Add(FTbl2("NombreCliente").ToString)
                    Next
                ElseIf FTbl("MovimientoConCartera").ToString = "Proveedor" Then
                    EqtClienteProveedorBanco.Text = "Proveedor :"
                    ' proveedores
                    SubAbrirTblBD2("SELECT * FROM VProveedor")
                    ' combinada
                    CmbClienteProveedorBanco.Items.Clear()
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbClienteProveedorBanco.Items.Add(FTbl2("NombreProveedor").ToString)
                    Next
                ElseIf FTbl("MovimientoConCartera").ToString = "Banco" Then
                    EqtClienteProveedorBanco.Text = "Banco o caja :"
                    ' banco
                    SubAbrirTblBD2("SELECT * FROM VBanco")
                    ' combinada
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
                End If
                ' Indicar referncia
                TexReferencia.Text = FTbl("Referencia").ToString
                CmbLetra.Text = FTbl("Letra").ToString
                ' Ver tema numeración
                TexPuntoVenta.Text = FnNumeroTexPuntoVenta(CmbComprobante.Text, CD)
                TexNumero.Text = FnNumeroTexNumero(CmbComprobante.Text, CD)
                ' Colocar fecha
                TexFecha.Text = Fecha.ToString("d")
                Cursor = Cursors.Default
            End If
            ' Activar el botón seguir/terminar en caso de estár seleccionado el comprobante
            If CmbComprobante.Text <> "" Then
                BtnSiguienteTerminar.Enabled = True
            Else
                BtnSiguienteTerminar.Enabled = True
            End If
            ' Indicar selección
            SeleccionComprobanteDinero = CmbComprobante.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbClienteProveedorBanco_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbClienteProveedorBanco.SelectedIndexChanged
        SubClienteProveedorBloqueo(CmbClienteProveedorBanco, EqtClienteProveedorBanco, Me)
    End Sub

    Private Sub TexPuntoVenta_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPuntoVenta.KeyPress
        SubCondicionNumeroEntero(TexPuntoVenta, e.KeyChar)
    End Sub

    Private Sub TexNumero_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexNumero.KeyPress
        SubCondicionNumeroEntero(TexNumero, e.KeyChar)
    End Sub

    Private Sub CmbClienteProveedorBanco_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbClienteProveedorBanco.KeyUp
        Dim Ciclo As Int32
        Try
            If EqtClienteProveedorBanco.Text = "Cliente :" Then
                ' clientes
                If CmbClienteProveedorBanco.Text <> "" Then
                    ' Selección
                    SubAbrirTblBD2("SELECT * FROM VCliente WHERE NombreCliente LIKE '%" & CmbClienteProveedorBanco.Text & "%'")
                Else
                    ' Todos
                    SubAbrirTblBD2("SELECT * FROM VCliente")
                End If
                ' combinada
                CmbClienteProveedorBanco.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    CmbClienteProveedorBanco.Items.Add(FTbl2("NombreCliente").ToString)
                Next
                CmbClienteProveedorBanco.SelectionStart = CmbClienteProveedorBanco.Text.Length
            ElseIf EqtClienteProveedorBanco.Text = "Proveedor :" Then
                ' proveedores
                If CmbClienteProveedorBanco.Text <> "" Then
                    ' Selección
                    SubAbrirTblBD2("SELECT * FROM VProveedor WHERE NombreProveedor LIKE '%" & CmbClienteProveedorBanco.Text & "%'")
                Else
                    ' Todos
                    SubAbrirTblBD2("SELECT * FROM VProveedor")
                End If
                ' combinada
                CmbClienteProveedorBanco.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    If Not (FTbl2("NombreProveedor").ToString = SinProveedor Or FTbl2("NombreProveedor").ToString = UsualmenteProducido) Then CmbClienteProveedorBanco.Items.Add(FTbl2("NombreProveedor").ToString)
                Next
                CmbClienteProveedorBanco.SelectionStart = CmbClienteProveedorBanco.Text.Length
            ElseIf EqtClienteProveedorBanco.Text = "Banco :" Then
                ' banco
                If CmbClienteProveedorBanco.Text <> "" Then
                    ' Selección
                    SubAbrirTblBD2("SELECT * FROM VBanco WHERE NombreBanco LIKE '%" & CmbClienteProveedorBanco.Text & "%'")
                Else
                    ' Todos
                    SubAbrirTblBD2("SELECT * FROM VBanco")
                End If
                ' combinada
                CmbClienteProveedorBanco.Items.Clear()
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    CmbClienteProveedorBanco.Items.Add(FTbl2("NombreBanco").ToString)
                Next
                CmbClienteProveedorBanco.SelectionStart = CmbClienteProveedorBanco.Text.Length
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexPuntoVenta_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TexPuntoVenta.KeyUp
        If TexPuntoVenta.Text = "" Then TexPuntoVenta.Text = "0"
    End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32

        Static intCurrentChar As Int32
        ' Initialize the font to be used for printing.
        Dim font8 As New Font("Courier New", 8)
        Dim font25 As New Font("Times New Roman", 25, FontStyle.Bold)

        Dim intPrintAreaHeight, intPrintAreaWidth, marginLeft, marginTop As Int32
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

        ' ATENCION: SE AGREGA EL 3 POR SALTO DE PAGINA
        Do While intCurrentChar + 3 < InformacionImpresion.Length

            Pagina += 1

            ' ATENCION: MODIFICAMOS PARA SALTO DE PAGINA
            'e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1), font8, _
            '                   New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
            '                   intCharsFitted, intLinesFilled)
            e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1, InStr(intCurrentChar + 2, InformacionImpresion, "Firma autorizado/a") - intCurrentChar + 17), font8, _
                        New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
                        intCharsFitted, intLinesFilled)

            If (Pagina >= PrintDocumento.PrinterSettings.FromPage And Pagina <= PrintDocumento.PrinterSettings.ToPage) Or PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then

                ' Print the text to the page.
                ' ATENCION: MODIFICAMOS PARA SALTO DE PAGINA
                'e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)
                e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1, InStr(intCurrentChar + 2, InformacionImpresion, "Firma autorizado/a") - intCurrentChar + 17), font8, Brushes.Black, rectPrintingArea, fmt)

                intCurrentChar += intCharsFitted

                Exit Do

            End If
            intCurrentChar += intCharsFitted

        Loop
        ' HasMorePages tells the printing module whether another PrintPage event
        ' should be fired.
        ' ATENCION: SE AGREGA EL 3 POR SALTO DE PAGINA
        If PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
            If intCurrentChar + 3 < InformacionImpresion.Length Then
                e.HasMorePages = True
            Else
                e.HasMorePages = False
                ' You must explicitly reset intCurrentChar as it is static.
                intCurrentChar = 0
                Pagina = 0
                Cursor = Cursors.Default
            End If
        Else
            If intCurrentChar + 3 < InformacionImpresion.Length And Pagina < PrintDocumento.PrinterSettings.ToPage Then
                e.HasMorePages = True
            Else
                e.HasMorePages = False
                ' You must explicitly reset intCurrentChar as it is static.
                intCurrentChar = 0
                Pagina = 0
                Cursor = Cursors.Default
            End If
        End If
    End Sub

    Private Sub EComprobanteDinero_VisibleChanged(sender As Object, e As System.EventArgs) Handles Me.VisibleChanged
        CmbClienteProveedorBanco.Items.Clear()
        'CmbComprobante.Items.Clear()
        TexObservacion.Clear()
        SubLimpiarTexComprobanteDinero()
    End Sub

End Class
