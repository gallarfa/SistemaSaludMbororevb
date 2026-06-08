<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportes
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
        Me.tabReportes = New System.Windows.Forms.TabControl()
        Me.tabTurnos = New System.Windows.Forms.TabPage()
        Me.btnBuscarTurnos = New System.Windows.Forms.Button()
        Me.dgvTurnos = New System.Windows.Forms.DataGridView()
        Me.lblTurnosHasta = New System.Windows.Forms.Label()
        Me.lblTurnosDesde = New System.Windows.Forms.Label()
        Me.dtpTurnosHasta = New System.Windows.Forms.DateTimePicker()
        Me.dtpTurnosDesde = New System.Windows.Forms.DateTimePicker()
        Me.cmbProfesional = New System.Windows.Forms.ComboBox()
        Me.lblProfesional = New System.Windows.Forms.Label()
        Me.tabFacturacion = New System.Windows.Forms.TabPage()
        Me.pnlTotales = New System.Windows.Forms.Panel()
        Me.lblTotalObraSocial = New System.Windows.Forms.Label()
        Me.lblTotalTransferencia = New System.Windows.Forms.Label()
        Me.lblTotalTarjeta = New System.Windows.Forms.Label()
        Me.lblTotalEfectivo = New System.Windows.Forms.Label()
        Me.lblTotalRecaudado = New System.Windows.Forms.Label()
        Me.btnBuscarFacturas = New System.Windows.Forms.Button()
        Me.dgvFacturacion = New System.Windows.Forms.DataGridView()
        Me.lblFacHasta = New System.Windows.Forms.Label()
        Me.lblFacDesde = New System.Windows.Forms.Label()
        Me.dtpFacHasta = New System.Windows.Forms.DateTimePicker()
        Me.dtpFacDesde = New System.Windows.Forms.DateTimePicker()
        Me.cmbMetodoPagoFilter = New System.Windows.Forms.ComboBox()
        Me.lblMetodoPago = New System.Windows.Forms.Label()
        Me.tabHistorial = New System.Windows.Forms.TabPage()
        Me.btnPrintHistorial = New System.Windows.Forms.Button()
        Me.dgvHistorial = New System.Windows.Forms.DataGridView()
        Me.grpPacienteInfo = New System.Windows.Forms.GroupBox()
        Me.lblPacienteObra = New System.Windows.Forms.Label()
        Me.lblPacienteHC = New System.Windows.Forms.Label()
        Me.lblPacienteDni = New System.Windows.Forms.Label()
        Me.lblPacienteNombre = New System.Windows.Forms.Label()
        Me.btnBuscarPaciente = New System.Windows.Forms.Button()
        Me.txtDniPacienteHistorial = New System.Windows.Forms.TextBox()
        Me.lblDniHistorial = New System.Windows.Forms.Label()
        Me.printDocHistorial = New System.Drawing.Printing.PrintDocument()
        Me.printPreviewHistorial = New System.Windows.Forms.PrintPreviewDialog()
        Me.tabReportes.SuspendLayout()
        Me.tabTurnos.SuspendLayout()
        CType(Me.dgvTurnos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabFacturacion.SuspendLayout()
        Me.pnlTotales.SuspendLayout()
        CType(Me.dgvFacturacion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabHistorial.SuspendLayout()
        Me.grpPacienteInfo.SuspendLayout()
        CType(Me.dgvHistorial, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.BackColor = System.Drawing.Color.DarkSlateGray
        Me.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitulo.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitulo.ForeColor = System.Drawing.Color.White
        Me.lblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(984, 45)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "  CENTRO DE REPORTES Y ESTADÍSTICAS"
        Me.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tabReportes
        '
        Me.tabReportes.Controls.Add(Me.tabTurnos)
        Me.tabReportes.Controls.Add(Me.tabFacturacion)
        Me.tabReportes.Controls.Add(Me.tabHistorial)
        Me.tabReportes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabReportes.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.tabReportes.Location = New System.Drawing.Point(0, 45)
        Me.tabReportes.Name = "tabReportes"
        Me.tabReportes.SelectedIndex = 0
        Me.tabReportes.Size = New System.Drawing.Size(984, 570)
        Me.tabReportes.TabIndex = 1
        '
        'tabTurnos
        '
        Me.tabTurnos.Controls.Add(Me.btnBuscarTurnos)
        Me.tabTurnos.Controls.Add(Me.dgvTurnos)
        Me.tabTurnos.Controls.Add(Me.lblTurnosHasta)
        Me.tabTurnos.Controls.Add(Me.lblTurnosDesde)
        Me.tabTurnos.Controls.Add(Me.dtpTurnosHasta)
        Me.tabTurnos.Controls.Add(Me.dtpTurnosDesde)
        Me.tabTurnos.Controls.Add(Me.cmbProfesional)
        Me.tabTurnos.Controls.Add(Me.lblProfesional)
        Me.tabTurnos.Location = New System.Drawing.Point(4, 26)
        Me.tabReportes.Tag = "Turnos"
        Me.tabTurnos.Name = "tabTurnos"
        Me.tabTurnos.Padding = New System.Windows.Forms.Padding(10)
        Me.tabTurnos.Size = New System.Drawing.Size(976, 540)
        Me.tabTurnos.TabIndex = 0
        Me.tabTurnos.Text = "Turnos por Profesional"
        Me.tabTurnos.UseVisualStyleBackColor = True
        '
        'btnBuscarTurnos
        '
        Me.btnBuscarTurnos.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnBuscarTurnos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscarTurnos.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBuscarTurnos.ForeColor = System.Drawing.Color.White
        Me.btnBuscarTurnos.Location = New System.Drawing.Point(820, 15)
        Me.btnBuscarTurnos.Name = "btnBuscarTurnos"
        Me.btnBuscarTurnos.Size = New System.Drawing.Size(120, 32)
        Me.btnBuscarTurnos.TabIndex = 7
        Me.btnBuscarTurnos.Text = "Generar Reporte"
        Me.btnBuscarTurnos.UseVisualStyleBackColor = False
        '
        'dgvTurnos
        '
        Me.dgvTurnos.AllowUserToAddRows = False
        Me.dgvTurnos.AllowUserToDeleteRows = False
        Me.dgvTurnos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvTurnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTurnos.Location = New System.Drawing.Point(13, 65)
        Me.dgvTurnos.Name = "dgvTurnos"
        Me.dgvTurnos.ReadOnly = True
        Me.dgvTurnos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTurnos.Size = New System.Drawing.Size(950, 462)
        Me.dgvTurnos.TabIndex = 6
        '
        'lblTurnosHasta
        '
        Me.lblTurnosHasta.AutoSize = True
        Me.lblTurnosHasta.Location = New System.Drawing.Point(600, 22)
        Me.lblTurnosHasta.Name = "lblTurnosHasta"
        Me.lblTurnosHasta.Size = New System.Drawing.Size(47, 19)
        Me.lblTurnosHasta.TabIndex = 5
        Me.lblTurnosHasta.Text = "Hasta:"
        '
        'lblTurnosDesde
        '
        Me.lblTurnosDesde.AutoSize = True
        Me.lblTurnosDesde.Location = New System.Drawing.Point(380, 22)
        Me.lblTurnosDesde.Name = "lblTurnosDesde"
        Me.lblTurnosDesde.Size = New System.Drawing.Size(50, 19)
        Me.lblTurnosDesde.TabIndex = 4
        Me.lblTurnosDesde.Text = "Desde:"
        '
        'dtpTurnosHasta
        '
        Me.dtpTurnosHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpTurnosHasta.Location = New System.Drawing.Point(650, 18)
        Me.dtpTurnosHasta.Name = "dtpTurnosHasta"
        Me.dtpTurnosHasta.Size = New System.Drawing.Size(120, 25)
        Me.dtpTurnosHasta.TabIndex = 3
        '
        'dtpTurnosDesde
        '
        Me.dtpTurnosDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpTurnosDesde.Location = New System.Drawing.Point(440, 18)
        Me.dtpTurnosDesde.Name = "dtpTurnosDesde"
        Me.dtpTurnosDesde.Size = New System.Drawing.Size(120, 25)
        Me.dtpTurnosDesde.TabIndex = 2
        '
        'cmbProfesional
        '
        Me.cmbProfesional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProfesional.FormattingEnabled = True
        Me.cmbProfesional.Location = New System.Drawing.Point(100, 18)
        Me.cmbProfesional.Name = "cmbProfesional"
        Me.cmbProfesional.Size = New System.Drawing.Size(250, 25)
        Me.cmbProfesional.TabIndex = 1
        '
        'lblProfesional
        '
        Me.lblProfesional.AutoSize = True
        Me.lblProfesional.Location = New System.Drawing.Point(13, 22)
        Me.lblProfesional.Name = "lblProfesional"
        Me.lblProfesional.Size = New System.Drawing.Size(81, 19)
        Me.lblProfesional.TabIndex = 0
        Me.lblProfesional.Text = "Profesional:"
        '
        'tabFacturacion
        '
        Me.tabFacturacion.Controls.Add(Me.pnlTotales)
        Me.tabFacturacion.Controls.Add(Me.btnBuscarFacturas)
        Me.tabFacturacion.Controls.Add(Me.dgvFacturacion)
        Me.tabFacturacion.Controls.Add(Me.lblFacHasta)
        Me.tabFacturacion.Controls.Add(Me.lblFacDesde)
        Me.tabFacturacion.Controls.Add(Me.dtpFacHasta)
        Me.tabFacturacion.Controls.Add(Me.dtpFacDesde)
        Me.tabFacturacion.Controls.Add(Me.cmbMetodoPagoFilter)
        Me.tabFacturacion.Controls.Add(Me.lblMetodoPago)
        Me.tabFacturacion.Location = New System.Drawing.Point(4, 22)
        Me.tabFacturacion.Name = "tabFacturacion"
        Me.tabFacturacion.Padding = New System.Windows.Forms.Padding(10)
        Me.tabFacturacion.Size = New System.Drawing.Size(976, 544)
        Me.tabFacturacion.TabIndex = 1
        Me.tabFacturacion.Text = "Facturación y Caja"
        Me.tabFacturacion.UseVisualStyleBackColor = True
        '
        'pnlTotales
        '
        Me.pnlTotales.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlTotales.BackColor = System.Drawing.Color.DarkSlateGray
        Me.pnlTotales.Controls.Add(Me.lblTotalObraSocial)
        Me.pnlTotales.Controls.Add(Me.lblTotalTransferencia)
        Me.pnlTotales.Controls.Add(Me.lblTotalTarjeta)
        Me.pnlTotales.Controls.Add(Me.lblTotalEfectivo)
        Me.pnlTotales.Controls.Add(Me.lblTotalRecaudado)
        Me.pnlTotales.ForeColor = System.Drawing.Color.White
        Me.pnlTotales.Location = New System.Drawing.Point(13, 440)
        Me.pnlTotales.Name = "pnlTotales"
        Me.pnlTotales.Size = New System.Drawing.Size(950, 85)
        Me.pnlTotales.TabIndex = 15
        '
        'lblTotalObraSocial
        '
        Me.lblTotalObraSocial.AutoSize = True
        Me.lblTotalObraSocial.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalObraSocial.Location = New System.Drawing.Point(620, 50)
        Me.lblTotalObraSocial.Name = "lblTotalObraSocial"
        Me.lblTotalObraSocial.Size = New System.Drawing.Size(126, 19)
        Me.lblTotalObraSocial.TabIndex = 4
        Me.lblTotalObraSocial.Text = "Obra Social: $ 0.00"
        '
        'lblTotalTransferencia
        '
        Me.lblTotalTransferencia.AutoSize = True
        Me.lblTotalTransferencia.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalTransferencia.Location = New System.Drawing.Point(420, 50)
        Me.lblTotalTransferencia.Name = "lblTotalTransferencia"
        Me.lblTotalTransferencia.Size = New System.Drawing.Size(135, 19)
        Me.lblTotalTransferencia.TabIndex = 3
        Me.lblTotalTransferencia.Text = "Transferencia: $ 0.00"
        '
        'lblTotalTarjeta
        '
        Me.lblTotalTarjeta.AutoSize = True
        Me.lblTotalTarjeta.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalTarjeta.Location = New System.Drawing.Point(220, 50)
        Me.lblTotalTarjeta.Name = "lblTotalTarjeta"
        Me.lblTotalTarjeta.Size = New System.Drawing.Size(95, 19)
        Me.lblTotalTarjeta.TabIndex = 2
        Me.lblTotalTarjeta.Text = "Tarjeta: $ 0.00"
        '
        'lblTotalEfectivo
        '
        Me.lblTotalEfectivo.AutoSize = True
        Me.lblTotalEfectivo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalEfectivo.Location = New System.Drawing.Point(20, 50)
        Me.lblTotalEfectivo.Name = "lblTotalEfectivo"
        Me.lblTotalEfectivo.Size = New System.Drawing.Size(102, 19)
        Me.lblTotalEfectivo.TabIndex = 1
        Me.lblTotalEfectivo.Text = "Efectivo: $ 0.00"
        '
        'lblTotalRecaudado
        '
        Me.lblTotalRecaudado.AutoSize = True
        Me.lblTotalRecaudado.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalRecaudado.Location = New System.Drawing.Point(18, 12)
        Me.lblTotalRecaudado.Name = "lblTotalRecaudado"
        Me.lblTotalRecaudado.Size = New System.Drawing.Size(251, 25)
        Me.lblTotalRecaudado.TabIndex = 0
        Me.lblTotalRecaudado.Text = "TOTAL RECAUDADO: $ 0.00"
        '
        'btnBuscarFacturas
        '
        Me.btnBuscarFacturas.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnBuscarFacturas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscarFacturas.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBuscarFacturas.ForeColor = System.Drawing.Color.White
        Me.btnBuscarFacturas.Location = New System.Drawing.Point(820, 15)
        Me.btnBuscarFacturas.Name = "btnBuscarFacturas"
        Me.btnBuscarFacturas.Size = New System.Drawing.Size(120, 32)
        Me.btnBuscarFacturas.TabIndex = 14
        Me.btnBuscarFacturas.Text = "Generar Reporte"
        Me.btnBuscarFacturas.UseVisualStyleBackColor = False
        '
        'dgvFacturacion
        '
        Me.dgvFacturacion.AllowUserToAddRows = False
        Me.dgvFacturacion.AllowUserToDeleteRows = False
        Me.dgvFacturacion.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvFacturacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFacturacion.Location = New System.Drawing.Point(13, 65)
        Me.dgvFacturacion.Name = "dgvFacturacion"
        Me.dgvFacturacion.ReadOnly = True
        Me.dgvFacturacion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvFacturacion.Size = New System.Drawing.Size(950, 360)
        Me.dgvFacturacion.TabIndex = 13
        '
        'lblFacHasta
        '
        Me.lblFacHasta.AutoSize = True
        Me.lblFacHasta.Location = New System.Drawing.Point(600, 22)
        Me.lblFacHasta.Name = "lblFacHasta"
        Me.lblFacHasta.Size = New System.Drawing.Size(47, 19)
        Me.lblFacHasta.TabIndex = 12
        Me.lblFacHasta.Text = "Hasta:"
        '
        'lblFacDesde
        '
        Me.lblFacDesde.AutoSize = True
        Me.lblFacDesde.Location = New System.Drawing.Point(380, 22)
        Me.lblFacDesde.Name = "lblFacDesde"
        Me.lblFacDesde.Size = New System.Drawing.Size(50, 19)
        Me.lblFacDesde.TabIndex = 11
        Me.lblFacDesde.Text = "Desde:"
        '
        'dtpFacHasta
        '
        Me.dtpFacHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFacHasta.Location = New System.Drawing.Point(650, 18)
        Me.dtpFacHasta.Name = "dtpFacHasta"
        Me.dtpFacHasta.Size = New System.Drawing.Size(120, 25)
        Me.dtpFacHasta.TabIndex = 10
        '
        'dtpFacDesde
        '
        Me.dtpFacDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFacDesde.Location = New System.Drawing.Point(440, 18)
        Me.dtpFacDesde.Name = "dtpFacDesde"
        Me.dtpFacDesde.Size = New System.Drawing.Size(120, 25)
        Me.dtpFacDesde.TabIndex = 9
        '
        'cmbMetodoPagoFilter
        '
        Me.cmbMetodoPagoFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMetodoPagoFilter.FormattingEnabled = True
        Me.cmbMetodoPagoFilter.Items.AddRange(New Object() {"Todos", "Efectivo", "Tarjeta", "Transferencia", "Obra Social"})
        Me.cmbMetodoPagoFilter.Location = New System.Drawing.Point(125, 18)
        Me.cmbMetodoPagoFilter.Name = "cmbMetodoPagoFilter"
        Me.cmbMetodoPagoFilter.Size = New System.Drawing.Size(220, 25)
        Me.cmbMetodoPagoFilter.TabIndex = 8
        '
        'lblMetodoPago
        '
        Me.lblMetodoPago.AutoSize = True
        Me.lblMetodoPago.Location = New System.Drawing.Point(13, 22)
        Me.lblMetodoPago.Name = "lblMetodoPago"
        Me.lblMetodoPago.Size = New System.Drawing.Size(95, 19)
        Me.lblMetodoPago.TabIndex = 7
        Me.lblMetodoPago.Text = "Método Pago:"
        '
        'tabHistorial
        '
        Me.tabHistorial.Controls.Add(Me.btnPrintHistorial)
        Me.tabHistorial.Controls.Add(Me.dgvHistorial)
        Me.tabHistorial.Controls.Add(Me.grpPacienteInfo)
        Me.tabHistorial.Controls.Add(Me.btnBuscarPaciente)
        Me.tabHistorial.Controls.Add(Me.txtDniPacienteHistorial)
        Me.tabHistorial.Controls.Add(Me.lblDniHistorial)
        Me.tabHistorial.Location = New System.Drawing.Point(4, 22)
        Me.tabHistorial.Name = "tabHistorial"
        Me.tabHistorial.Padding = New System.Windows.Forms.Padding(10)
        Me.tabHistorial.Size = New System.Drawing.Size(976, 544)
        Me.tabHistorial.TabIndex = 2
        Me.tabHistorial.Text = "Historial Clínico de Paciente"
        Me.tabHistorial.UseVisualStyleBackColor = True
        '
        'btnPrintHistorial
        '
        Me.btnPrintHistorial.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrintHistorial.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnPrintHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrintHistorial.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnPrintHistorial.ForeColor = System.Drawing.Color.White
        Me.btnPrintHistorial.Location = New System.Drawing.Point(796, 20)
        Me.btnPrintHistorial.Name = "btnPrintHistorial"
        Me.btnPrintHistorial.Size = New System.Drawing.Size(167, 32)
        Me.btnPrintHistorial.TabIndex = 15
        Me.btnPrintHistorial.Text = "Imprimir Historial Clínico"
        Me.btnPrintHistorial.UseVisualStyleBackColor = False
        '
        'dgvHistorial
        '
        Me.dgvHistorial.AllowUserToAddRows = False
        Me.dgvHistorial.AllowUserToDeleteRows = False
        Me.dgvHistorial.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHistorial.Location = New System.Drawing.Point(13, 175)
        Me.dgvHistorial.Name = "dgvHistorial"
        Me.dgvHistorial.ReadOnly = True
        Me.dgvHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvHistorial.Size = New System.Drawing.Size(950, 350)
        Me.dgvHistorial.TabIndex = 14
        '
        'grpPacienteInfo
        '
        Me.grpPacienteInfo.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpPacienteInfo.Controls.Add(Me.lblPacienteObra)
        Me.grpPacienteInfo.Controls.Add(Me.lblPacienteHC)
        Me.grpPacienteInfo.Controls.Add(Me.lblPacienteDni)
        Me.grpPacienteInfo.Controls.Add(Me.lblPacienteNombre)
        Me.grpPacienteInfo.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpPacienteInfo.Location = New System.Drawing.Point(13, 65)
        Me.grpPacienteInfo.Name = "grpPacienteInfo"
        Me.grpPacienteInfo.Size = New System.Drawing.Size(950, 95)
        Me.grpPacienteInfo.TabIndex = 10
        Me.grpPacienteInfo.TabStop = False
        Me.grpPacienteInfo.Text = "Ficha del Paciente"
        '
        'lblPacienteObra
        '
        Me.lblPacienteObra.AutoSize = True
        Me.lblPacienteObra.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPacienteObra.Location = New System.Drawing.Point(400, 60)
        Me.lblPacienteObra.Name = "lblPacienteObra"
        Me.lblPacienteObra.Size = New System.Drawing.Size(83, 19)
        Me.lblPacienteObra.TabIndex = 3
        Me.lblPacienteObra.Text = "Obra Social: "
        '
        'lblPacienteHC
        '
        Me.lblPacienteHC.AutoSize = True
        Me.lblPacienteHC.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPacienteHC.Location = New System.Drawing.Point(400, 30)
        Me.lblPacienteHC.Name = "lblPacienteHC"
        Me.lblPacienteHC.Size = New System.Drawing.Size(125, 19)
        Me.lblPacienteHC.TabIndex = 2
        Me.lblPacienteHC.Text = "Nro. Hist. Clínica: -"
        '
        'lblPacienteDni
        '
        Me.lblPacienteDni.AutoSize = True
        Me.lblPacienteDni.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPacienteDni.Location = New System.Drawing.Point(20, 60)
        Me.lblPacienteDni.Name = "lblPacienteDni"
        Me.lblPacienteDni.Size = New System.Drawing.Size(41, 19)
        Me.lblPacienteDni.TabIndex = 1
        Me.lblPacienteDni.Text = "DNI: "
        '
        'lblPacienteNombre
        '
        Me.lblPacienteNombre.AutoSize = True
        Me.lblPacienteNombre.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPacienteNombre.Location = New System.Drawing.Point(20, 30)
        Me.lblPacienteNombre.Name = "lblPacienteNombre"
        Me.lblPacienteNombre.Size = New System.Drawing.Size(67, 19)
        Me.lblPacienteNombre.TabIndex = 0
        Me.lblPacienteNombre.Text = "Paciente: "
        '
        'btnBuscarPaciente
        '
        Me.btnBuscarPaciente.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnBuscarPaciente.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscarPaciente.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBuscarPaciente.ForeColor = System.Drawing.Color.White
        Me.btnBuscarPaciente.Location = New System.Drawing.Point(280, 20)
        Me.btnBuscarPaciente.Name = "btnBuscarPaciente"
        Me.btnBuscarPaciente.Size = New System.Drawing.Size(100, 32)
        Me.btnBuscarPaciente.TabIndex = 9
        Me.btnBuscarPaciente.Text = "Buscar"
        Me.btnBuscarPaciente.UseVisualStyleBackColor = False
        '
        'txtDniPacienteHistorial
        '
        Me.txtDniPacienteHistorial.Location = New System.Drawing.Point(110, 23)
        Me.txtDniPacienteHistorial.Name = "txtDniPacienteHistorial"
        Me.txtDniPacienteHistorial.Size = New System.Drawing.Size(150, 25)
        Me.txtDniPacienteHistorial.TabIndex = 8
        '
        'lblDniHistorial
        '
        Me.lblDniHistorial.AutoSize = True
        Me.lblDniHistorial.Location = New System.Drawing.Point(13, 26)
        Me.lblDniHistorial.Name = "lblDniHistorial"
        Me.lblDniHistorial.Size = New System.Drawing.Size(95, 19)
        Me.lblDniHistorial.TabIndex = 7
        Me.lblDniHistorial.Text = "DNI Paciente: "
        '
        'printPreviewHistorial
        '
        Me.printPreviewHistorial.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.printPreviewHistorial.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.printPreviewHistorial.ClientSize = New System.Drawing.Size(400, 300)
        Me.printPreviewHistorial.Document = Me.printDocHistorial
        Me.printPreviewHistorial.Enabled = True
        Me.printPreviewHistorial.Name = "printPreviewHistorial"
        Me.printPreviewHistorial.Visible = False
        '
        'frmReportes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(984, 615)
        Me.Controls.Add(Me.tabReportes)
        Me.Controls.Add(Me.lblTitulo)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "frmReportes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Reportes y Estadísticas - Sistema de Salud Mbororé"
        Me.tabReportes.ResumeLayout(False)
        Me.tabTurnos.ResumeLayout(False)
        Me.tabTurnos.PerformLayout()
        CType(Me.dgvTurnos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabFacturacion.ResumeLayout(False)
        Me.tabFacturacion.PerformLayout()
        Me.pnlTotales.ResumeLayout(False)
        Me.pnlTotales.PerformLayout()
        CType(Me.dgvFacturacion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabHistorial.ResumeLayout(False)
        Me.tabHistorial.PerformLayout()
        Me.grpPacienteInfo.ResumeLayout(False)
        Me.grpPacienteInfo.PerformLayout()
        CType(Me.dgvHistorial, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents tabReportes As System.Windows.Forms.TabControl
    Friend WithEvents tabTurnos As System.Windows.Forms.TabPage
    Friend WithEvents tabFacturacion As System.Windows.Forms.TabPage
    Friend WithEvents tabHistorial As System.Windows.Forms.TabPage
    Friend WithEvents lblProfesional As System.Windows.Forms.Label
    Friend WithEvents cmbProfesional As System.Windows.Forms.ComboBox
    Friend WithEvents dtpTurnosDesde As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpTurnosHasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblTurnosHasta As System.Windows.Forms.Label
    Friend WithEvents lblTurnosDesde As System.Windows.Forms.Label
    Friend WithEvents btnBuscarTurnos As System.Windows.Forms.Button
    Friend WithEvents dgvTurnos As System.Windows.Forms.DataGridView
    Friend WithEvents cmbMetodoPagoFilter As System.Windows.Forms.ComboBox
    Friend WithEvents lblMetodoPago As System.Windows.Forms.Label
    Friend WithEvents lblFacHasta As System.Windows.Forms.Label
    Friend WithEvents lblFacDesde As System.Windows.Forms.Label
    Friend WithEvents dtpFacHasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpFacDesde As System.Windows.Forms.DateTimePicker
    Friend WithEvents dgvFacturacion As System.Windows.Forms.DataGridView
    Friend WithEvents btnBuscarFacturas As System.Windows.Forms.Button
    Friend WithEvents pnlTotales As System.Windows.Forms.Panel
    Friend WithEvents lblTotalRecaudado As System.Windows.Forms.Label
    Friend WithEvents lblTotalEfectivo As System.Windows.Forms.Label
    Friend WithEvents lblTotalObraSocial As System.Windows.Forms.Label
    Friend WithEvents lblTotalTransferencia As System.Windows.Forms.Label
    Friend WithEvents lblTotalTarjeta As System.Windows.Forms.Label
    Friend WithEvents lblDniHistorial As System.Windows.Forms.Label
    Friend WithEvents txtDniPacienteHistorial As System.Windows.Forms.TextBox
    Friend WithEvents btnBuscarPaciente As System.Windows.Forms.Button
    Friend WithEvents grpPacienteInfo As System.Windows.Forms.GroupBox
    Friend WithEvents lblPacienteNombre As System.Windows.Forms.Label
    Friend WithEvents lblPacienteDni As System.Windows.Forms.Label
    Friend WithEvents lblPacienteHC As System.Windows.Forms.Label
    Friend WithEvents lblPacienteObra As System.Windows.Forms.Label
    Friend WithEvents dgvHistorial As System.Windows.Forms.DataGridView
    Friend WithEvents btnPrintHistorial As System.Windows.Forms.Button
    Friend WithEvents printDocHistorial As System.Drawing.Printing.PrintDocument
    Friend WithEvents printPreviewHistorial As System.Windows.Forms.PrintPreviewDialog
End Class
