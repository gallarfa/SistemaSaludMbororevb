<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTurnos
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
        Me.gbFiltros = New System.Windows.Forms.GroupBox()
        Me.btnFiltrar = New System.Windows.Forms.Button()
        Me.chkFiltroFecha = New System.Windows.Forms.CheckBox()
        Me.dtpFiltroFecha = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbFiltroMedico = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbFiltroEspecialidad = New System.Windows.Forms.ComboBox()
        Me.dgvTurnos = New System.Windows.Forms.DataGridView()
        Me.gbAltaTurno = New System.Windows.Forms.GroupBox()
        Me.lblPacienteAlta = New System.Windows.Forms.Label()
        Me.btnGuardarTurno = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbEstadoTurno = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtMotivoTurno = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbHoraTurno = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpFechaTurno = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbMedico = New System.Windows.Forms.ComboBox()
        Me.lblPaciente = New System.Windows.Forms.Label()
        Me.cmbPaciente = New System.Windows.Forms.ComboBox()
        Me.btnEliminarTurno = New System.Windows.Forms.Button()
        Me.gbFiltros.SuspendLayout()
        CType(Me.dgvTurnos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbAltaTurno.SuspendLayout()
        Me.SuspendLayout()
        '
        'gbFiltros
        '
        Me.gbFiltros.Controls.Add(Me.btnFiltrar)
        Me.gbFiltros.Controls.Add(Me.chkFiltroFecha)
        Me.gbFiltros.Controls.Add(Me.dtpFiltroFecha)
        Me.gbFiltros.Controls.Add(Me.Label2)
        Me.gbFiltros.Controls.Add(Me.cmbFiltroMedico)
        Me.gbFiltros.Controls.Add(Me.Label1)
        Me.gbFiltros.Controls.Add(Me.cmbFiltroEspecialidad)
        Me.gbFiltros.Location = New System.Drawing.Point(12, 12)
        Me.gbFiltros.Name = "gbFiltros"
        Me.gbFiltros.Size = New System.Drawing.Size(860, 50)
        Me.gbFiltros.TabIndex = 0
        Me.gbFiltros.TabStop = False
        Me.gbFiltros.Text = "Filtros de Búsqueda"
        '
        'btnFiltrar
        '
        Me.btnFiltrar.Location = New System.Drawing.Point(768, 17)
        Me.btnFiltrar.Name = "btnFiltrar"
        Me.btnFiltrar.Size = New System.Drawing.Size(75, 23)
        Me.btnFiltrar.TabIndex = 4
        Me.btnFiltrar.Text = "FILTRAR"
        Me.btnFiltrar.UseVisualStyleBackColor = True
        '
        'chkFiltroFecha
        '
        Me.chkFiltroFecha.AutoSize = True
        Me.chkFiltroFecha.Location = New System.Drawing.Point(489, 21)
        Me.chkFiltroFecha.Name = "chkFiltroFecha"
        Me.chkFiltroFecha.Size = New System.Drawing.Size(95, 17)
        Me.chkFiltroFecha.TabIndex = 2
        Me.chkFiltroFecha.Text = "Filtrar por Fecha"
        Me.chkFiltroFecha.UseVisualStyleBackColor = True
        '
        'dtpFiltroFecha
        '
        Me.dtpFiltroFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFiltroFecha.Location = New System.Drawing.Point(588, 18)
        Me.dtpFiltroFecha.Name = "dtpFiltroFecha"
        Me.dtpFiltroFecha.Size = New System.Drawing.Size(120, 20)
        Me.dtpFiltroFecha.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(260, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Médico:"
        '
        'cmbFiltroMedico
        '
        Me.cmbFiltroMedico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFiltroMedico.FormattingEnabled = True
        Me.cmbFiltroMedico.Location = New System.Drawing.Point(308, 18)
        Me.cmbFiltroMedico.Name = "cmbFiltroMedico"
        Me.cmbFiltroMedico.Size = New System.Drawing.Size(150, 21)
        Me.cmbFiltroMedico.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(15, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(70, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Especialidad:"
        '
        'cmbFiltroEspecialidad
        '
        Me.cmbFiltroEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFiltroEspecialidad.FormattingEnabled = True
        Me.cmbFiltroEspecialidad.Location = New System.Drawing.Point(91, 18)
        Me.cmbFiltroEspecialidad.Name = "cmbFiltroEspecialidad"
        Me.cmbFiltroEspecialidad.Size = New System.Drawing.Size(150, 21)
        Me.cmbFiltroEspecialidad.TabIndex = 0
        '
        'dgvTurnos
        '
        Me.dgvTurnos.AllowUserToAddRows = False
        Me.dgvTurnos.AllowUserToDeleteRows = False
        Me.dgvTurnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTurnos.Location = New System.Drawing.Point(12, 75)
        Me.dgvTurnos.MultiSelect = False
        Me.dgvTurnos.Name = "dgvTurnos"
        Me.dgvTurnos.ReadOnly = True
        Me.dgvTurnos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTurnos.Size = New System.Drawing.Size(517, 395)
        Me.dgvTurnos.TabIndex = 1
        '
        'gbAltaTurno
        '
        Me.gbAltaTurno.Controls.Add(Me.lblPacienteAlta)
        Me.gbAltaTurno.Controls.Add(Me.btnGuardarTurno)
        Me.gbAltaTurno.Controls.Add(Me.Label7)
        Me.gbAltaTurno.Controls.Add(Me.cmbEstadoTurno)
        Me.gbAltaTurno.Controls.Add(Me.Label6)
        Me.gbAltaTurno.Controls.Add(Me.txtMotivoTurno)
        Me.gbAltaTurno.Controls.Add(Me.Label5)
        Me.gbAltaTurno.Controls.Add(Me.cmbHoraTurno)
        Me.gbAltaTurno.Controls.Add(Me.Label4)
        Me.gbAltaTurno.Controls.Add(Me.dtpFechaTurno)
        Me.gbAltaTurno.Controls.Add(Me.Label3)
        Me.gbAltaTurno.Controls.Add(Me.cmbMedico)
        Me.gbAltaTurno.Controls.Add(Me.lblPaciente)
        Me.gbAltaTurno.Controls.Add(Me.cmbPaciente)
        Me.gbAltaTurno.Location = New System.Drawing.Point(545, 75)
        Me.gbAltaTurno.Name = "gbAltaTurno"
        Me.gbAltaTurno.Size = New System.Drawing.Size(327, 354)
        Me.gbAltaTurno.TabIndex = 2
        Me.gbAltaTurno.TabStop = False
        Me.gbAltaTurno.Text = "Agendar Turno"
        '
        'lblPacienteAlta
        '
        Me.lblPacienteAlta.AutoSize = True
        Me.lblPacienteAlta.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblPacienteAlta.Location = New System.Drawing.Point(82, 33)
        Me.lblPacienteAlta.Name = "lblPacienteAlta"
        Me.lblPacienteAlta.Size = New System.Drawing.Size(0, 13)
        Me.lblPacienteAlta.TabIndex = 13
        Me.lblPacienteAlta.Visible = False
        '
        'btnGuardarTurno
        '
        Me.btnGuardarTurno.Location = New System.Drawing.Point(82, 301)
        Me.btnGuardarTurno.Name = "btnGuardarTurno"
        Me.btnGuardarTurno.Size = New System.Drawing.Size(220, 35)
        Me.btnGuardarTurno.TabIndex = 6
        Me.btnGuardarTurno.Text = "AGENDAR TURNO"
        Me.btnGuardarTurno.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(15, 263)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(43, 13)
        Me.Label7.TabIndex = 11
        Me.Label7.Text = "Estado:"
        '
        'cmbEstadoTurno
        '
        Me.cmbEstadoTurno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEstadoTurno.FormattingEnabled = True
        Me.cmbEstadoTurno.Location = New System.Drawing.Point(82, 260)
        Me.cmbEstadoTurno.Name = "cmbEstadoTurno"
        Me.cmbEstadoTurno.Size = New System.Drawing.Size(220, 21)
        Me.cmbEstadoTurno.TabIndex = 5
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 178)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(42, 13)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Motivo:"
        '
        'txtMotivoTurno
        '
        Me.txtMotivoTurno.Location = New System.Drawing.Point(82, 175)
        Me.txtMotivoTurno.Multiline = True
        Me.txtMotivoTurno.Name = "txtMotivoTurno"
        Me.txtMotivoTurno.Size = New System.Drawing.Size(220, 70)
        Me.txtMotivoTurno.TabIndex = 4
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(15, 142)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(33, 13)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Hora:"
        '
        'cmbHoraTurno
        '
        Me.cmbHoraTurno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbHoraTurno.FormattingEnabled = True
        Me.cmbHoraTurno.Location = New System.Drawing.Point(82, 139)
        Me.cmbHoraTurno.Name = "cmbHoraTurno"
        Me.cmbHoraTurno.Size = New System.Drawing.Size(220, 21)
        Me.cmbHoraTurno.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(15, 108)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 13)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Fecha:"
        '
        'dtpFechaTurno
        '
        Me.dtpFechaTurno.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFechaTurno.Location = New System.Drawing.Point(82, 102)
        Me.dtpFechaTurno.Name = "dtpFechaTurno"
        Me.dtpFechaTurno.Size = New System.Drawing.Size(220, 20)
        Me.dtpFechaTurno.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(15, 68)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Médico:*"
        '
        'cmbMedico
        '
        Me.cmbMedico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMedico.FormattingEnabled = True
        Me.cmbMedico.Location = New System.Drawing.Point(82, 65)
        Me.cmbMedico.Name = "cmbMedico"
        Me.cmbMedico.Size = New System.Drawing.Size(220, 21)
        Me.cmbMedico.TabIndex = 1
        '
        'lblPaciente
        '
        Me.lblPaciente.AutoSize = True
        Me.lblPaciente.Location = New System.Drawing.Point(15, 33)
        Me.lblPaciente.Name = "lblPaciente"
        Me.lblPaciente.Size = New System.Drawing.Size(56, 13)
        Me.lblPaciente.TabIndex = 1
        Me.lblPaciente.Text = "Paciente:*"
        '
        'cmbPaciente
        '
        Me.cmbPaciente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPaciente.FormattingEnabled = True
        Me.cmbPaciente.Location = New System.Drawing.Point(82, 30)
        Me.cmbPaciente.Name = "cmbPaciente"
        Me.cmbPaciente.Size = New System.Drawing.Size(220, 21)
        Me.cmbPaciente.TabIndex = 0
        '
        'btnEliminarTurno
        '
        Me.btnEliminarTurno.Location = New System.Drawing.Point(627, 435)
        Me.btnEliminarTurno.Name = "btnEliminarTurno"
        Me.btnEliminarTurno.Size = New System.Drawing.Size(220, 35)
        Me.btnEliminarTurno.TabIndex = 3
        Me.btnEliminarTurno.Text = "ELIMINAR / CANCELAR TURNO"
        Me.btnEliminarTurno.UseVisualStyleBackColor = True
        '
        'frmTurnos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 482)
        Me.Controls.Add(Me.btnEliminarTurno)
        Me.Controls.Add(Me.gbAltaTurno)
        Me.Controls.Add(Me.dgvTurnos)
        Me.Controls.Add(Me.gbFiltros)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmTurnos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Gestión de Turnos y Guardias Médicas"
        Me.gbFiltros.ResumeLayout(False)
        Me.gbFiltros.PerformLayout()
        CType(Me.dgvTurnos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbAltaTurno.ResumeLayout(False)
        Me.gbAltaTurno.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gbFiltros As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbFiltroEspecialidad As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbFiltroMedico As System.Windows.Forms.ComboBox
    Friend WithEvents chkFiltroFecha As System.Windows.Forms.CheckBox
    Friend WithEvents dtpFiltroFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnFiltrar As System.Windows.Forms.Button
    Friend WithEvents dgvTurnos As System.Windows.Forms.DataGridView
    Friend WithEvents gbAltaTurno As System.Windows.Forms.GroupBox
    Friend WithEvents lblPaciente As System.Windows.Forms.Label
    Friend WithEvents cmbPaciente As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbMedico As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents dtpFechaTurno As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cmbHoraTurno As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtMotivoTurno As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbEstadoTurno As System.Windows.Forms.ComboBox
    Friend WithEvents btnGuardarTurno As System.Windows.Forms.Button
    Friend WithEvents btnEliminarTurno As System.Windows.Forms.Button
    Friend WithEvents lblPacienteAlta As System.Windows.Forms.Label
End Class
