Imports MySql.Data.MySqlClient

Public Class clsProfesionalDatos
    Public Function ListarTodos() As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT pr.id_profesional, pr.id_persona, pr.matricula, pr.universidad, pr.anos_experiencia, " &
                               "pe.apellido, pe.nombre, pe.dni, pe.telefono, pe.email, e.nombre AS especialidad " &
                               "FROM profesional pr " &
                               "INNER JOIN persona pe ON pr.id_persona = pe.id_persona " &
                               "INNER JOIN especialidad e ON pr.id_especialidad = e.id_especialidad " &
                               "WHERE pr.activo = TRUE ORDER BY pe.apellido, pe.nombre;"
            Dim da As New MySqlDataAdapter(sql, conn)
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function ListarEspecialidades() As DataTable
        Dim dt As New DataTable()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT id_especialidad, nombre, descripcion FROM especialidad ORDER BY nombre;"
            Dim da As New MySqlDataAdapter(sql, conn)
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Function Insertar(ByVal pers As entPersona, ByVal prof As entProfesional, ByVal user As entUsuario) As Boolean
        Dim conn As MySqlConnection = ObtenerConexion()
        Dim trans As MySqlTransaction = Nothing
        Try
            conn.Open()
            trans = conn.BeginTransaction()

            ' 1. Insertar Persona
            Dim sqlPers As String = "INSERT INTO persona (dni, apellido, nombre, fecha_nacimiento, sexo, telefono, email, direccion, foto, foto_tipo) " &
                                    "VALUES (@dni, @ape, @nom, @fec, @sex, @tel, @email, @dir, @foto, @foto_tipo);"
            Dim cmdPers As New MySqlCommand(sqlPers, conn, trans)
            cmdPers.Parameters.AddWithValue("@dni", pers.Dni)
            cmdPers.Parameters.AddWithValue("@ape", pers.Apellido)
            cmdPers.Parameters.AddWithValue("@nom", pers.Nombre)
            cmdPers.Parameters.AddWithValue("@fec", If(pers.FechaNacimiento = Nothing, DBNull.Value, pers.FechaNacimiento))
            cmdPers.Parameters.AddWithValue("@sex", pers.Sexo)
            cmdPers.Parameters.AddWithValue("@tel", If(String.IsNullOrEmpty(pers.Telefono), DBNull.Value, pers.Telefono))
            cmdPers.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(pers.Email), DBNull.Value, pers.Email))
            cmdPers.Parameters.AddWithValue("@dir", If(String.IsNullOrEmpty(pers.Direccion), DBNull.Value, pers.Direccion))
            cmdPers.Parameters.AddWithValue("@foto", If(pers.Foto Is Nothing, DBNull.Value, pers.Foto))
            cmdPers.Parameters.AddWithValue("@foto_tipo", If(String.IsNullOrEmpty(pers.FotoTipo), DBNull.Value, pers.FotoTipo))
            cmdPers.ExecuteNonQuery()
            
            Dim idPersona As Integer = Convert.ToInt32(cmdPers.LastInsertedId)

            ' 2. Insertar Profesional
            Dim sqlProf As String = "INSERT INTO profesional (id_persona, id_especialidad, matricula, universidad, anos_experiencia, activo) " &
                                    "VALUES (@id_pers, @id_esp, @mat, @univ, @exp, @act);"
            Dim cmdProf As New MySqlCommand(sqlProf, conn, trans)
            cmdProf.Parameters.AddWithValue("@id_pers", idPersona)
            cmdProf.Parameters.AddWithValue("@id_esp", prof.IdEspecialidad)
            cmdProf.Parameters.AddWithValue("@mat", prof.Matricula)
            cmdProf.Parameters.AddWithValue("@univ", If(String.IsNullOrEmpty(prof.Universidad), DBNull.Value, prof.Universidad))
            cmdProf.Parameters.AddWithValue("@exp", prof.AnosExperiencia)
            cmdProf.Parameters.AddWithValue("@act", prof.Activo)
            cmdProf.ExecuteNonQuery()

            ' 3. Insertar Usuario
            Dim sqlUser As String = "INSERT INTO usuario (id_persona, nombre_usuario, contrasena, rol, activo) " &
                                    "VALUES (@id_pers, @usr, @pass, @rol, @act);"
            Dim cmdUser As New MySqlCommand(sqlUser, conn, trans)
            cmdUser.Parameters.AddWithValue("@id_pers", idPersona)
            cmdUser.Parameters.AddWithValue("@usr", user.NombreUsuario)
            cmdUser.Parameters.AddWithValue("@pass", user.Contrasena)
            cmdUser.Parameters.AddWithValue("@rol", user.Rol)
            cmdUser.Parameters.AddWithValue("@act", user.Activo)
            cmdUser.ExecuteNonQuery()

            trans.Commit()
            Return True
        Catch ex As Exception
            If trans IsNot Nothing Then trans.Rollback()
            Throw ex
        Finally
            conn.Close()
        End Try
    End Function

    Public Function ObtenerPorPersona(ByVal idPersona As Integer) As entProfesional
        Dim prof As New entProfesional()
        Dim conn As MySqlConnection = ObtenerConexion()
        Try
            conn.Open()
            Dim sql As String = "SELECT * FROM profesional WHERE id_persona = @id;"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", idPersona)
            Using rd As MySqlDataReader = cmd.ExecuteReader()
                If rd.Read() Then
                    prof.IdProfesional = Convert.ToInt32(rd("id_profesional"))
                    prof.IdPersona = Convert.ToInt32(rd("id_persona"))
                    prof.IdEspecialidad = Convert.ToInt32(rd("id_especialidad"))
                    prof.Matricula = rd("matricula").ToString()
                    prof.Universidad = rd("universidad").ToString()
                    prof.AnosExperiencia = Convert.ToInt32(rd("anos_experiencia"))
                    prof.Activo = Convert.ToBoolean(rd("activo"))
                End If
            End Using
        Catch ex As Exception
            Throw ex
        Finally
            conn.Close()
        End Try
        Return prof
    End Function
End Class
