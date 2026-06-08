Imports System.IO
Imports MySql.Data.MySqlClient

Public Class frmRegistro
    Private fotoBytes As Byte() = Nothing
    Private fotoTipo As String = ""
    Private especialidadDatos As New clsProfesionalDatos()

    Private Sub frmRegistro_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Cargar Especialidades en el ComboBox
        Try
            Dim dt As DataTable = especialidadDatos.ListarEspecialidades()
            cmbEspecialidad.DataSource = dt
            cmbEspecialidad.DisplayMember = "nombre"
            cmbEspecialidad.ValueMember = "id_especialidad"
            cmbEspecialidad.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar especialidades: " & ex.Message)
        End Try

        ' Configurar comboboxes
        cmbSexo.Items.AddRange(New String() {"Masculino", "Femenino", "Otro"})
        cmbSexo.SelectedIndex = 0
        cmbTurnoSecre.Items.AddRange(New String() {"Mañana", "Tarde", "Noche"})
        cmbTurnoSecre.SelectedIndex = 0
        cmbRol.Items.AddRange(New String() {"Paciente", "Profesional", "Secretaria"})
        cmbRol.SelectedIndex = 0

        ' Mostrar campos correspondientes al Paciente por defecto
        AjustarCamposSegunRol()
    End Sub

    Private Sub cmbRol_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbRol.SelectedIndexChanged
        AjustarCamposSegunRol()
    End Sub

    Private Sub AjustarCamposSegunRol()
        Dim rol As String = cmbRol.SelectedItem.ToString()
        
        ' Resetear paneles de visibilidad
        pnlPaciente.Visible = (rol = "Paciente")
        pnlAcompanante.Visible = (rol = "Paciente")
        pnlProfesional.Visible = (rol = "Profesional")
        pnlSecretaria.Visible = (rol = "Secretaria")
    End Sub

    Private Sub btnSubirFoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSubirFoto.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Imágenes (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            ofd.Title = "Seleccione una foto de perfil"
            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    Using imgOriginal As Image = Image.FromFile(ofd.FileName)
                        ' Mostrar en el PictureBox
                        picFoto.Image = CType(imgOriginal.Clone(), Image)
                        ' Redimensionar a un tamaño optimizado (máximo 300x300 px) para la BD
                        fotoBytes = RedimensionarImagen(imgOriginal, 300, 300)
                        fotoTipo = "jpg"
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error al cargar la imagen: " & ex.Message)
                End Try
            End If
        End Using
    End Sub

    Private Function RedimensionarImagen(ByVal img As Image, ByVal maxAncho As Integer, ByVal maxAlto As Integer) As Byte()
        Dim nuevoAncho As Integer = img.Width
        Dim nuevoAlto As Integer = img.Height

        If img.Width > maxAncho OrElse img.Height > maxAlto Then
            Dim ratioX As Double = maxAncho / img.Width
            Dim ratioY As Double = maxAlto / img.Height
            Dim ratio As Double = Math.Min(ratioX, ratioY)

            nuevoAncho = Convert.ToInt32(img.Width * ratio)
            nuevoAlto = Convert.ToInt32(img.Height * ratio)
        End If

        Using bmp As New Bitmap(nuevoAncho, nuevoAlto)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic
                g.DrawImage(img, 0, 0, nuevoAncho, nuevoAlto)
            End Using
            Using ms As New MemoryStream()
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                Return ms.ToArray()
            End Using
        End Using
    End Function

    Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
        ' Validaciones Generales
        If txtDni.Text.Trim() = "" Or txtNombre.Text.Trim() = "" Or txtApellido.Text.Trim() = "" Then
            MessageBox.Show("DNI, Nombre y Apellido son requeridos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If txtUsuario.Text.Trim() = "" Or txtClave.Text.Trim() = "" Then
            MessageBox.Show("Usuario y contraseña son requeridos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim rol As String = cmbRol.SelectedItem.ToString()
        Dim conn As MySqlConnection = ObtenerConexion()

        ' Validar que el usuario no exista
        Try
            conn.Open()
            Dim cmdCheck As New MySqlCommand("SELECT COUNT(*) FROM usuario WHERE nombre_usuario=@usr;", conn)
            cmdCheck.Parameters.AddWithValue("@usr", txtUsuario.Text.Trim())
            If Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0 Then
                MessageBox.Show("El nombre de usuario ya existe.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                conn.Close()
                Exit Sub
            End If
            
            Dim cmdCheckDni As New MySqlCommand("SELECT COUNT(*) FROM persona WHERE dni=@dni;", conn)
            cmdCheckDni.Parameters.AddWithValue("@dni", txtDni.Text.Trim())
            If Convert.ToInt32(cmdCheckDni.ExecuteScalar()) > 0 Then
                MessageBox.Show("Ya existe una persona registrada con este DNI.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                conn.Close()
                Exit Sub
            End If
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error de validación en BD: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Exit Sub
        End Try

        ' Entidad Persona
        Dim pers As New entPersona()
        pers.Dni = txtDni.Text.Trim()
        pers.Apellido = txtApellido.Text.Trim()
        pers.Nombre = txtNombre.Text.Trim()
        pers.FechaNacimiento = dtpFechaNac.Value
        pers.Sexo = cmbSexo.SelectedItem.ToString()
        pers.Telefono = txtTelefono.Text.Trim()
        pers.Email = txtEmail.Text.Trim()
        pers.Direccion = txtDireccion.Text.Trim()
        pers.Foto = fotoBytes
        pers.FotoTipo = fotoTipo

        ' Entidad Usuario
        Dim user As New entUsuario()
        user.NombreUsuario = txtUsuario.Text.Trim()
        user.Contrasena = txtClave.Text.Trim()
        user.Rol = rol
        user.Activo = (rol = "Paciente") ' Pacientes son activos de inmediato, empleados inactivos

        If rol = "Paciente" Then
            ' Entidad Paciente
            Dim pac As New entPaciente()
            Dim pacDatos As New clsPacienteDatos()
            pac.NroHistoriaClinica = pacDatos.GenerarNumeroHistoriaClinica()
            pac.ObraSocial = txtObraSocial.Text.Trim()
            pac.Plan = txtPlan.Text.Trim()
            pac.NroAfiliado = txtNroAfiliado.Text.Trim()
            pac.TerminosAceptados = chkTerminos.Checked
            pac.DatosInvestigacion = chkInvestigacion.Checked
            pac.Activo = True

            If Not chkTerminos.Checked Then
                MessageBox.Show("Debe aceptar los términos y condiciones.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Entidad Acompañante
            Dim aco As New entAcompanante()
            aco.Parentesco = txtParentesco.Text.Trim()
            aco.Nombre = txtNomAco.Text.Trim()
            aco.Apellido = txtApeAco.Text.Trim()
            aco.Dni = txtDniAco.Text.Trim()
            aco.Domicilio = txtDomAco.Text.Trim()
            aco.Telefono = txtTelAco.Text.Trim()
            aco.TelefonoEmergencia = txtTelEmerg.Text.Trim()
            aco.ContactoEmergenciaNombre = txtNomEmerg.Text.Trim()
            aco.VinoConPolicia = chkVinoPolicia.Checked

            Try
                ' Primero insertar la persona, luego el paciente y el usuario
                If pacDatos.Insertar(pers, pac, aco) Then
                    ' Ahora creamos el usuario manualmente ya que está en la tabla usuario
                    conn.Open()
                    Dim sqlGetPers As String = "SELECT id_persona FROM persona WHERE dni=@dni;"
                    Dim cmdGet As New MySqlCommand(sqlGetPers, conn)
                    cmdGet.Parameters.AddWithValue("@dni", pers.Dni)
                    Dim idPers As Integer = Convert.ToInt32(cmdGet.ExecuteScalar())

                    Dim sqlUser As String = "INSERT INTO usuario (id_persona, nombre_usuario, contrasena, rol, activo, fecha_activacion) VALUES (@id, @usr, @pass, 'Paciente', TRUE, NOW());"
                    Dim cmdUsr As New MySqlCommand(sqlUser, conn)
                    cmdUsr.Parameters.AddWithValue("@id", idPers)
                    cmdUsr.Parameters.AddWithValue("@usr", user.NombreUsuario)
                    cmdUsr.Parameters.AddWithValue("@pass", user.Contrasena)
                    cmdUsr.ExecuteNonQuery()
                    conn.Close()

                    MessageBox.Show("Registro exitoso como Paciente. Historia Clínica generada: " & pac.NroHistoriaClinica, "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                End If
            Catch ex As Exception
                MessageBox.Show("Error al registrar paciente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                If conn.State = ConnectionState.Open Then conn.Close()
            End Try

        ElseIf rol = "Profesional" Then
            ' Profesional Registro
            Dim prof As New entProfesional()
            prof.IdEspecialidad = Convert.ToInt32(cmbEspecialidad.SelectedValue)
            prof.Matricula = txtMatricula.Text.Trim()
            prof.Universidad = txtUniversidad.Text.Trim()
            prof.AnosExperiencia = If(String.IsNullOrEmpty(txtAnosExp.Text), 0, Convert.ToInt32(txtAnosExp.Text))
            prof.Activo = False ' Inactivo hasta aprobación admin

            If String.IsNullOrEmpty(prof.Matricula) Or cmbEspecialidad.SelectedIndex = -1 Then
                MessageBox.Show("Especialidad y Matrícula son obligatorios para profesionales.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim profDatos As New clsProfesionalDatos()
            Try
                If profDatos.Insertar(pers, prof, user) Then
                    MessageBox.Show("Solicitud de registro enviada correctamente. Su cuenta estará inactiva hasta que el Administrador del Sistema la habilite.", "Registro Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.DialogResult = DialogResult.OK
                    Me.Close()
                End If
            Catch ex As Exception
                MessageBox.Show("Error al registrar profesional: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        ElseIf rol = "Secretaria" Then
            ' Secretaria Registro
            Dim secre As New entSecretaria()
            secre.HorarioTurno = cmbTurnoSecre.SelectedItem.ToString()
            secre.Activo = False

            Try
                conn.Open()
                ' 1. Insertar Persona
                Dim sqlPers As String = "INSERT INTO persona (dni, apellido, nombre, fecha_nacimiento, sexo, telefono, email, direccion, foto, foto_tipo) " &
                                        "VALUES (@dni, @ape, @nom, @fec, @sex, @tel, @email, @dir, @foto, @foto_tipo);"
                Dim cmdPers As New MySqlCommand(sqlPers, conn)
                cmdPers.Parameters.AddWithValue("@dni", pers.Dni)
                cmdPers.Parameters.AddWithValue("@ape", pers.Apellido)
                cmdPers.Parameters.AddWithValue("@nom", pers.Nombre)
                cmdPers.Parameters.AddWithValue("@fec", pers.FechaNacimiento)
                cmdPers.Parameters.AddWithValue("@sex", pers.Sexo)
                cmdPers.Parameters.AddWithValue("@tel", If(String.IsNullOrEmpty(pers.Telefono), DBNull.Value, pers.Telefono))
                cmdPers.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(pers.Email), DBNull.Value, pers.Email))
                cmdPers.Parameters.AddWithValue("@dir", If(String.IsNullOrEmpty(pers.Direccion), DBNull.Value, pers.Direccion))
                cmdPers.Parameters.AddWithValue("@foto", If(pers.Foto Is Nothing, DBNull.Value, pers.Foto))
                cmdPers.Parameters.AddWithValue("@foto_tipo", If(String.IsNullOrEmpty(pers.FotoTipo), DBNull.Value, pers.FotoTipo))
                cmdPers.ExecuteNonQuery()
                Dim idPers As Integer = Convert.ToInt32(cmdPers.LastInsertedId)

                ' 2. Insertar Secretaria
                Dim sqlSec As String = "INSERT INTO secretaria (id_persona, horario_turno, activo) VALUES (@id_pers, @turn, FALSE);"
                Dim cmdSec As New MySqlCommand(sqlSec, conn)
                cmdSec.Parameters.AddWithValue("@id_pers", idPers)
                cmdSec.Parameters.AddWithValue("@turn", secre.HorarioTurno)
                cmdSec.ExecuteNonQuery()

                ' 3. Insertar Usuario (Inactivo por defecto)
                Dim sqlUsr As String = "INSERT INTO usuario (id_persona, nombre_usuario, contrasena, rol, activo) VALUES (@id_pers, @usr, @pass, 'Secretaria', FALSE);"
                Dim cmdUsr As New MySqlCommand(sqlUsr, conn)
                cmdUsr.Parameters.AddWithValue("@id_pers", idPers)
                cmdUsr.Parameters.AddWithValue("@usr", user.NombreUsuario)
                cmdUsr.Parameters.AddWithValue("@pass", user.Contrasena)
                cmdUsr.ExecuteNonQuery()

                conn.Close()

                MessageBox.Show("Solicitud de registro enviada correctamente. Su cuenta estará inactiva hasta que el Administrador del Sistema la habilite.", "Registro Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Catch ex As Exception
                MessageBox.Show("Error al registrar secretaria: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                If conn.State = ConnectionState.Open Then conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub
End Class
