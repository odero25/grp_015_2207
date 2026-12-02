<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmRoutes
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
        lblRouteName = New System.Windows.Forms.Label()
        txtRouteName = New System.Windows.Forms.TextBox()
        lblStartStop = New System.Windows.Forms.Label()
        txtStartStop = New System.Windows.Forms.TextBox()
        lblEndStop = New System.Windows.Forms.Label()
        txtEndStop = New System.Windows.Forms.TextBox()
        lblDistance = New System.Windows.Forms.Label()
        txtDistance = New System.Windows.Forms.TextBox()
        lblRouteState = New System.Windows.Forms.Label()
        SuspendLayout()
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI", 23.0!, System.Drawing.FontStyle.Bold)
        lblTitle.Location = New System.Drawing.Point(245, 28)
        lblTitle.Text = "Routes"
        lblSubtitle.AutoSize = True
        lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblSubtitle.Location = New System.Drawing.Point(248, 75)
        lblSubtitle.Text = "Route details for the ExpressGo transport network."
        lblNotice.BackColor = System.Drawing.Color.FromArgb(255, 247, 224)
        lblNotice.Location = New System.Drawing.Point(248, 120)
        lblNotice.Padding = New System.Windows.Forms.Padding(12)
        lblNotice.Size = New System.Drawing.Size(750, 55)
        lblNotice.Text = "Preview form - route data is not connected to a database table yet."
        lblRouteName.AutoSize = True
        lblRouteName.Location = New System.Drawing.Point(248, 205)
        lblRouteName.Text = "Route name"
        txtRouteName.Location = New System.Drawing.Point(248, 230)
        txtRouteName.Size = New System.Drawing.Size(350, 23)
        lblStartStop.AutoSize = True
        lblStartStop.Location = New System.Drawing.Point(248, 275)
        lblStartStop.Text = "Start stop"
        txtStartStop.Location = New System.Drawing.Point(248, 300)
        txtStartStop.Size = New System.Drawing.Size(350, 23)
        lblEndStop.AutoSize = True
        lblEndStop.Location = New System.Drawing.Point(628, 205)
        lblEndStop.Text = "End stop"
        txtEndStop.Location = New System.Drawing.Point(628, 230)
        txtEndStop.Size = New System.Drawing.Size(350, 23)
        lblDistance.AutoSize = True
        lblDistance.Location = New System.Drawing.Point(628, 275)
        lblDistance.Text = "Distance (km)"
        txtDistance.Location = New System.Drawing.Point(628, 300)
        txtDistance.Size = New System.Drawing.Size(350, 23)
        lblRouteState.AutoSize = True
        lblRouteState.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblRouteState.Location = New System.Drawing.Point(248, 355)
        lblRouteState.Text = "Route ID: not assigned   |   Active: not loaded"
        Controls.Add(lblRouteState)
        Controls.Add(txtDistance)
        Controls.Add(lblDistance)
        Controls.Add(txtEndStop)
        Controls.Add(lblEndStop)
        Controls.Add(txtStartStop)
        Controls.Add(lblStartStop)
        Controls.Add(txtRouteName)
        Controls.Add(lblRouteName)
        Controls.Add(lblNotice)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        ClientSize = New System.Drawing.Size(1040, 620)
        MinimumSize = New System.Drawing.Size(900, 600)
        Name = "frmRoutes"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Routes | ExpressGo"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblNotice As System.Windows.Forms.Label
    Friend WithEvents lblRouteName As System.Windows.Forms.Label
    Friend WithEvents txtRouteName As System.Windows.Forms.TextBox
    Friend WithEvents lblStartStop As System.Windows.Forms.Label
    Friend WithEvents txtStartStop As System.Windows.Forms.TextBox
    Friend WithEvents lblEndStop As System.Windows.Forms.Label
    Friend WithEvents txtEndStop As System.Windows.Forms.TextBox
    Friend WithEvents lblDistance As System.Windows.Forms.Label
    Friend WithEvents txtDistance As System.Windows.Forms.TextBox
    Friend WithEvents lblRouteState As System.Windows.Forms.Label
End Class
