<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRegistro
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbRol = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtDni = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtApellido = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dtpFechaNac = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cmbSexo = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.picFoto = New System.Windows.Forms.PictureBox()
        Me.btnSubirFoto = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtClave = New System.Windows.Forms.TextBox()
        Me.pnlPaciente = New System.Windows.Forms.Panel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtNroAfiliado = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtPlan = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtObraSocial = New System.Windows.Forms.TextBox()
        Me.chkInvestigacion = New System.Windows.Forms.CheckBox()
        Me.chkTerminos = New System.Windows.Forms.CheckBox()
        Me.pnlAcompanante = New System.Windows.Forms.Panel()
        Me.chkVinoPolicia = New System.Windows.Forms.CheckBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.txtDomAco = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txtDniAco = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtNomEmerg = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtTelEmerg = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtTelAco = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtApeAco = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtNomAco = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtParentesco = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.pnlProfesional = New System.Windows.Forms.Panel()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.txtAnosExp = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtUniversidad = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtMatricula = New System.Windows.Forms.TextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.cmbEspecialidad = New System.Windows.Forms.ComboBox()
        Me.pnlSecretaria = New System.Windows.Forms.Panel()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.cmbTurnoSecre = New System.Windows.Forms.ComboBox()
        Me.btnAceptar = New System.Windows.Forms.Button()
        Me.btnCancelar = New System.Windows.Forms.Button()
        CType(Me.picFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPaciente.SuspendLayout()
        Me.pnlAcompanante.SuspendLayout()
        Me.pnlProfesional.SuspendLayout()
        Me.pnlSecretaria.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(12, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Tipo de Registro:"
        '
        'cmbRol
        '
        Me.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRol.FormattingEnabled = True
        Me.cmbRol.Location = New System.Drawing.Point(113, 12)
        Me.cmbRol.Name = "cmbRol"
        Me.cmbRol.Size = New System.Drawing.Size(150, 21)
        Me.cmbRol.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 53)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(29, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "DNI:"
        '
        'txtDni
        '
        Me.txtDni.Location = New System.Drawing.Point(80, 50)
        Me.txtDni.MaxLength = 20
        Me.txtDni.Name = "txtDni"
        Me.txtDni.Size = New System.Drawing.Size(183, 20)
        Me.txtDni.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 88)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Apellido:"
        '
        'txtApellido
        '
        Me.txtApellido.Location = New System.Drawing.Point(80, 85)
        Me.txtApellido.Name = "txtApellido"
        Me.txtApellido.Size = New System.Drawing.Size(183, 20)
        Me.txtApellido.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 123)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Nombre:"
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(80, 120)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(183, 20)
        Me.txtNombre.TabIndex = 4
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 159)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Fec. Nacim:"
        '
        'dtpFechaNac
        '
        Me.dtpFechaNac.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFechaNac.Location = New System.Drawing.Point(80, 155)
        Me.dtpFechaNac.Name = "dtpFechaNac"
        Me.dtpFechaNac.Size = New System.Drawing.Size(183, 20)
        Me.dtpFechaNac.TabIndex = 5
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 193)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(34, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Sexo:"
        '
        'cmbSexo
        '
        Me.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSexo.FormattingEnabled = True
        Me.cmbSexo.Location = New System.Drawing.Point(80, 190)
        Me.cmbSexo.Name = "cmbSexo"
        Me.cmbSexo.Size = New System.Drawing.Size(183, 21)
        Me.cmbSexo.TabIndex = 6
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(12, 228)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(52, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Teléfono:"
        '
        'txtTelefono
        '
        Me.txtTelefono.Location = New System.Drawing.Point(80, 225)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(183, 20)
        Me.txtTelefono.TabIndex = 7
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 263)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(35, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Email:"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(80, 260)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(183, 20)
        Me.txtEmail.TabIndex = 8
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(12, 298)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(55, 13)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Dirección:"
        '
        'txtDireccion
        '
        Me.txtDireccion.Location = New System.Drawing.Point(80, 295)
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(183, 20)
        Me.txtDireccion.TabIndex = 9
        '
        'picFoto
        '
        Me.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picFoto.Location = New System.Drawing.Point(294, 50)
        Me.picFoto.Name = "picFoto"
        Me.picFoto.Size = New System.Drawing.Size(110, 110)
        Me.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picFoto.TabIndex = 18
        Me.picFoto.TabStop = False
        '
        'btnSubirFoto
        '
        Me.btnSubirFoto.Location = New System.Drawing.Point(294, 166)
        Me.btnSubirFoto.Name = "btnSubirFoto"
        Me.btnSubirFoto.Size = New System.Drawing.Size(110, 23)
        Me.btnSubirFoto.TabIndex = 10
        Me.btnSubirFoto.Text = "Cargar Foto"
        Me.btnSubirFoto.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.Location = New System.Drawing.Point(291, 208)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(52, 15)
        Me.Label10.TabIndex = 20
        Me.Label10.Text = "Usuario:"
        '
        'txtUsuario
        '
        Me.txtUsuario.Location = New System.Drawing.Point(294, 225)
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(110, 20)
        Me.txtUsuario.TabIndex = 11
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.Location = New System.Drawing.Point(291, 253)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(72, 15)
        Me.Label11.TabIndex = 22
        Me.Label11.Text = "Contraseña:"
        '
        'txtClave
        '
        Me.txtClave.Location = New System.Drawing.Point(294, 270)
        Me.txtClave.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtClave.Name = "txtClave"
        Me.txtClave.Size = New System.Drawing.Size(110, 20)
        Me.txtClave.TabIndex = 12
        '
        'pnlPaciente
        '
        Me.pnlPaciente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlPaciente.Controls.Add(Me.Label14)
        Me.pnlPaciente.Controls.Add(Me.txtNroAfiliado)
        Me.pnlPaciente.Controls.Add(Me.Label13)
        Me.pnlPaciente.Controls.Add(Me.txtPlan)
        Me.pnlPaciente.Controls.Add(Me.Label12)
        Me.pnlPaciente.Controls.Add(Me.txtObraSocial)
        Me.pnlPaciente.Controls.Add(Me.chkInvestigacion)
        Me.pnlPaciente.Controls.Add(Me.chkTerminos)
        Me.pnlPaciente.Location = New System.Drawing.Point(15, 335)
        Me.pnlPaciente.Name = "pnlPaciente"
        Me.pnlPaciente.Size = New System.Drawing.Size(389, 137)
        Me.pnlPaciente.TabIndex = 13
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(9, 68)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(64, 13)
        Me.Label14.TabIndex = 7
        Me.Label14.Text = "Nro Afiliado:"
        '
        'txtNroAfiliado
        '
        Me.txtNroAfiliado.Location = New System.Drawing.Point(82, 65)
        Me.txtNroAfiliado.Name = "txtNroAfiliado"
        Me.txtNroAfiliado.Size = New System.Drawing.Size(296, 20)
        Me.txtNroAfiliado.TabIndex = 2
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(220, 39)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(31, 13)
        Me.Label13.TabIndex = 5
        Me.Label13.Text = "Plan:"
        '
        'txtPlan
        '
        Me.txtPlan.Location = New System.Drawing.Point(260, 36)
        Me.txtPlan.Name = "txtPlan"
        Me.txtPlan.Size = New System.Drawing.Size(118, 20)
        Me.txtPlan.TabIndex = 1
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(9, 39)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(65, 13)
        Me.Label12.TabIndex = 3
        Me.Label12.Text = "Obra Social:"
        '
        'txtObraSocial
        '
        Me.txtObraSocial.Location = New System.Drawing.Point(82, 36)
        Me.txtObraSocial.Name = "txtObraSocial"
        Me.txtObraSocial.Size = New System.Drawing.Size(132, 20)
        Me.txtObraSocial.TabIndex = 0
        '
        'chkInvestigacion
        '
        Me.chkInvestigacion.AutoSize = True
        Me.chkInvestigacion.Location = New System.Drawing.Point(12, 114)
        Me.chkInvestigacion.Name = "chkInvestigacion"
        Me.chkInvestigacion.Size = New System.Drawing.Size(256, 17)
        Me.chkInvestigacion.TabIndex = 4
        Me.chkInvestigacion.Text = "Autorizo uso de mis datos para investigación cient."
        Me.chkInvestigacion.UseVisualStyleBackColor = True
        '
        'chkTerminos
        '
        Me.chkTerminos.AutoSize = True
        Me.chkTerminos.Location = New System.Drawing.Point(12, 91)
        Me.chkTerminos.Name = "chkTerminos"
        Me.chkTerminos.Size = New System.Drawing.Size(176, 17)
        Me.chkTerminos.TabIndex = 3
        Me.chkTerminos.Text = "Acepto los términos y condic. *"
        Me.chkTerminos.UseVisualStyleBackColor = True
        '
        'pnlAcompanante
        '
        Me.pnlAcompanante.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlAcompanante.Controls.Add(Me.chkVinoPolicia)
        Me.pnlAcompanante.Controls.Add(Me.Label23)
        Me.pnlAcompanante.Controls.Add(Me.txtDomAco)
        Me.pnlAcompanante.Controls.Add(Me.Label22)
        Me.pnlAcompanante.Controls.Add(Me.txtDniAco)
        Me.pnlAcompanante.Controls.Add(Me.Label21)
        Me.pnlAcompanante.Controls.Add(Me.txtNomEmerg)
        Me.pnlAcompanante.Controls.Add(Me.Label20)
        Me.pnlAcompanante.Controls.Add(Me.txtTelEmerg)
        Me.pnlAcompanante.Controls.Add(Me.Label19)
        Me.pnlAcompanante.Controls.Add(Me.txtTelAco)
        Me.pnlAcompanante.Controls.Add(Me.Label18)
        Me.pnlAcompanante.Controls.Add(Me.txtApeAco)
        Me.pnlAcompanante.Controls.Add(Me.Label17)
        Me.pnlAcompanante.Controls.Add(Me.txtNomAco)
        Me.pnlAcompanante.Controls.Add(Me.Label16)
        Me.pnlAcompanante.Controls.Add(Me.txtParentesco)
        Me.pnlAcompanante.Controls.Add(Me.Label15)
        Me.pnlAcompanante.Location = New System.Drawing.Point(423, 12)
        Me.pnlAcompanante.Name = "pnlAcompanante"
        Me.pnlAcompanante.Size = New System.Drawing.Size(331, 350)
        Me.pnlAcompanante.TabIndex = 14
        '
        'chkVinoPolicia
        '
        Me.chkVinoPolicia.AutoSize = True
        Me.chkVinoPolicia.Location = New System.Drawing.Point(95, 316)
        Me.chkVinoPolicia.Name = "chkVinoPolicia"
        Me.chkVinoPolicia.Size = New System.Drawing.Size(155, 17)
        Me.chkVinoPolicia.TabIndex = 8
        Me.chkVinoPolicia.Text = "Acompañado por la Policía"
        Me.chkVinoPolicia.UseVisualStyleBackColor = True
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(12, 283)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(66, 13)
        Me.Label23.TabIndex = 16
        Me.Label23.Text = "Contac Emerg:"
        '
        'txtDomAco
        '
        Me.txtDomAco.Location = New System.Drawing.Point(95, 212)
        Me.txtDomAco.Name = "txtDomAco"
        Me.txtDomAco.Size = New System.Drawing.Size(220, 20)
        Me.txtDomAco.TabIndex = 5
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(12, 248)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(61, 13)
        Me.Label22.TabIndex = 14
        Me.Label22.Text = "Tel. Emerg:"
        '
        'txtDniAco
        '
        Me.txtDniAco.Location = New System.Drawing.Point(95, 177)
        Me.txtDniAco.Name = "txtDniAco"
        Me.txtDniAco.Size = New System.Drawing.Size(220, 20)
        Me.txtDniAco.TabIndex = 4
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(12, 215)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(52, 13)
        Me.Label21.TabIndex = 12
        Me.Label21.Text = "Domicilio:"
        '
        'txtNomEmerg
        '
        Me.txtNomEmerg.Location = New System.Drawing.Point(95, 280)
        Me.txtNomEmerg.Name = "txtNomEmerg"
        Me.txtNomEmerg.Size = New System.Drawing.Size(220, 20)
        Me.txtNomEmerg.TabIndex = 7
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(12, 180)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(29, 13)
        Me.Label20.TabIndex = 10
        Me.Label20.Text = "DNI:"
        '
        'txtTelEmerg
        '
        Me.txtTelEmerg.Location = New System.Drawing.Point(95, 245)
        Me.txtTelEmerg.Name = "txtTelEmerg"
        Me.txtTelEmerg.Size = New System.Drawing.Size(220, 20)
        Me.txtTelEmerg.TabIndex = 6
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(12, 145)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(52, 13)
        Me.Label19.TabIndex = 8
        Me.Label19.Text = "Teléfono:"
        '
        'txtTelAco
        '
        Me.txtTelAco.Location = New System.Drawing.Point(95, 142)
        Me.txtTelAco.Name = "txtTelAco"
        Me.txtTelAco.Size = New System.Drawing.Size(220, 20)
        Me.txtTelAco.TabIndex = 3
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(12, 110)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(47, 13)
        Me.Label18.TabIndex = 6
        Me.Label18.Text = "Apellido:"
        '
        'txtApeAco
        '
        Me.txtApeAco.Location = New System.Drawing.Point(95, 107)
        Me.txtApeAco.Name = "txtApeAco"
        Me.txtApeAco.Size = New System.Drawing.Size(220, 20)
        Me.txtApeAco.TabIndex = 2
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(12, 75)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(47, 13)
        Me.Label17.TabIndex = 4
        Me.Label17.Text = "Nombre:"
        '
        'txtNomAco
        '
        Me.txtNomAco.Location = New System.Drawing.Point(95, 72)
        Me.txtNomAco.Name = "txtNomAco"
        Me.txtNomAco.Size = New System.Drawing.Size(220, 20)
        Me.txtNomAco.TabIndex = 1
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(12, 40)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(64, 13)
        Me.Label16.TabIndex = 2
        Me.Label16.Text = "Parentesco:"
        '
        'txtParentesco
        '
        Me.txtParentesco.Location = New System.Drawing.Point(95, 37)
        Me.txtParentesco.Name = "txtParentesco"
        Me.txtParentesco.Size = New System.Drawing.Size(220, 20)
        Me.txtParentesco.TabIndex = 0
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label15.Location = New System.Drawing.Point(12, 10)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(139, 15)
        Me.Label15.TabIndex = 0
        Me.Label15.Text = "ACOMPAÑANTE / EMERG:"
        '
        'pnlProfesional
        '
        Me.pnlProfesional.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlProfesional.Controls.Add(Me.Label27)
        Me.pnlProfesional.Controls.Add(Me.txtAnosExp)
        Me.pnlProfesional.Controls.Add(Me.Label26)
        Me.pnlProfesional.Controls.Add(Me.txtUniversidad)
        Me.pnlProfesional.Controls.Add(Me.Label25)
        Me.pnlProfesional.Controls.Add(Me.txtMatricula)
        Me.pnlProfesional.Controls.Add(Me.Label24)
        Me.pnlProfesional.Controls.Add(Me.cmbEspecialidad)
        Me.pnlProfesional.Location = New System.Drawing.Point(15, 480)
        Me.pnlProfesional.Name = "pnlProfesional"
        Me.pnlProfesional.Size = New System.Drawing.Size(389, 137)
        Me.pnlProfesional.TabIndex = 15
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(9, 104)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(89, 13)
        Me.Label27.TabIndex = 7
        Me.Label27.Text = "Años Experiencia:"
        '
        'txtAnosExp
        '
        Me.txtAnosExp.Location = New System.Drawing.Point(104, 101)
        Me.txtAnosExp.Name = "txtAnosExp"
        Me.txtAnosExp.Size = New System.Drawing.Size(274, 20)
        Me.txtAnosExp.TabIndex = 3
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(9, 74)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(66, 13)
        Me.Label26.TabIndex = 5
        Me.Label26.Text = "Universidad:"
        '
        'txtUniversidad
        '
        Me.txtUniversidad.Location = New System.Drawing.Point(104, 71)
        Me.txtUniversidad.Name = "txtUniversidad"
        Me.txtUniversidad.Size = New System.Drawing.Size(274, 20)
        Me.txtUniversidad.TabIndex = 2
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(9, 44)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(55, 13)
        Me.Label25.TabIndex = 3
        Me.Label25.Text = "Matrícula:"
        '
        'txtMatricula
        '
        Me.txtMatricula.Location = New System.Drawing.Point(104, 41)
        Me.txtMatricula.Name = "txtMatricula"
        Me.txtMatricula.Size = New System.Drawing.Size(274, 20)
        Me.txtMatricula.TabIndex = 1
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(9, 14)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(70, 13)
        Me.Label24.TabIndex = 1
        Me.Label24.Text = "Especialidad:"
        '
        'cmbEspecialidad
        '
        Me.cmbEspecialidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEspecialidad.FormattingEnabled = True
        Me.cmbEspecialidad.Location = New System.Drawing.Point(104, 11)
        Me.cmbEspecialidad.Name = "cmbEspecialidad"
        Me.cmbEspecialidad.Size = New System.Drawing.Size(274, 21)
        Me.cmbEspecialidad.TabIndex = 0
        '
        'pnlSecretaria
        '
        Me.pnlSecretaria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlSecretaria.Controls.Add(Me.Label28)
        Me.pnlSecretaria.Controls.Add(Me.cmbTurnoSecre)
        Me.pnlSecretaria.Location = New System.Drawing.Point(15, 625)
        Me.pnlSecretaria.Name = "pnlSecretaria"
        Me.pnlSecretaria.Size = New System.Drawing.Size(389, 53)
        Me.pnlSecretaria.TabIndex = 16
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Location = New System.Drawing.Point(9, 18)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(75, 13)
        Me.Label28.TabIndex = 1
        Me.Label28.Text = "Horario Turno:"
        '
        'cmbTurnoSecre
        '
        Me.cmbTurnoSecre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTurnoSecre.FormattingEnabled = True
        Me.cmbTurnoSecre.Location = New System.Drawing.Point(104, 15)
        Me.cmbTurnoSecre.Name = "cmbTurnoSecre"
        Me.cmbTurnoSecre.Size = New System.Drawing.Size(274, 21)
        Me.cmbTurnoSecre.TabIndex = 0
        '
        'btnAceptar
        '
        Me.btnAceptar.Location = New System.Drawing.Point(450, 420)
        Me.btnAceptar.Name = "btnAceptar"
        Me.btnAceptar.Size = New System.Drawing.Size(120, 40)
        Me.btnAceptar.TabIndex = 17
        Me.btnAceptar.Text = "REGISTRAR"
        Me.btnAceptar.UseVisualStyleBackColor = True
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(600, 420)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(120, 40)
        Me.btnCancelar.TabIndex = 18
        Me.btnCancelar.Text = "CANCELAR"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'frmRegistro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(774, 691)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.btnAceptar)
        Me.Controls.Add(Me.pnlSecretaria)
        Me.Controls.Add(Me.pnlProfesional)
        Me.Controls.Add(Me.pnlAcompanante)
        Me.Controls.Add(Me.pnlPaciente)
        Me.Controls.Add(Me.txtClave)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtUsuario)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.btnSubirFoto)
        Me.Controls.Add(Me.picFoto)
        Me.Controls.Add(Me.txtDireccion)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtTelefono)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cmbSexo)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.dtpFechaNac)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtApellido)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtDni)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cmbRol)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmRegistro"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Registro de Nuevo Usuario"
        CType(Me.picFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPaciente.ResumeLayout(False)
        Me.pnlPaciente.PerformLayout()
        Me.pnlAcompanante.ResumeLayout(False)
        Me.pnlAcompanante.PerformLayout()
        Me.pnlProfesional.ResumeLayout(False)
        Me.pnlProfesional.PerformLayout()
        Me.pnlSecretaria.ResumeLayout(False)
        Me.pnlSecretaria.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbRol As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtDni As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtApellido As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents dtpFechaNac As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cmbSexo As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtTelefono As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtDireccion As System.Windows.Forms.TextBox
    Friend WithEvents picFoto As System.Windows.Forms.PictureBox
    Friend WithEvents btnSubirFoto As System.Windows.Forms.Button
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtUsuario As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtClave As System.Windows.Forms.TextBox
    Friend WithEvents pnlPaciente As System.Windows.Forms.Panel
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtObraSocial As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtPlan As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtNroAfiliado As System.Windows.Forms.TextBox
    Friend WithEvents chkTerminos As System.Windows.Forms.CheckBox
    Friend WithEvents chkInvestigacion As System.Windows.Forms.CheckBox
    Friend WithEvents pnlAcompanante As System.Windows.Forms.Panel
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtParentesco As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtNomAco As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtApeAco As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtTelAco As System.Windows.Forms.TextBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtDniAco As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtDomAco As System.Windows.Forms.TextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtTelEmerg As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtNomEmerg As System.Windows.Forms.TextBox
    Friend WithEvents chkVinoPolicia As System.Windows.Forms.CheckBox
    Friend WithEvents pnlProfesional As System.Windows.Forms.Panel
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents cmbEspecialidad As System.Windows.Forms.ComboBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents txtMatricula As System.Windows.Forms.TextBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents txtUniversidad As System.Windows.Forms.TextBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents txtAnosExp As System.Windows.Forms.TextBox
    Friend WithEvents pnlSecretaria As System.Windows.Forms.Panel
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents cmbTurnoSecre As System.Windows.Forms.ComboBox
    Friend WithEvents btnAceptar As System.Windows.Forms.Button
    Friend WithEvents btnCancelar As System.Windows.Forms.Button
End Class
