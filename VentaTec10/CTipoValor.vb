Public Class CTipoValor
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
    Friend WithEvents EqtNombre As System.Windows.Forms.Label
    Friend WithEvents TexNombre As System.Windows.Forms.TextBox
    Friend WithEvents EqtObervacion As System.Windows.Forms.Label
    Friend WithEvents EqtTipoValor As System.Windows.Forms.Label
    Friend WithEvents CmbTipoValor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents DisValor As System.Windows.Forms.GroupBox
    Friend WithEvents TexObservacion As System.Windows.Forms.TextBox
    Friend WithEvents TexFecha As System.Windows.Forms.TextBox
    Friend WithEvents TexBanco As System.Windows.Forms.TextBox
    Friend WithEvents TexCuenta As System.Windows.Forms.TextBox
    Friend WithEvents TexDocumento1 As System.Windows.Forms.TextBox
    Friend WithEvents TexFirmante As System.Windows.Forms.TextBox
    Friend WithEvents TexCartera As System.Windows.Forms.TextBox
    Friend WithEvents TexPromedio As System.Windows.Forms.TextBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.DisValor = New System.Windows.Forms.GroupBox()
        Me.TexPromedio = New System.Windows.Forms.TextBox()
        Me.TexCartera = New System.Windows.Forms.TextBox()
        Me.TexFirmante = New System.Windows.Forms.TextBox()
        Me.TexDocumento1 = New System.Windows.Forms.TextBox()
        Me.TexCuenta = New System.Windows.Forms.TextBox()
        Me.TexBanco = New System.Windows.Forms.TextBox()
        Me.TexFecha = New System.Windows.Forms.TextBox()
        Me.EqtNombre = New System.Windows.Forms.Label()
        Me.TexNombre = New System.Windows.Forms.TextBox()
        Me.EqtObervacion = New System.Windows.Forms.Label()
        Me.TexObservacion = New System.Windows.Forms.TextBox()
        Me.EqtTipoValor = New System.Windows.Forms.Label()
        Me.CmbTipoValor = New System.Windows.Forms.ComboBox()
        Me.EqtUsuario = New System.Windows.Forms.Label()
        Me.TexUsuario = New System.Windows.Forms.TextBox()
        Me.DisValor.SuspendLayout()
        Me.SuspendLayout()
        '
        'DisValor
        '
        Me.DisValor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisValor.Controls.Add(Me.TexPromedio)
        Me.DisValor.Controls.Add(Me.TexCartera)
        Me.DisValor.Controls.Add(Me.TexFirmante)
        Me.DisValor.Controls.Add(Me.TexDocumento1)
        Me.DisValor.Controls.Add(Me.TexCuenta)
        Me.DisValor.Controls.Add(Me.TexBanco)
        Me.DisValor.Controls.Add(Me.TexFecha)
        Me.DisValor.Controls.Add(Me.EqtNombre)
        Me.DisValor.Controls.Add(Me.TexNombre)
        Me.DisValor.Controls.Add(Me.EqtObervacion)
        Me.DisValor.Controls.Add(Me.TexObservacion)
        Me.DisValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisValor.Location = New System.Drawing.Point(16, 48)
        Me.DisValor.Name = "DisValor"
        Me.DisValor.Size = New System.Drawing.Size(475, 304)
        Me.DisValor.TabIndex = 210
        Me.DisValor.TabStop = False
        Me.DisValor.Text = "Valor activo"
        '
        'TexPromedio
        '
        Me.TexPromedio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexPromedio.Location = New System.Drawing.Point(144, 224)
        Me.TexPromedio.MaxLength = 150
        Me.TexPromedio.Name = "TexPromedio"
        Me.TexPromedio.ReadOnly = True
        Me.TexPromedio.Size = New System.Drawing.Size(291, 20)
        Me.TexPromedio.TabIndex = 111
        '
        'TexCartera
        '
        Me.TexCartera.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCartera.Location = New System.Drawing.Point(144, 200)
        Me.TexCartera.MaxLength = 150
        Me.TexCartera.Name = "TexCartera"
        Me.TexCartera.ReadOnly = True
        Me.TexCartera.Size = New System.Drawing.Size(291, 20)
        Me.TexCartera.TabIndex = 110
        '
        'TexFirmante
        '
        Me.TexFirmante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexFirmante.Location = New System.Drawing.Point(160, 176)
        Me.TexFirmante.MaxLength = 150
        Me.TexFirmante.Name = "TexFirmante"
        Me.TexFirmante.ReadOnly = True
        Me.TexFirmante.Size = New System.Drawing.Size(291, 20)
        Me.TexFirmante.TabIndex = 109
        '
        'TexDocumento1
        '
        Me.TexDocumento1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexDocumento1.Location = New System.Drawing.Point(160, 152)
        Me.TexDocumento1.MaxLength = 150
        Me.TexDocumento1.Name = "TexDocumento1"
        Me.TexDocumento1.ReadOnly = True
        Me.TexDocumento1.Size = New System.Drawing.Size(291, 20)
        Me.TexDocumento1.TabIndex = 108
        '
        'TexCuenta
        '
        Me.TexCuenta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexCuenta.Location = New System.Drawing.Point(160, 128)
        Me.TexCuenta.MaxLength = 150
        Me.TexCuenta.Name = "TexCuenta"
        Me.TexCuenta.ReadOnly = True
        Me.TexCuenta.Size = New System.Drawing.Size(291, 20)
        Me.TexCuenta.TabIndex = 107
        '
        'TexBanco
        '
        Me.TexBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexBanco.Location = New System.Drawing.Point(160, 104)
        Me.TexBanco.MaxLength = 150
        Me.TexBanco.Name = "TexBanco"
        Me.TexBanco.ReadOnly = True
        Me.TexBanco.Size = New System.Drawing.Size(291, 20)
        Me.TexBanco.TabIndex = 106
        '
        'TexFecha
        '
        Me.TexFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexFecha.Location = New System.Drawing.Point(160, 80)
        Me.TexFecha.MaxLength = 150
        Me.TexFecha.Name = "TexFecha"
        Me.TexFecha.ReadOnly = True
        Me.TexFecha.Size = New System.Drawing.Size(291, 20)
        Me.TexFecha.TabIndex = 105
        '
        'EqtNombre
        '
        Me.EqtNombre.AutoSize = True
        Me.EqtNombre.Location = New System.Drawing.Point(24, 48)
        Me.EqtNombre.Name = "EqtNombre"
        Me.EqtNombre.Size = New System.Drawing.Size(128, 13)
        Me.EqtNombre.TabIndex = 103
        Me.EqtNombre.Text = "Nombre tipo de valor (R) :"
        '
        'TexNombre
        '
        Me.TexNombre.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexNombre.Location = New System.Drawing.Point(160, 48)
        Me.TexNombre.MaxLength = 150
        Me.TexNombre.Name = "TexNombre"
        Me.TexNombre.ReadOnly = True
        Me.TexNombre.Size = New System.Drawing.Size(291, 20)
        Me.TexNombre.TabIndex = 1
        '
        'EqtObervacion
        '
        Me.EqtObervacion.AutoSize = True
        Me.EqtObervacion.Location = New System.Drawing.Point(16, 256)
        Me.EqtObervacion.Name = "EqtObervacion"
        Me.EqtObervacion.Size = New System.Drawing.Size(84, 13)
        Me.EqtObervacion.TabIndex = 101
        Me.EqtObervacion.Text = "Observaciones :"
        '
        'TexObservacion
        '
        Me.TexObservacion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexObservacion.Location = New System.Drawing.Point(16, 272)
        Me.TexObservacion.MaxLength = 150
        Me.TexObservacion.Name = "TexObservacion"
        Me.TexObservacion.ReadOnly = True
        Me.TexObservacion.Size = New System.Drawing.Size(435, 20)
        Me.TexObservacion.TabIndex = 7
        '
        'EqtTipoValor
        '
        Me.EqtTipoValor.AutoSize = True
        Me.EqtTipoValor.Location = New System.Drawing.Point(16, 16)
        Me.EqtTipoValor.Name = "EqtTipoValor"
        Me.EqtTipoValor.Size = New System.Drawing.Size(121, 13)
        Me.EqtTipoValor.TabIndex = 209
        Me.EqtTipoValor.Text = "Selección tipo de valor :"
        '
        'CmbTipoValor
        '
        Me.CmbTipoValor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbTipoValor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoValor.Location = New System.Drawing.Point(160, 16)
        Me.CmbTipoValor.Name = "CmbTipoValor"
        Me.CmbTipoValor.Size = New System.Drawing.Size(331, 21)
        Me.CmbTipoValor.Sorted = True
        Me.CmbTipoValor.TabIndex = 0
        '
        'EqtUsuario
        '
        Me.EqtUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(24, 368)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(110, 13)
        Me.EqtUsuario.TabIndex = 207
        Me.EqtUsuario.Text = "Ultimo usuario modif. :"
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(144, 368)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(256, 20)
        Me.TexUsuario.TabIndex = 206
        '
        'CTipoValor
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(503, 406)
        Me.Controls.Add(Me.DisValor)
        Me.Controls.Add(Me.EqtTipoValor)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.CmbTipoValor)
        Me.Name = "CTipoValor"
        Me.Text = "Consulta tipo de valores económicos"
        Me.DisValor.ResumeLayout(False)
        Me.DisValor.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionTipoValor As String
    Dim NombreDocumento1 As String

    Private Sub CTipoValor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "$1508")
        ' Manejo de datos combinada
        SeleccionTipoValor = ""
    End Sub

    Private Sub CTipoValor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try
            SubAbrirTblBD("SELECT * FROM VTipoValor ORDER BY NombreTipoValor")
            SubAbrirTblBDGral("SELECT * FROM Documentacion WHERE TipoDocumento = 'Documento1'")
            SubLimpiarTex()
            CmbTipoValor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbTipoValor.Items.Add(FTbl("NombreTipoValor").ToString)
            Next
            Dim FTblGral As DataRow = TTblGral.Rows(0)
            NombreDocumento1 = FTblGral("NombreDocumento").ToString
            If SeleccionTipoValor <> "" Then CmbTipoValor.Text = SeleccionTipoValor
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub SubLimpiarTex()
        For Each c As Control In Me.DisValor.Controls
            If TypeOf c Is TextBox Then c.Text = ""
        Next
        TexUsuario.Text = ""
    End Sub

    Private Sub CmbTipoValor_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbTipoValor.SelectedIndexChanged
        Try
            If CmbTipoValor.Text <> "" Then
                Cursor = Cursors.WaitCursor
                SubAbrirTblBD("SELECT * FROM VTipoValor WHERE NombreTipoValor = '" & CmbTipoValor.Text & "'")
                Dim FTbl As DataRow = TTbl.Rows(0)
                TexNombre.Text = FTbl("NombreTipoValor").ToString
                If CBool(FTbl("ConFecha").ToString) Then
                    TexFecha.Text = "Fecha Sí"
                Else
                    TexFecha.Text = "Fecha No"
                End If
                If CBool(FTbl("ConBanco").ToString) Then
                    TexBanco.Text = "Bnaco Sí"
                Else
                    TexBanco.Text = "Bnaco No"
                End If
                If CBool(FTbl("ConCuenta").ToString) Then
                    TexCuenta.Text = "Cuenta Sí"
                Else
                    TexCuenta.Text = "Cuenta No"
                End If
                If CBool(FTbl("ConValorDocumento1").ToString) Then
                    TexDocumento1.Text = NombreDocumento1 & " Sí"
                Else
                    TexDocumento1.Text = NombreDocumento1 & " No"
                End If
                If CBool(FTbl("ConFirmante").ToString) Then
                    TexFirmante.Text = "Firmante Sí"
                Else
                    TexFirmante.Text = "Firmante No"
                End If
                If CBool(FTbl("IngresaEnCartera").ToString) Then
                    TexCartera.Text = "Ingresa a cartera Sí"
                Else
                    TexCartera.Text = "Ingresa a cartera No"
                End If
                If CBool(FTbl("CuentaCalculoPromedio").ToString) Then
                    TexPromedio.Text = "Cuenta promedio Sí"
                Else
                    TexPromedio.Text = "Cuenta promedio No"
                End If
                TexObservacion.Text = FTbl("Observacion").ToString
                TexUsuario.Text = FTbl("Usuario").ToString
                Cursor = Cursors.Default
            End If
            ' Indicar selección
            SeleccionTipoValor = CmbTipoValor.Text
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            SubLimpiarTex()
        End Try
    End Sub

    Private Sub CmbTipoValor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CmbTipoValor.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtSeleccionRegistro
    End Sub

    Private Sub CTipoValor_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CTipoValor_Closed(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Closed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(3).MenuItems(14).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

End Class
