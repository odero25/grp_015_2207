<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmVehicles
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New System.Windows.Forms.Label()
        lblSubtitle = New System.Windows.Forms.Label()
        lblNotice = New System.Windows.Forms.Label()
        lblPlate = New System.Windows.Forms.Label()
        txtPlate = New System.Windows.Forms.TextBox()
        lblClass = New System.Windows.Forms.Label()
        cboClass = New System.Windows.Forms.ComboBox()
        lblCapacity = New System.Windows.Forms.Label()
        nudCapacity = New System.Windows.Forms.NumericUpDown()
        lblVehicleState = New System.Windows.Forms.Label()
        CType(nudCapacity, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI", 23.0!, System.Drawing.FontStyle.Bold)
        lblTitle.Location = New System.Drawing.Point(245, 28)
        lblTitle.Text = "Vehicles"
        lblSubtitle.AutoSize = True
        lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblSubtitle.Location = New System.Drawing.Point(248, 75)
        lblSubtitle.Text = "Vehicle details and capacity for the fleet."
        lblNotice.BackColor = System.Drawing.Color.FromArgb(255, 247, 224)
        lblNotice.Location = New System.Drawing.Point(248, 120)
        lblNotice.Padding = New System.Windows.Forms.Padding(12)
        lblNotice.Size = New System.Drawing.Size(750, 55)
        lblNotice.Text = "Preview form - vehicle data is not connected to a database table yet."
        lblPlate.AutoSize = True
        lblPlate.Location = New System.Drawing.Point(248, 205)
        lblPlate.Text = "Plate number"
        txtPlate.Location = New System.Drawing.Point(248, 230)
        txtPlate.Size = New System.Drawing.Size(350, 23)
        lblClass.AutoSize = True
        lblClass.Location = New System.Drawing.Point(628, 205)
        lblClass.Text = "Vehicle class"
        cboClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cboClass.Items.AddRange(New Object() {"M - Matatu", "B - Bus"})
        cboClass.Location = New System.Drawing.Point(628, 230)
        cboClass.Size = New System.Drawing.Size(350, 23)
        lblCapacity.AutoSize = True
        lblCapacity.Location = New System.Drawing.Point(248, 275)
        lblCapacity.Text = "Seat capacity"
        nudCapacity.Location = New System.Drawing.Point(248, 300)
        nudCapacity.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        nudCapacity.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudCapacity.Value = New Decimal(New Integer() {14, 0, 0, 0})
        nudCapacity.Size = New System.Drawing.Size(350, 23)
        lblVehicleState.AutoSize = True
        lblVehicleState.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblVehicleState.Location = New System.Drawing.Point(248, 355)
        lblVehicleState.Text = "Vehicle ID: not assigned   |   Availability: not loaded"
        Controls.Add(lblVehicleState)
        Controls.Add(nudCapacity)
        Controls.Add(lblCapacity)
        Controls.Add(cboClass)
        Controls.Add(lblClass)
        Controls.Add(txtPlate)
        Controls.Add(lblPlate)
        Controls.Add(lblNotice)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        CType(nudCapacity, System.ComponentModel.ISupportInitialize).EndInit()
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        ClientSize = New System.Drawing.Size(1040, 620)
        MinimumSize = New System.Drawing.Size(900, 600)
        Name = "frmVehicles"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Vehicles | ExpressGo"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblNotice As System.Windows.Forms.Label
    Friend WithEvents lblPlate As System.Windows.Forms.Label
    Friend WithEvents txtPlate As System.Windows.Forms.TextBox
    Friend WithEvents lblClass As System.Windows.Forms.Label
    Friend WithEvents cboClass As System.Windows.Forms.ComboBox
    Friend WithEvents lblCapacity As System.Windows.Forms.Label
    Friend WithEvents nudCapacity As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblVehicleState As System.Windows.Forms.Label
End Class
