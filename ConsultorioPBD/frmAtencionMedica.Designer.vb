<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAtencionMedica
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
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.dgvAgenda = New System.Windows.Forms.DataGridView()
        Me.gbAtencion = New System.Windows.Forms.GroupBox()
        Me.lblObraSocial = New System.Windows.Forms.Label()
        Me.lblDni = New System.Windows.Forms.Label()
        Me.lblPaciente = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSintomas = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtDiagPrevio = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtTratAnt = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtMedActual = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtAntFam = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtDiagnostico = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtEstudios = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtReceta = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtObs = New System.Windows.Forms.TextBox()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        CType(Me.dgvAgenda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbAtencion.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitulo.ForeColor = System.Drawing.Color.Navy
        Me.lblTitulo.Location = New System.Drawing.Point(12, 9)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(262, 21)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Agenda de Atención del Médico"
        '
        'dgvAgenda
        '
        Me.dgvAgenda.AllowUserToAddRows = False
        Me.dgvAgenda.AllowUserToDeleteRows = False
        Me.dgvAgenda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvAgenda.Location = New System.Drawing.Point(16, 45)
        Me.dgvAgenda.MultiSelect = False
        Me.dgvAgenda.Name = "dgvAgenda"
        Me.dgvAgenda.ReadOnly = True
        Me.dgvAgenda.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvAgenda.Size = New System.Drawing.Size(430, 600)
        Me.dgvAgenda.TabIndex = 1
        '
        'gbAtencion
        '
        Me.gbAtencion.Controls.Add(Me.btnLimpiar)
        Me.gbAtencion.Controls.Add(Me.btnGuardar)
        Me.gbAtencion.Controls.Add(Me.txtObs)
        Me.gbAtencion.Controls.Add(Me.Label9)
        Me.gbAtencion.Controls.Add(Me.txtReceta)
        Me.gbAtencion.Controls.Add(Me.Label8)
        Me.gbAtencion.Controls.Add(Me.txtEstudios)
        Me.gbAtencion.Controls.Add(Me.Label7)
        Me.gbAtencion.Controls.Add(Me.txtDiagnostico)
        Me.gbAtencion.Controls.Add(Me.Label6)
        Me.gbAtencion.Controls.Add(Me.txtAntFam)
        Me.gbAtencion.Controls.Add(Me.Label5)
        Me.gbAtencion.Controls.Add(Me.txtMedActual)
        Me.gbAtencion.Controls.Add(Me.Label4)
        Me.gbAtencion.Controls.Add(Me.txtTratAnt)
        Me.gbAtencion.Controls.Add(Me.Label3)
        Me.gbAtencion.Controls.Add(Me.txtDiagPrevio)
        Me.gbAtencion.Controls.Add(Me.Label2)
        Me.gbAtencion.Controls.Add(Me.txtSintomas)
        Me.gbAtencion.Controls.Add(Me.Label1)
        Me.gbAtencion.Controls.Add(Me.lblObraSocial)
        Me.gbAtencion.Controls.Add(Me.lblDni)
        Me.gbAtencion.Controls.Add(Me.lblPaciente)
        Me.gbAtencion.Location = New System.Drawing.Point(460, 45)
        Me.gbAtencion.Name = "gbAtencion"
        Me.gbAtencion.Size = New System.Drawing.Size(490, 600)
        Me.gbAtencion.TabIndex = 2
        Me.gbAtencion.TabStop = False
        Me.gbAtencion.Text = "Evolución de Historia Clínica"
        '
        'lblObraSocial
        '
        Me.lblObraSocial.AutoSize = True
        Me.lblObraSocial.Location = New System.Drawing.Point(320, 48)
        Me.lblObraSocial.Name = "lblObraSocial"
        Me.lblObraSocial.Size = New System.Drawing.Size(68, 13)
        Me.lblObraSocial.TabIndex = 2
        Me.lblObraSocial.Text = "Obra Social: -"
        '
        'lblDni
        '
        Me.lblDni.AutoSize = True
        Me.lblDni.Location = New System.Drawing.Point(15, 48)
        Me.lblDni.Name = "lblDni"
        Me.lblDni.Size = New System.Drawing.Size(35, 13)
        Me.lblDni.TabIndex = 1
        Me.lblDni.Text = "DNI: -"
        '
        'lblPaciente
        '
        Me.lblPaciente.AutoSize = True
        Me.lblPaciente.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPaciente.ForeColor = System.Drawing.Color.Navy
        Me.lblPaciente.Location = New System.Drawing.Point(15, 23)
        Me.lblPaciente.Name = "lblPaciente"
        Me.lblPaciente.Size = New System.Drawing.Size(225, 15)
        Me.lblPaciente.TabIndex = 0
        Me.lblPaciente.Text = "Paciente: Seleccione de la agenda"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(15, 78)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Síntomas:*"
        '
        'txtSintomas
        '
        Me.txtSintomas.Location = New System.Drawing.Point(110, 75)
        Me.txtSintomas.Multiline = True
        Me.txtSintomas.Name = "txtSintomas"
        Me.txtSintomas.Size = New System.Drawing.Size(360, 45)
        Me.txtSintomas.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 131)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Diag. Previo:"
        '
        'txtDiagPrevio
        '
        Me.txtDiagPrevio.Location = New System.Drawing.Point(110, 128)
        Me.txtDiagPrevio.Multiline = True
        Me.txtDiagPrevio.Name = "txtDiagPrevio"
        Me.txtDiagPrevio.Size = New System.Drawing.Size(360, 35)
        Me.txtDiagPrevio.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(15, 174)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(73, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Tratamiento A:"
        '
        'txtTratAnt
        '
        Me.txtTratAnt.Location = New System.Drawing.Point(110, 171)
        Me.txtTratAnt.Multiline = True
        Me.txtTratAnt.Name = "txtTratAnt"
        Me.txtTratAnt.Size = New System.Drawing.Size(360, 35)
        Me.txtTratAnt.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(15, 217)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(89, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Medicación Act.:"
        '
        'txtMedActual
        '
        Me.txtMedActual.Location = New System.Drawing.Point(110, 214)
        Me.txtMedActual.Multiline = True
        Me.txtMedActual.Name = "txtMedActual"
        Me.txtMedActual.Size = New System.Drawing.Size(360, 35)
        Me.txtMedActual.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(15, 260)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(91, 13)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Antecedentes F.:"
        '
        'txtAntFam
        '
        Me.txtAntFam.Location = New System.Drawing.Point(110, 257)
        Me.txtAntFam.Multiline = True
        Me.txtAntFam.Name = "txtAntFam"
        Me.txtAntFam.Size = New System.Drawing.Size(360, 35)
        Me.txtAntFam.TabIndex = 4
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 303)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 13)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Diagnóstico:*"
        '
        'txtDiagnostico
        '
        Me.txtDiagnostico.Location = New System.Drawing.Point(110, 300)
        Me.txtDiagnostico.Multiline = True
        Me.txtDiagnostico.Name = "txtDiagnostico"
        Me.txtDiagnostico.Size = New System.Drawing.Size(360, 45)
        Me.txtDiagnostico.TabIndex = 5
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(15, 356)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(78, 13)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "Estudios Sol.:"
        '
        'txtEstudios
        '
        Me.txtEstudios.Location = New System.Drawing.Point(110, 353)
        Me.txtEstudios.Multiline = True
        Me.txtEstudios.Name = "txtEstudios"
        Me.txtEstudios.Size = New System.Drawing.Size(360, 35)
        Me.txtEstudios.TabIndex = 6
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(15, 399)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(81, 13)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Receta Médica:"
        '
        'txtReceta
        '
        Me.txtReceta.Location = New System.Drawing.Point(110, 396)
        Me.txtReceta.Multiline = True
        Me.txtReceta.Name = "txtReceta"
        Me.txtReceta.Size = New System.Drawing.Size(360, 45)
        Me.txtReceta.TabIndex = 7
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(15, 452)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(81, 13)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "Observaciones:"
        '
        'txtObs
        '
        Me.txtObs.Location = New System.Drawing.Point(110, 449)
        Me.txtObs.Multiline = True
        Me.txtObs.Name = "txtObs"
        Me.txtObs.Size = New System.Drawing.Size(360, 45)
        Me.txtObs.TabIndex = 8
        '
        'btnGuardar
        '
        Me.btnGuardar.Location = New System.Drawing.Point(110, 510)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(150, 40)
        Me.btnGuardar.TabIndex = 9
        Me.btnGuardar.Text = "REGISTRAR ATENCIÓN"
        Me.btnGuardar.UseVisualStyleBackColor = True
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Location = New System.Drawing.Point(280, 510)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(150, 40)
        Me.btnLimpiar.TabIndex = 10
        Me.btnLimpiar.Text = "LIMPIAR"
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'frmAtencionMedica
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(964, 661)
        Me.Controls.Add(Me.gbAtencion)
        Me.Controls.Add(Me.dgvAgenda)
        Me.Controls.Add(Me.lblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmAtencionMedica"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Módulo de Atención y Carga de Evolución Médica"
        Me.gbAtencion.ResumeLayout(False)
        Me.gbAtencion.PerformLayout()
        CType(Me.dgvAgenda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents dgvAgenda As System.Windows.Forms.DataGridView
    Friend WithEvents gbAtencion As System.Windows.Forms.GroupBox
    Friend WithEvents lblObraSocial As System.Windows.Forms.Label
    Friend WithEvents lblDni As System.Windows.Forms.Label
    Friend WithEvents lblPaciente As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSintomas As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtDiagPrevio As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtTratAnt As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtMedActual As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtAntFam As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtDiagnostico As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtEstudios As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtReceta As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtObs As System.Windows.Forms.TextBox
    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
End Class
