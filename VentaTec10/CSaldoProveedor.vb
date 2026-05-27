Imports System.Drawing.Printing

Public Class CSaldoProveedor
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
    Friend WithEvents EqtSaldo As System.Windows.Forms.Label
    Friend WithEvents TexSaldo As System.Windows.Forms.TextBox
    Friend WithEvents CmbProveedor As System.Windows.Forms.ComboBox
    Friend WithEvents EqtProveedor As System.Windows.Forms.Label
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Public WithEvents BtnImprimir As System.Windows.Forms.Button
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents TblResumen As System.Windows.Forms.ListView
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents BtnResumen As System.Windows.Forms.Button
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtSaldo = New System.Windows.Forms.Label
        Me.TexSaldo = New System.Windows.Forms.TextBox
        Me.CmbProveedor = New System.Windows.Forms.ComboBox
        Me.EqtProveedor = New System.Windows.Forms.Label
        Me.BtnCImpresion = New System.Windows.Forms.Button
        Me.BtnImprimir = New System.Windows.Forms.Button
        Me.Imagen3 = New System.Windows.Forms.PictureBox
        Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker
        Me.EqtDesdeFecha = New System.Windows.Forms.Label
        Me.EqtHastaFecha = New System.Windows.Forms.Label
        Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker
        Me.TblResumen = New System.Windows.Forms.ListView
        Me.PrintDocumento = New System.Drawing.Printing.PrintDocument
        Me.BtnResumen = New System.Windows.Forms.Button
        Me.CheckPrevisualizar = New System.Windows.Forms.CheckBox
        Me.Imagen1 = New System.Windows.Forms.PictureBox
        Me.SuspendLayout()
        '
        'EqtSaldo
        '
        Me.EqtSaldo.AutoSize = True
        Me.EqtSaldo.Location = New System.Drawing.Point(16, 48)
        Me.EqtSaldo.Name = "EqtSaldo"
        Me.EqtSaldo.Size = New System.Drawing.Size(73, 16)
        Me.EqtSaldo.TabIndex = 128
        Me.EqtSaldo.Text = "Ultimo saldo :"
        '
        'TexSaldo
        '
        Me.TexSaldo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TexSaldo.BackColor = System.Drawing.SystemColors.Control
        Me.TexSaldo.Location = New System.Drawing.Point(136, 48)
        Me.TexSaldo.Name = "TexSaldo"
        Me.TexSaldo.ReadOnly = True
        Me.TexSaldo.Size = New System.Drawing.Size(88, 20)
        Me.TexSaldo.TabIndex = 127
        Me.TexSaldo.Text = ""
        '
        'CmbProveedor
        '
        Me.CmbProveedor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbProveedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProveedor.Location = New System.Drawing.Point(136, 16)
        Me.CmbProveedor.Name = "CmbProveedor"
        Me.CmbProveedor.Size = New System.Drawing.Size(208, 21)
        Me.CmbProveedor.Sorted = True
        Me.CmbProveedor.TabIndex = 0
        '
        'EqtProveedor
        '
        Me.EqtProveedor.AutoSize = True
        Me.EqtProveedor.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtProveedor.Location = New System.Drawing.Point(16, 16)
        Me.EqtProveedor.Name = "EqtProveedor"
        Me.EqtProveedor.Size = New System.Drawing.Size(114, 16)
        Me.EqtProveedor.TabIndex = 126
        Me.EqtProveedor.Text = "Selección proveedor :"
        '
        'BtnCImpresion
        '
        Me.BtnCImpresion.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnCImpresion.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnCImpresion.Location = New System.Drawing.Point(472, 64)
        Me.BtnCImpresion.Name = "BtnCImpresion"
        Me.BtnCImpresion.Size = New System.Drawing.Size(96, 16)
        Me.BtnCImpresion.TabIndex = 6
        Me.BtnCImpresion.Text = "Config. Imp."
        '
        'BtnImprimir
        '
        Me.BtnImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnImprimir.BackColor = System.Drawing.SystemColors.Control
        Me.BtnImprimir.Cursor = Cursors.Default
        Me.BtnImprimir.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnImprimir.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnImprimir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnImprimir.Location = New System.Drawing.Point(472, 80)
        Me.BtnImprimir.Name = "BtnImprimir"
        Me.BtnImprimir.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnImprimir.Size = New System.Drawing.Size(97, 25)
        Me.BtnImprimir.TabIndex = 4
        Me.BtnImprimir.Text = "&Imprimir"
        '
        'Imagen3
        '
        Me.Imagen3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen3.Cursor = Cursors.Default
        Me.Imagen3.Location = New System.Drawing.Point(504, 24)
        Me.Imagen3.Name = "Imagen3"
        Me.Imagen3.Size = New System.Drawing.Size(32, 32)
        Me.Imagen3.TabIndex = 142
        Me.Imagen3.TabStop = False
        '
        'DiaHastaFecha
        '
        Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DiaHastaFecha.Location = New System.Drawing.Point(136, 112)
        Me.DiaHastaFecha.Name = "DiaHastaFecha"
        Me.DiaHastaFecha.Size = New System.Drawing.Size(208, 20)
        Me.DiaHastaFecha.TabIndex = 2
        '
        'EqtDesdeFecha
        '
        Me.EqtDesdeFecha.AutoSize = True
        Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 80)
        Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
        Me.EqtDesdeFecha.Size = New System.Drawing.Size(86, 16)
        Me.EqtDesdeFecha.TabIndex = 140
        Me.EqtDesdeFecha.Text = "Desde la fecha :"
        '
        'EqtHastaFecha
        '
        Me.EqtHastaFecha.AutoSize = True
        Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 112)
        Me.EqtHastaFecha.Name = "EqtHastaFecha"
        Me.EqtHastaFecha.Size = New System.Drawing.Size(83, 16)
        Me.EqtHastaFecha.TabIndex = 139
        Me.EqtHastaFecha.Text = "Hasta la fecha :"
        '
        'DiaDesdeFecha
        '
        Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DiaDesdeFecha.Location = New System.Drawing.Point(136, 80)
        Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
        Me.DiaDesdeFecha.Size = New System.Drawing.Size(208, 20)
        Me.DiaDesdeFecha.TabIndex = 1
        '
        'TblResumen
        '
        Me.TblResumen.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblResumen.Location = New System.Drawing.Point(16, 176)
        Me.TblResumen.Name = "TblResumen"
        Me.TblResumen.Size = New System.Drawing.Size(656, 266)
        Me.TblResumen.TabIndex = 8
        Me.TblResumen.View = System.Windows.Forms.View.Details
        '
        'PrintDocumento
        '
        '
        'BtnResumen
        '
        Me.BtnResumen.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnResumen.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.BtnResumen.Location = New System.Drawing.Point(360, 80)
        Me.BtnResumen.Name = "BtnResumen"
        Me.BtnResumen.Size = New System.Drawing.Size(104, 24)
        Me.BtnResumen.TabIndex = 3
        Me.BtnResumen.Text = "&Calcular resumen"
        '
        'CheckPrevisualizar
        '
        Me.CheckPrevisualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CheckPrevisualizar.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CheckPrevisualizar.Location = New System.Drawing.Point(480, 104)
        Me.CheckPrevisualizar.Name = "CheckPrevisualizar"
        Me.CheckPrevisualizar.Size = New System.Drawing.Size(80, 16)
        Me.CheckPrevisualizar.TabIndex = 5
        Me.CheckPrevisualizar.Text = "&Previsualizar"
        '
        'Imagen1
        '
        Me.Imagen1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Imagen1.Cursor = Cursors.Default
        Me.Imagen1.Location = New System.Drawing.Point(400, 24)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 216
        Me.Imagen1.TabStop = False
        '
        'CSaldoProveedor
        '
        Me.AcceptButton = Me.BtnResumen
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(688, 456)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.CheckPrevisualizar)
        Me.Controls.Add(Me.BtnResumen)
        Me.Controls.Add(Me.EqtDesdeFecha)
        Me.Controls.Add(Me.EqtHastaFecha)
        Me.Controls.Add(Me.EqtSaldo)
        Me.Controls.Add(Me.TexSaldo)
        Me.Controls.Add(Me.EqtProveedor)
        Me.Controls.Add(Me.BtnCImpresion)
        Me.Controls.Add(Me.BtnImprimir)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.DiaHastaFecha)
        Me.Controls.Add(Me.DiaDesdeFecha)
        Me.Controls.Add(Me.TblResumen)
        Me.Controls.Add(Me.CmbProveedor)
        Me.Name = "CSaldoProveedor"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Dim Listado As Boolean
    Dim InformacionImpresion As String

    Private Sub SubConfigurarTblResumen()
        With TblResumen
            .FullRowSelect = True
            With .Columns
                .Add("Fecha", 100, HorizontalAlignment.Left)
                .Add("Concepto", 140, HorizontalAlignment.Left)
                .Add("Imputación", 130, HorizontalAlignment.Left)
                .Add("Débito", 80, HorizontalAlignment.Right)
                .Add("Crédito", 80, HorizontalAlignment.Right)
                .Add("Saldo", 100, HorizontalAlignment.Right)
            End With
        End With
    End Sub

    Private Sub CSaldoProveedor_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        If Listado Then
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(4).Enabled = True
        Else
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(1).Enabled = True
        End If
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnCSaldoProveedor.Enabled = True
    End Sub

    Private Sub CSaldoProveedor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "01000")
        SubIcon(Imagen1, "01000")
        SubIconImprimir(Imagen3)
        ' Configurar tabla
        SubConfigurarTblResumen()
        If VentanaComoListado Then
            Me.Text = "Listado cuenta corriente proveedores"
            Listado = True
        Else
            Me.Text = "Consulta saldos acreedores proveedores"
            Listado = False
        End If
        DiaDesdeFecha.Value = Today.Date.AddDays(-7)
    End Sub

    Private Sub SubResumenProveedor()
        Dim Fila As Int32
        Dim Ciclo As Int32
        Dim FechaDesde As Date
        Dim FechaHasta As Date
        Try
            ' inicializar
            TblResumen.Items.Clear()
            TexSaldo.Text = ""
            FechaDesde = DiaDesdeFecha.Value
            FechaHasta = DiaHastaFecha.Value
            Cursor = Cursors.WaitCursor
            SubAbrirTblBDRgt("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & CmbProveedor.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha DESC, Hora DESC")
            ' Saber si hay registros
            If TTblRgt.Rows.Count = 0 Then
                ' No hay registros
                MessageBox.Show(CmtNoRegistro, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                Dim FTblRgtB As DataRow = TTblRgt.Rows(0)
                TexSaldo.Text = FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2)
                With TblResumen
                    For Ciclo = 0 To TTblRgt.Rows.Count - 1
                        Dim FTblRgt As DataRow = TTblRgt.Rows(Ciclo)
                        Fila = .Items.Count - 1
                        .Items.Add(FormatDateTime(CDate(FTblRgt("Fecha").ToString), DateFormat.ShortDate), Fila)
                        Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt("PtoVtaComprobanteDineroProducto").ToString.Length)
                        Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt("NumeroComprobanteDineroProducto").ToString.Length)
                        .Items(Fila + 1).SubItems.Add(FTblRgt("ReferenciaDineroProducto").ToString & Space(1) & FTblRgt("LetraDineroProducto").ToString & Space(1) & CeroPtoVta & FTblRgt("PtoVtaComprobanteDineroProducto").ToString & Guion & CeroNumero & FTblRgt("NumeroComprobanteDineroProducto").ToString)
                        Dim CeroPtoVtaImputar As String = New String(Chr(48), 4 - FTblRgt("PtoVtaComprobanteImputar").ToString.Length)
                        Dim CeroNumeroImputar As String = New String(Chr(48), 8 - FTblRgt("NumeroComprobanteImputar").ToString.Length)
                        .Items(Fila + 1).SubItems.Add(FTblRgt("ReferenciaImputar").ToString & Space(1) & CeroPtoVtaImputar & FTblRgt("PtoVtaComprobanteImputar").ToString & Guion & CeroNumeroImputar & FTblRgt("NumeroComprobanteImputar").ToString)
                        If FTblRgt("Debito").ToString = "" Then
                            .Items(Fila + 1).SubItems.Add("")
                        Else
                            .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("Debito").ToString, 2))
                        End If
                        If FTblRgt("Credito").ToString = "" Then
                            .Items(Fila + 1).SubItems.Add("")
                        Else
                            .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("Credito").ToString, 2))
                        End If
                        .Items(Fila + 1).SubItems.Add(FormatNumber(FTblRgt("SaldoPosterior").ToString, 2))
                    Next
                End With
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbProveedor_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbProveedor.SelectedIndexChanged
        Try
            ' saldo
            SubAbrirTblBDRgt("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & CmbProveedor.Text & "' ORDER BY Fecha DESC, Hora DESC")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            TexSaldo.Text = FormatNumber(FTblRgt("SaldoPosterior").ToString, 2)
            TblResumen.Items.Clear()
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            TexSaldo.Text = ""
        End Try
    End Sub

    Private Sub CSaldoProveedor_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VProveedor")
            ' combinada proveedor
            CmbProveedor.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                If Not (FTbl("NombreProveedor").ToString = SinProveedor Or FTbl("NombreProveedor").ToString = UsualmenteProducido) Then CmbProveedor.Items.Add(FTbl("NombreProveedor").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TblResumen_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblResumen.ColumnClick
        MessageBox.Show(CmtNoOrden, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub BtnCImpresion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCImpresion.Click
        Try
            Dim psd As New PageSetupDialog
            With psd
                .Document = PrintDocumento
                .PageSettings = PrintDocumento.DefaultPageSettings
            End With

            If psd.ShowDialog = DialogResult.OK Then
                PrintDocumento.DefaultPageSettings = psd.PageSettings
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
        Dim Ciclo As Int32
        Dim FechaDesde As Date
        Dim FechaHasta As Date
        Try
            Cursor = Cursors.WaitCursor
            ' inicialización
            InformacionImpresion = ""
            If CmbProveedor.Text = "" Or DiaDesdeFecha.Value = Nothing Or DiaHastaFecha.Value = Nothing Then
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' SQL del banco seleccionado y sus respectivas fechas
                FechaDesde = DiaDesdeFecha.Value
                FechaHasta = DiaHastaFecha.Value
                SubAbrirTblBDRgt("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & CmbProveedor.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, Hora")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                ' Indicar banco
                InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                InformacionImpresion += "Proveedor seleccionado : " & FTblRgt("NombreProveedorDineroProducto").ToString & vbCrLf & vbTab
                For Ciclo = 0 To TTblRgt.Rows.Count - 1
                    Dim FTblRgtB As DataRow = TTblRgt.Rows(Ciclo)
                    Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobanteDineroProducto").ToString.Length)
                    Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobanteDineroProducto").ToString.Length)
                    Dim CeroPtoVtaImputar As String = New String(Chr(48), 4 - FTblRgtB("PtoVtaComprobanteImputar").ToString.Length)
                    Dim CeroNumeroImputar As String = New String(Chr(48), 8 - FTblRgtB("NumeroComprobanteImputar").ToString.Length)
                    ' a impresión
                    If FTblRgtB("Debito").ToString = "" Then
                        InformacionImpresion += FTblRgtB("ReferenciaDineroProducto").ToString & Space(1) & FTblRgtB("LetraDineroProducto").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobanteDineroProducto").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobanteDineroProducto").ToString & Space(2) & FTblRgtB("ReferenciaImputar").ToString & Space(1) & CeroPtoVtaImputar & FTblRgtB("PtoVtaComprobanteImputar").ToString & Guion & CeroNumeroImputar & FTblRgtB("NumeroComprobanteImputar").ToString & Space(2) & FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(28 - FormatNumber(FTblRgtB("Credito").ToString, 2).Length) & FormatNumber(FTblRgtB("Credito").ToString, 2) & Space(14 - FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2).Length) & FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2) & vbCrLf & vbTab
                    Else
                        InformacionImpresion += FTblRgtB("ReferenciaDineroProducto").ToString & Space(1) & FTblRgtB("LetraDineroProducto").ToString & Space(1) & CeroPtoVta & FTblRgtB("PtoVtaComprobanteDineroProducto").ToString & Guion & CeroNumero & FTblRgtB("NumeroComprobanteDineroProducto").ToString & Space(2) & FTblRgtB("ReferenciaImputar").ToString & Space(1) & CeroPtoVtaImputar & FTblRgtB("PtoVtaComprobanteImputar").ToString & Guion & CeroNumeroImputar & FTblRgtB("NumeroComprobanteImputar").ToString & Space(2) & FormatDateTime(CDate(FTblRgtB("Fecha").ToString), DateFormat.ShortDate) & Space(14 - FormatNumber(FTblRgtB("Debito").ToString, 2).Length) & FormatNumber(FTblRgtB("Debito").ToString, 2) & Space(28 - FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2).Length) & FormatNumber(FTblRgtB("SaldoPosterior").ToString, 2) & vbCrLf & vbTab
                    End If
                Next
                If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()
                If CheckPrevisualizar.Checked Then
                    ' Previsualización
                    Dim ppd As New PrintPreviewDialog
                    With ppd
                        .Document = PrintDocumento
                        .Text = CmtTituloMensaje
                        .Icon = New System.Drawing.Icon(Application.StartupPath & "\MundoTec.ico")
                        .ShowDialog()
                    End With
                Else
                    ' Impresión directa
                    Dim pd As New PrintDialog
                    With pd
                        .Document = PrintDocumento
                        .AllowSomePages = True
                        If .ShowDialog = DialogResult.OK Then PrintDocumento.Print()
                    End With
                End If
                If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
        End Try
    End Sub

    Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
    End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32
        ' Declare a variable to hold the position of the last printed char. Declare
        ' as static so that subsequent PrintPage events can reference it.
        Static intCurrentChar As Int32
        ' Initialize the font to be used for printing.
        Dim font8 As New Font("Courier New", 8)
        Dim font25 As New Font("Times New Roman", 25, FontStyle.Bold)
        Dim intPrintAreaHeight, intPrintAreaWidth, marginLeft, marginTop As Int32

        Try
            With PrintDocumento.DefaultPageSettings
                .Margins.Left = 35
                .Margins.Right = 5
                .Margins.Top = 170
                ' Initialize local variables that contain the bounds of the printing 
                ' area rectangle.
                intPrintAreaHeight = .PaperSize.Height - .Margins.Top - .Margins.Bottom
                intPrintAreaWidth = .PaperSize.Width - .Margins.Left - .Margins.Right

                ' Initialize local variables to hold margin values that will serve
                ' as the X and Y coordinates for the upper left corner of the printing 
                ' area rectangle.
                marginLeft = .Margins.Left ' X coordinate
                marginTop = .Margins.Top ' Y coordinate
            End With

            ' If the user selected Landscape mode, swap the printing area height 
            ' and width.
            If PrintDocumento.DefaultPageSettings.Landscape Then
                Dim intTemp As Int32
                intTemp = intPrintAreaHeight
                intPrintAreaHeight = intPrintAreaWidth
                intPrintAreaWidth = intTemp
            End If

            ' Calculate the total number of lines in the document based on the height of
            ' the printing area and the height of the font.
            Dim intLineCount As Int32 = CInt(intPrintAreaHeight / Font.Height)
            ' Initialize the rectangle structure that defines the printing area.
            Dim rectPrintingArea As New RectangleF(marginLeft, marginTop, intPrintAreaWidth, intPrintAreaHeight)

            Dim fmt As New StringFormat(StringFormatFlags.LineLimit)
            Dim intLinesFilled, intCharsFitted As Int32

            Do While intCurrentChar < InformacionImpresion.Length

                Pagina += 1

                e.Graphics.MeasureString(Mid(InformacionImpresion, intCurrentChar + 1), font8, _
                                    New SizeF(intPrintAreaWidth, intPrintAreaHeight), fmt, _
                                    intCharsFitted, intLinesFilled)

                If (Pagina >= PrintDocumento.PrinterSettings.FromPage And Pagina <= PrintDocumento.PrinterSettings.ToPage) Or PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then

                    ' Imprimir encabezado
                    'SueldoTec.DefInstance.Cursor =Cursors.WaitCursor
                    SubAbrirTblBD3("SELECT * FROM VEmpresa")
                    Dim FTbl3 As DataRow = TTbl3.Rows(0)
                    e.Graphics.DrawString("Listado cuenta corriente proveedor", font25, Brushes.Blue, 155, 60)
                    e.Graphics.DrawLine(Pens.Red, 35, 104, 800, 104)
                    e.Graphics.DrawString(Now.Date.ToString("dd-MM-yyyy") & "  Empresa : " & FTbl3("NombreEmpresa").ToString, font8, Brushes.Black, 65, 112)
                    e.Graphics.DrawLine(Pens.Red, 35, 130, 800, 130)
                    e.Graphics.DrawString("Referencia Letra Número Imputación y Fecha" & Space(15) & "Débito        Crédito          Saldo", font8, Brushes.Black, 35, 135)

                    ' Print the text to the page.
                    e.Graphics.DrawString(Mid(InformacionImpresion, intCurrentChar + 1), font8, Brushes.Black, rectPrintingArea, fmt)

                    intCurrentChar += intCharsFitted

                    Exit Do

                End If
                intCurrentChar += intCharsFitted

            Loop
            ' HasMorePages tells the printing module whether another PrintPage event
            ' should be fired.
            If PrintDocumento.PrinterSettings.PrintRange = PrintRange.AllPages Then
                If intCurrentChar < InformacionImpresion.Length Then
                    e.HasMorePages = True
                Else
                    e.HasMorePages = False
                    ' You must explicitly reset intCurrentChar as it is static.
                    intCurrentChar = 0
                    Pagina = 0
                    Cursor = Cursors.Default
                End If
            Else
                If intCurrentChar < InformacionImpresion.Length And Pagina < PrintDocumento.PrinterSettings.ToPage Then
                    e.HasMorePages = True
                Else
                    e.HasMorePages = False
                    ' You must explicitly reset intCurrentChar as it is static.
                    intCurrentChar = 0
                    Pagina = 0
                    Cursor = Cursors.Default
                End If
            End If

        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnResumen_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnResumen.Click
        If DiaDesdeFecha.Value <> Nothing And DiaHastaFecha.Value <> Nothing And CmbProveedor.Text <> "" Then
            SubResumenProveedor()
        Else
            MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub DiaDesdeFecha_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DiaDesdeFecha.ValueChanged
        TblResumen.Items.Clear()
    End Sub

    Private Sub DiaHastaFecha_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DiaHastaFecha.ValueChanged
        TblResumen.Items.Clear()
    End Sub

End Class
