Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class frmCobros
    Private cDatos As New clsCobroDatos()
    Private idTurnoSeleccionado As Integer = 0
    Private dniPaciente As String = ""
    Private nombrePaciente As String = ""
    Private nombreProfesional As String = ""
    Private especialidadProfesional As String = ""
    Private fechaTurno As String = ""
    Private horaTurno As String = ""
    Private obraSocialPaciente As String = ""

    Private Sub frmCobros_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CargarTurnosPendientes()
        LimpiarCampos()
        cmbMetodoPago.SelectedIndex = 0 ' Por defecto Efectivo
        GenerarComprobanteAutomatico()
    End Sub

    Private Sub CargarTurnosPendientes()
        Try
            Dim dt As DataTable = cDatos.ObtenerTurnosPendientesDeCobro()
            dgvTurnosPendientes.DataSource = dt

            ' Ocultar columnas de IDs
            If dgvTurnosPendientes.Columns.Contains("id_turno") Then dgvTurnosPendientes.Columns("id_turno").Visible = False

            ' Renombrar cabeceras
            If dgvTurnosPendientes.Columns.Contains("fecha") Then dgvTurnosPendientes.Columns("fecha").HeaderText = "Fecha"
            If dgvTurnosPendientes.Columns.Contains("hora") Then dgvTurnosPendientes.Columns("hora").HeaderText = "Hora"
            If dgvTurnosPendientes.Columns.Contains("estado") Then dgvTurnosPendientes.Columns("estado").HeaderText = "Estado"
            If dgvTurnosPendientes.Columns.Contains("motivo_consulta") Then dgvTurnosPendientes.Columns("motivo_consulta").HeaderText = "Motivo"
            If dgvTurnosPendientes.Columns.Contains("ape_pac") Then dgvTurnosPendientes.Columns("ape_pac").HeaderText = "Apellido Paciente"
            If dgvTurnosPendientes.Columns.Contains("nom_pac") Then dgvTurnosPendientes.Columns("nom_pac").HeaderText = "Nombre Paciente"
            If dgvTurnosPendientes.Columns.Contains("dni_pac") Then dgvTurnosPendientes.Columns("dni_pac").HeaderText = "DNI"
            If dgvTurnosPendientes.Columns.Contains("ape_doc") Then dgvTurnosPendientes.Columns("ape_doc").HeaderText = "Apellido Médico"
            If dgvTurnosPendientes.Columns.Contains("nom_doc") Then dgvTurnosPendientes.Columns("nom_doc").HeaderText = "Nombre Médico"
            If dgvTurnosPendientes.Columns.Contains("especialidad") Then dgvTurnosPendientes.Columns("especialidad").HeaderText = "Especialidad"

            dgvTurnosPendientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MessageBox.Show("Error al cargar turnos pendientes de cobro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvTurnosPendientes_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dgvTurnosPendientes.SelectionChanged
        If dgvTurnosPendientes.CurrentRow Is Nothing Then
            LimpiarCampos()
            Exit Sub
        End If

        Try
            Dim r As DataGridViewRow = dgvTurnosPendientes.CurrentRow
            idTurnoSeleccionado = Convert.ToInt32(r.Cells("id_turno").Value)
            fechaTurno = Convert.ToDateTime(r.Cells("fecha").Value).ToString("dd/MM/yyyy")
            horaTurno = r.Cells("hora").Value.ToString()
            dniPaciente = r.Cells("dni_pac").Value.ToString()
            nombrePaciente = r.Cells("ape_pac").Value.ToString() & ", " & r.Cells("nom_pac").Value.ToString()
            nombreProfesional = r.Cells("ape_doc").Value.ToString() & ", " & r.Cells("nom_doc").Value.ToString()
            especialidadProfesional = r.Cells("especialidad").Value.ToString()

            lblPaciente.Text = "Paciente: " & nombrePaciente & " (DNI: " & dniPaciente & ")"
            lblProfesional.Text = "Profesional: Dr. " & nombreProfesional & " (" & especialidadProfesional & ")"
            lblFechaHora.Text = "Fecha y Hora: " & fechaTurno & " a las " & horaTurno
            lblMotivo.Text = "Motivo de Consulta: " & r.Cells("motivo_consulta").Value.ToString()

            ' Buscar obra social del paciente
            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                Dim sql As String = "SELECT obra_social FROM paciente WHERE id_persona = (SELECT id_persona FROM persona WHERE dni = @dni);"
                Using cmd As New MySqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@dni", dniPaciente)
                    Dim res As Object = cmd.ExecuteScalar()
                    obraSocialPaciente = If(res Is Nothing OrElse IsDBNull(res), "Particular", res.ToString())
                End Using
            End Using

            ' Poner un precio base sugerido (por ejemplo, $3500)
            txtMonto.Text = "3500.00"
            btnCobrar.Enabled = True
        Catch ex As Exception
            MessageBox.Show("Error al seleccionar turno: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GenerarComprobanteAutomatico()
        txtNroComprobante.Text = "FAC-" & DateTime.Now.ToString("yyyyMMdd-HHmmss")
    End Sub

    Private Sub LimpiarCampos()
        idTurnoSeleccionado = 0
        lblPaciente.Text = "Paciente: Seleccione de la lista"
        lblProfesional.Text = "Profesional: -"
        lblFechaHora.Text = "Fecha y Hora: -"
        lblMotivo.Text = "Motivo de Consulta: -"
        txtMonto.Clear()
        txtObservaciones.Clear()
        GenerarComprobanteAutomatico()
        btnCobrar.Enabled = False
        dniPaciente = ""
        nombrePaciente = ""
        nombreProfesional = ""
        especialidadProfesional = ""
        fechaTurno = ""
        horaTurno = ""
        obraSocialPaciente = ""
    End Sub

    Private Sub btnLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
        dgvTurnosPendientes.ClearSelection()
    End Sub

    Private Sub btnCobrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCobrar.Click
        If idTurnoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un turno para cobrar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim monto As Decimal = 0
        If Not Decimal.TryParse(txtMonto.Text.Trim(), monto) OrElse monto <= 0 Then
            MessageBox.Show("Ingrese un monto válido mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If txtNroComprobante.Text.Trim() = "" Then
            MessageBox.Show("El número de comprobante es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Registrar el cobro
        Dim c As New entCobro()
        c.IdTurno = idTurnoSeleccionado
        c.Monto = monto
        c.MetodoPago = cmbMetodoPago.Text
        c.NroComprobante = txtNroComprobante.Text.Trim()
        c.IdUsuarioCobra = IdUsuarioActual
        c.Observaciones = txtObservaciones.Text.Trim()

        Try
            If cDatos.Insertar(c) Then
                MessageBox.Show("El cobro se ha registrado exitosamente. A continuación se generará la vista previa del comprobante para su impresión.", "Cobro Registrado", MessageBoxButtons.OK, MessageBoxIcon.Information)
                
                ' Abrir cuadro de diálogo de impresión
                printPreviewCobro.WindowState = FormWindowState.Maximized
                printPreviewCobro.ShowDialog()

                CargarTurnosPendientes()
                LimpiarCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al guardar el cobro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub printDocCobro_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles printDocCobro.PrintPage
        Dim fTitulo As New Font("Segoe UI", 16, FontStyle.Bold)
        Dim fSub As New Font("Segoe UI", 12, FontStyle.Bold)
        Dim fSubRegular As New Font("Segoe UI", 12, FontStyle.Regular)
        Dim fText As New Font("Segoe UI", 10, FontStyle.Regular)
        Dim fTextBold As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim fFooter As New Font("Segoe UI", 8, FontStyle.Italic)

        Dim x As Integer = 50
        Dim y As Integer = 50
        Dim width As Integer = 750
        Dim pen As New Pen(Color.Black, 1)

        ' Encabezado
        e.Graphics.DrawString("CENTRO DE SALUD MBORORÉ", fTitulo, Brushes.DarkSlateGray, x + 200, y)
        y += 35
        e.Graphics.DrawString("Comprobante de Pago de Consulta Médica", fSub, Brushes.Black, x + 190, y)
        y += 30
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 15

        ' Detalles Factura
        e.Graphics.DrawString("Nro Comprobante: " & txtNroComprobante.Text, fTextBold, Brushes.Black, x, y)
        e.Graphics.DrawString("Fecha Emisión: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), fText, Brushes.Black, x + 400, y)
        y += 20
        e.Graphics.DrawString("Operador: " & UsuarioActual, fText, Brushes.Black, x, y)
        y += 25
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 15

        ' Datos Paciente
        e.Graphics.DrawString("DATOS DEL PACIENTE", fSub, Brushes.DarkSlateGray, x, y)
        y += 25
        e.Graphics.DrawString("Nombre completo: " & nombrePaciente, fText, Brushes.Black, x, y)
        e.Graphics.DrawString("DNI: " & dniPaciente, fText, Brushes.Black, x + 400, y)
        y += 20
        e.Graphics.DrawString("Obra Social: " & obraSocialPaciente, fText, Brushes.Black, x, y)
        y += 30
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 15

        ' Datos Consulta
        e.Graphics.DrawString("DETALLE DE LA PRESTACIÓN", fSub, Brushes.DarkSlateGray, x, y)
        y += 25
        e.Graphics.DrawString("Médico: Dr. " & nombreProfesional, fText, Brushes.Black, x, y)
        e.Graphics.DrawString("Especialidad: " & especialidadProfesional, fText, Brushes.Black, x + 400, y)
        y += 20
        e.Graphics.DrawString("Fecha de Atención: " & fechaTurno & " " & horaTurno, fText, Brushes.Black, x, y)
        y += 30
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 15

        ' Detalle del Cobro
        e.Graphics.DrawString("INFORMACIÓN FINANCIERA", fSub, Brushes.DarkSlateGray, x, y)
        y += 25
        e.Graphics.DrawString("Concepto: Consulta médica de salud mental y acompañamiento", fText, Brushes.Black, x, y)
        y += 20
        e.Graphics.DrawString("Método de Pago: " & cmbMetodoPago.Text, fTextBold, Brushes.Black, x, y)
        e.Graphics.DrawString("Total Cobrado: $" & Convert.ToDecimal(txtMonto.Text).ToString("N2"), fSub, Brushes.DarkGreen, x + 400, y)
        y += 30
        If Not String.IsNullOrEmpty(txtObservaciones.Text) Then
            e.Graphics.DrawString("Observaciones: " & txtObservaciones.Text, fText, Brushes.Black, x, y)
            y += 30
        End If
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 40

        ' Firmas
        e.Graphics.DrawString("____________________________", fText, Brushes.Black, x + 50, y)
        e.Graphics.DrawString("____________________________", fText, Brushes.Black, x + 450, y)
        y += 20
        e.Graphics.DrawString("Firma Cajero/Operador", fTextBold, Brushes.Black, x + 90, y)
        e.Graphics.DrawString("Firma Paciente/Recibí conforme", fTextBold, Brushes.Black, x + 470, y)
        y += 60

        ' Pie de página
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 10
        e.Graphics.DrawString("Este documento es un comprobante de simulación para evaluación académica.", fFooter, Brushes.Gray, x + 150, y)
        y += 15
        e.Graphics.DrawString("Sistema de Salud Mbororé - Posadas, Misiones", fFooter, Brushes.Gray, x + 250, y)
    End Sub
End Class
