Imports MySql.Data.MySqlClient

Public Class frmTurnos
    Private tDatos As New clsTurnoDatos()
    Private pDatos As New clsPacienteDatos()
    Private prDatos As New clsProfesionalDatos()

    Private Sub frmTurnos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Cargar combo de horas
        CargarHoras()
        
        ' Cargar combo de estados
        CargarEstados()

        ' Cargar pacientes y profesionales en combos para alta
        CargarPacientes()
        CargarProfesionales()

        ' Cargar especialidades para filtrado
        CargarEspecialidadesFiltro()
        CargarProfesionalesFiltro()

        ' Restricciones según rol
        ConfigurarPorRol()

        ' Cargar turnos
        FiltrarTurnos()
    End Sub

    Private Sub ConfigurarPorRol()
        Select Case RolActual
            Case "Paciente"
                ' El paciente solo ve y edita lo suyo
                ' Ocultamos el ABM completo y forzamos el filtro a su idPaciente
                lblPacienteAlta.Visible = True
                cmbPaciente.SelectedValue = IdPacienteActual
                cmbPaciente.Enabled = False
                
                ' No puede cambiar de estado a mano (se crea Pendiente)
                cmbEstadoTurno.SelectedItem = "Pendiente"
                cmbEstadoTurno.Enabled = False
                
                btnEliminarTurno.Enabled = True ' Puede cancelar (eliminar)
            Case "Profesional"
                ' El médico solo ve su agenda, no puede dar de alta turnos
                gbAltaTurno.Enabled = False
                btnEliminarTurno.Enabled = False
                
                ' Forzar filtro de médico
                cmbFiltroMedico.SelectedValue = IdProfesionalActual
                cmbFiltroMedico.Enabled = False
            Case "Secretaria", "Administrador"
                ' Secretaria y Admin tienen acceso total
        End Select
    End Sub

    Private Sub CargarHoras()
        cmbHoraTurno.Items.Clear()
        For h As Integer = 8 To 18
            cmbHoraTurno.Items.Add(h.ToString("00") & ":00")
            cmbHoraTurno.Items.Add(h.ToString("00") & ":30")
        Next
    End Sub

    Private Sub CargarEstados()
        cmbEstadoTurno.Items.Clear()
        cmbEstadoTurno.Items.AddRange(New String() {"Pendiente", "Confirmado", "Cancelado", "No Asistió"})
        cmbEstadoTurno.SelectedIndex = 0
    End Sub

    Private Sub CargarPacientes()
        Try
            Dim dt As DataTable = pDatos.ListarTodos()
            
            ' Clonamos para agregar opción
            cmbPaciente.DataSource = dt
            cmbPaciente.DisplayMember = "apellido" ' En la consulta lo configuramos
            cmbPaciente.ValueMember = "id_paciente"
            cmbPaciente.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar pacientes: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarProfesionales()
        Try
            Dim dt As DataTable = prDatos.ListarTodos()
            cmbMedico.DataSource = dt
            cmbMedico.DisplayMember = "apellido"
            cmbMedico.ValueMember = "id_profesional"
            cmbMedico.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar médicos: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarEspecialidadesFiltro()
        Try
            Dim dt As DataTable = prDatos.ListarEspecialidades()
            Dim dr As DataRow = dt.NewRow()
            dr("id_especialidad") = 0
            dr("nombre") = "Todas"
            dt.Rows.InsertAt(dr, 0)

            cmbFiltroEspecialidad.DataSource = dt
            cmbFiltroEspecialidad.DisplayMember = "nombre"
            cmbFiltroEspecialidad.ValueMember = "id_especialidad"
            cmbFiltroEspecialidad.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar especialidades del filtro: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarProfesionalesFiltro()
        Try
            Dim dt As DataTable = prDatos.ListarTodos()
            Dim dr As DataRow = dt.NewRow()
            dr("id_profesional") = 0
            dr("apellido") = "Todos"
            dr("nombre") = ""
            dt.Rows.InsertAt(dr, 0)

            cmbFiltroMedico.DataSource = dt
            cmbFiltroMedico.DisplayMember = "apellido"
            cmbFiltroMedico.ValueMember = "id_profesional"
            cmbFiltroMedico.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar médicos del filtro: " & ex.Message)
        End Try
    End Sub

    Private Sub FiltrarTurnos()
        Dim idDoc As Integer = 0
        Dim idEsp As Integer = 0
        Dim fecha As String = ""

        If cmbFiltroMedico.SelectedValue IsNot Nothing Then
            idDoc = Convert.ToInt32(cmbFiltroMedico.SelectedValue)
        End If
        If cmbFiltroEspecialidad.SelectedValue IsNot Nothing Then
            idEsp = Convert.ToInt32(cmbFiltroEspecialidad.SelectedValue)
        End If
        If chkFiltroFecha.Checked Then
            fecha = dtpFiltroFecha.Value.ToString("yyyy-MM-dd")
        End If

        Try
            Dim dt As DataTable
            If RolActual = "Paciente" Then
                ' Mostrar solo turnos del paciente
                dt = tDatos.ListarPorPaciente(IdPacienteActual)
            Else
                ' Mostrar turnos generales según filtros
                dt = tDatos.ListarTodos(idDoc, fecha, idEsp)
            End If

            dgvTurnos.DataSource = dt

            ' Ocultar IDs en grilla
            If dgvTurnos.Columns.Contains("id_turno") Then dgvTurnos.Columns("id_turno").Visible = False
            If dgvTurnos.Columns.Contains("id_paciente") Then dgvTurnos.Columns("id_paciente").Visible = False
            If dgvTurnos.Columns.Contains("id_profesional") Then dgvTurnos.Columns("id_profesional").Visible = False
            
            ' Cambiar cabeceras
            If dgvTurnos.Columns.Contains("fecha") Then dgvTurnos.Columns("fecha").HeaderText = "Fecha"
            If dgvTurnos.Columns.Contains("hora") Then dgvTurnos.Columns("hora").HeaderText = "Hora"
            If dgvTurnos.Columns.Contains("estado") Then dgvTurnos.Columns("estado").HeaderText = "Estado"
            If dgvTurnos.Columns.Contains("motivo_consulta") Then dgvTurnos.Columns("motivo_consulta").HeaderText = "Motivo"
            If dgvTurnos.Columns.Contains("ape_pac") Then dgvTurnos.Columns("ape_pac").HeaderText = "Ape. Paciente"
            If dgvTurnos.Columns.Contains("nom_pac") Then dgvTurnos.Columns("nom_pac").HeaderText = "Nom. Paciente"
            If dgvTurnos.Columns.Contains("ape_doc") Then dgvTurnos.Columns("ape_doc").HeaderText = "Médico"
            If dgvTurnos.Columns.Contains("especialidad") Then dgvTurnos.Columns("especialidad").HeaderText = "Especialidad"

            dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MessageBox.Show("Error al filtrar turnos: " & ex.Message)
        End Try
    End Sub

    Private Sub btnFiltrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFiltrar.Click
        FiltrarTurnos()
    End Sub

    Private Sub btnGuardarTurno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGuardarTurno.Click
        If cmbPaciente.SelectedIndex = -1 Or cmbMedico.SelectedIndex = -1 Or cmbHoraTurno.SelectedIndex = -1 Then
            MessageBox.Show("Debe completar Paciente, Médico y Hora.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim t As New entTurno()
        t.IdPaciente = Convert.ToInt32(cmbPaciente.SelectedValue)
        t.IdProfesional = Convert.ToInt32(cmbMedico.SelectedValue)
        t.Fecha = dtpFechaTurno.Value
        t.Hora = cmbHoraTurno.SelectedItem.ToString()
        t.Estado = cmbEstadoTurno.SelectedItem.ToString()
        t.MotivoConsulta = txtMotivoTurno.Text.Trim()
        t.SolicitadoPor = IdUsuarioActual
        t.Observaciones = ""

        ' 1. Validar doble reserva (que el médico no esté reservado en esa hora)
        If Not tDatos.ValidarDisponibilidad(t.IdProfesional, t.Fecha, t.Hora) Then
            MessageBox.Show("El médico seleccionado ya tiene un turno reservado para la fecha y hora indicadas.", "Turno Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Insertar
        Try
            If tDatos.Insertar(t) Then
                MessageBox.Show("Turno agendado correctamente.")
                FiltrarTurnos()
                
                ' Resetear campos de alta
                txtMotivoTurno.Clear()
                cmbHoraTurno.SelectedIndex = -1
            End If
        Catch ex As Exception
            MessageBox.Show("Error al guardar turno: " & ex.Message)
        End Try
    End Sub

    Private Sub btnEliminarTurno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEliminarTurno.Click
        If dgvTurnos.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione un turno de la grilla para eliminar.")
            Exit Sub
        End If

        Dim idT As Integer = Convert.ToInt32(dgvTurnos.CurrentRow.Cells("id_turno").Value)
        Dim estado As String = dgvTurnos.CurrentRow.Cells("estado").Value.ToString()

        ' En rol Paciente, si ya está confirmado/atendido, no debería cancelarlo libremente
        If RolActual = "Paciente" And (estado = "Atendido" Or estado = "Cancelado") Then
            MessageBox.Show("No se puede cancelar un turno en estado '" & estado & "'.")
            Exit Sub
        End If

        Dim resp As DialogResult = MessageBox.Show("¿Está seguro de eliminar/cancelar este turno?", "Confirmar Cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resp = DialogResult.Yes Then
            Try
                If RolActual = "Paciente" Then
                    ' El paciente cancela cambiando estado a 'Cancelado'
                    tDatos.CambiarEstado(idT, "Cancelado")
                Else
                    ' Administrador/Secretaria eliminan físicamente
                    tDatos.Eliminar(idT)
                End If
                MessageBox.Show("Turno modificado/eliminado correctamente.")
                FiltrarTurnos()
            Catch ex As Exception
                MessageBox.Show("Error al eliminar turno: " & ex.Message)
            End Try
        End If
    End Sub
End Class