Imports System.IO
Imports MySql.Data.MySqlClient

Public Class frmPacientes
    Private pacDatos As New clsPacienteDatos()
    Private fotoBytes As Byte() = Nothing
    Private fotoTipo As String = ""
    Private idPersonaSeleccionada As Integer = 0

    Private Sub frmPacientes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Deshabilitar según rol
        Select Case RolActual
            Case "Paciente"
                ' Un paciente no debería abrir la administración de pacientes en general,
                ' pero por si acaso, restringimos todo.
                btnAgregar.Enabled = False
                btnModificar.Enabled = False
                btnEliminar.Enabled = False
                btnSubirFoto.Enabled = False
            Case "Profesional"
                ' El profesional puede registrar pacientes pero no eliminarlos
                btnEliminar.Enabled = False
            Case "Secretaria"
                ' La secretaria puede registrar/modificar pero no eliminar
                btnEliminar.Enabled = False
            Case "Administrador"
                ' Acceso total
        End Select

        ' Configurar comboboxes
        cmbSexo.Items.AddRange(New String() {"Masculino", "Femenino", "Otro"})
        cmbSexo.SelectedIndex = 0

        CargarListaPacientes()
        LimpiarCampos()
    End Sub

    Private Sub CargarListaPacientes()
        Try
            Dim dt As DataTable = pacDatos.ListarTodos()
            dgvPacientes.DataSource = dt

            ' Ocultar ID
            If dgvPacientes.Columns.Contains("id_paciente") Then dgvPacientes.Columns("id_paciente").Visible = False
            If dgvPacientes.Columns.Contains("id_persona") Then dgvPacientes.Columns("id_persona").Visible = False
            If dgvPacientes.Columns.Contains("activo") Then dgvPacientes.Columns("activo").Visible = False

            ' Encabezados
            dgvPacientes.Columns("nro_historia_clinica").HeaderText = "HC"
            dgvPacientes.Columns("apellido").HeaderText = "Apellido"
            dgvPacientes.Columns("nombre").HeaderText = "Nombre"
            dgvPacientes.Columns("dni").HeaderText = "DNI"
            dgvPacientes.Columns("telefono").HeaderText = "Teléfono"
            dgvPacientes.Columns("email").HeaderText = "Email"
            dgvPacientes.Columns("direccion").HeaderText = "Dirección"
            dgvPacientes.Columns("obra_social").HeaderText = "Obra Social"
            dgvPacientes.Columns("fecha_registro").HeaderText = "Fec. Registro"

            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MessageBox.Show("Error al cargar pacientes: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvPacientes_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles dgvPacientes.SelectionChanged
        If dgvPacientes.CurrentRow Is Nothing Then Exit Sub

        Dim idPac As Integer = Convert.ToInt32(dgvPacientes.CurrentRow.Cells("id_paciente").Value)
        
        Dim pers As New entPersona()
        Dim pac As New entPaciente()
        Dim aco As New entAcompanante()

        Try
            If pacDatos.ObtenerPorId(idPac, pers, pac, aco) Then
                txtCod.Text = pac.IdPaciente.ToString()
                idPersonaSeleccionada = pac.IdPersona
                txtDni.Text = pers.Dni
                txtApellido.Text = pers.Apellido
                txtNombre.Text = pers.Nombre
                dtpFechaNac.Value = If(pers.FechaNacimiento = Nothing, DateTime.Today, pers.FechaNacimiento)
                cmbSexo.SelectedItem = pers.Sexo
                txtTelefono.Text = pers.Telefono
                txtEmail.Text = pers.Email
                txtDireccion.Text = pers.Direccion
                txtProf.Text = pers.ProfesionOcupacion
                txtEstCivil.Text = pers.EstadoCivil

                ' Foto de Perfil
                If pers.Foto IsNot Nothing AndAlso pers.Foto.Length > 0 Then
                    Using ms As New MemoryStream(pers.Foto)
                        picFoto.Image = Image.FromStream(ms)
                    End Using
                    fotoBytes = pers.Foto
                    fotoTipo = pers.FotoTipo
                Else
                    picFoto.Image = Nothing
                    fotoBytes = Nothing
                    fotoTipo = ""
                End If

                ' Paciente Info
                txtHc.Text = pac.NroHistoriaClinica
                txtObraSocial.Text = pac.ObraSocial
                txtPlan.Text = pac.Plan
                txtNroAfiliado.Text = pac.NroAfiliado
                chkTerminos.Checked = pac.TerminosAceptados
                chkInvestigacion.Checked = pac.DatosInvestigacion
                lblFecAlta.Text = "Fec. Alta: " & pac.FechaRegistro.ToString("dd/MM/yyyy")

                ' Acompañante Info
                txtParentesco.Text = aco.Parentesco
                txtNomAco.Text = aco.Nombre
                txtApeAco.Text = aco.Apellido
                txtDniAco.Text = aco.Dni
                txtDomAco.Text = aco.Domicilio
                txtTelAco.Text = aco.Telefono
                txtTelEmerg.Text = aco.TelefonoEmergencia
                txtNomEmerg.Text = aco.ContactoEmergenciaNombre
                chkVinoPolicia.Checked = aco.VinoConPolicia
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar detalles de paciente: " & ex.Message)
        End Try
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

    Private Sub LimpiarCampos()
        txtCod.Text = ""
        idPersonaSeleccionada = 0
        txtDni.Text = ""
        txtApellido.Text = ""
        txtNombre.Text = ""
        dtpFechaNac.Value = DateTime.Today
        cmbSexo.SelectedIndex = 0
        txtTelefono.Text = ""
        txtEmail.Text = ""
        txtDireccion.Text = ""
        txtProf.Text = ""
        txtEstCivil.Text = ""
        picFoto.Image = Nothing
        fotoBytes = Nothing
        fotoTipo = ""

        txtHc.Text = pacDatos.GenerarNumeroHistoriaClinica()
        txtObraSocial.Text = ""
        txtPlan.Text = ""
        txtNroAfiliado.Text = ""
        chkTerminos.Checked = False
        chkInvestigacion.Checked = False
        lblFecAlta.Text = "Fec. Alta: -"

        txtParentesco.Text = ""
        txtNomAco.Text = ""
        txtApeAco.Text = ""
        txtDniAco.Text = ""
        txtDomAco.Text = ""
        txtTelAco.Text = ""
        txtTelEmerg.Text = ""
        txtNomEmerg.Text = ""
        chkVinoPolicia.Checked = False
    End Sub

    Private Sub btnLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
        dgvPacientes.ClearSelection()
    End Sub

    Private Sub btnAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAgregar.Click
        If txtDni.Text.Trim() = "" Or txtNombre.Text.Trim() = "" Or txtApellido.Text.Trim() = "" Then
            MessageBox.Show("DNI, Nombre y Apellido son obligatorios.")
            Exit Sub
        End If

        Dim pers As New entPersona()
        pers.Dni = txtDni.Text.Trim()
        pers.Apellido = txtApellido.Text.Trim()
        pers.Nombre = txtNombre.Text.Trim()
        pers.FechaNacimiento = dtpFechaNac.Value
        pers.Sexo = cmbSexo.SelectedItem.ToString()
        pers.Telefono = txtTelefono.Text.Trim()
        pers.Email = txtEmail.Text.Trim()
        pers.Direccion = txtDireccion.Text.Trim()
        pers.ProfesionOcupacion = txtProf.Text.Trim()
        pers.EstadoCivil = txtEstCivil.Text.Trim()
        pers.Foto = fotoBytes
        pers.FotoTipo = fotoTipo

        Dim pac As New entPaciente()
        pac.NroHistoriaClinica = txtHc.Text.Trim()
        pac.ObraSocial = txtObraSocial.Text.Trim()
        pac.Plan = txtPlan.Text.Trim()
        pac.NroAfiliado = txtNroAfiliado.Text.Trim()
        pac.TerminosAceptados = chkTerminos.Checked
        pac.DatosInvestigacion = chkInvestigacion.Checked
        pac.Activo = True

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
            If pacDatos.Insertar(pers, pac, aco) Then
                MessageBox.Show("Paciente registrado correctamente.")
                CargarListaPacientes()
                LimpiarCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al agregar paciente: " & ex.Message)
        End Try
    End Sub

    Private Sub btnModificar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnModificar.Click
        If txtCod.Text = "" Then
            MessageBox.Show("Seleccione un paciente para modificar.")
            Exit Sub
        End If

        Dim pers As New entPersona()
        pers.IdPersona = idPersonaSeleccionada
        pers.Dni = txtDni.Text.Trim()
        pers.Apellido = txtApellido.Text.Trim()
        pers.Nombre = txtNombre.Text.Trim()
        pers.FechaNacimiento = dtpFechaNac.Value
        pers.Sexo = cmbSexo.SelectedItem.ToString()
        pers.Telefono = txtTelefono.Text.Trim()
        pers.Email = txtEmail.Text.Trim()
        pers.Direccion = txtDireccion.Text.Trim()
        pers.ProfesionOcupacion = txtProf.Text.Trim()
        pers.EstadoCivil = txtEstCivil.Text.Trim()
        pers.Foto = fotoBytes
        pers.FotoTipo = fotoTipo

        Dim pac As New entPaciente()
        pac.IdPaciente = Convert.ToInt32(txtCod.Text)
        pac.IdPersona = idPersonaSeleccionada
        pac.ObraSocial = txtObraSocial.Text.Trim()
        pac.Plan = txtPlan.Text.Trim()
        pac.NroAfiliado = txtNroAfiliado.Text.Trim()
        pac.TerminosAceptados = chkTerminos.Checked
        pac.DatosInvestigacion = chkInvestigacion.Checked
        pac.Activo = True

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
            If pacDatos.Modificar(pers, pac, aco) Then
                MessageBox.Show("Paciente actualizado correctamente.")
                CargarListaPacientes()
                LimpiarCampos()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al actualizar paciente: " & ex.Message)
        End Try
    End Sub

    Private Sub btnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If txtCod.Text = "" Then
            MessageBox.Show("Seleccione un paciente para eliminar.")
            Exit Sub
        End If

        Dim resp As DialogResult = MessageBox.Show("¿Está seguro de eliminar de forma permanente a este paciente?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If resp = DialogResult.Yes Then
            Try
                If pacDatos.Eliminar(Convert.ToInt32(txtCod.Text), idPersonaSeleccionada) Then
                    MessageBox.Show("Paciente eliminado.")
                    CargarListaPacientes()
                    LimpiarCampos()
                End If
            Catch ex As Exception
                MessageBox.Show("Error al eliminar paciente: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Dim term As String = txtBuscar.Text.Trim()
        Try
            Dim dt As DataTable = pacDatos.Buscar(term)
            dgvPacientes.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error al buscar: " & ex.Message)
        End Try
    End Sub
End Class
