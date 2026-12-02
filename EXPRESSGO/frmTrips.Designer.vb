<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmTrips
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
        lblRoute = New System.Windows.Forms.Label()
        txtRoute = New System.Windows.Forms.TextBox()
        lblDeparture = New System.Windows.Forms.Label()
        dtpDeparture = New System.Windows.Forms.DateTimePicker()
        lblArrival = New System.Windows.Forms.Label()
        dtpArrival = New System.Windows.Forms.DateTimePicker()
        lblSeats = New System.Windows.Forms.Label()
        nudSeats = New System.Windows.Forms.NumericUpDown()
        lblTripState = New System.Windows.Forms.Label()
        CType(nudSeats, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI", 23.0!, System.Drawing.FontStyle.Bold)
        lblTitle.Location = New System.Drawing.Point(245, 28)
        lblTitle.Text = "Trips"
        lblSubtitle.AutoSize = True
        lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblSubtitle.Location = New System.Drawing.Point(248, 75)
        lblSubtitle.Text = "Scheduled departures and seat availability."
        lblNotice.BackColor = System.Drawing.Color.FromArgb(255, 247, 224)
        lblNotice.Location = New System.Drawing.Point(248, 120)
        lblNotice.Padding = New System.Windows.Forms.Padding(12)
        lblNotice.Size = New System.Drawing.Size(750, 55)
        lblNotice.Text = "Preview form - trips and seat availability are not saved yet."
        lblRoute.AutoSize = True
        lblRoute.Location = New System.Drawing.Point(248, 205)
        lblRoute.Text = "Route"
        txtRoute.Location = New System.Drawing.Point(248, 230)
        txtRoute.Size = New System.Drawing.Size(350, 23)
        lblDeparture.AutoSize = True
        lblDeparture.Location = New System.Drawing.Point(628, 205)
        lblDeparture.Text = "Departure date and time"
        dtpDeparture.CustomFormat = "yyyy-MM-dd HH:mm"
        dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        dtpDeparture.Location = New System.Drawing.Point(628, 230)
        dtpDeparture.Size = New System.Drawing.Size(350, 23)
        lblArrival.AutoSize = True
        lblArrival.Location = New System.Drawing.Point(248, 275)
        lblArrival.Text = "Arrival date and time"
        dtpArrival.CustomFormat = "yyyy-MM-dd HH:mm"
        dtpArrival.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        dtpArrival.Location = New System.Drawing.Point(248, 300)
        dtpArrival.Size = New System.Drawing.Size(350, 23)
        lblSeats.AutoSize = True
        lblSeats.Location = New System.Drawing.Point(628, 275)
        lblSeats.Text = "Available seats"
        nudSeats.Location = New System.Drawing.Point(628, 300)
        nudSeats.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        nudSeats.Size = New System.Drawing.Size(350, 23)
        lblTripState.AutoSize = True
        lblTripState.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblTripState.Location = New System.Drawing.Point(248, 355)
        lblTripState.Text = "Trip ID: not assigned   |   Status: Scheduled"
        Controls.Add(lblTripState)
        Controls.Add(nudSeats)
        Controls.Add(lblSeats)
        Controls.Add(dtpArrival)
        Controls.Add(lblArrival)
        Controls.Add(dtpDeparture)
        Controls.Add(lblDeparture)
        Controls.Add(txtRoute)
        Controls.Add(lblRoute)
        Controls.Add(lblNotice)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        CType(nudSeats, System.ComponentModel.ISupportInitialize).EndInit()
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        ClientSize = New System.Drawing.Size(1040, 620)
        MinimumSize = New System.Drawing.Size(900, 600)
        Name = "frmTrips"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Trips | ExpressGo"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblNotice As System.Windows.Forms.Label
    Friend WithEvents lblRoute As System.Windows.Forms.Label
    Friend WithEvents txtRoute As System.Windows.Forms.TextBox
    Friend WithEvents lblDeparture As System.Windows.Forms.Label
    Friend WithEvents dtpDeparture As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblArrival As System.Windows.Forms.Label
    Friend WithEvents dtpArrival As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSeats As System.Windows.Forms.Label
    Friend WithEvents nudSeats As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblTripState As System.Windows.Forms.Label
End Class
