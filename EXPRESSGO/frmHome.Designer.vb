<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmHome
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
        pnlTrips = New System.Windows.Forms.Panel()
        lblTripsTitle = New System.Windows.Forms.Label()
        lblTripsValue = New System.Windows.Forms.Label()
        lblTripsNote = New System.Windows.Forms.Label()
        pnlWallet = New System.Windows.Forms.Panel()
        lblWalletTitle = New System.Windows.Forms.Label()
        lblWalletValue = New System.Windows.Forms.Label()
        lblWalletNote = New System.Windows.Forms.Label()
        pnlRoute = New System.Windows.Forms.Panel()
        lblRouteTitle = New System.Windows.Forms.Label()
        lblRouteValue = New System.Windows.Forms.Label()
        lblRouteNote = New System.Windows.Forms.Label()
        SuspendLayout()
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI", 23.0!, System.Drawing.FontStyle.Bold)
        lblTitle.Location = New System.Drawing.Point(245, 28)
        lblTitle.Text = "Your dashboard"
        lblSubtitle.AutoSize = True
        lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblSubtitle.Location = New System.Drawing.Point(248, 75)
        lblSubtitle.Text = "A quick overview of your transport account."
        lblNotice.BackColor = System.Drawing.Color.FromArgb(255, 247, 224)
        lblNotice.Location = New System.Drawing.Point(248, 125)
        lblNotice.Padding = New System.Windows.Forms.Padding(12)
        lblNotice.Size = New System.Drawing.Size(760, 56)
        lblNotice.Text = "DEMO PREVIEW - no account data is loaded or saved yet."
        pnlTrips.BackColor = System.Drawing.Color.White
        pnlTrips.Location = New System.Drawing.Point(248, 205)
        pnlTrips.Size = New System.Drawing.Size(235, 145)
        lblTripsTitle.AutoSize = True
        lblTripsTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        lblTripsTitle.Location = New System.Drawing.Point(15, 15)
        lblTripsTitle.Text = "Upcoming trips"
        lblTripsValue.AutoSize = True
        lblTripsValue.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
        lblTripsValue.Location = New System.Drawing.Point(15, 47)
        lblTripsValue.Text = "0"
        lblTripsNote.AutoSize = True
        lblTripsNote.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblTripsNote.Location = New System.Drawing.Point(15, 96)
        lblTripsNote.Text = "Trips scheduled for your account"
        pnlTrips.Controls.Add(lblTripsTitle)
        pnlTrips.Controls.Add(lblTripsValue)
        pnlTrips.Controls.Add(lblTripsNote)
        pnlWallet.BackColor = System.Drawing.Color.White
        pnlWallet.Location = New System.Drawing.Point(503, 205)
        pnlWallet.Size = New System.Drawing.Size(235, 145)
        lblWalletTitle.AutoSize = True
        lblWalletTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        lblWalletTitle.Location = New System.Drawing.Point(15, 15)
        lblWalletTitle.Text = "Wallet balance"
        lblWalletValue.AutoSize = True
        lblWalletValue.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
        lblWalletValue.Location = New System.Drawing.Point(15, 47)
        lblWalletValue.Text = "KES -"
        lblWalletNote.AutoSize = True
        lblWalletNote.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblWalletNote.Location = New System.Drawing.Point(15, 96)
        lblWalletNote.Text = "Wallet data not connected"
        pnlWallet.Controls.Add(lblWalletTitle)
        pnlWallet.Controls.Add(lblWalletValue)
        pnlWallet.Controls.Add(lblWalletNote)
        pnlRoute.BackColor = System.Drawing.Color.White
        pnlRoute.Location = New System.Drawing.Point(758, 205)
        pnlRoute.Size = New System.Drawing.Size(235, 145)
        lblRouteTitle.AutoSize = True
        lblRouteTitle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        lblRouteTitle.Location = New System.Drawing.Point(15, 15)
        lblRouteTitle.Text = "Current route"
        lblRouteValue.AutoSize = True
        lblRouteValue.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
        lblRouteValue.Location = New System.Drawing.Point(15, 47)
        lblRouteValue.Text = "-"
        lblRouteNote.AutoSize = True
        lblRouteNote.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblRouteNote.Location = New System.Drawing.Point(15, 96)
        lblRouteNote.Text = "No route selected"
        pnlRoute.Controls.Add(lblRouteTitle)
        pnlRoute.Controls.Add(lblRouteValue)
        pnlRoute.Controls.Add(lblRouteNote)
        Controls.Add(pnlRoute)
        Controls.Add(pnlWallet)
        Controls.Add(pnlTrips)
        Controls.Add(lblNotice)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        ClientSize = New System.Drawing.Size(1040, 620)
        MinimumSize = New System.Drawing.Size(900, 600)
        Name = "frmHome"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Your dashboard | ExpressGo"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblNotice As System.Windows.Forms.Label
    Friend WithEvents pnlTrips As System.Windows.Forms.Panel
    Friend WithEvents lblTripsTitle As System.Windows.Forms.Label
    Friend WithEvents lblTripsValue As System.Windows.Forms.Label
    Friend WithEvents lblTripsNote As System.Windows.Forms.Label
    Friend WithEvents pnlWallet As System.Windows.Forms.Panel
    Friend WithEvents lblWalletTitle As System.Windows.Forms.Label
    Friend WithEvents lblWalletValue As System.Windows.Forms.Label
    Friend WithEvents lblWalletNote As System.Windows.Forms.Label
    Friend WithEvents pnlRoute As System.Windows.Forms.Panel
    Friend WithEvents lblRouteTitle As System.Windows.Forms.Label
    Friend WithEvents lblRouteValue As System.Windows.Forms.Label
    Friend WithEvents lblRouteNote As System.Windows.Forms.Label
End Class
