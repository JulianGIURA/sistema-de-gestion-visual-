Public Class Mensaje

  Inherits System.Windows.Forms.Form
  '' Variables para hyperVnl
  'Private Declare Function ShellExecute Lib "shell32.dll" Alias "ShellExecuteA" (ByVal hWnd As Integer, ByVal lpOperation As String, ByVal lpFile As String, ByVal lpParameters As String, ByVal lpDirectory As String, ByVal nShowCmd As Integer) As Integer
  'Private Const SW_SHOW As byte = 5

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
    Friend WithEvents BtnAceptar As System.Windows.Forms.Button
    Friend WithEvents EqtMensaje As System.Windows.Forms.Label
    Friend WithEvents VnlEmailMundoTec As System.Windows.Forms.LinkLabel
    Public WithEvents Image3 As System.Windows.Forms.PictureBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
    Me.BtnAceptar = New System.Windows.Forms.Button()
    Me.EqtMensaje = New System.Windows.Forms.Label()
    Me.Image3 = New System.Windows.Forms.PictureBox()
    Me.VnlEmailMundoTec = New System.Windows.Forms.LinkLabel()
    CType(Me.Image3, System.ComponentModel.ISupportInitialize).BeginInit()
    Me.SuspendLayout()
    '
    'BtnAceptar
    '
    Me.BtnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.System
    Me.BtnAceptar.Location = New System.Drawing.Point(176, 96)
    Me.BtnAceptar.Name = "BtnAceptar"
    Me.BtnAceptar.Size = New System.Drawing.Size(120, 24)
    Me.BtnAceptar.TabIndex = 0
    Me.BtnAceptar.Text = "&Aceptar"
    '
    'EqtMensaje
    '
    Me.EqtMensaje.Location = New System.Drawing.Point(80, 16)
    Me.EqtMensaje.Name = "EqtMensaje"
    Me.EqtMensaje.Size = New System.Drawing.Size(392, 56)
    Me.EqtMensaje.TabIndex = 1
    Me.EqtMensaje.Text = "Finalizaron los 30 días de evaluación del software. El software se iniciará en ""e" & _
        "stado Demo"". Si desea seguir utilizando Gestion en ""estado Profesional"", deberá " & _
        "contactarse a:"
    '
    'Image3
    '
    Me.Image3.Cursor = System.Windows.Forms.Cursors.Default
    Me.Image3.Location = New System.Drawing.Point(8, 16)
    Me.Image3.Name = "Image3"
    Me.Image3.Size = New System.Drawing.Size(64, 64)
    Me.Image3.TabIndex = 13
    Me.Image3.TabStop = False
    '
    'VnlEmailMundoTec
    '
    Me.VnlEmailMundoTec.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.VnlEmailMundoTec.BackColor = System.Drawing.Color.Transparent
    Me.VnlEmailMundoTec.Location = New System.Drawing.Point(176, 80)
    Me.VnlEmailMundoTec.Name = "VnlEmailMundoTec"
    Me.VnlEmailMundoTec.Size = New System.Drawing.Size(119, 14)
    Me.VnlEmailMundoTec.TabIndex = 32
    Me.VnlEmailMundoTec.TabStop = True
    Me.VnlEmailMundoTec.Text = "info@email.com"
    Me.VnlEmailMundoTec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
    '
    'Mensaje
    '
    Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
    Me.ClientSize = New System.Drawing.Size(480, 126)
    Me.Controls.Add(Me.VnlEmailMundoTec)
    Me.Controls.Add(Me.Image3)
    Me.Controls.Add(Me.EqtMensaje)
    Me.Controls.Add(Me.BtnAceptar)
    Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
    Me.MaximizeBox = False
    Me.MinimizeBox = False
    Me.Name = "Mensaje"
    Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
    Me.Text = "Gestion"
    CType(Me.Image3, System.ComponentModel.ISupportInitialize).EndInit()
    Me.ResumeLayout(False)

  End Sub

#End Region

  Private Sub Mensaje_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    'SubIcon(Image3, "SueldoTec400")
    EqtMensaje.Text = CmtExpiro & CmtContacto
  End Sub

  Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
    Close()
  End Sub

  Private Sub VnlEmailMundoTec_LinkClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles VnlEmailMundoTec.LinkClicked
    System.Diagnostics.Process.Start(CmtMailto & VnlEmailMundoTec.Text)
  End Sub

End Class
