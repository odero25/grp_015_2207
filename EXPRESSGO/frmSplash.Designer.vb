<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmSplash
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
        components = New System.ComponentModel.Container()
        pnlTopAccent = New System.Windows.Forms.Panel()
        lblTitle = New System.Windows.Forms.Label()
        lblSubtitle = New System.Windows.Forms.Label()
        picSpinner = New System.Windows.Forms.Panel()
        lblStatus = New System.Windows.Forms.Label()
        lblDots = New System.Windows.Forms.Label()
        btnPreview = New System.Windows.Forms.Button()
        lblFooter = New System.Windows.Forms.Label()
        tmrAnimation = New System.Windows.Forms.Timer(components)
        SuspendLayout()
        pnlTopAccent.BackColor = System.Drawing.Color.FromArgb(153, 27, 7)
        pnlTopAccent.Dock = System.Windows.Forms.DockStyle.Top
        pnlTopAccent.Size = New System.Drawing.Size(720, 8)
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI", 30.0!, System.Drawing.FontStyle.Bold)
        lblTitle.Location = New System.Drawing.Point(230, 88)
        lblTitle.Text = "ExpressGo"
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblSubtitle.Location = New System.Drawing.Point(242, 147)
        lblSubtitle.Text = "Your journey, made simple."
        picSpinner.BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        picSpinner.Location = New System.Drawing.Point(337, 229)
        picSpinner.Size = New System.Drawing.Size(48, 48)
        lblStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        lblStatus.Location = New System.Drawing.Point(190, 301)
        lblStatus.Size = New System.Drawing.Size(250, 28)
        lblStatus.Text = "Starting ExpressGo"
        lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        lblDots.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        lblDots.ForeColor = System.Drawing.Color.FromArgb(153, 27, 7)
        lblDots.Location = New System.Drawing.Point(440, 301)
        lblDots.Size = New System.Drawing.Size(45, 28)
        btnPreview.BackColor = System.Drawing.Color.FromArgb(153, 27, 7)
        btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnPreview.ForeColor = System.Drawing.Color.White
        btnPreview.Location = New System.Drawing.Point(245, 344)
        btnPreview.Size = New System.Drawing.Size(230, 40)
        btnPreview.Text = "Preview forms (no database)"
        btnPreview.UseVisualStyleBackColor = False
        btnPreview.Visible = False
        lblFooter.AutoSize = True
        lblFooter.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        lblFooter.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblFooter.Location = New System.Drawing.Point(250, 405)
        lblFooter.Text = "PUBLIC TRANSPORT  -  KENYA"
        tmrAnimation.Interval = 60
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        ClientSize = New System.Drawing.Size(720, 440)
        Controls.Add(lblFooter)
        Controls.Add(btnPreview)
        Controls.Add(lblDots)
        Controls.Add(lblStatus)
        Controls.Add(picSpinner)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        Controls.Add(pnlTopAccent)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmSplash"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "ExpressGo"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents picSpinner As System.Windows.Forms.Panel
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblDots As System.Windows.Forms.Label
    Friend WithEvents btnPreview As System.Windows.Forms.Button
    Friend WithEvents lblFooter As System.Windows.Forms.Label
    Friend WithEvents tmrAnimation As System.Windows.Forms.Timer
End Class
