Public Class CPrecioCliente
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
    Friend WithEvents DisPrecioCliente As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents EqtCliente As System.Windows.Forms.Label
    Friend WithEvents EqtPrecio As System.Windows.Forms.Label
    Friend WithEvents TexPrecio As System.Windows.Forms.TextBox
    Friend WithEvents EqtDuplaPrecioCliente As System.Windows.Forms.Label
    Friend WithEvents CmbDuplaPrecioCliente As System.Windows.Forms.ComboBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexCliente As System.Windows.Forms.TextBox
    Friend WithEvents TexProducto As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisPrecioCliente = New System.Windows.Forms.GroupBox()
        Me.TexProducto = New System.Windows.Forms.TextBox()
        Me.TexCliente = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtProducto = New System.Windows.Forms.Label()
        Me.EqtCliente = New System.Windows.Forms.Label()
        Me.EqtPrecio = New System.Windows.Forms.Label()
        Me.TexPrecio = New System.Windows.Forms.TextBox()
        Me.EqtDuplaPrecioCliente = New System.Windows.Forms.Label()
        Me.CmbDuplaPrecioCliente = New System.Windows.Forms.ComboBox()
        Me.DisPrecioCliente.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 312)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 124
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(176, 312)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(264, 20)
        Me.TexUsuario.TabIndex = 123
        '
        'DisPrecioCliente
        '
        Me.DisPrecioCliente.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisPrecioCliente.Controls.Add(Me.TexProducto)
        Me.DisPrecioCliente.Controls.Add(Me.TexCliente)
        Me.DisPrecioCliente.Controls.Add(Me.EqtObervacion)
        Me.DisPrecioCliente.Controls.Add(Me.TexObservacion)
        Me.DisPrecioCliente.Controls.Add(Me.EqtProducto)
        Me.DisPrecioCliente.Controls.Add(Me.EqtCliente)
        Me.DisPrecioCliente.Controls.Add(Me.EqtPrecio)
        Me.DisPrecioCliente.Controls.Add(Me.TexPrecio)
        Me.DisPrecioCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisPrecioCliente.Location = New System.Drawing.Point(16, 56)
        Me.DisPrecioCliente.Name = "DisPrecioCliente"
        Me.DisPrecioCliente.Size = New System.Drawing.Size(496, 248)
        Me.DisPrecioCliente.TabIndex = 125
        Me.DisPrecioCliente.TabStop = False
        Me.DisPrecioCliente.Text = "Precios por cliente activo"
        '
        'TexProducto
        '
        Me.TexProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexProducto.Location = New System.Drawing.Point(176, 88)
        Me.TexProducto.Name = "TexProducto"
        Me.TexProducto.ReadOnly = True
        Me.TexProducto.Size = New System.Drawing.Size(304, 20)
        Me.TexProducto.TabIndex = 140
        '
        'TexCliente
        '
        Me.TexCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCliente.Location = New System.Drawing.Point(176, 48)
        Me.TexCliente.Name = "TexCliente"
        Me.TexCliente.ReadOnly = True
        Me.TexCliente.Size = New System.Drawing.Size(304, 20)
        Me.TexCliente.TabIndex = 139
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 160)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 138
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 176)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(464, 20)
        Me.TexObservacion.TabIndex = 4
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(16, 88)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(73, 13)
        Me.EqtProducto.TabIndex = 136
        Me.EqtProducto.Text = "Producto (R) :"
        '
        'EqtCliente
        '
        Me.EqtCliente.AutoSize = True
        Me.EqtCliente.Location = New System.Drawing.Point(16, 48)
        Me.EqtCliente.Name = "EqtCliente"
        Me.EqtCliente.Size = New System.Drawing.Size(62, 13)
        Me.EqtCliente.TabIndex = 134
        Me.EqtCliente.Text = "Cliente (R) :"
        '
        'EqtPrecio
        '
        Me.EqtPrecio.AutoSize = True
        Me.EqtPrecio.Location = New System.Drawing.Point(16, 128)
        Me.EqtPrecio.Name = "EqtPrecio"
        Me.EqtPrecio.Size = New System.Drawing.Size(60, 13)
        Me.EqtPrecio.TabIndex = 132
        Me.EqtPrecio.Text = "Precio (R) :"
        '
        'TexPrecio
        '
        Me.TexPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPrecio.Location = New System.Drawing.Point(176, 128)
        Me.TexPrecio.Name = "TexPrecio"
        Me.TexPrecio.ReadOnly = True
        Me.TexPrecio.Size = New System.Drawing.Size(168, 20)
        Me.TexPrecio.TabIndex = 3
        Me.TexPrecio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtDuplaPrecioCliente
        '
        Me.EqtDuplaPrecioCliente.AutoSize = True
        Me.EqtDuplaPrecioCliente.Location = New System.Drawing.Point(16, 16)
        Me.EqtDuplaPrecioCliente.Name = "EqtDuplaPrecioCliente"
        Me.EqtDuplaPrecioCliente.Size = New System.Drawing.Size(144, 13)
        Me.EqtDuplaPrecioCliente.TabIndex = 136
        Me.EqtDuplaPrecioCliente.Text = "Selección precio por cliente :"
        '
        'CmbDuplaPrecioCliente
        '
        Me.CmbDuplaPrecioCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDuplaPrecioCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDuplaPrecioCliente.Location = New System.Drawing.Point(168, 16)
        Me.CmbDuplaPrecioCliente.Name = "CmbDuplaPrecioCliente"
        Me.CmbDuplaPrecioCliente.Size = New System.Drawing.Size(344, 21)
        Me.CmbDuplaPrecioCliente.Sorted = True
        Me.CmbDuplaPrecioCliente.TabIndex = 0
        '
        'CPrecioCliente
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(524, 350)
        Me.Controls.Add(Me.EqtDuplaPrecioCliente)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbDuplaPrecioCliente)
        Me.Controls.Add(Me.DisPrecioCliente)
        Me.Name = "CPrecioCliente"
        Me.Text = "Consultar precios por cliente"
        Me.DisPrecioCliente.ResumeLayout(False)
        Me.DisPrecioCliente.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionPrecioCliente As String

    Private Sub CPrecioCliente_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "Money-2")
        ' Manejo de datos combinada
        SeleccionPrecioCliente = ""
    End Sub

    Private Sub CPrecioCliente_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VListaPrecioPorCliente")
            ' Limpiar controles
            SubLimpiarTex()
            ' combinada de precios por cliente
            CmbDuplaPrecioCliente.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbDuplaPrecioCliente.Items.Add(FTbl("NombreCliente").ToString & Separador & FTbl("NombreProducto").ToString)
            Next
            If SeleccionPrecioCliente <> "" Then CmbDuplaPrecioCliente.Text = SeleccionPrecioCliente
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub CmbDuplaPrecioCliente_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbDuplaPrecioCliente.SelectedIndexChanged
        Try
            If CmbDuplaPrecioCliente.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & Mid(CmbDuplaPrecioCliente.Text, 1, InStr(CmbDuplaPrecioCliente.Text, Separador) - 1) & "' AND NombreProducto = '" & Mid(CmbDuplaPrecioCliente.Text, InStr(CmbDuplaPrecioCliente.Text, Separador) + 3, Len(CmbDuplaPrecioCliente.Text) - InStr(CmbDuplaPrecioCliente.Text, Separador)) & "'")
                ' Si no hubo error se sigue
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' visualizar datos
                TexCliente.Text = FTbl("NombreCliente").ToString
                TexProducto.Text = FTbl("NombreProducto").ToString
                TexPrecio.Text = FormatNumber(FTbl("Precio").ToString, CantidadDecimalPrecio)
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionPrecioCliente = CmbDuplaPrecioCliente.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisPrecioCliente.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbDuplaPrecioCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbDuplaPrecioCliente.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CPrecioCliente_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CPrecioCliente_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(6).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
