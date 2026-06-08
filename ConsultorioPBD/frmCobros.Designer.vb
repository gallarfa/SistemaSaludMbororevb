<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCobros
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
        Me.dgvTurnosPendientes = New System.Windows.Forms.DataGridView()
        Me.grpDetallesTurno = New System.Windows.Forms.GroupBox()
        Me.lblMotivo = New System.Windows.Forms.Label()
        Me.lblFechaHora = New System.Windows.Forms.Label()
        Me.lblProfesional = New System.Windows.Forms.Label()
        Me.lblPaciente = New System.Windows.Forms.Label()
        Me.grpCobro = New System.Windows.Forms.GroupBox()
        Me.cmbMetodoPago = New System.Windows.Forms.ComboBox()
        Me.txtObservaciones = New System.Windows.Forms.TextBox()
        Me.txtNroComprobante = New System.Windows.Forms.TextBox()
        Me.txtMonto = New System.Windows.Forms.TextBox()
        Me.lblObservaciones = New System.Windows.Forms.Label()
        Me.lblNroComprobante = New System.Windows.Forms.Label()
        Me.lblMetodoPago = New System.Windows.Forms.Label()
        Me.lblMonto = New System.Windows.Forms.Label()
        Me.btnCobrar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.printDocCobro = New System.Drawing.Printing.PrintDocument()
        Me.printPreviewCobro = New System.Windows.Forms.PrintPreviewDialog()
        CType(Me.dgvTurnosPendientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpDetallesTurno.SuspendLayout()
        Me.grpCobro.SuspendLayout()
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
        Me.lblTitulo.Size = New System.Drawing.Size(950, 45)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "  REGISTRO DE COBROS Y EMISIÓN DE COMPROBANTES"
        Me.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dgvTurnosPendientes
        '
        Me.dgvTurnosPendientes.AllowUserToAddRows = False
        Me.dgvTurnosPendientes.AllowUserToDeleteRows = False
        Me.dgvTurnosPendientes.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvTurnosPendientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTurnosPendientes.Location = New System.Drawing.Point(12, 60)
        Me.dgvTurnosPendientes.MultiSelect = False
        Me.dgvTurnosPendientes.Name = "dgvTurnosPendientes"
        Me.dgvTurnosPendientes.ReadOnly = True
        Me.dgvTurnosPendientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTurnosPendientes.Size = New System.Drawing.Size(926, 200)
        Me.dgvTurnosPendientes.TabIndex = 1
        '
        'grpDetallesTurno
        '
        Me.grpDetallesTurno.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpDetallesTurno.Controls.Add(Me.lblMotivo)
        Me.grpDetallesTurno.Controls.Add(Me.lblFechaHora)
        Me.grpDetallesTurno.Controls.Add(Me.lblProfesional)
        Me.grpDetallesTurno.Controls.Add(Me.lblPaciente)
        Me.grpDetallesTurno.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpDetallesTurno.Location = New System.Drawing.Point(12, 270)
        Me.grpDetallesTurno.Name = "grpDetallesTurno"
        Me.grpDetallesTurno.Size = New System.Drawing.Size(926, 120)
        Me.grpDetallesTurno.TabIndex = 2
        Me.grpDetallesTurno.TabStop = False
        Me.grpDetallesTurno.Text = "Detalles del Turno Seleccionado"
        '
        'lblMotivo
        '
        Me.lblMotivo.AutoSize = True
        Me.lblMotivo.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMotivo.Location = New System.Drawing.Point(20, 90)
        Me.lblMotivo.Name = "lblMotivo"
        Me.lblMotivo.Size = New System.Drawing.Size(56, 19)
        Me.lblMotivo.TabIndex = 3
        Me.lblMotivo.Text = "Motivo: "
        '
        'lblFechaHora
        '
        Me.lblFechaHora.AutoSize = True
        Me.lblFechaHora.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblFechaHora.Location = New System.Drawing.Point(500, 30)
        Me.lblFechaHora.Name = "lblFechaHora"
        Me.lblFechaHora.Size = New System.Drawing.Size(94, 19)
        Me.lblFechaHora.TabIndex = 2
        Me.lblFechaHora.Text = "Fecha y Hora: "
        '
        'lblProfesional
        '
        Me.lblProfesional.AutoSize = True
        Me.lblProfesional.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblProfesional.Location = New System.Drawing.Point(20, 60)
        Me.lblProfesional.Name = "lblProfesional"
        Me.lblProfesional.Size = New System.Drawing.Size(84, 19)
        Me.lblProfesional.TabIndex = 1
        Me.lblProfesional.Text = "Profesional: "
        '
        'lblPaciente
        '
        Me.lblPaciente.AutoSize = True
        Me.lblPaciente.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPaciente.Location = New System.Drawing.Point(20, 30)
        Me.lblPaciente.Name = "lblPaciente"
        Me.lblPaciente.Size = New System.Drawing.Size(67, 19)
        Me.lblPaciente.TabIndex = 0
        Me.lblPaciente.Text = "Paciente: "
        '
        'grpCobro
        '
        Me.grpCobro.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grpCobro.Controls.Add(Me.cmbMetodoPago)
        Me.grpCobro.Controls.Add(Me.txtObservaciones)
        Me.grpCobro.Controls.Add(Me.txtNroComprobante)
        Me.grpCobro.Controls.Add(Me.txtMonto)
        Me.grpCobro.Controls.Add(Me.lblObservaciones)
        Me.grpCobro.Controls.Add(Me.lblNroComprobante)
        Me.grpCobro.Controls.Add(Me.lblMetodoPago)
        Me.grpCobro.Controls.Add(Me.lblMonto)
        Me.grpCobro.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpCobro.Location = New System.Drawing.Point(12, 400)
        Me.grpCobro.Name = "grpCobro"
        Me.grpCobro.Size = New System.Drawing.Size(926, 150)
        Me.grpCobro.TabIndex = 3
        Me.grpCobro.TabStop = False
        Me.grpCobro.Text = "Información del Cobro"
        '
        'cmbMetodoPago
        '
        Me.cmbMetodoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMetodoPago.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbMetodoPago.FormattingEnabled = True
        Me.cmbMetodoPago.Items.AddRange(New Object() {"Efectivo", "Tarjeta", "Transferencia", "Obra Social"})
        Me.cmbMetodoPago.Location = New System.Drawing.Point(150, 65)
        Me.cmbMetodoPago.Name = "cmbMetodoPago"
        Me.cmbMetodoPago.Size = New System.Drawing.Size(200, 25)
        Me.cmbMetodoPago.TabIndex = 5
        '
        'txtObservaciones
        '
        Me.txtObservaciones.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtObservaciones.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtObservaciones.Location = New System.Drawing.Point(520, 30)
        Me.txtObservaciones.Multiline = True
        Me.txtObservaciones.Name = "txtObservaciones"
        Me.txtObservaciones.Size = New System.Drawing.Size(380, 95)
        Me.txtObservaciones.TabIndex = 7
        '
        'txtNroComprobante
        '
        Me.txtNroComprobante.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNroComprobante.Location = New System.Drawing.Point(150, 100)
        Me.txtNroComprobante.Name = "txtNroComprobante"
        Me.txtNroComprobante.Size = New System.Drawing.Size(200, 25)
        Me.txtNroComprobante.TabIndex = 6
        '
        'txtMonto
        '
        Me.txtMonto.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtMonto.Location = New System.Drawing.Point(150, 30)
        Me.txtMonto.Name = "txtMonto"
        Me.txtMonto.Size = New System.Drawing.Size(200, 25)
        Me.txtMonto.TabIndex = 4
        '
        'lblObservaciones
        '
        Me.lblObservaciones.AutoSize = True
        Me.lblObservaciones.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblObservaciones.Location = New System.Drawing.Point(400, 33)
        Me.lblObservaciones.Name = "lblObservaciones"
        Me.lblObservaciones.Size = New System.Drawing.Size(100, 19)
        Me.lblObservaciones.TabIndex = 3
        Me.lblObservaciones.Text = "Observaciones: "
        '
        'lblNroComprobante
        '
        Me.lblNroComprobante.AutoSize = True
        Me.lblNroComprobante.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNroComprobante.Location = New System.Drawing.Point(20, 103)
        Me.lblNroComprobante.Name = "lblNroComprobante"
        Me.lblNroComprobante.Size = New System.Drawing.Size(127, 19)
        Me.lblNroComprobante.TabIndex = 2
        Me.lblNroComprobante.Text = "Nro Comprobante: "
        '
        'lblMetodoPago
        '
        Me.lblMetodoPago.AutoSize = True
        Me.lblMetodoPago.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMetodoPago.Location = New System.Drawing.Point(20, 68)
        Me.lblMetodoPago.Name = "lblMetodoPago"
        Me.lblMetodoPago.Size = New System.Drawing.Size(119, 19)
        Me.lblMetodoPago.TabIndex = 1
        Me.lblMetodoPago.Text = "Método de Pago: "
        '
        'lblMonto
        '
        Me.lblMonto.AutoSize = True
        Me.lblMonto.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblMonto.Location = New System.Drawing.Point(20, 33)
        Me.lblMonto.Name = "lblMonto"
        Me.lblMonto.Size = New System.Drawing.Size(77, 19)
        Me.lblMonto.TabIndex = 0
        Me.lblMonto.Text = "Monto ($): "
        '
        'btnCobrar
        '
        Me.btnCobrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCobrar.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnCobrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCobrar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCobrar.ForeColor = System.Drawing.Color.White
        Me.btnCobrar.Location = New System.Drawing.Point(788, 560)
        Me.btnCobrar.Name = "btnCobrar"
        Me.btnCobrar.Size = New System.Drawing.Size(150, 40)
        Me.btnCobrar.TabIndex = 8
        Me.btnCobrar.Text = "Registrar y Emitir"
        Me.btnCobrar.UseVisualStyleBackColor = False
        '
        'btnLimpiar
        '
        Me.btnLimpiar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLimpiar.BackColor = System.Drawing.Color.LightGray
        Me.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnLimpiar.Location = New System.Drawing.Point(632, 560)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(150, 40)
        Me.btnLimpiar.TabIndex = 9
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = False
        '
        'printPreviewCobro
        '
        Me.printPreviewCobro.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.printPreviewCobro.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.printPreviewCobro.ClientSize = New System.Drawing.Size(400, 300)
        Me.printPreviewCobro.Document = Me.printDocCobro
        Me.printPreviewCobro.Enabled = True
        Me.printPreviewCobro.Name = "printPreviewCobro"
        Me.printPreviewCobro.Visible = False
        '
        'frmCobros
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(950, 615)
        Me.Controls.Add(Me.btnLimpiar)
        Me.Controls.Add(Me.btnCobrar)
        Me.Controls.Add(Me.grpCobro)
        Me.Controls.Add(Me.grpDetallesTurno)
        Me.Controls.Add(Me.dgvTurnosPendientes)
        Me.Controls.Add(Me.lblTitulo)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "frmCobros"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Módulo de Cobros - Sistema de Salud Mbororé"
        CType(Me.dgvTurnosPendientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpDetallesTurno.ResumeLayout(False)
        Me.grpDetallesTurno.PerformLayout()
        Me.grpCobro.ResumeLayout(False)
        Me.grpCobro.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblTitulo As System.Windows.Forms.Label
    Friend WithEvents dgvTurnosPendientes As System.Windows.Forms.DataGridView
    Friend WithEvents grpDetallesTurno As System.Windows.Forms.GroupBox
    Friend WithEvents lblPaciente As System.Windows.Forms.Label
    Friend WithEvents lblProfesional As System.Windows.Forms.Label
    Friend WithEvents lblFechaHora As System.Windows.Forms.Label
    Friend WithEvents lblMotivo As System.Windows.Forms.Label
    Friend WithEvents grpCobro As System.Windows.Forms.GroupBox
    Friend WithEvents lblMonto As System.Windows.Forms.Label
    Friend WithEvents lblMetodoPago As System.Windows.Forms.Label
    Friend WithEvents lblNroComprobante As System.Windows.Forms.Label
    Friend WithEvents lblObservaciones As System.Windows.Forms.Label
    Friend WithEvents txtMonto As System.Windows.Forms.TextBox
    Friend WithEvents txtNroComprobante As System.Windows.Forms.TextBox
    Friend WithEvents txtObservaciones As System.Windows.Forms.TextBox
    Friend WithEvents cmbMetodoPago As System.Windows.Forms.ComboBox
    Friend WithEvents btnCobrar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents printDocCobro As System.Drawing.Printing.PrintDocument
    Friend WithEvents printPreviewCobro As System.Windows.Forms.PrintPreviewDialog
End Class
