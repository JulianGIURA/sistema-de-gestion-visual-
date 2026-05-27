Public Class MImpuesto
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
    Friend WithEvents EqtImpuesto As System.Windows.Forms.Label
    Friend WithEvents CmbImpuesto As System.Windows.Forms.ComboBox
    Friend WithEvents EqtValorActual As System.Windows.Forms.Label
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents TexValorActual As System.Windows.Forms.TextBox
    Friend WithEvents EqtValorNuevo As System.Windows.Forms.Label
    Friend WithEvents TexValorNuevo As System.Windows.Forms.TextBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents CheckCualquierValor As System.Windows.Forms.CheckBox
    Friend WithEvents CheckTodoComprobante As System.Windows.Forms.CheckBox
    Friend WithEvents CheckSeleccionComprobante As System.Windows.Forms.CheckBox
    Friend WithEvents CheckSeleccionProducto As System.Windows.Forms.CheckBox
    Friend WithEvents CheckTodoProducto As System.Windows.Forms.CheckBox
    Friend WithEvents ListaProducto As System.Windows.Forms.ListBox
    Friend WithEvents ListaComprobante As System.Windows.Forms.ListBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtImpuesto = New System.Windows.Forms.Label()
        Me.CmbImpuesto = New System.Windows.Forms.ComboBox()
        Me.EqtValorActual = New System.Windows.Forms.Label()
        Me.BtnModificar = New System.Windows.Forms.Button()
        Me.Imagen1 = New System.Windows.Forms.PictureBox()
        Me.TexValorActual = New System.Windows.Forms.TextBox()
        Me.EqtValorNuevo = New System.Windows.Forms.Label()
        Me.TexValorNuevo = New System.Windows.Forms.TextBox()
        Me.CheckTodoComprobante = New System.Windows.Forms.CheckBox()
        Me.CheckCualquierValor = New System.Windows.Forms.CheckBox()
        Me.CheckSeleccionComprobante = New System.Windows.Forms.CheckBox()
        Me.CheckSeleccionProducto = New System.Windows.Forms.CheckBox()
        Me.CheckTodoProducto = New System.Windows.Forms.CheckBox()
        Me.ListaProducto = New System.Windows.Forms.ListBox()
        Me.ListaComprobante = New System.Windows.Forms.ListBox()
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EqtImpuesto
        '
        Me.EqtImpuesto.AutoSize = True
        Me.EqtImpuesto.Location = New System.Drawing.Point(8, 24)
        Me.EqtImpuesto.Name = "EqtImpuesto"
        Me.EqtImpuesto.Size = New System.Drawing.Size(105, 13)
        Me.EqtImpuesto.TabIndex = 84
        Me.EqtImpuesto.Text = "Selección impuesto :"
        '
        'CmbImpuesto
        '
        Me.CmbImpuesto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbImpuesto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpuesto.Location = New System.Drawing.Point(176, 24)
        Me.CmbImpuesto.Name = "CmbImpuesto"
        Me.CmbImpuesto.Size = New System.Drawing.Size(280, 21)
        Me.CmbImpuesto.Sorted = True
        Me.CmbImpuesto.TabIndex = 83
        '
        'EqtValorActual
        '
        Me.EqtValorActual.AutoSize = True
        Me.EqtValorActual.Location = New System.Drawing.Point(8, 296)
        Me.EqtValorActual.Name = "EqtValorActual"
        Me.EqtValorActual.Size = New System.Drawing.Size(130, 13)
        Me.EqtValorActual.TabIndex = 86
        Me.EqtValorActual.Text = "Valor actual a considerar :"
        '
        'BtnModificar
        '
        Me.BtnModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnModificar.Cursor = Cursors.Default
        Me.BtnModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnModificar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnModificar.Location = New System.Drawing.Point(472, 56)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
        Me.BtnModificar.TabIndex = 81
        Me.BtnModificar.Text = "&Modificar datos"
        Me.BtnModificar.UseVisualStyleBackColor = False
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(512, 16)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 82
        Me.Imagen1.TabStop = False
        '
        'TexValorActual
        '
        Me.TexValorActual.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValorActual.Enabled = False
        Me.TexValorActual.Location = New System.Drawing.Point(176, 296)
        Me.TexValorActual.Name = "TexValorActual"
        Me.TexValorActual.Size = New System.Drawing.Size(152, 20)
        Me.TexValorActual.TabIndex = 85
        Me.TexValorActual.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EqtValorNuevo
        '
        Me.EqtValorNuevo.AutoSize = True
        Me.EqtValorNuevo.Location = New System.Drawing.Point(8, 336)
        Me.EqtValorNuevo.Name = "EqtValorNuevo"
        Me.EqtValorNuevo.Size = New System.Drawing.Size(124, 13)
        Me.EqtValorNuevo.TabIndex = 88
        Me.EqtValorNuevo.Text = "Valor nuevo a modificar :"
        '
        'TexValorNuevo
        '
        Me.TexValorNuevo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexValorNuevo.Location = New System.Drawing.Point(176, 336)
        Me.TexValorNuevo.Name = "TexValorNuevo"
        Me.TexValorNuevo.Size = New System.Drawing.Size(152, 20)
        Me.TexValorNuevo.TabIndex = 87
        Me.TexValorNuevo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CheckTodoComprobante
        '
        Me.CheckTodoComprobante.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckTodoComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckTodoComprobante.Location = New System.Drawing.Point(304, 144)
        Me.CheckTodoComprobante.Name = "CheckTodoComprobante"
        Me.CheckTodoComprobante.Size = New System.Drawing.Size(152, 16)
        Me.CheckTodoComprobante.TabIndex = 91
        Me.CheckTodoComprobante.Text = "Todos los &comprobantes"
        '
        'CheckCualquierValor
        '
        Me.CheckCualquierValor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckCualquierValor.Checked = True
        Me.CheckCualquierValor.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckCualquierValor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckCualquierValor.Location = New System.Drawing.Point(336, 296)
        Me.CheckCualquierValor.Name = "CheckCualquierValor"
        Me.CheckCualquierValor.Size = New System.Drawing.Size(120, 16)
        Me.CheckCualquierValor.TabIndex = 92
        Me.CheckCualquierValor.Text = "&Cualquier valor"
        '
        'CheckSeleccionComprobante
        '
        Me.CheckSeleccionComprobante.Checked = True
        Me.CheckSeleccionComprobante.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckSeleccionComprobante.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckSeleccionComprobante.Location = New System.Drawing.Point(8, 56)
        Me.CheckSeleccionComprobante.Name = "CheckSeleccionComprobante"
        Me.CheckSeleccionComprobante.Size = New System.Drawing.Size(160, 16)
        Me.CheckSeleccionComprobante.TabIndex = 94
        Me.CheckSeleccionComprobante.Text = "Impuestos de comp. prod. :"
        '
        'CheckSeleccionProducto
        '
        Me.CheckSeleccionProducto.Checked = True
        Me.CheckSeleccionProducto.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckSeleccionProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckSeleccionProducto.Location = New System.Drawing.Point(8, 176)
        Me.CheckSeleccionProducto.Name = "CheckSeleccionProducto"
        Me.CheckSeleccionProducto.Size = New System.Drawing.Size(160, 16)
        Me.CheckSeleccionProducto.TabIndex = 95
        Me.CheckSeleccionProducto.Text = "Impuestos de productos :"
        '
        'CheckTodoProducto
        '
        Me.CheckTodoProducto.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckTodoProducto.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckTodoProducto.Location = New System.Drawing.Point(304, 264)
        Me.CheckTodoProducto.Name = "CheckTodoProducto"
        Me.CheckTodoProducto.Size = New System.Drawing.Size(152, 16)
        Me.CheckTodoProducto.TabIndex = 96
        Me.CheckTodoProducto.Text = "Todos los &productos"
        '
        'ListaProducto
        '
        Me.ListaProducto.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaProducto.HorizontalScrollbar = True
        Me.ListaProducto.Location = New System.Drawing.Point(176, 176)
        Me.ListaProducto.Name = "ListaProducto"
        Me.ListaProducto.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaProducto.Size = New System.Drawing.Size(280, 82)
        Me.ListaProducto.Sorted = True
        Me.ListaProducto.TabIndex = 97
        '
        'ListaComprobante
        '
        Me.ListaComprobante.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaComprobante.HorizontalScrollbar = True
        Me.ListaComprobante.Location = New System.Drawing.Point(176, 56)
        Me.ListaComprobante.Name = "ListaComprobante"
        Me.ListaComprobante.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaComprobante.Size = New System.Drawing.Size(280, 82)
        Me.ListaComprobante.Sorted = True
        Me.ListaComprobante.TabIndex = 98
        '
        'MImpuesto
        '
        Me.AcceptButton = Me.BtnModificar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(592, 374)
        Me.Controls.Add(Me.ListaComprobante)
        Me.Controls.Add(Me.ListaProducto)
        Me.Controls.Add(Me.CheckTodoProducto)
        Me.Controls.Add(Me.CheckSeleccionProducto)
        Me.Controls.Add(Me.CheckSeleccionComprobante)
        Me.Controls.Add(Me.CheckCualquierValor)
        Me.Controls.Add(Me.CheckTodoComprobante)
        Me.Controls.Add(Me.EqtValorNuevo)
        Me.Controls.Add(Me.TexValorNuevo)
        Me.Controls.Add(Me.EqtImpuesto)
        Me.Controls.Add(Me.CmbImpuesto)
        Me.Controls.Add(Me.EqtValorActual)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.TexValorActual)
        Me.MaximizeBox = False
        Me.Name = "MImpuesto"
        Me.Text = "Macro-modificar valor impuesto"
        CType(Me.Imagen1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Dim SeleccionImpuesto As String
    Dim CambioInterno As Boolean

    Private Sub MImpuesto_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(4).MenuItems(8).MenuItems(3).Enabled = True
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
    End Sub

    Private Sub MImpuesto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "money")
        SubIconRegistrar(Imagen1)
        ' Manejo de datos combinada
        CambioInterno = False
        SeleccionImpuesto = ""
    End Sub

  Private Sub TexValorActual_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexValorActual.KeyPress
    SubCondicionNumeroReal(TexValorActual, e.KeyChar)
  End Sub

  Private Sub TexValorNuevo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexValorNuevo.KeyPress
    SubCondicionNumeroReal(TexValorNuevo, e.KeyChar)
  End Sub

  Private Sub MImpuesto_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub MImpuesto_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try
      SubAbrirTblBD("SELECT * FROM VImpuesto")
      SubAbrirTblBD2("SELECT * FROM VTipoComprobanteProducto")
      SubAbrirTblBD3("SELECT * FROM VProducto")
      ' combinada impuesto
      CmbImpuesto.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        CmbImpuesto.Items.Add(FTbl("NombreImpuesto").ToString)
      Next
      ' combinada comprobante de producto
      ListaComprobante.Items.Clear()
      For Ciclo = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(Ciclo)
        ListaComprobante.Items.Add(FTbl2("NombreComprobanteProducto").ToString)
      Next
      ' combinada producto
      ListaProducto.Items.Clear()
      For Ciclo = 0 To TTbl3.Rows.Count - 1
        Dim FTbl3 As DataRow = TTbl3.Rows(Ciclo)
        ListaProducto.Items.Add(FTbl3("NombreProducto").ToString)
      Next
      If SeleccionImpuesto <> "" Then
        CambioInterno = True
        CmbImpuesto.Text = SeleccionImpuesto
        CambioInterno = False
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub CmbImpuesto_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmbImpuesto.SelectedIndexChanged
    SeleccionImpuesto = CmbImpuesto.Text
  End Sub

  Private Sub BtnModificar_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnModificar.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & "para generar la modificación de valores de impuestos"
  End Sub

  Private Sub BtnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificar.Click
    Dim Ciclo As Int32
    Dim CicloComprobante As Int32
    Dim CicloProducto As Int32
    'Dim ExitoComprobante As Boolean
    'Dim ExitoProducto As Boolean
    Dim CondicionComprobante As String
    Dim CondicionProducto As String
    'Dim Errores As Boolean = False
    Try
      If CmbImpuesto.Text = "" Or (CheckSeleccionComprobante.Checked And ListaComprobante.Text = "" And Not CheckTodoComprobante.Checked) Or (CheckSeleccionProducto.Checked And ListaProducto.Text = "" And Not CheckTodoProducto.Checked) Or (Not CheckCualquierValor.Checked And TexValorActual.Text = "") Or TexValorNuevo.Text = "" Then
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' inicialización
        'ExitoComprobante = False
        'ExitoProducto = False
        CondicionComprobante = ""
        CondicionProducto = ""
        ' Saber selección SQL
        'On Error Resume Next
        Cursor = Cursors.WaitCursor
        If CheckSeleccionComprobante.Checked Then
          If CheckTodoComprobante.Checked Then
            CondicionComprobante = "'"
          Else
            For CicloComprobante = 0 To ListaComprobante.SelectedItems.Count - 1
              If CondicionComprobante = "" Then
                CondicionComprobante = "' AND (NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
              Else
                CondicionComprobante += " OR NombreComprobanteProducto = '" & ListaComprobante.SelectedItems(CicloComprobante).ToString & "'"
              End If
            Next
            CondicionComprobante += ")"
          End If
          ' tabla impuestos
          If CheckCualquierValor.Checked Then
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE NombreImpuesto = '" & CmbImpuesto.Text & CondicionComprobante)
          Else
            SubAbrirTblBD("SELECT * FROM VTipoComprobanteProductoImpuesto WHERE Valor = " & FnFormulaNumeroComaPorPunto(TexValorActual.Text) & " AND NombreImpuesto = '" & CmbImpuesto.Text & CondicionComprobante)
          End If
          ' Modificar los valores
          For Ciclo = 0 To TTbl.Rows.Count - 1
            Dim FTbl As DataRow = TTbl.Rows(Ciclo)
            'If CBool(Err.Number) Then
            'MessageBox.Show(CmtRegistroNoExisteModificar & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Errores = True
            'Exit For
            'Else
            ' Registrar las modificaciones
            FTbl("Valor") = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexValorNuevo.Text)), 2)
            FTbl("Usuario") = UsuarioActual
            'If CBool(Err.Number) Then
            'MessageBox.Show(CmtErrorDato & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Errores = True
            'Exit For
            'Else
            ' datos a base
            BDTbl.Update(TTbl)
            TTbl.AcceptChanges()
            'If CBool(Err.Number) Then
            '' Hubo error
            'MessageBox.Show(CmtNoModificado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Errores = True
            'Exit For
            'Else
            ' Indicar que fue con éxito
            'ExitoComprobante = True
            'End If
            'End If
            'End If
          Next
        End If
        'If ExitoComprobante Then
        Cursor = Cursors.Default
        MessageBox.Show(CmtMacroModificar1 & TTbl.Rows.Count & CmtMacroModificar2 & "de comprobantes.", _
                        CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Cursor = Cursors.WaitCursor
        'End If
        If CheckSeleccionProducto.Checked Then
          If CheckTodoProducto.Checked Then
            CondicionProducto = "'"
          Else
            For CicloProducto = 0 To ListaProducto.SelectedItems.Count - 1
              If CondicionProducto = "" Then
                CondicionProducto = "' AND (NombreProducto = '" & ListaProducto.SelectedItems(CicloProducto).ToString & "'"
              Else
                CondicionProducto += " OR NombreProducto = '" & ListaProducto.SelectedItems(CicloProducto).ToString & "'"
              End If
            Next
            CondicionProducto += ")"
          End If
          ' tabla impuestos
          If CheckCualquierValor.Checked Then
            SubAbrirTblBD("SELECT * FROM VProductoImpuesto WHERE NombreImpuesto = '" & CmbImpuesto.Text & CondicionProducto)
          Else
            SubAbrirTblBD("SELECT * FROM VProductoImpuesto WHERE Valor = " & FnFormulaNumeroComaPorPunto(TexValorActual.Text) & " AND NombreImpuesto = '" & CmbImpuesto.Text & CondicionProducto)
          End If
          ' Modificar los valores
          For Ciclo = 0 To TTbl.Rows.Count - 1
            Dim FTbl As DataRow = TTbl.Rows(Ciclo)
            'If CBool(Err.Number) Then
            'MessageBox.Show(CmtRegistroNoExisteModificar & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Errores = True
            'Exit For
            'Else
            ' Registrar las modificaciones
            FTbl("Valor") = FormatNumber(Val(FnFormulaNumeroComaPorPunto(TexValorNuevo.Text)), 2)
            FTbl("Usuario") = UsuarioActual
            'If CBool(Err.Number) Then
            'MessageBox.Show(CmtErrorDato & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Errores = True
            'Exit For
            'Else
            ' datos a base
            BDTbl.Update(TTbl)
            TTbl.AcceptChanges()
            'If CBool(Err.Number) Then
            '' Hubo error
            'MessageBox.Show(CmtNoModificado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Errores = True
            'Exit For
            'Else
            ' Indicar que fue con éxito
            'ExitoProducto = True
            'End If
            'End If
            'End If
          Next
        End If
        'On Error GoTo 0
        Cursor = Cursors.Default
        'If ExitoProducto Then
        MessageBox.Show(CmtMacroModificar1 & TTbl.Rows.Count & CmtMacroModificar2 & "de productos.", CmtTituloMensaje, _
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
        'End If
        ' Si no hay exito ni error, quiere decir que no hay registros que modificar
        ' Indicar el tema con un mensaje
        'If Not ExitoProducto And Not ExitoComprobante And Not Errores Then
        'MessageBox.Show(CmtNoExisteSelección, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End If
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcTodoComprobante_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckTodoComprobante.CheckedChanged
    If CheckTodoComprobante.Checked Then
      ListaComprobante.SelectedIndex = -1
      ListaComprobante.Enabled = False
    Else
      ListaComprobante.Enabled = True
    End If
  End Sub

  Private Sub ChcCualquierValor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckCualquierValor.CheckedChanged
    If CheckCualquierValor.Checked Then
      EqtValorActual.Enabled = False
      TexValorActual.Enabled = False
    Else
      EqtValorActual.Enabled = True
      TexValorActual.Enabled = True
    End If
  End Sub

  Private Sub ChcSeleccionComprobante_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckSeleccionComprobante.CheckedChanged
    If CheckSeleccionComprobante.Checked Then
      ListaComprobante.Enabled = True
      CheckTodoComprobante.Enabled = True
    Else
      ListaComprobante.Enabled = False
      CheckTodoComprobante.Enabled = False
    End If
  End Sub

  Private Sub ChcSeleccionProducto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckSeleccionProducto.CheckedChanged
    If CheckSeleccionProducto.Checked Then
      ListaProducto.Enabled = True
      CheckTodoProducto.Enabled = True
    Else
      ListaProducto.Enabled = False
      CheckTodoProducto.Enabled = False
    End If
  End Sub

  Private Sub ChcTodoProducto_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckTodoProducto.CheckedChanged
    If CheckTodoProducto.Checked Then
      ListaProducto.SelectedIndex = -1
      ListaProducto.Enabled = False
    Else
      ListaProducto.Enabled = True
    End If
  End Sub

End Class
