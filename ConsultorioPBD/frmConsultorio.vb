'importo para manejo de db 
Imports MySql.Data.MySqlClient

Public Class frmConsultorio

    Private Sub Consultorio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Select Case RolActual
            Case "operador"
                btnEliminar.Enabled = False
                ' Solo puede agregar/modificar pacientes y turnos

            Case "doctor"
                btnAgregar.Enabled = False
                btnModificar.Enabled = False
                btnEliminar.Enabled = False


            Case "admin"
                ' Acceso total
        End Select

        Conectar()
        CargarListaPacientes()
        LimpiarCampos()

    End Sub

    Private listaPacientes As New List(Of Pacienteitem)

    Private Function ObtenerFechaDesdeTexto(ByVal texto As String) As Date
        If texto.Trim = "" Then
            Return Nothing
        End If

        Try
            Return CDate(texto.Trim)
        Catch
            Return Nothing
        End Try
    End Function


    Private Sub LimpiarCampos()
        txtCod.Text = ""
        txtNom.Text = ""
        txtDni.Text = ""
        txtFecNac.Text = ""
        txtTel.Text = ""
        txtEmail.Text = ""
    End Sub

    Private Sub CargarListaPacientes()
        Try
            If conexion.State = ConnectionState.Closed Then
                conexion.Open()
            End If

            Dim cmd As New MySqlCommand("SELECT IdPaciente, Nombre FROM pacientes ORDER BY Nombre;", conexion)
            Dim rd As MySqlDataReader = cmd.ExecuteReader()

            lstPacientes.Items.Clear()
            listaPacientes.Clear()

            If rd.HasRows Then
                While rd.Read()
                    Dim item As New Pacienteitem With {
                        .Id = Convert.ToInt32(rd("IdPaciente")),
                        .Nombre = rd("Nombre").ToString()
                    }

                    listaPacientes.Add(item)
                    lstPacientes.Items.Add(item)

                End While
            End If

            rd.Close()

            cmd.CommandText = "SELECT COUNT(*) FROM pacientes;"
            lblCantPacientes.Text = cmd.ExecuteScalar().ToString()

            conexion.Close()

        Catch ex As Exception
            MsgBox("Error al cargar listado: " & ex.Message)
        End Try
    End Sub

    Private Sub lstPacientes_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles lstPacientes.SelectedIndexChanged

        If lstPacientes.SelectedItem Is Nothing Then Exit Sub

        Dim p As Pacienteitem = CType(lstPacientes.SelectedItem, Pacienteitem)

        Try
            conexion.Open()

            Dim cmd As New MySqlCommand("SELECT IdPaciente, Nombre, Dni, FecNac, Telefono, Email FROM pacientes WHERE IdPaciente = @id;", conexion)

            cmd.Parameters.AddWithValue("@id", p.Id)

            Dim rd As MySqlDataReader = cmd.ExecuteReader()
            If rd.Read() Then
                txtCod.Text = rd("IdPaciente").ToString()
                txtNom.Text = rd("Nombre").ToString()
                txtDni.Text = rd("Dni").ToString()

                If Not IsDBNull(rd("FecNac")) Then
                    Dim f As Date = Convert.ToDateTime(rd("FecNac"))
                    txtFecNac.Text = f.ToString("dd/MM/yyyy")
                Else
                    txtFecNac.Text = ""
                End If

                txtTel.Text = rd("Telefono").ToString()
                txtEmail.Text = rd("Email").ToString()
            End If

            rd.Close()
            conexion.Close()

        Catch ex As Exception

            MsgBox("Error al mostrar paciente: " & ex.Message)
        End Try

    End Sub

    Private Sub btnAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAgregar.Click

        ' Validación del dato
        If txtNom.Text.Trim = "" Or txtDni.Text.Trim = "" Then

            MsgBox("Nombre y DNI son obligatorios.", MsgBoxStyle.Exclamation)

            Exit Sub

        End If

        Try
            If conexion.State = ConnectionState.Closed Then
                conexion.Open()
            End If

            Dim cmd As New MySqlCommand("INSERT INTO pacientes (Nombre, Dni, FecNac, Telefono, Email) VALUES (@nom, @dni, @fec, @tel, @email);", conexion)

            cmd.Parameters.AddWithValue("@nom", txtNom.Text.Trim)
            cmd.Parameters.AddWithValue("@dni", txtDni.Text.Trim)

            ' Validación de fecha
            Dim fecha As Date = ObtenerFechaDesdeTexto(txtFecNac.Text)

            If fecha = Nothing Then

                cmd.Parameters.AddWithValue("@fec", DBNull.Value)

            Else

                cmd.Parameters.AddWithValue("@fec", fecha)

            End If

            cmd.Parameters.AddWithValue("@tel", txtTel.Text.Trim)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim)

            cmd.ExecuteNonQuery()

            ' Crea el objeto PacienteItem y agrega a la lista y al ListBox

            Dim nuevoPaciente As New Pacienteitem()
            nuevoPaciente.Nombre = txtNom.Text.Trim()
            nuevoPaciente.Dni = txtDni.Text.Trim()

            listaPacientes.Add(nuevoPaciente)
            lstPacientes.Items.Add(nuevoPaciente)

            MsgBox("Paciente agregado correctamente.", MsgBoxStyle.Information)

            LimpiarCampos()
            lstPacientes.ClearSelected()

        Catch ex As Exception
            MsgBox("Error al agregar paciente: " & ex.Message, MsgBoxStyle.Critical)
        Finally

            If conexion.State = ConnectionState.Open Then
                conexion.Close()
            End If
        End Try

    End Sub

    Private Sub btnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnModificar.Click
        Try
            conexion.Open()

            Dim cmd As New MySqlCommand("UPDATE pacientes SET Nombre=@nom, Dni=@dni, FecNac=@fec, Telefono=@tel, Email=@mail WHERE IdPaciente=@cod", conexion)

            cmd.Parameters.AddWithValue("@nom", txtNom.Text.Trim)
            cmd.Parameters.AddWithValue("@dni", txtDni.Text.Trim)

            If txtFecNac.Text.Trim = "" Then
                cmd.Parameters.AddWithValue("@fec", DBNull.Value)
            Else
                Dim fecha As Date = CDate(txtFecNac.Text.Trim)
                cmd.Parameters.AddWithValue("@fec", fecha)
            End If

            cmd.Parameters.AddWithValue("@tel", txtTel.Text.Trim)
            cmd.Parameters.AddWithValue("@mail", txtEmail.Text.Trim)
            cmd.Parameters.AddWithValue("@cod", txtCod.Text.Trim)

            cmd.ExecuteNonQuery()
            MsgBox("Paciente modificado correctamente.")

            CargarListaPacientes()
        Catch ex As Exception
            MsgBox("Error al modificar: " & ex.Message)
        Finally
            conexion.Close()
        End Try
    End Sub

    Private Sub btnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        ' Validación previa
        If txtCod.Text.Trim = "" Then
            MsgBox("Seleccioná un paciente para eliminar.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Dim respuesta As DialogResult = MessageBox.Show("¿Estás seguro de que querés eliminar este paciente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If respuesta = DialogResult.No Then
            Exit Sub
        End If

        Try
            If conexion.State = ConnectionState.Closed Then
                conexion.Open()
            End If

            Dim cmd As New MySqlCommand("DELETE FROM pacientes WHERE IdPaciente=@cod", conexion)
            cmd.Parameters.AddWithValue("@cod", txtCod.Text.Trim)

            cmd.ExecuteNonQuery()
            MsgBox("Paciente eliminado correctamente.", MsgBoxStyle.Information)

            LimpiarCampos()
            lstPacientes.ClearSelected()
            CargarListaPacientes()

        Catch ex As Exception
            MsgBox("Error al eliminar paciente: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If conexion.State = ConnectionState.Open Then
                conexion.Close()
            End If
        End Try
    End Sub

    Private Sub btnBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Dim textoBuscado As String = txtBuscar.Text.Trim().ToLower()

        lstPacientes.Items.Clear()

        ' Si el campo está vacío, mostrar todo
        If String.IsNullOrEmpty(textoBuscado) Then
            For Each paciente In listaPacientes
                lstPacientes.Items.Add(paciente)
            Next
            Return
        End If

        Dim resultados As New List(Of Pacienteitem)

        For Each paciente As Pacienteitem In listaPacientes
            If paciente Is Nothing Then Continue For

            Dim nombreOk = If(paciente.Nombre, "").ToLower()
            Dim dniOk = If(paciente.Dni, "").ToLower()

            If nombreOk.Contains(textoBuscado) Or dniOk.Contains(textoBuscado) Then
                resultados.Add(paciente)
            End If
        Next

        If resultados.Count = 0 Then
            MessageBox.Show("No se encontraron pacientes con ese criterio.")

            ' Mostrar todos los pacientes igual
            For Each paciente In listaPacientes
                lstPacientes.Items.Add(paciente)
            Next
        Else
            ' Mostrar solo los resultados encontrados
            For Each paciente In resultados
                lstPacientes.Items.Add(paciente)
            Next
        End If
    End Sub

    Private Sub btnLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Call LimpiarCampos()
    End Sub

    Private Sub btnTurnos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTurnos.Click
        Dim ventanaTurnos As New frmTurnos()
        ventanaTurnos.Show()
    End Sub
End Class
