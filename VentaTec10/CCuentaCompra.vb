Public Class CCuentaCompra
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
    Friend WithEvents EqtCuentaCompra As System.Windows.Forms.Label
    Friend WithEvents CmbCuentaCompra As System.Windows.Forms.ComboBox
    Friend WithEvents DisCuentaCompra As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtCodigo As System.Windows.Forms.Label
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents TexCodigo As System.Windows.Forms.TextBox
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtCuentaCompra = New System.Windows.Forms.Label()
        Me.CmbCuentaCompra = New System.Windows.Forms.ComboBox()
        Me.DisCuentaCompra = New System.Windows.Forms.GroupBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtCodigo = New System.Windows.Forms.Label()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.TexCodigo = New System.Windows.Forms.TextBox()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.DisCuentaCompra.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtCuentaCompra
        '
        Me.EqtCuentaCompra.AutoSize = True
        Me.EqtCuentaCompra.Location = New System.Drawing.Point(32, 24)
        Me.EqtCuentaCompra.Name = "EqtCuentaCompra"
        Me.EqtCuentaCompra.Size = New System.Drawing.Size(154, 13)
        Me.EqtCuentaCompra.TabIndex = 127
        Me.EqtCuentaCompra.Text = "Selección cuenta de compras :"
        '
        'CmbCuentaCompra
        '
        Me.CmbCuentaCompra.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbCuentaCompra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCuentaCompra.Location = New System.Drawing.Point(208, 24)
        Me.CmbCuentaCompra.Name = "CmbCuentaCompra"
        Me.CmbCuentaCompra.Size = New System.Drawing.Size(320, 21)
        Me.CmbCuentaCompra.Sorted = True
        Me.CmbCuentaCompra.TabIndex = 0
        '
        'DisCuentaCompra
        '
        Me.DisCuentaCompra.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisCuentaCompra.Controls.Add(Me.EqtObervacion)
        Me.DisCuentaCompra.Controls.Add(Me.TexObservacion)
        Me.DisCuentaCompra.Controls.Add(Me.EqtCodigo)
        Me.DisCuentaCompra.Controls.Add(Me.EqtNombre)
        Me.DisCuentaCompra.Controls.Add(Me.TexNombre)
        Me.DisCuentaCompra.Controls.Add(Me.TexCodigo)
        Me.DisCuentaCompra.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisCuentaCompra.Location = New System.Drawing.Point(24, 64)
        Me.DisCuentaCompra.Name = "DisCuentaCompra"
        Me.DisCuentaCompra.Size = New System.Drawing.Size(504, 240)
        Me.DisCuentaCompra.TabIndex = 128
        Me.DisCuentaCompra.TabStop = False
        Me.DisCuentaCompra.Text = "Cuenta de compras activa"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 128)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 192
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(112, 128)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(376, 20)
        Me.TexObservacion.TabIndex = 3
        '
        'EqtCodigo
        '
        Me.EqtCodigo.AutoSize = True
        Me.EqtCodigo.Location = New System.Drawing.Point(16, 88)
        Me.EqtCodigo.Name = "EqtCodigo"
        Me.EqtCodigo.Size = New System.Drawing.Size(92, 13)
        Me.EqtCodigo.TabIndex = 191
        Me.EqtCodigo.Text = "Código numérico :"
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 56)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(67, 13)
        Me.EqtNombre.TabIndex = 189
        Me.EqtNombre.Text = "Nombre (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(144, 56)
        Me.TexNombre.MaxLength = 50
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(224, 20)
        Me.TexNombre.TabIndex = 1
        '
        'TexCodigo
        '
        Me.TexCodigo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCodigo.Location = New System.Drawing.Point(144, 88)
        Me.TexCodigo.MaxLength = 20
        Me.TexCodigo.Name = "TexCodigo"
        Me.TexCodigo.ReadOnly = True
        Me.TexCodigo.Size = New System.Drawing.Size(112, 20)
        Me.TexCodigo.TabIndex = 2
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(168, 320)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(296, 20)
        Me.TexUsuario.TabIndex = 188
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 320)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 189
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'CCuentaCompra
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(540, 366)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.EqtCuentaCompra)
        Me.Controls.Add(Me.DisCuentaCompra)
        Me.Controls.Add(Me.CmbCuentaCompra)
        Me.Name = "CCuentaCompra"
        Me.Text = "Consultar cuentas de compras"
        Me.DisCuentaCompra.ResumeLayout(False)
        Me.DisCuentaCompra.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionCuentaCompra As String

    Private Sub CCuentaCompra_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(4).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub NCuentaCompra_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Manejo de datos combinada
        SeleccionCuentaCompra = ""
    End Sub

    Private Sub CCuentaCompra_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VCuentaCompra")
            SubLimpiarTex()
            CmbCuentaCompra.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbCuentaCompra.Items.Add(FTbl("NombreCuentaCompra").ToString)
            Next
            If SeleccionCuentaCompra <> "" Then CmbCuentaCompra.Text = SeleccionCuentaCompra
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbCuentaCompra_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbCuentaCompra.SelectedIndexChanged
        Try
            If CmbCuentaCompra.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VCuentaCompra WHERE NombreCuentaCompra = '" & CmbCuentaCompra.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreCuentaCompra").ToString
                TexCodigo.Text = FTbl("CodigoCuentaCompra").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                ' Indicar selección
                SeleccionCuentaCompra = CmbCuentaCompra.Text
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisCuentaCompra.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbCuentaCompra_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbCuentaCompra.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CCuentaCompra_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
