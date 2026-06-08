Imports MySql.Data.MySqlClient

Public Class clsPacienteDatos
    Public Function Insertar(ByVal pers As entPersona, ByVal pac As entPaciente, ByVal aco As entAcompanante) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Dim trans As MySqlTransaction = Nothing

        Try
            conn.Open()
            trans = conn.BeginTransaction()

            ' 1. Insertar Persona
            Dim sqlPersona As String = "INSERT INTO persona (dni, apellido, nombre, fecha_nacimiento, lugar_nacimiento, sexo, telefono, email, direccion, profesion_ocupacion, estado_civil, foto, foto_tipo) " &
                                       "VALUES (@dni, @ape, @nom, @fec, @lug, @sex, @tel, @email, @dir, @prof, @est, @foto, @foto_tipo);"
            Dim cmdPers As New MySqlCommand(sqlPersona, conn, trans)
            cmdPers.Parameters.AddWithValue("@dni", pers.Dni)
            cmdPers.Parameters.AddWithValue("@ape", pers.Apellido)
            cmdPers.Parameters.AddWithValue("@nom", pers.Nombre)
            cmdPers.Parameters.AddWithValue("@fec", If(pers.FechaNacimiento = Nothing, DBNull.Value, pers.FechaNacimiento))
            cmdPers.Parameters.AddWithValue("@lug", If(String.IsNullOrEmpty(pers.LugarNacimiento), DBNull.Value, pers.LugarNacimiento))
            cmdPers.Parameters.AddWithValue("@sex", pers.Sexo)
            cmdPers.Parameters.AddWithValue("@tel", If(String.IsNullOrEmpty(pers.Telefono), DBNull.Value, pers.Telefono))
            cmdPers.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(pers.Email), DBNull.Value, pers.Email))
            cmdPers.Parameters.AddWithValue("@dir", If(String.IsNullOrEmpty(pers.Direccion), DBNull.Value, pers.Direccion))
            cmdPers.Parameters.AddWithValue("@prof", If(String.IsNullOrEmpty(pers.ProfesionOcupacion), DBNull.Value, pers.ProfesionOcupacion))
            cmdPers.Parameters.AddWithValue("@est", If(String.IsNullOrEmpty(pers.EstadoCivil), DBNull.Value, pers.EstadoCivil))
            cmdPers.Parameters.AddWithValue("@foto", If(pers.Foto Is Nothing, DBNull.Value, pers.Foto))
            cmdPers.Parameters.AddWithValue("@foto_tipo", If(String.IsNullOrEmpty(pers.FotoTipo), DBNull.Value, pers.FotoTipo))

            cmdPers.ExecuteNonQuery()
            Dim idPersona As Integer = Convert.ToInt32(cmdPers.LastInsertedId)

            ' 2. Insertar Paciente
            Dim sqlPaciente As String = "INSERT INTO paciente (id_persona, nro_historia_clinica, obra_social, plan, nro_afiliado, terminos_aceptados, datos_investigacion, activo) " &
                                        "VALUES (@id_pers, @hc, @os, @plan, @nro_af, @term, @inv, @act);"
            Dim cmdPac As New MySqlCommand(sqlPaciente, conn, trans)
            cmdPac.Parameters.AddWithValue("@id_pers", idPersona)
            cmdPac.Parameters.AddWithValue("@hc", pac.NroHistoriaClinica)
            cmdPac.Parameters.AddWithValue("@os", If(String.IsNullOrEmpty(pac.ObraSocial), DBNull.Value, pac.ObraSocial))
            cmdPac.Parameters.AddWithValue("@plan", If(String.IsNullOrEmpty(pac.Plan), DBNull.Value, pac.Plan))
            cmdPac.Parameters.AddWithValue("@nro_af", If(String.IsNullOrEmpty(pac.NroAfiliado), DBNull.Value, pac.NroAfiliado))
            cmdPac.Parameters.AddWithValue("@term", pac.TerminosAceptados)
            cmdPac.Parameters.AddWithValue("@inv", pac.DatosInvestigacion)
            cmdPac.Parameters.AddWithValue("@act", pac.Activo)

            cmdPac.ExecuteNonQuery()
            Dim idPaciente As Integer = Convert.ToInt32(cmdPac.LastInsertedId)

            ' 3. Insertar Acompañante (si se ingresó DNI o nombre)
            If aco IsNot Nothing AndAlso (Not String.IsNullOrEmpty(aco.Nombre) Or Not String.IsNullOrEmpty(aco.Dni)) Then
                Dim sqlAco As String = "INSERT INTO acompanante (id_paciente, parentesco, nombre, apellido, dni, domicilio, telefono, telefono_emergencia, contacto_emergencia_nombre, vino_con_policia) " &
                                       "VALUES (@id_pac, @parent, @nom_ac, @ape_ac, @dni_ac, @dom_ac, @tel_ac, @tel_em, @cont_em, @pol);"
                Dim cmdAco As New MySqlCommand(sqlAco, conn, trans)
                cmdAco.Parameters.AddWithValue("@id_pac", idPaciente)
                cmdAco.Parameters.AddWithValue("@parent", If(String.IsNullOrEmpty(aco.Parentesco), DBNull.Value, aco.Parentesco))
                cmdAco.Parameters.AddWithValue("@nom_ac", If(String.IsNullOrEmpty(aco.Nombre), DBNull.Value, aco.Nombre))
                cmdAco.Parameters.AddWithValue("@ape_ac", If(String.IsNullOrEmpty(aco.Apellido), DBNull.Value, aco.Apellido))
                cmdAco.Parameters.AddWithValue("@dni_ac", If(String.IsNullOrEmpty(aco.Dni), DBNull.Value, aco.Dni))
                cmdAco.Parameters.AddWithValue("@dom_ac", If(String.IsNullOrEmpty(aco.Domicilio), DBNull.Value, aco.Domicilio))
                cmdAco.Parameters.AddWithValue("@tel_ac", If(String.IsNullOrEmpty(aco.Telefono), DBNull.Value, aco.Telefono))
                cmdAco.Parameters.AddWithValue("@tel_em", If(String.IsNullOrEmpty(aco.TelefonoEmergencia), DBNull.Value, aco.TelefonoEmergencia))
                cmdAco.Parameters.AddWithValue("@cont_em", If(String.IsNullOrEmpty(aco.ContactoEmergenciaNombre), DBNull.Value, aco.ContactoEmergenciaNombre))
                cmdAco.Parameters.AddWithValue("@pol", aco.VinoConPolicia)

                cmdAco.ExecuteNonQuery()
            End If

            trans.Commit()
            Return True
        Catch ex As Exception
            If trans IsNot Nothing Then trans.Rollback()
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function Modificar(ByVal pers As entPersona, ByVal pac As entPaciente, ByVal aco As entAcompanante) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Dim trans As MySqlTransaction = Nothing

        Try
            conn.Open()
            trans = conn.BeginTransaction()

            ' 1. Modificar Paciente
            Dim sqlPaciente As String = "UPDATE paciente SET obra_social=@os, plan=@plan, nro_afiliado=@nro_af, terminos_aceptados=@term, datos_investigacion=@inv, activo=@act WHERE id_paciente=@id_pac;"
            Dim cmdPac As New MySqlCommand(sqlPaciente, conn, trans)
            cmdPac.Parameters.AddWithValue("@os", If(String.IsNullOrEmpty(pac.ObraSocial), DBNull.Value, pac.ObraSocial))
            cmdPac.Parameters.AddWithValue("@plan", If(String.IsNullOrEmpty(pac.Plan), DBNull.Value, pac.Plan))
            cmdPac.Parameters.AddWithValue("@nro_af", If(String.IsNullOrEmpty(pac.NroAfiliado), DBNull.Value, pac.NroAfiliado))
            cmdPac.Parameters.AddWithValue("@term", pac.TerminosAceptados)
            cmdPac.Parameters.AddWithValue("@inv", pac.DatosInvestigacion)
            cmdPac.Parameters.AddWithValue("@act", pac.Activo)
            cmdPac.Parameters.AddWithValue("@id_pac", pac.IdPaciente)
            cmdPac.ExecuteNonQuery()

            ' 2. Modificar Persona
            Dim sqlPersona As String = "UPDATE persona SET dni=@dni, apellido=@ape, nombre=@nom, fecha_nacimiento=@fec, lugar_nacimiento=@lug, sexo=@sex, telefono=@tel, email=@email, direccion=@dir, profesion_ocupacion=@prof, estado_civil=@est " &
                                       (If(pers.Foto IsNot Nothing, ", foto=@foto, foto_tipo=@foto_tipo ", "")) &
                                       "WHERE id_persona=@id_pers;"
            Dim cmdPers As New MySqlCommand(sqlPersona, conn, trans)
            cmdPers.Parameters.AddWithValue("@dni", pers.Dni)
            cmdPers.Parameters.AddWithValue("@ape", pers.Apellido)
            cmdPers.Parameters.AddWithValue("@nom", pers.Nombre)
            cmdPers.Parameters.AddWithValue("@fec", If(pers.FechaNacimiento = Nothing, DBNull.Value, pers.FechaNacimiento))
            cmdPers.Parameters.AddWithValue("@lug", If(String.IsNullOrEmpty(pers.LugarNacimiento), DBNull.Value, pers.LugarNacimiento))
            cmdPers.Parameters.AddWithValue("@sex", pers.Sexo)
            cmdPers.Parameters.AddWithValue("@tel", If(String.IsNullOrEmpty(pers.Telefono), DBNull.Value, pers.Telefono))
            cmdPers.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(pers.Email), DBNull.Value, pers.Email))
            cmdPers.Parameters.AddWithValue("@dir", If(String.IsNullOrEmpty(pers.Direccion), DBNull.Value, pers.Direccion))
            cmdPers.Parameters.AddWithValue("@prof", If(String.IsNullOrEmpty(pers.ProfesionOcupacion), DBNull.Value, pers.ProfesionOcupacion))
            cmdPers.Parameters.AddWithValue("@est", If(String.IsNullOrEmpty(pers.EstadoCivil), DBNull.Value, pers.EstadoCivil))
            cmdPers.Parameters.AddWithValue("@id_pers", pac.IdPersona)
            If pers.Foto IsNot Nothing Then
                cmdPers.Parameters.AddWithValue("@foto", pers.Foto)
                cmdPers.Parameters.AddWithValue("@foto_tipo", pers.FotoTipo)
            End If
            cmdPers.ExecuteNonQuery()

            ' 3. Modificar/Insertar Acompañante
            Dim sqlCheckAco As String = "SELECT COUNT(*) FROM acompanante WHERE id_paciente=@id_pac;"
            Dim cmdCheck As New MySqlCommand(sqlCheckAco, conn, trans)
            cmdCheck.Parameters.AddWithValue("@id_pac", pac.IdPaciente)
            Dim existsAco As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

            If existsAco > 0 Then
                Dim sqlUpdateAco As String = "UPDATE acompanante SET parentesco=@parent, nombre=@nom_ac, apellido=@ape_ac, dni=@dni_ac, domicilio=@dom_ac, telefono=@tel_ac, telefono_emergencia=@tel_em, contacto_emergencia_nombre=@cont_em, vino_con_policia=@pol WHERE id_paciente=@id_pac;"
                Dim cmdAco As New MySqlCommand(sqlUpdateAco, conn, trans)
                cmdAco.Parameters.AddWithValue("@parent", If(String.IsNullOrEmpty(aco.Parentesco), DBNull.Value, aco.Parentesco))
                cmdAco.Parameters.AddWithValue("@nom_ac", If(String.IsNullOrEmpty(aco.Nombre), DBNull.Value, aco.Nombre))
                cmdAco.Parameters.AddWithValue("@ape_ac", If(String.IsNullOrEmpty(aco.Apellido), DBNull.Value, aco.Apellido))
                cmdAco.Parameters.AddWithValue("@dni_ac", If(String.IsNullOrEmpty(aco.Dni), DBNull.Value, aco.Dni))
                cmdAco.Parameters.AddWithValue("@dom_ac", If(String.IsNullOrEmpty(aco.Domicilio), DBNull.Value, aco.Domicilio))
                cmdAco.Parameters.AddWithValue("@tel_ac", If(String.IsNullOrEmpty(aco.Telefono), DBNull.Value, aco.Telefono))
                cmdAco.Parameters.AddWithValue("@tel_em", If(String.IsNullOrEmpty(aco.TelefonoEmergencia), DBNull.Value, aco.TelefonoEmergencia))
                cmdAco.Parameters.AddWithValue("@cont_em", If(String.IsNullOrEmpty(aco.ContactoEmergenciaNombre), DBNull.Value, aco.ContactoEmergenciaNombre))
                cmdAco.Parameters.AddWithValue("@pol", aco.VinoConPolicia)
                cmdAco.Parameters.AddWithValue("@id_pac", pac.IdPaciente)
                cmdAco.ExecuteNonQuery()
            ElseIf aco IsNot Nothing AndAlso (Not String.IsNullOrEmpty(aco.Nombre) Or Not String.IsNullOrEmpty(aco.Dni)) Then
                Dim sqlInsertAco As String = "INSERT INTO acompanante (id_paciente, parentesco, nombre, apellido, dni, domicilio, telefono, telefono_emergencia, contacto_emergencia_nombre, vino_con_policia) " &
                                             "VALUES (@id_pac, @parent, @nom_ac, @ape_ac, @dni_ac, @dom_ac, @tel_ac, @tel_em, @cont_em, @pol);"
                Dim cmdAco As New MySqlCommand(sqlInsertAco, conn, trans)
                cmdAco.Parameters.AddWithValue("@id_pac", pac.IdPaciente)
                cmdAco.Parameters.AddWithValue("@parent", If(String.IsNullOrEmpty(aco.Parentesco), DBNull.Value, aco.Parentesco))
                cmdAco.Parameters.AddWithValue("@nom_ac", If(String.IsNullOrEmpty(aco.Nombre), DBNull.Value, aco.Nombre))
                cmdAco.Parameters.AddWithValue("@ape_ac", If(String.IsNullOrEmpty(aco.Apellido), DBNull.Value, aco.Apellido))
                cmdAco.Parameters.AddWithValue("@dni_ac", If(String.IsNullOrEmpty(aco.Dni), DBNull.Value, aco.Dni))
                cmdAco.Parameters.AddWithValue("@dom_ac", If(String.IsNullOrEmpty(aco.Domicilio), DBNull.Value, aco.Domicilio))
                cmdAco.Parameters.AddWithValue("@tel_ac", If(String.IsNullOrEmpty(aco.Telefono), DBNull.Value, aco.Telefono))
                cmdAco.Parameters.AddWithValue("@tel_em", If(String.IsNullOrEmpty(aco.TelefonoEmergencia), DBNull.Value, aco.TelefonoEmergencia))
                cmdAco.Parameters.AddWithValue("@cont_em", If(String.IsNullOrEmpty(aco.ContactoEmergenciaNombre), DBNull.Value, aco.ContactoEmergenciaNombre))
                cmdAco.Parameters.AddWithValue("@pol", aco.VinoConPolicia)
                cmdAco.ExecuteNonQuery()
            End If

            trans.Commit()
            Return True
        Catch ex As Exception
            If trans IsNot Nothing Then trans.Rollback()
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function Eliminar(ByVal idPaciente As Integer, ByVal idPersona As Integer) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            ' Al borrar la persona se borra en cascada el paciente y acompañante por la FK ON DELETE CASCADE
            Dim sql As String = "DELETE FROM persona WHERE id_persona=@id_pers;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id_pers", idPersona)
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function ListarTodos() As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT p.id_paciente, p.id_persona, p.nro_historia_clinica, pe.apellido, pe.nombre, pe.dni, pe.telefono, pe.email, pe.direccion, p.obra_social, p.fecha_registro, p.activo " &
                               "FROM paciente p INNER JOIN persona pe ON p.id_persona = pe.id_persona ORDER BY pe.apellido, pe.nombre;"
            Dim da As New MySqlDataAdapter(sql, conn)
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function Buscar(ByVal termino As String) As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT p.id_paciente, p.id_persona, p.nro_historia_clinica, pe.apellido, pe.nombre, pe.dni, pe.telefono, pe.email, pe.direccion, p.obra_social, p.fecha_registro, p.activo " &
                               "FROM paciente p INNER JOIN persona pe ON p.id_persona = pe.id_persona " &
                               "WHERE pe.nombre LIKE @term OR pe.apellido LIKE @term OR pe.dni LIKE @term OR p.nro_historia_clinica LIKE @term " &
                               "ORDER BY pe.apellido, pe.nombre;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@term", "%" & termino & "%")
            Dim da As New MySqlDataAdapter(cmd)
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function ObtenerPorId(ByVal idPaciente As Integer, ByRef pers As entPersona, ByRef pac As entPaciente, ByRef aco As entAcompanante) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            ' Obtener persona y paciente
            Dim sql As String = "SELECT p.id_paciente, p.id_persona, p.nro_historia_clinica, p.obra_social, p.plan, p.nro_afiliado, p.fecha_registro, p.terminos_aceptados, p.datos_investigacion, p.activo, " &
                               "pe.dni, pe.apellido, pe.nombre, pe.fecha_nacimiento, pe.lugar_nacimiento, pe.sexo, pe.telefono, pe.email, pe.direccion, pe.profesion_ocupacion, pe.estado_civil, pe.foto, pe.foto_tipo " &
                               "FROM paciente p INNER JOIN persona pe ON p.id_persona = pe.id_persona WHERE p.id_paciente = @id;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", idPaciente)
            
            Using rd As MySqlDataReader = cmd.ExecuteReader()
                If rd.Read() Then
                    pac.IdPaciente = Convert.ToInt32(rd("id_paciente"))
                    pac.IdPersona = Convert.ToInt32(rd("id_persona"))
                    pac.NroHistoriaClinica = rd("nro_historia_clinica").ToString()
                    pac.ObraSocial = rd("obra_social").ToString()
                    pac.Plan = rd("plan").ToString()
                    pac.NroAfiliado = rd("nro_afiliado").ToString()
                    pac.FechaRegistro = Convert.ToDateTime(rd("fecha_registro"))
                    pac.TerminosAceptados = Convert.ToBoolean(rd("terminos_aceptados"))
                    pac.DatosInvestigacion = Convert.ToBoolean(rd("datos_investigacion"))
                    pac.Activo = Convert.ToBoolean(rd("activo"))

                    pers.IdPersona = pac.IdPersona
                    pers.Dni = rd("dni").ToString()
                    pers.Apellido = rd("apellido").ToString()
                    pers.Nombre = rd("nombre").ToString()
                    pers.FechaNacimiento = If(IsDBNull(rd("fecha_nacimiento")), Nothing, Convert.ToDateTime(rd("fecha_nacimiento")))
                    pers.LugarNacimiento = rd("lugar_nacimiento").ToString()
                    pers.Sexo = rd("sexo").ToString()
                    pers.Telefono = rd("telefono").ToString()
                    pers.Email = rd("email").ToString()
                    pers.Direccion = rd("direccion").ToString()
                    pers.ProfesionOcupacion = rd("profesion_ocupacion").ToString()
                    pers.EstadoCivil = rd("estado_civil").ToString()
                    pers.Foto = If(IsDBNull(rd("foto")), Nothing, CType(rd("foto"), Byte()))
                    pers.FotoTipo = rd("foto_tipo").ToString()
                Else
                    Return False
                End If
            End Using

            ' Obtener Acompañante
            Dim sqlAco As String = "SELECT * FROM acompanante WHERE id_paciente = @id_pac;"
            Dim cmdAco As New MySqlCommand(sqlAco, conn)
            cmdAco.Parameters.AddWithValue("@id_pac", idPaciente)
            Using rdAco As MySqlDataReader = cmdAco.ExecuteReader()
                If rdAco.Read() Then
                    aco.IdAcompanante = Convert.ToInt32(rdAco("id_acompanante"))
                    aco.IdPaciente = Convert.ToInt32(rdAco("id_paciente"))
                    aco.Parentesco = rdAco("parentesco").ToString()
                    aco.Nombre = rdAco("nombre").ToString()
                    aco.Apellido = rdAco("apellido").ToString()
                    aco.Dni = rdAco("dni").ToString()
                    aco.Domicilio = rdAco("domicilio").ToString()
                    aco.Telefono = rdAco("telefono").ToString()
                    aco.TelefonoEmergencia = rdAco("telefono_emergencia").ToString()
                    aco.ContactoEmergenciaNombre = rdAco("contacto_emergencia_nombre").ToString()
                    aco.VinoConPolicia = Convert.ToBoolean(rdAco("vino_con_policia"))
                Else
                    aco = New entAcompanante() ' vacío
                End If
            End Using
            
            Return True
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function GenerarNumeroHistoriaClinica() As String
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT MAX(id_paciente) FROM paciente;"
            Dim cmd As New MySqlCommand(sql, conn)
            Dim res = cmd.ExecuteScalar()
            Dim val As Integer = 1
            If res IsNot DBNull.Value AndAlso res IsNot Nothing Then
                val = Convert.ToInt32(res) + 1
            End If
            Return "HC-" & val.ToString("00000")
        Catch ex As Exception
            Return "HC-" & New Random().Next(10000, 99999)
        Finally
            conn.Close()
        End Try
    End Function
End Class
