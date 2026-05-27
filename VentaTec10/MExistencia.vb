Public Class MExistencia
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
    Friend WithEvents TexUsuario As System.Windows.Forms.TextBox
    Friend WithEvents EqtUsuario As System.Windows.Forms.Label
    Friend WithEvents TexExistenciaActual As System.Windows.Forms.TextBox
    Friend WithEvents EqtProducto As System.Windows.Forms.Label
    Friend WithEvents CmbProducto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtDepositoOrigen As System.Windows.Forms.Label
    Friend WithEvents CmbDepositoOrigen As System.Windows.Forms.ComboBox
    Public WithEvents BtnRegistrar As System.Windows.Forms.Button
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents EqtDepositoDestino As System.Windows.Forms.Label
    Friend WithEvents CmbDepositoDestino As System.Windows.Forms.ComboBox
    Friend WithEvents EqtExistenciaMover As System.Windows.Forms.Label
    Friend WithEvents EqtExistenciaOrigen As System.Windows.Forms.Label
    Friend WithEvents TexExistenciaMover As System.Windows.Forms.TextBox
    Friend WithEvents BtnDepositoRapido As System.Windows.Forms.Button
    Friend WithEvents BtnProductoRapido As System.Windows.Forms.Button
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtComentario2 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtExistenciaMover = New System.Windows.Forms.Label
        Me.TexExistenciaMover = New System.Windows.Forms.TextBox
        Me.TexUsuario = New System.Windows.Forms.TextBox
        Me.EqtExistenciaOrigen = New System.Windows.Forms.Label
        Me.EqtUsuario = New System.Windows.Forms.Label
        Me.TexExistenciaActual = New System.Windows.Forms.TextBox
        Me.EqtProducto = New System.Windows.Forms.Label
        Me.CmbProducto = New System.Windows.Forms.ComboBox
        Me.EqtDepositoOrigen = New System.Windows.Forms.Label
        Me.CmbDepositoOrigen = New System.Windows.Forms.ComboBox
        Me.BtnRegistrar = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.EqtDepositoDestino = New System.Windows.Forms.Label
        Me.CmbDepositoDestino = New System.Windows.Forms.ComboBox
        Me.BtnDepositoRapido = New System.Windows.Forms.Button
        Me.BtnProductoRapido = New System.Windows.Forms.Button
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.EqtComentario2 = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'EqtExistenciaMover
        '
        Me.EqtExistenciaMover.AutoSize = True
        Me.EqtExistenciaMover.Location = New System.Drawing.Point(16, 128)
        Me.EqtExistenciaMover.Name = "EqtExistenciaMover"
        Me.EqtExistenciaMover.Size = New System.Drawing.Size(106, 16)
        Me.EqtExistenciaMover.TabIndex = 209
        Me.EqtExistenciaMover.Text = "Existencia a mover :"
        '
        'TexExistenciaMover
        '
        Me.TexExistenciaMover.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexExistenciaMover.Location = New System.Drawing.Point(168, 128)
        Me.TexExistenciaMover.MaxLength = 150
        Me.TexExistenciaMover.Name = "TexExistenciaMover"
        Me.TexExistenciaMover.Size = New System.Drawing.Size(80, 20)
        Me.TexExistenciaMover.TabIndex = 2
        Me.TexExistenciaMover.Text = ""
        Me.TexExistenciaMover.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TexUsuario
        '
        Me.TexUsuario.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexUsuario.BackColor = System.Drawing.SystemColors.Control
        Me.TexUsuario.Location = New System.Drawing.Point(168, 208)
        Me.TexUsuario.Name = "TexUsuario"
        Me.TexUsuario.ReadOnly = True
        Me.TexUsuario.Size = New System.Drawing.Size(256, 20)
        Me.TexUsuario.TabIndex = 207
        Me.TexUsuario.Text = ""
        '
        'EqtExistenciaOrigen
        '
        Me.EqtExistenciaOrigen.AutoSize = True
        Me.EqtExistenciaOrigen.Location = New System.Drawing.Point(16, 88)
        Me.EqtExistenciaOrigen.Name = "EqtExistenciaOrigen"
        Me.EqtExistenciaOrigen.Size = New System.Drawing.Size(130, 16)
        Me.EqtExistenciaOrigen.TabIndex = 205
        Me.EqtExistenciaOrigen.Text = "Existencia actual origen :"
        '
        'EqtUsuario
        '
        Me.EqtUsuario.AutoSize = True
        Me.EqtUsuario.Location = New System.Drawing.Point(16, 208)
        Me.EqtUsuario.Name = "EqtUsuario"
        Me.EqtUsuario.Size = New System.Drawing.Size(128, 16)
        Me.EqtUsuario.TabIndex = 208
        Me.EqtUsuario.Text = "Ultimo usuario modificó :"
        '
        'TexExistenciaActual
        '
        Me.TexExistenciaActual.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexExistenciaActual.BackColor = System.Drawing.SystemColors.Control
        Me.TexExistenciaActual.Location = New System.Drawing.Point(168, 88)
        Me.TexExistenciaActual.MaxLength = 150
        Me.TexExistenciaActual.Name = "TexExistenciaActual"
        Me.TexExistenciaActual.ReadOnly = True
        Me.TexExistenciaActual.Size = New System.Drawing.Size(80, 20)
        Me.TexExistenciaActual.TabIndex = 206
        Me.TexExistenciaActual.Text = ""
        Me.TexExistenciaActual.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtProducto
        '
        Me.EqtProducto.AutoSize = True
        Me.EqtProducto.Location = New System.Drawing.Point(16, 48)
        Me.EqtProducto.Name = "EqtProducto"
        Me.EqtProducto.Size = New System.Drawing.Size(107, 16)
        Me.EqtProducto.TabIndex = 204
        Me.EqtProducto.Text = "Selección producto :"
        '
        'CmbProducto
        '
        Me.CmbProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProducto.Enabled = False
        Me.CmbProducto.Location = New System.Drawing.Point(200, 48)
        Me.CmbProducto.Name = "CmbProducto"
        Me.CmbProducto.Size = New System.Drawing.Size(224, 21)
        Me.CmbProducto.TabIndex = 1
        '
        'EqtDepositoOrigen
        '
        Me.EqtDepositoOrigen.AutoSize = True
        Me.EqtDepositoOrigen.Location = New System.Drawing.Point(16, 16)
        Me.EqtDepositoOrigen.Name = "EqtDepositoOrigen"
        Me.EqtDepositoOrigen.Size = New System.Drawing.Size(140, 16)
        Me.EqtDepositoOrigen.TabIndex = 202
        Me.EqtDepositoOrigen.Text = "Selección depósito origen :"
        '
        'CmbDepositoOrigen
        '
        Me.CmbDepositoOrigen.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDepositoOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDepositoOrigen.Location = New System.Drawing.Point(200, 16)
        Me.CmbDepositoOrigen.Name = "CmbDepositoOrigen"
        Me.CmbDepositoOrigen.Size = New System.Drawing.Size(224, 21)
        Me.CmbDepositoOrigen.TabIndex = 0
        '
        'BtnRegistrar
        '
        Me.BtnRegistrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnRegistrar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnRegistrar.Cursor = Cursors.Default
        Me.BtnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnRegistrar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnRegistrar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnRegistrar.Location = New System.Drawing.Point(440, 64)
        Me.BtnRegistrar.Name = "BtnRegistrar"
        Me.BtnRegistrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnRegistrar.Size = New System.Drawing.Size(120, 32)
        Me.BtnRegistrar.TabIndex = 4
        Me.BtnRegistrar.Text = "&Guardar datos"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(488, 24)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 200
        Me.Imagen1.TabStop = False
        '
        'EqtDepositoDestino
        '
        Me.EqtDepositoDestino.AutoSize = True
        Me.EqtDepositoDestino.Location = New System.Drawing.Point(16, 160)
        Me.EqtDepositoDestino.Name = "EqtDepositoDestino"
        Me.EqtDepositoDestino.Size = New System.Drawing.Size(145, 16)
        Me.EqtDepositoDestino.TabIndex = 212
        Me.EqtDepositoDestino.Text = "Selección depósito destino :"
        '
        'CmbDepositoDestino
        '
        Me.CmbDepositoDestino.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbDepositoDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDepositoDestino.Location = New System.Drawing.Point(168, 160)
        Me.CmbDepositoDestino.Name = "CmbDepositoDestino"
        Me.CmbDepositoDestino.Size = New System.Drawing.Size(256, 21)
        Me.CmbDepositoDestino.TabIndex = 3
        '
        'BtnDepositoRapido
        '
        Me.BtnDepositoRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnDepositoRapido.Location = New System.Drawing.Point(168, 16)
        Me.BtnDepositoRapido.Name = "BtnDepositoRapido"
        Me.BtnDepositoRapido.Size = New System.Drawing.Size(24, 24)
        Me.BtnDepositoRapido.TabIndex = 6
        Me.BtnDepositoRapido.Text = ">"
        '
        'BtnProductoRapido
        '
        Me.BtnProductoRapido.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnProductoRapido.Location = New System.Drawing.Point(168, 48)
        Me.BtnProductoRapido.Name = "BtnProductoRapido"
        Me.BtnProductoRapido.Size = New System.Drawing.Size(24, 24)
        Me.BtnProductoRapido.TabIndex = 7
        Me.BtnProductoRapido.Text = ">"
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(256, 88)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(168, 16)
        Me.EqtComentario.TabIndex = 213
        Me.EqtComentario.Text = "Unidades de venta del producto"
        '
        'EqtComentario2
        '
        Me.EqtComentario2.Location = New System.Drawing.Point(256, 128)
        Me.EqtComentario2.Name = "EqtComentario2"
        Me.EqtComentario2.Size = New System.Drawing.Size(168, 16)
        Me.EqtComentario2.TabIndex = 214
        Me.EqtComentario2.Text = "Unidades de venta del producto"
        '
        'MExistencia
        '
        Me.AcceptButton = Me.BtnRegistrar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(576, 246)
        Me.Controls.Add(Me.EqtComentario2)
        Me.Controls.Add(Me.EqtComentario)
        Me.Controls.Add(Me.BtnProductoRapido)
        Me.Controls.Add(Me.BtnDepositoRapido)
        Me.Controls.Add(Me.EqtDepositoDestino)
        Me.Controls.Add(Me.CmbDepositoDestino)
        Me.Controls.Add(Me.EqtExistenciaMover)
        Me.Controls.Add(Me.TexExistenciaMover)
        Me.Controls.Add(Me.TexUsuario)
        Me.Controls.Add(Me.EqtExistenciaOrigen)
        Me.Controls.Add(Me.EqtUsuario)
        Me.Controls.Add(Me.TexExistenciaActual)
        Me.Controls.Add(Me.EqtProducto)
        Me.Controls.Add(Me.CmbProducto)
        Me.Controls.Add(Me.EqtDepositoOrigen)
        Me.Controls.Add(Me.CmbDepositoOrigen)
        Me.Controls.Add(Me.BtnRegistrar)
        Me.Controls.Add(Me.Imagen1)
        Me.MaximizeBox = False
        Me.Name = "MExistencia"
        Me.Text = "Movimiento de productos entre depósitos"
        Me.ResumeLayout(False)

    End Sub

#End Region

  Private Sub SubLimpiarTex()
    For Each c As Control In Me.Controls
      If TypeOf c Is TextBox Then c.Text = ""
    Next
    CmbDepositoDestino.SelectedIndex = -1
    CmbDepositoOrigen.SelectedIndex = -1
    CmbProducto.SelectedIndex = -1
    TexUsuario.Text = ""
  End Sub

  Private Sub TexExistenciaMover_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexExistenciaMover.KeyPress
    SubCondicionNumeroReal(TexExistenciaMover, e.KeyChar)
  End Sub

  Private Sub MExistencia_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
    e.Cancel = True
    Me.Visible = False
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(3).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    SubLimpiarTex()
  End Sub

  Private Sub MExistencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "BOOKS01")
    SubIconRegistrar(Imagen1)
  End Sub

  Private Sub MExistencia_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub BtnRegistrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnRegistrar.Click
    Dim ValorOrigen As Double = 0
    Dim MovimientoConRegistro As Boolean
    Dim ValorDestino As Double
    'Dim Continuar As Boolean
    Try
      If CmbDepositoOrigen.Text = "" Or _
               CmbDepositoDestino.Text = "" Or _
               CmbProducto.Text = "" Or _
               TexExistenciaMover.Text = "" Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        Cursor = Cursors.WaitCursor
        ' Saber si los dos depósitos son iguales
        If CmbDepositoOrigen.Text = CmbDepositoDestino.Text Then
          ' El movmiento no puede ser en el mismo depósito
          MessageBox.Show(CmtNoMismoDeposito, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else
          SubAbrirTblBDRgt("SELECT * FROM VExistencias WHERE NombreDeposito = '" & CmbDepositoOrigen.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
          SubAbrirTblBDRgt2("SELECT * FROM VExistencias WHERE NombreDeposito = '" & CmbDepositoDestino.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
          ' Restar en origen y sumar en destino
          ' Verificar la existencia de registro en cada depósito
          ' Depósito origen
          If TTblRgt.Rows.Count <> 0 Then
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            'If Not CBool(Err.Number) Then
            ' Existe el registro origen
            ' Restar el existente
            ValorOrigen = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Existencia").ToString))
            FTblRgt("Existencia") = ValorOrigen - Val(FnFormulaNumeroComaPorPunto(TexExistenciaMover.Text))
            ' datos a base
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()
            ' Fue existoso
            ' Hacer suma en destino
            ' Modifcar en pantalla el cambio en origen
            TexExistenciaActual.Text = FTblRgt("Existencia").ToString
            MovimientoConRegistro = True
          Else
            ' No existe registro origen
            ' Restar desde cero creando el registro
            Dim FNTblRgt As DataRow = TTblRgt.NewRow()
            FNTblRgt("NombreDeposito") = CmbDepositoOrigen.Text
            FNTblRgt("NombreProducto") = CmbProducto.Text
            FNTblRgt("Existencia") = -Val(FnFormulaNumeroComaPorPunto(TexExistenciaMover.Text))
            FNTblRgt("Usuario") = UsuarioActual
            ' nueva fila a la tabla
            TTblRgt.Rows.Add(FNTblRgt)
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()
            ' Fue existoso
            ' Continuar con el registro de destino
            MovimientoConRegistro = False
          End If
          'End If
          'End If
          'End If
          ' Modificar depósito destino si fue existoso origen
          If TTblRgt2.Rows.Count <> 0 Then
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
            'If Not CBool(Err.Number) Then
            ' Exsite el registro destino
            ' Sumar el existente
            ValorDestino = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("Existencia").ToString))
            FTblRgt2("Existencia") = ValorDestino + Val(FnFormulaNumeroComaPorPunto(TexExistenciaMover.Text))
            ' datos a base
            BDTblRgt2.Update(TTblRgt2)
            TTblRgt2.AcceptChanges()
            ' exito
            MessageBox.Show(CmtMoverExistencia, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          Else
            ' No registro destino
            ' Inicializar
            'Err.Clear()
            ' Sumar desde cero creando el registro
            Dim FNTblRgt2 As DataRow = TTblRgt2.NewRow()
            FNTblRgt2("NombreDeposito") = CmbDepositoDestino.Text
            FNTblRgt2("NombreProducto") = CmbProducto.Text
            FNTblRgt2("Existencia") = Val(FnFormulaNumeroComaPorPunto(TexExistenciaMover.Text))
            FNTblRgt2("Usuario") = UsuarioActual
            ' nueva fila
            TTblRgt2.Rows.Add(FNTblRgt2)
            ' datos en la base
            BDTblRgt2.Update(TTblRgt2)
            TTblRgt2.AcceptChanges()
            ' exito
            MessageBox.Show(CmtMoverExistencia, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        End If
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      SubDeshacerMoverExistencia(MovimientoConRegistro, ValorOrigen)
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub SubDeshacerMoverExistencia(ByVal MovimientoConRegistro As Boolean, ByVal ValorOrigen As Double)
    Try
      SubAbrirTblBDRgt("SELECT * FROM VExistencias WHERE NombreDeposito = '" & CmbDepositoOrigen.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
      Dim FTblRgt As DataRow = TTblRgt.Rows(0)
      ' Diferenciar entre modificado y creado
      If MovimientoConRegistro Then
        ' Hubo registro origen, modificarlo
        FTblRgt("Existencia") = ValorOrigen
        ' datos a base
        BDTblRgt.Update(TTblRgt)
        TTblRgt.AcceptChanges()
      Else
        ' No registro origen, borrarlo
        ' Eliminar registro
        FTblRgt.Delete()
        BDTblRgt.Update(TTblRgt)
        TTblRgt.AcceptChanges()
      End If
      ' Devolver valor en pantalla
      TexExistenciaActual.Text = Str(ValorOrigen)
    Catch ex As Exception
      MessageBox.Show(CmtMoverExistenciaCancelar & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbProducto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProducto.SelectedIndexChanged
    If CmbProducto.Text <> "" And CmbDepositoOrigen.Text <> "" Then SubExistenciaActualOrigen()
  End Sub

  Private Sub SubExistenciaActualOrigen()
    Try
      Cursor = Cursors.WaitCursor
      SubAbrirTblBDRgt("SELECT * FROM VExistencias WHERE NombreDeposito = '" & CmbDepositoOrigen.Text & "' AND NombreProducto = '" & CmbProducto.Text & "'")
      Dim FTblRgt As DataRow = TTblRgt.Rows(0)
      ' Inicializacion
      TexExistenciaActual.Text = ""
      TexUsuario.Text = ""
      TexExistenciaActual.Text = FormatNumber(FTblRgt("Existencia").ToString, 2)
      TexUsuario.Text = FTblRgt("Usuario").ToString
      Cursor = Cursors.Default
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(CmtNoExisteRegistroDeposito & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbDepositoOrigen_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbDepositoOrigen.SelectedIndexChanged
    CmbProducto.Enabled = True
    CmbProducto.SelectedIndex = -1
    TexExistenciaActual.Text = ""
    TexUsuario.Text = ""
  End Sub

  Private Sub MExistencia_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      ' combinadas de depósitos y productos
      SubAbrirTblBD("SELECT * FROM VDeposito ORDER BY NombreDeposito")
      SubAbrirTblBD2("SELECT * FROM VProducto ORDER BY NombreProducto")
      ' Inicializacion
      TexExistenciaActual.Text = ""
      TexUsuario.Text = ""
      ' combinadas depósito
      CmbDepositoOrigen.Items.Clear()
      CmbDepositoDestino.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        If Not FTbl("NombreDeposito").ToString = SinDeposito Then CmbDepositoOrigen.Items.Add(FTbl("NombreDeposito").ToString)
        If Not FTbl("NombreDeposito").ToString = SinDeposito Then CmbDepositoDestino.Items.Add(FTbl("NombreDeposito").ToString)
      Next
      ' combinada producto
      CmbProducto.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        If CBool(FTbl2("LlevarExistencia").ToString) Then CmbProducto.Items.Add(FTbl2("NombreProducto").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub BtnDepositoRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnDepositoRapido.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NDeposito") Then
      'Dim FrmNDeposito As New NDeposito
      frmNDeposito.MdiParent = CType(MdiParent, VentaTec)
      frmNDeposito.Visible = True
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(9).MenuItems(1).Enabled = False
      BtnDepositoRapido.Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnProductoRapido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnProductoRapido.Click
    ' ATENCION: VERIFICAR QUE EL USUARIO TENGA PERMISO
    If FnConAutorizacionVentana("NProducto") Then
      'Dim FrmNProducto As New NProducto
      FrmNProducto.MdiParent = CType(MdiParent, VentaTec)
      FrmNProducto.Visible = True
      CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(6).MenuItems(1).Enabled = False
      BtnProductoRapido.Enabled = False
    Else
      MessageBox.Show(CmtNoIngresoVentana, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
  End Sub

  Private Sub BtnRegistrar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnRegistrar.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & "para generar el movimiento de valores de existencia"
  End Sub

End Class
