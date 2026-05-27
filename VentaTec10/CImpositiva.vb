Public Class CImpositiva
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
    Friend WithEvents DisImpositiva As System.Windows.Forms.GroupBox
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtImpositiva As System.Windows.Forms.Label
    Friend WithEvents CmbImpositiva As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents EqtNombreCorto As System.Windows.Forms.Label
    Friend WithEvents TexNombreCorto As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.DisImpositiva = New System.Windows.Forms.GroupBox()
        Me.EqtNombreCorto = New System.Windows.Forms.Label()
        Me.TexNombreCorto = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtImpositiva = New System.Windows.Forms.Label()
        Me.CmbImpositiva = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisImpositiva.SuspendLayout()
        Me.SuspendLayout()
        '
        'DisImpositiva
        '
        Me.DisImpositiva.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisImpositiva.Controls.Add(Me.EqtNombreCorto)
        Me.DisImpositiva.Controls.Add(Me.TexNombreCorto)
        Me.DisImpositiva.Controls.Add(Me.EqtNombre)
        Me.DisImpositiva.Controls.Add(Me.TexNombre)
        Me.DisImpositiva.Controls.Add(Me.EqtObervacion)
        Me.DisImpositiva.Controls.Add(Me.TexObservacion)
        Me.DisImpositiva.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisImpositiva.Location = New System.Drawing.Point(16, 48)
        Me.DisImpositiva.Name = "DisImpositiva"
        Me.DisImpositiva.Size = New System.Drawing.Size(475, 304)
        Me.DisImpositiva.TabIndex = 197
        Me.DisImpositiva.TabStop = False
        Me.DisImpositiva.Text = "Condición impositiva activa"
        '
        'EqtNombreCorto
        '
        Me.EqtNombreCorto.AutoSize = True
        Me.EqtNombreCorto.Location = New System.Drawing.Point(24, 128)
        Me.EqtNombreCorto.Name = "EqtNombreCorto"
        Me.EqtNombreCorto.Size = New System.Drawing.Size(94, 13)
        Me.EqtNombreCorto.TabIndex = 105
        Me.EqtNombreCorto.Text = "Nombre corto (R) :"
        '
        'TexNombreCorto
        '
        Me.TexNombreCorto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombreCorto.Location = New System.Drawing.Point(160, 128)
        Me.TexNombreCorto.MaxLength = 7
        Me.TexNombreCorto.Name = "TexNombreCorto"
        Me.TexNombreCorto.ReadOnly = True
        Me.TexNombreCorto.Size = New System.Drawing.Size(179, 20)
        Me.TexNombreCorto.TabIndex = 104
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(24, 80)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(116, 13)
        Me.EqtNombre.TabIndex = 103
        Me.EqtNombre.Text = "Nombre impositiva (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(160, 80)
        Me.TexNombre.MaxLength = 150
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(291, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 224)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 101
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 240)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(443, 20)
        Me.TexObservacion.TabIndex = 2
        '
        'EqtImpositiva
        '
        Me.EqtImpositiva.AutoSize = True
        Me.EqtImpositiva.Location = New System.Drawing.Point(16, 16)
        Me.EqtImpositiva.Name = "EqtImpositiva"
        Me.EqtImpositiva.Size = New System.Drawing.Size(109, 13)
        Me.EqtImpositiva.TabIndex = 196
        Me.EqtImpositiva.Text = "Selección impositiva :"
        '
        'CmbImpositiva
        '
        Me.CmbImpositiva.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpositiva.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpositiva.Location = New System.Drawing.Point(160, 16)
        Me.CmbImpositiva.Name = "CmbImpositiva"
        Me.CmbImpositiva.Size = New System.Drawing.Size(331, 21)
        Me.CmbImpositiva.Sorted = True
        Me.CmbImpositiva.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 368)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
        Me.EqtUsuario.TabIndex = 194
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(144, 368)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(264, 20)
        Me.TexUsuario.TabIndex = 193
        '
        'CImpositiva
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(503, 398)
        Me.Controls.Add(Me.DisImpositiva)
        Me.Controls.Add(Me.EqtImpositiva)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbImpositiva)
        Me.Name = "CImpositiva"
        Me.Text = "Consultar condición impositiva"
        Me.DisImpositiva.ResumeLayout(False)
        Me.DisImpositiva.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionImpositiva As String

    Private Sub CImpositiva_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(11).MenuItems(0).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CImpositiva_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "01000")
        ' Manejo de datos combinada
        SeleccionImpositiva = ""
    End Sub

    Private Sub CImpositiva_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VCondicionImpositiva ORDER BY NombreCondicionImpositiva")
            ' controles
            SubLimpiarTex()
            ' combinada condición impositiva
            CmbImpositiva.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbImpositiva.Items.Add(FTbl("NombreCondicionImpositiva").ToString)
            Next
            If SeleccionImpositiva <> "" Then CmbImpositiva.Text = SeleccionImpositiva
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbImpositiva_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbImpositiva.SelectedIndexChanged
        Try
            If CmbImpositiva.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VCondicionImpositiva WHERE NombreCondicionImpositiva = '" & CmbImpositiva.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreCondicionImpositiva").ToString
                TexNombreCorto.Text = FTbl("NombreCorto").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionImpositiva = CmbImpositiva.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisImpositiva.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbImpositiva_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbImpositiva.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CImpositiva_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
