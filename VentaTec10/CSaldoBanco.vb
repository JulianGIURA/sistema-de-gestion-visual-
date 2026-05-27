Public Class CSaldoBanco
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
    Friend WithEvents EqtSeleccionBanco As System.Windows.Forms.Label
    Friend WithEvents EqtSaldo As System.Windows.Forms.Label
    Friend WithEvents TexSaldo As System.Windows.Forms.TextBox
    Friend WithEvents CmbBanco As System.Windows.Forms.ComboBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.CmbBanco = New System.Windows.Forms.ComboBox()
        Me.EqtSeleccionBanco = New System.Windows.Forms.Label()
        Me.EqtSaldo = New System.Windows.Forms.Label()
        Me.TexSaldo = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'CmbBanco
        '
        Me.CmbBanco.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbBanco.Location = New System.Drawing.Point(144, 24)
        Me.CmbBanco.Name = "CmbBanco"
        Me.CmbBanco.Size = New System.Drawing.Size(311, 21)
        Me.CmbBanco.Sorted = True
        Me.CmbBanco.TabIndex = 0
        '
        'EqtSeleccionBanco
        '
        Me.EqtSeleccionBanco.AutoSize = True
        Me.EqtSeleccionBanco.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtSeleccionBanco.Location = New System.Drawing.Point(16, 24)
        Me.EqtSeleccionBanco.Name = "EqtSeleccionBanco"
        Me.EqtSeleccionBanco.Size = New System.Drawing.Size(125, 13)
        Me.EqtSeleccionBanco.TabIndex = 46
        Me.EqtSeleccionBanco.Text = "Selección banco o caja :"
        '
        'EqtSaldo
        '
        Me.EqtSaldo.AutoSize = True
        Me.EqtSaldo.Location = New System.Drawing.Point(16, 72)
        Me.EqtSaldo.Name = "EqtSaldo"
        Me.EqtSaldo.Size = New System.Drawing.Size(102, 13)
        Me.EqtSaldo.TabIndex = 122
        Me.EqtSaldo.Text = "Ultimo saldo o caja :"
        '
        'TexSaldo
        '
        Me.TexSaldo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexSaldo.BackColor = System.Drawing.SystemColors.Control
        Me.TexSaldo.Location = New System.Drawing.Point(144, 72)
        Me.TexSaldo.Name = "TexSaldo"
        Me.TexSaldo.ReadOnly = True
        Me.TexSaldo.Size = New System.Drawing.Size(120, 20)
        Me.TexSaldo.TabIndex = 121
        '
        'CSaldoBanco
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(501, 110)
        Me.Controls.Add(Me.EqtSaldo)
        Me.Controls.Add(Me.TexSaldo)
        Me.Controls.Add(Me.CmbBanco)
        Me.Controls.Add(Me.EqtSeleccionBanco)
        Me.MaximizeBox = False
        Me.Name = "CSaldoBanco"
        Me.Text = "Consulta saldos de bancos y cajas"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Private Sub CSaldoBanco_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(9).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnCSaldoBanco.Enabled = True
    End Sub

    Private Sub CSaldoBanco_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub CSaldoBanco_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "$1556")
    End Sub

    Private Sub CSaldoBanco_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            Dim Ciclo As Int32

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VBanco ORDER BY NombreBanco")
            TexSaldo.Text = ""
            ' combinada banco
            CmbBanco.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbBanco.Items.Add(FTbl("NombreBanco").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbBanco_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbBanco.SelectedIndexChanged
        Try
            SubAbrirTblBDRgt("SELECT * FROM VCtaCteBanco WHERE NombreBanco = '" & CmbBanco.Text & "' ORDER BY Fecha DESC, Hora DESC")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            TexSaldo.Text = FormatNumber(FTblRgt("SaldoPosterior").ToString, 2)
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            TexSaldo.Text = ""
        End Try
    End Sub

End Class
