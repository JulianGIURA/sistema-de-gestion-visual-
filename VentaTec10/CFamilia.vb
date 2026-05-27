Public Class CFamilia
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
    Friend WithEvents EqtFamilia As System.Windows.Forms.Label
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents DisFamilia As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtCoeficiente As System.Windows.Forms.Label
    Friend WithEvents TexCoeficiente As System.Windows.Forms.TextBox
    Friend WithEvents EqtSeleccionFamilia As System.Windows.Forms.Label
    Friend WithEvents CmbSeleccionFamilia As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexProductoMadre As System.Windows.Forms.TextBox
    Friend WithEvents TexProductoHijo As System.Windows.Forms.TextBox
    Friend WithEvents EqtProductoHijo As System.Windows.Forms.Label
    Friend WithEvents EqtProductoMadre As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CFamilia))
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtFamilia = New System.Windows.Forms.Label()
        Me.DisFamilia = New System.Windows.Forms.GroupBox()
        Me.EqtProductoHijo = New System.Windows.Forms.Label()
        Me.EqtProductoMadre = New System.Windows.Forms.Label()
        Me.TexProductoHijo = New System.Windows.Forms.TextBox()
        Me.TexProductoMadre = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtCoeficiente = New System.Windows.Forms.Label()
        Me.TexCoeficiente = New System.Windows.Forms.TextBox()
        Me.EqtSeleccionFamilia = New System.Windows.Forms.Label()
        Me.CmbSeleccionFamilia = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisComentario.SuspendLayout()
        Me.DisFamilia.SuspendLayout()
        Me.SuspendLayout()
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtFamilia)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(24, 224)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(485, 128)
        Me.DisComentario.TabIndex = 97
        Me.DisComentario.TabStop = False
        '
        'EqtFamilia
        '
        Me.EqtFamilia.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtFamilia.Location = New System.Drawing.Point(16, 24)
        Me.EqtFamilia.Name = "EqtFamilia"
        Me.EqtFamilia.Size = New System.Drawing.Size(461, 96)
        Me.EqtFamilia.TabIndex = 0
        Me.EqtFamilia.Text = resources.GetString("EqtFamilia.Text")
        '
        'DisFamilia
        '
        Me.DisFamilia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisFamilia.Controls.Add(Me.EqtProductoHijo)
        Me.DisFamilia.Controls.Add(Me.EqtProductoMadre)
        Me.DisFamilia.Controls.Add(Me.TexProductoHijo)
        Me.DisFamilia.Controls.Add(Me.TexProductoMadre)
        Me.DisFamilia.Controls.Add(Me.EqtObervacion)
        Me.DisFamilia.Controls.Add(Me.TexObservacion)
        Me.DisFamilia.Controls.Add(Me.EqtCoeficiente)
        Me.DisFamilia.Controls.Add(Me.TexCoeficiente)
        Me.DisFamilia.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisFamilia.Location = New System.Drawing.Point(24, 48)
        Me.DisFamilia.Name = "DisFamilia"
        Me.DisFamilia.Size = New System.Drawing.Size(485, 160)
        Me.DisFamilia.TabIndex = 98
        Me.DisFamilia.TabStop = False
        Me.DisFamilia.Text = "Familia activa"
        '
        'EqtProductoHijo
        '
        Me.EqtProductoHijo.AutoSize = True
        Me.EqtProductoHijo.Location = New System.Drawing.Point(16, 56)
        Me.EqtProductoHijo.Name = "EqtProductoHijo"
        Me.EqtProductoHijo.Size = New System.Drawing.Size(75, 13)
        Me.EqtProductoHijo.TabIndex = 196
        Me.EqtProductoHijo.Text = "Producto hijo :"
        '
        'EqtProductoMadre
        '
        Me.EqtProductoMadre.AutoSize = True
        Me.EqtProductoMadre.Location = New System.Drawing.Point(16, 24)
        Me.EqtProductoMadre.Name = "EqtProductoMadre"
        Me.EqtProductoMadre.Size = New System.Drawing.Size(88, 13)
        Me.EqtProductoMadre.TabIndex = 195
        Me.EqtProductoMadre.Text = "Producto madre :"
        '
        'TexProductoHijo
        '
        Me.TexProductoHijo.Location = New System.Drawing.Point(160, 56)
        Me.TexProductoHijo.Name = "TexProductoHijo"
        Me.TexProductoHijo.ReadOnly = True
        Me.TexProductoHijo.Size = New System.Drawing.Size(264, 20)
        Me.TexProductoHijo.TabIndex = 194
        '
        'TexProductoMadre
        '
        Me.TexProductoMadre.Location = New System.Drawing.Point(160, 24)
        Me.TexProductoMadre.Name = "TexProductoMadre"
        Me.TexProductoMadre.ReadOnly = True
        Me.TexProductoMadre.Size = New System.Drawing.Size(264, 20)
        Me.TexProductoMadre.TabIndex = 193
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
        Me.TexObservacion.Location = New System.Drawing.Point(160, 128)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(309, 20)
        Me.TexObservacion.TabIndex = 4
        '
        'EqtCoeficiente
        '
        Me.EqtCoeficiente.AutoSize = True
        Me.EqtCoeficiente.Location = New System.Drawing.Point(16, 88)
        Me.EqtCoeficiente.Name = "EqtCoeficiente"
        Me.EqtCoeficiente.Size = New System.Drawing.Size(101, 13)
        Me.EqtCoeficiente.TabIndex = 188
        Me.EqtCoeficiente.Text = "Coeficiente de uso :"
        '
        'TexCoeficiente
        '
        Me.TexCoeficiente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCoeficiente.Location = New System.Drawing.Point(160, 88)
        Me.TexCoeficiente.Name = "TexCoeficiente"
        Me.TexCoeficiente.ReadOnly = True
        Me.TexCoeficiente.Size = New System.Drawing.Size(165, 20)
        Me.TexCoeficiente.TabIndex = 3
        Me.TexCoeficiente.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtSeleccionFamilia
        '
        Me.EqtSeleccionFamilia.AutoSize = True
        Me.EqtSeleccionFamilia.Location = New System.Drawing.Point(24, 16)
        Me.EqtSeleccionFamilia.Name = "EqtSeleccionFamilia"
        Me.EqtSeleccionFamilia.Size = New System.Drawing.Size(92, 13)
        Me.EqtSeleccionFamilia.TabIndex = 186
        Me.EqtSeleccionFamilia.Text = "Selección familia :"
        '
        'CmbSeleccionFamilia
        '
        Me.CmbSeleccionFamilia.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbSeleccionFamilia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbSeleccionFamilia.ItemHeight = 13
        Me.CmbSeleccionFamilia.Items.AddRange(New Object() {"Lo usual es producido"})
        Me.CmbSeleccionFamilia.Location = New System.Drawing.Point(120, 16)
        Me.CmbSeleccionFamilia.Name = "CmbSeleccionFamilia"
        Me.CmbSeleccionFamilia.Size = New System.Drawing.Size(389, 21)
        Me.CmbSeleccionFamilia.Sorted = True
        Me.CmbSeleccionFamilia.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 360)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 192
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(89, 360)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(272, 20)
        Me.TexUsuario.TabIndex = 191
        '
        'CFamilia
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(521, 390)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtSeleccionFamilia)
        Me.Controls.Add(Me.CmbSeleccionFamilia)
        Me.Controls.Add(Me.DisFamilia)
        Me.Controls.Add(Me.DisComentario)
        Me.Name = "CFamilia"
        Me.Text = "Consultar familia de productos"
        Me.DisComentario.ResumeLayout(False)
        Me.DisFamilia.ResumeLayout(False)
        Me.DisFamilia.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionFamilia As String

    Private Sub CFamilia_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(6).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CFamilia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "GRAPH14")
        ' Manejo de datos combinada
        SeleccionFamilia = ""
    End Sub

    Private Sub CFamilia_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD2("SELECT * FROM VFamiliaProducto ORDER BY NombreProductoMadre, NombreProductoHijo")
            SubLimpiarTex()
            CmbSeleccionFamilia.Items.Clear()
            For Ciclo = 0 To TTbl2.Rows.Count - 1
                Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                CmbSeleccionFamilia.Items.Add(FTbl2("NombreProductoMadre").ToString & Separador & FTbl2("NombreProductoHijo").ToString)
            Next
            If SeleccionFamilia <> "" Then CmbSeleccionFamilia.Text = SeleccionFamilia
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbSeleccionFamilia_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbSeleccionFamilia.SelectedIndexChanged
        Try
            If CmbSeleccionFamilia.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VFamiliaProducto WHERE NombreProductoMadre = '" & CmbSeleccionFamilia.Text.Substring(0, CmbSeleccionFamilia.Text.LastIndexOf(Separador)) & "' AND NombreProductoHijo = '" & CmbSeleccionFamilia.Text.Substring(CmbSeleccionFamilia.Text.LastIndexOf(Separador) + 3, CmbSeleccionFamilia.Text.Length - CmbSeleccionFamilia.Text.LastIndexOf(Separador) - 3) & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexProductoMadre.Text = FTbl("NombreProductoMadre").ToString
                TexProductoHijo.Text = FTbl("NombreProductoHijo").ToString
                TexCoeficiente.Text = FTbl("Coeficiente").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                ' Borrar los posibles datos en pantalla
                SubLimpiarTex()
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionFamilia = CmbSeleccionFamilia.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub CmbSeleccionFamilia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbSeleccionFamilia.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CFamilia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
