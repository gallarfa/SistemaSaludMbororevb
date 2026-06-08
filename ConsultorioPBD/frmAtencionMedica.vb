Imports MySql.Data.MySqlClient

Public Class frmAtencionMedica
    Private tDatos As New clsTurnoDatos()
    Private cDatos As New clsConsultaDatos()
    Private pDatos As New clsPacienteDatos()
    Private idTurnoSeleccionado As Integer = 0
    Private idPacienteSeleccionado As Integer = 0

    Private Sub frmAtencionMedica_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CargarAgendaDelDia()
        LimpiarCampos()
    End Sub

    Private Sub CargarAgendaDelDia()
        Try
            ' Listar los turnos asignados a este profesional para hoy y a futuro
            ' Usamos clsTurnoDatos.ListarTodos filtrando por el id_profesional del médico logueado
            Dim dt As DataTable = tDatos.ListarTodos(IdProfesionalActual)
            dgvAgenda.DataSource = dt

            ' Ocultar IDs
            If dgvAgenda.Columns.Contains("id_turno") Then dgvAgenda.Columns("id_turno").Visible = False
            If dgvAgenda.Columns.Contains("id_paciente") Then dgvAgenda.Columns("id_paciente").Visible = False
            If dgvAgenda.Columns.Contains("id_profesional") Then dgvAgenda.Columns("id_profesional").Visible = False

            ' Renombrar cabeceras
            dgvAgenda.Columns("fecha").HeaderText = "Fecha"
            dgvAgenda.Columns("hora").HeaderText = "Hora"
            dgvAgenda.Columns("estado").HeaderText = "Estado"
            dgvAgenda.Columns("ape_pac").HeaderText = "Apellido Paciente"
            dgvAgenda.Columns("nom_pac").HeaderText = "Nombre Paciente"
            dgvAgenda.Columns("motivo_consulta").HeaderText = "Motivo"

            dgvAgenda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MessageBox.Show("Error al cargar agenda médica: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvAgenda_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dgvAgenda.SelectionChanged
        If dgvAgenda.CurrentRow Is Nothing Then
            btnGuardar.Enabled = False
            Exit Sub
        End If

        idTurnoSeleccionado = Convert.ToInt32(dgvAgenda.CurrentRow.Cells("id_turno").Value)
        Dim estado As String = dgvAgenda.CurrentRow.Cells("estado").Value.ToString()

        ' Obtener datos del paciente
        Try
            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                Dim sql As String = "SELECT t.id_paciente, pe.apellido, pe.nombre, pe.dni, p.nro_historia_clinica, p.obra_social " &
                                    "FROM turno t " &
                                    "INNER JOIN paciente p ON t.id_paciente = p.id_paciente " &
                                    "INNER JOIN persona pe ON p.id_persona = pe.id_persona " &
                                    "WHERE t.id_turno = @id;"
                Using cmd As New MySqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@id", idTurnoSeleccionado)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            idPacienteSeleccionado = Convert.ToInt32(rd("id_paciente"))
                            lblPaciente.Text = "Paciente: " & rd("apellido").ToString() & ", " & rd("nombre").ToString() & " (HC: " & rd("nro_historia_clinica").ToString() & ")"
                            lblDni.Text = "DNI: " & rd("dni").ToString()
                            lblObraSocial.Text = "Obra Social: " & rd("obra_social").ToString()
                        End If
                    End Using
                End Using
            End Using

            ' Cargar evolución clínica anterior si ya fue atendido
            Dim c As entConsulta = cDatos.ObtenerPorTurno(idTurnoSeleccionado)
            If c IsNot Nothing AndAlso c.IdConsulta > 0 Then
                txtSintomas.Text = c.Sintomas
                txtDiagPrevio.Text = c.DiagnosticoPrevio
                txtTratAnt.Text = c.TratamientoAnterior
                txtMedActual.Text = c.MedicacionActual
                txtAntFam.Text = c.AntecedentesFamiliares
                txtDiagnostico.Text = c.Diagnostico
                txtEstudios.Text = c.EstudiosSolicitados
                txtReceta.Text = c.Receta
                txtObs.Text = c.Observaciones
            Else
                ' Si es nuevo, limpiar campos pero dejar listos para cargar
                txtSintomas.Clear()
                txtDiagPrevio.Clear()
                txtTratAnt.Clear()
                txtMedActual.Clear()
                txtAntFam.Clear()
                txtDiagnostico.Clear()
                txtEstudios.Clear()
                txtReceta.Clear()
                txtObs.Clear()
            End If

            ' Solo permitir guardar si no está Cancelado
            btnGuardar.Enabled = (estado <> "Cancelado")
        Catch ex As Exception
            MessageBox.Show("Error al cargar detalles de atención: " & ex.Message)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        lblPaciente.Text = "Paciente: Seleccione de la agenda"
        lblDni.Text = "DNI: -"
        lblObraSocial.Text = "Obra Social: -"
        txtSintomas.Clear()
        txtDiagPrevio.Clear()
        txtTratAnt.Clear()
        txtMedActual.Clear()
        txtAntFam.Clear()
        txtDiagnostico.Clear()
        txtEstudios.Clear()
        txtReceta.Clear()
        txtObs.Clear()
        idTurnoSeleccionado = 0
        idPacienteSeleccionado = 0
        btnGuardar.Enabled = False
    End Sub

    Private Sub btnGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGuardar.Click
        If idTurnoSeleccionado = 0 Then
            MessageBox.Show("Seleccione un turno de la agenda.")
            Exit Sub
        End If

        If txtSintomas.Text.Trim() = "" Or txtDiagnostico.Text.Trim() = "" Then
            MessageBox.Show("Los campos 'Síntomas' y 'Diagnóstico' son obligatorios para guardar la evolución médica.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim c As New entConsulta()
        c.IdTurno = idTurnoSeleccionado
        c.Sintomas = txtSintomas.Text.Trim()
        c.DiagnosticoPrevio = txtDiagPrevio.Text.Trim()
        c.TratamientoAnterior = txtTratAnt.Text.Trim()
        c.MotivoConsultaDetalle = dgvAgenda.CurrentRow.Cells("motivo_consulta").Value.ToString()
        c.MedicacionActual = txtMedActual.Text.Trim()
        c.AntecedentesFamiliares = txtAntFam.Text.Trim()
        c.Diagnostico = txtDiagnostico.Text.Trim()
        c.EstudiosSolicitados = txtEstudios.Text.Trim()
        c.Receta = txtReceta.Text.Trim()
        c.Observaciones = txtObs.Text.Trim()

        Try
            If cDatos.InsertarOModificar(c) Then
                MessageBox.Show("Atención clínica registrada correctamente. El turno se ha marcado como 'Atendido' y se actualizó la historia clínica del paciente.", "Atención Registrada", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarAgendaDelDia()
                LimpiarCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al guardar la consulta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
        dgvAgenda.ClearSelection()
    End Sub
End Class
