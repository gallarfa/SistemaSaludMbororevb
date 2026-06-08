Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class ComboBoxItem
    Public Property Value As Integer
    Public Property Text As String
    Public Sub New(ByVal val As Integer, ByVal txt As String)
        Value = val
        Text = txt
    End Sub
    Public Overrides Function ToString() As String
        Return Text
    End Function
End Class

Public Class frmReportes
    Private cDatos As New clsCobroDatos()
    Private tDatos As New clsTurnoDatos()
    
    ' Variables para impresión de Historial Clínico
    Private dniSeleccionado As String = ""
    Private nombreSeleccionado As String = ""
    Private hcSeleccionado As String = ""
    Private obraSeleccionada As String = ""
    Private dtHistorialImpresion As DataTable

    Private WithEvents printDocTurnos As New PrintDocument()

    Private Sub frmReportes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Configurar filtros de fechas por defecto (último mes)
        dtpTurnosDesde.Value = DateTime.Today.AddMonths(-1)
        dtpTurnosHasta.Value = DateTime.Today
        dtpFacDesde.Value = DateTime.Today.AddMonths(-1)
        dtpFacHasta.Value = DateTime.Today

        cmbMetodoPagoFilter.SelectedIndex = 0 ' "Todos"

        CargarComboProfesionales()
        LimpiarHistorialClinico()

        ' Agregar Botón Imprimir Turnos dinámicamente
        Dim btnPrintTurnos As New Button()
        btnPrintTurnos.Name = "btnPrintTurnos"
        btnPrintTurnos.Text = "Imprimir Reporte"
        btnPrintTurnos.Location = New Point(680, 15)
        btnPrintTurnos.Size = New Size(130, 32)
        btnPrintTurnos.BackColor = Color.DarkSlateGray
        btnPrintTurnos.ForeColor = Color.White
        btnPrintTurnos.FlatStyle = FlatStyle.Flat
        btnPrintTurnos.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        AddHandler btnPrintTurnos.Click, AddressOf btnPrintTurnos_Click
        tabTurnos.Controls.Add(btnPrintTurnos)
    End Sub

    Private Sub CargarComboProfesionales()
        Try
            cmbProfesional.Items.Clear()
            cmbProfesional.Items.Add(New ComboBoxItem(0, "-- Todos los Profesionales --"))

            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                Dim sql As String = "SELECT pr.id_profesional, pe.apellido, pe.nombre " & _
                                    "FROM profesional pr " & _
                                    "INNER JOIN persona pe ON pr.id_persona = pe.id_persona " & _
                                    "WHERE pr.activo = 1;"
                Using cmd As New MySqlCommand(sql, cn)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        While rd.Read()
                            Dim id As Integer = Convert.ToInt32(rd("id_profesional"))
                            Dim nombreCompleto As String = rd("apellido").ToString() & ", " & rd("nombre").ToString()
                            cmbProfesional.Items.Add(New ComboBoxItem(id, nombreCompleto))
                        End While
                    End Using
                End Using
            End Using

            cmbProfesional.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar profesionales: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========================================================
    ' REPORT 1: TURNOS POR PROFESIONAL
    ' ========================================================
    Private Sub btnBuscarTurnos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarTurnos.Click
        Try
            Dim selectedProf As ComboBoxItem = CType(cmbProfesional.SelectedItem, ComboBoxItem)
            Dim idProf As Integer = selectedProf.Value
            Dim desde As String = dtpTurnosDesde.Value.ToString("yyyy-MM-dd 00:00:00")
            Dim hasta As String = dtpTurnosHasta.Value.ToString("yyyy-MM-dd 23:59:59")

            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                Dim sql As String = "SELECT t.id_turno, t.fecha, t.hora, t.estado, t.motivo_consulta, " & _
                                    "pe.apellido AS ape_pac, pe.nombre AS nom_pac, pe.dni AS dni_pac, " & _
                                    "pe_doc.apellido AS ape_doc, pe_doc.nombre AS nom_doc, e.nombre AS especialidad " & _
                                    "FROM turno t " & _
                                    "INNER JOIN paciente p ON t.id_paciente = p.id_paciente " & _
                                    "INNER JOIN persona pe ON p.id_persona = pe.id_persona " & _
                                    "INNER JOIN profesional doc ON t.id_profesional = doc.id_profesional " & _
                                    "INNER JOIN persona pe_doc ON doc.id_persona = pe_doc.id_persona " & _
                                    "INNER JOIN especialidad e ON doc.id_especialidad = e.id_especialidad " & _
                                    "WHERE t.fecha >= @desde AND t.fecha <= @hasta "
                
                If idProf > 0 Then
                    sql &= "AND t.id_profesional = @id_prof "
                End If

                sql &= "ORDER BY t.fecha DESC, t.hora DESC;"

                Using cmd As New MySqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@desde", dtpTurnosDesde.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@hasta", dtpTurnosHasta.Value.ToString("yyyy-MM-dd"))
                    If idProf > 0 Then
                        cmd.Parameters.AddWithValue("@id_prof", idProf)
                    End If

                    Dim dt As New DataTable()
                    Dim da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                    dgvTurnos.DataSource = dt

                    ' Ocultar ID
                    If dgvTurnos.Columns.Contains("id_turno") Then dgvTurnos.Columns("id_turno").Visible = False

                    ' Renombrar
                    dgvTurnos.Columns("fecha").HeaderText = "Fecha"
                    dgvTurnos.Columns("hora").HeaderText = "Hora"
                    dgvTurnos.Columns("estado").HeaderText = "Estado"
                    dgvTurnos.Columns("motivo_consulta").HeaderText = "Motivo"
                    dgvTurnos.Columns("ape_pac").HeaderText = "Ap. Paciente"
                    dgvTurnos.Columns("nom_pac").HeaderText = "Nom. Paciente"
                    dgvTurnos.Columns("dni_pac").HeaderText = "DNI Paciente"
                    dgvTurnos.Columns("ape_doc").HeaderText = "Ap. Médico"
                    dgvTurnos.Columns("nom_doc").HeaderText = "Nom. Médico"
                    dgvTurnos.Columns("especialidad").HeaderText = "Especialidad"

                    dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al consultar turnos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========================================================
    ' REPORT 2: FACTURACIÓN Y CAJA
    ' ========================================================
    Private Sub btnBuscarFacturas_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarFacturas.Click
        Try
            Dim desde As String = dtpFacDesde.Value.ToString("yyyy-MM-dd")
            Dim hasta As String = dtpFacHasta.Value.ToString("yyyy-MM-dd")
            Dim metodo As String = cmbMetodoPagoFilter.Text
            If metodo = "Todos" Then metodo = ""

            Dim dt As DataTable = cDatos.ListarCobrosReporte(desde, hasta, metodo)
            dgvFacturacion.DataSource = dt

            ' Ocultar ID
            If dgvFacturacion.Columns.Contains("id_cobro") Then dgvFacturacion.Columns("id_cobro").Visible = False

            ' Renombrar
            dgvFacturacion.Columns("monto").HeaderText = "Monto ($)"
            dgvFacturacion.Columns("fecha_cobro").HeaderText = "Fecha Cobro"
            dgvFacturacion.Columns("metodo_pago").HeaderText = "Método Pago"
            dgvFacturacion.Columns("nro_comprobante").HeaderText = "Comprobante"
            dgvFacturacion.Columns("ape_pac").HeaderText = "Ap. Paciente"
            dgvFacturacion.Columns("nom_pac").HeaderText = "Nom. Paciente"
            dgvFacturacion.Columns("dni_pac").HeaderText = "DNI Paciente"
            dgvFacturacion.Columns("cobra_usuario").HeaderText = "Cajero"

            dgvFacturacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' Calcular Totales
            Dim total As Decimal = 0
            Dim totalEf As Decimal = 0
            Dim totalTar As Decimal = 0
            Dim totalTrans As Decimal = 0
            Dim totalOS As Decimal = 0

            For Each row As DataGridViewRow In dgvFacturacion.Rows
                Dim m As Decimal = Convert.ToDecimal(row.Cells("monto").Value)
                Dim met As String = row.Cells("metodo_pago").Value.ToString()
                total += m
                Select Case met
                    Case "Efectivo"
                        totalEf += m
                    Case "Tarjeta"
                        totalTar += m
                    Case "Transferencia"
                        totalTrans += m
                    Case "Obra Social"
                        totalOS += m
                End Select
            Next

            lblTotalRecaudado.Text = "TOTAL RECAUDADO: $ " & total.ToString("N2")
            lblTotalEfectivo.Text = "Efectivo: $ " & totalEf.ToString("N2")
            lblTotalTarjeta.Text = "Tarjeta: $ " & totalTar.ToString("N2")
            lblTotalTransferencia.Text = "Transferencia: $ " & totalTrans.ToString("N2")
            lblTotalObraSocial.Text = "Obra Social: $ " & totalOS.ToString("N2")

        Catch ex As Exception
            MessageBox.Show("Error al generar facturación: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========================================================
    ' REPORT 3: HISTORIAL CLÍNICO
    ' ========================================================
    Private Sub btnBuscarPaciente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarPaciente.Click
        Dim dni As String = txtDniPacienteHistorial.Text.Trim()
        If dni = "" Then
            MessageBox.Show("Ingrese un DNI de paciente para buscar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                
                ' Buscar datos del paciente
                Dim sqlPac As String = "SELECT p.id_paciente, pe.apellido, pe.nombre, pe.dni, p.nro_historia_clinica, p.obra_social " & _
                                      "FROM paciente p " & _
                                      "INNER JOIN persona pe ON p.id_persona = pe.id_persona " & _
                                      "WHERE pe.dni = @dni;"
                Using cmdPac As New MySqlCommand(sqlPac, cn)
                    cmdPac.Parameters.AddWithValue("@dni", dni)
                    Using rd As MySqlDataReader = cmdPac.ExecuteReader()
                        If rd.Read() Then
                            nombreSeleccionado = rd("apellido").ToString() & ", " & rd("nombre").ToString()
                            dniSeleccionado = rd("dni").ToString()
                            hcSeleccionado = rd("nro_historia_clinica").ToString()
                            obraSeleccionada = If(IsDBNull(rd("obra_social")), "Particular", rd("obra_social").ToString())

                            lblPacienteNombre.Text = "Paciente: " & nombreSeleccionado
                            lblPacienteDni.Text = "DNI: " & dniSeleccionado
                            lblPacienteHC.Text = "Nro. Hist. Clínica: " & hcSeleccionado
                            lblPacienteObra.Text = "Obra Social: " & obraSeleccionada
                        Else
                            MessageBox.Show("No se encontró ningún paciente con el DNI ingresado.", "Sin Resultados", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            LimpiarHistorialClinico()
                            Exit Sub
                        End If
                    End Using
                End Using

                ' Buscar Consultas / Historial Clínico
                Dim sqlCons As String = "SELECT c.fecha_consulta, c.sintomas, c.diagnostico, c.receta, c.estudios_solicitados, c.observaciones, " & _
                                       "pe_doc.apellido AS ape_doc, pe_doc.nombre AS nom_doc, e.nombre AS especialidad " & _
                                       "FROM consulta c " & _
                                       "INNER JOIN turno t ON c.id_turno = t.id_turno " & _
                                       "INNER JOIN paciente p ON t.id_paciente = p.id_paciente " & _
                                       "INNER JOIN persona pe ON p.id_persona = pe.id_persona " & _
                                       "INNER JOIN profesional doc ON t.id_profesional = doc.id_profesional " & _
                                       "INNER JOIN persona pe_doc ON doc.id_persona = pe_doc.id_persona " & _
                                       "INNER JOIN especialidad e ON doc.id_especialidad = e.id_especialidad " & _
                                       "WHERE pe.dni = @dni " & _
                                       "ORDER BY c.fecha_consulta DESC;"
                Using cmdCons As New MySqlCommand(sqlCons, cn)
                    cmdCons.Parameters.AddWithValue("@dni", dni)
                    dtHistorialImpresion = New DataTable()
                    Dim da As New MySqlDataAdapter(cmdCons)
                    da.Fill(dtHistorialImpresion)
                    dgvHistorial.DataSource = dtHistorialImpresion

                    ' Renombrar
                    dgvHistorial.Columns("fecha_consulta").HeaderText = "Fecha Atención"
                    dgvHistorial.Columns("sintomas").HeaderText = "Síntomas"
                    dgvHistorial.Columns("diagnostico").HeaderText = "Diagnóstico"
                    dgvHistorial.Columns("receta").HeaderText = "Receta"
                    dgvHistorial.Columns("estudios_solicitados").HeaderText = "Estudios"
                    dgvHistorial.Columns("observaciones").HeaderText = "Observaciones"
                    dgvHistorial.Columns("ape_doc").HeaderText = "Ap. Médico"
                    dgvHistorial.Columns("nom_doc").HeaderText = "Nom. Médico"
                    dgvHistorial.Columns("especialidad").HeaderText = "Especialidad"

                    dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using

            btnPrintHistorial.Enabled = True

        Catch ex As Exception
            MessageBox.Show("Error al consultar historial clínico: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LimpiarHistorialClinico()
        lblPacienteNombre.Text = "Paciente: -"
        lblPacienteDni.Text = "DNI: -"
        lblPacienteHC.Text = "Nro. Hist. Clínica: -"
        lblPacienteObra.Text = "Obra Social: -"
        dgvHistorial.DataSource = Nothing
        btnPrintHistorial.Enabled = False
        dniSeleccionado = ""
        nombreSeleccionado = ""
        hcSeleccionado = ""
        obraSeleccionada = ""
        dtHistorialImpresion = Nothing
    End Sub

    Private Sub btnPrintHistorial_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrintHistorial.Click
        If dtHistorialImpresion Is Nothing OrElse dtHistorialImpresion.Rows.Count = 0 Then
            MessageBox.Show("No hay historial disponible para imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            printPreviewHistorial.WindowState = FormWindowState.Maximized
            printPreviewHistorial.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Error al imprimir el historial clínico: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub printDocHistorial_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles printDocHistorial.PrintPage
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
        e.Graphics.DrawString("Reporte de Historia Clínica Electrónica", fSub, Brushes.Black, x + 195, y)
        y += 30
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 15

        ' Ficha del Paciente
        e.Graphics.DrawString("FICHADO DEL PACIENTE", fSub, Brushes.DarkSlateGray, x, y)
        y += 25
        e.Graphics.DrawString("Paciente: " & nombreSeleccionado, fTextBold, Brushes.Black, x, y)
        e.Graphics.DrawString("DNI: " & dniSeleccionado, fText, Brushes.Black, x + 400, y)
        y += 20
        e.Graphics.DrawString("Nro Historia Clínica: " & hcSeleccionado, fText, Brushes.Black, x, y)
        e.Graphics.DrawString("Obra Social: " & obraSeleccionada, fText, Brushes.Black, x + 400, y)
        y += 30
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 20

        ' Listar Consultas
        e.Graphics.DrawString("EVOLUCIONES CLÍNICAS REGISTRADAS", fSub, Brushes.DarkSlateGray, x, y)
        y += 30

        If dtHistorialImpresion IsNot Nothing Then
            For Each row As DataRow In dtHistorialImpresion.Rows
                Dim fecha As String = Convert.ToDateTime(row("fecha_consulta")).ToString("dd/MM/yyyy HH:mm")
                Dim drName As String = row("ape_doc").ToString() & ", " & row("nom_doc").ToString() & " (" & row("especialidad").ToString() & ")"
                Dim sintomas As String = row("sintomas").ToString()
                Dim diagnostico As String = row("diagnostico").ToString()
                Dim receta As String = row("receta").ToString()
                Dim estudios As String = row("estudios_solicitados").ToString()

                ' Comprobar si nos pasamos de la página
                If y > 950 Then
                    e.HasMorePages = True
                    Exit Sub
                End If

                e.Graphics.DrawString("Fecha de Atención: " & fecha, fTextBold, Brushes.Black, x, y)
                e.Graphics.DrawString("Médico: Dr. " & drName, fText, Brushes.Blue, x + 300, y)
                y += 20
                e.Graphics.DrawString("Síntomas: " & sintomas, fText, Brushes.Black, x + 20, y)
                y += 20
                e.Graphics.DrawString("Diagnóstico: " & diagnostico, fText, Brushes.Black, x + 20, y)
                y += 20
                If Not String.IsNullOrEmpty(receta) Then
                    e.Graphics.DrawString("Receta / Indicación: " & receta, fText, Brushes.Black, x + 20, y)
                    y += 20
                End If
                If Not String.IsNullOrEmpty(estudios) Then
                    e.Graphics.DrawString("Estudios Solicitados: " & estudios, fText, Brushes.Black, x + 20, y)
                    y += 20
                End If
                
                y += 10
                e.Graphics.DrawLine(new Pen(Color.LightGray, 1), x + 20, y, x + width, y)
                y += 25
            Next
        End If

        y += 20
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 10
        e.Graphics.DrawString("Este reporte de historia clínica es confidencial para uso exclusivo del personal de salud habilitado.", fFooter, Brushes.Gray, x + 100, y)
        y += 15
        e.Graphics.DrawString("Sistema de Salud Mbororé - Posadas, Misiones", fFooter, Brushes.Gray, x + 250, y)
    End Sub

    Private Sub btnPrintTurnos_Click(ByVal sender As Object, ByVal e As EventArgs)
        If dgvTurnos.Rows.Count = 0 Then
            MessageBox.Show("No hay turnos para imprimir. Realice una búsqueda primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            printPreviewHistorial.Document = printDocTurnos
            printPreviewHistorial.WindowState = FormWindowState.Maximized
            printPreviewHistorial.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Error al imprimir el reporte de turnos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub printDocTurnos_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) Handles printDocTurnos.PrintPage
        Dim fTitulo As New Font("Segoe UI", 16, FontStyle.Bold)
        Dim fSub As New Font("Segoe UI", 12, FontStyle.Bold)
        Dim fText As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim fTextBold As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim fFooter As New Font("Segoe UI", 8, FontStyle.Italic)

        Dim x As Integer = 50
        Dim y As Integer = 50
        Dim width As Integer = 750
        Dim pen As New Pen(Color.Black, 1)

        ' Encabezado
        e.Graphics.DrawString("CENTRO DE SALUD MBORORÉ", fTitulo, Brushes.DarkSlateGray, x + 200, y)
        y += 35
        e.Graphics.DrawString("Reporte General de Turnos Agendados", fSub, Brushes.Black, x + 195, y)
        y += 30
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 15

        ' Filtros y fecha
        Dim selectedProf As ComboBoxItem = CType(cmbProfesional.SelectedItem, ComboBoxItem)
        e.Graphics.DrawString("Profesional: " & selectedProf.Text, fTextBold, Brushes.Black, x, y)
        e.Graphics.DrawString("Fecha Emisión: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fText, Brushes.Black, x + 450, y)
        y += 20
        e.Graphics.DrawString("Rango de fechas: Desde " & dtpTurnosDesde.Value.ToString("dd/MM/yyyy") & " hasta " & dtpTurnosHasta.Value.ToString("dd/MM/yyyy"), fText, Brushes.Black, x, y)
        y += 30

        ' Cabecera de Tabla
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 5
        e.Graphics.DrawString("Fecha", fTextBold, Brushes.Black, x, y)
        e.Graphics.DrawString("Hora", fTextBold, Brushes.Black, x + 90, y)
        e.Graphics.DrawString("Paciente", fTextBold, Brushes.Black, x + 160, y)
        e.Graphics.DrawString("Médico", fTextBold, Brushes.Black, x + 380, y)
        e.Graphics.DrawString("Especialidad", fTextBold, Brushes.Black, x + 560, y)
        e.Graphics.DrawString("Estado", fTextBold, Brushes.Black, x + 680, y)
        y += 20
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 10

        ' Filas de Turnos
        For Each row As DataGridViewRow In dgvTurnos.Rows
            If y > 950 Then
                e.HasMorePages = True
                Exit Sub
            End If

            Dim fecha As String = Convert.ToDateTime(row.Cells("fecha").Value).ToString("dd/MM/yyyy")
            Dim hora As String = row.Cells("hora").Value.ToString()
            Dim pac As String = row.Cells("ape_pac").Value.ToString() & ", " & row.Cells("nom_pac").Value.ToString()
            Dim doc As String = row.Cells("ape_doc").Value.ToString() & ", " & row.Cells("nom_doc").Value.ToString()
            Dim esp As String = row.Cells("especialidad").Value.ToString()
            Dim est As String = row.Cells("estado").Value.ToString()

            ' Limitar largo del texto
            If pac.Length > 24 Then pac = pac.Substring(0, 22) & ".."
            If doc.Length > 20 Then doc = doc.Substring(0, 18) & ".."

            e.Graphics.DrawString(fecha, fText, Brushes.Black, x, y)
            e.Graphics.DrawString(hora, fText, Brushes.Black, x + 90, y)
            e.Graphics.DrawString(pac, fText, Brushes.Black, x + 160, y)
            e.Graphics.DrawString(doc, fText, Brushes.Black, x + 380, y)
            e.Graphics.DrawString(esp, fText, Brushes.Black, x + 560, y)
            e.Graphics.DrawString(est, fText, Brushes.Black, x + 680, y)
            y += 20
        Next

        y += 20
        e.Graphics.DrawLine(pen, x, y, x + width, y)
        y += 10
        e.Graphics.DrawString("Sistema de Salud Mbororé - Reporte académico de turnos. - Posadas, Misiones", fFooter, Brushes.Gray, x + 160, y)
    End Sub
End Class
