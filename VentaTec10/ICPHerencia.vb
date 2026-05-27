Public Class ICPHerencia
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
        Me.TblProducto.ListViewItemSorter = lvwColumnSorter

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
    Friend WithEvents EqtComprobanteCliente As System.Windows.Forms.Label
    Friend WithEvents DisHerencia As System.Windows.Forms.GroupBox
    Friend WithEvents CheckExistencia As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TexPrecioConImp As System.Windows.Forms.TextBox
    Friend WithEvents EqtUnidad As System.Windows.Forms.Label
    Friend WithEvents TexUnidad As System.Windows.Forms.TextBox
    Friend WithEvents EqtObservacionProducto As System.Windows.Forms.Label
    Friend WithEvents TexObservacionProducto As System.Windows.Forms.TextBox
    Friend WithEvents EqtDescuentoProducto As System.Windows.Forms.Label
    Friend WithEvents TexDescuentoProducto As System.Windows.Forms.TextBox
    Friend WithEvents EqtPrecioSinImp As System.Windows.Forms.Label
    Friend WithEvents TexPrecioSinImp As System.Windows.Forms.TextBox
    Friend WithEvents EqtCantidad As System.Windows.Forms.Label
    Friend WithEvents TexCantidad As System.Windows.Forms.TextBox
    Friend WithEvents TblProducto As System.Windows.Forms.ListView
    Friend WithEvents BtnTrasladar As System.Windows.Forms.Button
    Friend WithEvents CmbNroComprobante As System.Windows.Forms.ComboBox
    Friend WithEvents EqtDeposito As System.Windows.Forms.Label
    Friend WithEvents CmbDeposito As System.Windows.Forms.ComboBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents TblProductoTrasladado As System.Windows.Forms.ListView
    Friend WithEvents EqtProductoTrasladado As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbNroComprobante = New System.Windows.Forms.ComboBox
        Me.EqtComprobanteCliente = New System.Windows.Forms.Label
        Me.DisHerencia = New System.Windows.Forms.GroupBox
        Me.EqtProductoTrasladado = New System.Windows.Forms.Label
        Me.TblProductoTrasladado = New System.Windows.Forms.ListView
        Me.EqtDeposito = New System.Windows.Forms.Label
        Me.CmbDeposito = New System.Windows.Forms.ComboBox
        Me.CheckExistencia = New System.Windows.Forms.CheckBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.TexPrecioConImp = New System.Windows.Forms.TextBox
        Me.EqtUnidad = New System.Windows.Forms.Label
        Me.TexUnidad = New System.Windows.Forms.TextBox
        Me.EqtObservacionProducto = New System.Windows.Forms.Label
        Me.TexObservacionProducto = New System.Windows.Forms.TextBox
        Me.EqtDescuentoProducto = New System.Windows.Forms.Label
        Me.TexDescuentoProducto = New System.Windows.Forms.TextBox
        Me.EqtPrecioSinImp = New System.Windows.Forms.Label
        Me.TexPrecioSinImp = New System.Windows.Forms.TextBox
        Me.EqtCantidad = New System.Windows.Forms.Label
        Me.TexCantidad = New System.Windows.Forms.TextBox
        Me.TblProducto = New System.Windows.Forms.ListView
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.BtnTrasladar = New System.Windows.Forms.Button
        Me.DisHerencia.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmbNroComprobante
        '
        Me.CmbNroComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbNroComprobante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbNroComprobante.Location = New System.Drawing.Point(168, 16)
        Me.CmbNroComprobante.Name = "CmbNroComprobante"
        Me.CmbNroComprobante.Size = New System.Drawing.Size(296, 21)
        Me.CmbNroComprobante.TabIndex = 0
        '
        'EqtComprobanteCliente
        '
        Me.EqtComprobanteCliente.AutoSize = True
        Me.EqtComprobanteCliente.Location = New System.Drawing.Point(16, 16)
        Me.EqtComprobanteCliente.Name = "EqtComprobanteCliente"
        Me.EqtComprobanteCliente.Size = New System.Drawing.Size(139, 16)
        Me.EqtComprobanteCliente.TabIndex = 205
        Me.EqtComprobanteCliente.Text = "Seleccionar comprobante :"
        '
        'DisHerencia
        '
        Me.DisHerencia.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisHerencia.Controls.Add(Me.EqtProductoTrasladado)
        Me.DisHerencia.Controls.Add(Me.TblProductoTrasladado)
        Me.DisHerencia.Controls.Add(Me.EqtDeposito)
        Me.DisHerencia.Controls.Add(Me.CmbDeposito)
        Me.DisHerencia.Controls.Add(Me.CheckExistencia)
        Me.DisHerencia.Controls.Add(Me.Label1)
        Me.DisHerencia.Controls.Add(Me.TexPrecioConImp)
        Me.DisHerencia.Controls.Add(Me.EqtUnidad)
        Me.DisHerencia.Controls.Add(Me.TexUnidad)
        Me.DisHerencia.Controls.Add(Me.EqtObservacionProducto)
        Me.DisHerencia.Controls.Add(Me.TexObservacionProducto)
        Me.DisHerencia.Controls.Add(Me.EqtDescuentoProducto)
        Me.DisHerencia.Controls.Add(Me.TexDescuentoProducto)
        Me.DisHerencia.Controls.Add(Me.EqtPrecioSinImp)
        Me.DisHerencia.Controls.Add(Me.TexPrecioSinImp)
        Me.DisHerencia.Controls.Add(Me.EqtCantidad)
        Me.DisHerencia.Controls.Add(Me.TexCantidad)
        Me.DisHerencia.Controls.Add(Me.TblProducto)
        Me.DisHerencia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisHerencia.Location = New System.Drawing.Point(16, 48)
        Me.DisHerencia.Name = "DisHerencia"
        Me.DisHerencia.Size = New System.Drawing.Size(536, 408)
        Me.DisHerencia.TabIndex = 209
        Me.DisHerencia.TabStop = False
        Me.DisHerencia.Text = "Datos de productos del comprobante seleccionado"
        '
        'EqtProductoTrasladado
        '
        Me.EqtProductoTrasladado.AutoSize = True
        Me.EqtProductoTrasladado.Location = New System.Drawing.Point(32, 256)
        Me.EqtProductoTrasladado.Name = "EqtProductoTrasladado"
        Me.EqtProductoTrasladado.Size = New System.Drawing.Size(123, 16)
        Me.EqtProductoTrasladado.TabIndex = 280
        Me.EqtProductoTrasladado.Text = "Productos trasladados :"
        '
        'TblProductoTrasladado
        '
        Me.TblProductoTrasladado.Location = New System.Drawing.Point(16, 272)
        Me.TblProductoTrasladado.MultiSelect = False
        Me.TblProductoTrasladado.Name = "TblProductoTrasladado"
        Me.TblProductoTrasladado.Size = New System.Drawing.Size(504, 120)
        Me.TblProductoTrasladado.TabIndex = 9
        Me.TblProductoTrasladado.View = System.Windows.Forms.View.Details
        '
        'EqtDeposito
        '
        Me.EqtDeposito.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtDeposito.AutoSize = True
        Me.EqtDeposito.Location = New System.Drawing.Point(296, 200)
        Me.EqtDeposito.Name = "EqtDeposito"
        Me.EqtDeposito.Size = New System.Drawing.Size(132, 16)
        Me.EqtDeposito.TabIndex = 278
        Me.EqtDeposito.Text = "Movimiento del depósito :"
        '
        'CmbDeposito
        '
        Me.CmbDeposito.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDeposito.Location = New System.Drawing.Point(288, 216)
        Me.CmbDeposito.Name = "CmbDeposito"
        Me.CmbDeposito.Size = New System.Drawing.Size(232, 21)
        Me.CmbDeposito.Sorted = True
        Me.CmbDeposito.TabIndex = 7
        '
        'CheckExistencia
        '
        Me.CheckExistencia.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckExistencia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckExistencia.Location = New System.Drawing.Point(288, 176)
        Me.CheckExistencia.Name = "CheckExistencia"
        Me.CheckExistencia.Size = New System.Drawing.Size(104, 16)
        Me.CheckExistencia.TabIndex = 6
        Me.CheckExistencia.Text = "&Llevar existencia"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(288, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 16)
        Me.Label1.TabIndex = 275
        Me.Label1.Text = "Precio con imp. $ :"
        '
        'TexPrecioConImp
        '
        Me.TexPrecioConImp.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrecioConImp.Location = New System.Drawing.Point(432, 56)
        Me.TexPrecioConImp.MaxLength = 11
        Me.TexPrecioConImp.Name = "TexPrecioConImp"
        Me.TexPrecioConImp.ReadOnly = True
        Me.TexPrecioConImp.Size = New System.Drawing.Size(88, 20)
        Me.TexPrecioConImp.TabIndex = 274
        Me.TexPrecioConImp.Text = ""
        Me.TexPrecioConImp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtUnidad
        '
        Me.EqtUnidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtUnidad.AutoSize = True
        Me.EqtUnidad.Location = New System.Drawing.Point(288, 120)
        Me.EqtUnidad.Name = "EqtUnidad"
        Me.EqtUnidad.Size = New System.Drawing.Size(46, 16)
        Me.EqtUnidad.TabIndex = 273
        Me.EqtUnidad.Text = "Unidad :"
        '
        'TexUnidad
        '
        Me.TexUnidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUnidad.Location = New System.Drawing.Point(432, 120)
        Me.TexUnidad.MaxLength = 11
        Me.TexUnidad.Name = "TexUnidad"
        Me.TexUnidad.Size = New System.Drawing.Size(88, 20)
        Me.TexUnidad.TabIndex = 5
        Me.TexUnidad.Text = ""
        Me.TexUnidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtObservacionProducto
        '
        Me.EqtObservacionProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtObservacionProducto.AutoSize = True
        Me.EqtObservacionProducto.Location = New System.Drawing.Point(32, 152)
        Me.EqtObservacionProducto.Name = "EqtObservacionProducto"
        Me.EqtObservacionProducto.Size = New System.Drawing.Size(151, 16)
        Me.EqtObservacionProducto.TabIndex = 268
        Me.EqtObservacionProducto.Text = "Observaciones del producto :"
        '
        'TexObservacionProducto
        '
        Me.TexObservacionProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacionProducto.Location = New System.Drawing.Point(16, 168)
        Me.TexObservacionProducto.MaxLength = 255
        Me.TexObservacionProducto.Multiline = True
        Me.TexObservacionProducto.Name = "TexObservacionProducto"
        Me.TexObservacionProducto.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TexObservacionProducto.Size = New System.Drawing.Size(256, 64)
        Me.TexObservacionProducto.TabIndex = 8
        Me.TexObservacionProducto.Text = ""
        '
        'EqtDescuentoProducto
        '
        Me.EqtDescuentoProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtDescuentoProducto.AutoSize = True
        Me.EqtDescuentoProducto.Location = New System.Drawing.Point(288, 152)
        Me.EqtDescuentoProducto.Name = "EqtDescuentoProducto"
        Me.EqtDescuentoProducto.Size = New System.Drawing.Size(125, 16)
        Me.EqtDescuentoProducto.TabIndex = 266
        Me.EqtDescuentoProducto.Text = "Descuento producto % :"
        '
        'TexDescuentoProducto
        '
        Me.TexDescuentoProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDescuentoProducto.Location = New System.Drawing.Point(432, 152)
        Me.TexDescuentoProducto.MaxLength = 11
        Me.TexDescuentoProducto.Name = "TexDescuentoProducto"
        Me.TexDescuentoProducto.Size = New System.Drawing.Size(88, 20)
        Me.TexDescuentoProducto.TabIndex = 4
        Me.TexDescuentoProducto.Text = "0"
        Me.TexDescuentoProducto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtPrecioSinImp
        '
        Me.EqtPrecioSinImp.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtPrecioSinImp.AutoSize = True
        Me.EqtPrecioSinImp.Location = New System.Drawing.Point(288, 24)
        Me.EqtPrecioSinImp.Name = "EqtPrecioSinImp"
        Me.EqtPrecioSinImp.Size = New System.Drawing.Size(94, 16)
        Me.EqtPrecioSinImp.TabIndex = 264
        Me.EqtPrecioSinImp.Text = "Precio sin imp. $ :"
        '
        'TexPrecioSinImp
        '
        Me.TexPrecioSinImp.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrecioSinImp.Location = New System.Drawing.Point(432, 24)
        Me.TexPrecioSinImp.MaxLength = 11
        Me.TexPrecioSinImp.Name = "TexPrecioSinImp"
        Me.TexPrecioSinImp.Size = New System.Drawing.Size(88, 20)
        Me.TexPrecioSinImp.TabIndex = 2
        Me.TexPrecioSinImp.Text = "0"
        Me.TexPrecioSinImp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtCantidad
        '
        Me.EqtCantidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtCantidad.AutoSize = True
        Me.EqtCantidad.Location = New System.Drawing.Point(288, 88)
        Me.EqtCantidad.Name = "EqtCantidad"
        Me.EqtCantidad.Size = New System.Drawing.Size(56, 16)
        Me.EqtCantidad.TabIndex = 262
        Me.EqtCantidad.Text = "Cantidad :"
        '
        'TexCantidad
        '
        Me.TexCantidad.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCantidad.Location = New System.Drawing.Point(432, 88)
        Me.TexCantidad.MaxLength = 11
        Me.TexCantidad.Name = "TexCantidad"
        Me.TexCantidad.Size = New System.Drawing.Size(88, 20)
        Me.TexCantidad.TabIndex = 3
        Me.TexCantidad.Text = "0"
        Me.TexCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TblProducto
        '
        Me.TblProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblProducto.Location = New System.Drawing.Point(16, 24)
        Me.TblProducto.MultiSelect = False
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.Size = New System.Drawing.Size(256, 120)
        Me.TblProducto.TabIndex = 1
        Me.TblProducto.View = System.Windows.Forms.View.Details
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(608, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 273
        Me.Imagen1.TabStop = False
        '
        'BtnTrasladar
        '
        Me.BtnTrasladar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnTrasladar.Enabled = False
        Me.BtnTrasladar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnTrasladar.Location = New System.Drawing.Point(568, 48)
        Me.BtnTrasladar.Name = "BtnTrasladar"
        Me.BtnTrasladar.Size = New System.Drawing.Size(112, 32)
        Me.BtnTrasladar.TabIndex = 10
        Me.BtnTrasladar.Text = "&Trasladar datos"
        '
        'ICPHerencia
        '
        Me.AcceptButton = Me.BtnTrasladar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(696, 470)
        Me.ControlBox = False
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.BtnTrasladar)
        Me.Controls.Add(Me.DisHerencia)
        Me.Controls.Add(Me.CmbNroComprobante)
        Me.Controls.Add(Me.EqtComprobanteCliente)
        Me.Name = "ICPHerencia"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Comprobantes de productos a heredar del tipo "
        Me.DisHerencia.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub ICPHerencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Ciclo As Int32
        Try
            ' Icons
            SubIconRegistrar(Imagen1)
            ' Título
            Me.Text = Me.Text & GlbNombreComprobanteProductoHerencia
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProductoHerencia & "' AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            SubAbrirTblBD("SELECT * FROM VDeposito")
            ' combinada comprobante de producto
            CmbNroComprobante.Items.Clear()
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt("PtoVtaComprobante").ToString.Length)
                Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt("NumeroComprobante").ToString.Length)
                CmbNroComprobante.Items.Add(FTblRgt("Referencia").ToString & Separador & CeroPtoVta & FTblRgt("PtoVtaComprobante").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobante").ToString)
            Next
            ' combinada depósito
            CmbDeposito.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not FTbl("NombreDeposito").ToString = SinDeposito Then CmbDeposito.Items.Add(FTbl("NombreDeposito").ToString)
            Next
            ' Inicializar tabla
            With TblProductoTrasladado
                .FullRowSelect = True
                With .Columns
                    .Add("Nombre producto", 160, HorizontalAlignment.Left)
                    .Add("Cantidad", 60, HorizontalAlignment.Right)
                    .Add("Unidad", 70, HorizontalAlignment.Left)
                    .Add("Precio sin imp.", 60, HorizontalAlignment.Right)
                    .Add("Precio con imp. %", 80, HorizontalAlignment.Right)
                    .Add("Descuento prod.", 80, HorizontalAlignment.Right)
                    .Add("Total sin imp.", 80, HorizontalAlignment.Right)
                End With
            End With
            With TblProducto
                .FullRowSelect = True
                With .Columns
                    .Add("Nombre producto", 160, HorizontalAlignment.Left)
                End With
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbNroComprobante_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbNroComprobante.SelectedIndexChanged
        Dim Ciclo As Int32
        Dim Fila As Int32
        Try
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProductoHerencia & "' AND ClienteProveedor = '" & GlbClienteProveedor & "' AND PtoVtaComprobante = " & CmbNroComprobante.Text.Substring(InStr(CmbNroComprobante.Text, Separador) + 2, InStr(CmbNroComprobante.Text, Guion) - InStr(CmbNroComprobante.Text, Separador) - 3) & " AND NumeroComprobante = " & Mid(CmbNroComprobante.Text, InStr(CmbNroComprobante.Text, Guion) + 1))
            ' Borrar controles
            TblProducto.Items.Clear()
            SubLimpiarTex()
            For Ciclo = 0 To TTblRgt.Rows.Count - 1
                Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                Fila = TblProducto.Items.Count - 1
                TblProducto.Items.Add(FTblRgt("NombreProducto").ToString, Fila)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblProducto_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblProducto.ColumnClick
        Dim TipoVariable As String
        If e.Column = 1 Or e.Column >= 4 And e.Column <= 7 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblProducto, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub BtnTrasladar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnTrasladar.Click
        Dim Ciclo As Int32
        Dim Fila As Int32
        Try
            ' ATENCION: VER TEMA MULTISELECCION
            ' Registrar el producto seleccionado al comprobante en cuetión
            If TblProducto.SelectedItems.Count > 0 And Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)) <> 0 And Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) <> 0 Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos")
                Dim FNTblRgt As DataRow = TTblRgt.NewRow()
                FNTblRgt("NombreComprobanteProducto") = GlbNombreComprobanteProducto
                FNTblRgt("Referencia") = GlbReferenciaComprobanteProducto
                FNTblRgt("PtoVtaComprobante") = GlbPtoVtaComprobanteProducto
                FNTblRgt("NumeroComprobante") = GlbNumeroComprobanteProducto
                FNTblRgt("ClienteProveedor") = GlbClienteProveedor
                FNTblRgt("Fecha") = GlbFechaComprobanteProducto
                FNTblRgt("NombreProducto") = TblProducto.Items(TblProducto.FocusedItem.Index).SubItems(0).Text
                'If CheckExistencia.Checked Then
                'FNTblRgt("LlevarExistencia") = True
                'Else
                'FNTblRgt("LlevarExistencia") = False
                'End If
                FNTblRgt("LlevarExistencia") = CheckExistencia.Checked
                FNTblRgt("Deposito") = CmbDeposito.Text
                FNTblRgt("Cantidad") = TexCantidad.Text
                FNTblRgt("Medida") = TexUnidad.Text
                FNTblRgt("PrecioConImpuesto") = Val(FnFormulaNumeroComaPorPunto(TexPrecioConImp.Text))
                FNTblRgt("PrecioSinImpuestos") = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)), CantidadDecimalPrecio)
                FNTblRgt("DescuentoProducto") = Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text))
                FNTblRgt("Observacion") = TexObservacionProducto.Text
                ' nueva fila a tabla
                TTblRgt.Rows.Add(FNTblRgt)
                BDTblRgt.Update(TTblRgt)
                TTblRgt.AcceptChanges()
                ' Se registro el producto
                ' Registrar sus posibles impuestos
                SubAbrirTblBD2("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & TblProducto.SelectedItems(0).Text & "'")
                SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoProductosImpuestos")
                '' Saber si hubo error
                'If Not FnErrorADONET(Me) Then
                For Ciclo = 0 To TTbl2.Rows.Count - 1
                    Dim FNTblRgt2 As DataRow = TTblRgt2.NewRow()
                    Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                    'If CBool(Err.Number) Then
                    '' ATENCION: ESTAMOS EN PROBLEMAS HUBO ERROR EN IMPUESTOS PERO SE REGITRO PRODUCTO
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO CON EL PRODUCTO : HECHO
                    'MessageBox.Show(CmtNoCrearRegistro & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'On Error GoTo 0
                    'SubCancelarProducto()
                    'Exit For
                    'Else
                    FNTblRgt2("NombreComprobanteProducto") = GlbNombreComprobanteProducto
                    FNTblRgt2("PtoVtaComprobante") = GlbPtoVtaComprobanteProducto
                    FNTblRgt2("NumeroComprobante") = GlbNumeroComprobanteProducto
                    FNTblRgt2("ClienteProveedor") = GlbClienteProveedor
                    FNTblRgt2("NombreProducto") = FTbl2("NombreProducto").ToString
                    FNTblRgt2("NombreImpuesto") = FTbl2("NombreImpuesto").ToString
                    FNTblRgt2("EsPorcentualNoAbsoluto") = FTbl2("EsPorcentualNoAbsoluto").ToString
                    FNTblRgt2("Valor") = FTbl2("Valor").ToString
                    'If Not CBool(Err.Number) Then
                    ' nueva fila a la tabla
                    TTblRgt2.Rows.Add(FNTblRgt2)
                    BDTblRgt2.Update(TTblRgt2)
                    TTblRgt2.AcceptChanges()
                    'If CBool(Err.Number) Then
                    '' ATENCION: ESTAMOS EN PROBLEMAS HUBO ERROR EN IMPUESTOS PERO SE REGITRO PRODUCTO
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO CON EL PRODUCTO: HECHO
                    'MessageBox.Show(CmtFalloCreado & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'On Error GoTo 0
                    'SubCancelarProducto()
                    'Exit For
                    'Else
                    ' Fue con éxito los dos registros
                    ' Agregarlo a la tabla y queda como aviso para cuando se ingresa a ICPProducto
                    With TblProductoTrasladado
                        Fila = .Items.Count - 1
                        .Items.Add(TblProducto.Items(TblProducto.FocusedItem.Index).SubItems(0).Text, Fila)
                        .Items(Fila + 1).SubItems.Add(TexCantidad.Text)
                        .Items(Fila + 1).SubItems.Add(TexUnidad.Text)
                        .Items(Fila + 1).SubItems.Add(TexPrecioSinImp.Text)
                        .Items(Fila + 1).SubItems.Add(TexPrecioConImp.Text)
                        .Items(Fila + 1).SubItems.Add(TexDescuentoProducto.Text)
                        .Items(Fila + 1).SubItems.Add(FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)) * Val(FnFormulaNumeroComaPorPunto(TexCantidad.Text)) * (1 - (Val(FnFormulaNumeroComaPorPunto(TexDescuentoProducto.Text)) / 100)), 2))
                    End With
                    'End If
                    'Else
                    '' ATENCION: ESTAMOS EN PROBLEMAS HUBO ERROR EN IMPUESTOS PERO SE REGITRO PRODUCTO
                    '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO CON EL PRODUCTO: HECHO
                    'MessageBox.Show(CmtErrorDato & Err.Description, _
                    '                CmtTituloMensaje, _
                    '                MessageBoxButtons.OK, MessageBoxIcon.Error)
                    'On Error GoTo 0
                    'SubCancelarProducto()
                    'Exit For
                    'End If
                    'End If
                Next
                'Else
                '' ATENCION: ESTAMOS EN PROBLEMAS HUBO ERROR EN IMPUESTOS PERO SE REGITRO PRODUCTO
                '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO CON EL PRODUCTO : HECHO
                'On Error GoTo 0
                'SubCancelarProducto()
                'End If
                'End If
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubCancelarProducto()
        End Try
    End Sub

    Private Sub BtnCerrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Close()
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisHerencia.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        CmbDeposito.Text = ""
    End Sub

    Private Sub TblProductoTrasladado_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblProductoTrasladado.ColumnClick
        Dim TipoVariable As String
        If e.Column = 1 Or e.Column >= 4 And e.Column <= 7 Then
            TipoVariable = Numerics
        Else
            TipoVariable = Strings
        End If
        SubTablaOrdenarDatos(TblProductoTrasladado, e, TipoVariable, lvwColumnSorter)
    End Sub

    Private Sub TblProducto_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblProducto.Click
        ' Traer el registro y habilitar controles
        ' ATENCION: DIFERENCIAR ENTRE COMPROBANTE VALORIZABLE Y NO
        '           SI ES VALORIZABLES OBTENER LOS PRECIOS DE COMPROBANTE
        '           SI NO ES VALORIZABLE OBTENER PRECIOS DE BASE DE DATOS
        '           SI EL PRECIO EN TABLA VComprobanteProductoProductos ESTA VACIO ES NO VALORIZABLE
        Try
            If TblProducto.SelectedItems.Count > 0 Then
                SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProductoHerencia & "' AND ClienteProveedor = '" & GlbClienteProveedor & "' AND PtoVtaComprobante = " & CmbNroComprobante.Text.Substring(InStr(CmbNroComprobante.Text, Separador) + 2, InStr(CmbNroComprobante.Text, Guion) - InStr(CmbNroComprobante.Text, Separador) - 3) & " AND NumeroComprobante = " & Mid(CmbNroComprobante.Text, InStr(CmbNroComprobante.Text, Guion) + 1) & " AND NombreProducto = '" & TblProducto.Items(TblProducto.FocusedItem.Index).SubItems(0).Text & "'")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                ' datos a los TextBox
                If CBool(FTblRgt("LlevarExistencia").ToString) Then
                    CheckExistencia.Checked = True
                Else
                    CheckExistencia.Checked = False
                End If
                CmbDeposito.Text = FTblRgt("Deposito").ToString
                TexCantidad.Text = FTblRgt("Cantidad").ToString
                TexUnidad.Text = FTblRgt("Medida").ToString
                If Val(FnFormulaNumeroComaPorPunto(FTblRgt("PrecioSinImpuestos").ToString)) <> 0 Then
                    ' Es valorizable
                    TexPrecioConImp.Text = FTblRgt("PrecioConImpuesto").ToString
                    TexPrecioSinImp.Text = FTblRgt("PrecioSinImpuestos").ToString
                    TexDescuentoProducto.Text = FTblRgt("DescuentoProducto").ToString
                Else
                    ' No es valorizable
                    ' Calcular los precios como producto nuevo
                    SubPreciosNuevos()
                End If
                TexObservacionProducto.Text = FTblRgt("Observacion").ToString
                BtnTrasladar.Enabled = True
            Else
                BtnTrasladar.Enabled = False
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubPreciosNuevos()
        ' AQUI SE CALCULAN LOS PRECIOS DE AQUELLOS COMPROBANTES DE DOND ESE HEREDAN DATOS QUE NO SON VALORIZABLES
        Try
            ' el producto seleccionado, con la respectiva lista de precios seleccionada
            Cursor = Cursors.WaitCursor
            SubAbrirTblBD("SELECT * FROM VProducto WHERE NombreProducto = '" & TblProducto.SelectedItems(0).Text & "'")
            Dim FTbl As DataRow = TTbl.Rows(0)
            ' El producto fue abierto con éxito
            ' Saber el precio, según selección en comprobante
            ' Difernciar entre precio por cliente o lista
            If GlbListaPrecio = "Lista de precios por cliente" Then
                ' Es por cliente
                ' Abrir tabla
                SubAbrirTblBD2("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & GlbClienteProveedor & "' AND NombreProducto = '" & TblProducto.SelectedItems(0).Text & "'")
                ' ATENCION: 25/05/2008 PARECE ESTAR DE MAS: 26/05/2008 ERROR ESTO DEBE ESTAR
                '           ESTA TABLA SE USA EN SubCalculoPrecioConImp DENTRO SubDatosProductoPantalla
                SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
                If TTbl2.Rows.Count = 0 Then
                    'If CBool(Err.Number) Then
                    MessageBox.Show(CmtPrecioClienteNoExiste & Err.Description, _
                                    CmtTituloMensaje, _
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    Dim FTbl2 As DataRow = TTbl2.Rows(0)
                    ' Tenemos precio y producto definido e impuestos
                    ' en cajas de texto del producto en pantalla
                    SubDatosProductoPantalla(FTbl, FTbl2)
                End If
            Else
                ' Es por lista
                ' Abrir tabla
                SubAbrirTblBD2("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & GlbListaPrecio & "' AND NombreProducto = '" & TblProducto.SelectedItems(0).Text & "'")
                ' ATENCION: 26/05/2008 ESTA SENTENCIA LA COLOQUE DESPUES, TODO INDICA QUE FALTABA
                '           ESTA TABLA SE USA EN SubCalculoPrecioConImp DENTRO SubDatosProductoPantalla
                SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
                If TTbl2.Rows.Count = 0 Then
                    'If CBool(Err.Number) Then
                    MessageBox.Show(CmtPrecioListaNoExiste & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
                Else
                    Dim FTbl2 As DataRow = TTbl2.Rows(0)
                    ' Tenemos precio y producto definido
                    ' en caja de texto del producto en pantalla
                    SubDatosProductoPantalla(FTbl, FTbl2)
                End If
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubDatosProductoPantalla(ByVal FTbl As DataRow, ByVal FTbl2 As DataRow)
        ' ATENCION: ESTE SUB SE REPITE EN ICPProducto CON LA DIFERNCIA QUE NO SE INDICA CODIGO DE BARRAS
        '           ESTE SUB ES MENOS PROPENSO A UNIFICAR YA QUE REFIERE CONTROLES, PERO SubCalculoPrecioConImp PUEDE SER
        ' en cajas de texto
        Try
            SubAbrirTblBDRgt("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            If CBool(FTblRgt("MedidaVenta").ToString) Then
                TexUnidad.Text = FTbl("MedidaVenta").ToString
            Else
                TexUnidad.Text = FTbl("MedidaCompra").ToString
            End If
            ' ATENCION: FALTA EN TAL CASO MULTIPLICAR POR COEFICIENTE DE LISTA DE PRECIOS
            If GlbListaPrecio = "Lista de precios por cliente" Then
                TexPrecioSinImp.Text = FormatNumber(FTbl2("Precio").ToString, CantidadDecimalPrecio)
            Else
                ' Es por lista de precios
                ' Abrir lista y multiplicar precio, por coefiente
                SubAbrirTblBD4("SELECT * FROM VListaPrecio WHERE NombreListaPrecio = '" & GlbListaPrecio & "'")
                Dim FTbl4 As DataRow = TTbl4.Rows(0)
                If Val(FnFormulaNumeroComaPorPunto(FTbl4("Coeficiente").ToString)) <> 0 Then
                    TexPrecioSinImp.Text = FormatNumber(Val(FnFormulaNumeroComaPorPunto(FTbl2("Precio").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTbl4("Coeficiente").ToString)), CantidadDecimalPrecio)
                Else
                    TexPrecioSinImp.Text = FormatNumber(FTbl2("Precio").ToString, CantidadDecimalPrecio)
                End If
            End If
            CmbDeposito.Text = FTbl("Deposito").ToString
            If CBool(FTbl("LlevarExistencia").ToString) Then
                CheckExistencia.Checked = True
            Else
                CheckExistencia.Checked = False
            End If
            ' ATENCION: FALTARIA EL TEMA DEL PRECIO CON IMPUESTO: HECHO
            ' Recorremos cada uno de los impuestos del comprobante
            SubCalculoPrecioConImp()
            ' Focus en precio
            TexPrecioSinImp.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubCalculoPrecioConImp()
        ' ATENCION: ESTE SUB ESTA REPETIDO EN ICPProducto
        ' PUEDE SER UNIFIADO EN OPERACIONES
        Dim Ciclo As Int32
        Dim PrecioConImpuesto As Double
        Try
            ' ATENCION: FALTARIA EL TEMA DEL PRECIO CON IMPUESTO: HECHO
            ' Recorremos cada uno de los impuestos del comprobante
            For Ciclo = 0 To TTbl3.Rows.Count - 1
                Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
                ' Buscamos el valor del impuesto en el producto
                SubAbrirTblBD4("SELECT * FROM VProductoImpuesto WHERE NombreProducto = '" & TblProducto.SelectedItems(0).Text & "' AND NombreImpuesto = '" & FTbl3("NombreImpuesto").ToString & "'")
                ' Puede suceder que no exista el registro
                If TTbl4.Rows.Count <> 0 Then
                    Dim FTbl4 As DataRow = TTbl4.Rows(0)
                    'If Not CBool(Err.Number) Then
                    ' El registro existe
                    ' Sacar del valor del producto
                    ' Saber si es porcentual o absoluto
                    ' ATENCION: LOS IMPUESTOS ABSOLUTOS NO PUEDEN IR POR PRECIO UNITARIO YA QUE NO SE SABE LA CANTIDAD DE COMPRA
                    '  AQUI SOLO LLEGAN LOS IMPUESTOS PORCENTUALES
                    PrecioConImpuesto += Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)) * ((Val(FnFormulaNumeroComaPorPunto(FTbl4("Valor").ToString)) / 100) + 1)
                Else
                    ' El registro no existe
                    ' Regirse por el valor del comprobante
                    ' ATENCION: LOS IMPUESTOS ABSOLUTOS NO PUEDEN IR POR PRECIO UNITARIO YA QUE NO SE SABE LA CANTIDAD DE COMPRA
                    '  AQUI SOLO LLEGAN LOS IMPUESTOS PORCENTUALES
                    PrecioConImpuesto += Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text)) * ((Val(FnFormulaNumeroComaPorPunto(FTbl3("Valor").ToString)) / 100) + 1)
                End If
            Next
            If TTbl3.Rows.Count = 0 Then PrecioConImpuesto = Val(FnFormulaNumeroComaPorPunto(TexPrecioSinImp.Text))
            ' valor con impuesto
            TexPrecioConImp.Text = Str(PrecioConImpuesto)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TexPrecioSinImp_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexPrecioSinImp.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexPrecioSinImp, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub TexUnidad_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexUnidad.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexUnidad, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub TexDescuentoProducto_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexDescuentoProducto.KeyPress
        'Dim KeyAscii As Int32 = Asc(e.KeyChar)
        SubCondicionNumeroReal(TexDescuentoProducto, e.KeyChar)
        'If KeyAscii = 0 Then e.Handled = True
    End Sub

    Private Sub TexDescuentoProducto_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexDescuentoProducto.TextChanged
        If TexDescuentoProducto.Text = "" Then TexDescuentoProducto.Text = "0"
    End Sub

    Private Sub TexPrecioSinImp_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexPrecioSinImp.TextChanged
        If TexPrecioSinImp.Text = "" Then TexPrecioSinImp.Text = "0"
        ' Calculo precio con impuestos
        ' ATENCION: LA TABLA VA PARA EL SUB
        SubAbrirTblBD3("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND EsPorcentualNoAbsoluto = True")
        SubCalculoPrecioConImp()
    End Sub

    Private Sub TexCantidad_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TexCantidad.TextChanged
        If TexCantidad.Text = "" Then TexCantidad.Text = "0"
    End Sub

End Class
