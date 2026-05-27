Public Class ICDComprobanteProducto
    Inherits System.Windows.Forms.Form
    Private lvwColumnSorter As ListViewColumnSorter

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
        ' Crear una instancia de una ordenación de columna ListView y asignarla 
        ' al control ListView. 
        lvwColumnSorter = New ListViewColumnSorter
        Me.TblComprobanteProducto.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents DisImputar As System.Windows.Forms.GroupBox
    Friend WithEvents EqtImporteImputar As System.Windows.Forms.Label
    Friend WithEvents TexImporteImputar As System.Windows.Forms.TextBox
    Friend WithEvents EqtComprobanteImputar As System.Windows.Forms.Label
    Friend WithEvents CmbComprobanteImputar As System.Windows.Forms.ComboBox
    Friend WithEvents BtnEliminarImputar As System.Windows.Forms.Button
    Friend WithEvents EqtImporteComprobante As System.Windows.Forms.Label
    Friend WithEvents TexImporteComprobante As System.Windows.Forms.TextBox
    Friend WithEvents BtnImputar As System.Windows.Forms.Button
    Friend WithEvents EqtFechaComprobante As System.Windows.Forms.Label
    Friend WithEvents TexFechaComprobante As System.Windows.Forms.TextBox
    Friend WithEvents EqtComprobanteRegistro As System.Windows.Forms.Label
    Friend WithEvents EqtComprobanteCliente As System.Windows.Forms.Label
    Friend WithEvents TblComprobanteProducto As System.Windows.Forms.ListView
    Friend WithEvents BtnTerminar As System.Windows.Forms.Button
    Friend WithEvents BtnModificarImputar As System.Windows.Forms.Button
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen2 As System.Windows.Forms.PictureBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents TexImporteFaltante As System.Windows.Forms.TextBox
    Friend WithEvents EqtImporteFaltante As System.Windows.Forms.Label
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents CmbNroComprobanteClienteProveedor As System.Windows.Forms.ComboBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.DisImputar = New System.Windows.Forms.GroupBox()
        Me.EqtFechaComprobante = New System.Windows.Forms.Label()
        Me.TexFechaComprobante = New System.Windows.Forms.TextBox()
        Me.EqtImporteComprobante = New System.Windows.Forms.Label()
        Me.TexImporteComprobante = New System.Windows.Forms.TextBox()
        Me.CmbNroComprobanteClienteProveedor = New System.Windows.Forms.ComboBox()
        Me.EqtComprobanteCliente = New System.Windows.Forms.Label()
        Me.EqtImporteImputar = New System.Windows.Forms.Label()
        Me.TexImporteImputar = New System.Windows.Forms.TextBox()
        Me.EqtComprobanteImputar = New System.Windows.Forms.Label()
        Me.CmbComprobanteImputar = New System.Windows.Forms.ComboBox()
        Me.BtnEliminarImputar = New System.Windows.Forms.Button()
        Me.BtnImputar = New System.Windows.Forms.Button()
        Me.Imagen3 = New System.Windows.Forms.PictureBox()
        Me.Imagen2 = New System.Windows.Forms.PictureBox()
        Me.Imagen1 = New System.Windows.Forms.PictureBox()
        Me.TblComprobanteProducto = New System.Windows.Forms.ListView()
        Me.EqtComprobanteRegistro = New System.Windows.Forms.Label()
        Me.BtnTerminar = New System.Windows.Forms.Button()
        Me.BtnModificarImputar = New System.Windows.Forms.Button()
        Me.TexImporteFaltante = New System.Windows.Forms.TextBox()
        Me.EqtImporteFaltante = New System.Windows.Forms.Label()
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.DisImputar.SuspendLayout()
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Imagen2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'DisImputar
        '
        Me.DisImputar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisImputar.Controls.Add(Me.EqtFechaComprobante)
        Me.DisImputar.Controls.Add(Me.TexFechaComprobante)
        Me.DisImputar.Controls.Add(Me.EqtImporteComprobante)
        Me.DisImputar.Controls.Add(Me.TexImporteComprobante)
        Me.DisImputar.Controls.Add(Me.CmbNroComprobanteClienteProveedor)
        Me.DisImputar.Controls.Add(Me.EqtComprobanteCliente)
        Me.DisImputar.Controls.Add(Me.EqtImporteImputar)
        Me.DisImputar.Controls.Add(Me.TexImporteImputar)
        Me.DisImputar.Controls.Add(Me.EqtComprobanteImputar)
        Me.DisImputar.Controls.Add(Me.CmbComprobanteImputar)
        Me.DisImputar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImputar.Location = New System.Drawing.Point(16, 16)
        Me.DisImputar.Name = "DisImputar"
        Me.DisImputar.Size = New System.Drawing.Size(424, 192)
        Me.DisImputar.TabIndex = 193
        Me.DisImputar.TabStop = False
        Me.DisImputar.Text = "Imputar a comprobantes de productos"
        '
        'EqtFechaComprobante
        '
        Me.EqtFechaComprobante.AutoSize = True
        Me.EqtFechaComprobante.Location = New System.Drawing.Point(8, 88)
        Me.EqtFechaComprobante.Name = "EqtFechaComprobante"
        Me.EqtFechaComprobante.Size = New System.Drawing.Size(108, 13)
        Me.EqtFechaComprobante.TabIndex = 208
        Me.EqtFechaComprobante.Text = "Fecha comprobante :"
        '
        'TexFechaComprobante
        '
        Me.TexFechaComprobante.Location = New System.Drawing.Point(168, 88)
        Me.TexFechaComprobante.Name = "TexFechaComprobante"
        Me.TexFechaComprobante.ReadOnly = True
        Me.TexFechaComprobante.Size = New System.Drawing.Size(128, 20)
        Me.TexFechaComprobante.TabIndex = 207
        Me.TexFechaComprobante.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtImporteComprobante
        '
        Me.EqtImporteComprobante.AutoSize = True
        Me.EqtImporteComprobante.Location = New System.Drawing.Point(8, 120)
        Me.EqtImporteComprobante.Name = "EqtImporteComprobante"
        Me.EqtImporteComprobante.Size = New System.Drawing.Size(113, 13)
        Me.EqtImporteComprobante.TabIndex = 206
        Me.EqtImporteComprobante.Text = "Importe comprobante :"
        '
        'TexImporteComprobante
        '
        Me.TexImporteComprobante.Location = New System.Drawing.Point(168, 120)
        Me.TexImporteComprobante.Name = "TexImporteComprobante"
        Me.TexImporteComprobante.ReadOnly = True
        Me.TexImporteComprobante.Size = New System.Drawing.Size(128, 20)
        Me.TexImporteComprobante.TabIndex = 205
        Me.TexImporteComprobante.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CmbNroComprobanteClienteProveedor
        '
        Me.CmbNroComprobanteClienteProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbNroComprobanteClienteProveedor.Location = New System.Drawing.Point(112, 56)
        Me.CmbNroComprobanteClienteProveedor.Name = "CmbNroComprobanteClienteProveedor"
        Me.CmbNroComprobanteClienteProveedor.Size = New System.Drawing.Size(296, 21)
        Me.CmbNroComprobanteClienteProveedor.TabIndex = 1
        '
        'EqtComprobanteCliente
        '
        Me.EqtComprobanteCliente.AutoSize = True
        Me.EqtComprobanteCliente.Location = New System.Drawing.Point(8, 56)
        Me.EqtComprobanteCliente.Name = "EqtComprobanteCliente"
        Me.EqtComprobanteCliente.Size = New System.Drawing.Size(90, 13)
        Me.EqtComprobanteCliente.TabIndex = 203
        Me.EqtComprobanteCliente.Text = "Selec. comprob. :"
        '
        'EqtImporteImputar
        '
        Me.EqtImporteImputar.AutoSize = True
        Me.EqtImporteImputar.Location = New System.Drawing.Point(8, 160)
        Me.EqtImporteImputar.Name = "EqtImporteImputar"
        Me.EqtImporteImputar.Size = New System.Drawing.Size(111, 13)
        Me.EqtImporteImputar.TabIndex = 192
        Me.EqtImporteImputar.Text = "Importe a imputar (R) :"
        '
        'TexImporteImputar
        '
        Me.TexImporteImputar.Location = New System.Drawing.Point(168, 160)
        Me.TexImporteImputar.Name = "TexImporteImputar"
        Me.TexImporteImputar.Size = New System.Drawing.Size(128, 20)
        Me.TexImporteImputar.TabIndex = 2
        Me.TexImporteImputar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtComprobanteImputar
        '
        Me.EqtComprobanteImputar.AutoSize = True
        Me.EqtComprobanteImputar.Location = New System.Drawing.Point(8, 24)
        Me.EqtComprobanteImputar.Name = "EqtComprobanteImputar"
        Me.EqtComprobanteImputar.Size = New System.Drawing.Size(81, 13)
        Me.EqtComprobanteImputar.TabIndex = 186
        Me.EqtComprobanteImputar.Text = "Tipo comprob. :"
        '
        'CmbComprobanteImputar
        '
        Me.CmbComprobanteImputar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobanteImputar.Location = New System.Drawing.Point(112, 24)
        Me.CmbComprobanteImputar.Name = "CmbComprobanteImputar"
        Me.CmbComprobanteImputar.Size = New System.Drawing.Size(296, 21)
        Me.CmbComprobanteImputar.Sorted = True
        Me.CmbComprobanteImputar.TabIndex = 0
        '
        'BtnEliminarImputar
        '
        Me.BtnEliminarImputar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEliminarImputar.Enabled = False
        Me.BtnEliminarImputar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnEliminarImputar.Location = New System.Drawing.Point(456, 152)
        Me.BtnEliminarImputar.Name = "BtnEliminarImputar"
        Me.BtnEliminarImputar.Size = New System.Drawing.Size(112, 24)
        Me.BtnEliminarImputar.TabIndex = 6
        Me.BtnEliminarImputar.Text = "&Eliminar datos"
        '
        'BtnImputar
        '
        Me.BtnImputar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnImputar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImputar.Location = New System.Drawing.Point(456, 48)
        Me.BtnImputar.Name = "BtnImputar"
        Me.BtnImputar.Size = New System.Drawing.Size(112, 24)
        Me.BtnImputar.TabIndex = 4
        Me.BtnImputar.Text = "&Alta de Imputación"
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(496, 184)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 222
        Me.Imagen3.TabStop = False
        '
        'Imagen2
        '
        Me.Imagen2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen2.Location = New System.Drawing.Point(496, 88)
        Me.Imagen2.Name = "Imagen2"
        Me.Imagen2.Size = New System.Drawing.Size(32, 32)
        Me.Imagen2.TabIndex = 223
        Me.Imagen2.TabStop = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(496, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 224
        Me.Imagen1.TabStop = False
        '
        'TblComprobanteProducto
        '
        Me.TblComprobanteProducto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblComprobanteProducto.Location = New System.Drawing.Point(16, 232)
        Me.TblComprobanteProducto.MultiSelect = False
        Me.TblComprobanteProducto.Name = "TblComprobanteProducto"
        Me.TblComprobanteProducto.Size = New System.Drawing.Size(424, 96)
        Me.TblComprobanteProducto.TabIndex = 3
        Me.TblComprobanteProducto.UseCompatibleStateImageBehavior = False
        Me.TblComprobanteProducto.View = System.Windows.Forms.View.Details
        '
        'EqtComprobanteRegistro
        '
        Me.EqtComprobanteRegistro.AutoSize = True
        Me.EqtComprobanteRegistro.Location = New System.Drawing.Point(24, 216)
        Me.EqtComprobanteRegistro.Name = "EqtComprobanteRegistro"
        Me.EqtComprobanteRegistro.Size = New System.Drawing.Size(197, 13)
        Me.EqtComprobanteRegistro.TabIndex = 226
        Me.EqtComprobanteRegistro.Text = "Comprobantes de productos imputados :"
        '
        'BtnTerminar
        '
        Me.BtnTerminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnTerminar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnTerminar.Location = New System.Drawing.Point(456, 216)
        Me.BtnTerminar.Name = "BtnTerminar"
        Me.BtnTerminar.Size = New System.Drawing.Size(112, 32)
        Me.BtnTerminar.TabIndex = 7
        Me.BtnTerminar.Text = "&Terminar"
        '
        'BtnModificarImputar
        '
        Me.BtnModificarImputar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificarImputar.Enabled = False
        Me.BtnModificarImputar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificarImputar.Location = New System.Drawing.Point(456, 120)
        Me.BtnModificarImputar.Name = "BtnModificarImputar"
        Me.BtnModificarImputar.Size = New System.Drawing.Size(112, 24)
        Me.BtnModificarImputar.TabIndex = 5
        Me.BtnModificarImputar.Text = "&Modificar datos"
        '
        'TexImporteFaltante
        '
        Me.TexImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexImporteFaltante.Location = New System.Drawing.Point(184, 336)
        Me.TexImporteFaltante.Name = "TexImporteFaltante"
        Me.TexImporteFaltante.ReadOnly = True
        Me.TexImporteFaltante.Size = New System.Drawing.Size(256, 20)
        Me.TexImporteFaltante.TabIndex = 230
        '
        'EqtImporteFaltante
        '
        Me.EqtImporteFaltante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtImporteFaltante.AutoSize = True
        Me.EqtImporteFaltante.Location = New System.Drawing.Point(24, 336)
        Me.EqtImporteFaltante.Name = "EqtImporteFaltante"
        Me.EqtImporteFaltante.Size = New System.Drawing.Size(132, 13)
        Me.EqtImporteFaltante.TabIndex = 231
        Me.EqtImporteFaltante.Text = "Importe faltante a imputar :"
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(456, 256)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(120, 104)
        Me.DisComentario.TabIndex = 227
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(104, 80)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Puede editar valores ya ingresados, seleccionandolos de la lista de comprobantes." & _
    ""
        '
        'ICDComprobanteProducto
        '
        Me.AcceptButton = Me.BtnImputar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(584, 374)
        Me.ControlBox = False
        Me.Controls.Add(Me.EqtImporteFaltante)
        Me.Controls.Add(Me.TexImporteFaltante)
        Me.Controls.Add(Me.EqtComprobanteRegistro)
        Me.Controls.Add(Me.BtnModificarImputar)
        Me.Controls.Add(Me.BtnTerminar)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.TblComprobanteProducto)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.Imagen2)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.BtnEliminarImputar)
        Me.Controls.Add(Me.BtnImputar)
        Me.Controls.Add(Me.DisImputar)
        Me.Name = "ICDComprobanteProducto"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Imputar comprobantes de productos en comprobantes de dinero"
        Me.DisImputar.ResumeLayout(False)
        Me.DisImputar.PerformLayout()
        CType(Me.Imagen3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Imagen2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim MismaDeduccion As Boolean

    Private Sub IComprobanteProducto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Ciclo As Int32
        Try
            ' Icono ventana
            SubIconVentana(Me, "money")
            SubIcon(Imagen1, "Hard Drive")
            SubIcon(Imagen2, "Documents")
            SubIcon(Imagen3, "money")
            ' Inicializar lista
            With TblComprobanteProducto
                .FullRowSelect = True
                .Columns.Add("Tipo comprobante", 160, HorizontalAlignment.Left)
                .Columns.Add("Número", 95, HorizontalAlignment.Left)
                .Columns.Add("Importe", 100, HorizontalAlignment.Right)
            End With
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProducto WHERE ConImputarProducto = False")
            SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
            ' combinada comprobante de producto
            CmbComprobanteImputar.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbComprobanteImputar.Items.Add(FTbl("NombreComprobanteProducto").ToString)
            Next
            ' Indicar valor a imputar
            TexImporteFaltante.Text = FTblRgt2("ImporteTotal").ToString
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbComprobanteImputar_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobanteImputar.SelectedIndexChanged
        ' comprobantes de dinero del tipo seleccionado de ese cliente
        Dim Ciclo As Int32
        Try
            If CmbComprobanteImputar.Text <> "" Then
                ' Limpiar pantalla
                SubLimpiarTex()
                ' Abrimos los CPs posibles de imputación
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobanteImputar.Text & "' AND ClienteProveedor = '" & GlbClienteProveedorBancoES & "'")
                ' Abrimos CD que se está emitiendo
                SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
                Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
                ' combinada comprobante de producto
                CmbNroComprobanteClienteProveedor.Items.Clear()
                For Ciclo = 0 To TTblRgt.Rows.Count - 1
                    Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                    Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
                    Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
                    ' ATENCION: SI ES UNA FACTURA Y NOTA DE DEBITO NO IMPORTA EL IMPORTE A PAGAR
                    '           EL TEMA ES SI SON LAS DOS LA MISMA DEDUCCION
                    If (FTblRgt("DeduccionCtaCte").ToString = "Debito" And FTblRgt2("OperacionEnCartera").ToString = "Resta") Or (FTblRgt("DeduccionCtaCte").ToString = "Credito" And FTblRgt2("OperacionEnCartera").ToString = "Suma") Then
                        ' Son igual deducción no importa total a pagar
                        If CBool(FTblRgt("Valorizable").ToString) Then CmbNroComprobanteClienteProveedor.Items.Add(FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
                    Else
                        ' Son distinta deducción importa total a pagar
                        If CBool(FTblRgt("Valorizable").ToString) And Val(FnFormulaNumeroComaPorPunto(FTblRgt("TotalAPagar").ToString)) > 0 Then CmbNroComprobanteClienteProveedor.Items.Add(FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbNroComprobanteClienteProveedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbNroComprobanteClienteProveedor.SelectedIndexChanged
        ' Abrir comprobante de producto seleccionado
        Try
            If CmbNroComprobanteClienteProveedor.Text <> "" Then
                ' Abrimos CP a imputar
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobanteImputar.Text & "' AND ClienteProveedor = '" & GlbClienteProveedorBancoES & "' AND NumeroComprobante = " & Mid(CmbNroComprobanteClienteProveedor.Text, InStr(CmbNroComprobanteClienteProveedor.Text, Guion) + 1) & " AND PtoVtaComprobante = " & CmbNroComprobanteClienteProveedor.Text.Substring(InStr(CmbNroComprobanteClienteProveedor.Text, Separador) + 2, CmbNroComprobanteClienteProveedor.Text.Length - InStr(CmbNroComprobanteClienteProveedor.Text, Guion) - 4))
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                ' Abrimos CD que se está emitiendo
                SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "'")
                Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
                TexFechaComprobante.Text = FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate)
                TexImporteComprobante.Text = FormatNumber(FTblRgt("TotalAPagar").ToString, 2)
                If (FTblRgt("DeduccionCtaCte").ToString = "Debito" And FTblRgt2("OperacionEnCartera").ToString = "Resta") Or (FTblRgt("DeduccionCtaCte").ToString = "Credito" And FTblRgt2("OperacionEnCartera").ToString = "Suma") Then
                    ' Son igual deducción no importa total a pagar
                    MismaDeduccion = True
                Else
                    ' Son distintos deducción importa total a pagar
                    MismaDeduccion = False
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnImputar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImputar.Click
        Dim Ciclo As Int32
        Dim Fila As Int32
        Dim ComprobanteYaImputado As Boolean = False
        ' el valor al control lista en caso de haber un tipo de valor seleccionado
        If CmbNroComprobanteClienteProveedor.Text = "" Then
            MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
            ' Registrar el valor en caso de haber un comprobante seleccionado
            If BtnImputar.Text = "&Habilitar nuevo" Then
                BtnEliminarImputar.Enabled = False
                BtnModificarImputar.Enabled = False
                CmbComprobanteImputar.Enabled = True
                CmbNroComprobanteClienteProveedor.Enabled = True
                BtnImputar.Text = "&Alta de Imputación"
            Else
                Cursor = Cursors.WaitCursor
                ' Verificar que no se tome dos veces el mismo comprobante
                For Ciclo = 0 To TblComprobanteProducto.Items.Count - 1
                    If TblComprobanteProducto.Items(Ciclo).SubItems(0).Text = CmbNroComprobanteClienteProveedor.Text Then
                        ComprobanteYaImputado = True
                        Exit For
                    End If
                Next
                If ComprobanteYaImputado Then
                    ' El comprobante ya fue tomado
                    MessageBox.Show(CmtCPYaImputado, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    ' Saber si no supera el importe total del comprobante
                    If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) - Val(FnFormulaNumeroComaPorPunto(TexImporteImputar.Text)) < 0 Or (Not MismaDeduccion And Val(FnFormulaNumeroComaPorPunto(TexImporteImputar.Text)) > Val(FnFormulaNumeroComaPorPunto(TexImporteComprobante.Text))) Then
                        ' El valor es mayor, no registrar
                        MessageBox.Show(CmtSuperaImputar, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        ' Ingresar valor a lista
                        Fila = TblComprobanteProducto.Items.Count - 1
                        TblComprobanteProducto.Items.Add(CmbNroComprobanteClienteProveedor.Text, Fila)
                        TblComprobanteProducto.Items(Fila + 1).SubItems.Add(CmbComprobanteImputar.Text)
                        TblComprobanteProducto.Items(Fila + 1).SubItems.Add(TexImporteImputar.Text)
                        ' Descontar de valor a imputar
                        TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) - Val(FnFormulaNumeroComaPorPunto(TexImporteImputar.Text)), 2)
                        ' Si el valor es cero, ejecutar siguiente paso
                        If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) = 0 Then BtnTerminar_Click(sender, e)
                    End If
                End If
                Cursor = Cursors.Default
            End If
        End If
    End Sub

    Private Sub BtnTerminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnTerminar.Click
        Dim Ciclo As Int32
        Dim Continuar As Boolean = True
        Dim Hora As Date
        Try
            ' Si o si es el final del comprobante
            ' Esta registrado en la tabla de comprobante de dinero y en tal caso los tipos de valores
            ' Imputar los comprobantes seleccionados en base de datos
            ' Verificar que da cero y en tal caso terminar
            ' Si no da cero preguntar si se sigue
            If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) > 0 And Continuar Then
                ' Falta imputar importe para comprobantes de producto, dar la posibilidad e imputar a cta. y imputar a cta
                If MessageBox.Show("Faltan informar comprobantes ¿Desea imputar el importe faltante a cuenta?", CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.No Then Continuar = False
            End If
            ' Continuar en caso de que es cero el importe a imputar lo quiso el usuario
            If Continuar Then
                Cursor = Cursors.WaitCursor
                For Ciclo = 0 To TblComprobanteProducto.Items.Count - 1
                    ' base registro
                    SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & TblComprobanteProducto.Items(Ciclo).SubItems(1).Text & "' AND ClienteProveedor = '" & GlbClienteProveedorBancoES & "' AND NumeroComprobante = " & Mid(TblComprobanteProducto.Items(Ciclo).Text, InStr(TblComprobanteProducto.Items(Ciclo).Text, Guion) + 1) & " AND PtoVtaComprobante = " & TblComprobanteProducto.Items(Ciclo).Text.Substring(InStr(TblComprobanteProducto.Items(Ciclo).Text, Separador) + 2, TblComprobanteProducto.Items(Ciclo).Text.Length - InStr(TblComprobanteProducto.Items(Ciclo).Text, Guion) - 4))
                    SubAbrirTblBDRgt2("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "' AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & GlbClienteProveedorBancoES & "' AND PtoVtaComprobante =" & GlbPtoVtaComprobanteDinero)
                    Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                    Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
                    ' cta corrinte de cliente o proveedor
                    ' Saber con quien es el movimiento
                    If FTblRgt2("MovimientoConCartera").ToString = "Cliente" Then
                        ' Con clientes
                        ' base registro para cuenta corriente
                        SubAbrirTblBDRgt3("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & GlbClienteProveedorBancoES & "' ORDER BY Fecha DESC, Hora DESC")
                    ElseIf FTblRgt2("MovimientoConCartera").ToString = "Proveedor" Then
                        ' Con proveedores
                        ' base registro para cuenta corriente
                        SubAbrirTblBDRgt3("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & GlbClienteProveedorBancoES & "' ORDER BY Fecha DESC, Hora DESC")
                    End If
                    '' Saber si hubo error
                    'If Not CBool(Err.Number) Then
                    '' No hubo error
                    ' ATENCION: Puede ocurrir que sea el primer registro
                    ' Registrar con saldo anterior
                    Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
                    ' Comprobante principal
                    FNTblRgt3("NombreComprobanteDineroProducto") = GlbNombreComprobanteDinero
                    FNTblRgt3("ConImputarComprobanteDineroProducto") = GlbConImputarComprobanteDinero
                    FNTblRgt3("ImporteImputadoSIM") = 0
                    FNTblRgt3("ReferenciaDineroProducto") = FTblRgt2("Referencia").ToString
                    FNTblRgt3("LetraDineroProducto") = GlbLetraComprobanteDinero
                    FNTblRgt3("PtoVtaComprobanteDineroProducto") = CInt(FTblRgt2("PtoVtaComprobante").ToString)
                    FNTblRgt3("NumeroComprobanteDineroProducto") = CLng(FTblRgt2("NumeroComprobante").ToString)
                    ' Comprobante a imputar
                    FNTblRgt3("NombreComprobanteProductoImputar") = CmbComprobanteImputar.Text
                    FNTblRgt3("ReferenciaImputar") = FTblRgt("Referencia").ToString
                    FNTblRgt3("PtoVtaComprobanteImputar") = FTblRgt("PtoVtaComprobante").ToString
                    FNTblRgt3("NumeroComprobanteImputar") = FTblRgt("NumeroComprobante").ToString
                    If FTblRgt2("MovimientoConCartera").ToString = "Cliente" Then
                        FNTblRgt3("NombreClienteDineroProducto") = GlbClienteProveedorBancoES
                        ' Colocamos el mismo cliente en producto a imputar sin imputar
                        FNTblRgt3("NombreClienteProductoImputar") = GlbClienteProveedorBancoES
                    ElseIf FTblRgt2("MovimientoConCartera").ToString = "Proveedor" Then
                        FNTblRgt3("NombreProveedorDineroProducto") = GlbClienteProveedorBancoES
                        ' Colocamos el mismo proveedor en producto a imputar sin imputar
                        FNTblRgt3("NombreProveedorProductoImputar") = GlbClienteProveedorBancoES
                    End If
                    ' Colocamos fecha
                    FNTblRgt3("Fecha") = CDate(FTblRgt2("Fecha").ToString)
                    Hora = CDate(Now.ToString("HH:mm:ss"))
                    FNTblRgt3("Hora") = Hora
                    ' Evitar que tome misma hora imputación siguiente
                    Do While Hora = CDate(Now.ToString("HH:mm:ss"))
                    Loop
                    '' Seguir si no hubo error
                    'If Not CBool(Err.Number) Then
                    ' Si hay error, es porque no hay registros
                    If TTblRgt3.Rows.Count <> 0 Then
                        Dim FTblRgt3 As DataRow = TTblRgt3.Rows(0)
                        'If Not CBool(Err.Number) Then
                        FNTblRgt3("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("SaldoPosterior").ToString))
                        ' ATENCION: VER ESTE TEMA PORQUE SERIA LA INVERSA ENTRE CLIENTES Y PROVEEDORES
                        ' ATENCION ATENCION: TODO INDICA QUE ES AL REVES ENTRE CLIENTES Y PROVEEDORES
                        ' ATENCION ATENCION LOS CREDITOS RESTAN Y LOS DEBITOS SUMAN EN LOS SALDOS
                        ' SOLUCION: DE ACUERDO LO OBSERVADO EN SOFT HUSKY Y EXELINF LOS MOVIMIENTOS SON COMO SE PROGRAMA ABAJO
                        If FTblRgt2("OperacionEnCartera").ToString = "Suma" Then
                            ' El dinero aumenta en cartera
                            FNTblRgt3("Credito") = Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                            ' ATENCION: 27/02/2009 CON ESE MULTIPLE PASAJE DE CADENA A NUMERO DA ERROR
                            ' SOLUCION: LO ELIMINAMOS
                            FNTblRgt3("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("SaldoPosterior").ToString)) - Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                        Else
                            ' El dinero disminuye en cartera
                            FNTblRgt3("Debito") = Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                            ' ATENCION: 27/02/2009 CON ESE MULTIPLE PASAJE DE CADENA A NUMERO DA ERROR
                            ' SOLUCION: LO ELIMINAMOS
                            FNTblRgt3("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("SaldoPosterior").ToString)) + Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                        End If
                    Else
                        'Err.Clear()
                        '' Hay error, no hay saldo anterior
                        ' Registrar con saldo anterior cero
                        FNTblRgt3("SaldoAnterior") = 0
                        ' ATENCION: VER ESTE TEMA PORQUE SERIA LA INVERSA ENTRE CLIENTES Y PROVEEDORES
                        ' ATENCION ATENCION: TODO INDICA QUE ES AL REVES ENTRE CLIENTES Y PROVEEDORES
                        ' ATENCION ATENCION LOS CREDITOS RESTAN Y LOS DEBITOS SUMAN EN LOS SALDOS
                        ' SOLUCION: DE ACUERDO LO OBSERVADO EN SOFT HUSKY Y EXELINF LOS MOVIMIENTOS SON COMO SE PROGRAMA ABAJO
                        If FTblRgt2("OperacionEnCartera").ToString = "Suma" Then
                            ' El dinero aumenta en cartera
                            FNTblRgt3("Credito") = Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                            FNTblRgt3("SaldoPosterior") = -Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                        Else
                            ' El dinero disminuye en cartera
                            FNTblRgt3("Debito") = Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                            FNTblRgt3("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                        End If
                    End If
                    'If Not CBool(Err.Number) Then
                    ' nueva fila a la tabla
                    TTblRgt3.Rows.Add(FNTblRgt3)
                    BDTblRgt3.Update(TTblRgt3)
                    TTblRgt3.AcceptChanges()
                    'If CBool(Err.Number) Then
                    '' El registro no fue creado. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                    'GlbCancelar = True
                    'MessageBox.Show(CmtFalloCreado & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'Continuar = False
                    'Exit For
                    'Else
                    ' Fue con éxito
                    ' ATENCION: Descontar o agregar según corresponda, la imputación del registro de comprobante de producto: HECHO
                    ' Si el comprobante a imputar y generado tiene mismo movimiento de cta cte sumar, de lo contrario restar
                    If (FTblRgt("DeduccionCtaCte").ToString = "Debito" And FTblRgt2("OperacionEnCartera").ToString = "Suma") Or (FTblRgt("DeduccionCtaCte").ToString = "Credito" And FTblRgt2("OperacionEnCartera").ToString = "Resta") Then
                        ' Los dos hacen el mismo movimiento: sumar
                        ' ATENCION: 27/02/2009 CON ESE MULTIPLE PASAJE DE CADENA A NUMERO DA ERROR ¡OJO! AL MENOS SUCEDIA EN CTA. CTE.
                        ' SOLUCION: LO ELIMINAMOS
                        'FTblRgt("TotalAPagar") = Val(FnFormulaNumeroComaPorPunto(Str(Val(FnFormulaNumeroComaPorPunto(FTblRgt("TotalAPagar").ToString)) - Val(FnFormulaNumeroComaPorPunto(ListaComprobanteProducto.Items(Ciclo).SubItems(2).Text)))))
                        FTblRgt("TotalAPagar") = Val(FnFormulaNumeroComaPorPunto(FTblRgt("TotalAPagar").ToString)) - Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                    Else
                        ' Son opuestos: restar
                        ' ATENCION: 27/02/2009 CON ESE MULTIPLE PASAJE DE CADENA A NUMERO DA ERROR ¡OJO! AL MENOS SUCEDIA EN CTA. CTE.
                        ' SOLUCION: LO ELIMINAMOS
                        'FTblRgt("TotalAPagar") = Val(FnFormulaNumeroComaPorPunto(Str(Val(FnFormulaNumeroComaPorPunto(FTblRgt("TotalAPagar").ToString)) + Val(FnFormulaNumeroComaPorPunto(ListaComprobanteProducto.Items(Ciclo).SubItems(2).Text)))))
                        FTblRgt("TotalAPagar") = Val(FnFormulaNumeroComaPorPunto(FTblRgt("TotalAPagar").ToString)) + Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.Items(Ciclo).SubItems(2).Text))
                    End If
                    'If CBool(Err.Number) Then
                    '' Hubo error en los datos de cuentas corrientes. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                    'GlbCancelar = True
                    'MessageBox.Show(CmtErrorDato & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'Continuar = False
                    'Exit For
                    'Else
                    ' datos a base
                    BDTblRgt.Update(TTblRgt)
                    TTblRgt.AcceptChanges()
                    'If CBool(Err.Number) Then
                    '' Hubo error en los datos. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                    'GlbCancelar = True
                    'MessageBox.Show(CmtNoModificado & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'Continuar = False
                    'Exit For
                    'End If
                    'End If
                    'End If
                    'Else
                    '' Hubo error en los datos de cuentas corrientes. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                    'GlbCancelar = True
                    'MessageBox.Show(CmtFalloCreado & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'Continuar = False
                    'Exit For
                    'End If
                    'Else
                    '' Hubo error. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente 
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                    'GlbCancelar = True
                    'MessageBox.Show(CmtFalloCreado & Err.Description, _
                    '            CmtTituloMensaje, _
                    '            MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'Continuar = False
                    'Exit For
                    'End If
                    'End If
                    'Else
                    '' Hubo error. Estamos en problemas
                    '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente 
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
                    'GlbCancelar = True
                    'Continuar = False
                    'Exit For
                    'End If
                Next
                Cursor = Cursors.Default
                ' En caso de no estar en cero el importe faltante registrar
                If Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) > 0 And Continuar Then
                    ' Imputar a cta
                    SubAbrirTblBD("SELECT * FROM VTipoComprobanteDinero WHERE NombreComprobanteDinero = '" & GlbNombreComprobanteDinero & "'")
                    Dim FTbl As DataRow = TTbl.Rows(0)
                    '' Saber si hubo error
                    'If Not FnErrorADONET(Me) Then
                    '' Si no hubo error se sigue
                    'On Error GoTo 0
                    SubRegistrarCDCtaCteSinCP(FTbl, Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)), GlbFechaComprobanteDinero, Continuar)
                    If Not Continuar Then GlbCancelar = True
                Else
                    GlbCancelar = True
                End If
                Close()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            GlbCancelar = True
        End Try
    End Sub

    Private Sub BtnEliminarImputar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEliminarImputar.Click
        Dim ValorComprobante As Double
        ' Verificar que hay un valor seleccionado
        If TblComprobanteProducto.SelectedItems.Count > 0 Then
            ' Preguntar para confirmar la eliminación
            If MessageBox.Show(CmtEliminar & "de la imputación del comprobante de producto número " & CmbNroComprobanteClienteProveedor.Text & CmtPreguntaElim, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                ' Registrar valor imputado en caso que se elimine
                ValorComprobante = Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.SelectedItems(0).SubItems(2).Text))
                ' Borrar registro en pantalla
                SubLimpiarTex()
                ' Borrar valor en la lista
                Dim Item As System.Windows.Forms.ListViewItem
                For Each Item In TblComprobanteProducto.SelectedItems
                    TblComprobanteProducto.Items.Remove(Item)
                Next
                ' Deshabilitar Btnes
                BtnEliminarImputar.Enabled = False
                BtnModificarImputar.Enabled = False
                BtnImputar.Text = "&Alta de Imputación"
                CmbComprobanteImputar.Enabled = True
                CmbNroComprobanteClienteProveedor.Enabled = True
                ' Restar valor faltante de comprobantes
                TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ValorComprobante, 2)
            End If
        End If
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisImputar.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
    End Sub

    Private Sub BtnModificarImputar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificarImputar.Click
        Dim ImporteAntiguo As Double
        Try
            If TblComprobanteProducto.SelectedItems.Count > 0 Then
                Cursor = Cursors.WaitCursor
                ' No hubo error, registrar modificaciones
                ImporteAntiguo = Val(FnFormulaNumeroComaPorPunto(TblComprobanteProducto.SelectedItems(0).SubItems(2).Text))
                ' En caso de modificar el importe cambiar el valor faltante
                TexImporteFaltante.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexImporteFaltante.Text)) + ImporteAntiguo - Val(FnFormulaNumeroComaPorPunto(TexImporteImputar.Text)), 2)
                ' Cambiar el valor en la lista
                TblComprobanteProducto.Items(TblComprobanteProducto.FocusedItem.Index).SubItems(2).Text = TexImporteImputar.Text
                ' Deshabilitar Btnes
                BtnEliminarImputar.Enabled = False
                BtnModificarImputar.Enabled = False
                BtnImputar.Text = "&Alta de Imputación"
                CmbComprobanteImputar.Enabled = True
                CmbNroComprobanteClienteProveedor.Enabled = True
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblComprobanteProducto_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblComprobanteProducto.ColumnClick
        Dim TipoVariable As String
        If e.Column = 2 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblComprobanteProducto, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub TexImporteImputar_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexImporteImputar.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexImporteImputar, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub TblComprobanteProducto_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblComprobanteProducto.Click
        Try
            ' Traer el registro y habilitar controles
            If TblComprobanteProducto.SelectedItems.Count > 0 Then
                ' datos seleccionados a las caja de texto
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & CmbComprobanteImputar.Text & "' AND NumeroComprobante = " & Mid(TblComprobanteProducto.SelectedItems(0).Text, InStr(TblComprobanteProducto.SelectedItems(0).Text, Guion) + 1) & " AND PtoVtaComprobante = " & TblComprobanteProducto.SelectedItems(0).Text.Substring(InStr(TblComprobanteProducto.SelectedItems(0).Text, Separador) + 2, TblComprobanteProducto.SelectedItems(0).Text.Length - InStr(TblComprobanteProducto.SelectedItems(0).Text, Guion) - 4) & " AND ClienteProveedor = '" & GlbClienteProveedorBancoES & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
                CmbComprobanteImputar.Text = ""
                CmbNroComprobanteClienteProveedor.Text = ""
                TexImporteImputar.Text = TblComprobanteProducto.SelectedItems(0).SubItems(2).Text
                TexFechaComprobante.Text = FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate)
                TexImporteComprobante.Text = FTblRgt("Total").ToString
                ' Manejar controles
                BtnEliminarImputar.Enabled = True
                BtnModificarImputar.Enabled = True
                BtnImputar.Text = "&Habilitar nuevo"
                CmbComprobanteImputar.Enabled = False
                CmbNroComprobanteClienteProveedor.Enabled = False
                Cursor = Cursors.Default
            Else
                BtnEliminarImputar.Enabled = False
                BtnModificarImputar.Enabled = False
                BtnImputar.Text = "&Alta de Imputación"
                CmbComprobanteImputar.Enabled = True
                CmbNroComprobanteClienteProveedor.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
