Imports System.Data
Imports System.Data.OleDb

Module Variable

    'Public ConfigPrint As PrinterSettings

    ' Manejo Base de datos
  Public Ruta As String
  Public Directorio As String
  ' Referencia a BD ventatec.mdb en genérico
  Public BDTblGral As OleDbDataAdapter
  Public TTblGral As DataTable
  Public BDTblGral2 As OleDbDataAdapter
  Public TTblGral2 As DataTable
  Public BDTblGral3 As OleDbDataAdapter
  Public TTblGral3 As DataTable
  'Public BDTblGral4 As OleDbDataAdapter
  'Public TTblGral4 As DataTable
  ' Referencia BD ventatec.mdb por cada empresa
  Public BDTbl As OleDbDataAdapter
  Public TTbl As DataTable
  Public BDTbl2 As OleDbDataAdapter
  Public TTbl2 As DataTable
  Public BDTbl3 As OleDbDataAdapter
  Public TTbl3 As DataTable
  Public BDTbl4 As OleDbDataAdapter
  Public TTbl4 As DataTable
  Public BDTbl5 As OleDbDataAdapter
  Public TTbl5 As DataTable
  Public BDTbl6 As OleDbDataAdapter
  Public TTbl6 As DataTable
  ' Referencia a BD registro.mdb
  Public BDTblRgt As OleDbDataAdapter
  Public TTblRgt As DataTable
  Public BDTblRgt2 As OleDbDataAdapter
  Public TTblRgt2 As DataTable
  Public BDTblRgt3 As OleDbDataAdapter
  Public TTblRgt3 As DataTable
  Public BDTblRgt4 As OleDbDataAdapter
  Public TTblRgt4 As DataTable
  Public BDTblRgt5 As OleDbDataAdapter
  Public TTblRgt5 As DataTable
  Public TTValores As DataTable
  Public BDValores As OleDbDataAdapter
  Public TTEmpresas As DataTable
  Public BDEmpresas As OleDbDataAdapter

  Public frmMaestro As New Maestro
  Public frmNProducto As New NProducto
  Public frmNDeposito As New NDeposito
  Public frmNImpuesto As New NImpuesto
  Public frmNComprobanteProducto As New NComprobanteProducto
  Public frmNProveedor As New NProveedor
  Public frmNCliente As New NCliente
  Public frmMExistencia As New MExistencia
  Public frmAExistencia As New AExistencia

    ' Variables
  Public EstadoPrograma As String
  Public Evaluacion As Boolean
  Public UsuarioActual As String
  Public ResolucionMinima As Boolean
  Public CambiarPunto As Boolean
  Public CambiarComaInterno As Boolean
  Public CantidadDecimalPrecio As Int32
  Public PreguntarCrearModificar As Boolean
  Public NombresEnMayuscula As Boolean
  Public VentanaComoListado As Boolean
  Public CmtExpiro As String
  Public DiasPrueba As String = "-"
  Public MostrarLeyendaMaestro As Boolean
  Public ActualizacionVersionSi As Boolean = True
  Public ActualizacionSoftwareSi As Boolean = True
  Public ActualizacionDeshabilitado As Boolean = False
  Public ContrasenPrincipal As String
  Public ContrasenPrincipalGral As String
  Public ContrasenActividad As String

  ' Variables de pasaje de información entre Form
  Public GlbCancelar As Boolean
  Public GlbImporteFaltanteCDIV As Double
  Public GlbNombreComprobanteDinero As String
  Public GlbConImputarComprobanteDinero As Boolean
  Public GlbClienteProveedorBancoES As String
  Public GlbPtoVtaComprobanteDinero As Int32
  Public GlbNumeroComprobanteDinero As Long
  Public GlbReferenciaComprobanteDinero As String
  Public GlbLetraComprobanteDinero As String
  Public GlbFechaComprobanteDinero As Date
  Public GlbNombreComprobanteProducto As String
  Public GlbConImputarComprobanteProducto As Boolean
  Public GlbClienteProveedor As String
  Public GlbListaPrecio As String
  Public GlbDeduccionCtaCte As String
  Public GlbPtoVtaComprobanteProducto As Int32
  Public GlbNumeroComprobanteProducto As Long
  Public GlbFechaComprobanteProducto As String
  Public GlbTotalComprobanteProducto As Double
  Public GlbNombreComprobanteProductoHerencia As String
  Public GlbReferenciaComprobanteProducto As String
  Public GlbLetraComprobanteProducto As String
  Public GlbDescuentoGlobalProducto As Double
  Public GlbCoeficienteCompra As Single

  ' Cmts y constantes
  Public Const Separador As String = " * "
  Public Const Guion As String = "-"
  Public Const Demo As String = "Demo"
  Public Const Profesional As String = "Profesional"
  Public Const Numerics As String = "Numeric"
  Public Const Dates As String = "Date"
  Public Const Strings As String = "String"
  Public Const LineaImpresion As String = "_______________________________________________________________________________________________________________"
  Public Const SinImputar As String = "sin imputar"
  Public Const SinTransporte As String = "Sin transporte"
  Public Const SinVendedor As String = "Sin vendedor"
  Public Const SinDeposito As String = "Sin depósito"
  Public Const SinProveedor As String = "Sin proveedor"
  'Public Const VersionHLP As String = "1.0"
  Public Const UsualmenteProducido As String = "Lo usual es producido"
  Public Const ListaPrecio As String = "Lista de precios por cliente"
  Public Const X As String = "X"
  Public Const CD As String = "CD"
  Public Const CP As String = "CP"
  Public Const SIM As String = "SIM"
  Public Const EXT As String = "EXT"
  Public Const COM As String = "COM"
  Public Const CmtMailto As String = "mailto:"
  Public Const CmtTitulo As String = "Gestion - Gestión empresarial - Empresa activa : "
  Public Const CmtModoPrueba As String = " modo prueba"
  Public Const CmtError As String = " Error : "
  Public Const CmtCDExtraccion As String = "Extracción de valores económicos del banco"
  Public Const CmtCDCompensacion As String = "Compensación de saldos de cta. cte."
  Public Const CmtCompensacion As String = "Compensando saldos de cuentas corrientes. Espere.."
  Public Const CmtFalloInicio As String = "Ocurrió un error al iniciar el software y no se puede ""activar"" el software.  Error : "
  'Public Const CmtNoBaseDatos As String = "No se puede acceder a las BDs.  Error : "
  Public Const CmtTituloMensaje As String = "Gestion"
  Public Const CmtWebMundotec As String = "www.url.....com"
  'Public Const CmtFinImposible As String = " los datos, porque no son encontrados en las BDs."
  'Public Const CmtImposibleModificar As String = "No se pueden modificar" & CmtFinImposible
  'Public Const CmtImposibleEliminar As String = "No se pueden eliminar" & CmtFinImposible
  Public Const CmtPreguntaModificar As String = "ATENCION: Se modificarán los datos de la información seleccionada. ¿Desea continuar?"
  Public Const CmtPreguntaCrear As String = "ATENCION: Se generará un nuevo conjunto de datos. ¿Desea continuar?"
  Public Const CmtFaltaDatoRequerido As String = "Falta/n dato/s requerido/s."
  Public Const CmtNoSeleccion As String = "No hay datos seleccionados."
  'Public Const CmtRegistroNoExiste As String = "Los datos seleccionados no pueden visualizarse, ya que no se encuentran en la base de datos.  Error : "
  'Public Const CmtRegistroNoExisteModificar As String = "Los datos seleccionados no pueden modificarse, porque no son encontrados en las BDs.  Error : "
  'Public Const CmtRegistroNoExisteEliminar As String = "Los datos seleccionados no pueden eliminarse, porque no se encuentran en la base de datos.  Error : "
  Public Const CmtNoExisteSelección As String = "No se encuentran datos con la selección indicada."
  'Public Const CmtNoCrearRegistro As String = "No se puede generar el nuevo conjunto de datos.  Error : "
    'Public Const CmtErrorDato As String = "Los datos no son correctos.  Error : "
    'Public Const CmtNoModificado As String = "Las modificaciones de los datos no se guardaron.  Error : "
    'Public Const CmtNoEliminado As String = "Los datos no pueden eliminarse.  Error : "
    'Public Const CmtNoCreado As String = "Los datos no pueden ser creados.  Error : "
    Public Const CmtNoRepetirDatoComprobante As String = "Recordar que el nombre del comprobante y la referencia de un comprobante no pueden tener el mismo valor a un comprobante ya generado. "
    Public Const CmtFalloCreado As String = "ATENCION: Ocurrió un error en los datos, no se completó la acción. Compruebe los datos ingresados." & vbCrLf & vbCrLf & "Error : "
    Public Const CmtModificado As String = "Las modificaciones de los datos se guardaron en las BDs."
    ' ATENCION: 15/02/2011 PARA EVITAR CLICKS SE ELIMINA CARTEL, LA LIMPIEZA DE DATOS REPRESENTA EL EXITO DE LA OPERACION
    'Public Const CmtEliminado As String = "El registro fue eliminado con éxito."
    Public Const CmtCreado As String = "Los nuevos datos se guardaron en las BDs."
    Public Const CmtTraslado As String = "El producto seleccionado se trasladó al comprobante en creación."
    Public Const CmtEliminar As String = "¿Desea eliminar los datos "
    Public Const CmtPreguntaElim As String = "?"
    Public Const CmtNoGuardado As String = "Realizó cambios que no se guardaron en las BDs. ¿Desea guardarlos?"
    Public Const CmtPresione As String = "Presione el botón para "
    Public Const CmtIngresar As String = "ingresar a "
    Public Const CmtSeleccionRegistro As String = "Selección de datos existentes"
    Public Const CmtCerrarVentana As String = "cerrar la ventana"
    Public Const CmtBuscar As String = "buscar datos"
    Public Const CmtModificarRegistro As String = "modificar los datos"
    Public Const CmtNuevoRegistro As String = "generar un nuevo conjunto de datos"
    Public Const CmtEliminarRegistro As String = "eliminar los datos selecionados"
    Public Const CmtImprimir As String = "imprimir el listado"
    Public Const CmtImprimirComprobante As String = "¿Desea imprimir los datos del comprobante?"
    Public Const CmtCancelarComprobante As String = "¿Desea cancelar el comprobante?"
    Public Const CmtSuperaImputar As String = "El valor que desea ingresar supera el importe faltante o del comprobante a imputar."
    Public Const CmtCPYaImputado As String = "El comprobante seleccionado se imputó."
    Public Const CmtFaltaValor As String = "Faltan informar tipo de valores."
    Public Const CmtClienteBloqueado As String = "cliente"
    Public Const CmtProveedorBloqueado As String = "proveedor"
    Public Const CmtBloqueado As String = " seleccionado se encuentra bloqueado. La función se configura en el formulario ""Nuevo/Modificar/Eliminar"" "
    Public Const CmtSinCredito As String = " seleccionado se encuentra sin crédito. La función se configura en el formulario ""Nuevo/Modificar/Eliminar"" "
    Public Const CmtFaltaClienteProveedor As String = "Falta seleccionar un cliente o proveedor."
    Public Const CmtFaltaPrecio As String = "Falta definir la lista de precio o indicar que es precio por cliente."
    Public Const CmtPrecioListaNoExiste As String = "Falta definir precio por lista de precio."
    Public Const CmtPrecioClienteNoExiste As String = "Falta definir precio por cliente."
    Public Const CmtMoverExistencia As String = "El movimiento de existencia de productos se realizó."
    Public Const CmtMoverExistenciaCancelar As String = "La cancelación del movimiento de existencia no pudo completarse: Lo probable es que quedaron errores de cantidades de existencia de productos que necesitarían verificarción." & vbCrLf & "Error : "
    Public Const CmtNoMovimiento As String = "Lo probable es que no se encuentran movimientos.  Error : "
    Public Const CmtModificarPrecio As String = "ATENCION: Se realizará una modificación masiva de precios, se recomienda realizar una copia de seguridad antes de seguir."
    Public Const CmtContinuar As String = "¿Desea continuar?"
    Public Const CmtNoRegistro As String = "No hay datos para visualizar."
    'Public Const CmtErrorImpresion As String = "ATENCION: Ocurrió un error al intentar mostrar la Configuración de impresión.  Error : "
    'Public Const CmtErrorPreImpresion As String = "ATENCION: Ocurrió un error al intentar mostrar la Previsualización de impresión.  Error : "
    'Public Const CmtErroTipoImpresora As String = "La impresora configurada no es correcta."
    'Public Const CmtErrorEmail As String = "No se puede realizar el enlace con el correo electrónico.  Error: "
    'Public Const CmtErrorWeb As String = "No se puede realizar el enlace con el página web.  Error: "
  Public Const CmtNoOrden As String = "No se permite modificar el orden de los datos actuales."
  Public Const CmtNoPosibleBorrar As String = "Los datos seleccionados no puede eliminarse porque tienen comprobantes emitidos."
  Public Const CmtNoIngresoVentana As String = "No tiene autorización para ingresar al formulario seleccionado."
  Public Const CmtSoloIngresoAdmin As String = "Solo el usuario ""Admin"" puede ingresar al formulario solicitado."
  Public Const CmtNoBorrarUsuarioAdmin As String = "No se permite eliminar el usuario ""Admin"" porque es el administrador."
  Public Const CmtGratis As String = "Active el software gratis por tiempo limitado."
  Public Const CmtContacto As String = ". El software se iniciará en ""estado Demo"". Si desea seguir usando Gestion en ""estado Profesional"", debe contactarse a:"
  Public Const CmtEstado As String = "software Gestion : actual ""estado "
  Public Const CmtNoDirectorioEmpresa As String = "El directorio o archivos de la nueva empresa no pueden generarse.  Error : "
  Public Const CmtCreadaEmpresa As String = "Los datos de la nueva empresa se guardaron en las BDs."
  Public Const CmtPreguntaCrearEmpresa As String = "ATENCION: Se generará un nuevo conjunto de datos para una nueva empresa. ¿Desea continuar?"
  Public Const CmtPreguntaModificarEmpresa As String = "ATENCION: Se modificarán los datos de la empresa seleccionda. ¿Desea continuar?"
  Public Const CmtErrorListadoNoRegistro As String = "ATENCION: Hay un error en el listado. Lo probable es que no se encuentan datos.  Error : "
  Public Const CmtNoBorrarIVA As String = "ATENCION: No se puede eliminar los datos de los impuestos de I.V.A.."
  Public Const CmtCUITValido As String = "El C.U.I.T es correcto."
  Public Const CmtCUITNoValido As String = "El C.U.I.T no es correcto."
  Public Const CmtNoImpresoraSeleccion As String = "No hay una impresora seleccionada, y está configurado imprimir."
  Public Const CmtNoValorProducto As String = "El valor total del producto no puede valer cero."
  Public Const CmtNoControlFiscal As String = "ATENCION : El módulo de impresoras fiscales no está habilitado."
  Public Const CmtMacroModificar1 As String = "Se modificaron "
  Public Const CmtMacroModificar2 As String = " conjunto de datos en las BDs "
  Public Const CmtMacroModificarPrecio As String = "de precios."
  Public Const CmtMacroModificarLista As String = " lista/s de precios."
  Public Const CmtNoTableroControl As String = "ATENCION : Ocurrió un error en los valores de los ""Resultados"".  Error : "
  Public Const CmtEstadoDemo As String = "ATENCION : En el ""estado Demo"" del software se visualizará un documento modelo, que no corresponde a los datos ingresados por usted."
  Public Const CmtEstadoDemoCrear As String = "ATENCION : En el ""estado Demo"" del software no se permite generar un nuevo producto."
  Public Const CmtNoExisteRegistroDeposito As String = "No se puede indicar la cantidad en existencia en el depósito del producto. Lo probable es que no se encuentren movimientos en las BDs.  Error : "
  Public Const CmtNoMismoDeposito As String = "No se puede realizar un movimiento de existencia de productos en un mismo depósito."
  Public Const CmtNoRefNombreComprobante As String = "No se permite el nombre del comprobante y/o referencia elegido, porque el software lo utiliza en procedimientos interna. Cambie el valor del dato."
  Public Const CmtNumeroRepetido As String = "No se puede emitir el comprobante, porque uno anterior tiene el mismo número y la configuración de no repetición de numeración con distinto sujeto se encuentra activada."
  Public Const CmtNumeroNoCero As String = "El número del comprobante ingresado no puede indicar cero."
  Public Const CmtNoPrecioLista As String = "Puede ocurrir que al menos una lista no tenga precios definidos.  Error : "
  Public Const CmtNoPrecioCliente As String = "Puede ocurrir que al menos un cliente no tenga precios definidos.  Error : "
  Public Const CmtLDeudores As String = "Total Deudor cliente "
  Public Const CmtCaracteres As String = "Recuerde que los caracteres permitidos son"
  Public Const CmtFueraFechaCDCP As String = "El software se encuentra en modo prueba, la fecha de comprobantes no puede superar ni ser inferior al rango de fechas del período de evaluación."
  Public Const CmtNoBorrarNumeración As String = "No puede eliminarse la numeración seleccionada porque la utiliza el software."
  Public Const CmtCodigoRepetido As String = "El Código alfanumérico no puede tener un valor igual al de, al menos, el cliente o proveedor : "
  Public Const CmtNoActualizacion As String = "En la actualidad no hay disponibles actualizaciones de "
  Public Const CmtActualizacion As String = "En la actualidad se encuentra disponible al menos una actualización de "
  Public Const CmtConfigActualizacion As String = "Puede deshabilitar la notificación automática de nuevas actualizaciones de versión y/o software de Gestion en ""Configuración general""."
  Public Const CmtPreguntaActualizacion As String = "¿Desea consultar las actualizaciones disponibles http://url.....com?"
  Public Const CmtActualizaciones As String = "En la actualidad se encuentran disponibles actualizaciones de software y versión de Gestion."
  Public Const CmtNoActualizaciones As String = "No hay información disponible de nuevas actualizaciones en la actualidad.  Error : "
  Public Const CmtEstadoActualizaciones As String = "Próxima comprobación automática de actualizaciones: "
  Public Const CmtActualizacionDeshabilitado As String = "La estructura actual de las bases de datos no permiten verificar la información actualizada de ""comprobación de actualizaciones"". El estado de las comprobaciones de actualizaciones automáticas de versión y software es ""Deshabilitado""."
  Public Const CmtEstadoActualizaciones2 As String = "No hay comprobaciones automáticas de actualizaciones configuradas."
  Public Const CmtEnlazarEmailError As String = "No se puede realizar el enlace con el correo electrónico.  Error : "
  Public Const CmtContrasenError As String = "La ""contraseña"" actual indicada es diferente."

End Module
