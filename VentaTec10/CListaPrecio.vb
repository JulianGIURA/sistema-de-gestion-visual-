Public Class CListaPrecio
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
    Friend WithEvents EqtLista As System.Windows.Forms.Label
    Friend WithEvents CmbLista As System.Windows.Forms.ComboBox
    Friend WithEvents DisLista As System.Windows.Forms.GroupBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtMoneda As System.Windows.Forms.Label
    Friend WithEvents EqtCoeficiente As System.Windows.Forms.Label
    Friend WithEvents TexCoeficiente As System.Windows.Forms.TextBox
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexMoneda As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CListaPrecio))
        Me.EqtLista = New System.Windows.Forms.Label()
        Me.CmbLista = New System.Windows.Forms.ComboBox()
        Me.DisLista = New System.Windows.Forms.GroupBox()
        Me.TexMoneda = New System.Windows.Forms.TextBox()
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.EqtCoeficiente = New System.Windows.Forms.Label()
        Me.TexCoeficiente = New System.Windows.Forms.TextBox()
        Me.EqtMoneda = New System.Windows.Forms.Label()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisLista.SuspendLayout()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtLista
        '
        Me.EqtLista.AutoSize = True
        Me.EqtLista.Location = New System.Drawing.Point(24, 24)
        Me.EqtLista.Name = "EqtLista"
        Me.EqtLista.Size = New System.Drawing.Size(133, 13)
        Me.EqtLista.TabIndex = 77
        Me.EqtLista.Text = "Selección lista de precios :"
        '
        'CmbLista
        '
        Me.CmbLista.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbLista.Location = New System.Drawing.Point(176, 24)
        Me.CmbLista.Name = "CmbLista"
        Me.CmbLista.Size = New System.Drawing.Size(331, 21)
        Me.CmbLista.Sorted = True
        Me.CmbLista.TabIndex = 0
        '
        'DisLista
        '
        Me.DisLista.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisLista.Controls.Add(Me.TexMoneda)
        Me.DisLista.Controls.Add(Me.DisComentario)
        Me.DisLista.Controls.Add(Me.EqtCoeficiente)
        Me.DisLista.Controls.Add(Me.TexCoeficiente)
        Me.DisLista.Controls.Add(Me.EqtMoneda)
        Me.DisLista.Controls.Add(Me.EqtObervacion)
        Me.DisLista.Controls.Add(Me.TexObservacion)
        Me.DisLista.Controls.Add(Me.EqtNombre)
        Me.DisLista.Controls.Add(Me.TexNombre)
        Me.DisLista.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisLista.Location = New System.Drawing.Point(24, 64)
        Me.DisLista.Name = "DisLista"
        Me.DisLista.Size = New System.Drawing.Size(483, 280)
        Me.DisLista.TabIndex = 78
        Me.DisLista.TabStop = False
        Me.DisLista.Text = "Lista activa"
        '
        'TexMoneda
        '
        Me.TexMoneda.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexMoneda.Location = New System.Drawing.Point(168, 64)
        Me.TexMoneda.Name = "TexMoneda"
        Me.TexMoneda.ReadOnly = True
        Me.TexMoneda.Size = New System.Drawing.Size(299, 20)
        Me.TexMoneda.TabIndex = 90
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(16, 184)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(451, 88)
        Me.DisComentario.TabIndex = 89
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(16, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(427, 64)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = resources.GetString("EqtComentario.Text")
        '
        'EqtCoeficiente
        '
        Me.EqtCoeficiente.AutoSize = True
        Me.EqtCoeficiente.Location = New System.Drawing.Point(16, 104)
        Me.EqtCoeficiente.Name = "EqtCoeficiente"
        Me.EqtCoeficiente.Size = New System.Drawing.Size(121, 13)
        Me.EqtCoeficiente.TabIndex = 88
        Me.EqtCoeficiente.Text = "Coeficiente conversión :"
        '
        'TexCoeficiente
        '
        Me.TexCoeficiente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCoeficiente.Location = New System.Drawing.Point(168, 104)
        Me.TexCoeficiente.Name = "TexCoeficiente"
        Me.TexCoeficiente.ReadOnly = True
        Me.TexCoeficiente.Size = New System.Drawing.Size(299, 20)
        Me.TexCoeficiente.TabIndex = 3
        '
        'EqtMoneda
        '
        Me.EqtMoneda.AutoSize = True
        Me.EqtMoneda.Location = New System.Drawing.Point(16, 64)
        Me.EqtMoneda.Name = "EqtMoneda"
        Me.EqtMoneda.Size = New System.Drawing.Size(92, 13)
        Me.EqtMoneda.TabIndex = 86
        Me.EqtMoneda.Text = "Tipo moneda (R) :"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 136)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 84
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 152)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(451, 20)
        Me.TexObservacion.TabIndex = 4
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(16, 24)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(140, 13)
        Me.EqtNombre.TabIndex = 82
        Me.EqtNombre.Text = "Nombre lista de precios (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(168, 24)
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(299, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(32, 352)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 124
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(192, 352)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(216, 20)
        Me.TexUsuario.TabIndex = 9
        '
        'CListaPrecio
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(519, 382)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtLista)
        Me.Controls.Add(Me.DisLista)
        Me.Controls.Add(Me.CmbLista)
        Me.Name = "CListaPrecio"
        Me.Text = "Consultar lista de precios"
        Me.DisLista.ResumeLayout(False)
        Me.DisLista.PerformLayout()
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

  Dim SeleccionListaPrecio As String

  Private Sub CListaPrecio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "money-2")
    ' datos combinada
    SeleccionListaPrecio = ""
  End Sub

  Private Sub CListaPrecio_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try

      If VentaTec.TmrBloqueo.Enabled Then
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Start()
      End If

      SubAbrirTblBD("SELECT * FROM VListaPrecio")
      SubLimpiarTex()
      CmbLista.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        If Not ListaPrecio = FTbl("NombreListaPrecio").ToString Then CmbLista.Items.Add(FTbl("NombreListaPrecio").ToString)
      Next
      If SeleccionListaPrecio <> "" Then CmbLista.Text = SeleccionListaPrecio
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbLista_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbLista.SelectedIndexChanged
    Try
      If CmbLista.Text <> "" Then
        Cursor = Cursors.WaitCursor
        SubAbrirTblBD("SELECT * FROM VListaPrecio WHERE NombreListaPrecio = '" & CmbLista.Text & "'")
        Dim FTbl As DataRow = TTbl.Rows(0)
        TexNombre.Text = FTbl("NombreListaPrecio").ToString
        TexMoneda.Text = FTbl("TipoMoneda").ToString
        TexCoeficiente.Text = FTbl("Coeficiente").ToString
        TexObservacion.Text = FTbl("Observacion").ToString
        TexUsuario.Text = FTbl("Usuario").ToString
        ' Indicar selección
        SeleccionListaPrecio = CmbLista.Text
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      SubLimpiarTex()
    End Try
  End Sub

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.DisLista.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    TexUsuario.Text = ""
  End Sub

  Private Sub CmbLista_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbLista.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
  End Sub

  Private Sub CListaPrecio_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub CListaPrecio_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(7).MenuItems(0).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

End Class
