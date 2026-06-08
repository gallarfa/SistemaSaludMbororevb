Imports MySql.Data.MySqlClient

Public Class frmAprobarUsuarios
    Private Sub frmAprobarUsuarios_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CargarUsuariosPendientes()
    End Sub

    Private Sub CargarUsuariosPendientes()
        Dim dt As New DataTable()
        Dim query As String = "SELECT u.id_usuario, u.nombre_usuario, u.rol, p.dni, p.apellido, p.nombre " &
                             "FROM usuario u " &
                             "INNER JOIN persona p ON u.id_persona = p.id_persona " &
                             "WHERE u.activo = FALSE AND u.rol IN ('Secretaria', 'Profesional') " &
                             "ORDER BY p.apellido, p.nombre;"

        Try
            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                Using da As New MySqlDataAdapter(query, cn)
                    da.Fill(dt)
                End Using
            End Using

            dgvUsuarios.DataSource = dt
            
            ' Configurar Grilla (Ocultar ID)
            If dgvUsuarios.Columns.Contains("id_usuario") Then
                dgvUsuarios.Columns("id_usuario").Visible = False
            End If
            
            ' Renombrar cabeceras
            dgvUsuarios.Columns("nombre_usuario").HeaderText = "Usuario"
            dgvUsuarios.Columns("rol").HeaderText = "Rol Solicitado"
            dgvUsuarios.Columns("dni").HeaderText = "DNI"
            dgvUsuarios.Columns("apellido").HeaderText = "Apellido"
            dgvUsuarios.Columns("nombre").HeaderText = "Nombre"

            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MessageBox.Show("Error al cargar solicitudes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAprobar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAprobar.Click
        If dgvUsuarios.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione una solicitud para aprobar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idUsuario As Integer = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells("id_usuario").Value)
        Dim usuario As String = dgvUsuarios.CurrentRow.Cells("nombre_usuario").Value.ToString()

        Dim resp As DialogResult = MessageBox.Show("¿Está seguro de habilitar al usuario '" & usuario & "'?", "Confirmar Aprobación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resp = DialogResult.No Then Exit Sub

        Try
            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                Dim sql As String = "UPDATE usuario SET activo = TRUE, fecha_activacion = NOW() WHERE id_usuario = @id;"
                Using cmd As New MySqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@id", idUsuario)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Usuario habilitado correctamente.", "Habilitación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuariosPendientes()
        Catch ex As Exception
            MessageBox.Show("Error al habilitar usuario: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRechazar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRechazar.Click
        If dgvUsuarios.CurrentRow Is Nothing Then
            MessageBox.Show("Seleccione una solicitud para rechazar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim idUsuario As Integer = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells("id_usuario").Value)
        Dim usuario As String = dgvUsuarios.CurrentRow.Cells("nombre_usuario").Value.ToString()

        Dim resp As DialogResult = MessageBox.Show("¿Está seguro de rechazar y borrar la solicitud del usuario '" & usuario & "'?", "Confirmar Rechazo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If resp = DialogResult.No Then Exit Sub

        Try
            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()
                ' Al borrar de la tabla persona, se borra el usuario en cascada
                Dim sqlGetPers As String = "SELECT id_persona FROM usuario WHERE id_usuario = @id;"
                Dim cmdGet As New MySqlCommand(sqlGetPers, cn)
                cmdGet.Parameters.AddWithValue("@id", idUsuario)
                Dim idPers As Integer = Convert.ToInt32(cmdGet.ExecuteScalar())

                Dim sqlDel As String = "DELETE FROM persona WHERE id_persona = @id_pers;"
                Using cmdDel As New MySqlCommand(sqlDel, cn)
                    cmdDel.Parameters.AddWithValue("@id_pers", idPers)
                    cmdDel.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Solicitud rechazada y eliminada del sistema.", "Rechazo Completado", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarUsuariosPendientes()
        Catch ex As Exception
            MessageBox.Show("Error al rechazar solicitud: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCerrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub
End Class
