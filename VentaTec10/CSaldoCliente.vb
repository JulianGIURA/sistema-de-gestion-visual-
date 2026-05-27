Imports System.Drawing.Printing

Public Class CSaldoCliente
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
    Friend WithEvents CmbCliente As System.Windows.Forms.ComboBox
    Friend WithEvents EqtCliente As System.Windows.Forms.Label
    Friend WithEvents DiaHastaFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents EqtDesdeFecha As System.Windows.Forms.Label
    Friend WithEvents EqtHastaFecha As System.Windows.Forms.Label
    Friend WithEvents DiaDesdeFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents BtnCImpresion As System.Windows.Forms.Button
    Public WithEvents BtnImprimir As System.Windows.Forms.Button
    Public WithEvents Imagen3 As System.Windows.Forms.PictureBox
    Friend WithEvents TblResumen As System.Windows.Forms.ListView
    Friend WithEvents PrintDocumento As System.Drawing.Printing.PrintDocument
    Friend WithEvents BtnResumen As System.Windows.Forms.Button
    Friend WithEvents CheckPrevisualizar As System.Windows.Forms.CheckBox
    Public WithEvents Imagen1 As System.Windows.Forms.PictureBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.EqtSaldo = New System.Windows.Forms.Label
        Me.TexSaldo = New System.Windows.Forms.TextBox
        Me.CmbCliente = New System.Windows.Forms.ComboBox
        Me.EqtCliente = New System.Windows.Forms.Label
        Me.DiaHastaFecha = New System.Windows.Forms.DateTimePicker
        Me.EqtDesdeFecha = New System.Windows.Forms.Label
        Me.EqtHastaFecha = New System.Windows.Forms.Label
        Me.DiaDesdeFecha = New System.Windows.Forms.DateTimePicker
        Me.BtnCImpresion = New System.Windows.Forms.Button
        Me.BtnImprimir = New System.Windows.Forms.Button
        Me.Imagen3 = New System.Windows.Forms.PictureBox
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
        Me.TexSaldo.Location = New System.Drawing.Point(120, 48)
        Me.TexSaldo.Name = "TexSaldo"
        Me.TexSaldo.ReadOnly = True
        Me.TexSaldo.Size = New System.Drawing.Size(88, 20)
        Me.TexSaldo.TabIndex = 127
        Me.TexSaldo.Text = ""
        '
        'CmbCliente
        '
        Me.CmbCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCliente.Location = New System.Drawing.Point(120, 16)
        Me.CmbCliente.Name = "CmbCliente"
        Me.CmbCliente.Size = New System.Drawing.Size(216, 21)
        Me.CmbCliente.Sorted = True
        Me.CmbCliente.TabIndex = 0
        '
        'EqtCliente
        '
        Me.EqtCliente.AutoSize = True
        Me.EqtCliente.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtCliente.Location = New System.Drawing.Point(16, 16)
        Me.EqtCliente.Name = "EqtCliente"
        Me.EqtCliente.Size = New System.Drawing.Size(95, 16)
        Me.EqtCliente.TabIndex = 126
        Me.EqtCliente.Text = "Selección cliente :"
        '
        'DiaHastaFecha
        '
        Me.DiaHastaFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DiaHastaFecha.Location = New System.Drawing.Point(120, 112)
        Me.DiaHastaFecha.Name = "DiaHastaFecha"
        Me.DiaHastaFecha.Size = New System.Drawing.Size(216, 20)
        Me.DiaHastaFecha.TabIndex = 2
        '
        'EqtDesdeFecha
        '
        Me.EqtDesdeFecha.AutoSize = True
        Me.EqtDesdeFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtDesdeFecha.Location = New System.Drawing.Point(16, 80)
        Me.EqtDesdeFecha.Name = "EqtDesdeFecha"
        Me.EqtDesdeFecha.Size = New System.Drawing.Size(86, 16)
        Me.EqtDesdeFecha.TabIndex = 149
        Me.EqtDesdeFecha.Text = "Desde la fecha :"
        '
        'EqtHastaFecha
        '
        Me.EqtHastaFecha.AutoSize = True
        Me.EqtHastaFecha.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EqtHastaFecha.Location = New System.Drawing.Point(16, 112)
        Me.EqtHastaFecha.Name = "EqtHastaFecha"
        Me.EqtHastaFecha.Size = New System.Drawing.Size(83, 16)
        Me.EqtHastaFecha.TabIndex = 148
        Me.EqtHastaFecha.Text = "Hasta la fecha :"
        '
        'DiaDesdeFecha
        '
        Me.DiaDesdeFecha.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DiaDesdeFecha.Location = New System.Drawing.Point(120, 80)
        Me.DiaDesdeFecha.Name = "DiaDesdeFecha"
        Me.DiaDesdeFecha.Size = New System.Drawing.Size(216, 20)
        Me.DiaDesdeFecha.TabIndex = 1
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
        Me.Imagen3.TabIndex = 152
        Me.Imagen3.TabStop = False
        '
        'TblResumen
        '
        Me.TblResumen.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TblResumen.Location = New System.Drawing.Point(16, 176)
        Me.TblResumen.Name = "TblResumen"
        Me.TblResumen.Size = New System.Drawing.Size(656, 256)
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
        Me.BtnResumen.Location = New System.Drawing.Point(352, 80)
        Me.BtnResumen.Name = "BtnResumen"
        Me.BtnResumen.Size = New System.Drawing.Size(112, 24)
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
        Me.Imagen1.Location = New System.Drawing.Point(392, 24)
        Me.Imagen1.Name = "Imagen1"
        Me.Imagen1.Size = New System.Drawing.Size(32, 32)
        Me.Imagen1.TabIndex = 215
        Me.Imagen1.TabStop = False
        '
        'CSaldoCliente
        '
        Me.AcceptButton = Me.BtnResumen
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(688, 446)
        Me.Controls.Add(Me.Imagen1)
        Me.Controls.Add(Me.CheckPrevisualizar)
        Me.Controls.Add(Me.BtnResumen)
        Me.Controls.Add(Me.TblResumen)
        Me.Controls.Add(Me.BtnCImpresion)
        Me.Controls.Add(Me.BtnImprimir)
        Me.Controls.Add(Me.Imagen3)
        Me.Controls.Add(Me.EqtDesdeFecha)
        Me.Controls.Add(Me.EqtHastaFecha)
        Me.Controls.Add(Me.EqtSaldo)
        Me.Controls.Add(Me.TexSaldo)
        Me.Controls.Add(Me.EqtCliente)
        Me.Controls.Add(Me.DiaHastaFecha)
        Me.Controls.Add(Me.DiaDesdeFecha)
        Me.Controls.Add(Me.CmbCliente)
        Me.Name = "CSaldoCliente"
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

    Private Sub CSaldoCliente_FormClosed(sender As Object, e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        If Listado Then
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(2).MenuItems(1).Enabled = True
        Else
            CType(MdiParent, VentaTec).MenuPrincipal.MenuItems(1).MenuItems(0).Enabled = True
        End If
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = ""
        frmMaestro.BtnCSaldoCliente.Enabled = True
    End Sub

    Private Sub CSaldoCliente_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        SubIconVentana(Me, "27002")
        SubIcon(Imagen1, "27002")
        SubIconImprimir(Imagen3)
        SubConfigurarTblResumen()
        If VentanaComoListado Then
            Me.Text = "Listado cuenta corriente cliente"
            Listado = True
        Else
            Me.Text = "Consulta saldos deudores clientes"
            Listado = False
        End If
        DiaDesdeFecha.Value = Today.Date.AddDays(-7)
    End Sub

    Private Sub SubResumenCliente()
        Dim Fila As Int32
        Dim Ciclo As Int32
        Dim FechaDesde As Date
        Dim FechaHasta As Date
        Try
            Cursor = Cursors.WaitCursor
            ' Inicializar
            TblResumen.Items.Clear()
            TexSaldo.Text = ""
            ' ATENCION: FALTA VERIFICAR SI ES DESCENDENTE O ASCENDENTE LO CORRECTO EN SENTENCIA SQL
            FechaDesde = DiaDesdeFecha.Value
            FechaHasta = DiaHastaFecha.Value
            SubAbrirTblBDRgt("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & CmbCliente.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha DESC, Hora DESC")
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
            Cursor = Cursors.Default
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CmbCliente_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbCliente.SelectedIndexChanged
        Try
            ' ATENCION: FALTA VERIFICAR SI ES DESCENDENTE O ASCENDENTE LO CORRECTO EN SENTENCIA SQL
            SubAbrirTblBDRgt("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & CmbCliente.Text & "' ORDER BY Fecha DESC, Hora DESC")
            Dim FTblRgt As DataRow = TTblRgt.Rows(0)
            TexSaldo.Text = FormatNumber(FTblRgt("SaldoPosterior").ToString, 2)
            TblResumen.Items.Clear()
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            TexSaldo.Text = ""
        End Try
    End Sub

    Private Sub CSaldoCliente_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Dim Ciclo As Int32
        Try

            If VentaTec.TmrBloqueo.Enabled Then
                VentaTec.TmrBloqueo.Stop()
                VentaTec.TmrBloqueo.Start()
            End If

            SubAbrirTblBD("SELECT * FROM VCliente")
            CmbCliente.Items.Clear()
            For Ciclo = 0 To TTbl.Rows.Count - 1
                Dim FTbl As DataRow = TTbl.Rows(Ciclo)
                CmbCliente.Items.Add(FTbl("NombreCliente").ToString)
            Next
        Catch ex As Exception
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

    Private Sub TblResumen_ColumnClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles TblResumen.ColumnClick
        MessageBox.Show(CmtNoOrden, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub BtnImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnImprimir.Click
        Dim Ciclo As Int32
        Dim FechaDesde As Date
        Dim FechaHasta As Date
        Try
            ' inicialización
            InformacionImpresion = ""
            If CmbCliente.Text = "" Or DiaDesdeFecha.Value = Nothing Or DiaHastaFecha.Value = Nothing Then
                MessageBox.Show(CmtFaltaDatoRequerido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' SQL del cliente seleccionado y sus respectivas fechas
                FechaDesde = DiaDesdeFecha.Value
                FechaHasta = DiaHastaFecha.Value
                SubAbrirTblBDRgt("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & CmbCliente.Text & "' AND Fecha >= #" & FechaDesde.ToString("MM/dd/yyyy") & "# AND Fecha <= #" & FechaHasta.ToString("MM/dd/yyyy") & "# ORDER BY Fecha, Hora")
                Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                InformacionImpresion += LineaImpresion & vbCrLf & vbTab
                InformacionImpresion += "Cliente seleccionado : " & FTblRgt("NombreClienteDineroProducto").ToString & vbCrLf & vbTab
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
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
            TexSaldo.Text = ""
        End Try
    End Sub

    Private Sub BtnImprimir_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles BtnImprimir.MouseMove
        CType(MdiParent, VentaTec).BarraEstado.Panels(0).Text = CmtPresione & CmtImprimir
    End Sub

    Private Sub PrintDocumento_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumento.PrintPage
        ' Control de selección de impresión de páginas
        Static Pagina As Int32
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

                    'SueldoTec.DefInstance.Cursor =Cursors.WaitCursor
                    SubAbrirTblBD3("SELECT * FROM VEmpresa")
                    Dim FTbl3 As DataRow = TTbl3.Rows(0)
                    e.Graphics.DrawString("Listado de cuenta corriente cliente", font25, Brushes.Blue, 155, 60)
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
            MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnResumen_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnResumen.Click
        If DiaDesdeFecha.Value <> Nothing And DiaHastaFecha.Value <> Nothing And CmbCliente.Text <> "" Then
            SubResumenCliente()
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
