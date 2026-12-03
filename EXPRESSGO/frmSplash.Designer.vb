<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmSplash
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlTopAccent As System.Windows.Forms.Panel
    Friend WithEvents pnlBottomAccent As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents picSpinner As System.Windows.Forms.PictureBox
    Friend WithEvents lblCheck As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblDots As System.Windows.Forms.Label
    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents lblVersion As System.Windows.Forms.Label
    Friend WithEvents lblCopyright As System.Windows.Forms.Label
    Friend WithEvents tmrAnimation As System.Windows.Forms.Timer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        picSpinner = New PictureBox()
        lblCheck = New Label()
        lblStatus = New Label()
        lblDots = New Label()
        lblWelcome = New Label()
        lblVersion = New Label()
        lblCopyright = New Label()
        tmrAnimation = New Timer(components)
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.Black
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(914, 5)
        pnlTopAccent.TabIndex = 0
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = Color.Black
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Location = New Point(0, 521)
        pnlBottomAccent.Name = "pnlBottomAccent"
        pnlBottomAccent.Size = New Size(914, 5)
        pnlBottomAccent.TabIndex = 1
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 26.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.Black
        lblTitle.Location = New Point(0, 70)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(914, 70)
        lblTitle.TabIndex = 2
        lblTitle.Text = "EXPRESSGO"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSubtitle.ForeColor = Color.Black
        lblSubtitle.Location = New Point(0, 140)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(914, 24)
        lblSubtitle.TabIndex = 3
        lblSubtitle.Text = "GO ANYWHERE  •  GET THERE"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' picSpinner
        ' 
        picSpinner.BackColor = Color.White
        picSpinner.Location = New Point(425, 203)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(64, 64)
        picSpinner.TabIndex = 4
        picSpinner.TabStop = False
        ' 
        ' lblCheck
        ' 
        lblCheck.Font = New Font("Segoe UI", 40.0F)
        lblCheck.ForeColor = Color.Black
        lblCheck.Location = New Point(0, 185)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(914, 105)
        lblCheck.TabIndex = 5
        lblCheck.Text = "✓"
        lblCheck.TextAlign = ContentAlignment.MiddleCenter
        lblCheck.Visible = False
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblStatus.ForeColor = Color.Black
        lblStatus.Location = New Point(0, 297)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(914, 26)
        lblStatus.TabIndex = 6
        lblStatus.Text = "Initializing ExpressGo"
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDots
        ' 
        lblDots.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDots.ForeColor = Color.Black
        lblDots.Location = New Point(652, 297)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(36, 26)
        lblDots.TabIndex = 7
        lblDots.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblWelcome.ForeColor = Color.Black
        lblWelcome.Location = New Point(0, 290)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(914, 40)
        lblWelcome.TabIndex = 8
        lblWelcome.Text = "Welcome to ExpressGo"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        lblWelcome.Visible = False
        ' 
        ' lblVersion
        ' 
        lblVersion.Font = New Font("Segoe UI", 7.0F)
        lblVersion.ForeColor = Color.Black
        lblVersion.Location = New Point(652, 436)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(240, 22)
        lblVersion.TabIndex = 10
        lblVersion.Text = "v1.0.0  •  beta"
        lblVersion.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblCopyright
        ' 
        lblCopyright.Font = New Font("Segoe UI", 7.0F)
        lblCopyright.ForeColor = Color.Black
        lblCopyright.Location = New Point(22, 436)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(240, 22)
        lblCopyright.TabIndex = 9
        lblCopyright.Text = "© 2026 ExpressGo"
        lblCopyright.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' frmSplash
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.White
        ClientSize = New Size(914, 526)
        Controls.Add(lblVersion)
        Controls.Add(lblCopyright)
        Controls.Add(lblWelcome)
        Controls.Add(lblDots)
        Controls.Add(lblStatus)
        Controls.Add(lblCheck)
        Controls.Add(picSpinner)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        Controls.Add(pnlBottomAccent)
        Controls.Add(pnlTopAccent)
        FormBorderStyle = FormBorderStyle.None
        KeyPreview = True
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ExpressGo"
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

End Class
