<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmBooking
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
        lblTrip = New System.Windows.Forms.Label()
        txtTrip = New System.Windows.Forms.TextBox()
        lblTravelDate = New System.Windows.Forms.Label()
        dtpTravelDate = New System.Windows.Forms.DateTimePicker()
        lblSeatNumber = New System.Windows.Forms.Label()
        nudSeatNumber = New System.Windows.Forms.NumericUpDown()
        lblSeatCount = New System.Windows.Forms.Label()
        nudSeatCount = New System.Windows.Forms.NumericUpDown()
        lblDiscountCode = New System.Windows.Forms.Label()
        txtDiscountCode = New System.Windows.Forms.TextBox()
        lblPaymentMethod = New System.Windows.Forms.Label()
        cboPaymentMethod = New System.Windows.Forms.ComboBox()
        lblMpesaPhone = New System.Windows.Forms.Label()
        txtMpesaPhone = New System.Windows.Forms.TextBox()
        lblFare = New System.Windows.Forms.Label()
        CType(nudSeatNumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(nudSeatCount, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI", 23.0!, System.Drawing.FontStyle.Bold)
        lblTitle.Location = New System.Drawing.Point(245, 28)
        lblTitle.Text = "Bookings"
        lblSubtitle.AutoSize = True
        lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblSubtitle.Location = New System.Drawing.Point(248, 75)
        lblSubtitle.Text = "Select a trip and review a booking before confirmation."
        lblNotice.BackColor = System.Drawing.Color.FromArgb(255, 247, 224)
        lblNotice.Location = New System.Drawing.Point(248, 112)
        lblNotice.Padding = New System.Windows.Forms.Padding(12)
        lblNotice.Size = New System.Drawing.Size(750, 52)
        lblNotice.Text = "Preview form - bookings and payments are not processed or saved."
        lblTrip.AutoSize = True
        lblTrip.Location = New System.Drawing.Point(248, 180)
        lblTrip.Text = "Trip"
        txtTrip.Location = New System.Drawing.Point(248, 203)
        txtTrip.Size = New System.Drawing.Size(350, 23)
        lblTravelDate.AutoSize = True
        lblTravelDate.Location = New System.Drawing.Point(628, 180)
        lblTravelDate.Text = "Travel date"
        dtpTravelDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        dtpTravelDate.Location = New System.Drawing.Point(628, 203)
        dtpTravelDate.Size = New System.Drawing.Size(350, 23)
        lblSeatNumber.AutoSize = True
        lblSeatNumber.Location = New System.Drawing.Point(248, 245)
        lblSeatNumber.Text = "Seat number"
        nudSeatNumber.Location = New System.Drawing.Point(248, 268)
        nudSeatNumber.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        nudSeatNumber.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudSeatNumber.Value = New Decimal(New Integer() {1, 0, 0, 0})
        nudSeatNumber.Size = New System.Drawing.Size(350, 23)
        lblSeatCount.AutoSize = True
        lblSeatCount.Location = New System.Drawing.Point(628, 245)
        lblSeatCount.Text = "Number of seats"
        nudSeatCount.Location = New System.Drawing.Point(628, 268)
        nudSeatCount.Maximum = New Decimal(New Integer() {14, 0, 0, 0})
        nudSeatCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        nudSeatCount.Value = New Decimal(New Integer() {1, 0, 0, 0})
        nudSeatCount.Size = New System.Drawing.Size(350, 23)
        lblDiscountCode.AutoSize = True
        lblDiscountCode.Location = New System.Drawing.Point(248, 310)
        lblDiscountCode.Text = "Discount code"
        txtDiscountCode.Location = New System.Drawing.Point(248, 333)
        txtDiscountCode.Size = New System.Drawing.Size(350, 23)
        lblPaymentMethod.AutoSize = True
        lblPaymentMethod.Location = New System.Drawing.Point(628, 310)
        lblPaymentMethod.Text = "Payment method"
        cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        cboPaymentMethod.Items.AddRange(New Object() {"Cash", "M-Pesa", "Bank"})
        cboPaymentMethod.Location = New System.Drawing.Point(628, 333)
        cboPaymentMethod.Size = New System.Drawing.Size(350, 23)
        lblMpesaPhone.AutoSize = True
        lblMpesaPhone.Location = New System.Drawing.Point(248, 375)
        lblMpesaPhone.Text = "M-Pesa phone (optional)"
        txtMpesaPhone.Location = New System.Drawing.Point(248, 398)
        txtMpesaPhone.Size = New System.Drawing.Size(350, 23)
        lblFare.AutoSize = True
        lblFare.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        lblFare.Location = New System.Drawing.Point(628, 402)
        lblFare.Text = "Fare: KES -   |   Pending"
        Controls.Add(lblFare)
        Controls.Add(txtMpesaPhone)
        Controls.Add(lblMpesaPhone)
        Controls.Add(cboPaymentMethod)
        Controls.Add(lblPaymentMethod)
        Controls.Add(txtDiscountCode)
        Controls.Add(lblDiscountCode)
        Controls.Add(nudSeatCount)
        Controls.Add(lblSeatCount)
        Controls.Add(nudSeatNumber)
        Controls.Add(lblSeatNumber)
        Controls.Add(dtpTravelDate)
        Controls.Add(lblTravelDate)
        Controls.Add(txtTrip)
        Controls.Add(lblTrip)
        Controls.Add(lblNotice)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        CType(nudSeatNumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(nudSeatCount, System.ComponentModel.ISupportInitialize).EndInit()
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        ClientSize = New System.Drawing.Size(1040, 620)
        MinimumSize = New System.Drawing.Size(900, 600)
        Name = "frmBooking"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Bookings | ExpressGo"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblNotice As System.Windows.Forms.Label
    Friend WithEvents lblTrip As System.Windows.Forms.Label
    Friend WithEvents txtTrip As System.Windows.Forms.TextBox
    Friend WithEvents lblTravelDate As System.Windows.Forms.Label
    Friend WithEvents dtpTravelDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSeatNumber As System.Windows.Forms.Label
    Friend WithEvents nudSeatNumber As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblSeatCount As System.Windows.Forms.Label
    Friend WithEvents nudSeatCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblDiscountCode As System.Windows.Forms.Label
    Friend WithEvents txtDiscountCode As System.Windows.Forms.TextBox
    Friend WithEvents lblPaymentMethod As System.Windows.Forms.Label
    Friend WithEvents cboPaymentMethod As System.Windows.Forms.ComboBox
    Friend WithEvents lblMpesaPhone As System.Windows.Forms.Label
    Friend WithEvents txtMpesaPhone As System.Windows.Forms.TextBox
    Friend WithEvents lblFare As System.Windows.Forms.Label
End Class
