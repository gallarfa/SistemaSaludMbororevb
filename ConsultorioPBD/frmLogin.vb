Imports MySql.Data.MySqlClient

Public Class frmLogin
    Private Sub btnIngresar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIngresar.Click
        lblMensaje.Text = ""

        ' Validación 
        If txtUsuario.Text.Trim() = "" Or txtClave.Text.Trim() = "" Then
            lblMensaje.Text = "Ingrese usuario y clave."
            Exit Sub
        End If

        Try
            Using cn As New MySqlConnection(CadenaConexion)
                cn.Open()

                Dim query As String = "SELECT u.id_usuario, u.rol, u.activo, u.id_persona, p.id_paciente, pr.id_profesional " &
                                     "FROM usuario u " &
                                     "LEFT JOIN paciente p ON u.id_persona = p.id_persona " &
                                     "LEFT JOIN profesional pr ON u.id_persona = pr.id_persona " &
                                     "WHERE u.nombre_usuario=@user AND u.contrasena=@pass;"
                
                Using cmd As New MySqlCommand(query, cn)
                    cmd.Parameters.AddWithValue("@user", txtUsuario.Text.Trim())
                    cmd.Parameters.AddWithValue("@pass", txtClave.Text.Trim())

                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim activo As Boolean = Convert.ToBoolean(rd("activo"))
                            
                            ' Verificar si el usuario está activo
                            If Not activo Then
                                lblMensaje.Text = "Su cuenta aún no ha sido habilitada por el Administrador."
                                Exit Sub
                            End If

                            ' Guardar datos globales
                            UsuarioActual = txtUsuario.Text.Trim()
                            RolActual = rd("rol").ToString()
                            IdUsuarioActual = Convert.ToInt32(rd("id_usuario"))
                            IdProfesionalActual = If(IsDBNull(rd("id_profesional")), 0, Convert.ToInt32(rd("id_profesional")))
                            IdPacienteActual = If(IsDBNull(rd("id_paciente")), 0, Convert.ToInt32(rd("id_paciente")))

                            ' Indicar a Sub Main que el login fue correcto
                            Me.DialogResult = DialogResult.OK
                            Me.Close()
                        Else
                            lblMensaje.Text = "Usuario o clave incorrectos."
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error en login: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lnkRegistro_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkRegistro.LinkClicked
        Dim regForm As New frmRegistro()
        regForm.ShowDialog()
    End Sub

    Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub frmLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        lblMensaje.Text = ""
    End Sub
End Class