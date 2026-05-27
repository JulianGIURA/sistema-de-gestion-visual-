Public Class CPrecioLista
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
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents DisPrecioLista As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents EqtLista As System.Windows.Forms.Label
    Friend WithEvents EqtPrecio As System.Windows.Forms.Label
    Friend WithEvents TexPrecio As System.Windows.Forms.TextBox
    Friend WithEvents EqtDuplaPrecioLista As System.Windows.Forms.Label
    Friend WithEvents CmbDuplaPrecioLista As System.Windows.Forms.ComboBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexListaPrecio As System.Windows.Forms.TextBox
    Friend WithEvents TexProducto As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisPrecioLista = New System.Windows.Forms.GroupBox()
        Me.TexProducto = New System.Windows.Forms.TextBox()
        Me.TexListaPrecio = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtProducto = New System.Windows.Forms.Label()
        Me.EqtLista = New System.Windows.Forms.Label()
        Me.EqtPrecio = New System.Windows.Forms.Label()
        Me.TexPrecio = New System.Windows.Forms.TextBox()
        Me.EqtDuplaPrecioLista = New System.Windows.Forms.Label()
        Me.CmbDuplaPrecioLista = New System.Windows.Forms.ComboBox()
        Me.DisPrecioLista.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 304)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 126
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(200, 304)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TexUsuario.TabIndex = 125
        '
        'DisPrecioLista
        '
        Me.DisPrecioLista.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisPrecioLista.Controls.Add(Me.TexProducto)
        Me.DisPrecioLista.Controls.Add(Me.TexListaPrecio)
        Me.DisPrecioLista.Controls.Add(Me.EqtObervacion)
        Me.DisPrecioLista.Controls.Add(Me.TexObservacion)
        Me.DisPrecioLista.Controls.Add(Me.EqtProducto)
        Me.DisPrecioLista.Controls.Add(Me.EqtLista)
        Me.DisPrecioLista.Controls.Add(Me.EqtPrecio)
        Me.DisPrecioLista.Controls.Add(Me.TexPrecio)
        Me.DisPrecioLista.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisPrecioLista.Location = New System.Drawing.Point(16, 48)
        Me.DisPrecioLista.Name = "DisPrecioLista"
        Me.DisPrecioLista.Size = New System.Drawing.Size(503, 240)
        Me.DisPrecioLista.TabIndex = 127
        Me.DisPrecioLista.TabStop = False
        Me.DisPrecioLista.Text = "Precio por lista activa"
        '
        'TexProducto
        '
        Me.TexProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProducto.Location = New System.Drawing.Point(184, 80)
        Me.TexProducto.Name = "TexProducto"
        Me.TexProducto.ReadOnly = True
        Me.TexProducto.Size = New System.Drawing.Size(303, 20)
        Me.TexProducto.TabIndex = 138
        '
        'TexListaPrecio
        '
        Me.TexListaPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexListaPrecio.Location = New System.Drawing.Point(184, 40)
        Me.TexListaPrecio.Name = "TexListaPrecio"
        Me.TexListaPrecio.ReadOnly = True
        Me.TexListaPrecio.Size = New System.Drawing.Size(303, 20)
        Me.TexListaPrecio.TabIndex = 137
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 152)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 136
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 168)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(471, 20)
        Me.TexObservacion.TabIndex = 4
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(16, 80)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(73, 13)
        Me.EqtProducto.TabIndex = 134
        Me.EqtProducto.Text = "Producto (R) :"
        '
        'EqtLista
        '
        Me.EqtLista.AutoSize = True
        Me.EqtLista.Location = New System.Drawing.Point(16, 40)
        Me.EqtLista.Name = "EqtLista"
        Me.EqtLista.Size = New System.Drawing.Size(104, 13)
        Me.EqtLista.TabIndex = 132
        Me.EqtLista.Text = "Lista de precios (R) :"
        '
        'EqtPrecio
        '
        Me.EqtPrecio.AutoSize = True
        Me.EqtPrecio.Location = New System.Drawing.Point(16, 120)
        Me.EqtPrecio.Name = "EqtPrecio"
        Me.EqtPrecio.Size = New System.Drawing.Size(152, 13)
        Me.EqtPrecio.TabIndex = 130
        Me.EqtPrecio.Text = "Precio en moneda de lista (R) :"
        '
        'TexPrecio
        '
        Me.TexPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrecio.Location = New System.Drawing.Point(184, 120)
        Me.TexPrecio.Name = "TexPrecio"
        Me.TexPrecio.ReadOnly = True
        Me.TexPrecio.Size = New System.Drawing.Size(143, 20)
        Me.TexPrecio.TabIndex = 3
        Me.TexPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtDuplaPrecioLista
        '
        Me.EqtDuplaPrecioLista.AutoSize = True
        Me.EqtDuplaPrecioLista.Location = New System.Drawing.Point(16, 16)
        Me.EqtDuplaPrecioLista.Name = "EqtDuplaPrecioLista"
        Me.EqtDuplaPrecioLista.Size = New System.Drawing.Size(131, 13)
        Me.EqtDuplaPrecioLista.TabIndex = 134
        Me.EqtDuplaPrecioLista.Text = "Selección precio por lista :"
        '
        'CmbDuplaPrecioLista
        '
        Me.CmbDuplaPrecioLista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDuplaPrecioLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDuplaPrecioLista.Location = New System.Drawing.Point(152, 16)
        Me.CmbDuplaPrecioLista.Name = "CmbDuplaPrecioLista"
        Me.CmbDuplaPrecioLista.Size = New System.Drawing.Size(367, 21)
        Me.CmbDuplaPrecioLista.Sorted = True
        Me.CmbDuplaPrecioLista.TabIndex = 0
        '
        'CPrecioLista
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(531, 350)
        Me.Controls.Add(Me.EqtDuplaPrecioLista)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbDuplaPrecioLista)
        Me.Controls.Add(Me.DisPrecioLista)
        Me.Name = "CPrecioLista"
        Me.Text = "Consultar precios por lista"
        Me.DisPrecioLista.ResumeLayout(False)
        Me.DisPrecioLista.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionPrecioLista As String

    Private Sub CLista_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Iconos
        SubIconVentana(Me, "Money-2")
        ' datos combinada
        SeleccionPrecioLista = ""
    End Sub

    Private Sub CPrecioLista_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista")
            SubLimpiarTex()
            CmbDuplaPrecioLista.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbDuplaPrecioLista.Items.Add(FTbl("NombreListaPrecio").ToString & Separador & FTbl("NombreProducto").ToString)
            Next
            If SeleccionPrecioLista <> "" Then CmbDuplaPrecioLista.Text = SeleccionPrecioLista
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbDuplaPrecioLista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbDuplaPrecioLista.SelectedIndexChanged
        Try
            If CmbDuplaPrecioLista.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & Mid(CmbDuplaPrecioLista.Text, 1, InStr(CmbDuplaPrecioLista.Text, Separador) - 1) & "' AND NombreProducto = '" & Mid(CmbDuplaPrecioLista.Text, InStr(CmbDuplaPrecioLista.Text, Separador) + 3, Len(CmbDuplaPrecioLista.Text) - InStr(CmbDuplaPrecioLista.Text, Separador)) & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexListaPrecio.Text = FTbl("NombreListaPrecio").ToString
                TexProducto.Text = FTbl("NombreProducto").ToString
                TexPrecio.Text = FormatNumber(FTbl("Precio").ToString, CantidadDecimalPrecio)
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                ' Indicar selección
                SeleccionPrecioLista = CmbDuplaPrecioLista.Text
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        TexListaPrecio.Text = ""
        TexProducto.Text = ""
        TexPrecio.Text = ""
        TexObservacion.Text = ""
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbDuplaPrecioLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbDuplaPrecioLista.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CPrecioLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CPrecioLista_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(3).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
