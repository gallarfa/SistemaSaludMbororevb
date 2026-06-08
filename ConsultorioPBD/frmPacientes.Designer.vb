<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPacientes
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
        Me.txtBuscar = New System.Windows.Forms.TextBox()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.dgvPacientes = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtCod = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtDni = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtApellido = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dtpFechaNac = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbSexo = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtProf = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtEstCivil = New System.Windows.Forms.TextBox()
        Me.picFoto = New System.Windows.Forms.PictureBox()
        Me.btnSubirFoto = New System.Windows.Forms.Button()
        Me.lblFecAlta = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtHc = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtObraSocial = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtPlan = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtNroAfiliado = New System.Windows.Forms.TextBox()
        Me.chkTerminos = New System.Windows.Forms.CheckBox()
        Me.chkInvestigacion = New System.Windows.Forms.CheckBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtParentesco = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtNomAco = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtApeAco = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtDniAco = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txtDomAco = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.txtTelAco = New System.Windows.Forms.TextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtTelEmerg = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtNomEmerg = New System.Windows.Forms.TextBox()
        Me.chkVinoPolicia = New System.Windows.Forms.CheckBox()
        Me.btnAgregar = New System.Windows.Forms.Button()
        Me.btnModificar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.gbAcompanante = New System.Windows.Forms.GroupBox()
        Me.gbHistoriaClinica = New System.Windows.Forms.GroupBox()
        Me.gbDatosPersonales = New System.Windows.Forms.GroupBox()
        CType(Me.dgvPacientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbAcompanante.SuspendLayout()
        Me.gbHistoriaClinica.SuspendLayout()
        Me.gbDatosPersonales.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Buscar Paciente:"
        '
        'txtBuscar
        '
        Me.txtBuscar.Location = New System.Drawing.Point(110, 12)
        Me.txtBuscar.Name = "txtBuscar"
        Me.txtBuscar.Size = New System.Drawing.Size(250, 20)
        Me.txtBuscar.TabIndex = 1
        '
        'btnBuscar
        '
        Me.btnBuscar.Location = New System.Drawing.Point(366, 10)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(75, 23)
        Me.btnBuscar.TabIndex = 2
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.UseVisualStyleBackColor = True
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Location = New System.Drawing.Point(447, 10)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(75, 23)
        Me.btnLimpiar.TabIndex = 3
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = True
        '
        'dgvPacientes
        '
        Me.dgvPacientes.AllowUserToAddRows = False
        Me.dgvPacientes.AllowUserToDeleteRows = False
        Me.dgvPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPacientes.Location = New System.Drawing.Point(15, 45)
        Me.dgvPacientes.MultiSelect = False
        Me.dgvPacientes.Name = "dgvPacientes"
        Me.dgvPacientes.ReadOnly = True
        Me.dgvPacientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPacientes.Size = New System.Drawing.Size(507, 560)
        Me.dgvPacientes.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 13)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Código:"
        '
        'txtCod
        '
        Me.txtCod.Location = New System.Drawing.Point(82, 19)
        Me.txtCod.Name = "txtCod"
        Me.txtCod.ReadOnly = True
        Me.txtCod.Size = New System.Drawing.Size(120, 20)
        Me.txtCod.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 48)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(29, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "DNI:"
        '
        'txtDni
        '
        Me.txtDni.Location = New System.Drawing.Point(82, 45)
        Me.txtDni.Name = "txtDni"
        Me.txtDni.Size = New System.Drawing.Size(120, 20)
        Me.txtDni.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 74)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Apellido:"
        '
        'txtApellido
        '
        Me.txtApellido.Location = New System.Drawing.Point(82, 71)
        Me.txtApellido.Name = "txtApellido"
        Me.txtApellido.Size = New System.Drawing.Size(120, 20)
        Me.txtApellido.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 100)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(47, 13)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Nombre:"
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(82, 97)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(120, 20)
        Me.txtNombre.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 126)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(63, 13)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Fec. Nacim:"
        '
        'dtpFechaNac
        '
        Me.dtpFechaNac.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFechaNac.Location = New System.Drawing.Point(82, 123)
        Me.dtpFechaNac.Name = "dtpFechaNac"
        Me.dtpFechaNac.Size = New System.Drawing.Size(120, 20)
        Me.dtpFechaNac.TabIndex = 3
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(12, 152)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(34, 13)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "Sexo:"
        '
        'cmbSexo
        '
        Me.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSexo.FormattingEnabled = True
        Me.cmbSexo.Location = New System.Drawing.Point(82, 149)
        Me.cmbSexo.Name = "cmbSexo"
        Me.cmbSexo.Size = New System.Drawing.Size(120, 21)
        Me.cmbSexo.TabIndex = 4
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 178)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(52, 13)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Teléfono:"
        '
        'txtTelefono
        '
        Me.txtTelefono.Location = New System.Drawing.Point(82, 175)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(120, 20)
        Me.txtTelefono.TabIndex = 5
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(12, 204)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(35, 13)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "Email:"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(82, 201)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(120, 20)
        Me.txtEmail.TabIndex = 6
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(12, 230)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(55, 13)
        Me.Label10.TabIndex = 21
        Me.Label10.Text = "Dirección:"
        '
        'txtDireccion
        '
        Me.txtDireccion.Location = New System.Drawing.Point(82, 227)
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(120, 20)
        Me.txtDireccion.TabIndex = 7
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(12, 256)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(54, 13)
        Me.Label11.TabIndex = 23
        Me.Label11.Text = "Profesión:"
        '
        'txtProf
        '
        Me.txtProf.Location = New System.Drawing.Point(82, 253)
        Me.txtProf.Name = "txtProf"
        Me.txtProf.Size = New System.Drawing.Size(120, 20)
        Me.txtProf.TabIndex = 8
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(12, 282)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(65, 13)
        Me.Label12.TabIndex = 25
        Me.Label12.Text = "Estado Civil:"
        '
        'txtEstCivil
        '
        Me.txtEstCivil.Location = New System.Drawing.Point(82, 279)
        Me.txtEstCivil.Name = "txtEstCivil"
        Me.txtEstCivil.Size = New System.Drawing.Size(120, 20)
        Me.txtEstCivil.TabIndex = 9
        '
        'picFoto
        '
        Me.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picFoto.Location = New System.Drawing.Point(215, 45)
        Me.picFoto.Name = "picFoto"
        Me.picFoto.Size = New System.Drawing.Size(110, 110)
        Me.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picFoto.TabIndex = 27
        Me.picFoto.TabStop = False
        '
        'btnSubirFoto
        '
        Me.btnSubirFoto.Location = New System.Drawing.Point(215, 160)
        Me.btnSubirFoto.Name = "btnSubirFoto"
        Me.btnSubirFoto.Size = New System.Drawing.Size(110, 23)
        Me.btnSubirFoto.TabIndex = 10
        Me.btnSubirFoto.Text = "Subir Foto"
        Me.btnSubirFoto.UseVisualStyleBackColor = True
        '
        'lblFecAlta
        '
        Me.lblFecAlta.AutoSize = True
        Me.lblFecAlta.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFecAlta.ForeColor = System.Drawing.Color.Navy
        Me.lblFecAlta.Location = New System.Drawing.Point(215, 201)
        Me.lblFecAlta.Name = "lblFecAlta"
        Me.lblFecAlta.Size = New System.Drawing.Size(73, 15)
        Me.lblFecAlta.TabIndex = 29
        Me.lblFecAlta.Text = "Fec. Alta: -"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(12, 22)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(64, 13)
        Me.Label14.TabIndex = 30
        Me.Label14.Text = "Nro Historia:"
        '
        'txtHc
        '
        Me.txtHc.Location = New System.Drawing.Point(95, 19)
        Me.txtHc.Name = "txtHc"
        Me.txtHc.ReadOnly = True
        Me.txtHc.Size = New System.Drawing.Size(220, 20)
        Me.txtHc.TabIndex = 31
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(12, 48)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(65, 13)
        Me.Label15.TabIndex = 32
        Me.Label15.Text = "Obra Social:"
        '
        'txtObraSocial
        '
        Me.txtObraSocial.Location = New System.Drawing.Point(95, 45)
        Me.txtObraSocial.Name = "txtObraSocial"
        Me.txtObraSocial.Size = New System.Drawing.Size(220, 20)
        Me.txtObraSocial.TabIndex = 0
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(12, 74)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(31, 13)
        Me.Label16.TabIndex = 34
        Me.Label16.Text = "Plan:"
        '
        'txtPlan
        '
        Me.txtPlan.Location = New System.Drawing.Point(95, 71)
        Me.txtPlan.Name = "txtPlan"
        Me.txtPlan.Size = New System.Drawing.Size(220, 20)
        Me.txtPlan.TabIndex = 1
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(12, 100)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(64, 13)
        Me.Label17.TabIndex = 36
        Me.Label17.Text = "Nro Afiliado:"
        '
        'txtNroAfiliado
        '
        Me.txtNroAfiliado.Location = New System.Drawing.Point(95, 97)
        Me.txtNroAfiliado.Name = "txtNroAfiliado"
        Me.txtNroAfiliado.Size = New System.Drawing.Size(220, 20)
        Me.txtNroAfiliado.TabIndex = 2
        '
        'chkTerminos
        '
        Me.chkTerminos.AutoSize = True
        Me.chkTerminos.Location = New System.Drawing.Point(15, 126)
        Me.chkTerminos.Name = "chkTerminos"
        Me.chkTerminos.Size = New System.Drawing.Size(167, 17)
        Me.chkTerminos.TabIndex = 3
        Me.chkTerminos.Text = "Acepta términos y condiciones"
        Me.chkTerminos.UseVisualStyleBackColor = True
        '
        'chkInvestigacion
        '
        Me.chkInvestigacion.AutoSize = True
        Me.chkInvestigacion.Location = New System.Drawing.Point(15, 149)
        Me.chkInvestigacion.Name = "chkInvestigacion"
        Me.chkInvestigacion.Size = New System.Drawing.Size(193, 17)
        Me.chkInvestigacion.TabIndex = 4
        Me.chkInvestigacion.Text = "Autoriza datos para investigaciones"
        Me.chkInvestigacion.UseVisualStyleBackColor = True
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(12, 22)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(64, 13)
        Me.Label18.TabIndex = 40
        Me.Label18.Text = "Parentesco:"
        '
        'txtParentesco
        '
        Me.txtParentesco.Location = New System.Drawing.Point(95, 19)
        Me.txtParentesco.Name = "txtParentesco"
        Me.txtParentesco.Size = New System.Drawing.Size(220, 20)
        Me.txtParentesco.TabIndex = 0
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(12, 48)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(47, 13)
        Me.Label19.TabIndex = 42
        Me.Label19.Text = "Nombre:"
        '
        'txtNomAco
        '
        Me.txtNomAco.Location = New System.Drawing.Point(95, 45)
        Me.txtNomAco.Name = "txtNomAco"
        Me.txtNomAco.Size = New System.Drawing.Size(220, 20)
        Me.txtNomAco.TabIndex = 1
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(12, 74)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(47, 13)
        Me.Label20.TabIndex = 44
        Me.Label20.Text = "Apellido:"
        '
        'txtApeAco
        '
        Me.txtApeAco.Location = New System.Drawing.Point(95, 71)
        Me.txtApeAco.Name = "txtApeAco"
        Me.txtApeAco.Size = New System.Drawing.Size(220, 20)
        Me.txtApeAco.TabIndex = 2
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(12, 100)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(29, 13)
        Me.Label21.TabIndex = 46
        Me.Label21.Text = "DNI:"
        '
        'txtDniAco
        '
        Me.txtDniAco.Location = New System.Drawing.Point(95, 97)
        Me.txtDniAco.Name = "txtDniAco"
        Me.txtDniAco.Size = New System.Drawing.Size(220, 20)
        Me.txtDniAco.TabIndex = 3
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(12, 126)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(52, 13)
        Me.Label22.TabIndex = 48
        Me.Label22.Text = "Domicilio:"
        '
        'txtDomAco
        '
        Me.txtDomAco.Location = New System.Drawing.Point(95, 123)
        Me.txtDomAco.Name = "txtDomAco"
        Me.txtDomAco.Size = New System.Drawing.Size(220, 20)
        Me.txtDomAco.TabIndex = 4
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(12, 152)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(52, 13)
        Me.Label23.TabIndex = 50
        Me.Label23.Text = "Teléfono:"
        '
        'txtTelAco
        '
        Me.txtTelAco.Location = New System.Drawing.Point(95, 149)
        Me.txtTelAco.Name = "txtTelAco"
        Me.txtTelAco.Size = New System.Drawing.Size(220, 20)
        Me.txtTelAco.TabIndex = 5
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(12, 178)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(61, 13)
        Me.Label24.TabIndex = 52
        Me.Label24.Text = "Tel. Emerg:"
        '
        'txtTelEmerg
        '
        Me.txtTelEmerg.Location = New System.Drawing.Point(95, 175)
        Me.txtTelEmerg.Name = "txtTelEmerg"
        Me.txtTelEmerg.Size = New System.Drawing.Size(220, 20)
        Me.txtTelEmerg.TabIndex = 6
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(12, 204)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(71, 13)
        Me.Label25.TabIndex = 54
        Me.Label25.Text = "Contacto Em:"
        '
        'txtNomEmerg
        '
        Me.txtNomEmerg.Location = New System.Drawing.Point(95, 201)
        Me.txtNomEmerg.Name = "txtNomEmerg"
        Me.txtNomEmerg.Size = New System.Drawing.Size(220, 20)
        Me.txtNomEmerg.TabIndex = 7
        '
        'chkVinoPolicia
        '
        Me.chkVinoPolicia.AutoSize = True
        Me.chkVinoPolicia.Location = New System.Drawing.Point(95, 230)
        Me.chkVinoPolicia.Name = "chkVinoPolicia"
        Me.chkVinoPolicia.Size = New System.Drawing.Size(155, 17)
        Me.chkVinoPolicia.TabIndex = 8
        Me.chkVinoPolicia.Text = "Acompañado por la Policía"
        Me.chkVinoPolicia.UseVisualStyleBackColor = True
        '
        'btnAgregar
        '
        Me.btnAgregar.Location = New System.Drawing.Point(544, 620)
        Me.btnAgregar.Name = "btnAgregar"
        Me.btnAgregar.Size = New System.Drawing.Size(110, 35)
        Me.btnAgregar.TabIndex = 5
        Me.btnAgregar.Text = "AGREGAR"
        Me.btnAgregar.UseVisualStyleBackColor = True
        '
        'btnModificar
        '
        Me.btnModificar.Location = New System.Drawing.Point(669, 620)
        Me.btnModificar.Name = "btnModificar"
        Me.btnModificar.Size = New System.Drawing.Size(110, 35)
        Me.btnModificar.TabIndex = 6
        Me.btnModificar.Text = "MODIFICAR"
        Me.btnModificar.UseVisualStyleBackColor = True
        '
        'btnEliminar
        '
        Me.btnEliminar.Location = New System.Drawing.Point(794, 620)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(110, 35)
        Me.btnEliminar.TabIndex = 7
        Me.btnEliminar.Text = "ELIMINAR"
        Me.btnEliminar.UseVisualStyleBackColor = True
        '
        'gbAcompanante
        '
        Me.gbAcompanante.Controls.Add(Me.chkVinoPolicia)
        Me.gbAcompanante.Controls.Add(Me.txtNomEmerg)
        Me.gbAcompanante.Controls.Add(Me.Label25)
        Me.gbAcompanante.Controls.Add(Me.txtTelEmerg)
        Me.gbAcompanante.Controls.Add(Me.Label24)
        Me.gbAcompanante.Controls.Add(Me.txtTelAco)
        Me.gbAcompanante.Controls.Add(Me.Label23)
        Me.gbAcompanante.Controls.Add(Me.txtDomAco)
        Me.gbAcompanante.Controls.Add(Me.Label22)
        Me.gbAcompanante.Controls.Add(Me.txtDniAco)
        Me.gbAcompanante.Controls.Add(Me.Label21)
        Me.gbAcompanante.Controls.Add(Me.txtApeAco)
        Me.gbAcompanante.Controls.Add(Me.Label20)
        Me.gbAcompanante.Controls.Add(Me.txtNomAco)
        Me.gbAcompanante.Controls.Add(Me.Label19)
        Me.gbAcompanante.Controls.Add(Me.txtParentesco)
        Me.gbAcompanante.Controls.Add(Me.Label18)
        Me.gbAcompanante.Location = New System.Drawing.Point(544, 345)
        Me.gbAcompanante.Name = "gbAcompanante"
        Me.gbAcompanante.Size = New System.Drawing.Size(360, 260)
        Me.gbAcompanante.TabIndex = 60
        Me.gbAcompanante.TabStop = False
        Me.gbAcompanante.Text = "Datos del Acompañante / Contacto de Emergencia"
        '
        'gbHistoriaClinica
        '
        Me.gbHistoriaClinica.Controls.Add(Me.chkInvestigacion)
        Me.gbHistoriaClinica.Controls.Add(Me.chkTerminos)
        Me.gbHistoriaClinica.Controls.Add(Me.txtNroAfiliado)
        Me.gbHistoriaClinica.Controls.Add(Me.Label17)
        Me.gbHistoriaClinica.Controls.Add(Me.txtPlan)
        Me.gbHistoriaClinica.Controls.Add(Me.Label16)
        Me.gbHistoriaClinica.Controls.Add(Me.txtObraSocial)
        Me.gbHistoriaClinica.Controls.Add(Me.Label15)
        Me.gbHistoriaClinica.Controls.Add(Me.txtHc)
        Me.gbHistoriaClinica.Controls.Add(Me.Label14)
        Me.gbHistoriaClinica.Location = New System.Drawing.Point(544, 150)
        Me.gbHistoriaClinica.Name = "gbHistoriaClinica"
        Me.gbHistoriaClinica.Size = New System.Drawing.Size(360, 185)
        Me.gbHistoriaClinica.TabIndex = 61
        Me.gbHistoriaClinica.TabStop = False
        Me.gbHistoriaClinica.Text = "Datos Administrativos de Salud"
        '
        'gbDatosPersonales
        '
        Me.gbDatosPersonales.Controls.Add(Me.lblFecAlta)
        Me.gbDatosPersonales.Controls.Add(Me.btnSubirFoto)
        Me.gbDatosPersonales.Controls.Add(Me.picFoto)
        Me.gbDatosPersonales.Controls.Add(Me.txtEstCivil)
        Me.gbDatosPersonales.Controls.Add(Me.Label12)
        Me.gbDatosPersonales.Controls.Add(Me.txtProf)
        Me.gbDatosPersonales.Controls.Add(Me.Label11)
        Me.gbDatosPersonales.Controls.Add(Me.txtDireccion)
        Me.gbDatosPersonales.Controls.Add(Me.Label10)
        Me.gbDatosPersonales.Controls.Add(Me.txtEmail)
        Me.gbDatosPersonales.Controls.Add(Me.Label9)
        Me.gbDatosPersonales.Controls.Add(Me.txtTelefono)
        Me.gbDatosPersonales.Controls.Add(Me.Label8)
        Me.gbDatosPersonales.Controls.Add(Me.cmbSexo)
        Me.gbDatosPersonales.Controls.Add(Me.Label7)
        Me.gbDatosPersonales.Controls.Add(Me.dtpFechaNac)
        Me.gbDatosPersonales.Controls.Add(Me.Label6)
        Me.gbDatosPersonales.Controls.Add(Me.txtNombre)
        Me.gbDatosPersonales.Controls.Add(Me.Label5)
        Me.gbDatosPersonales.Controls.Add(Me.txtApellido)
        Me.gbDatosPersonales.Controls.Add(Me.Label4)
        Me.gbDatosPersonales.Controls.Add(Me.txtDni)
        Me.gbDatosPersonales.Controls.Add(Me.Label3)
        Me.gbDatosPersonales.Controls.Add(Me.txtCod)
        Me.gbDatosPersonales.Controls.Add(Me.Label2)
        Me.gbDatosPersonales.Location = New System.Drawing.Point(544, 45)
        Me.gbDatosPersonales.Name = "gbDatosPersonales"
        Me.gbDatosPersonales.Size = New System.Drawing.Size(360, 310)
        Me.gbDatosPersonales.TabIndex = 62
        Me.gbDatosPersonales.TabStop = False
        Me.gbDatosPersonales.Text = "Datos Personales"
        '
        'frmPacientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(924, 671)
        Me.Controls.Add(Me.gbDatosPersonales)
        Me.Controls.Add(Me.gbHistoriaClinica)
        Me.Controls.Add(Me.gbAcompanante)
        Me.Controls.Add(Me.btnEliminar)
        Me.Controls.Add(Me.btnModificar)
        Me.Controls.Add(Me.btnAgregar)
        Me.Controls.Add(Me.dgvPacientes)
        Me.Controls.Add(Me.btnLimpiar)
        Me.Controls.Add(Me.btnBuscar)
        Me.Controls.Add(Me.txtBuscar)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmPacientes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Gestión Integral de Fichas de Pacientes"
        CType(Me.dgvPacientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbAcompanante.ResumeLayout(False)
        Me.gbAcompanante.PerformLayout()
        Me.gbHistoriaClinica.ResumeLayout(False)
        Me.gbHistoriaClinica.PerformLayout()
        Me.gbDatosPersonales.ResumeLayout(False)
        Me.gbDatosPersonales.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtBuscar As System.Windows.Forms.TextBox
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents dgvPacientes As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCod As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtDni As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtApellido As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents dtpFechaNac As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbSexo As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtTelefono As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtDireccion As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtProf As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtEstCivil As System.Windows.Forms.TextBox
    Friend WithEvents picFoto As System.Windows.Forms.PictureBox
    Friend WithEvents btnSubirFoto As System.Windows.Forms.Button
    Friend WithEvents lblFecAlta As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtHc As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtObraSocial As System.Windows.Forms.TextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtPlan As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtNroAfiliado As System.Windows.Forms.TextBox
    Friend WithEvents chkTerminos As System.Windows.Forms.CheckBox
    Friend WithEvents chkInvestigacion As System.Windows.Forms.CheckBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtParentesco As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents txtNomAco As System.Windows.Forms.TextBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtApeAco As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtDniAco As System.Windows.Forms.TextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents txtDomAco As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents txtTelAco As System.Windows.Forms.TextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents txtTelEmerg As System.Windows.Forms.TextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents txtNomEmerg As System.Windows.Forms.TextBox
    Friend WithEvents chkVinoPolicia As System.Windows.Forms.CheckBox
    Friend WithEvents btnAgregar As System.Windows.Forms.Button
    Friend WithEvents btnModificar As System.Windows.Forms.Button
    Friend WithEvents btnEliminar As System.Windows.Forms.Button
    Friend WithEvents gbAcompanante As System.Windows.Forms.GroupBox
    Friend WithEvents gbHistoriaClinica As System.Windows.Forms.GroupBox
    Friend WithEvents gbDatosPersonales As System.Windows.Forms.GroupBox
End Class
