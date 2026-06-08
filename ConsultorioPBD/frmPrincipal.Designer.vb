<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrincipal
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnuArchivo = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCerrarSesion = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSalir = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAdmin = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAprobarUsuarios = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBackup = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuPacientes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGestionPacientes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuTurnos = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGestionTurnos = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAtencion = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAtenderPacientes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFacturacion = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRegistrarCobros = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuReportes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuVerReportes = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuArchivo, Me.mnuAdmin, Me.mnuPacientes, Me.mnuTurnos, Me.mnuAtencion, Me.mnuFacturacion, Me.mnuReportes})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(984, 24)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'mnuArchivo
        '
        Me.mnuArchivo.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuCerrarSesion, Me.mnuSalir})
        Me.mnuArchivo.Name = "mnuArchivo"
        Me.mnuArchivo.Size = New System.Drawing.Size(60, 20)
        Me.mnuArchivo.Text = "Archivo"
        '
        'mnuCerrarSesion
        '
        Me.mnuCerrarSesion.Name = "mnuCerrarSesion"
        Me.mnuCerrarSesion.Size = New System.Drawing.Size(152, 22)
        Me.mnuCerrarSesion.Text = "Cerrar Sesión"
        '
        'mnuSalir
        '
        Me.mnuSalir.Name = "mnuSalir"
        Me.mnuSalir.Size = New System.Drawing.Size(152, 22)
        Me.mnuSalir.Text = "Salir"
        '
        'mnuAdmin
        '
        Me.mnuAdmin.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAprobarUsuarios, Me.mnuBackup})
        Me.mnuAdmin.Name = "mnuAdmin"
        Me.mnuAdmin.Size = New System.Drawing.Size(100, 20)
        Me.mnuAdmin.Text = "Administración"
        '
        'mnuAprobarUsuarios
        '
        Me.mnuAprobarUsuarios.Name = "mnuAprobarUsuarios"
        Me.mnuAprobarUsuarios.Size = New System.Drawing.Size(183, 22)
        Me.mnuAprobarUsuarios.Text = "Habilitar Usuarios"
        '
        'mnuBackup
        '
        Me.mnuBackup.Name = "mnuBackup"
        Me.mnuBackup.Size = New System.Drawing.Size(183, 22)
        Me.mnuBackup.Text = "Copia de Seguridad"
        '
        'mnuPacientes
        '
        Me.mnuPacientes.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGestionPacientes})
        Me.mnuPacientes.Name = "mnuPacientes"
        Me.mnuPacientes.Size = New System.Drawing.Size(69, 20)
        Me.mnuPacientes.Text = "Pacientes"
        '
        'mnuGestionPacientes
        '
        Me.mnuGestionPacientes.Name = "mnuGestionPacientes"
        Me.mnuGestionPacientes.Size = New System.Drawing.Size(188, 22)
        Me.mnuGestionPacientes.Text = "Gestión de Pacientes"
        '
        'mnuTurnos
        '
        Me.mnuTurnos.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGestionTurnos})
        Me.mnuTurnos.Name = "mnuTurnos"
        Me.mnuTurnos.Size = New System.Drawing.Size(55, 20)
        Me.mnuTurnos.Text = "Turnos"
        '
        'mnuGestionTurnos
        '
        Me.mnuGestionTurnos.Name = "mnuGestionTurnos"
        Me.mnuGestionTurnos.Size = New System.Drawing.Size(163, 22)
        Me.mnuGestionTurnos.Text = "Agenda de Turnos"
        '
        'mnuAtencion
        '
        Me.mnuAtencion.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAtenderPacientes})
        Me.mnuAtencion.Name = "mnuAtencion"
        Me.mnuAtencion.Size = New System.Drawing.Size(109, 20)
        Me.mnuAtencion.Text = "Atención Médica"
        '
        'mnuAtenderPacientes
        '
        Me.mnuAtenderPacientes.Name = "mnuAtenderPacientes"
        Me.mnuAtenderPacientes.Size = New System.Drawing.Size(193, 22)
        Me.mnuAtenderPacientes.Text = "Ver Agenda / Evolución"
        '
        'mnuFacturacion
        '
        Me.mnuFacturacion.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuRegistrarCobros})
        Me.mnuFacturacion.Name = "mnuFacturacion"
        Me.mnuFacturacion.Size = New System.Drawing.Size(81, 20)
        Me.mnuFacturacion.Text = "Facturación"
        '
        'mnuRegistrarCobros
        '
        Me.mnuRegistrarCobros.Name = "mnuRegistrarCobros"
        Me.mnuRegistrarCobros.Size = New System.Drawing.Size(160, 22)
        Me.mnuRegistrarCobros.Text = "Registrar Cobros"
        '
        'mnuReportes
        '
        Me.mnuReportes.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuVerReportes})
        Me.mnuReportes.Name = "mnuReportes"
        Me.mnuReportes.Size = New System.Drawing.Size(65, 20)
        Me.mnuReportes.Text = "Reportes"
        '
        'mnuVerReportes
        '
        Me.mnuVerReportes.Name = "mnuVerReportes"
        Me.mnuVerReportes.Size = New System.Drawing.Size(152, 22)
        Me.mnuVerReportes.Text = "Ver Reportes"
        '
        'frmPrincipal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 661)
        Me.Controls.Add(Me.MenuStrip1)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "frmPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Salud Mbororé"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuArchivo As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCerrarSesion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuSalir As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAdmin As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAprobarUsuarios As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuBackup As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuPacientes As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuGestionPacientes As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuTurnos As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuGestionTurnos As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAtencion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAtenderPacientes As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuFacturacion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuRegistrarCobros As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuReportes As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuVerReportes As System.Windows.Forms.ToolStripMenuItem
End Class
