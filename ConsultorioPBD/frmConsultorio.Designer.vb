<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConsultorio
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lstPacientes = New System.Windows.Forms.ListBox()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.lblCodigo = New System.Windows.Forms.Label()
        Me.lblDni = New System.Windows.Forms.Label()
        Me.lblFecNac = New System.Windows.Forms.Label()
        Me.lblTel = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtCod = New System.Windows.Forms.TextBox()
        Me.txtNom = New System.Windows.Forms.TextBox()
        Me.txtDni = New System.Windows.Forms.TextBox()
        Me.txtFecNac = New System.Windows.Forms.TextBox()
        Me.txtTel = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.grbPaciente = New System.Windows.Forms.GroupBox()
        Me.btnAgregar = New System.Windows.Forms.Button()
        Me.btnModificar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.lblCantPacientes = New System.Windows.Forms.Label()
        Me.txtBuscar = New System.Windows.Forms.TextBox()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.btnTurnos = New System.Windows.Forms.Button()
        Me.grbPaciente.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstPacientes
        '
        Me.lstPacientes.FormattingEnabled = True
        Me.lstPacientes.Location = New System.Drawing.Point(36, 93)
        Me.lstPacientes.Name = "lstPacientes"
        Me.lstPacientes.Size = New System.Drawing.Size(194, 303)
        Me.lstPacientes.TabIndex = 0
        '
        'lblNombre
        '
        Me.lblNombre.AutoSize = True
        Me.lblNombre.Location = New System.Drawing.Point(41, 72)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(54, 13)
        Me.lblNombre.TabIndex = 1
        Me.lblNombre.Text = "NOMBRE"
        '
        'lblCodigo
        '
        Me.lblCodigo.AutoSize = True
        Me.lblCodigo.Location = New System.Drawing.Point(43, 33)
        Me.lblCodigo.Name = "lblCodigo"
        Me.lblCodigo.Size = New System.Drawing.Size(49, 13)
        Me.lblCodigo.TabIndex = 2
        Me.lblCodigo.Text = "CODIGO"
        '
        'lblDni
        '
        Me.lblDni.AutoSize = True
        Me.lblDni.Location = New System.Drawing.Point(55, 111)
        Me.lblDni.Name = "lblDni"
        Me.lblDni.Size = New System.Drawing.Size(26, 13)
        Me.lblDni.TabIndex = 3
        Me.lblDni.Text = "DNI"
        '
        'lblFecNac
        '
        Me.lblFecNac.AutoSize = True
        Me.lblFecNac.Location = New System.Drawing.Point(18, 153)
        Me.lblFecNac.Name = "lblFecNac"
        Me.lblFecNac.Size = New System.Drawing.Size(112, 13)
        Me.lblFecNac.TabIndex = 4
        Me.lblFecNac.Text = "FECHA NACIMIENTO"
        '
        'lblTel
        '
        Me.lblTel.AutoSize = True
        Me.lblTel.Location = New System.Drawing.Point(35, 190)
        Me.lblTel.Name = "lblTel"
        Me.lblTel.Size = New System.Drawing.Size(64, 13)
        Me.lblTel.TabIndex = 5
        Me.lblTel.Text = "TELEFONO"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(47, 233)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(39, 13)
        Me.lblEmail.TabIndex = 6
        Me.lblEmail.Text = "EMAIL"
        '
        'txtCod
        '
        Me.txtCod.Location = New System.Drawing.Point(155, 30)
        Me.txtCod.Name = "txtCod"
        Me.txtCod.Size = New System.Drawing.Size(238, 20)
        Me.txtCod.TabIndex = 7
        '
        'txtNom
        '
        Me.txtNom.Location = New System.Drawing.Point(155, 72)
        Me.txtNom.Name = "txtNom"
        Me.txtNom.Size = New System.Drawing.Size(238, 20)
        Me.txtNom.TabIndex = 8
        '
        'txtDni
        '
        Me.txtDni.Location = New System.Drawing.Point(155, 111)
        Me.txtDni.Name = "txtDni"
        Me.txtDni.Size = New System.Drawing.Size(238, 20)
        Me.txtDni.TabIndex = 9
        '
        'txtFecNac
        '
        Me.txtFecNac.Location = New System.Drawing.Point(155, 150)
        Me.txtFecNac.Name = "txtFecNac"
        Me.txtFecNac.Size = New System.Drawing.Size(238, 20)
        Me.txtFecNac.TabIndex = 10
        '
        'txtTel
        '
        Me.txtTel.Location = New System.Drawing.Point(155, 187)
        Me.txtTel.Name = "txtTel"
        Me.txtTel.Size = New System.Drawing.Size(238, 20)
        Me.txtTel.TabIndex = 11
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(155, 230)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(238, 20)
        Me.txtEmail.TabIndex = 12
        '
        'grbPaciente
        '
        Me.grbPaciente.BackColor = System.Drawing.Color.FloralWhite
        Me.grbPaciente.Controls.Add(Me.txtEmail)
        Me.grbPaciente.Controls.Add(Me.lblFecNac)
        Me.grbPaciente.Controls.Add(Me.txtTel)
        Me.grbPaciente.Controls.Add(Me.txtFecNac)
        Me.grbPaciente.Controls.Add(Me.txtDni)
        Me.grbPaciente.Controls.Add(Me.txtNom)
        Me.grbPaciente.Controls.Add(Me.txtCod)
        Me.grbPaciente.Controls.Add(Me.lblEmail)
        Me.grbPaciente.Controls.Add(Me.lblTel)
        Me.grbPaciente.Controls.Add(Me.lblDni)
        Me.grbPaciente.Controls.Add(Me.lblCodigo)
        Me.grbPaciente.Controls.Add(Me.lblNombre)
        Me.grbPaciente.Location = New System.Drawing.Point(250, 93)
        Me.grbPaciente.Name = "grbPaciente"
        Me.grbPaciente.Size = New System.Drawing.Size(444, 303)
        Me.grbPaciente.TabIndex = 13
        Me.grbPaciente.TabStop = False
        Me.grbPaciente.Text = "ALTA PACIENTE"
        '
        'btnAgregar
        '
        Me.btnAgregar.Location = New System.Drawing.Point(741, 123)
        Me.btnAgregar.Name = "btnAgregar"
        Me.btnAgregar.Size = New System.Drawing.Size(75, 23)
        Me.btnAgregar.TabIndex = 14
        Me.btnAgregar.Text = "AGREGAR"
        Me.btnAgregar.UseVisualStyleBackColor = True
        '
        'btnModificar
        '
        Me.btnModificar.Location = New System.Drawing.Point(741, 194)
        Me.btnModificar.Name = "btnModificar"
        Me.btnModificar.Size = New System.Drawing.Size(75, 23)
        Me.btnModificar.TabIndex = 15
        Me.btnModificar.Text = "MODIFICAR"
        Me.btnModificar.UseVisualStyleBackColor = True
        '
        'btnEliminar
        '
        Me.btnEliminar.Location = New System.Drawing.Point(741, 338)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(75, 23)
        Me.btnEliminar.TabIndex = 16
        Me.btnEliminar.Text = "ELIMINAR"
        Me.btnEliminar.UseVisualStyleBackColor = True
        '
        'lblCantPacientes
        '
        Me.lblCantPacientes.AutoSize = True
        Me.lblCantPacientes.Location = New System.Drawing.Point(68, 415)
        Me.lblCantPacientes.Name = "lblCantPacientes"
        Me.lblCantPacientes.Size = New System.Drawing.Size(105, 13)
        Me.lblCantPacientes.TabIndex = 17
        Me.lblCantPacientes.Text = "CANT. PACIENTES:"
        '
        'txtBuscar
        '
        Me.txtBuscar.Location = New System.Drawing.Point(131, 37)
        Me.txtBuscar.Name = "txtBuscar"
        Me.txtBuscar.Size = New System.Drawing.Size(238, 20)
        Me.txtBuscar.TabIndex = 18
        '
        'btnBuscar
        '
        Me.btnBuscar.Location = New System.Drawing.Point(38, 34)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(75, 23)
        Me.btnBuscar.TabIndex = 19
        Me.btnBuscar.Text = "BUSCAR"
        Me.btnBuscar.UseVisualStyleBackColor = True
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Location = New System.Drawing.Point(741, 264)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(75, 23)
        Me.btnLimpiar.TabIndex = 20
        Me.btnLimpiar.Text = "LIMPIAR"
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'btnTurnos
        '
        Me.btnTurnos.Location = New System.Drawing.Point(520, 37)
        Me.btnTurnos.Name = "btnTurnos"
        Me.btnTurnos.Size = New System.Drawing.Size(174, 23)
        Me.btnTurnos.TabIndex = 21
        Me.btnTurnos.Text = "GESTIONAR TURNOS"
        Me.btnTurnos.UseVisualStyleBackColor = True
        '
        'frmConsultorio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(859, 462)
        Me.Controls.Add(Me.btnTurnos)
        Me.Controls.Add(Me.btnLimpiar)
        Me.Controls.Add(Me.btnBuscar)
        Me.Controls.Add(Me.txtBuscar)
        Me.Controls.Add(Me.lblCantPacientes)
        Me.Controls.Add(Me.btnEliminar)
        Me.Controls.Add(Me.btnModificar)
        Me.Controls.Add(Me.btnAgregar)
        Me.Controls.Add(Me.grbPaciente)
        Me.Controls.Add(Me.lstPacientes)
        Me.Name = "frmConsultorio"
        Me.Text = " "
        Me.grbPaciente.ResumeLayout(False)
        Me.grbPaciente.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lstPacientes As System.Windows.Forms.ListBox
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents lblCodigo As System.Windows.Forms.Label
    Friend WithEvents lblDni As System.Windows.Forms.Label
    Friend WithEvents lblFecNac As System.Windows.Forms.Label
    Friend WithEvents lblTel As System.Windows.Forms.Label
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtCod As System.Windows.Forms.TextBox
    Friend WithEvents txtNom As System.Windows.Forms.TextBox
    Friend WithEvents txtDni As System.Windows.Forms.TextBox
    Friend WithEvents txtFecNac As System.Windows.Forms.TextBox
    Friend WithEvents txtTel As System.Windows.Forms.TextBox
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents grbPaciente As System.Windows.Forms.GroupBox
    Friend WithEvents btnAgregar As System.Windows.Forms.Button
    Friend WithEvents btnModificar As System.Windows.Forms.Button
    Friend WithEvents btnEliminar As System.Windows.Forms.Button
    Friend WithEvents lblCantPacientes As System.Windows.Forms.Label
    Friend WithEvents txtBuscar As System.Windows.Forms.TextBox
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents btnTurnos As System.Windows.Forms.Button

End Class
