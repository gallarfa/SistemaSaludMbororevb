Imports MySql.Data.MySqlClient

Public Class clsCobroDatos
    Public Function Insertar(ByVal c As entCobro) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Dim trans As MySqlTransaction = Nothing
        Try
            conn.Open()
            trans = conn.BeginTransaction()

            ' 1. Insertar Cobro
            Dim sql As String = "INSERT INTO cobro (id_turno, monto, metodo_pago, nro_comprobante, id_usuario_cobra, observaciones) " &
                               "VALUES (@id_turno, @monto, @metodo, @nro, @id_usr, @obs);"
            Dim cmd As New MySqlCommand(sql, conn, trans)
            cmd.Parameters.AddWithValue("@id_turno", c.IdTurno)
            cmd.Parameters.AddWithValue("@monto", c.Monto)
            cmd.Parameters.AddWithValue("@metodo", c.MetodoPago)
            cmd.Parameters.AddWithValue("@nro", If(String.IsNullOrEmpty(c.NroComprobante), DBNull.Value, c.NroComprobante))
            cmd.Parameters.AddWithValue("@id_usr", c.IdUsuarioCobra)
            cmd.Parameters.AddWithValue("@obs", If(String.IsNullOrEmpty(c.Observaciones), DBNull.Value, c.Observaciones))
            cmd.ExecuteNonQuery()

            ' 2. Actualizar estado del turno a 'Confirmado' (o dejarlo en 'Atendido', pero a nivel de cobro suele estar Atendido)
            ' No es estrictamente obligatorio cambiar el estado del turno, pero podemos registrar el pago.
            
            trans.Commit()
            Return True
        Catch ex As Exception
            If trans IsNot Nothing Then trans.Rollback()
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function ObtenerPorTurno(ByVal idTurno As Integer) As entCobro
        Dim c As New entCobro()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT * FROM cobro WHERE id_turno = @id;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", idTurno)
            Using rd As MySqlDataReader = cmd.ExecuteReader()
                If rd.Read() Then
                    c.IdCobro = Convert.ToInt32(rd("id_cobro"))
                    c.IdTurno = Convert.ToInt32(rd("id_turno"))
                    c.Monto = Convert.ToDecimal(rd("monto"))
                    c.FechaCobro = Convert.ToDateTime(rd("fecha_cobro"))
                    c.MetodoPago = rd("metodo_pago").ToString()
                    c.NroComprobante = rd("nro_comprobante").ToString()
                    c.IdUsuarioCobra = Convert.ToInt32(rd("id_usuario_cobra"))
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

    Public Function ListarCobrosReporte(Optional ByVal fechaDesde As String = "", Optional ByVal fechaHasta As String = "", Optional ByVal metodoPago As String = "") As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT c.id_cobro, c.monto, c.fecha_cobro, c.metodo_pago, c.nro_comprobante, " &
                               "pe.apellido AS ape_pac, pe.nombre AS nom_pac, pe.dni AS dni_pac, " &
                               "u.nombre_usuario AS cobra_usuario " &
                               "FROM cobro c " &
                               "INNER JOIN turno t ON c.id_turno = t.id_turno " &
                               "INNER JOIN paciente p ON t.id_paciente = p.id_paciente " &
                               "INNER JOIN persona pe ON p.id_persona = pe.id_persona " &
                               "INNER JOIN usuario u ON c.id_usuario_cobra = u.id_usuario " &
                               "WHERE 1=1 "
            
            If Not String.IsNullOrEmpty(fechaDesde) Then
                sql &= "AND c.fecha_cobro >= @desde "
            End If
            If Not String.IsNullOrEmpty(fechaHasta) Then
                sql &= "AND c.fecha_cobro <= @hasta "
            End If
            If Not String.IsNullOrEmpty(metodoPago) Then
                sql &= "AND c.metodo_pago = @metodo "
            End If
            
            sql &= "ORDER BY c.fecha_cobro DESC;"
            
            Dim cmd As New MySqlCommand(sql, conn)
            If Not String.IsNullOrEmpty(fechaDesde) Then
                cmd.Parameters.AddWithValue("@desde", Convert.ToDateTime(fechaDesde).ToString("yyyy-MM-dd 00:00:00"))
            End If
            If Not String.IsNullOrEmpty(fechaHasta) Then
                cmd.Parameters.AddWithValue("@hasta", Convert.ToDateTime(fechaHasta).ToString("yyyy-MM-dd 23:59:59"))
            End If
            If Not String.IsNullOrEmpty(metodoPago) Then
                cmd.Parameters.AddWithValue("@metodo", metodoPago)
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

    Public Function GenerarComprobanteDetalle(ByVal idTurno As Integer) As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT t.fecha, t.hora, t.motivo_consulta, " &
                               "pe.apellido AS ape_pac, pe.nombre AS nom_pac, pe.dni AS dni_pac, p.nro_historia_clinica, p.obra_social, " &
                               "pe_doc.apellido AS ape_doc, pe_doc.nombre AS nom_doc, e.nombre AS especialidad, " &
                               "c.monto, c.fecha_cobro, c.metodo_pago, c.nro_comprobante " &
                               "FROM cobro c " &
                               "INNER JOIN turno t ON c.id_turno = t.id_turno " &
                               "INNER JOIN paciente p ON t.id_paciente = p.id_paciente " &
                               "INNER JOIN persona pe ON p.id_persona = pe.id_persona " &
                               "INNER JOIN profesional doc ON t.id_profesional = doc.id_profesional " &
                               "INNER JOIN persona pe_doc ON doc.id_persona = pe_doc.id_persona " &
                               "INNER JOIN especialidad e ON doc.id_especialidad = e.id_especialidad " &
                               "WHERE c.id_turno = @id_turno;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id_turno", idTurno)
            Dim da As New MySqlDataAdapter(cmd)
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function ObtenerTurnosPendientesDeCobro() As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT t.id_turno, t.fecha, t.hora, t.estado, t.motivo_consulta, " & _
                               "pe.apellido AS ape_pac, pe.nombre AS nom_pac, pe.dni AS dni_pac, " & _
                               "pe_doc.apellido AS ape_doc, pe_doc.nombre AS nom_doc, e.nombre AS especialidad " & _
                               "FROM turno t " & _
                               "INNER JOIN paciente p ON t.id_paciente = p.id_paciente " & _
                               "INNER JOIN persona pe ON p.id_persona = pe.id_persona " & _
                               "INNER JOIN profesional doc ON t.id_profesional = doc.id_profesional " & _
                               "INNER JOIN persona pe_doc ON doc.id_persona = pe_doc.id_persona " & _
                               "INNER JOIN especialidad e ON doc.id_especialidad = e.id_especialidad " & _
                               "LEFT JOIN cobro c ON t.id_turno = c.id_turno " & _
                               "WHERE c.id_cobro IS NULL AND t.estado IN ('Atendido', 'Confirmado') " & _
                               "ORDER BY t.fecha DESC, t.hora DESC;"
            Dim cmd As New MySqlCommand(sql, conn)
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
