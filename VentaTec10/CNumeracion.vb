Public Class CNumeracion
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
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtComprobanteNumeracion As System.Windows.Forms.Label
    Friend WithEvents CmbComprobanteNumerado As System.Windows.Forms.ComboBox
    Friend WithEvents DisNumeracion As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComprobanteNuevo As System.Windows.Forms.Label
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents EqtPuntoVenta As System.Windows.Forms.Label
    Friend WithEvents TexPuntoVenta As System.Windows.Forms.TextBox
    Friend WithEvents EqtNumero As System.Windows.Forms.Label
    Friend WithEvents TexNumero As System.Windows.Forms.TextBox
    Friend WithEvents DisValorImpuesto As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComprobanteAnadido As System.Windows.Forms.Label
    Friend WithEvents TblComprobante As System.Windows.Forms.ListView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TexComprobante As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtComprobanteNumeracion = New System.Windows.Forms.Label()
        Me.CmbComprobanteNumerado = New System.Windows.Forms.ComboBox()
        Me.DisComentario = New System.Windows.Forms.GroupBox()
        Me.EqtComentario = New System.Windows.Forms.Label()
        Me.DisNumeracion = New System.Windows.Forms.GroupBox()
        Me.TexComprobante = New System.Windows.Forms.TextBox()
        Me.EqtComprobanteNuevo = New System.Windows.Forms.Label()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtPuntoVenta = New System.Windows.Forms.Label()
        Me.TexPuntoVenta = New System.Windows.Forms.TextBox()
        Me.EqtNumero = New System.Windows.Forms.Label()
        Me.TexNumero = New System.Windows.Forms.TextBox()
        Me.DisValorImpuesto = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EqtComprobanteAnadido = New System.Windows.Forms.Label()
        Me.TblComprobante = New System.Windows.Forms.ListView()
        Me.DisComentario.SuspendLayout()
        Me.DisNumeracion.SuspendLayout()
        Me.DisValorImpuesto.SuspendLayout()
        Me.SuspendLayout()
        '
        'EqtComprobanteNumeracion
        '
        Me.EqtComprobanteNumeracion.AutoSize = True
        Me.EqtComprobanteNumeracion.Location = New System.Drawing.Point(16, 8)
        Me.EqtComprobanteNumeracion.Name = "EqtComprobanteNumeracion"
        Me.EqtComprobanteNumeracion.Size = New System.Drawing.Size(118, 13)
        Me.EqtComprobanteNumeracion.TabIndex = 172
        Me.EqtComprobanteNumeracion.Text = "Selección numeración :"
        '
        'CmbComprobanteNumerado
        '
        Me.CmbComprobanteNumerado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbComprobanteNumerado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComprobanteNumerado.Location = New System.Drawing.Point(160, 8)
        Me.CmbComprobanteNumerado.Name = "CmbComprobanteNumerado"
        Me.CmbComprobanteNumerado.Size = New System.Drawing.Size(394, 21)
        Me.CmbComprobanteNumerado.Sorted = True
        Me.CmbComprobanteNumerado.TabIndex = 0
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(16, 448)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(546, 56)
        Me.DisComentario.TabIndex = 176
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtComentario.Location = New System.Drawing.Point(8, 18)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(530, 30)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Si no se configura numeración, no tiene el comprobante numeración automática. Los" & _
    " comprobantes añadidos, son aquellos que siguen con la numeración del comprobant" & _
    "e seleccionado."
        '
        'DisNumeracion
        '
        Me.DisNumeracion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisNumeracion.Controls.Add(Me.TexComprobante)
        Me.DisNumeracion.Controls.Add(Me.EqtComprobanteNuevo)
        Me.DisNumeracion.Controls.Add(Me.EqtObervacion)
        Me.DisNumeracion.Controls.Add(Me.TexUsuario)
        Me.DisNumeracion.Controls.Add(Me.EqtUsuario)
        Me.DisNumeracion.Controls.Add(Me.TexObservacion)
        Me.DisNumeracion.Controls.Add(Me.EqtPuntoVenta)
        Me.DisNumeracion.Controls.Add(Me.TexPuntoVenta)
        Me.DisNumeracion.Controls.Add(Me.EqtNumero)
        Me.DisNumeracion.Controls.Add(Me.TexNumero)
        Me.DisNumeracion.Controls.Add(Me.DisValorImpuesto)
        Me.DisNumeracion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisNumeracion.Location = New System.Drawing.Point(16, 40)
        Me.DisNumeracion.Name = "DisNumeracion"
        Me.DisNumeracion.Size = New System.Drawing.Size(546, 392)
        Me.DisNumeracion.TabIndex = 190
        Me.DisNumeracion.TabStop = False
        Me.DisNumeracion.Text = "Numeración del comprobante seleccionado"
        '
        'TexComprobante
        '
        Me.TexComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexComprobante.Location = New System.Drawing.Point(160, 32)
        Me.TexComprobante.MaxLength = 50
        Me.TexComprobante.Name = "TexComprobante"
        Me.TexComprobante.ReadOnly = True
        Me.TexComprobante.Size = New System.Drawing.Size(370, 20)
        Me.TexComprobante.TabIndex = 203
        '
        'EqtComprobanteNuevo
        '
        Me.EqtComprobanteNuevo.AutoSize = True
        Me.EqtComprobanteNuevo.Location = New System.Drawing.Point(12, 32)
        Me.EqtComprobanteNuevo.Name = "EqtComprobanteNuevo"
        Me.EqtComprobanteNuevo.Size = New System.Drawing.Size(125, 13)
        Me.EqtComprobanteNuevo.TabIndex = 202
        Me.EqtComprobanteNuevo.Text = "Selección comprobante :"
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(12, 128)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 199
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(156, 160)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(242, 20)
        Me.TexUsuario.TabIndex = 200
        '
        'EqtUsuario
        '
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(12, 160)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(121, 13)
        Me.EqtUsuario.TabIndex = 201
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(156, 128)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(370, 20)
        Me.TexObservacion.TabIndex = 195
        '
        'EqtPuntoVenta
        '
        Me.EqtPuntoVenta.AutoSize = True
        Me.EqtPuntoVenta.Location = New System.Drawing.Point(12, 64)
        Me.EqtPuntoVenta.Name = "EqtPuntoVenta"
        Me.EqtPuntoVenta.Size = New System.Drawing.Size(86, 13)
        Me.EqtPuntoVenta.TabIndex = 198
        Me.EqtPuntoVenta.Text = "Punto de venta :"
        '
        'TexPuntoVenta
        '
        Me.TexPuntoVenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPuntoVenta.Location = New System.Drawing.Point(156, 64)
        Me.TexPuntoVenta.MaxLength = 4
        Me.TexPuntoVenta.Name = "TexPuntoVenta"
        Me.TexPuntoVenta.ReadOnly = True
        Me.TexPuntoVenta.Size = New System.Drawing.Size(242, 20)
        Me.TexPuntoVenta.TabIndex = 193
        Me.TexPuntoVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtNumero
        '
        Me.EqtNumero.AutoSize = True
        Me.EqtNumero.Location = New System.Drawing.Point(12, 96)
        Me.EqtNumero.Name = "EqtNumero"
        Me.EqtNumero.Size = New System.Drawing.Size(105, 13)
        Me.EqtNumero.TabIndex = 197
        Me.EqtNumero.Text = "Próximo número (R) :"
        '
        'TexNumero
        '
        Me.TexNumero.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNumero.Location = New System.Drawing.Point(156, 96)
        Me.TexNumero.MaxLength = 8
        Me.TexNumero.Name = "TexNumero"
        Me.TexNumero.ReadOnly = True
        Me.TexNumero.Size = New System.Drawing.Size(242, 20)
        Me.TexNumero.TabIndex = 194
        Me.TexNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DisValorImpuesto
        '
        Me.DisValorImpuesto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValorImpuesto.Controls.Add(Me.Label1)
        Me.DisValorImpuesto.Controls.Add(Me.EqtComprobanteAnadido)
        Me.DisValorImpuesto.Controls.Add(Me.TblComprobante)
        Me.DisValorImpuesto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValorImpuesto.Location = New System.Drawing.Point(12, 200)
        Me.DisValorImpuesto.Name = "DisValorImpuesto"
        Me.DisValorImpuesto.Size = New System.Drawing.Size(522, 176)
        Me.DisValorImpuesto.TabIndex = 196
        Me.DisValorImpuesto.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.SystemColors.Highlight
        Me.Label1.Location = New System.Drawing.Point(16, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(323, 13)
        Me.Label1.TabIndex = 203
        Me.Label1.Text = "Selección de comprobante a añadir del comprobante seleccionado"
        '
        'EqtComprobanteAnadido
        '
        Me.EqtComprobanteAnadido.AutoSize = True
        Me.EqtComprobanteAnadido.Location = New System.Drawing.Point(24, 24)
        Me.EqtComprobanteAnadido.Name = "EqtComprobanteAnadido"
        Me.EqtComprobanteAnadido.Size = New System.Drawing.Size(127, 13)
        Me.EqtComprobanteAnadido.TabIndex = 68
        Me.EqtComprobanteAnadido.Text = "Comprobantes añadidos :"
        '
        'TblComprobante
        '
        Me.TblComprobante.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblComprobante.Location = New System.Drawing.Point(16, 40)
        Me.TblComprobante.Name = "TblComprobante"
        Me.TblComprobante.Size = New System.Drawing.Size(490, 120)
        Me.TblComprobante.Sorting = System.Windows.Forms.SortOrder.Ascending
        Me.TblComprobante.TabIndex = 6
        Me.TblComprobante.UseCompatibleStateImageBehavior = False
        Me.TblComprobante.View = System.Windows.Forms.View.Details
        '
        'CNumeracion
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(578, 518)
        Me.Controls.Add(Me.DisNumeracion)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.EqtComprobanteNumeracion)
        Me.Controls.Add(Me.CmbComprobanteNumerado)
        Me.Name = "CNumeracion"
        Me.Text = "Consultar numeración de comprobantes"
        Me.DisComentario.ResumeLayout(False)
        Me.DisNumeracion.ResumeLayout(False)
        Me.DisNumeracion.PerformLayout()
        Me.DisValorImpuesto.ResumeLayout(False)
        Me.DisValorImpuesto.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionComprobanteNumeracion As String

    Private Sub CNumeracion_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(17).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CNumeracion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "123d")
        ' datos combinada
        SeleccionComprobanteNumeracion = ""
        ' inicializar
        With TblComprobante
            .FullRowSelect = True
            With .Columns
                .Add("Comprobante añadido", 290, HorizontalAlignment.Left)
            End With
        End With
    End Sub

    Private Sub CNumeracion_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CNumeracion_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VNumeracionCP")
            SubAbrirTblBD4("SELECT * FROM VNumeracionCD")
            ' Limpiar controles
            SubLimpiarTex()
            ' combinada comprobantes producto
            CmbComprobanteNumerado.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbComprobanteNumerado.Items.Add(CP & Separador & FTbl("NombreComprobante").ToString)
            Next
            ' Comprobantes de dinero
            For Ciclo = 0 To TTbl4.Rows.Count - 1
                Dim FTbl4 As DataRow = TTbl4.Rows(Ciclo)
                CmbComprobanteNumerado.Items.Add(CD & Separador & FTbl4("NombreComprobante").ToString)
            Next
            If SeleccionComprobanteNumeracion <> "" Then CmbComprobanteNumerado.Text = SeleccionComprobanteNumeracion
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TblComprobante.Items.Clear()
    End Sub

    Private Sub CmbComprobanteNumerado_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbComprobanteNumerado.SelectedIndexChanged
        Dim Ciclo As Int32
        Dim Fila As Int32
        Try
            If CmbComprobanteNumerado.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubLimpiarTex()
                If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
                    SubAbrirTblBD("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
                    SubAbrirTblBD2("SELECT * FROM VNumeracionAnadidoCP WHERE ComprobantePrincipal = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
                Else
                    SubAbrirTblBD("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
                    SubAbrirTblBD2("SELECT * FROM VNumeracionAnadidoCD WHERE ComprobantePrincipal = '" & CmbComprobanteNumerado.Text.Substring(5, Len(CmbComprobanteNumerado.Text) - 5) & "'")
                End If
                Dim FTbl As DataRow = TTbl.Rows(0)
                ' Visualizar datos comprobante principal en pantalla
                TexComprobante.Text = CmbComprobanteNumerado.Text
                TexPuntoVenta.Text = FTbl("NumeroPtoVenta").ToString
                TexNumero.Text = FTbl("NumeroComprobante").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                TexObservacion.Text = FTbl("Observacion").ToString
                ' Visualizar comprobantes añadidos
                With TblComprobante
                    For Ciclo = 0 To TTbl2.Rows.Count - 1
                        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
                        Fila = .Items.Count - 1
                        If CmbComprobanteNumerado.Text.Substring(0, 2) = CP Then
                            .Items.Add(CP & Separador & FTbl2("ComprobanteAnadido").ToString, Fila)
                        Else
                            .Items.Add(CD & Separador & FTbl2("ComprobanteAnadido").ToString, Fila)
                        End If
                    Next
                End With
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            SubLimpiarTex()
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
