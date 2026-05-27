Imports System.Data
Imports System.Data.OleDb
Imports System
Imports System.IO

Module Operacion

  Public Function FnRetHTML(ByVal Url As String) As String
    Dim WR As System.Net.WebRequest
    Dim Rsp As System.Net.WebResponse
    WR = System.Net.WebRequest.Create(Url)
    Rsp = WR.GetResponse()
    Return New StreamReader(Rsp.GetResponseStream()).ReadToEnd()
  End Function

    'Public Function FnCUITValido(ByVal Numero As String) As Boolean
  Public Sub SubCUITValido(ByVal Numero As String)
    Dim mk_suma As Integer
    'Dim mk_valido As String
    Dim Valido As Boolean = False
    Numero = Numero.Replace("-", "")
    If IsNumeric(Numero) Then
      'If Numero.Length <> 11 Then
      If Not Numero.Length <> 11 Then
        'FnCUITValido = False
        'MessageBox.Show(CmtCUITNoValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        'Else
        mk_suma = 0
        mk_suma += CInt(Numero.Substring(0, 1)) * 5
        mk_suma += CInt(Numero.Substring(1, 1)) * 4
        mk_suma += CInt(Numero.Substring(2, 1)) * 3
        mk_suma += CInt(Numero.Substring(3, 1)) * 2
        mk_suma += CInt(Numero.Substring(4, 1)) * 7
        mk_suma += CInt(Numero.Substring(5, 1)) * 6
        mk_suma += CInt(Numero.Substring(6, 1)) * 5
        mk_suma += CInt(Numero.Substring(7, 1)) * 4
        mk_suma += CInt(Numero.Substring(8, 1)) * 3
        mk_suma += CInt(Numero.Substring(9, 1)) * 2
        mk_suma += CInt(Numero.Substring(10, 1)) * 1
        If Math.Round(mk_suma / 11, 0) = (mk_suma / 11) Then
          MessageBox.Show(CmtCUITValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          Valido = True
          'FnCUITValido = True
          'MessageBox.Show(CmtCUITValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          'Else
          'FnCUITValido = False
          'MessageBox.Show(CmtCUITNoValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      End If
      'Else
      ''FnCUITValido = False
      'MessageBox.Show(CmtCUITNoValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End If
    If Not Valido Then MessageBox.Show(CmtCUITNoValido, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
    'Return (FnCUITValido)
  End Sub

  Private Sub SubActualizacionSoftware(DatoSoftware As String, ByRef ActualizacionSoftware As Boolean, ByRef ActualizacionVersion As Boolean)
    If ActualizacionVersionSi Then
      ' Comprobar actualización de versión
      If Val(Application.ProductVersion.Substring(0, Application.ProductVersion.IndexOf(".", 3))) < Val(DatoSoftware.Substring(16, DatoSoftware.IndexOf(".", 18) - 16)) Then
        ' Hay actualización de versión
        ActualizacionVersion = True
      End If
    End If
    If ActualizacionSoftwareSi Then
      ' Comprobar actualización de software
      ' Verificar si hay una revisión del software mas reciente y luego si hay alguna actualización de software de las revisiones siguientes
      If Val(Application.ProductVersion.Substring(Application.ProductVersion.IndexOf(".", 3) + 1, 3)) < Val(DatoSoftware.Substring(DatoSoftware.IndexOf(".", 18) + 1, 3)) Then
        ' Con que la revisión del software local sea inferior al dato del updateweb, ya comprueba que hay una actualización de software disponible
        'If Val(Application.ProductVersion.Substring(Application.ProductVersion.IndexOf(".", 0, 3))) < Val(DatoSoftware.Substring(DatoSoftware.IndexOf(".", 0, 3))) Then
        ' Hay actualización de software
        ActualizacionSoftware = True
        'End If
      End If
    End If
  End Sub

  Public Sub SubVerificarActualizacion(Optional ByVal Config As Boolean = False)
    Dim VersionSoftwareActual As String
    Dim SoftwareST As String
    Dim ActualizacionSoftware As Boolean = False
    Dim ActualizacionVersion As Boolean = False

    ' ATENCION: 04/04/2012 QUEDA PENDIENTE EL TEMA DE EVALUAR LA FECHA DEL ARCHIVO HTML Y SABER SI LA COMPUTADORA SE ENCUENTRA EN FECHA LOGICA
    Try
      VersionSoftwareActual = FnRetHTML("http://url.....com")
      SoftwareST = VersionSoftwareActual.Substring(VersionSoftwareActual.IndexOf("VT2008VB2010EXP"), VersionSoftwareActual.IndexOf(";", 118) - VersionSoftwareActual.IndexOf("VT2008VB2010EXP"))
      SubActualizacionSoftware(SoftwareST, ActualizacionSoftware, ActualizacionVersion)
      If (ActualizacionVersionSi And ActualizacionSoftwareSi) And (ActualizacionVersion And ActualizacionSoftware) Then
        ' Hay disponible las 2 actualizaciones
        If MessageBox.Show(CmtActualizaciones & vbCrLf & vbCrLf & CmtPreguntaActualizacion & vbCrLf & vbCrLf & vbCrLf & CmtConfigActualizacion, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
          Process.Start("http://url.....com")
        End If
      Else
        If ActualizacionVersion And ActualizacionVersionSi Then
          If ActualizacionDeshabilitado Then
            ' Hay actualización de versión
            MessageBox.Show(CmtActualizacion & "versión de Gestion a menor valor económico, si adquirió una versión anterior de Gestion.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          Else
            ' Hay actualización de versión
            MessageBox.Show(CmtActualizacion & "versión de Gestion a menor valor económico, si adquirió una versión anterior de Gestion." & vbCrLf & vbCrLf & CmtConfigActualizacion, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
          End If
        Else
          If Config And ActualizacionVersionSi Then MessageBox.Show(CmtNoActualizacion & "versión de Gestion.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        If ActualizacionSoftware And ActualizacionSoftwareSi Then
          If Not ActualizacionDeshabilitado Then
            ' Hay actualización de software
            If MessageBox.Show(CmtActualizacion & "software de Gestion." & vbCrLf & vbCrLf & CmtPreguntaActualizacion, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
              Process.Start("http://url.....com")
            End If
          Else
            ' Hay actualización de software
            If MessageBox.Show(CmtActualizacion & "software de Gestion." & vbCrLf & vbCrLf & CmtPreguntaActualizacion & vbCrLf & vbCrLf & vbCrLf & CmtConfigActualizacion, CmtTituloMensaje, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
              Process.Start("http://url.....com")
            End If
          End If
        Else
          If Config And ActualizacionSoftwareSi Then MessageBox.Show(CmtNoActualizacion & "software de Gestion.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
      End If

      If Not ActualizacionDeshabilitado Then
        SubAbrirTblBDGral("SELECT * FROM Configuracion")
        Dim FTblGral As DataRow = TTblGral.Rows(0)
        FTblGral("FechaActualizacion") = Today
        BDTblGral.Update(TTblGral)
      End If

    Catch ex As Exception
      If Config Then MessageBox.Show(CmtNoActualizaciones & ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubIconNuevoModificarEliminar(ByRef ImagenRegistrar As System.Windows.Forms.PictureBox, ByRef ImagenEliminar As System.Windows.Forms.PictureBox, ByRef ImagenCrear As System.Windows.Forms.PictureBox)
    SubIconRegistrar(ImagenRegistrar)
    SubIconEliminar(ImagenEliminar)
    SubIconCrear(ImagenCrear)
  End Sub

  Public Sub SubIconSalir(ByRef ImagenClase As System.Windows.Forms.PictureBox)
    Try
      ImagenClase.Image = Image.FromFile(Application.StartupPath & "\Shut Down.ico")
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubIconRegistrar(ByRef ImagenClase As PictureBox)
    Try
      ImagenClase.Image = Image.FromFile(Application.StartupPath & "\Hard Drive.ico")
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubIconImprimir(ByRef ImagenClase As PictureBox)
    Try
      ImagenClase.Image = Image.FromFile(Application.StartupPath & "\15-27.ico")
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubIconCrear(ByRef ImagenClase As PictureBox)
    Try
      ImagenClase.Image = Image.FromFile(Application.StartupPath & "\Argterr.ico")
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubIconVentana(ByRef Ventana As System.Windows.Forms.Form, ByRef Archivo As String)
    Try
      Ventana.Icon = New Icon(Application.StartupPath & "\" & Archivo & ".ico")
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubIcon(ByRef ImagenClase As PictureBox, ByRef Archivo As String)
    Try
      ImagenClase.Image = Image.FromFile(Application.StartupPath & "\" & Archivo & ".ico")
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubIconEliminar(ByRef ImagenClase As System.Windows.Forms.PictureBox)
    Try
      ImagenClase.Image = Image.FromFile(Application.StartupPath & "\trash full.ico")
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBD(ByVal SeleccionSQL As String)
    Try
      BDTbl = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
      Dim CTbl As New OleDbCommandBuilder(BDTbl)
      ' comandos al DataAdapter
      CTbl.QuotePrefix = "["
      CTbl.QuoteSuffix = "]"
      BDTbl.UpdateCommand = CTbl.GetUpdateCommand
      BDTbl.InsertCommand = CTbl.GetInsertCommand
      BDTbl.DeleteCommand = CTbl.GetDeleteCommand
      ' datos tabla
      TTbl = New DataTable
      BDTbl.Fill(TTbl)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBD2(ByVal SeleccionSQL As String)
    Try
      BDTbl2 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
      Dim CTbl2 As New OleDbCommandBuilder(BDTbl2)
      ' comandos al DataAdapter
      CTbl2.QuotePrefix = "["
      CTbl2.QuoteSuffix = "]"
      BDTbl2.UpdateCommand = CTbl2.GetUpdateCommand
      BDTbl2.InsertCommand = CTbl2.GetInsertCommand
      BDTbl2.DeleteCommand = CTbl2.GetDeleteCommand
      ' datos tabla
      TTbl2 = New DataTable
      BDTbl2.Fill(TTbl2)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBD3(ByVal SeleccionSQL As String)
    Try
      BDTbl3 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
      Dim CTbl3 As New OleDbCommandBuilder(BDTbl3)
      ' comandos al DataAdapter
      CTbl3.QuotePrefix = "["
      CTbl3.QuoteSuffix = "]"
      BDTbl3.UpdateCommand = CTbl3.GetUpdateCommand
      BDTbl3.InsertCommand = CTbl3.GetInsertCommand
      BDTbl3.DeleteCommand = CTbl3.GetDeleteCommand
      ' datos tabla
      TTbl3 = New DataTable
      BDTbl3.Fill(TTbl3)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBD4(ByVal SeleccionSQL As String)
    Try
      BDTbl4 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
      Dim CTbl4 As New OleDbCommandBuilder(BDTbl4)
      ' comandos al DataAdapter
      CTbl4.QuotePrefix = "["
      CTbl4.QuoteSuffix = "]"
      BDTbl4.UpdateCommand = CTbl4.GetUpdateCommand
      BDTbl4.InsertCommand = CTbl4.GetInsertCommand
      BDTbl4.DeleteCommand = CTbl4.GetDeleteCommand
      ' datos tabla
      TTbl4 = New DataTable
      BDTbl4.Fill(TTbl4)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBD5(ByVal SeleccionSQL As String)
    Try
      BDTbl5 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
      Dim CTbl5 As New OleDbCommandBuilder(BDTbl5)
      ' comandos al DataAdapter
      CTbl5.QuotePrefix = "["
      CTbl5.QuoteSuffix = "]"
      BDTbl5.UpdateCommand = CTbl5.GetUpdateCommand
      BDTbl5.InsertCommand = CTbl5.GetInsertCommand
      BDTbl5.DeleteCommand = CTbl5.GetDeleteCommand
      ' datos tabla
      TTbl5 = New DataTable
      BDTbl5.Fill(TTbl5)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBD6(ByVal SeleccionSQL As String)
    Try
      BDTbl6 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
      Dim CTbl6 As New OleDbCommandBuilder(BDTbl6)
      ' comandos al DataAdapter
      CTbl6.QuotePrefix = "["
      CTbl6.QuoteSuffix = "]"
      BDTbl6.UpdateCommand = CTbl6.GetUpdateCommand
      BDTbl6.InsertCommand = CTbl6.GetInsertCommand
      BDTbl6.DeleteCommand = CTbl6.GetDeleteCommand
      ' datos tabla
      TTbl6 = New DataTable
      BDTbl6.Fill(TTbl6)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDRgt(ByVal SeleccionSQL As String)
    Try
      BDTblRgt = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "registro.mdb;Jet OLEDB:Database Password=" & ContrasenActividad)
      Dim CTblRgt As New OleDbCommandBuilder(BDTblRgt)
      ' comandos al DataAdapter
      CTblRgt.QuotePrefix = "["
      CTblRgt.QuoteSuffix = "]"
      BDTblRgt.UpdateCommand = CTblRgt.GetUpdateCommand
      BDTblRgt.InsertCommand = CTblRgt.GetInsertCommand
      BDTblRgt.DeleteCommand = CTblRgt.GetDeleteCommand
      ' datos tabla
      TTblRgt = New DataTable
      BDTblRgt.Fill(TTblRgt)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDRgt2(ByVal SeleccionSQL As String)
    Try
      BDTblRgt2 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "registro.mdb;Jet OLEDB:Database Password=" & ContrasenActividad)
      Dim CTblRgt2 As New OleDbCommandBuilder(BDTblRgt2)
      ' comandos al DataAdapter
      CTblRgt2.QuotePrefix = "["
      CTblRgt2.QuoteSuffix = "]"
      BDTblRgt2.UpdateCommand = CTblRgt2.GetUpdateCommand
      BDTblRgt2.InsertCommand = CTblRgt2.GetInsertCommand
      BDTblRgt2.DeleteCommand = CTblRgt2.GetDeleteCommand
      ' datos tabla
      TTblRgt2 = New DataTable
      BDTblRgt2.Fill(TTblRgt2)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDRgt3(ByVal SeleccionSQL As String)
    Try
      BDTblRgt3 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "registro.mdb;Jet OLEDB:Database Password=" & ContrasenActividad)
      Dim CTblRgt3 As New OleDbCommandBuilder(BDTblRgt3)
      ' comandos al DataAdapter
      CTblRgt3.QuotePrefix = "["
      CTblRgt3.QuoteSuffix = "]"
      BDTblRgt3.UpdateCommand = CTblRgt3.GetUpdateCommand
      BDTblRgt3.InsertCommand = CTblRgt3.GetInsertCommand
      BDTblRgt3.DeleteCommand = CTblRgt3.GetDeleteCommand
      ' datos tabla
      TTblRgt3 = New DataTable
      BDTblRgt3.Fill(TTblRgt3)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDRgt4(ByVal SeleccionSQL As String)
    Try
      BDTblRgt4 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "registro.mdb;Jet OLEDB:Database Password=" & ContrasenActividad)
      Dim CTblRgt4 As New OleDbCommandBuilder(BDTblRgt4)
      ' comandos al DataAdapter
      CTblRgt4.QuotePrefix = "["
      CTblRgt4.QuoteSuffix = "]"
      BDTblRgt4.UpdateCommand = CTblRgt4.GetUpdateCommand
      BDTblRgt4.InsertCommand = CTblRgt4.GetInsertCommand
      BDTblRgt4.DeleteCommand = CTblRgt4.GetDeleteCommand
      ' datos tabla
      TTblRgt4 = New DataTable
      BDTblRgt4.Fill(TTblRgt4)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDRgt5(ByVal SeleccionSQL As String)
    Try
      BDTblRgt5 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & Directorio & "registro.mdb;Jet OLEDB:Database Password=" & ContrasenActividad)
      Dim CTblRgt5 As New OleDbCommandBuilder(BDTblRgt5)
      ' comandos al DataAdapter
      CTblRgt5.QuotePrefix = "["
      CTblRgt5.QuoteSuffix = "]"
      BDTblRgt5.UpdateCommand = CTblRgt5.GetUpdateCommand
      BDTblRgt5.InsertCommand = CTblRgt5.GetInsertCommand
      BDTblRgt5.DeleteCommand = CTblRgt5.GetDeleteCommand
      ' datos tabla
      TTblRgt5 = New DataTable
      BDTblRgt5.Fill(TTblRgt5)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDGral(ByVal SeleccionSQL As String)
    Try
      BDTblGral = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & "\ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipalGral)
      Dim CTblGral As New OleDbCommandBuilder(BDTblGral)
      ' comandos al DataAdapter
      CTblGral.QuotePrefix = "["
      CTblGral.QuoteSuffix = "]"
      BDTblGral.UpdateCommand = CTblGral.GetUpdateCommand
      BDTblGral.InsertCommand = CTblGral.GetInsertCommand
      BDTblGral.DeleteCommand = CTblGral.GetDeleteCommand
      ' datos tabla
      TTblGral = New DataTable
      BDTblGral.Fill(TTblGral)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDGral2(ByVal SeleccionSQL As String)
    Try
      BDTblGral2 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & "\ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipalGral)
      Dim CTblGral2 As New OleDbCommandBuilder(BDTblGral2)
      ' comandos al DataAdapter
      CTblGral2.QuotePrefix = "["
      CTblGral2.QuoteSuffix = "]"
      BDTblGral2.UpdateCommand = CTblGral2.GetUpdateCommand
      BDTblGral2.InsertCommand = CTblGral2.GetInsertCommand
      BDTblGral2.DeleteCommand = CTblGral2.GetDeleteCommand
      ' datos tabla
      TTblGral2 = New DataTable
      BDTblGral2.Fill(TTblGral2)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirTblBDGral3(ByVal SeleccionSQL As String)
    Try
      BDTblGral3 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & "\ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipalGral)
      Dim CTblGral3 As New OleDbCommandBuilder(BDTblGral3)
      ' comandos al DataAdapter
      CTblGral3.QuotePrefix = "["
      CTblGral3.QuoteSuffix = "]"
      BDTblGral3.UpdateCommand = CTblGral3.GetUpdateCommand
      BDTblGral3.InsertCommand = CTblGral3.GetInsertCommand
      BDTblGral3.DeleteCommand = CTblGral3.GetDeleteCommand
      ' datos tabla
      TTblGral3 = New DataTable
      BDTblGral3.Fill(TTblGral3)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  'Public Sub SubAbrirTblBDGral4(ByVal SeleccionSQL As String)
  'Try
  'BDTblGral4 = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & "\ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
  'Dim CTblGral4 As New OleDbCommandBuilder(BDTblGral4)
  '' comandos al DataAdapter
  'CTblGral4.QuotePrefix = "["
  'CTblGral4.QuoteSuffix = "]"
  'BDTblGral4.UpdateCommand = CTblGral4.GetUpdateCommand
  'BDTblGral4.InsertCommand = CTblGral4.GetInsertCommand
  'BDTblGral4.DeleteCommand = CTblGral4.GetDeleteCommand
  '' datos tabla
  'TTblGral4 = New DataTable
  'BDTblGral4.Fill(TTblGral4)
  'Catch ex As Exception
  'MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
  'End Try
  'End Sub

  Public Sub SubAbrirTblBDValores(ByVal SeleccionSQL As String)
    Try
      BDValores = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & "\valores.mdb;Jet OLEDB:Database Password=1111")
      ' comandos de dataadpater
      Dim CValores As New OleDbCommandBuilder(BDValores)
      ' asignar a DataAdapter
      CValores.QuotePrefix = "["
      CValores.QuoteSuffix = "]"
      BDValores.UpdateCommand = CValores.GetUpdateCommand
      BDValores.InsertCommand = CValores.GetInsertCommand
      BDValores.DeleteCommand = CValores.GetDeleteCommand
      ' tabla
      TTValores = New DataTable
      ' datos en tabla
      BDValores.Fill(TTValores)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubAbrirEmpresasGral(ByVal SeleccionSQL As String)
    Try
      BDEmpresas = New OleDbDataAdapter(SeleccionSQL, "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" & Ruta & "\ventatec.mdb;Jet OLEDB:Database Password=" & ContrasenPrincipal)
      ' asignar a DataAdapter
      Dim CEmpresas As New OleDbCommandBuilder(BDEmpresas)
      CEmpresas.QuotePrefix = "["
      CEmpresas.QuoteSuffix = "]"
      BDEmpresas.UpdateCommand = CEmpresas.GetUpdateCommand
      BDEmpresas.InsertCommand = CEmpresas.GetInsertCommand
      BDEmpresas.DeleteCommand = CEmpresas.GetDeleteCommand
      ' tabla
      TTEmpresas = New DataTable
      ' datos a tabla
      BDEmpresas.Fill(TTEmpresas)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubCargaCmb(ByRef Archivo As String, ByRef ObjCmb As System.Windows.Forms.ComboBox)
    Dim Dato As String
    Try
      FileOpen(1, Application.StartupPath & "\" & Archivo & ".txt", OpenMode.Input)
      Do Until EOF(1)
        Dato = LineInput(1)
        ObjCmb.Items.Add(Dato)
      Loop
      FileClose(1)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Function FnNumeroTexPuntoVenta(ByVal NombreComprobante As String, ByVal TipoComprobante As String) As String
    Try
      If TipoComprobante = CP Then
        SubAbrirTblBD3("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & NombreComprobante & "'")
      Else
        SubAbrirTblBD3("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & NombreComprobante & "'")
      End If
      If TTbl3.Rows.Count <> 0 Then
        ' Ver tema numeración
        Dim FTbl3 As DataRow = TTbl3.Rows(0)
        '' Saber si hubo error
        '' Si no hay error hay registro de numeración
        'If Not CBool(Err.Number) Then
        FnNumeroTexPuntoVenta = FTbl3("NumeroPtoVenta").ToString
      Else
        '' Hubo error anular error
        'Err.Clear()
        ' Saber si es añadido de algun comprobante
        ' tabla numeración añadido
        If TipoComprobante = CP Then
          SubAbrirTblBD4("SELECT * FROM VNumeracionAnadidoCP WHERE ComprobanteAnadido = '" & NombreComprobante & "'")
        Else
          SubAbrirTblBD4("SELECT * FROM VNumeracionAnadidoCD WHERE ComprobanteAnadido = '" & NombreComprobante & "'")
        End If
        If TTbl4.Rows.Count <> 0 Then
          Dim FTbl4 As DataRow = TTbl4.Rows(0)
          '' Si no hubo error se sigue
          'If Not CBool(Err.Number) Then
          ' Es añadido saber de cúal
          ' tabla numeración
          If TipoComprobante = CP Then
            SubAbrirTblBD5("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & FTbl4("ComprobantePrincipal").ToString & "'")
          Else
            SubAbrirTblBD5("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & FTbl4("ComprobantePrincipal").ToString & "'")
          End If
          If TTbl5.Rows.Count <> 0 Then
            ' Si no hubo error se sigue
            Dim FTbl5 As DataRow = TTbl5.Rows(0)
            '' Si no hubo error se sigue
            'If Not CBool(Err.Number) Then
            ' La numeración automática del comprobante existe
            ' valores a pantalla
            FnNumeroTexPuntoVenta = FTbl5("NumeroPtoVenta").ToString
          Else
            ' Deberia existir numeración, pero hubo error
            '' Inicializar error
            'Err.Clear()
            ' Colocar en blanco cajas de texto de numeración
            FnNumeroTexPuntoVenta = "0"
          End If
        Else
          ' No tiene numeración
          '' Inicializar error
          'Err.Clear()
          ' Colocar en blanco cajas de texto de numeración
          FnNumeroTexPuntoVenta = "0"
        End If
        FnNumeroTexPuntoVenta = "0"
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      FnNumeroTexPuntoVenta = "0"
    End Try
  End Function

  Public Function FnNumeroTexNumero(ByVal NombreComprobante As String, ByVal TipoComprobante As String) As String
    Try
      If TipoComprobante = CP Then
        SubAbrirTblBD3("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & NombreComprobante & "'")
      Else
        SubAbrirTblBD3("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & NombreComprobante & "'")
      End If
      If TTbl3.Rows.Count <> 0 Then
        ' Ver tema numeración
        Dim FTbl3 As DataRow = TTbl3.Rows(0)
        '' Saber si hubo error
        '' Si no hay error hay registro de numeración
        'If Not CBool(Err.Number) Then
        FnNumeroTexNumero = FTbl3("NumeroComprobante").ToString
      Else
        '' Hubo error anular error
        'Err.Clear()
        ' Saber si es añadido de algun comprobante
        ' tabla numeración añadido
        If TipoComprobante = CP Then
          SubAbrirTblBD4("SELECT * FROM VNumeracionAnadidoCP WHERE ComprobanteAnadido = '" & NombreComprobante & "'")
        Else
          SubAbrirTblBD4("SELECT * FROM VNumeracionAnadidoCD WHERE ComprobanteAnadido = '" & NombreComprobante & "'")
        End If
        If TTbl4.Rows.Count <> 0 Then
          Dim FTbl4 As DataRow = TTbl4.Rows(0)
          '' Si no hubo error se sigue
          'If Not CBool(Err.Number) Then
          ' Es añadido saber de cúal
          ' tabla numeración
          If TipoComprobante = CP Then
            SubAbrirTblBD5("SELECT * FROM VNumeracionCP WHERE NombreComprobante = '" & FTbl4("ComprobantePrincipal").ToString & "'")
          Else
            SubAbrirTblBD5("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & FTbl4("ComprobantePrincipal").ToString & "'")
          End If
          If TTbl5.Rows.Count <> 0 Then
            '' Si no hubo error se sigue
            Dim FTbl5 As DataRow = TTbl5.Rows(0)
            '' Si no hubo error se sigue
            'If Not CBool(Err.Number) Then
            ' La numeración automática del comprobante existe
            ' valores a pantalla
            FnNumeroTexNumero = FTbl5("NumeroComprobante").ToString
          Else
            ' Deberia existir numeración, pero hubo error
            '' Inicializar error
            'Err.Clear()
            ' Colocar en blanco cajas de texto de numeración
            FnNumeroTexNumero = ""
          End If
        Else
          ' No tiene numeración
          '' Inicializar error
          'Err.Clear()
          ' Colocar en blanco cajas de texto de numeración
          FnNumeroTexNumero = ""
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      FnNumeroTexNumero = ""
    End Try
  End Function

  'Public Function FnErrorADONET(ByVal Ventana As Form) As Boolean
  'If CBool(Err.Number) Then
  'MessageBox.Show(CmtNoBaseDatos & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
  'Ventana.Cursor = Cursors.Default
  'On Error GoTo 0
  'FnErrorADONET = True
  'Else
  'FnErrorADONET = False
  'End If
  'End Function

  Public Function FnConAutorizacionVentana(ByVal Ventana As String) As Boolean
    Try
      SubAbrirTblBDGral("SELECT * FROM VUsuariosPermisos WHERE Usuario = '" & UsuarioActual & "'")
      Dim FTblGral As DataRow = TTblGral.Rows(0)
      FnConAutorizacionVentana = CBool(FTblGral(Ventana).ToString)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      FnConAutorizacionVentana = True
    End Try
  End Function

  Public Sub SubCondicionNumeroEntero(ByRef ControlTex As System.Windows.Forms.TextBox, ByRef CodigoTecla As Char)
    Select Case AscW(CodigoTecla)
      '     Números, Caracteres de teclado
      Case 48 To 57, 13, 8, 27, 45
      Case Else
        MessageBox.Show(CmtCaracteres & " los ""números enteros"".", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'CodigoTecla = 0
        CodigoTecla = Nothing
    End Select
  End Sub

  Public Sub SubCondicionNumeroReal(ByRef ControlTex As System.Windows.Forms.TextBox, ByRef CodigoTecla As Char)
    Select Case AscW(CodigoTecla)
      '     Números, Caracteres de teclado, coma, punto
      Case 48 To 57, 13, 8, 27, 44, 46, 45
        SubCambioPuntoPorComa(CodigoTecla)
      Case Else
        MessageBox.Show(CmtCaracteres & " los ""números reales"".", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'CodigoTecla = 0
        CodigoTecla = Nothing
    End Select
  End Sub

  Private Sub SubCambioPuntoPorComa(ByRef CodigoTecla As Char)
    If CambiarPunto And CodigoTecla = "." Then
      'CodigoTecla = 0
      CodigoTecla = Nothing
      SendKeys.Send(",")
    End If
  End Sub

  Public Sub SubResolucion(Optional ByRef Cartel As Boolean = False)
    Try
      Dim Ancho As Integer = Screen.PrimaryScreen.Bounds.Width
      Dim Alto As Integer = Screen.PrimaryScreen.Bounds.Height
      ' Saber resolución de pantalla
      If Ancho < 800 Or Alto < 600 Then
        If Cartel Then MessageBox.Show("ATENCION: La resolución de pantalla es menor a 800x600." & vbCrLf & vbCrLf & "El software se diseño con una resolución, al menos, de 800x600. Un mejor funcionamiento lo lograría cambiando la resolución a un valor conveniente.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
        ResolucionMinima = False
        VentaTec.WindowState = FormWindowState.Maximized
      ElseIf Ancho = 800 Or Alto = 600 Then
        ResolucionMinima = True
        VentaTec.WindowState = FormWindowState.Maximized
      Else
        ResolucionMinima = False
        VentaTec.WindowState = FormWindowState.Normal
        VentaTec.Width = Ancho - 40
        VentaTec.Height = Alto - 100
        VentaTec.Top = 25
        VentaTec.Left = 20
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubCondicionFecha(ByRef ControlTex As System.Windows.Forms.TextBox, ByRef CodigoTecla As Int32)
    Try
      With ControlTex
        Select Case CodigoTecla
          '                Números,                   Caracteres de teclado
          Case 48 To 57, 96 To 105, 37 To 40, 13, 8, 45, 46, 35, 36, 33, 34, 9, 20, 16, 17, 18, 93, 92, 144, 44, 145, 19
          Case Else
            MessageBox.Show(CmtCaracteres & " los ""numéricos""." & vbCrLf & "La ""barra"" la genera el software.", CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            'On Error Resume Next
            ControlTex.Text = Left(ControlTex.Text, .SelectionStart - 1) & Right(ControlTex.Text, Len(ControlTex.Text) - .SelectionStart)
            .SelectionStart = Len(.Text)
            'On Error GoTo 0
            Exit Sub
        End Select
        If CodigoTecla <> 8 And CodigoTecla <> 45 Then
          If (.SelectionStart = 2 And Len(.Text) = 2) Or (.SelectionStart = 5 And Len(.Text) = 5) Then
            .Text = .Text & "/"
            .SelectionStart = Len(.Text)
          End If
        End If
      End With
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubClienteSinCredito(ByVal ControlCmb As ComboBox, ByVal Ventana As Form)
    ' Definir en el caso de ser cliente o proveedor si está bloqueado
    Try
      If ControlCmb.Text <> "" Then
        ' ATENCION: FALTA VERIFICAR SI ES DESCENDENTE O ASCENDENTE LO CORRECTO EN SENTENCIA SQL
        SubAbrirTblBD("SELECT * FROM VCliente WHERE NombreCliente = '" & ControlCmb.Text & "'")
        SubAbrirTblBDRgt("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & ControlCmb.Text & "' ORDER BY Fecha DESC")
        Dim FTbl As DataRow = TTbl.Rows(0)
        ' ATENCION: SI NO TIENE REGISTROS EN CTA CTE DA ERROR, Y EN REALIDAD ES SIN MOVIMIETOS POR LO TANTO TIENE CREDITO: HECHO
        '           SI NO TIENE REGISTROS NO CALCULA 
        Dim FTblRgt As DataRow = TTblRgt.Rows(0)
        ' Calculamos crédito máximo
        If Val(FnFormulaNumeroComaPorPunto(FTbl("CreditoMaximo").ToString)) < Val(FnFormulaNumeroComaPorPunto(FTblRgt("SaldoPosterior").ToString)) And Not CBool(FTbl("ActivoSinCredito").ToString) Then
          ' Bloquear el cliente
          ' Emitir mensaje
          MessageBox.Show("El " & CmtClienteBloqueado & CmtSinCredito & CmtClienteBloqueado & """.", _
                          CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
          ' Anular selección
          ControlCmb.SelectedIndex = -1
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubClienteProveedorBloqueo(ByVal ControlCmb As ComboBox, ByVal ControVnl As Label, ByVal Ventana As Form)
    ' Definir en el caso de ser cliente o proveedor si está bloqueado
    Try
      If ControlCmb.Text <> "" Then
        ' De acuerdo al movimiento en cartera llenar combinada
        If ControVnl.Text = "Cliente :" Then
          ' tabla clientes según seleccionado
          SubAbrirTblBD2("SELECT * FROM VCliente WHERE NombreCliente = '" & ControlCmb.Text & "'")
          Dim FTbl2 As DataRow = TTbl2.Rows(0)
          ' Saber si esta bloqueado
          If CBool(FTbl2("ClienteBloqueado").ToString) Then
            ' El cliente está bloqueado
            ' Emitir mensaje
            MessageBox.Show("El " & CmtClienteBloqueado & CmtBloqueado & CmtClienteBloqueado & """.", _
                            CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Anular selección
            ControlCmb.SelectedIndex = -1
          End If
        ElseIf ControVnl.Text = "Proveedor :" Then
          ' tabla proveedores según selección
          SubAbrirTblBD2("SELECT * FROM VProveedor WHERE NombreProveedor = '" & ControlCmb.Text & "'")
          Dim FTbl2 As DataRow = TTbl2.Rows(0)
          ' Saber si esta bloqueado
          If CBool(FTbl2("Bloqueado").ToString) Then
            ' El cliente está bloqueado
            ' Emitir mensaje
            MessageBox.Show("El " & CmtProveedorBloqueado & CmtBloqueado & CmtProveedorBloqueado & """.", _
                            CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Anular slección
            ControlCmb.SelectedIndex = -1
          End If
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Function FnFormulaNumeroComaPorPunto(ByVal FormulaNumero As String) As String
    Dim PosicionNumero As Int32
    ' ATENCION: CUANDO ES MAS DE MIL TOMA EL PUNTO COMO DECIMAL
    '           ANTES DE CAMBIAR LOS COMAS POR PUNTO, SACAR LOS POSBLES PUNTOS QUE HAYAN
    If CambiarComaInterno Then
      ' Sacar los puntos
      PosicionNumero = InStr(1, FormulaNumero, ".")
      Do While PosicionNumero <> 0
        FormulaNumero = Left(FormulaNumero, PosicionNumero - 1) & Right(FormulaNumero, Len(FormulaNumero) - PosicionNumero)
        PosicionNumero = InStr(1, FormulaNumero, ".")
      Loop
      ' Cambiar las comas de la parte decimal de formula por puntos
      PosicionNumero = InStr(1, FormulaNumero, ",")
      Do While PosicionNumero <> 0
        FormulaNumero = Left(FormulaNumero, PosicionNumero - 1) & "." & Right(FormulaNumero, Len(FormulaNumero) - PosicionNumero)
        PosicionNumero = InStr(1, FormulaNumero, ",")
      Loop
    End If
    FnFormulaNumeroComaPorPunto = FormulaNumero
  End Function

  Public Sub SubNombresEnMayuscula(ByVal Letra As System.Windows.Forms.KeyPressEventArgs)
    If NombresEnMayuscula Then
      If Letra.KeyChar >= "a"c And Letra.KeyChar <= "z"c Then
        ' si no ignoramos esta pulsación, tendremos dos
        Letra.Handled = True
        ' enviar la nueva tecla
        SendKeys.Send(StrConv(Letra.KeyChar.ToString, VbStrConv.Uppercase))
      End If
    End If
  End Sub

  Public Sub SubDeterminarEstado(ByRef TEmpresaLocal As DataTable)
    ' Se ingresa desde ventana Principal y NEstado
    ' Genera el estado del programa
    ' Inicializacion
    Evaluacion = False
    ' Determinar estado
    On Error Resume Next
    Dim FEmpresaLocal As DataRow = TEmpresaLocal.Rows(0)
    ' Saber si hubo error
    If CBool(Err.Number) Then

    Else
      On Error GoTo 0
      ' Verificar por período de prueba

      ' ATENCION: CODIFICACION CAMBIADA, LA CODIFICACION NECESARIA SON VALORES ARITMETICOS QUE AL IGUALAR VERIFICAN LA "ACTIVACION" O NO DEL PROGRAMA INFORMATICO
      If 548857485 = 75745689 Then

        ' La clave versión es correcta para período de prueba
        ' Crear o Verificar archivo secreto de fecha
        SubFechaRegistro()
        ' Verificar si la fecha está dentro de lo establecido
        If FnDiasPrueba(Today) <= 0 Then
          ' Expiró el período de prueba
          ' ATENCION: CAMBIAMOS EL MSGBOX POR UNA VENTANA
          CmtExpiro = "ATENCION: Han terminado los 30 días de prueba"
          Dim MSG As New Mensaje
          MSG.ShowDialog()
          SubRegistro(Demo, True)
        ElseIf FnDiasPrueba(Today) > 32 Then
          ' La fecha de la PC es menor a la fecha de registro
          ' ATENCION: CAMBIAMOS EL MSGBOX POR UNA VENTANA
          CmtExpiro = "ATENCION: La fecha de activación del software es mayor a la fecha de la PC, evidenciando un error"
          Dim MSG As New Mensaje
          MSG.ShowDialog()
          SubRegistro(Demo, True)
        Else
          ' Se registra en Profesional modo prueba
          SubRegistro(Profesional, True)
          Evaluacion = True
          DiasPrueba = Str(FnDiasPrueba(Today))
        End If
        ' Verificar por registro profesional

        ' ATENCION: CODIFICACION CAMBIADA, LA CODIFICACION NECESARIA SON VALORES ARITMETICOS QUE AL IGUALAR VERIFICAN LA "ACTIVACION" O NO DEL PROGRAMA INFORMATICO
      ElseIf 5242547875 = 475875848 Then

        ' Se registra en Profesional
        SubRegistro(Profesional, False)
      Else
        ' La clave version no es correcta
        ' ATENCION: LA LEYENDAGRATIS ES "Registre gratis por tiempo limitado."
        ' ATENCION: DEMO ES UNA CONSTANTE COMO "Demo"
        SubRegistro(Demo, True)
        DiasPrueba = CmtGratis
      End If
    End If
  End Sub

  Private Sub SubFechaRegistro()
    ' Crear archivo de fecha en caso necesario por estado prueba
    Try
      If Not File.Exists(System.IO.Path.Combine(Application.StartupPath & "\tunga.txt")) Then
        FileOpen(1, System.IO.Path.Combine(Environment.GetEnvironmentVariable("windir"), "Fonts") & "\tunga.txt", OpenMode.Input)
      Else
        FileOpen(2, System.IO.Path.Combine(Environment.GetEnvironmentVariable("windir"), "Fonts") & "\tunga.txt", OpenMode.Output)
        PrintLine(2, Trim(Str(CDbl(Left(CStr(Today), 2)) + 136)) & Trim(Str(CDbl(Mid(CStr(Today), 4, 2)) + 10)) & Trim(Str(CDbl(Right(CStr(Today), 4)) * 2 - 262)))
        FileClose(2)
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      FileClose()
    End Try
  End Sub

  Public Function FnDiasPrueba(ByRef DiaTope As Date) As Long
    Dim Fecha As String = ""
    ' Calcular la cantidad de dias que restan como prueba
    ' Abrir archivo
    FileOpen(1, System.IO.Path.Combine(Environment.GetEnvironmentVariable("windir"), "Fonts") & "\tunga.txt", OpenMode.Input)
    ' Leer fecha guardada
    Input(1, Fecha)
    ' Comparar fecha de archivo
    FnDiasPrueba = DateDiff(DateInterval.Day, DiaTope, DateAdd(DateInterval.Month, 1, CDate(Trim(Str(Val(Left(Fecha, 3)) - 136)) & "/" & Trim(Str(Val(Mid(Fecha, 4, 2)) - 10)) & "/" & Trim(Str((Val(Right(Fecha, 4)) + 262) / 2)))))
    FileClose()
  End Function

  Private Sub SubRegistro(ByRef Estado As String, ByRef Condicion As Boolean)
    MostrarLeyendaMaestro = Condicion
    EstadoPrograma = Estado
  End Sub

  Public Sub SubEliminarRegistrosTbl(ByRef TTblEliminar As DataTable, ByRef BDTblEliminar As OleDbDataAdapter)
    Dim Ciclo As Int32
    Try
      For Ciclo = 0 To TTblEliminar.Rows.Count - 1
        Dim FTblEliminar As DataRow = TTblEliminar.Rows(Ciclo)
        FTblEliminar.Delete()
      Next
      BDTblEliminar.Update(TTblEliminar)
      TTblEliminar.AcceptChanges()
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubConfigurarImpresionCP(ByRef InformacionImpresion As String)
    Dim Ciclo As Int32
    Dim CicloProducto As Int32
    Dim CicloCopias As Int32
    Dim CicloRenglon As Int32
    Dim NumeroHoja As String
    Dim CantidadPrecioDescuentoProducto As Double
    Dim TotalCantidadPrecioDescuentoProducto As Double
    Dim TotalDescuentoProductoCP As Double
    Dim DescuentoProducto As Double
    'Dim TotalImpuestoProducto As Double
    'Dim TotalDescuentoValorGlobal As Double
    Dim CantidadProductoDescObs As Int32
    Dim HayImpuestoPorcentaje As Boolean
    Dim ValorImpuestoPorcentaje As New ArrayList
    Dim ValorImporteImpuesto As New ArrayList
    Dim ValorImporteGravado As New ArrayList
    Dim ValorNombreImpuesto As New ArrayList
    ' Inicializar
    GlbCancelar = False
    Try
      ' ATENCION: GENERAR LIMITACIONES DE IMPRESION POR DEMO: HECHO
      If EstadoPrograma = Demo Then
        ' Indicar que se mostrar datos modelo
        MessageBox.Show(CmtEstadoDemo, CmtTituloMensaje, _
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
        SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = 'Comprobante de producto de prueba venta' AND PtoVtaComprobante = 1 AND NumeroComprobante = 1 AND ClienteProveedor = 'Cliente 1'")
        SubAbrirTblBDRgt3("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = 'Comprobante de producto de prueba venta' AND PtoVtaComprobante = 1 AND NumeroComprobante = 1 AND ClienteProveedor = 'Cliente 1'")
        SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoImpuestos WHERE NombreComprobanteProducto = 'Comprobante de producto de prueba venta' AND PtoVtaComprobante = 1 AND NumeroComprobante = 1 AND ClienteProveedor = 'Cliente 1'")
      Else
        SubAbrirTblBDRgt4("SELECT * FROM VComprobanteProducto WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
        SubAbrirTblBDRgt3("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
        SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProductoImpuestos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
      End If
      SubAbrirTblBD("SELECT * FROM VEmpresa")
      ' Generar registro
      If Not (TTblRgt4.Rows.Count = 0 Or TTbl.Rows.Count = 0) Then
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
        Dim FTbl As DataRow = TTbl.Rows(0)
        '' Saber si hubo error
        'If Not CBool(Err.Number) Then
        InformacionImpresion = ""
        ' ATENCION: DETERMINAR CANTIDAD DE COPIAS: Hecho
        For CicloCopias = 1 To CInt(FTblRgt4("Copias").ToString)
          ' Determinar copia
          Select Case CicloCopias
            Case 1
              NumeroHoja = "Original"
            Case 2
              NumeroHoja = "Duplicado"
            Case 3
              NumeroHoja = "Triplicado"
            Case 4
              NumeroHoja = "Cuadriplicado"
            Case 54354

              NumeroHoja = "Quintuplicado"
            Case 6
              NumeroHoja = "Sextuplicado"
            Case Else
              NumeroHoja = "Copia : " & CicloCopias
          End Select
          ' Imprimir datos empresa
          InformacionImpresion += Space(62) & FTblRgt4("Titulo").ToString & vbCrLf & vbTab
          'InformacionImpresion += Space(53) & FTblRgt4("Letra").ToString & Space(9 - FTblRgt4("Letra").ToString.Length) & NumeroHoja & vbCrLf & vbTab
          InformacionImpresion += Space(62) & NumeroHoja & vbCrLf & vbTab
          InformacionImpresion += FTbl("NombreEmpresa").ToString & Space(62 - FTbl("NombreEmpresa").ToString.Length) & FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & vbCrLf & vbTab
          InformacionImpresion += FTbl("Domicilio").ToString & vbCrLf & vbTab
          InformacionImpresion += FTbl("CodigoPostal").ToString & FTbl("Localidad").ToString & vbCrLf & vbTab
          InformacionImpresion += FTbl("Provincia").ToString & Space(62 - FTbl("Provincia").ToString.Length) & FTbl("ValorDocumento1").ToString & vbCrLf & vbTab
          InformacionImpresion += FTbl("Telefono").ToString & Space(62 - FTbl("Telefono").ToString.Length) & FTbl("ValorDocumento2").ToString & vbCrLf & vbTab
          InformacionImpresion += FTbl("Email").ToString & Space(62 - FTbl("Email").ToString.Length) & FormatDateTime(CDate(FTbl("InicioActividad").ToString), DateFormat.ShortDate) & vbCrLf & vbTab
          InformacionImpresion += FTbl("Portal").ToString & vbCrLf & vbTab
          InformacionImpresion += FTbl("NombreCondicionImpositiva").ToString & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          ' Imprimir datos proveedor o cliente
          InformacionImpresion += FTblRgt4("ClienteProveedor").ToString & vbCrLf & vbTab
          InformacionImpresion += FTblRgt4("Domicilio").ToString & vbCrLf & vbTab
          InformacionImpresion += FTblRgt4("CodigoPostal").ToString & FTblRgt4("Localidad").ToString & vbCrLf & vbTab
          InformacionImpresion += FTblRgt4("Provincia").ToString & vbCrLf & vbTab
          InformacionImpresion += FTblRgt4("ValorDocumento1").ToString & vbCrLf & vbTab
          InformacionImpresion += FTblRgt4("NombreCondicionImpositiva").ToString & vbCrLf & vbTab
          InformacionImpresion += FTblRgt4("CuentaCorriente").ToString & vbCrLf & vbTab
          ' Dejar el espacio para los títulos de los productos
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          ' Imprimir productos
          TotalCantidadPrecioDescuentoProducto = 0
          CantidadProductoDescObs = 0
          ' ATENCION: FALTA SABER SI ES VALORIZABLE O NO: HECHO
          If CBool(FTblRgt4("Valorizable").ToString) Then
            ' Es valorizable
            ' Saber si es descriminado o no
            If CBool(FTblRgt4("Descriminado").ToString) Then
              ' Es descriminado
              For Ciclo = 0 To TTblRgt3.Rows.Count - 1
                Dim FTblRgt3 As DataRow = TTblRgt3.Rows(Ciclo)
                ' Ver tema descuento
                CantidadPrecioDescuentoProducto = (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString))) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1)
                InformacionImpresion += Space(14 - FormatNumber(FTblRgt3("Cantidad").ToString, 2).Length) & FormatNumber(FTblRgt3("Cantidad").ToString, 2) & Space(11 - FTblRgt3("Medida").ToString.Length) & FTblRgt3("Medida").ToString & Space(2) & FTblRgt3("NombreProducto").ToString & Space(64 - FTblRgt3("NombreProducto").ToString.Length - FormatNumber(FTblRgt3("PrecioSinImpuestos").ToString, CantidadDecimalPrecio).Length) & FormatNumber(FTblRgt3("PrecioSinImpuestos").ToString, CantidadDecimalPrecio) & Space(15 - FormatNumber(CantidadPrecioDescuentoProducto, 2).Length) & FormatNumber(CantidadPrecioDescuentoProducto, 2) & vbCrLf & vbTab
                If Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) > 0 Then
                  ' Con descuento
                  ' Imprimir el descuento
                  DescuentoProducto = (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString))) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100)
                  InformacionImpresion += Space(16) & "Descuento : " & FormatNumber(FTblRgt3("DescuentoProducto").ToString, 2) & " %  Total descuento $ : " & FormatNumber(DescuentoProducto, 2) & vbCrLf & vbTab
                  CantidadProductoDescObs += 1
                End If
                If FTblRgt3("Observacion").ToString <> "" Then
                  ' Saber longitud de observaciones
                  If FTblRgt3("Observacion").ToString.Length > 55 Then
                    InformacionImpresion += Space(16) & FTblRgt3("Observacion").ToString.Substring(0, 55) & vbCrLf & vbTab
                    InformacionImpresion += Space(16) & FTblRgt3("Observacion").ToString.Substring(55) & vbCrLf & vbTab
                    CantidadProductoDescObs += 2
                  Else
                    InformacionImpresion += Space(16) & FTblRgt3("Observacion").ToString & vbCrLf & vbTab
                    CantidadProductoDescObs += 1
                  End If
                End If
                InformacionImpresion += vbCrLf & vbTab
                CantidadProductoDescObs += 1
                TotalCantidadPrecioDescuentoProducto += CantidadPrecioDescuentoProducto
              Next
              ' Sacar 2 renglones en caso de haber transportista
              If CBool(FTblRgt4("ConTransporte").ToString) And FTblRgt4("NombreTransporte").ToString <> SinTransporte Then CantidadProductoDescObs += 2
              ' Imprimir renglones de mas
              If Ciclo < 44 - TTblRgt3.Rows.Count - CantidadProductoDescObs Then
                For CicloRenglon = Ciclo To 44 - TTblRgt3.Rows.Count - CantidadProductoDescObs
                  InformacionImpresion += vbCrLf & vbTab
                Next
              End If
              ' Indicar transportista
              If CBool(FTblRgt4("ConTransporte").ToString) And FTblRgt4("NombreTransporte").ToString <> SinTransporte Then
                InformacionImpresion += "Transportista : " & FTblRgt4("NombreTransporte").ToString & vbCrLf & vbTab
                InformacionImpresion += vbCrLf & vbTab
              End If
              ' Imprimir impuestos
              ' Inicializar
              ValorNombreImpuesto.Clear()
              ValorImpuestoPorcentaje.Clear()
              ValorImporteImpuesto.Clear()
              ValorImporteGravado.Clear()
              ' Recorremos cada impuesto
              For Ciclo = 0 To TTblRgt2.Rows.Count - 1
                Dim FTblRgt2 As DataRow = TTblRgt2.Rows(Ciclo)
                ' Saber el valor del impuesto en cada producto
                For CicloProducto = 0 To TTblRgt3.Rows.Count - 1
                  Dim FTblRgt3 As DataRow = TTblRgt3.Rows(CicloProducto)
                  If TTblRgt3.Rows.Count <> 0 Then
                    ' Abrir el impuesto en el producto
                    ' ATENCION: GENERAR LIMITACIONES DE IMPRESION POR DEMO
                    If EstadoPrograma = Demo Then
                      SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = 'Comprobante de producto de prueba venta' AND PtoVtaComprobante = 1 AND NumeroComprobante = 1 AND ClienteProveedor = 'Cliente 1' AND NombreProducto = '" & FTblRgt3("NombreProducto").ToString & "' AND NombreImpuesto = '" & FTblRgt2("NombreImpuesto").ToString & "'")
                    Else
                      SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "' AND NombreProducto = '" & FTblRgt3("NombreProducto").ToString & "' AND NombreImpuesto = '" & FTblRgt2("NombreImpuesto").ToString & "'")
                    End If
                    'If Not CBool(Err.Number) Then
                    ' Calculamos el total del producto
                    CantidadPrecioDescuentoProducto = (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString))) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1)
                    ' Diferenciar por porcentaje y nombre
                    ' Agrupar por valor porcentual y nombre
                    HayImpuestoPorcentaje = False
                    ' Calcular descuento para calculo de impuestos
                    ' ATENCION: EN TEORIA HUBO UNA CONFUSION Y SE CALCULO DESCUENTO PARTICULAR DEL PRODUCTO EN VEZ DE GLOBAL
                    'TotalDescuentoProducto = Val(FnFormulaNumeroComaPorPunto(FormatNumber((Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioSinImpuestos").ToString))) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100), 2)))
                    TotalDescuentoProductoCP = CantidadPrecioDescuentoProducto * (Val(FnFormulaNumeroComaPorPunto(FTblRgt4("DescuentoPorcentajeGlobal").ToString)) / 100)
                    ' Si el registro existe se toma ese valor, sino el del comprobante
                    ' Saber si hay registro
                    Dim FTblRgt As DataRow = TTblRgt.Rows(0)
                    If Not CBool(Err.Number) Then
                      ' No hubo error, se toma el producto
                      ' Saber si ya hay un iva con ese porcentaje
                      SubAgregarMismoImpuestoPorcentaje(ValorNombreImpuesto, ValorImpuestoPorcentaje, ValorImporteImpuesto, ValorImporteGravado, CantidadPrecioDescuentoProducto, FTblRgt, FTblRgt3, TotalDescuentoProductoCP, HayImpuestoPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayImpuestoPorcentaje Then
                        ValorNombreImpuesto.Add(FTblRgt("NombreImpuesto").ToString)
                        ValorImpuestoPorcentaje.Add(FTblRgt("Valor").ToString)
                        ' ATENCION: TOMA EL PRECIO TOTAL DE IMPUESTOS POR LO QUE NO DESCRIMINA POR IMPUESTO
                        'ValorImporteImpuesto.Add(FormatNumber(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioConImpuesto").ToString)) - TotalDescuentoProducto - Val(FnFormulaNumeroComaPorPunto(FormatNumber(CantidadPrecioDescuentoProducto, 2))), 2))
                        ValorImporteImpuesto.Add((CantidadPrecioDescuentoProducto - TotalDescuentoProductoCP) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt("Valor").ToString)) / 100))
                        ValorImporteGravado.Add((CantidadPrecioDescuentoProducto - TotalDescuentoProductoCP))
                      End If
                    Else
                      '' Hubo error, se toma el comprobante
                      'Err.Clear()
                      ' Saber si ya hay un iva con ese porcentaje
                      SubAgregarMismoImpuestoPorcentaje(ValorNombreImpuesto, ValorImpuestoPorcentaje, ValorImporteImpuesto, ValorImporteGravado, CantidadPrecioDescuentoProducto, FTblRgt2, FTblRgt3, TotalDescuentoProductoCP, HayImpuestoPorcentaje)
                      ' Saber si ya se adicionó el impuesto, en caso contrario agregar uno nuevo
                      If Not HayImpuestoPorcentaje Then
                        ValorNombreImpuesto.Add(FTblRgt2("NombreImpuesto").ToString)
                        ValorImpuestoPorcentaje.Add(FTblRgt2("Valor").ToString)
                        ' ATENCION: TOMA EL PRECIO TOTAL DE IMPUESTOS POR LO QUE NO DESCRIMINA POR IMPUESTO
                        'ValorImporteImpuesto.Add(FormatNumber(Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioConImpuesto").ToString)) - TotalDescuentoProducto - Val(FnFormulaNumeroComaPorPunto(FormatNumber(CantidadPrecioDescuentoProducto))), 2))
                        ValorImporteImpuesto.Add((CantidadPrecioDescuentoProducto - TotalDescuentoProductoCP) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt2("Valor").ToString)) / 100))
                        ValorImporteGravado.Add((CantidadPrecioDescuentoProducto - TotalDescuentoProductoCP))
                      End If
                    End If
                  Else
                    GlbCancelar = True
                  End If
                Next
              Next
              ' Imprimir totales
              InformacionImpresion += Space(80) & "SubTotal : $" & Space(14 - FormatNumber(FTblRgt4("Bruto").ToString, 2).Length) & FormatNumber(FTblRgt4("Bruto").ToString, 2) & vbCrLf & vbTab
              InformacionImpresion += Space(70) & "Descuento " & Space(7 - FormatNumber(FTblRgt4("DescuentoPorcentajeGlobal").ToString, 2).Length) & FormatNumber(FTblRgt4("DescuentoPorcentajeGlobal").ToString, 2) & "% : $" & Space(14 - FormatNumber(FTblRgt4("DescuentoValorGlobal").ToString, 2).Length) & FormatNumber(FTblRgt4("DescuentoValorGlobal").ToString, 2) & vbCrLf & vbTab
              ' Imprimir los impuestos descriminado por nombre y porcentaje
              For Ciclo = 0 To ValorNombreImpuesto.Count - 1
                InformacionImpresion += Space(55 - ValorNombreImpuesto(Ciclo).ToString.Length) & ValorNombreImpuesto(Ciclo).ToString & Space(7 - FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2).Length) & FormatNumber(ValorImpuestoPorcentaje(Ciclo), 2) & "% Gravado $ " & Space(14 - FormatNumber(ValorImporteGravado(Ciclo), 2).Length) & FormatNumber(ValorImporteGravado(Ciclo), 2) & " : $" & Space(14 - FormatNumber(ValorImporteImpuesto(Ciclo), 2).Length) & FormatNumber(ValorImporteImpuesto(Ciclo), 2) & vbCrLf & vbTab
              Next
              ' Imprimir total y observación
              InformacionImpresion += Space(83) & "Total : $" & Space(14 - FormatNumber(FTblRgt4("Total").ToString, 2).Length) & FormatNumber(FTblRgt4("Total").ToString, 2) & vbCrLf & vbTab
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += FTblRgt4("ObservacionGral").ToString & vbCrLf & vbTab
              InformacionImpresion += "*_____________________________________________________________________________________________________________*"
            Else
              ' No es descriminado
              For Ciclo = 0 To TTblRgt3.Rows.Count - 1
                Dim FTblRgt3 As DataRow = TTblRgt3.Rows(Ciclo)
                ' Ver tema descuento
                CantidadPrecioDescuentoProducto = (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioConImpuesto").ToString))) * ((-Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100) + 1)
                InformacionImpresion += Space(14 - FormatNumber(FTblRgt3("Cantidad").ToString, 2).Length) & FormatNumber(FTblRgt3("Cantidad").ToString, 2) & Space(11 - FTblRgt3("Medida").ToString.Length) & FTblRgt3("Medida").ToString & Space(2) & FTblRgt3("NombreProducto").ToString & Space(64 - FTblRgt3("NombreProducto").ToString.Length - FormatNumber(FTblRgt3("PrecioConImpuesto").ToString, CantidadDecimalPrecio).Length) & FormatNumber(FTblRgt3("PrecioConImpuesto").ToString, CantidadDecimalPrecio) & Space(15 - FormatNumber(CantidadPrecioDescuentoProducto, 2).Length) & FormatNumber(CantidadPrecioDescuentoProducto, 2) & vbCrLf & vbTab
                If Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) > 0 Then
                  ' Con descuento
                  ' Imprimir el descuento
                  DescuentoProducto = (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Cantidad").ToString)) * Val(FnFormulaNumeroComaPorPunto(FTblRgt3("PrecioConImpuesto").ToString))) * (Val(FnFormulaNumeroComaPorPunto(FTblRgt3("DescuentoProducto").ToString)) / 100)
                  InformacionImpresion += Space(16) & "Descuento : " & FormatNumber(FTblRgt3("DescuentoProducto").ToString, 2) & " %  Total descuento $ : " & DescuentoProducto & vbCrLf & vbTab
                  CantidadProductoDescObs += 1
                End If
                If FTblRgt3("Observacion").ToString <> "" Then
                  ' Saber longitud de observaciones
                  If FTblRgt3("Observacion").ToString.Length > 55 Then
                    InformacionImpresion += Space(16) & FTblRgt3("Observacion").ToString.Substring(0, 55) & vbCrLf & vbTab
                    InformacionImpresion += Space(16) & FTblRgt3("Observacion").ToString.Substring(55) & vbCrLf & vbTab
                    CantidadProductoDescObs += 2
                  Else
                    InformacionImpresion += Space(16) & FTblRgt3("Observacion").ToString & vbCrLf & vbTab
                    CantidadProductoDescObs += 1
                  End If
                End If
                InformacionImpresion += vbCrLf & vbTab
                TotalCantidadPrecioDescuentoProducto += CantidadPrecioDescuentoProducto
              Next
              ' Sacar 2 renglones en caso de haber transportista
              If CBool(FTblRgt4("ConTransporte").ToString) And FTblRgt4("NombreTransporte").ToString <> SinTransporte Then CantidadProductoDescObs += 2
              ' Imprimir renglones de mas
              If Ciclo < 44 - TTblRgt3.Rows.Count - CantidadProductoDescObs Then
                For CicloRenglon = Ciclo To 44 - TTblRgt3.Rows.Count - CantidadProductoDescObs
                  InformacionImpresion += vbCrLf & vbTab
                Next
              End If
              ' Indicar transportista
              If CBool(FTblRgt4("ConTransporte").ToString) And FTblRgt4("NombreTransporte").ToString <> SinTransporte Then
                InformacionImpresion += "Transportista : " & FTblRgt4("NombreTransporte").ToString & vbCrLf & vbTab
                InformacionImpresion += vbCrLf & vbTab
              End If
              ' Imprimir totales
              InformacionImpresion += Space(80) & "SubTotal : $" & Space(14 - FormatNumber(FTblRgt4("Bruto").ToString, 2).Length) & FormatNumber(FTblRgt4("Bruto").ToString, 2) & vbCrLf & vbTab
              InformacionImpresion += Space(70) & "Descuento " & Space(7 - FormatNumber(FTblRgt4("DescuentoPorcentajeGlobal").ToString, 2).Length) & FormatNumber(FTblRgt4("DescuentoPorcentajeGlobal").ToString, 2) & "% : $" & Space(14 - FormatNumber(FTblRgt4("DescuentoValorGlobal").ToString, 2).Length) & FormatNumber(FTblRgt4("DescuentoValorGlobal").ToString, 2) & vbCrLf & vbTab
              InformacionImpresion += Space(83) & "Total : $" & Space(14 - FormatNumber(FTblRgt4("Total").ToString, 2).Length) & FormatNumber(FTblRgt4("Total").ToString, 2) & vbCrLf & vbTab
              InformacionImpresion += LineaImpresion & vbCrLf & vbTab
              InformacionImpresion += FTblRgt4("ObservacionGral").ToString & vbCrLf & vbTab
              InformacionImpresion += "*_____________________________________________________________________________________________________________*"
            End If
          Else
            ' No es valorizable
            ' Detallar los productos sin valores
            For Ciclo = 0 To TTblRgt3.Rows.Count - 1
              Dim FTblRgt3 As DataRow = TTblRgt3.Rows(Ciclo)
              ' Ver tema descuento
              InformacionImpresion += Space(14 - FormatNumber(FTblRgt3("Cantidad").ToString, 2).Length) & FormatNumber(FTblRgt3("Cantidad").ToString, 2) & Space(11 - FTblRgt3("Medida").ToString.Length) & FTblRgt3("Medida").ToString & Space(2) & FTblRgt3("NombreProducto").ToString & vbCrLf & vbTab
              If FTblRgt3("Observacion").ToString <> "" Then
                InformacionImpresion += FTblRgt3("Observacion").ToString & vbCrLf & vbTab
                CantidadProductoDescObs += 1
              End If
              InformacionImpresion += vbCrLf & vbTab
            Next
            ' Imprimir renglones de mas
            If Ciclo < 42 - CantidadProductoDescObs Then
              For CicloRenglon = Ciclo To 33 - CantidadProductoDescObs
                InformacionImpresion += vbCrLf & vbTab
              Next
            End If
            ' Indicar transportista
            If CBool(FTblRgt4("ConTransporte").ToString) And FTblRgt4("NombreTransporte").ToString <> SinTransporte Then
              InformacionImpresion += "Transportista : " & FTblRgt4("NombreTransporte").ToString & vbCrLf & vbTab
              InformacionImpresion += vbCrLf & vbTab
            End If
            ' Imprimir observación
            InformacionImpresion += vbCrLf & vbTab
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += FTblRgt4("ObservacionGral").ToString & vbCrLf & vbTab
            InformacionImpresion += "*_____________________________________________________________________________________________________________*"
          End If
        Next
      Else
        GlbCancelar = True
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      GlbCancelar = True
    End Try
  End Sub

  Private Sub SubAgregarMismoImpuestoPorcentaje(ByVal ValorNombreImpuesto As ArrayList, ByVal ValorImpuestoPorcentaje As ArrayList, ByRef ValorImporteImpuesto As ArrayList, ByRef ValorImporteGravado As ArrayList, ByVal CantidadPrecioDescuentoProducto As Double, ByVal FTblImpuesto As DataRow, ByVal FTblProducto As DataRow, ByVal TotalDescuentoProductoCP As Double, ByRef HayImpuestoPorcentaje As Boolean)
    Dim Ciclo As Int32
    ' Saber si ya hay un iva con ese porcentaje
    For Ciclo = 0 To ValorImpuestoPorcentaje.Count - 1
      ' Buscamos igualdad de porcentaje
      If Val(ValorImpuestoPorcentaje(Ciclo)) = Val(FnFormulaNumeroComaPorPunto(FTblImpuesto("Valor").ToString)) And ValorNombreImpuesto(Ciclo) Is FTblImpuesto("NombreImpuesto").ToString Then
        ' Ya hay un valor de IVA con ese porcentaje
        ' Adicionar al total gravado
        HayImpuestoPorcentaje = True
        ' ATENCION: TOMA EL PRECIO TOTAL DE IMPUESTOS POR LO QUE NO DESCRIMINA POR IMPUESTO
        'ValorImporteImpuesto(Ciclo) = Val(ValorImporteImpuesto(Ciclo)) + CantidadPrecioDescuentoProducto * (Val(FnFormulaNumeroComaPorPunto(FTblImpuesto("Valor").ToString)) / 100)
        ValorImporteImpuesto(Ciclo) = Val(ValorImporteImpuesto(Ciclo)) + (CantidadPrecioDescuentoProducto - TotalDescuentoProductoCP) * (Val(ValorImpuestoPorcentaje(Ciclo)) / 100)
        ValorImporteGravado(Ciclo) = Val(ValorImporteGravado(Ciclo)) + (CantidadPrecioDescuentoProducto - TotalDescuentoProductoCP)
        Exit For
      End If
    Next
  End Sub

  Public Sub SubConfigurarImpresionCD(ByRef InformacionImpresion As String, ByVal CmbClienteProveedorBanco As ComboBox, ByVal CmbComprobante As ComboBox)
    Dim Ciclo As Int32
    Dim CicloCopias As Int32
    Dim ImporteCPImputado As Double
    Dim TotalImporteCPImputado As Double
    Try
      ' Inicializar
      GlbCancelar = False
      ' ATENCION: GENERAR LIMITACIONES DE IMPRESION POR DEMO: HECHO
      If EstadoPrograma = Demo Then
        ' Indicar que se mostrarán datos modelo
        MessageBox.Show(CmtEstadoDemo, CmtTituloMensaje, _
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
        ' Abrir comprobante
        SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = 'Comprobante de dinero de prueba recibo' AND PtoVtaComprobante = 0 AND NumeroComprobante = 1 AND ClienteProveedorBancoES = 'Cliente 1'")
      Else
        ' Abrir comprobante
        If CmbClienteProveedorBanco.Enabled Then
          SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "'")
        Else
          SubAbrirTblBDRgt4("SELECT * FROM VComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteDinero & " AND NumeroComprobante = " & GlbNumeroComprobanteDinero & " AND ClienteProveedorBancoES = 'Entrada/Salida'")
        End If
      End If
      ' Abrir Empresa
      SubAbrirTblBD("SELECT * FROM VEmpresa")
      If Not (TTblRgt4.Rows.Count = 0 Or TTbl.Rows.Count = 0) Then
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)
        Dim FTbl As DataRow = TTbl.Rows(0)
        '' Si no hubo error se sigue
        'If Not CBool(Err.Number) Then
        ' Imprimir comprobante
        ' Inicializar
        InformacionImpresion = ""
        ' ATENCION: DETERMINAR CANTIDAD DE COPIAS: Hecho
        For CicloCopias = 1 To CInt(FTblRgt4("Copias").ToString)
          ' Construir comprobante
          InformacionImpresion += "Empresa : " & FTbl("NombreEmpresa").ToString & Space(5) & "Tipo comprobante de dinero : " & FTblRgt4("Titulo").ToString & "  Hoja Nº : " & CicloCopias & vbCrLf & vbTab
          Dim CeroPtoVtaCD As String = New String(Chr(48), 4 - FTblRgt4("PtoVtaComprobante").ToString.Length)
          Dim CeroNumeroCD As String = New String(Chr(48), 8 - FTblRgt4("NumeroComprobante").ToString.Length)
          InformacionImpresion += "Comprobante Número : " & CeroPtoVtaCD & FTblRgt4("PtoVtaComprobante").ToString & Guion & CeroNumeroCD & FTblRgt4("NumeroComprobante").ToString & Space(15) & FTblRgt4("Letra").ToString & Space(15) & "Fecha : " & FormatDateTime(CDate(FTblRgt4("Fecha").ToString), DateFormat.ShortDate) & vbCrLf & vbTab
          InformacionImpresion += FTblRgt4("MovimientoConCartera").ToString & " : " & FTblRgt4("ClienteProveedorBancoES").ToString & vbCrLf & vbTab
          ' Saber si hay imputación comprobantes
          If CBool(FTblRgt4("ConImputarProducto").ToString) Then
            ' Hay imputación, detallarlos
            ' Abrir comprobantes de productos imputados
            ' Diferenciar entre clientes o proveedores
            If EstadoPrograma = Demo Then
              ' Estamos en Demo
              ' Es con clientes
              SubAbrirTblBDRgt3("SELECT * FROM VCtaCteCliente WHERE NombreComprobanteDineroProducto = 'Comprobante de dinero de prueba recibo' AND PtoVtaComprobanteDineroProducto = 0 AND NumeroComprobanteDineroProducto = 1 AND NombreClienteDineroProducto = 'Cliente 1'")
            Else
              ' Estamos en sistema activado
              If FTblRgt4("MovimientoConCartera").ToString = "Cliente" Then
                ' Es con clientes
                SubAbrirTblBDRgt3("SELECT * FROM VCtaCteCliente WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & FTblRgt4("PtoVtaComprobante").ToString & " AND NumeroComprobanteDineroProducto = " & FTblRgt4("NumeroComprobante").ToString & " AND NombreClienteDineroProducto = '" & CmbClienteProveedorBanco.Text & "'")
              Else
                ' Es con proveedores
                SubAbrirTblBDRgt3("SELECT * FROM VCtaCteProveedor WHERE NombreComprobanteDineroProducto = '" & CmbComprobante.Text & "' AND PtoVtaComprobanteDineroProducto = " & FTblRgt4("PtoVtaComprobante").ToString & " AND NumeroComprobanteDineroProducto = " & FTblRgt4("NumeroComprobante").ToString & " AND NombreProveedorDineroProducto = '" & CmbClienteProveedorBanco.Text & "'")
              End If
            End If
            ' Imprimir cada uno de los comprobantes de producto imputados
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Comprobantes de producto imputados :" & vbCrLf & vbTab
            InformacionImpresion += vbCrLf & vbTab
            TotalImporteCPImputado = 0
            For Ciclo = 0 To TTblRgt3.Rows.Count - 1
              Dim FTblRgt3 As DataRow = TTblRgt3.Rows(Ciclo)
              Dim CeroPtoVta As String = New String(Chr(48), 4 - FTblRgt3("PtoVtaComprobanteImputar").ToString.Length)
              Dim CeroNumero As String = New String(Chr(48), 8 - FTblRgt3("NumeroComprobanteImputar").ToString.Length)
              If Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Credito").ToString)) <> 0 Then
                ImporteCPImputado = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Credito").ToString))
              Else
                ImporteCPImputado = Val(FnFormulaNumeroComaPorPunto(FTblRgt3("Debito").ToString))
              End If
              TotalImporteCPImputado += ImporteCPImputado
              InformacionImpresion += FormatDateTime(CDate(FTblRgt3("Fecha").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt3("ReferenciaImputar").ToString & Space(2) & CeroPtoVta & FTblRgt3("PtoVtaComprobanteImputar").ToString & Guion & CeroNumero & FTblRgt3("NumeroComprobanteImputar").ToString & Space(12 - FormatNumber(ImporteCPImputado, 2).ToString.Length) & FormatNumber(ImporteCPImputado, 2) & vbCrLf & vbTab
            Next
            InformacionImpresion += vbCrLf & vbTab
            InformacionImpresion += "Total comprobantes de producto imputados : " & FormatNumber(TotalImporteCPImputado, 2) & vbCrLf & vbTab
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          End If
          ' Saber si hay ingreso/egreso de valores
          If CBool(FTblRgt4("ConRecepciónValores").ToString) Then
            ' Hay recepcion, detallarlo
            ' Abrir valores
            ' ATENCION: GENERAR LIMITACIONES DE IMPRESION POR DEMO: HECHO
            If EstadoPrograma = Demo Then
              SubAbrirTblBDRgt2("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = 'Comprobante de dinero de prueba recibo' AND PtoVtaComprobante = 0 AND NumeroComprobante = 1 AND ClienteProveedorBancoES = 'Cliente 1'")
            Else
              SubAbrirTblBDRgt2("SELECT * FROM VTipoValorComprobanteDinero WHERE NombreComprobanteDinero = '" & CmbComprobante.Text & "' AND PtoVtaComprobante = " & FTblRgt4("PtoVtaComprobante").ToString & " AND NumeroComprobante = " & FTblRgt4("NumeroComprobante").ToString & " AND ClienteProveedorBancoES = '" & CmbClienteProveedorBanco.Text & "'")
            End If
            ' Imprimir cada uno de los comprobantes de producto imputados
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
            InformacionImpresion += "Valores económicos imputados :" & vbCrLf & vbTab
            InformacionImpresion += vbCrLf & vbTab
            For Ciclo = 0 To TTblRgt2.Rows.Count - 1
              Dim FTblRgt2 As DataRow = TTblRgt2.Rows(Ciclo)
              InformacionImpresion += Space(10 - FTblRgt2("Numero").ToString.Length) & FTblRgt2("Numero").ToString & Space(2) & FormatDateTime(CDate(FTblRgt2("FechaPago").ToString), DateFormat.ShortDate) & Space(2) & FTblRgt2("NombreTipoValor").ToString & Space(62 - FTblRgt2("NombreTipoValor").ToString.Length - FormatNumber(FTblRgt2("Importe").ToString, 2).Length) & FormatNumber(FTblRgt2("Importe").ToString, 2) & Space(2) & FTblRgt2("Observacion").ToString & vbCrLf & vbTab
            Next
            InformacionImpresion += LineaImpresion & vbCrLf & vbTab
          End If
          InformacionImpresion += "Importe total del comprobate de dinero : " & FormatNumber(FTblRgt4("ImporteTotal").ToString, 2) & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += "Observaciones : " & FTblRgt4("ObservacionGral").ToString & vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += vbCrLf & vbTab
          InformacionImpresion += Space(20) & "_______________________" & vbCrLf & vbTab
          InformacionImpresion += Space(22) & "Firma autorizado/a"
        Next
      Else
        GlbCancelar = True
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      GlbCancelar = True
    End Try
  End Sub

  Public Sub SubRegistrarCPCtaCteSinCP(ByVal FTbl As DataRow, ByVal ValorRegistrar As Double, ByRef Continuar As Boolean)
    ' ATENCION: FTbl representa tabla TipoComprobanteProducto
    ' ATENCION: ValorRegistrar es el importe a registrar en cuenta corriente
    On Error Resume Next
    ' Saber con quien es el movimiento en tal caso
    If FTbl("ConfiguracionDeduccion").ToString = "Cliente" Then
      ' Con clientes
      ' base registro para cuenta corriente
      SubAbrirTblBDRgt2("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & GlbClienteProveedor & "' ORDER BY Fecha DESC, Hora DESC")
    ElseIf FTbl("ConfiguracionDeduccion").ToString = "Proveedor" Then
      ' Con proveedores
      ' base registro para cuenta corriente
      SubAbrirTblBDRgt2("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & GlbClienteProveedor & "' ORDER BY Fecha DESC, Hora DESC")
    End If
    ' Saber si hubo error
    If Not CBool(Err.Number) Then
      ' No hubo error
      ' Registrar con saldo anterior
      Dim FNTblRgt2 As DataRow = TTblRgt2.NewRow()
      FNTblRgt2("NombreComprobanteDineroProducto") = GlbNombreComprobanteProducto
      FNTblRgt2("ConImputarComprobanteDineroProducto") = GlbConImputarComprobanteProducto
      FNTblRgt2("ImporteImputadoSIM") = 0
      FNTblRgt2("ReferenciaDineroProducto") = GlbReferenciaComprobanteProducto
      FNTblRgt2("LetraDineroProducto") = GlbLetraComprobanteProducto
      FNTblRgt2("PtoVtaComprobanteDineroProducto") = GlbPtoVtaComprobanteProducto
      FNTblRgt2("NumeroComprobanteDineroProducto") = GlbNumeroComprobanteProducto
      ' Como es sin adjudicar comprobante de producto, colocamos "Sin imputar" en nombre y SAD en referencia
      FNTblRgt2("NombreComprobanteProductoImputar") = SinImputar
      FNTblRgt2("ReferenciaImputar") = SIM
      FNTblRgt2("PtoVtaComprobanteImputar") = 0
      FNTblRgt2("NumeroComprobanteImputar") = 0
      If FTbl("ConfiguracionDeduccion").ToString = "Cliente" Then
        FNTblRgt2("NombreClienteDineroProducto") = GlbClienteProveedor
        FNTblRgt2("NombreClienteProductoImputar") = GlbClienteProveedor
      ElseIf FTbl("ConfiguracionDeduccion").ToString = "Proveedor" Then
        FNTblRgt2("NombreProveedorDineroProducto") = GlbClienteProveedor
        FNTblRgt2("NombreProveedorProductoImputar") = GlbClienteProveedor
      End If
      FNTblRgt2("Fecha") = GlbFechaComprobanteProducto
      FNTblRgt2("Hora") = CDate(Now.ToString("HH:mm:ss"))
      ' Saber si hubo error
      If Not CBool(Err.Number) Then
        ' ATENCION: Puede ocurrir que sea el primer registro
        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
        ' Si hay error, es porque no hay registros
        If Not CBool(Err.Number) Then
          ' No hubo error, hay saldo anterior
          FNTblRgt2("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString))
          ' ATENCION: VER ESTE TEMA PORQUE SERIA LA INVERSA ENTRE CLIENTES Y PROVEEDORES
          ' ATENCION ATENCION: TODO INDICA QUE ES AL REVES ENTRE CLIENTES Y PROVEEDORES
          ' ATENCION ATENCION LOS CREDITOS RESTAN Y LOS DEBITOS SUMAN EN LOS SALDOS
          ' SOLUCION: DE ACUERDO LO OBSERVADO EN SOFT HUSKY Y EXELINF LOS MOVIMIENTOS SON COMO SE PROGRAMA ABAJO
          If FTbl("DeduccionCtaCte").ToString = "Credito" Then
            ' El dinero aumenta en cartera
            ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
            'FNTblRgt2("Credito") = Val(TexTotal.Text)
            'FNTblRgt2("SaldoPosterior") = Val(FTblRgt2("SaldoPosterior").ToString) - Val(TexTotal.Text)
            FNTblRgt2("Credito") = ValorRegistrar
            FNTblRgt2("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString)) - ValorRegistrar
          Else
            ' El dinero disminuye en cartera
            ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
            'FNTblRgt2("Debito") = Val(TexTotal.Text)
            'FNTblRgt2("SaldoPosterior") = Val(FTblRgt2("SaldoPosterior").ToString) + Val(TexTotal.Text)
            FNTblRgt2("Debito") = ValorRegistrar
            FNTblRgt2("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString)) + ValorRegistrar
          End If
        Else
          Err.Clear()
          ' Hay error, no hay saldo anterior
          ' Registrar con saldo anterior cero
          FNTblRgt2("SaldoAnterior") = 0
          ' ATENCION: VER ESTE TEMA PORQUE SERIA LA INVERSA ENTRE CLIENTES Y PROVEEDORES
          ' ATENCION ATENCION: TODO INDICA QUE ES AL REVES ENTRE CLIENTES Y PROVEEDORES
          ' ATENCION ATENCION LOS CREDITOS RESTAN Y LOS DEBITOS SUMAN EN LOS SALDOS
          ' SOLUCION: DE ACUERDO LO OBSERVADO EN SOFT HUSKY Y EXELINF LOS MOVIMIENTOS SON COMO SE PROGRAMA ABAJO
          If FTbl("DeduccionCtaCte").ToString = "Credito" Then
            ' El dinero aumenta en cartera
            ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
            'FNTblRgt2("Credito") = Val(TexTotal.Text)
            'FNTblRgt2("SaldoPosterior") = -Val(TexTotal.Text)
            FNTblRgt2("Credito") = ValorRegistrar
            FNTblRgt2("SaldoPosterior") = -ValorRegistrar
          Else
            ' El dinero disminuye en cartera
            ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
            'FNTblRgt2("Debito") = Val(TexTotal.Text)
            'FNTblRgt2("SaldoPosterior") = Val(TexTotal.Text)
            FNTblRgt2("Debito") = ValorRegistrar
            FNTblRgt2("SaldoPosterior") = ValorRegistrar
          End If
        End If
        If Not CBool(Err.Number) Then
          ' nueva fila a la tabla
          TTblRgt2.Rows.Add(FNTblRgt2)
          BDTblRgt2.Update(TTblRgt2)
          TTblRgt2.AcceptChanges()
          If CBool(Err.Number) Then
            ' El registro no fue creado. Estamos en problemas
            ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
            MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Continuar = False
            ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
            ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
            'On Error GoTo 0
            'SubCancelarComprobanteProducto()
            'On Error Resume Next
          End If
        Else
          ' Hubo error en los datos de cuentas corrientes. Estamos en problemas
          ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
          MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
          Continuar = False
          ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
          ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
          'On Error GoTo 0
          'SubCancelarComprobanteProducto()
          'On Error Resume Next
        End If
      Else
        ' Hubo error. Estamos en problemas
        ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
        MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        Continuar = False
        ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
        ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
        'On Error GoTo 0
        'SubCancelarComprobanteProducto()
        'On Error Resume Next
      End If
    Else
      ' Hubo error. Estamos en problemas
      ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
      MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
      Continuar = False
      ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO
      ' ATENCION: ESTE SUB SALIO DE ICPPRODUCTO Y SE HIZO ESTA MODIFICACION
      'On Error GoTo 0
      'SubCancelarComprobanteProducto()
      'On Error Resume Next
    End If
    On Error GoTo 0
  End Sub

  Public Sub SubRegistrarCDCtaCteSinCP(ByVal FTbl As DataRow, ByVal ValorImporteTotal As Double, ByVal FechaCD As Date, ByRef Continuar As Boolean)
    On Error Resume Next
    ' Saber con quien es el movimiento en tal caso
    If FTbl("MovimientoConCartera").ToString = "Cliente" Then
      ' Con clientes
      ' base registro para cuenta corriente
      SubAbrirTblBDRgt2("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & GlbClienteProveedorBancoES & "' ORDER BY Fecha DESC, Hora DESC")
    ElseIf FTbl("MovimientoConCartera").ToString = "Proveedor" Then
      ' Con proveedores
      ' base registro para cuenta corriente
      SubAbrirTblBDRgt2("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & GlbClienteProveedorBancoES & "' ORDER BY Fecha DESC, Hora DESC")
    ElseIf FTbl("MovimientoConCartera").ToString = "Banco" Then
      ' Con bancos
      ' base registro para cuenta corriente
      SubAbrirTblBDRgt2("SELECT * FROM VCtaCteBanco WHERE NombreBanco = '" & GlbClienteProveedorBancoES & "' ORDER BY Fecha DESC, Hora DESC")
    End If
    ' Queda Entrada/Salida que no tiene registro
    ' Saber si hubo error
    If Not CBool(Err.Number) Then
      ' No hubo error
      ' Si no es Entrada/Salida, registrar el movimiento sabiendo el saldo anterior
      ' ATENCION: Puede ocurrir que sea el primer registro
      If Not FTbl("MovimientoConCartera").ToString = "Entrada/Salida" Then
        ' Registrar con saldo anterior
        ' ATENCION: SE COLOCA AQUI EL REGISTRO POSIBLE DE ERROR EN CTA CTE POR FLUJO DE IF, SINO PUEDE NO TOMAR DECLARACION
        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)
        Dim FNTblRgt2 As DataRow = TTblRgt2.NewRow()
        If FTbl("MovimientoConCartera").ToString = "Cliente" Then
          FNTblRgt2("NombreComprobanteDineroProducto") = GlbNombreComprobanteDinero
          FNTblRgt2("ConImputarComprobanteDineroProducto") = GlbConImputarComprobanteDinero
          FNTblRgt2("ImporteImputadoSIM") = 0
          FNTblRgt2("ReferenciaDineroProducto") = GlbReferenciaComprobanteDinero
          FNTblRgt2("LetraDineroProducto") = GlbLetraComprobanteDinero
          FNTblRgt2("PtoVtaComprobanteDineroProducto") = GlbPtoVtaComprobanteDinero
          FNTblRgt2("NumeroComprobanteDineroProducto") = GlbNumeroComprobanteDinero
          FNTblRgt2("NombreClienteDineroProducto") = GlbClienteProveedorBancoES
          ' Colocamos el mismo cliente en producto a imputar sin imputar
          FNTblRgt2("NombreClienteProductoImputar") = GlbClienteProveedorBancoES
          ' Como es sin adjudicar comprobante de producto, colocamos "Sin imputar" en nombre y SAD en referencia
          FNTblRgt2("NombreComprobanteProductoImputar") = SinImputar
          FNTblRgt2("ReferenciaImputar") = SIM
          FNTblRgt2("PtoVtaComprobanteImputar") = 0
          FNTblRgt2("NumeroComprobanteImputar") = 0
        ElseIf FTbl("MovimientoConCartera").ToString = "Proveedor" Then
          FNTblRgt2("NombreComprobanteDineroProducto") = GlbNombreComprobanteDinero
          FNTblRgt2("ConImputarComprobanteDineroProducto") = GlbConImputarComprobanteDinero
          FNTblRgt2("ImporteImputadoSIM") = 0
          FNTblRgt2("ReferenciaDineroProducto") = GlbReferenciaComprobanteDinero
          FNTblRgt2("LetraDineroProducto") = GlbLetraComprobanteDinero
          FNTblRgt2("PtoVtaComprobanteDineroProducto") = GlbPtoVtaComprobanteDinero
          FNTblRgt2("NumeroComprobanteDineroProducto") = GlbNumeroComprobanteDinero
          FNTblRgt2("NombreProveedorDineroProducto") = GlbClienteProveedorBancoES
          ' Colocamos el mismo proveedor en producto a imputar sin imputar
          FNTblRgt2("NombreProveedorProductoImputar") = GlbClienteProveedorBancoES
          ' Como es sin adjudicar comprobante de producto, colocamos "Sin imputar" en nombre y SAD en referencia
          FNTblRgt2("NombreComprobanteProductoImputar") = SinImputar
          FNTblRgt2("ReferenciaImputar") = SIM
          FNTblRgt2("PtoVtaComprobanteImputar") = 0
          FNTblRgt2("NumeroComprobanteImputar") = 0
        ElseIf FTbl("MovimientoConCartera").ToString = "Banco" Then
          FNTblRgt2("NombreComprobanteDinero") = GlbNombreComprobanteDinero
          FNTblRgt2("Referencia") = GlbReferenciaComprobanteDinero
          FNTblRgt2("Letra") = GlbLetraComprobanteDinero
          FNTblRgt2("PtoVtaComprobante") = GlbPtoVtaComprobanteDinero
          FNTblRgt2("NumeroComprobante") = GlbNumeroComprobanteDinero
          FNTblRgt2("NombreBanco") = GlbClienteProveedorBancoES
          ' Registrar en cta cte
          ' Si hay error, es porque no hay registros
          If Not CBool(Err.Number) Then
            FNTblRgt2("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString))
            If FTbl("OperacionEnCartera").ToString = "Resta" Then
              ' El dinero aumenta en cartera
              FNTblRgt2("Credito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString)) + ValorImporteTotal
            Else
              ' El dinero disminuye en cartera
              FNTblRgt2("Debito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString)) - ValorImporteTotal
            End If
          Else
            Err.Clear()
            ' Hay error, no hay saldo anterior
            ' Registrar con saldo anterior cero
            FNTblRgt2("SaldoAnterior") = 0
            If FTbl("OperacionEnCartera").ToString = "Resta" Then
              ' El dinero aumenta en cartera
              FNTblRgt2("Credito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = ValorImporteTotal
            Else
              ' El dinero disminuye en cartera
              FNTblRgt2("Debito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = -ValorImporteTotal
            End If
          End If
        End If
        ' Colocamos fecha
        FNTblRgt2("Fecha") = FechaCD
        FNTblRgt2("Hora") = CDate(Now.ToString("HH:mm:ss"))
        ' registrar en cta cte en caso de clientes o proveedores
        If FTbl("MovimientoConCartera").ToString = "Cliente" Or FTbl("MovimientoConCartera").ToString = "Proveedor" Then
          ' Si hay error, es porque no hay registros
          If Not CBool(Err.Number) Then
            FNTblRgt2("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString))
            ' ATENCION: VER ESTE TEMA PORQUE SERIA LA INVERSA ENTRE CLIENTES Y PROVEEDORES
            ' ATENCION ATENCION: TODO INDICA QUE ES AL REVES ENTRE CLIENTES Y PROVEEDORES
            ' ATENCION ATENCION LOS CREDITOS RESTAN Y LOS DEBITOS SUMAN EN LOS SALDOS
            ' SOLUCION: DE ACUERDO LO OBSERVADO EN SOFT HUSKY Y EXELINF LOS MOVIMIENTOS SON COMO SE PROGRAMA ABAJO
            If FTbl("OperacionEnCartera").ToString = "Suma" Then
              ' El dinero aumenta en cartera
              FNTblRgt2("Credito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString)) - ValorImporteTotal
            Else
              ' El dinero disminuye en cartera
              FNTblRgt2("Debito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("SaldoPosterior").ToString)) + ValorImporteTotal
            End If
          Else
            Err.Clear()
            ' Hay error, no hay saldo anterior
            ' Registrar con saldo anterior cero
            FNTblRgt2("SaldoAnterior") = 0
            ' ATENCION: VER ESTE TEMA PORQUE SERIA LA INVERSA ENTRE CLIENTES Y PROVEEDORES
            ' ATENCION ATENCION: TODO INDICA QUE ES AL REVES ENTRE CLIENTES Y PROVEEDORES
            ' ATENCION ATENCION LOS CREDITOS RESTAN Y LOS DEBITOS SUMAN EN LOS SALDOS
            ' SOLUCION: DE ACUERDO LO OBSERVADO EN SOFT HUSKY Y EXELINF LOS MOVIMIENTOS SON COMO SE PROGRAMA ABAJO
            If FTbl("OperacionEnCartera").ToString = "Suma" Then
              ' El dinero aumenta en cartera
              FNTblRgt2("Credito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = -ValorImporteTotal
            Else
              ' El dinero disminuye en cartera
              FNTblRgt2("Debito") = ValorImporteTotal
              FNTblRgt2("SaldoPosterior") = ValorImporteTotal
            End If
          End If
        End If
        If Not CBool(Err.Number) Then
          ' nueva fila a la tabla
          TTblRgt2.Rows.Add(FNTblRgt2)
          BDTblRgt2.Update(TTblRgt2)
          TTblRgt2.AcceptChanges()
          If CBool(Err.Number) Then
            ' El registro no fue creado. Estamos en problemas
            MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
            ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
            Continuar = False
          End If
        Else
          ' Hubo error en los datos de cuentas corrientes. Estamos en problemas
          MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
          ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
          ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
          Continuar = False
        End If
      End If
    Else
      ' Hubo error. Estamos en problemas
      ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
      MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
      ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
      Continuar = False
    End If
    On Error GoTo 0
  End Sub

  Public Sub SubCompensacionSaldoCliente()
    Dim Fecha As DateTime = Now
    Dim Hora As Date
    Dim CicloCPTotalAPagar As Int32
    Dim CicloSIM As Int32
    'Dim CicloAImputar As Int32
    Dim NumeracionPtoVta As Long
    Dim NumeracionNumero As Long
    Dim ImporteCredito As Double
    Dim ImporteAPagar As Double
    Dim ImporteCompensacion As Double
    Dim ImporteImputadoSIM As Double
    Dim Continuar As Boolean = True
    Try
      ' Aquellos comprobantes de dinero o producto que son con imputación, y han tenido cta cte a cuenta
      ' realizar la compensación con aquellos comprobantes de producto sin imputación.
      ' Puede ser una factura cliente de un recibo, o una factura proveedor de una orden de pago
      ' También puede ser una factura de una nota de crédito o débito
      ' Es sobre clientes y proveedores: Este Sub es sobre clientes

      ' Primero clientes
      ' Tomar créditos en cta cte sin imputar(Recibos y nota de crédito)"ConImputar", con débitos a pagar(Facturas)"SinImputar". Se le resta a factura
      ' Tomar débitos en cta cte sin imputar(Nota de débito)"ConImputar", con débitos a pagar(Factura)"SinImputar". Se le suma a factura

      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Stop()

      ' Empezamos con recibos y nota de créditos(Créditos) y Facturas(Debitos)

      '' Activación error
      'On Error Resume Next

      ' ATENCION: EL MOUSE SE DEBE ACTIVAR DESDE MENU PORQUE AQUI NO HAY VENTANA

      ' Abrimos tabla CD para en, tal caso, generar el CD por el sistema
      SubAbrirTblBDRgt3("SELECT * FROM VComprobanteDinero")

      ' Obtener aquellos CP que son imputados por otros CP y CD ordenados por cliente
      ' Son aquellos que son configurados como no son imputables
      ' Deben tener saldo a pagar y ser débitos(Facturas de clientes)
      SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProducto WHERE ConImputarProducto = False AND DeduccionCtaCte = 'Debito' AND ConfiguracionDeduccion = 'Cliente' AND TotalAPagar > 0 ORDER BY ClienteProveedor, Fecha, PtoVtaComprobante, NumeroComprobante")

      ' ATENCION: SI TOMA TOTALAPAGAR QUEDA UN SALDO DEL SIM SIN IMPUTAR Y EN REALIDAD SE PASA AL SIGUIENTE REGISTRO
      '           NO TIENE QUE SER CON UN FOR SIM SINO DO LOOP: HECHO

      CicloCPTotalAPagar = 0
      ' Si la condición no se cumple, es porque no hay comprobantes para imputar, o se llegó al final de la SQL
      Do While CicloCPTotalAPagar <= TTblRgt2.Rows.Count - 1

        ' ATENCION: SI HAY ERROR EN TABLA NO SALE DE DO LOOP
        '           SALIR DEL LOOP EN CASO DE ERROR
        ' ATENCION: NO OCURRE SI LA TABLA TIENE ERROR CON "TRY"
        'If CBool(Err.Number) Then
        'MessageBox.Show(CmtNoBaseDatos & Err.Description, _
        '                CmtTituloMensaje, _
        '                MessageBoxButtons.OK, MessageBoxIcon.Error)
        'Continuar = False
        'Exit Do
        'End If

        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloCPTotalAPagar)

        ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son crédito(Recibos, Nota crédito), del mismo cliente
        ' ATENCION: FALTA COLOCAR LA CONDICION DE QUE FUE USADO PARA COMPENSAR, CREAR LA NUEVA VARIABLE: HECHO
        SubAbrirTblBDRgt("SELECT * FROM VCtaCteCliente WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Credito > 0 AND NombreClienteDineroProducto = '" & FTblRgt2("ClienteProveedor").ToString & "' AND Credito > ImporteImputadoSIM ORDER BY Fecha, Hora")

        ' Abrimos tabla de cta cte del cliente para saber último saldo
        SubAbrirTblBDRgt4("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & FTblRgt2("ClienteProveedor").ToString & "' ORDER BY Fecha DESC, Hora DESC")
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)

        ' Tomamos el posible SIM para imputar
        If TTblRgt.Rows.Count <> 0 Then
          Dim FTblRgt As DataRow = TTblRgt.Rows(0)

          ' Verificamos si hay SIM para imputar

          'If Not CBool(Err.Number) Then
          ' Tenemos un comprobante a descontar y una imputacion crédito sin imputar
          ' Compensar saldos

          ' Hay que definir el importe del movimiento:
          ' ATENCION: EN CREDITO VA LA DIFERENCIA DE IMPUTADO Y NO IMPUTADO
          ImporteCredito = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Credito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString))
          ImporteImputadoSIM = Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString))
          ImporteAPagar = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("TotalAPagar").ToString))
          ' Saber cual de los dos es menor, y tomar ese
          If ImporteAPagar >= ImporteCredito Then
            ' Es menor Crédito
            ImporteCompensacion = ImporteCredito
          Else
            ' Es menor TotalAPagar
            ImporteCompensacion = ImporteAPagar
          End If

          ' Generar el comprobante de dinero
          Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
          FNTblRgt3("NombreComprobanteDinero") = CmtCDCompensacion
          FNTblRgt3("ClienteProveedorBancoES") = FTblRgt("NombreClienteDineroProducto").ToString
          'On Error GoTo 0
          NumeracionPtoVta = CLng(FnNumeroTexPuntoVenta(CmtCDCompensacion, CD))
          NumeracionNumero = CLng(FnNumeroTexNumero(CmtCDCompensacion, CD))
          'On Error Resume Next
          FNTblRgt3("PtoVtaComprobante") = NumeracionPtoVta
          FNTblRgt3("NumeroComprobante") = NumeracionNumero
          FNTblRgt3("MovimientoConCartera") = "No corresponde"
          FNTblRgt3("Fecha") = Fecha.ToString("d")
          FNTblRgt3("Letra") = X
          FNTblRgt3("Referencia") = COM
          FNTblRgt3("ConRecepciónValores") = False
          FNTblRgt3("ConCalculoPromedio") = False
          FNTblRgt3("ConImputarProducto") = False
          FNTblRgt3("OperacionEnCartera") = "Ninguna"
          FNTblRgt3("ConfiguracionImpresion") = "No imprime"
          FNTblRgt3("ConPrevisualizar") = False
          FNTblRgt3("Copias") = 0
          FNTblRgt3("ImporteTotal") = ImporteCompensacion
          FNTblRgt3("Usuario") = "Admin"

          'If Not CBool(Err.Number) Then

          ' nueva fila a la tabla
          TTblRgt3.Rows.Add(FNTblRgt3)
          BDTblRgt3.Update(TTblRgt3)
          TTblRgt3.AcceptChanges()

          'If CBool(Err.Number) Then
          '' El registro no fue creado
          'MessageBox.Show(CmtNoCreado & Err.Description, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Error)
          'Continuar = False
          'Exit Do
          'Else

          ' El registro del comprobate de dinero fue creado
          ' ATENCION: Sumar un número al CD
          'On Error GoTo 0
          SubIncrementarNumeracionCD(CmtCDCompensacion, Continuar)
          'On Error Resume Next

          ' Verificar que en manejo de numeracion no hubo error
          If Continuar Then

            ' Generar el movimiento en cuenta corriente
            ' ATENCION: LOS MOVIMIENTROS EN CUENTA CORRIENTE SON DOS UNO QUE RESTA Y OTRO QUE SUMA
            Dim FNTblRgt As DataRow = TTblRgt.NewRow()
            FNTblRgt("NombreComprobanteDineroProducto") = CmtCDCompensacion
            FNTblRgt("ConImputarComprobanteDineroProducto") = False
            FNTblRgt("ReferenciaDineroProducto") = COM
            FNTblRgt("LetraDineroProducto") = X
            FNTblRgt("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
            FNTblRgt("NumeroComprobanteDineroProducto") = NumeracionNumero
            ' Comprobante a imputar
            FNTblRgt("NombreComprobanteProductoImputar") = FTblRgt2("NombreComprobanteProducto").ToString
            FNTblRgt("ReferenciaImputar") = FTblRgt2("Referencia").ToString
            FNTblRgt("PtoVtaComprobanteImputar") = FTblRgt2("PtoVtaComprobante").ToString
            FNTblRgt("NumeroComprobanteImputar") = FTblRgt2("NumeroComprobante").ToString
            FNTblRgt("NombreClienteDineroProducto") = FTblRgt("NombreClienteDineroProducto").ToString
            ' Colocamos el mismo cliente en producto a imputar sin imputar
            FNTblRgt("NombreClienteProductoImputar") = FTblRgt("NombreClienteDineroProducto").ToString
            ' Colocamos fecha
            FNTblRgt("Fecha") = Fecha.ToString("d")
            FNTblRgt("Hora") = CDate(Now.ToString("HH:mm:ss"))
            Hora = CDate(Now.ToString("HH:mm:ss"))
            ' Si se llegó aquí es porque hay registros en cta cte
            ' No verificar si hay registros por movimiento saldo
            FNTblRgt("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))
            ' El dinero aumenta en cartera
            FNTblRgt("Credito") = ImporteCompensacion
            FNTblRgt("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion

            '' Saber si hubo error
            'If Not CBool(Err.Number) Then

            ' nueva fila a la tabla
            TTblRgt.Rows.Add(FNTblRgt)
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()

            'If CBool(Err.Number) Then
            '' El registro no fue creado. Estamos en problemas
            '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
            '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
            'GlbCancelar = True
            'MessageBox.Show(CmtFalloCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' Fue con éxito
            ' Realizar segunda imputacíon
            ' ATENCION: HABRIA DUPLICADO DE CLAVE PRIMARIA: ARREGLADO
            '           UN COMPROBANTE ES REFERENCIA COM Y NUMERO 0-0
            Dim FNTblRgtB As DataRow = TTblRgt.NewRow()
            FNTblRgtB("NombreComprobanteDineroProducto") = CmtCDCompensacion
            FNTblRgtB("ConImputarComprobanteDineroProducto") = False
            FNTblRgtB("ReferenciaDineroProducto") = COM
            FNTblRgtB("LetraDineroProducto") = X
            FNTblRgtB("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
            FNTblRgtB("NumeroComprobanteDineroProducto") = NumeracionNumero
            ' Comprobante a imputar
            FNTblRgtB("NombreComprobanteProductoImputar") = FTblRgt("NombreComprobanteDineroProducto").ToString
            FNTblRgtB("ReferenciaImputar") = FTblRgt("ReferenciaDineroProducto").ToString
            FNTblRgtB("PtoVtaComprobanteImputar") = FTblRgt("PtoVtaComprobanteDineroProducto").ToString
            FNTblRgtB("NumeroComprobanteImputar") = FTblRgt("NumeroComprobanteDineroProducto").ToString
            FNTblRgtB("NombreClienteDineroProducto") = FTblRgt("NombreClienteDineroProducto").ToString
            ' Colocamos el mismo cliente en producto a imputar sin imputar
            FNTblRgtB("NombreClienteProductoImputar") = FTblRgt("NombreClienteDineroProducto").ToString
            ' Colocamos fecha
            FNTblRgtB("Fecha") = Fecha.ToString("d")
            ' ATENCION: TIENE QUE HABER AL MENOS UNA DIFERENCIA DE UN SEGUNDO PARA QUE TODO FUNCIONE: HECHO
            ' ATENCION: VER QUE NO SEA DEMACIADO TIEMPO PARA EL SIGUIENTE CICLO
            ' ATENCION: NO FUNCIONA PORQUE SE SUPERPONE CON SIGUIENTE PROCESO: HACER UN LOOP
            Do While Hora = CDate(Now.ToString("HH:mm:ss"))
            Loop
            FNTblRgtB("Hora") = CDate(Now.ToString("HH:mm:ss"))
            ' Si se llegó aquí es porque hay registros en cta cte
            ' No verificar si hay registros
            FNTblRgtB("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion
            ' El dinero disminuye en cartera
            FNTblRgtB("Debito") = ImporteCompensacion
            FNTblRgtB("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))

            'If Not CBool(Err.Number) Then

            ' nueva fila a la tabla
            TTblRgt.Rows.Add(FNTblRgtB)
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()

            'If CBool(Err.Number) Then
            '' El registro no fue creado. Estamos en problemas
            '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
            '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
            'MessageBox.Show(CmtFalloCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' con éxito
            ' Sumar en SIM
            FTblRgt("ImporteImputadoSIM") = ImporteImputadoSIM + ImporteCompensacion
            ' Restar de TotalAPagar
            FTblRgt2("TotalAPagar") = ImporteAPagar - ImporteCompensacion

            'If CBool(Err.Number) Then
            'MessageBox.Show(CmtErrorDato & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' datos a base
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()
            ' datos a base
            BDTblRgt2.Update(TTblRgt2)
            TTblRgt2.AcceptChanges()

            'If CBool(Err.Number) Then
            '' Hubo error
            'MessageBox.Show(CmtNoCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' No hubo error
            ' Proceso finalizado
            ' Verificar que total se usó y pasar de registro en tal caso
            ' Si se usó TotalAPagar, pasar de registro
            If ImporteCompensacion = ImporteAPagar Then
              ' TotalAPagar es el menor
              ' TotalAPagar quedó en cero
              CicloCPTotalAPagar += 1

              'Else
              ' El crédito es el menor
              ' El crédito quedo igualado
              ' Se usó el total del crédito del SIM
              ' En TotalAPagar se descontó el crédito
              ' Volver a hacer el proceso, con el SIM sumado, el cual no va a ser incluido en nueva consulta SQL
            End If

            'End If
            'End If
            'End If
            'End If
            'End If
            'End If

          Else
            '' Hubo error en increementar numeración
            ' El mensaje se emitió antes
            ' El Continuar ya está en False
            ' Salir de Loop
            Exit Do
          End If
          'End If

          'Else
          '' Hubo error en los datos del CD de sistema
          'MessageBox.Show(CmtErrorDato & Err.Description, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Error)
          'Continuar = False
          '' Salir del Loop
          'Exit Do
          'End If

        Else

          '' Si hubo error, es porque no hay SIM para imputar de ese cliente
          'Err.Clear()

          ' al siguiente cliente que tenga TotalAPagar
          ' Sumar registros hasta cambiar de cliente
          Do
            CicloCPTotalAPagar += 1
            ' Verificar si se llega al final, en ta lcaso salir
            If CicloCPTotalAPagar > TTblRgt2.Rows.Count - 1 Then Exit Do
            Dim FTblRgt2CambioCliente As DataRow = TTblRgt2.Rows(CicloCPTotalAPagar)
            ' Si se cambió de cliente, salir
            If FTblRgt2CambioCliente("ClienteProveedor").ToString <> FTblRgt2("ClienteProveedor").ToString Then Exit Do
          Loop
          ' ATENCION: Si se salio de Loop por fin de registros, tambien salir de este
          '           Cuando llegue al Do va a salir
        End If
      Loop

      ' Continuar en caso de no haber error en compensación anterior
      If Continuar Then
        ' No hubo error se sigue
        ' Tomar debitos en cta cte sin imputar(Nota de débito)"ConImputar", con debitos a pagar(Factura)"SinImputar". Se le suma a factura

        ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son débito(Nota de débito) ordenado por cliente
        ' ATENCION: FALTA COLOCAR LA CONDICION DE QUE FUE USADO PARA COMPENSAR, CREAR LA NUEVA VARIABLE: HECHO
        SubAbrirTblBDRgt("SELECT * FROM VCtaCteCliente WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Debito > 0 AND Debito > ImporteImputadoSIM ORDER BY NombreClienteDineroProducto, Fecha, Hora")

        CicloSIM = 0
        ' Si la condición no se cumple, es porque no hay comprobantes para imputar, o se llegó al final de la SQL
        Do While CicloSIM <= TTblRgt.Rows.Count - 1

          ' ATENCION: SI HAY ERROR EN TABLA NO SALE DE DO LOOP
          '           SALIR DEL LOOP EN CASO DE ERROR
          ' ATENCION: NO OCURRE SI LA TABLA TIENE ERROR CON "TRY"
          'If CBool(Err.Number) Then
          'MessageBox.Show(CmtNoBaseDatos & Err.Description, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Error)
          'Exit Do
          'End If
          Dim FTblRgt As DataRow = TTblRgt.Rows(CicloSIM)

          ' Obtener aquellos CP que son imputados por otros CP y CD ordenados para el cliente activo
          ' Son aquellos que son configurados como no son imputables
          ' Deben ser débitos(Facturas) y deben tener saldo a pagar
          ' ATENCION: COLOQUE EL IMPORTE A PAGAR PARA NO TRAER LA PRIMERA FACTURA DE LA HISTORIA: ERROR
          '           SE DEBE HACER UN ORDEN DESCENDDENTE, Y TOMAR LA MAS RECIENTE: HECHO
          SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProducto WHERE ConImputarProducto = False AND DeduccionCtaCte = 'Debito' AND ConfiguracionDeduccion = 'Cliente' AND ClienteProveedor = '" & FTblRgt("NombreClienteDineroProducto").ToString & "' ORDER BY Fecha DESC, PtoVtaComprobante DESC, NumeroComprobante DESC")

          ' Abrimos tabla de cta cte del cliente para saber último saldo
          SubAbrirTblBDRgt4("SELECT * FROM VCtaCteCliente WHERE NombreClienteDineroProducto = '" & FTblRgt("NombreClienteDineroProducto").ToString & "' ORDER BY Fecha DESC, Hora DESC")
          Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)

          ' Tomamos el posible CP para imputar
          If TTblRgt2.Rows.Count <> 0 Then
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)

            ' Verificamos si hay CP para imputar

            'If Not CBool(Err.Number) Then
            ' Tenemos un comprobante a imputar y una imputacion débito sin imputar
            ' Compensar saldos

            ' Hay que definir el importe del movimiento:
            ' ATENCION: EN DEBITO VA LA DIFERENCIA DE IMPUTADO Y NO IMPUTADO DEL REGISTRO
            ImporteCompensacion = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Debito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString))

            ' Generar el comprobante de dinero
            Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
            FNTblRgt3("NombreComprobanteDinero") = CmtCDCompensacion
            FNTblRgt3("ClienteProveedorBancoES") = FTblRgt("NombreClienteDineroProducto").ToString
            'On Error GoTo 0
            NumeracionPtoVta = CLng(FnNumeroTexPuntoVenta(CmtCDCompensacion, CD))
            NumeracionNumero = CLng(FnNumeroTexNumero(CmtCDCompensacion, CD))
            'On Error Resume Next
            FNTblRgt3("PtoVtaComprobante") = NumeracionPtoVta
            FNTblRgt3("NumeroComprobante") = NumeracionNumero
            FNTblRgt3("MovimientoConCartera") = "No corresponde"
            FNTblRgt3("Fecha") = Fecha.ToString("d")
            FNTblRgt3("Letra") = X
            FNTblRgt3("Referencia") = COM
            FNTblRgt3("ConRecepciónValores") = False
            FNTblRgt3("ConCalculoPromedio") = False
            FNTblRgt3("ConImputarProducto") = False
            FNTblRgt3("OperacionEnCartera") = "Ninguna"
            FNTblRgt3("ConfiguracionImpresion") = "No imprime"
            FNTblRgt3("ConPrevisualizar") = False
            FNTblRgt3("Copias") = 0
            FNTblRgt3("ImporteTotal") = ImporteCompensacion
            FNTblRgt3("Usuario") = "Admin"

            'If Not CBool(Err.Number) Then

            ' nueva fila a la tabla
            TTblRgt3.Rows.Add(FNTblRgt3)
            BDTblRgt3.Update(TTblRgt3)
            TTblRgt3.AcceptChanges()

            'If CBool(Err.Number) Then
            '' El registro no fue creado
            'MessageBox.Show(CmtNoCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' El registro del comprobate de dinero fue creado
            ' ATENCION: Sumar un número al CD
            'On Error GoTo 0
            SubIncrementarNumeracionCD(CmtCDCompensacion, Continuar)
            'On Error Resume Next
            ' Verificar que en manejo de numeracion no hubo error
            If Continuar Then
              ' Generar el movimiento en cuenta corriente
              ' ATENCION: LOS MOVIMIENTROS EN CUENTA CORRIENTE SON DOS UNO QUE RESTA Y OTRO QUE SUMA
              Dim FNTblRgt4 As DataRow = TTblRgt4.NewRow()
              FNTblRgt4("NombreComprobanteDineroProducto") = CmtCDCompensacion
              FNTblRgt4("ConImputarComprobanteDineroProducto") = False
              FNTblRgt4("ReferenciaDineroProducto") = COM
              FNTblRgt4("LetraDineroProducto") = X
              FNTblRgt4("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
              FNTblRgt4("NumeroComprobanteDineroProducto") = NumeracionNumero
              ' Comprobante a imputar
              FNTblRgt4("NombreComprobanteProductoImputar") = FTblRgt2("NombreComprobanteProducto").ToString
              FNTblRgt4("ReferenciaImputar") = FTblRgt2("Referencia").ToString
              FNTblRgt4("PtoVtaComprobanteImputar") = FTblRgt2("PtoVtaComprobante").ToString
              FNTblRgt4("NumeroComprobanteImputar") = FTblRgt2("NumeroComprobante").ToString
              FNTblRgt4("NombreClienteDineroProducto") = FTblRgt("NombreClienteDineroProducto").ToString
              ' Colocamos el mismo cliente en producto a imputar sin imputar
              FNTblRgt4("NombreClienteProductoImputar") = FTblRgt("NombreClienteDineroProducto").ToString
              ' Colocamos fecha
              FNTblRgt4("Fecha") = Fecha.ToString("d")
              FNTblRgt4("Hora") = CDate(Now.ToString("HH:mm:ss"))
              Hora = CDate(Now.ToString("HH:mm:ss"))
              ' Si se llegó aquí es porque hay registros en cta cte
              ' No verificar si hay registros por movimiento saldo
              FNTblRgt4("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))
              ' El dinero aumenta en cartera
              FNTblRgt4("Credito") = ImporteCompensacion
              FNTblRgt4("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion

              '' Saber si hubo error
              'If Not CBool(Err.Number) Then

              ' nueva fila a la tabla
              TTblRgt4.Rows.Add(FNTblRgt4)
              BDTblRgt4.Update(TTblRgt4)
              TTblRgt4.AcceptChanges()

              'If CBool(Err.Number) Then
              '' El registro no fue creado. Estamos en problemas
              '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
              '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
              'GlbCancelar = True
              'MessageBox.Show(CmtFalloCreado & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' con éxito
              ' Realizar segunda imputacíon
              ' ATENCION: HABRIA DUPLICADO DE CLAVE PRIMARIA: ARREGLADO
              '           UN COMPROBANTE ES REFERENCIA COM Y NUMERO 0-0
              Dim FNTblRgt4B As DataRow = TTblRgt4.NewRow()
              FNTblRgt4B("NombreComprobanteDineroProducto") = CmtCDCompensacion
              FNTblRgt4B("ConImputarComprobanteDineroProducto") = False
              FNTblRgt4B("ReferenciaDineroProducto") = COM
              FNTblRgt4B("LetraDineroProducto") = X
              FNTblRgt4B("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
              FNTblRgt4B("NumeroComprobanteDineroProducto") = NumeracionNumero
              ' Comprobante a imputar
              FNTblRgt4B("NombreComprobanteProductoImputar") = FTblRgt("NombreComprobanteDineroProducto").ToString
              FNTblRgt4B("ReferenciaImputar") = FTblRgt("ReferenciaDineroProducto").ToString
              FNTblRgt4B("PtoVtaComprobanteImputar") = FTblRgt("PtoVtaComprobanteDineroProducto").ToString
              FNTblRgt4B("NumeroComprobanteImputar") = FTblRgt("NumeroComprobanteDineroProducto").ToString
              FNTblRgt4B("NombreClienteDineroProducto") = FTblRgt("NombreClienteDineroProducto").ToString
              ' Colocamos el mismo cliente en producto a imputar sin imputar
              FNTblRgt4B("NombreClienteProductoImputar") = FTblRgt("NombreClienteDineroProducto").ToString
              ' Colocamos fecha
              FNTblRgt4B("Fecha") = Fecha.ToString("d")
              ' ATENCION: TIENE QUE HABER AL MENOS UNA DIFERENCIA DE UN SEGUNDO PARA QUE TODO FUNCIONE: HECHO
              ' ATENCION: VER QUE NO SEA DEMACIADO TIEMPO PARA EL SIGUIENTE CICLO
              ' ATENCION: NO FUNCIONA PORQUE SE SUPERPONE CON SIGUIENTE PROCESO: HACER UN LOOP
              Do While Hora = CDate(Now.ToString("HH:mm:ss"))
              Loop
              FNTblRgt4B("Hora") = CDate(Now.ToString("HH:mm:ss"))
              ' Si se llegó aquí es porque hay registros en cta cte
              ' No verificar si hay registros
              FNTblRgt4B("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion
              ' El dinero disminuye en cartera
              FNTblRgt4B("Debito") = ImporteCompensacion
              FNTblRgt4B("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))
              'If Not CBool(Err.Number) Then
              ' nueva fila a la tabla
              TTblRgt4.Rows.Add(FNTblRgt4B)
              BDTblRgt4.Update(TTblRgt4)
              TTblRgt4.AcceptChanges()

              'If CBool(Err.Number) Then
              '' El registro no fue creado. Estamos en problemas
              '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
              '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
              'MessageBox.Show(CmtFalloCreado & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' Fue con éxito
              ' ATENCION: SON LOS DOS DEBITO POR LO TANTO SE SUMAN
              '           LA FACTURA QUEDA CON UN TOTAL MAYOR, Y ES PORQUE SE LE SUMA UNA NOTA DE DEBITO, QUE NO APARECE EN DEUDORES
              ' Sumar en SIM
              FTblRgt("ImporteImputadoSIM") = Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString)) + ImporteCompensacion
              ' Sumar de TotalAPagar
              FTblRgt2("TotalAPagar") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("TotalAPagar").ToString)) + ImporteCompensacion

              'If CBool(Err.Number) Then
              'MessageBox.Show(CmtErrorDato & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' datos a base
              BDTblRgt.Update(TTblRgt)
              TTblRgt.AcceptChanges()
              ' datos a base
              BDTblRgt2.Update(TTblRgt2)
              TTblRgt2.AcceptChanges()

              'If CBool(Err.Number) Then
              '' Hubo error
              'MessageBox.Show(CmtNoCreado & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' No hubo error
              ' Proceso finalizado
              ' Se imputo el SIM en su totalidad, pasar al siguiente
              CicloSIM += 1

              'End If
              'End If

              'End If
              'End If
              'End If
              'End If

            Else
              ' Hubo error en increementar numeración
              ' El mensaje se emitió antes
              ' El Continuar ya está en False
              ' Salir de Loop
              Exit Do
            End If
            'End If

            'Else
            '' Hubo error en los datos del CD de sistema
            'MessageBox.Show(CmtErrorDato & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            '' Salir del Loop
            'Exit Do
            'End If

          Else
            '' Si hubo error, es porque no hay CP para imputar de ese cliente
            'Err.Clear()
            '' al siguiente cliente de cta cte SIM y verificar que tenga CP
            '' Sumar registros hasta cambiar de cliente

            Do
              CicloSIM += 1
              ' Verificar si se llega al final, en ta lcaso salir
              If CicloSIM > TTblRgt2.Rows.Count - 1 Then Exit Do
              Dim FTblRgtCambioCliente As DataRow = TTblRgt.Rows(CicloSIM)
              ' Si se cambió de cliente, salir
              If FTblRgtCambioCliente("NombreClienteDineroProducto").ToString <> FTblRgt("NombreClienteDineroProducto").ToString Then Exit Do
            Loop
            ' ATENCION: Si se salio de Loop por fin de registros, tambien salir de este
            '           Cuando llegue al Do va a salir
          End If
        Loop
      End If
      If VentaTec.TmrBloqueo.Enabled Then VentaTec.TmrBloqueo.Start()
      '' Desactivamos error
      'On Error GoTo 0
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Continuar = False
      GlbCancelar = True
    End Try
  End Sub

  Public Sub SubCompensacionSaldoProveedor()
    Dim Fecha As DateTime = Now
    Dim Hora As Date
    Dim CicloCPTotalAPagar As Int32
    Dim CicloSIM As Int32
    Dim NumeracionPtoVta As Long
    Dim NumeracionNumero As Long
    Dim ImporteDebito As Double
    Dim ImporteImputadoSIM As Double
    Dim ImporteAPagar As Double
    Dim ImporteCompensacion As Double
    Dim Continuar As Boolean = True
    Try
      ' Aquellos comprobantes de dinero o producto que son con imputación, y han tenido cta cte a cuenta
      ' realizar la compensación con aquellos comprobantes de producto sin imputación propia, que pueden ser imputados.
      ' Puede ser una factura cliente de un recibo, o una factura proveedor de una orden de pago
      ' También puede ser una factura de una nota de crédito o débito
      ' Es sobre clientes y proveedores: Este Sub es sobre proveedores

      ' Tomar débitos en cta cte sin imputar(Ordenes de pago y nota de crédito)"ConImputar", con créditos a pagar por usuario VentaTec(Facturas de proveedores)"SinImputar". Se le resta a factura
      ' Tomar créditos en cta cte sin imputar(Nota de débito)"ConImputar", con créditos a pagar por usuario VentaTec(Factura de proveedores)"SinImputar". Se le suma a factura ya que son los dos crédito

      ' Empezamos con ordenes de pago a proveedotes y nota de créditos(Débitos) y Facturas(Créditos)

      ' Activación error
      'On Error Resume Next

      ' ATENCION: EL MOUSE SE DEBE ACTIVAR DESDE MENU PORQUE AQUI NO HAY VENTANA

      ' Abrimos tabla CD para en, tal caso, generar el CD por el sistema
      SubAbrirTblBDRgt3("SELECT * FROM VComprobanteDinero")

      ' Obtener aquellos CP que son imputados por otros CP y CD ordenados por proveedor
      ' Son aquellos que son configurados como no son imputables
      ' Deben tener saldo a pagar y ser créditos(Facturas de proveedores)
      SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProducto WHERE ConImputarProducto = False AND DeduccionCtaCte = 'Credito' AND ConfiguracionDeduccion = 'Proveedor' AND TotalAPagar > 0 ORDER BY ClienteProveedor, Fecha, PtoVtaComprobante, NumeroComprobante")

      CicloCPTotalAPagar = 0
      ' Si la condición no se cumple, es porque no hay comprobantes para imputar, o se llegó al final de la SQL
      Do While CicloCPTotalAPagar <= TTblRgt2.Rows.Count - 1

        ' ATENCION: SI HAY ERROR EN TABLA NO SALE DE DO LOOP
        '           SALIR DEL LOOP EN CASO DE ERROR
        ' ATENCION: NO OCURRE SI LA TABLA TIENE ERROR CON "TRY"
        'If CBool(Err.Number) Then
        'MessageBox.Show(CmtNoBaseDatos & Err.Description, _
        '                CmtTituloMensaje, _
        '                MessageBoxButtons.OK, MessageBoxIcon.Error)
        'Exit Do
        'Continuar = False
        'End If

        Dim FTblRgt2 As DataRow = TTblRgt2.Rows(CicloCPTotalAPagar)

        ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son débito(Orden de pago, Nota crédito), del mismo proveedor
        ' ATENCION: FALTA COLOCAR LA CONDICION DE QUE FUE USADO PARA COMPENSAR, CREAR LA NUEVA VARIABLE: HECHO
        SubAbrirTblBDRgt("SELECT * FROM VCtaCteProveedor WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Debito > 0 AND NombreProveedorDineroProducto = '" & FTblRgt2("ClienteProveedor").ToString & "' AND Debito > ImporteImputadoSIM ORDER BY Fecha, Hora")

        ' Abrimos tabla de cta cte del proveedor para saber último saldo
        SubAbrirTblBDRgt4("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & FTblRgt2("ClienteProveedor").ToString & "' ORDER BY Fecha DESC, Hora DESC")
        Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)

        ' Tomamos el posible SIM para imputar
        If TTblRgt.Rows.Count <> 0 Then
          Dim FTblRgt As DataRow = TTblRgt.Rows(0)

          ' Verificamos si hay SIM para imputar

          'If Not CBool(Err.Number) Then
          ' Tenemos un comprobante a descontar, que debe pagar el usuario VentaTec, y una imputacion débito sin imputar
          ' Compensar saldos

          ' Hay que definir el importe del movimiento:
          ' ATENCION: EN CREDITO VA LA DIFERENCIA DE IMPUTADO Y NO IMPUTADO
          ImporteDebito = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Debito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString))
          ImporteImputadoSIM = Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString))
          ImporteAPagar = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("TotalAPagar").ToString))
          ' Saber cual de los dos es menor, y tomar ese
          If ImporteAPagar >= ImporteDebito Then
            ' Es menor Crédito
            ImporteCompensacion = ImporteDebito
          Else
            ' Es menor TotalAPagar
            ImporteCompensacion = ImporteAPagar
          End If

          ' Generar el comprobante de dinero
          Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
          FNTblRgt3("NombreComprobanteDinero") = CmtCDCompensacion
          FNTblRgt3("ClienteProveedorBancoES") = FTblRgt("NombreProveedorDineroProducto").ToString
          'On Error GoTo 0
          NumeracionPtoVta = CLng(FnNumeroTexPuntoVenta(CmtCDCompensacion, CD))
          NumeracionNumero = CLng(FnNumeroTexNumero(CmtCDCompensacion, CD))
          'On Error Resume Next
          FNTblRgt3("PtoVtaComprobante") = NumeracionPtoVta
          FNTblRgt3("NumeroComprobante") = NumeracionNumero
          FNTblRgt3("MovimientoConCartera") = "No corresponde"
          FNTblRgt3("Fecha") = Fecha.ToString("d")
          FNTblRgt3("Letra") = X
          FNTblRgt3("Referencia") = COM
          FNTblRgt3("ConRecepciónValores") = False
          FNTblRgt3("ConCalculoPromedio") = False
          FNTblRgt3("ConImputarProducto") = False
          FNTblRgt3("OperacionEnCartera") = "Ninguna"
          FNTblRgt3("ConfiguracionImpresion") = "No imprime"
          FNTblRgt3("ConPrevisualizar") = False
          FNTblRgt3("Copias") = 0
          FNTblRgt3("ImporteTotal") = ImporteCompensacion
          FNTblRgt3("Usuario") = "Admin"

          'If Not CBool(Err.Number) Then

          ' nueva fila a la tabla
          TTblRgt3.Rows.Add(FNTblRgt3)
          BDTblRgt3.Update(TTblRgt3)
          TTblRgt3.AcceptChanges()

          'If CBool(Err.Number) Then
          '' El registro no fue creado
          'MessageBox.Show(CmtNoCreado & Err.Description, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Error)
          'Continuar = False
          'Exit Do
          'Else

          ' El registro del comprobate de dinero fue creado
          ' ATENCION: Sumar un número al CD
          'On Error GoTo 0
          SubIncrementarNumeracionCD(CmtCDCompensacion, Continuar)
          'On Error Resume Next

          ' Verificar que en manejo de numeracion no hubo error
          If Continuar Then
            ' Generar el movimiento en cuenta corriente
            ' ATENCION: LOS MOVIMIENTROS EN CUENTA CORRIENTE SON DOS UNO QUE RESTA Y OTRO QUE SUMA
            Dim FNTblRgt As DataRow = TTblRgt.NewRow()
            FNTblRgt("NombreComprobanteDineroProducto") = CmtCDCompensacion
            FNTblRgt("ConImputarComprobanteDineroProducto") = False
            FNTblRgt("ReferenciaDineroProducto") = COM
            FNTblRgt("LetraDineroProducto") = X
            FNTblRgt("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
            FNTblRgt("NumeroComprobanteDineroProducto") = NumeracionNumero
            ' Comprobante a imputar
            FNTblRgt("NombreComprobanteProductoImputar") = FTblRgt("NombreComprobanteDineroProducto").ToString
            FNTblRgt("ReferenciaImputar") = FTblRgt("ReferenciaDineroProducto").ToString
            FNTblRgt("PtoVtaComprobanteImputar") = FTblRgt("PtoVtaComprobanteDineroProducto").ToString
            FNTblRgt("NumeroComprobanteImputar") = FTblRgt("NumeroComprobanteDineroProducto").ToString
            FNTblRgt("NombreProveedorDineroProducto") = FTblRgt("NombreProveedorDineroProducto").ToString
            ' Colocamos el mismo cliente en producto a imputar sin imputar
            FNTblRgt("NombreProveedorProductoImputar") = FTblRgt("NombreProveedorDineroProducto").ToString
            ' Colocamos fecha
            FNTblRgt("Fecha") = Fecha.ToString("d")
            FNTblRgt("Hora") = CDate(Now.ToString("HH:mm:ss"))
            Hora = CDate(Now.ToString("HH:mm:ss"))
            ' Si se llegó aquí es porque hay registros en cta cte
            ' No verificar si hay registros por movimiento saldo
            FNTblRgt("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))
            ' El dinero aumenta en cartera
            FNTblRgt("Credito") = ImporteCompensacion
            FNTblRgt("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion

            '' Saber si hubo error
            'If Not CBool(Err.Number) Then

            ' nueva fila a la tabla
            TTblRgt.Rows.Add(FNTblRgt)
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()

            'If CBool(Err.Number) Then
            '' El registro no fue creado. Estamos en problemas
            '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
            '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
            'GlbCancelar = True
            'MessageBox.Show(CmtFalloCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' con éxito
            ' Realizar segunda imputacíon
            ' ATENCION: HABRIA DUPLICADO DE CLAVE PRIMARIA: ARREGLADO
            '           UN COMPROBANTE ES REFERENCIA COM Y NUMERO 0-0
            Dim FNTblRgtB As DataRow = TTblRgt.NewRow()
            FNTblRgtB("NombreComprobanteDineroProducto") = CmtCDCompensacion
            FNTblRgtB("ConImputarComprobanteDineroProducto") = False
            FNTblRgtB("ReferenciaDineroProducto") = COM
            FNTblRgtB("LetraDineroProducto") = X
            FNTblRgtB("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
            FNTblRgtB("NumeroComprobanteDineroProducto") = NumeracionNumero
            ' Comprobante a imputar
            FNTblRgtB("NombreComprobanteProductoImputar") = FTblRgt2("NombreComprobanteProducto").ToString
            FNTblRgtB("ReferenciaImputar") = FTblRgt2("Referencia").ToString
            FNTblRgtB("PtoVtaComprobanteImputar") = FTblRgt2("PtoVtaComprobante").ToString
            FNTblRgtB("NumeroComprobanteImputar") = FTblRgt2("NumeroComprobante").ToString
            FNTblRgtB("NombreProveedorDineroProducto") = FTblRgt("NombreProveedorDineroProducto").ToString
            ' Colocamos el mismo cliente en producto a imputar sin imputar
            FNTblRgtB("NombreProveedorProductoImputar") = FTblRgt("NombreProveedorDineroProducto").ToString
            ' Colocamos fecha
            FNTblRgtB("Fecha") = Fecha.ToString("d")
            ' ATENCION: TIENE QUE HABER AL MENOS UNA DIFERENCIA DE UN SEGUNDO PARA QUE TODO FUNCIONE: HECHO
            ' ATENCION: VER QUE NO SEA DEMACIADO TIEMPO PARA EL SIGUIENTE CICLO
            ' ATENCION: NO FUNCIONA PORQUE SE SUPERPONE CON SIGUIENTE PROCESO: HACER UN LOOP
            Do While Hora = CDate(Now.ToString("HH:mm:ss"))
            Loop
            FNTblRgtB("Hora") = CDate(Now.ToString("HH:mm:ss"))
            ' Si se llegó aquí es porque hay registros en cta cte
            ' No verificar si hay registros
            FNTblRgtB("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion
            ' El dinero disminuye en cartera
            FNTblRgtB("Debito") = ImporteCompensacion
            FNTblRgtB("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))

            'If Not CBool(Err.Number) Then

            ' nueva fila a la tabla
            TTblRgt.Rows.Add(FNTblRgtB)
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()

            'If CBool(Err.Number) Then
            '' El registro no fue creado. Estamos en problemas
            '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
            '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
            'MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' Fue con éxito
            ' Sumar en SIM
            FTblRgt("ImporteImputadoSIM") = ImporteImputadoSIM + ImporteCompensacion
            ' Restar de TotalAPagar
            FTblRgt2("TotalAPagar") = ImporteAPagar - ImporteCompensacion

            'If CBool(Err.Number) Then
            'MessageBox.Show(CmtErrorDato & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' datos a base
            BDTblRgt.Update(TTblRgt)
            TTblRgt.AcceptChanges()
            ' datos a base
            BDTblRgt2.Update(TTblRgt2)
            TTblRgt2.AcceptChanges()

            'If CBool(Err.Number) Then
            '' Hubo error
            'MessageBox.Show(CmtNoCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' No hubo error
            ' Proceso finalizado
            ' Verificar que total se usó y pasar de registro en tal caso
            ' Si se usó TotalAPagar, pasar de registro
            If ImporteCompensacion = ImporteAPagar Then
              ' TotalAPagar es el menor
              ' TotalAPagar quedó en cero
              CicloCPTotalAPagar += 1
            Else
              ' El crédito es el menor
              ' El crédito quedo igualado
              ' Se usó el total del crédito del SIM
              ' En TotalAPagar se descontó el crédito
              ' Volver a hacer el proceso, con el SIM sumado, el cual no va a ser incluido en nueva consulta SQL
            End If

            'End If
            'End If
            'End If
            'End If
            'End If
            'End If

          Else
            ' Hubo error en increementar numeración
            ' El mensaje se emitió antes
            ' El Continuar ya está en False
            ' Salir de Loop
            Exit Do
          End If
          'End If
          'Else
          '' Hubo error en los datos del CD de sistema
          'MessageBox.Show(CmtErrorDato & Err.Description, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Error)
          'Continuar = False
          '' Salir del Loop
          'Exit Do
          'End If

        Else

          '' Si hubo error, es porque no hay SIM para imputar de ese cliente
          'Err.Clear()

          ' al siguiente cliente que tenga TotalAPagar
          ' Sumar registros hasta cambiar de cliente
          Do
            CicloCPTotalAPagar += 1
            ' Verificar si se llega al final, en ta lcaso salir
            If CicloCPTotalAPagar > TTblRgt2.Rows.Count - 1 Then Exit Do
            Dim FTblRgt2CambioProveedor As DataRow = TTblRgt2.Rows(CicloCPTotalAPagar)
            ' Si se cambió de cliente, salir
            If FTblRgt2CambioProveedor("ClienteProveedor").ToString <> FTblRgt2("ClienteProveedor").ToString Then Exit Do
          Loop
          ' ATENCION: Si se salio de Loop por fin de registros, tambien salir de este
          '           Cuando llegue al Do va a salir
        End If
      Loop

      ' Continuar en caso de no haber error en compensación anterior
      If Continuar Then
        ' No hubo error se sigue
        ' Tomar créditos en cta cte sin imputar(Nota de débito de proveedor)"ConImputar", con créditos a pagar por el usuario VentaTec(Factura de proveedores)"SinImputar". Como son los dos crédito se le suma a factura del proveedor

        ' Sentencia SQL para obtener CP y CD con imputación con cta cte, a cuenta que son crédito(Nota de débito) ordenado por proveedor
        ' ATENCION: FALTA COLOCAR LA CONDICION DE QUE FUE USADO PARA COMPENSAR, CREAR LA NUEVA VARIABLE: HECHO
        SubAbrirTblBDRgt("SELECT * FROM VCtaCteProveedor WHERE ConImputarComprobanteDineroProducto = True AND ReferenciaImputar = 'SIM' AND Credito > 0 AND Credito > ImporteImputadoSIM ORDER BY NombreProveedorDineroProducto, Fecha, Hora")

        CicloSIM = 0
        ' Si la condición no se cumple, es porque no hay comprobantes para imputar, o se llegó al final de la SQL
        Do While CicloSIM <= TTblRgt.Rows.Count - 1

          ' ATENCION: SI HAY ERROR EN TABLA NO SALE DE DO LOOP
          '           SALIR DEL LOOP EN CASO DE ERROR
          ' ATENCION: NO OCURRE SI LA TABLA TIENE ERROR CON "TRY"
          'If CBool(Err.Number) Then
          'MessageBox.Show(CmtNoBaseDatos & Err.Description, _
          '                CmtTituloMensaje, _
          '                MessageBoxButtons.OK, MessageBoxIcon.Error)
          'Exit Do
          'End If

          Dim FTblRgt As DataRow = TTblRgt.Rows(CicloSIM)

          ' Obtener aquellos CP que son imputados por otros CP y CD ordenados para el proveedor activo
          ' Son aquellos que son configurados como no son imputables
          ' Deben ser créditos(Facturas de proveedores) y no importa el importe a pagar
          ' ATENCION: COLOQUE EL IMPORTE A PAGAR PARA NO TRAER LA PRIMERA FACTURA DE LA HISTORIA: ERROR
          '           SE DEBE HACER UN ORDEN DESCENDDENTE, Y TOMAR LA MAS RECIENTE: HECHO
          SubAbrirTblBDRgt2("SELECT * FROM VComprobanteProducto WHERE ConImputarProducto = False AND DeduccionCtaCte = 'Credito' AND ConfiguracionDeduccion = 'Proveedor' AND ClienteProveedor = '" & FTblRgt("NombreProveedorDineroProducto").ToString & "' ORDER BY Fecha DESC, PtoVtaComprobante DESC, NumeroComprobante DESC")

          ' Abrimos tabla de cta cte del cliente para saber último saldo
          SubAbrirTblBDRgt4("SELECT * FROM VCtaCteProveedor WHERE NombreProveedorDineroProducto = '" & FTblRgt("NombreProveedorDineroProducto").ToString & "' ORDER BY Fecha DESC, Hora DESC")
          Dim FTblRgt4 As DataRow = TTblRgt4.Rows(0)

          ' Tomamos el posible CP para imputar
          If TTblRgt2.Rows.Count <> 0 Then
            Dim FTblRgt2 As DataRow = TTblRgt2.Rows(0)

            ' Verificamos si hay CP para imputar

            'If Not CBool(Err.Number) Then
            ' Tenemos un comprobante a imputar y una imputacion crédito sin imputar
            ' Compensar saldos

            ' Hay que definir el importe del movimiento:
            ' ATENCION: EN DEBITO VA LA DIFERENCIA DE IMPUTADO Y NO IMPUTADO DEL REGISTRO
            ImporteCompensacion = Val(FnFormulaNumeroComaPorPunto(FTblRgt("Credito").ToString)) - Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString))

            ' Generar el comprobante de dinero
            Dim FNTblRgt3 As DataRow = TTblRgt3.NewRow()
            FNTblRgt3("NombreComprobanteDinero") = CmtCDCompensacion
            FNTblRgt3("ClienteProveedorBancoES") = FTblRgt("NombreProveedorDineroProducto").ToString
            'On Error GoTo 0
            NumeracionPtoVta = CLng(FnNumeroTexPuntoVenta(CmtCDCompensacion, CD))
            NumeracionNumero = CLng(FnNumeroTexNumero(CmtCDCompensacion, CD))
            'On Error Resume Next
            FNTblRgt3("PtoVtaComprobante") = NumeracionPtoVta
            FNTblRgt3("NumeroComprobante") = NumeracionNumero
            FNTblRgt3("MovimientoConCartera") = "No corresponde"
            FNTblRgt3("Fecha") = Fecha.ToString("d")
            FNTblRgt3("Letra") = X
            FNTblRgt3("Referencia") = COM
            FNTblRgt3("ConRecepciónValores") = False
            FNTblRgt3("ConCalculoPromedio") = False
            FNTblRgt3("ConImputarProducto") = False
            FNTblRgt3("OperacionEnCartera") = "Ninguna"
            FNTblRgt3("ConfiguracionImpresion") = "No imprime"
            FNTblRgt3("ConPrevisualizar") = False
            FNTblRgt3("Copias") = 0
            FNTblRgt3("ImporteTotal") = ImporteCompensacion
            FNTblRgt3("Usuario") = "Admin"

            'If Not CBool(Err.Number) Then

            ' nueva fila a la tabla
            TTblRgt3.Rows.Add(FNTblRgt3)
            BDTblRgt3.Update(TTblRgt3)
            TTblRgt3.AcceptChanges()

            'If CBool(Err.Number) Then
            '' El registro no fue creado
            'MessageBox.Show(CmtNoCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            'Exit Do
            'Else

            ' El registro del comprobate de dinero fue creado
            ' ATENCION: Sumar un número al CD
            'On Error GoTo 0
            SubIncrementarNumeracionCD(CmtCDCompensacion, Continuar)
            'On Error Resume Next
            ' Verificar que en manejo de numeracion no hubo error
            If Continuar Then
              ' Generar el movimiento en cuenta corriente
              ' ATENCION: LOS MOVIMIENTROS EN CUENTA CORRIENTE SON DOS UNO QUE RESTA Y OTRO QUE SUMA
              Dim FNTblRgt4 As DataRow = TTblRgt4.NewRow()
              FNTblRgt4("NombreComprobanteDineroProducto") = CmtCDCompensacion
              FNTblRgt4("ConImputarComprobanteDineroProducto") = False
              FNTblRgt4("ReferenciaDineroProducto") = COM
              FNTblRgt4("LetraDineroProducto") = X
              FNTblRgt4("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
              FNTblRgt4("NumeroComprobanteDineroProducto") = NumeracionNumero
              ' Comprobante a imputar
              FNTblRgt4("NombreComprobanteProductoImputar") = FTblRgt("NombreComprobanteDineroProducto").ToString
              FNTblRgt4("ReferenciaImputar") = FTblRgt("ReferenciaDineroProducto").ToString
              FNTblRgt4("PtoVtaComprobanteImputar") = FTblRgt("PtoVtaComprobanteDineroProducto").ToString
              FNTblRgt4("NumeroComprobanteImputar") = FTblRgt("NumeroComprobanteDineroProducto").ToString
              FNTblRgt4("NombreProveedorDineroProducto") = FTblRgt("NombreProveedorDineroProducto").ToString
              ' Colocamos el mismo cliente en producto a imputar sin imputar
              FNTblRgt4("NombreProveedorProductoImputar") = FTblRgt("NombreProveedorDineroProducto").ToString
              ' Colocamos fecha
              FNTblRgt4("Fecha") = Fecha.ToString("d")
              FNTblRgt4("Hora") = CDate(Now.ToString("HH:mm:ss"))
              Hora = CDate(Now.ToString("HH:mm:ss"))
              ' Si se llegó aquí es porque hay registros en cta cte
              ' No verificar si hay registros por movimiento saldo
              FNTblRgt4("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))
              ' El dinero aumenta en cartera
              FNTblRgt4("Credito") = ImporteCompensacion
              FNTblRgt4("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion

              '' Saber si hubo error
              'If Not CBool(Err.Number) Then

              ' nueva fila a la tabla
              TTblRgt4.Rows.Add(FNTblRgt4)
              BDTblRgt4.Update(TTblRgt4)
              TTblRgt4.AcceptChanges()

              'If CBool(Err.Number) Then
              '' El registro no fue creado. Estamos en problemas
              '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
              '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
              'GlbCancelar = True
              'MessageBox.Show(CmtFalloCreado & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' con éxito
              ' Realizar segunda imputacíon
              ' ATENCION: HABRIA DUPLICADO DE CLAVE PRIMARIA: ARREGLADO
              '           UN COMPROBANTE ES REFERENCIA COM Y NUMERO 0-0
              Dim FNTblRgt4B As DataRow = TTblRgt4.NewRow()
              FNTblRgt4B("NombreComprobanteDineroProducto") = CmtCDCompensacion
              FNTblRgt4B("ConImputarComprobanteDineroProducto") = False
              FNTblRgt4B("ReferenciaDineroProducto") = COM
              FNTblRgt4B("LetraDineroProducto") = X
              FNTblRgt4B("PtoVtaComprobanteDineroProducto") = NumeracionPtoVta
              FNTblRgt4B("NumeroComprobanteDineroProducto") = NumeracionNumero
              ' Comprobante a imputar
              FNTblRgt4B("NombreComprobanteProductoImputar") = FTblRgt2("NombreComprobanteProducto").ToString
              FNTblRgt4B("ReferenciaImputar") = FTblRgt2("Referencia").ToString
              FNTblRgt4B("PtoVtaComprobanteImputar") = FTblRgt2("PtoVtaComprobante").ToString
              FNTblRgt4B("NumeroComprobanteImputar") = FTblRgt2("NumeroComprobante").ToString
              FNTblRgt4B("NombreProveedorDineroProducto") = FTblRgt("NombreProveedorDineroProducto").ToString
              ' Colocamos el mismo cliente en producto a imputar sin imputar
              FNTblRgt4B("NombreProveedorProductoImputar") = FTblRgt("NombreProveedorDineroProducto").ToString
              ' Colocamos fecha
              FNTblRgt4B("Fecha") = Fecha.ToString("d")
              ' ATENCION: TIENE QUE HABER AL MENOS UNA DIFERENCIA DE UN SEGUNDO PARA QUE TODO FUNCIONE: HECHO
              ' ATENCION: VER QUE NO SEA DEMACIADO TIEMPO PARA EL SIGUIENTE CICLO
              ' ATENCION: NO FUNCIONA PORQUE SE SUPERPONE CON SIGUIENTE PROCESO: HACER UN LOOP
              Do While Hora = CDate(Now.ToString("HH:mm:ss"))
              Loop
              FNTblRgt4B("Hora") = CDate(Now.ToString("HH:mm:ss"))
              ' Si se llegó aquí es porque hay registros en cta cte
              ' No verificar si hay registros
              FNTblRgt4B("SaldoAnterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString)) - ImporteCompensacion
              ' El dinero disminuye en cartera
              FNTblRgt4B("Debito") = ImporteCompensacion
              FNTblRgt4B("SaldoPosterior") = Val(FnFormulaNumeroComaPorPunto(FTblRgt4("SaldoPosterior").ToString))

              'If Not CBool(Err.Number) Then

              ' nueva fila a la tabla
              TTblRgt4.Rows.Add(FNTblRgt4B)
              BDTblRgt4.Update(TTblRgt4)
              TTblRgt4.AcceptChanges()

              'If CBool(Err.Number) Then
              '' El registro no fue creado. Estamos en problemas
              '' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
              '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
              'MessageBox.Show(CmtFalloCreado & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' con éxito
              ' ATENCION: SON LOS DOS DEBITO POR LO TANTO SE SUMAN
              '           LA FACTURA QUEDA CON UN TOTAL MAYOR, Y ES PORQUE SE LE SUMA UNA NOTA DE DEBITO, QUE NO APARECE EN DEUDORES
              ' Sumar en SIM
              FTblRgt("ImporteImputadoSIM") = Val(FnFormulaNumeroComaPorPunto(FTblRgt("ImporteImputadoSIM").ToString)) + ImporteCompensacion
              ' Sumar de TotalAPagar
              FTblRgt2("TotalAPagar") = Val(FnFormulaNumeroComaPorPunto(FTblRgt2("TotalAPagar").ToString)) + ImporteCompensacion

              'If CBool(Err.Number) Then
              'MessageBox.Show(CmtErrorDato & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' datos a base
              BDTblRgt.Update(TTblRgt)
              TTblRgt.AcceptChanges()
              ' datos a base
              BDTblRgt2.Update(TTblRgt2)
              TTblRgt2.AcceptChanges()

              'If CBool(Err.Number) Then
              '' Hubo error
              'MessageBox.Show(CmtNoCreado & Err.Description, _
              '                CmtTituloMensaje, _
              '                MessageBoxButtons.OK, MessageBoxIcon.Error)
              'Continuar = False
              'Exit Do
              'Else

              ' No hubo error
              ' Proceso finalizado
              ' Se imputo el SIM en su totalidad, pasar al siguiente
              CicloSIM += 1

              'End If
              'End If
              'End If
              'End If
              'End If
              'End If

            Else
              ' Hubo error en increementar numeración
              ' El mensaje se emitió antes
              ' El Continuar ya está en False
              ' Salir de Loop
              Exit Do
            End If
            'End If

            'Else
            '' Hubo error en los datos del CD de sistema
            'MessageBox.Show(CmtErrorDato & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            'Continuar = False
            '' Salir del Loop
            'Exit Do
            'End If

          Else

            '' Si hubo error, es porque no hay CP para imputar de ese proveedor
            'Err.Clear()

            ' siguiente cliente de cta cte SIM y verificar que tenga CP
            ' Sumar registros hasta cambiar de cliente
            Do
              CicloSIM += 1
              ' Verificar si se llega al final, en ta lcaso salir
              If CicloSIM > TTblRgt2.Rows.Count - 1 Then Exit Do
              Dim FTblRgtCambioProveedor As DataRow = TTblRgt.Rows(CicloSIM)
              ' Si se cambió de cliente, salir
              If FTblRgtCambioProveedor("NombreProveedorDineroProducto").ToString <> FTblRgt("NombreProveedorDineroProducto").ToString Then Exit Do
            Loop
            ' ATENCION: Si se salio de Loop por fin de registros, tambien salir de este
            '           Cuando llegue al Do va a salir
          End If
        Loop
      End If
      '' Desactivar error
      'On Error GoTo 0
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Continuar = False
      GlbCancelar = True
    End Try
  End Sub

  Public Sub SubIncrementarNumeracionCD(ByVal NombreComprobante As String, ByRef Continuar As Boolean)
    ' SUB que incrementa en uno la numeración
    ' Es usado por EComprobanteDinero y compensacion de saldos
    Dim NumeracionAntigua As Long
    Try
      'On Error Resume Next
      SubAbrirTblBD3("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & NombreComprobante & "'")
      If TTbl3.Rows.Count <> 0 Then
        ' Si no hubo error se sigue
        Dim FTbl3 As DataRow = TTbl3.Rows(0)
        '' Si no hubo error se sigue
        'If Not CBool(Err.Number) Then
        ' La numeración automática del comprobante existe
        ' ATENCION: TOMA NUMERACION DE TABLA Y NO TEXTBOX
        NumeracionAntigua = CLng(FTbl3("NumeroComprobante").ToString)
        FTbl3("NumeroComprobante") = NumeracionAntigua + 1
        ' datos a base
        BDTbl3.Update(TTbl3)
        TTbl3.AcceptChanges()
        '' Saber si hubo error
        'If CBool(Err.Number) Then
        '' La numeración no fue modficada. Estamos en problemas
        '' Está registrado el comprobante pero no podemos registrar la numeración
        'MessageBox.Show(CmtFalloCreado & Err.Description, _
        '                CmtTituloMensaje, _
        '                MessageBoxButtons.OK, MessageBoxIcon.Error)
        '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
        'Continuar = False
        'End If
      Else
        'Err.Clear()
        ' Saber si es añadido de algun comprobante
        ' tabla numeración añadido
        SubAbrirTblBD4("SELECT * FROM VNumeracionAnadidoCD WHERE ComprobanteAnadido = '" & NombreComprobante & "'")
        If TTbl4.Rows.Count <> 0 Then
          Dim FTbl4 As DataRow = TTbl4.Rows(0)
          '' Si no hubo error se sigue
          'If Not CBool(Err.Number) Then
          ' Es añadido saber de cúal
          ' tabla numeración
          SubAbrirTblBD5("SELECT * FROM VNumeracionCD WHERE NombreComprobante = '" & FTbl4("ComprobantePrincipal").ToString & "'")
          If TTbl5.Rows.Count <> 0 Then
            Dim FTbl5 As DataRow = TTbl5.Rows(0)
            '' Si no hubo error se sigue
            'If Not CBool(Err.Number) Then
            ' La numeración automática del comprobante existe
            ' ATENCION: TOMA NUMERACION DE TABLA Y NO TEXTBOX
            NumeracionAntigua = CLng(FTbl5("NumeroComprobante").ToString)
            FTbl5("NumeroComprobante") = NumeracionAntigua + 1
            ' datos a base
            BDTbl5.Update(TTbl5)
            TTbl5.AcceptChanges()
            ' Saber si hubo error
            'If CBool(Err.Number) Then
            '' La numeración no fue modficada. Estamos en problemas
            '' Está registrado el comprobante pero no podemos registrar la numeración
            'MessageBox.Show(CmtFalloCreado & Err.Description, _
            '                CmtTituloMensaje, _
            '                MessageBoxButtons.OK, MessageBoxIcon.Error)
            '' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
            'Continuar = False
            'End If
          Else
            ' Hubo error en los datos de numeración. Estamos en problemas
            ' Está registrado el comprobante pero no podemos registrar en la cuenta corrriente
            MessageBox.Show(CmtFalloCreado & Err.Description, CmtTituloMensaje, _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' ATENCION: ACA LO QUE HAY QUE HACER ES DESHACER TODO LO HECHO: HECHO
            Continuar = False
          End If

          'Else
          '' No es añadido
          '' Inicializar error y seguir
          'Err.Clear()
        End If
      End If
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
      Continuar = False
    End Try
  End Sub

  Public Sub SubCancelarProducto()
    Try
      SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductosImpuestos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
      SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
      ' Borrar los productos del comprobante
      SubAbrirTblBDRgt("SELECT * FROM VComprobanteProductoProductos WHERE NombreComprobanteProducto = '" & GlbNombreComprobanteProducto & "' AND PtoVtaComprobante = " & GlbPtoVtaComprobanteProducto & " AND NumeroComprobante = " & GlbNumeroComprobanteProducto & " AND ClienteProveedor = '" & GlbClienteProveedor & "'")
      SubEliminarRegistrosTbl(TTblRgt, BDTblRgt)
    Catch ex As Exception
      MessageBox.Show(ex.Message, CmtTituloMensaje, MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Try
  End Sub

  Public Sub SubTablaOrdenarDatos(ByVal ControlTabla As ListView, ByVal e As System.Windows.Forms.ColumnClickEventArgs, TipoVariable As String, lvwColumnSorter As ListViewColumnSorter)
    ' Determinar si la columna en la que se hizo clic ya es la que se está ordenando.
    If (e.Column = lvwColumnSorter.SortColumn) Then
      ' Revertir la dirección de ordenación actual de esta columna.
      If (lvwColumnSorter.Order = SortOrder.Ascending) Then
        lvwColumnSorter.Order = SortOrder.Descending
      Else
        lvwColumnSorter.Order = SortOrder.Ascending
      End If
    Else
      ' Establecer el número de columna que se va a ordenar; de forma predeterminada, en orden ascendente.
      lvwColumnSorter.SortColumn = e.Column
      lvwColumnSorter.Order = SortOrder.Ascending
    End If
    '' Definir tipo dato de orden
    lvwColumnSorter.DataType = TipoVariable
    ' Realizar la ordenación con estas nuevas opciones de ordenación. Me.ListView1.Sort()
    ControlTabla.Sort()
  End Sub

End Module
