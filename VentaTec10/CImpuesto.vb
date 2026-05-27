Public Class CImpuesto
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
    Friend WithEvents CmbImpuesto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents DisImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtValor As System.Windows.Forms.Label
    Friend WithEvents TexValor As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtDisValor As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents TexTipoImpuesto As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbImpuesto = New System.Windows.Forms.ComboBox()
        Me.EqtImpuesto = New System.Windows.Forms.Label()
        Me.DisImpuesto = New System.Windows.Forms.GroupBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtValor = New System.Windows.Forms.Label()
        Me.TexValor = New System.Windows.Forms.TextBox()
        Me.DisValorImpuesto = New System.Windows.Forms.GroupBox()
        Me.TexTipoImpuesto = New System.Windows.Forms.TextBox()
        Me.EqtDisValor = New System.Windows.Forms.Label()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisImpuesto.SuspendLayout()
        Me.DisValorImpuesto.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmbImpuesto
        '
        Me.CmbImpuesto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpuesto.Location = New System.Drawing.Point(136, 24)
        Me.CmbImpuesto.Name = "CmbImpuesto"
        Me.CmbImpuesto.Size = New System.Drawing.Size(334, 21)
        Me.CmbImpuesto.Sorted = True
        Me.CmbImpuesto.TabIndex = 0
        '
        'EqtImpuesto
        '
        Me.EqtImpuesto.AutoSize = True
        Me.EqtImpuesto.Location = New System.Drawing.Point(16, 24)
        Me.EqtImpuesto.Name = "EqtImpuesto"
        Me.EqtImpuesto.Size = New System.Drawing.Size(105, 13)
        Me.EqtImpuesto.TabIndex = 75
        Me.EqtImpuesto.Text = "Selección impuesto :"
        '
        'DisImpuesto
        '
        Me.DisImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisImpuesto.Controls.Add(Me.EqtObervacion)
        Me.DisImpuesto.Controls.Add(Me.TexObservacion)
        Me.DisImpuesto.Controls.Add(Me.EqtValor)
        Me.DisImpuesto.Controls.Add(Me.TexValor)
        Me.DisImpuesto.Controls.Add(Me.DisValorImpuesto)
        Me.DisImpuesto.Controls.Add(Me.EqtNombre)
        Me.DisImpuesto.Controls.Add(Me.TexNombre)
        Me.DisImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpuesto.Location = New System.Drawing.Point(16, 64)
        Me.DisImpuesto.Name = "DisImpuesto"
        Me.DisImpuesto.Size = New System.Drawing.Size(454, 256)
        Me.DisImpuesto.TabIndex = 76
        Me.DisImpuesto.TabStop = False
        Me.DisImpuesto.Text = "Impuesto activo"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(24, 208)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 80
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 224)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(414, 20)
        Me.TexObservacion.TabIndex = 5
        '
        'EqtValor
        '
        Me.EqtValor.AutoSize = True
        Me.EqtValor.Location = New System.Drawing.Point(16, 168)
        Me.EqtValor.Name = "EqtValor"
        Me.EqtValor.Size = New System.Drawing.Size(99, 13)
        Me.EqtValor.TabIndex = 78
        Me.EqtValor.Text = "Valor impuesto (R) :"
        '
        'TexValor
        '
        Me.TexValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValor.Location = New System.Drawing.Point(144, 168)
        Me.TexValor.Name = "TexValor"
        Me.TexValor.ReadOnly = True
        Me.TexValor.Size = New System.Drawing.Size(198, 20)
        Me.TexValor.TabIndex = 4
        '
        'DisValorImpuesto
        '
        Me.DisValorImpuesto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValorImpuesto.Controls.Add(Me.TexTipoImpuesto)
        Me.DisValorImpuesto.Controls.Add(Me.EqtDisValor)
        Me.DisValorImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValorImpuesto.Location = New System.Drawing.Point(128, 72)
        Me.DisValorImpuesto.Name = "DisValorImpuesto"
        Me.DisValorImpuesto.Size = New System.Drawing.Size(214, 72)
        Me.DisValorImpuesto.TabIndex = 76
        Me.DisValorImpuesto.TabStop = False
        '
        'TexTipoImpuesto
        '
        Me.TexTipoImpuesto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexTipoImpuesto.Location = New System.Drawing.Point(16, 32)
        Me.TexTipoImpuesto.Name = "TexTipoImpuesto"
        Me.TexTipoImpuesto.ReadOnly = True
        Me.TexTipoImpuesto.Size = New System.Drawing.Size(182, 20)
        Me.TexTipoImpuesto.TabIndex = 5
        '
        'EqtDisValor
        '
        Me.EqtDisValor.AutoSize = True
        Me.EqtDisValor.ForeColor = System.Drawing.SystemColors.ActiveCaption
        Me.EqtDisValor.Location = New System.Drawing.Point(8, 0)
        Me.EqtDisValor.Name = "EqtDisValor"
        Me.EqtDisValor.Size = New System.Drawing.Size(99, 13)
        Me.EqtDisValor.TabIndex = 2
        Me.EqtDisValor.Text = "Tipo valor impuesto"
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 32)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(112, 13)
        Me.EqtNombre.TabIndex = 75
        Me.EqtNombre.Text = "Nombre impuesto (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(144, 32)
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(286, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 336)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 124
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(160, 336)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(216, 20)
        Me.TexUsuario.TabIndex = 123
        '
        'CImpuesto
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(482, 382)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtImpuesto)
        Me.Controls.Add(Me.DisImpuesto)
        Me.Controls.Add(Me.CmbImpuesto)
        Me.Name = "CImpuesto"
        Me.Text = "Consultar impuesto"
        Me.DisImpuesto.ResumeLayout(False)
        Me.DisImpuesto.PerformLayout()
        Me.DisValorImpuesto.ResumeLayout(False)
        Me.DisValorImpuesto.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionImpuesto As String

    Private Sub CImpuesto_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(8).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CImpuesto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Iconos
        SubIconVentana(Me, "money bag")
        ' Manejo de datos combinada
        SeleccionImpuesto = ""
    End Sub

    Private Sub CImpuesto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VImpuesto")
            ' Limpiar controles
            SubLimpiarTex()
            ' combinada impuesto
            CmbImpuesto.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbImpuesto.Items.Add(FTbl("NombreImpuesto").ToString)
            Next
            If SeleccionImpuesto <> "" Then CmbImpuesto.Text = SeleccionImpuesto
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbImpuesto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbImpuesto.SelectedIndexChanged
        Try
            If CmbImpuesto.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VImpuesto WHERE NombreImpuesto = '" & CmbImpuesto.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' visualizar datos
                TexNombre.Text = FTbl("NombreImpuesto").ToString
                If CBool(FTbl("EsPorcentualNoAbsoluto").ToString) Then
                    TexTipoImpuesto.Text = "Porcentual"
                Else
                    TexTipoImpuesto.Text = "Absoluto"
                End If
                TexValor.Text = FTbl("Valor").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionImpuesto = CmbImpuesto.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisImpuesto.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbImpuesto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbImpuesto.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CImpuesto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
