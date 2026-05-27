Public Class MPrecio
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
    Public WithEvents BtnModificar As System.Windows.Forms.Button
    Friend WithEvents ListaClienteProveedor As System.Windows.Forms.ListBox
    Friend WithEvents EqtClienteProveedor As System.Windows.Forms.Label
    Friend WithEvents EtuquetaVariación As System.Windows.Forms.Label
    Friend WithEvents TexVariacion As System.Windows.Forms.TextBox
    Friend WithEvents DisSeleccion As System.Windows.Forms.GroupBox
    Friend WithEvents OpnTodos As System.Windows.Forms.RadioButton
    Friend WithEvents OpnCliente As System.Windows.Forms.RadioButton
    Friend WithEvents OpnProveedor As System.Windows.Forms.RadioButton
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    Friend WithEvents CheckListaPrecio As System.Windows.Forms.CheckBox
    Friend WithEvents ListaListaPrecio As System.Windows.Forms.ListBox
    Friend WithEvents DisComentario As System.Windows.Forms.GroupBox
    Friend WithEvents EqtComentario As System.Windows.Forms.Label
    Friend WithEvents EqtListaPrecio As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.BtnModificar = New System.Windows.Forms.Button
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.ListaClienteProveedor = New System.Windows.Forms.ListBox
        Me.ListaListaPrecio = New System.Windows.Forms.ListBox
        Me.EqtClienteProveedor = New System.Windows.Forms.Label
        Me.EqtListaPrecio = New System.Windows.Forms.Label
        Me.EtuquetaVariación = New System.Windows.Forms.Label
        Me.TexVariacion = New System.Windows.Forms.TextBox
        Me.DisSeleccion = New System.Windows.Forms.GroupBox
        Me.OpnTodos = New System.Windows.Forms.RadioButton
        Me.OpnCliente = New System.Windows.Forms.RadioButton
        Me.OpnProveedor = New System.Windows.Forms.RadioButton
        Me.CheckListaPrecio = New System.Windows.Forms.CheckBox
        Me.DisComentario = New System.Windows.Forms.GroupBox
        Me.EqtComentario = New System.Windows.Forms.Label
        Me.DisSeleccion.SuspendLayout()
        Me.DisComentario.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnModificar
        '
        Me.BtnModificar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnModificar.BackColor = System.Drawing.SystemColors.Control
        Me.BtnModificar.Cursor = Cursors.Default
        Me.BtnModificar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnModificar.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnModificar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnModificar.Location = New System.Drawing.Point(464, 48)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnModificar.Size = New System.Drawing.Size(104, 32)
        Me.BtnModificar.TabIndex = 85
        Me.BtnModificar.Text = "&Modificar datos"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(504, 8)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 86
        Me.Imagen1.TabStop = False
        '
        'ListaClienteProveedor
        '
        Me.ListaClienteProveedor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaClienteProveedor.Location = New System.Drawing.Point(8, 152)
        Me.ListaClienteProveedor.Name = "ListaClienteProveedor"
        Me.ListaClienteProveedor.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaClienteProveedor.Size = New System.Drawing.Size(208, 186)
        Me.ListaClienteProveedor.Sorted = True
        Me.ListaClienteProveedor.TabIndex = 90
        '
        'ListaListaPrecio
        '
        Me.ListaListaPrecio.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListaListaPrecio.Location = New System.Drawing.Point(232, 152)
        Me.ListaListaPrecio.Name = "ListaListaPrecio"
        Me.ListaListaPrecio.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.ListaListaPrecio.Size = New System.Drawing.Size(208, 160)
        Me.ListaListaPrecio.Sorted = True
        Me.ListaListaPrecio.TabIndex = 91
        '
        'EqtClienteProveedor
        '
        Me.EqtClienteProveedor.AutoSize = True
        Me.EqtClienteProveedor.Location = New System.Drawing.Point(16, 136)
        Me.EqtClienteProveedor.Name = "EqtClienteProveedor"
        Me.EqtClienteProveedor.Size = New System.Drawing.Size(0, 16)
        Me.EqtClienteProveedor.TabIndex = 92
        '
        'EqtListaPrecio
        '
        Me.EqtListaPrecio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EqtListaPrecio.AutoSize = True
        Me.EqtListaPrecio.Location = New System.Drawing.Point(240, 136)
        Me.EqtListaPrecio.Name = "EqtListaPrecio"
        Me.EqtListaPrecio.Size = New System.Drawing.Size(138, 16)
        Me.EqtListaPrecio.TabIndex = 93
        Me.EqtListaPrecio.Text = "Selección lista de precios :"
        '
        'EtuquetaVariación
        '
        Me.EtuquetaVariación.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EtuquetaVariación.AutoSize = True
        Me.EtuquetaVariación.Location = New System.Drawing.Point(328, 56)
        Me.EtuquetaVariación.Name = "EtuquetaVariación"
        Me.EtuquetaVariación.Size = New System.Drawing.Size(71, 16)
        Me.EtuquetaVariación.TabIndex = 94
        Me.EtuquetaVariación.Text = "Variación % :"
        '
        'TexVariacion
        '
        Me.TexVariacion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexVariacion.Location = New System.Drawing.Point(320, 72)
        Me.TexVariacion.Name = "TexVariacion"
        Me.TexVariacion.Size = New System.Drawing.Size(120, 20)
        Me.TexVariacion.TabIndex = 95
        Me.TexVariacion.Text = ""
        Me.TexVariacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DisSeleccion
        '
        Me.DisSeleccion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisSeleccion.Controls.Add(Me.OpnTodos)
        Me.DisSeleccion.Controls.Add(Me.OpnCliente)
        Me.DisSeleccion.Controls.Add(Me.OpnProveedor)
        Me.DisSeleccion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisSeleccion.Location = New System.Drawing.Point(16, 24)
        Me.DisSeleccion.Name = "DisSeleccion"
        Me.DisSeleccion.Size = New System.Drawing.Size(240, 104)
        Me.DisSeleccion.TabIndex = 96
        Me.DisSeleccion.TabStop = False
        Me.DisSeleccion.Text = "Tipo selección"
        '
        'OpnTodos
        '
        Me.OpnTodos.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnTodos.Location = New System.Drawing.Point(16, 72)
        Me.OpnTodos.Name = "OpnTodos"
        Me.OpnTodos.Size = New System.Drawing.Size(216, 16)
        Me.OpnTodos.TabIndex = 92
        Me.OpnTodos.Text = "&Todos"
        '
        'OpnCliente
        '
        Me.OpnCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnCliente.Location = New System.Drawing.Point(16, 48)
        Me.OpnCliente.Name = "OpnCliente"
        Me.OpnCliente.Size = New System.Drawing.Size(216, 16)
        Me.OpnCliente.TabIndex = 91
        Me.OpnCliente.Text = "Por &cliente en lista de precios por cliente"
        '
        'OpnProveedor
        '
        Me.OpnProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.OpnProveedor.Location = New System.Drawing.Point(16, 24)
        Me.OpnProveedor.Name = "OpnProveedor"
        Me.OpnProveedor.Size = New System.Drawing.Size(216, 16)
        Me.OpnProveedor.TabIndex = 90
        Me.OpnProveedor.Text = "Por p&roveedor y lista de precios"
        '
        'CheckListaPrecio
        '
        Me.CheckListaPrecio.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckListaPrecio.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckListaPrecio.Location = New System.Drawing.Point(240, 320)
        Me.CheckListaPrecio.Name = "CheckListaPrecio"
        Me.CheckListaPrecio.Size = New System.Drawing.Size(200, 16)
        Me.CheckListaPrecio.TabIndex = 123
        Me.CheckListaPrecio.Text = "Todas las listas de precios"
        '
        'DisComentario
        '
        Me.DisComentario.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DisComentario.Controls.Add(Me.EqtComentario)
        Me.DisComentario.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.DisComentario.Location = New System.Drawing.Point(448, 168)
        Me.DisComentario.Name = "DisComentario"
        Me.DisComentario.Size = New System.Drawing.Size(120, 96)
        Me.DisComentario.TabIndex = 124
        Me.DisComentario.TabStop = False
        '
        'EqtComentario
        '
        Me.EqtComentario.Location = New System.Drawing.Point(8, 16)
        Me.EqtComentario.Name = "EqtComentario"
        Me.EqtComentario.Size = New System.Drawing.Size(104, 72)
        Me.EqtComentario.TabIndex = 0
        Me.EqtComentario.Text = "Primero elegir el ""Tipo de selección"", luego los clientes o proveedores, o las li" & _
        "stas de precios."
        '
        'MPrecio
        '
        Me.AcceptButton = Me.BtnModificar
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(584, 358)
        Me.Controls.Add(Me.DisComentario)
        Me.Controls.Add(Me.CheckListaPrecio)
        Me.Controls.Add(Me.DisSeleccion)
        Me.Controls.Add(Me.TexVariacion)
        Me.Controls.Add(Me.EtuquetaVariación)
        Me.Controls.Add(Me.EqtListaPrecio)
        Me.Controls.Add(Me.EqtClienteProveedor)
        Me.Controls.Add(Me.ListaListaPrecio)
        Me.Controls.Add(Me.ListaClienteProveedor)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.Imagen1)
        Me.Name = "MPrecio"
        Me.Text = "Macro-modificar precios de productos"
        Me.DisSeleccion.ResumeLayout(False)
        Me.DisComentario.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

#End Region

  Private Sub TexVariacion_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TexVariacion.KeyPress
    SubCondicionNumeroReal(TexVariacion, e.KeyChar)
  End Sub

  Private Sub MPrecio_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
    CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(12).Enabled = True
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub MPrecio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    SubIconVentana(Me, "money")
    SubIconRegistrar(Imagen1)
  End Sub

  Private Sub MPrecio_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
    CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
  End Sub

  Private Sub MPrecio_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
    Dim Ciclo As Int32
    Try

      If VentaTec.TmrBloqueo.Enabled Then
        VentaTec.TmrBloqueo.Stop()
        VentaTec.TmrBloqueo.Start()
      End If

      SubAbrirTblBD("SELECT * FROM VListaPrecio")
      ' combinada de lista de precios
      ListaListaPrecio.Items.Clear()
      For Ciclo = 0 To TTbl.Rows.Count - 1
        Dim FTbl As DataRow = TTbl.Rows(Ciclo)
        ListaListaPrecio.Items.Add(FTbl("NombreListaPrecio").ToString)
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub ChcListaPrecio_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckListaPrecio.CheckedChanged
    If CheckListaPrecio.Checked Then
      EqtListaPrecio.Enabled = False
      ListaListaPrecio.SelectedIndex = -1
      ListaListaPrecio.Enabled = False
    Else
      EqtListaPrecio.Enabled = True
      ListaListaPrecio.Enabled = True
    End If
  End Sub

  Private Sub OpnCliente_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnCliente.CheckedChanged
    Dim Ciclo As Int32
    Try
      If OpnCliente.Checked Then
        Cursor = Cursors.WaitCursor
        EqtListaPrecio.Enabled = False
        ListaListaPrecio.SelectedIndex = -1
        ListaListaPrecio.Enabled = False
        CheckListaPrecio.Checked = False
        CheckListaPrecio.Enabled = False
        EqtClienteProveedor.Enabled = True
        ListaClienteProveedor.Enabled = True
        EqtClienteProveedor.Text = "Cliente :"
        SubAbrirTblBD("SELECT * FROM VCliente")
        ' combinada como cliente
        ListaClienteProveedor.Items.Clear()
        For Ciclo = 0 To TTbl.Rows.Count - 1
          Dim FTbl As DataRow = TTbl.Rows(Ciclo)
          ListaClienteProveedor.Items.Add(FTbl("NombreCliente").ToString)
        Next
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub OpnProveedor_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnProveedor.CheckedChanged
    Dim Ciclo As Int32
    Try
      If OpnProveedor.Checked Then
        Cursor = Cursors.WaitCursor
        EqtListaPrecio.Enabled = True
        ListaListaPrecio.Enabled = True
        CheckListaPrecio.Enabled = True
        EqtClienteProveedor.Enabled = True
        ListaClienteProveedor.Enabled = True
        EqtClienteProveedor.Text = "Proveedor :"
        SubAbrirTblBD("SELECT * FROM VProveedor")
        ' combinada proveedor
        ListaClienteProveedor.Items.Clear()
        For Ciclo = 0 To TTbl.Rows.Count - 1
          Dim FTbl As DataRow = TTbl.Rows(Ciclo)
          If Not (FTbl("NombreProveedor").ToString = SinProveedor Or FTbl("NombreProveedor").ToString = UsualmenteProducido) Then ListaClienteProveedor.Items.Add(FTbl("NombreProveedor").ToString)
        Next
        Cursor = Cursors.Default
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub OpnTodos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpnTodos.CheckedChanged
    If OpnTodos.Checked Then
      EqtClienteProveedor.Enabled = True
      ListaClienteProveedor.Enabled = False
      ListaClienteProveedor.SelectedIndex = -1
      EqtListaPrecio.Enabled = True
      ListaListaPrecio.Enabled = True
      CheckListaPrecio.Enabled = True
    End If
  End Sub

  Private Sub BtnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnModificar.Click
    Dim CicloProducto As Int32
    Dim CicloLista As Int32
    Dim CicloCliente As Int32
    Dim Errores As Boolean = False
    Dim PrecioModificado As Boolean = False
    Try
      If TexVariacion.Text = "" Then
        ' No hay porcentaje de variación
        MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
      Else
        ' Preguntar para confirmar la modificación de precio
        If MessageBox.Show(CmtModificarPrecio & vbCrLf & CmtContinuar, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          ' Se hace la modificación
          Cursor = Cursors.WaitCursor
          ' Diferenciar criterio de modificación
          If OpnCliente.Checked Then
            ' Modificar las listas de precios por cliente de los clientes seleccionados
            For CicloCliente = 0 To ListaClienteProveedor.SelectedItems.Count - 1
              ' Saber la lista del cliente
              SubAbrirTblBD2("SELECT * FROM VListaPrecioPorCliente WHERE NombreCliente = '" & ListaClienteProveedor.SelectedItems.Item(CicloCliente).ToString & "'")
              ' Modficar precio
              SubModficarPrecio(Errores, PrecioModificado)
              If Errores Then Exit For
            Next
            ' Indicar en tal caso éxito
            If PrecioModificado And Not Errores Then
              ' Se modificaron precios y no hay errores ya que no es verdadero
              MessageBox.Show(CmtMacroModificar1 & ListaClienteProveedor.SelectedItems.Count & CmtMacroModificarLista, CmtTituloMensaje, _
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
          ElseIf OpnProveedor.Checked Then
            ' SQL con los productos proveidos por los proveedores seleccionados, y a estos modificar precio de las listas seleccionadas
            For CicloProducto = 0 To ListaClienteProveedor.SelectedItems.Count - 1
              ' Saber el producto
              SubAbrirTblBD("SELECT * FROM VProducto WHERE ProveedorProducido = '" & ListaClienteProveedor.SelectedItems.Item(CicloProducto).ToString & "'")
              Dim FTbl As DataRow = TTbl.Rows(0)
              '' Saber si hubo error
              'If Not FnErrorADONET(Me) Then
              ' No hubo error
              ' Modificar el producto en las listas seleccionadas
              If CheckListaPrecio.Checked Then
                ' Modificar precio de todas las listas
                SubAbrirTblBD2("SELECT * FROM VListaPrecioPorLista WHERE NombreProducto = '" & FTbl("NombreProducto").ToString & "'")
                ' Modficar precio
                ' ATENCION: EN EL FOR NEXT SE HACE EL CICLO DE REGISTROS
                SubModficarPrecio(Errores, PrecioModificado)
                ' Inidcar en tal caso éxito
                If PrecioModificado And Not Errores Then
                  ' Se modificaron precios y no hay errores ya que no es verdadero
                  MessageBox.Show(CmtMacroModificar1 & TTbl2.Rows.Count & CmtMacroModificar2 & CmtMacroModificarPrecio, CmtTituloMensaje, _
                                  MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
              Else
                ' Modificar las listas seleccionadas
                For CicloLista = 0 To ListaListaPrecio.SelectedItems.Count - 1
                  ' Modificar precio de las listas selecciondas
                  SubAbrirTblBD2("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & ListaListaPrecio.SelectedItems.Item(CicloLista).ToString & "' AND NombreProducto = '" & FTbl("NombreProducto").ToString & "'")
                  ' Modficar precio
                  SubModficarPrecio(Errores, PrecioModificado)
                  If Errores Then Exit For
                Next
                If PrecioModificado And Not Errores Then
                  ' Se modificaron precios y no hay errores ya que no es verdadero
                  MessageBox.Show(CmtMacroModificar1 & ListaListaPrecio.SelectedItems.Count & CmtMacroModificarLista, CmtTituloMensaje, _
                                  MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
              End If
              If Errores Then Exit For
              'Else
              'Errores = True
              'End If
            Next
          Else
            ' Modificar la totalidad de las listas de precios seleccionadas
            ' SQL con los productos proveidos por los proveedores seleccionados, y a estos modificar precio de las listas seleccionadas
            If CheckListaPrecio.Checked Then
              ' Modificar todas listas
              SubAbrirTblBD2("SELECT * FROM VListaPrecioPorLista")
              ' Modficar precio
              SubModficarPrecio(Errores, PrecioModificado)
              If PrecioModificado And Not Errores Then
                ' Se modificaron precios y no hay errores ya que no es verdadero
                MessageBox.Show(CmtMacroModificar1 & TTbl2.Rows.Count & CmtMacroModificar2 & CmtMacroModificarPrecio, CmtTituloMensaje, _
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
              End If
            Else
              ' Modificar las listas seleccionadas
              For CicloLista = 0 To ListaListaPrecio.SelectedItems.Count - 1
                SubAbrirTblBD2("SELECT * FROM VListaPrecioPorLista WHERE NombreListaPrecio = '" & ListaListaPrecio.SelectedItems.Item(CicloLista).ToString & "'")
                ' Modficar precio
                SubModficarPrecio(Errores, PrecioModificado)
                If Errores Then Exit For
              Next
              If PrecioModificado And Not Errores Then
                ' Se modificaron precios y no hay errores ya que no es verdadero
                MessageBox.Show(CmtMacroModificar1 & ListaListaPrecio.SelectedItems.Count & CmtMacroModificarLista, CmtTituloMensaje, _
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
              End If
            End If
          End If
          'On Error GoTo 0
          Cursor = Cursors.Default
          ' Si hubo error, se indicó en su momento
          ' Si hubo modificación, se indicó en su momento
          ' Decir si se modificaron precio o no
          ' Si no hubo error y no hay PrecioModificado no existieron registros
          If Not PrecioModificado And Not Errores Then
            ' No hay registros
            MessageBox.Show(CmtNoExisteSelección, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
          End If
        End If
      End If
    Catch ex As Exception
      Cursor = Cursors.Default
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Private Sub SubModficarPrecio(ByRef Errores As Boolean, ByRef PrecioModificado As Boolean)
    ' Cada vez que se ingresa aquí es porque se abrió la Tbl2 y se modifican todos los precios de selección SQL
    Dim CicloPrecio As Int32
    Dim PrecioActual As Double
    Try
      ' Modificar el precio en lo porcentual
      For CicloPrecio = 0 To TTbl2.Rows.Count - 1
        Dim FTbl2 As DataRow = TTbl2.Rows(CicloPrecio)
        PrecioActual = Val(FnFormulaNumeroComaPorPunto(FTbl2("Precio").ToString))
        FTbl2("Precio") = FormatNumber(PrecioActual * (1 + (Val(FnFormulaNumeroComaPorPunto(TexVariacion.Text)) / 100)), CantidadDecimalPrecio)
        ' datos a base
        BDTbl2.Update(TTbl2)
        TTbl2.AcceptChanges()
        PrecioModificado = True
      Next
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Errores = True
    End Try
  End Sub

End Class
