Imports MySql.Data.MySqlClient

Public Class clsConsultaDatos
    Public Function InsertarOModificar(ByVal c As entConsulta) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Dim trans As MySqlTransaction = Nothing
        Try
            conn.Open()
            trans = conn.BeginTransaction()

            ' 1. Check if consulta already exists for this turn
            Dim sqlCheck As String = "SELECT COUNT(*) FROM consulta WHERE id_turno=@id_turno;"
            Dim cmdCheck As New MySqlCommand(sqlCheck, conn, trans)
            cmdCheck.Parameters.AddWithValue("@id_turno", c.IdTurno)
            Dim exists As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

            If exists > 0 Then
                ' Modificar
                Dim sqlUpdate As String = "UPDATE consulta SET sintomas=@sint, diagnostico_previo=@diag_p, tratamiento_anterior=@trat_a, motivo_consulta_detalle=@mot, medicacion_actual=@med, antecedentes_familiares=@ant, diagnostico=@diag, estudios_solicitados=@est, receta=@rec, observaciones=@obs " &
                                          "WHERE id_turno=@id_turno;"
                Dim cmdUp As New MySqlCommand(sqlUpdate, conn, trans)
                cmdUp.Parameters.AddWithValue("@sint", c.Sintomas)
                cmdUp.Parameters.AddWithValue("@diag_p", If(String.IsNullOrEmpty(c.DiagnosticoPrevio), DBNull.Value, c.DiagnosticoPrevio))
                cmdUp.Parameters.AddWithValue("@trat_a", If(String.IsNullOrEmpty(c.TratamientoAnterior), DBNull.Value, c.TratamientoAnterior))
                cmdUp.Parameters.AddWithValue("@mot", If(String.IsNullOrEmpty(c.MotivoConsultaDetalle), DBNull.Value, c.MotivoConsultaDetalle)) ' Map correctly or use MotivoConsultaDetalle
                cmdUp.Parameters.AddWithValue("@med", If(String.IsNullOrEmpty(c.MedicacionActual), DBNull.Value, c.MedicacionActual))
                cmdUp.Parameters.AddWithValue("@ant", If(String.IsNullOrEmpty(c.AntecedentesFamiliares), DBNull.Value, c.AntecedentesFamiliares))
                cmdUp.Parameters.AddWithValue("@diag", c.Diagnostico)
                cmdUp.Parameters.AddWithValue("@est", If(String.IsNullOrEmpty(c.EstudiosSolicitados), DBNull.Value, c.EstudiosSolicitados))
                cmdUp.Parameters.AddWithValue("@rec", If(String.IsNullOrEmpty(c.Receta), DBNull.Value, c.Receta))
                cmdUp.Parameters.AddWithValue("@obs", If(String.IsNullOrEmpty(c.Observaciones), DBNull.Value, c.Observaciones))
                cmdUp.Parameters.AddWithValue("@id_turno", c.IdTurno)
                cmdUp.ExecuteNonQuery()
            Else
                ' Insertar
                Dim sqlInsert As String = "INSERT INTO consulta (id_turno, sintomas, diagnostico_previo, tratamiento_anterior, motivo_consulta_detalle, medicacion_actual, antecedentes_familiares, diagnostico, estudios_solicitados, receta, observaciones) " &
                                          "VALUES (@id_turno, @sint, @diag_p, @trat_a, @mot, @med, @ant, @diag, @est, @rec, @obs);"
                Dim cmdIn As New MySqlCommand(sqlInsert, conn, trans)
                cmdIn.Parameters.AddWithValue("@id_turno", c.IdTurno)
                cmdIn.Parameters.AddWithValue("@sint", c.Sintomas)
                cmdIn.Parameters.AddWithValue("@diag_p", If(String.IsNullOrEmpty(c.DiagnosticoPrevio), DBNull.Value, c.DiagnosticoPrevio))
                cmdIn.Parameters.AddWithValue("@trat_a", If(String.IsNullOrEmpty(c.TratamientoAnterior), DBNull.Value, c.TratamientoAnterior))
                cmdIn.Parameters.AddWithValue("@mot", If(String.IsNullOrEmpty(c.MotivoConsultaDetalle), DBNull.Value, c.MotivoConsultaDetalle))
                cmdIn.Parameters.AddWithValue("@med", If(String.IsNullOrEmpty(c.MedicacionActual), DBNull.Value, c.MedicacionActual))
                cmdIn.Parameters.AddWithValue("@ant", If(String.IsNullOrEmpty(c.AntecedentesFamiliares), DBNull.Value, c.AntecedentesFamiliares))
                cmdIn.Parameters.AddWithValue("@diag", c.Diagnostico)
                cmdIn.Parameters.AddWithValue("@est", If(String.IsNullOrEmpty(c.EstudiosSolicitados), DBNull.Value, c.EstudiosSolicitados))
                cmdIn.Parameters.AddWithValue("@rec", If(String.IsNullOrEmpty(c.Receta), DBNull.Value, c.Receta))
                cmdIn.Parameters.AddWithValue("@obs", If(String.IsNullOrEmpty(c.Observaciones), DBNull.Value, c.Observaciones))
                cmdIn.ExecuteNonQuery()
            End If

            ' 2. Update status in Turno
            Dim sqlUpdateTurno As String = "UPDATE turno SET estado='Atendido' WHERE id_turno=@id_turno;"
            Dim cmdUpTurno As New MySqlCommand(sqlUpdateTurno, conn, trans)
            cmdUpTurno.Parameters.AddWithValue("@id_turno", c.IdTurno)
            cmdUpTurno.ExecuteNonQuery()

            trans.Commit()
            Return True
        Catch ex As Exception
            If trans IsNot Nothing Then trans.Rollback()
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function ObtenerPorTurno(ByVal idTurno As Integer) As entConsulta
        Dim c As New entConsulta()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT * FROM consulta WHERE id_turno = @id;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", idTurno)
            Using rd As MySqlDataReader = cmd.ExecuteReader()
                If rd.Read() Then
                    c.IdConsulta = Convert.ToInt32(rd("id_consulta"))
                    c.IdTurno = Convert.ToInt32(rd("id_turno"))
                    c.FechaConsulta = Convert.ToDateTime(rd("fecha_consulta"))
                    c.Sintomas = rd("sintomas").ToString()
                    c.DiagnosticoPrevio = rd("diagnostico_previo").ToString()
                    c.TratamientoAnterior = rd("tratamiento_anterior").ToString()
                    c.MotivoConsultaDetalle = rd("motivo_consulta_detalle").ToString()
                    c.MedicacionActual = rd("medicacion_actual").ToString()
                    c.AntecedentesFamiliares = rd("antecedentes_familiares").ToString()
                    c.Diagnostico = rd("diagnostico").ToString()
                    c.EstudiosSolicitados = rd("estudios_solicitados").ToString()
                    c.Receta = rd("receta").ToString()
                    c.Observaciones = rd("observaciones").ToString()
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return c
    End Function

    Public Function ListarHistorialPaciente(ByVal idPaciente As Integer) As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT c.id_consulta, c.fecha_consulta, c.sintomas, c.diagnostico, c.receta, c.estudios_solicitados, " &
                               "pe_doc.apellido AS ape_doc, pe_doc.nombre AS nom_doc, e.nombre AS especialidad " &
                               "FROM consulta c " &
                               "INNER JOIN turno t ON c.id_turno = t.id_turno " &
                               "INNER JOIN profesional doc ON t.id_profesional = doc.id_profesional " &
                               "INNER JOIN persona pe_doc ON doc.id_persona = pe_doc.id_persona " &
                               "INNER JOIN especialidad e ON doc.id_especialidad = e.id_especialidad " &
                               "WHERE t.id_paciente = @id_pac " &
                               "ORDER BY c.fecha_consulta DESC;"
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
End Class
