Public Class frmPrincipal
    Private Sub frmPrincipal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.IsMdiContainer = True
        
        ' Mostrar el usuario y su rol en la barra de estado o título
        Me.Text = "Sistema de Salud Mbororé - Usuario: " & UsuarioActual & " (" & RolActual & ")"

        ' Habilitar menús según rol
        ConfigurarMenuPorRol()
    End Sub

    Private Sub ConfigurarMenuPorRol()
        ' Ocultar todos por defecto y luego habilitar
        mnuAdmin.Visible = False
        mnuPacientes.Visible = False
        mnuTurnos.Visible = False
        mnuAtencion.Visible = False
        mnuFacturacion.Visible = False
        mnuReportes.Visible = False

        Select Case RolActual
            Case "Administrador"
                mnuAdmin.Visible = True
                mnuPacientes.Visible = True
                mnuTurnos.Visible = True
                mnuFacturacion.Visible = True
                mnuReportes.Visible = True
            Case "Secretaria"
                mnuPacientes.Visible = True
                mnuTurnos.Visible = True
                mnuFacturacion.Visible = True
            Case "Profesional"
                mnuAtencion.Visible = True
                mnuPacientes.Visible = True ' solo consulta, manejado en frmPacientes
            Case "Paciente"
                ' Para paciente podemos abrir un panel directo o un formulario simplificado.
                ' Pero el paciente ve sus turnos y edita sus datos.
                ' Le damos acceso a turnos (frmTurnos) y reportes de historia clínica (frmReportes).
                mnuTurnos.Visible = True
                mnuReportes.Visible = True
        End Select
    End Sub

    Private Sub mnuCerrarSesion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuCerrarSesion.Click
        Dim resp As DialogResult = MessageBox.Show("¿Está seguro de cerrar sesión?", "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resp = DialogResult.Yes Then
            ' Limpiar variables globales
            UsuarioActual = ""
            RolActual = ""
            IdUsuarioActual = 0
            IdProfesionalActual = 0
            IdPacienteActual = 0
            
            ' Reiniciar aplicación mostrando el login
            Me.Hide()
            Dim login As New frmLogin()
            If login.ShowDialog() = DialogResult.OK Then
                ConfigurarMenuPorRol()
                Me.Text = "Sistema de Salud Mbororé - Usuario: " & UsuarioActual & " (" & RolActual & ")"
                Me.Show()
            Else
                Application.Exit()
            End If
        End If
    End Sub

    Private Sub mnuSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSalir.Click
        Application.Exit()
    End Sub

    Private Sub mnuAprobarUsuarios_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAprobarUsuarios.Click
        Dim frm As New frmAprobarUsuarios()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuGestionPacientes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGestionPacientes.Click
        Dim frm As New frmPacientes()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuGestionTurnos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuGestionTurnos.Click
        Dim frm As New frmTurnos()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuAtenderPacientes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAtenderPacientes.Click
        Dim frm As New frmAtencionMedica()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuRegistrarCobros_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuRegistrarCobros.Click
        Dim frm As New frmCobros()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuVerReportes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuVerReportes.Click
        Dim frm As New frmReportes()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub mnuBackup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuBackup.Click
        ' Rutinas de Backup utilizando mysqldump
        Using sfd As New SaveFileDialog()
            sfd.Filter = "Archivos SQL (*.sql)|*.sql"
            sfd.FileName = "backup_mborore_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".sql"
            sfd.Title = "Guardar respaldo de base de datos"
            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    ' Comando mysqldump en XAMPP
                    Dim dumpPath As String = "C:\xampp\mysql\bin\mysqldump.exe"
                    Dim args As String = "--defaults-file=C:\xampp\mysql\bin\my.ini -u root --port=3308 SistemaSaludMborore -r """ & sfd.FileName & """"
                    
                    Dim psi As New ProcessStartInfo(dumpPath, args)
                    psi.CreateNoWindow = True
                    psi.UseShellExecute = False
                    
                    Dim proc As Process = Process.Start(psi)
                    proc.WaitForExit()
                    
                    If proc.ExitCode = 0 Then
                        MessageBox.Show("Copia de seguridad realizada correctamente en: " & vbCrLf & sfd.FileName, "Backup Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Ocurrió un error al realizar la copia de seguridad (Exit Code: " & proc.ExitCode & ")", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Catch ex As Exception
                    MessageBox.Show("Error al ejecutar mysqldump: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub
End Class
