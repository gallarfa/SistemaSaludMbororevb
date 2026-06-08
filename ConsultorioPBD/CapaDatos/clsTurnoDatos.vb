Imports MySql.Data.MySqlClient

Public Class clsTurnoDatos
    Public Function ListarTodos(Optional ByVal idProfesional As Integer = 0, Optional ByVal fecha As String = "", Optional ByVal idEspecialidad As Integer = 0) As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT t.id_turno, t.fecha, t.hora, t.estado, t.motivo_consulta, t.observaciones, " &
                               "pe.apellido AS ape_pac, pe.nombre AS nom_pac, pe.dni AS dni_pac, " &
                               "doc.matricula, pe_doc.apellido AS ape_doc, pe_doc.nombre AS nom_doc, e.nombre AS especialidad " &
                               "FROM turno t " &
                               "INNER JOIN paciente p ON t.id_paciente = p.id_paciente " &
                               "INNER JOIN persona pe ON p.id_persona = pe.id_persona " &
                               "INNER JOIN profesional doc ON t.id_profesional = doc.id_profesional " &
                               "INNER JOIN persona pe_doc ON doc.id_persona = pe_doc.id_persona " &
                               "INNER JOIN especialidad e ON doc.id_especialidad = e.id_especialidad " &
                               "WHERE 1=1 "
            
            If idProfesional > 0 Then
                sql &= "AND t.id_profesional = @id_doc "
            End If
            If Not String.IsNullOrEmpty(fecha) Then
                sql &= "AND t.fecha = @fecha "
            End If
            If idEspecialidad > 0 Then
                sql &= "AND doc.id_especialidad = @id_esp "
            End If
            
            sql &= "ORDER BY t.fecha, t.hora;"
            
            Dim cmd As New MySqlCommand(sql, conn)
            If idProfesional > 0 Then
                cmd.Parameters.AddWithValue("@id_doc", idProfesional)
            End If
            If Not String.IsNullOrEmpty(fecha) Then
                cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(fecha).ToString("yyyy-MM-dd"))
            End If
            If idEspecialidad > 0 Then
                cmd.Parameters.AddWithValue("@id_esp", idEspecialidad)
            End If
            
            Dim da As New MySqlDataAdapter(cmd)
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function ListarPorPaciente(ByVal idPaciente As Integer) As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT t.id_turno, t.fecha, t.hora, t.estado, t.motivo_consulta, t.observaciones, " &
                               "pe_doc.apellido AS ape_doc, pe_doc.nombre AS nom_doc, e.nombre AS especialidad " &
                               "FROM turno t " &
                               "INNER JOIN profesional doc ON t.id_profesional = doc.id_profesional " &
                               "INNER JOIN persona pe_doc ON doc.id_persona = pe_doc.id_persona " &
                               "INNER JOIN especialidad e ON doc.id_especialidad = e.id_especialidad " &
                               "WHERE t.id_paciente = @id_pac " &
                               "ORDER BY t.fecha DESC, t.hora DESC;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id_pac", idPaciente)
            Dim da As New MySqlDataAdapter(cmd)
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function Insertar(ByVal t As entTurno) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "INSERT INTO turno (id_paciente, id_profesional, fecha, hora, estado, motivo_consulta, solicitado_por, observaciones) " &
                               "VALUES (@id_pac, @id_prof, @fecha, @hora, @est, @mot, @sol, @obs);"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id_pac", t.IdPaciente)
            cmd.Parameters.AddWithValue("@id_prof", t.IdProfesional)
            cmd.Parameters.AddWithValue("@fecha", t.Fecha.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@hora", t.Hora)
            cmd.Parameters.AddWithValue("@est", t.Estado)
            cmd.Parameters.AddWithValue("@mot", t.MotivoConsulta)
            cmd.Parameters.AddWithValue("@sol", If(t.SolicitadoPor.HasValue, t.SolicitadoPor.Value, DBNull.Value))
            cmd.Parameters.AddWithValue("@obs", If(String.IsNullOrEmpty(t.Observaciones), DBNull.Value, t.Observaciones))
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function Modificar(ByVal t As entTurno) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "UPDATE turno SET id_paciente=@id_pac, id_profesional=@id_prof, fecha=@fecha, hora=@hora, estado=@est, motivo_consulta=@mot, observaciones=@obs WHERE id_turno=@id_turno;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id_pac", t.IdPaciente)
            cmd.Parameters.AddWithValue("@id_prof", t.IdProfesional)
            cmd.Parameters.AddWithValue("@fecha", t.Fecha.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@hora", t.Hora)
            cmd.Parameters.AddWithValue("@est", t.Estado)
            cmd.Parameters.AddWithValue("@mot", t.MotivoConsulta)
            cmd.Parameters.AddWithValue("@obs", If(String.IsNullOrEmpty(t.Observaciones), DBNull.Value, t.Observaciones))
            cmd.Parameters.AddWithValue("@id_turno", t.IdTurno)
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function CambiarEstado(ByVal idTurno As Integer, ByVal estado As String) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "UPDATE turno SET estado=@est WHERE id_turno=@id;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@est", estado)
            cmd.Parameters.AddWithValue("@id", idTurno)
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function ValidarDisponibilidad(ByVal idProfesional As Integer, ByVal fecha As Date, ByVal hora As String, Optional ByVal idTurnoExcluir As Integer = 0) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT COUNT(*) FROM turno WHERE id_profesional=@id_prof AND fecha=@fecha AND hora=@hora AND estado NOT IN ('Cancelado', 'No Asistió')"
            If idTurnoExcluir > 0 Then
                sql &= " AND id_turno <> @id_ex"
            End If
            
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id_prof", idProfesional)
            cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@hora", hora)
            If idTurnoExcluir > 0 Then
                cmd.Parameters.AddWithValue("@id_ex", idTurnoExcluir)
            End If
            
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return (count = 0) ' True si está disponible, False si ya está ocupado
        Catch ex As Exception
            Return False
        Finally
            conn.Close()
        End Try
    End Function

    Public Function Eliminar(ByVal idTurno As Integer) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "DELETE FROM turno WHERE id_turno=@id;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", idTurno)
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function
End Class
