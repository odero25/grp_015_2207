<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class frmLogin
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
        pnlLogin = New System.Windows.Forms.Panel()
        lblTitle = New System.Windows.Forms.Label()
        lblInstruction = New System.Windows.Forms.Label()
        lblUsername = New System.Windows.Forms.Label()
        txtUsername = New System.Windows.Forms.TextBox()
        lblPassword = New System.Windows.Forms.Label()
        txtPassword = New System.Windows.Forms.TextBox()
        lblStatus = New System.Windows.Forms.Label()
        btnPreview = New System.Windows.Forms.Button()
        lblPreviewNote = New System.Windows.Forms.Label()
        pnlLogin.SuspendLayout()
        SuspendLayout()
        pnlLogin.BackColor = System.Drawing.Color.White
        pnlLogin.Location = New System.Drawing.Point(112, 52)
        pnlLogin.Padding = New System.Windows.Forms.Padding(35)
        pnlLogin.Size = New System.Drawing.Size(440, 440)
        lblTitle.AutoSize = True
        lblTitle.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        lblTitle.Location = New System.Drawing.Point(35, 30)
        lblTitle.Text = "Welcome to ExpressGo"
        lblInstruction.AutoSize = True
        lblInstruction.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblInstruction.Location = New System.Drawing.Point(38, 78)
        lblInstruction.Text = "Sign in to continue to your transport account."
        lblUsername.AutoSize = True
        lblUsername.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        lblUsername.Location = New System.Drawing.Point(38, 132)
        lblUsername.Text = "Username"
        txtUsername.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        txtUsername.Location = New System.Drawing.Point(38, 155)
        txtUsername.Size = New System.Drawing.Size(350, 27)
        lblPassword.AutoSize = True
        lblPassword.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        lblPassword.Location = New System.Drawing.Point(38, 200)
        lblPassword.Text = "Password"
        txtPassword.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        txtPassword.Location = New System.Drawing.Point(38, 223)
        txtPassword.Size = New System.Drawing.Size(350, 27)
        txtPassword.UseSystemPasswordChar = True
        lblStatus.AutoSize = False
        lblStatus.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblStatus.Location = New System.Drawing.Point(38, 263)
        lblStatus.Size = New System.Drawing.Size(350, 36)
        lblStatus.Text = "Authentication is not configured yet."
        btnPreview.BackColor = System.Drawing.Color.FromArgb(153, 27, 7)
        btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnPreview.ForeColor = System.Drawing.Color.White
        btnPreview.Location = New System.Drawing.Point(38, 314)
        btnPreview.Size = New System.Drawing.Size(350, 40)
        btnPreview.Text = "Preview dashboard"
        btnPreview.UseVisualStyleBackColor = False
        lblPreviewNote.AutoSize = True
        lblPreviewNote.ForeColor = System.Drawing.Color.FromArgb(111, 119, 129)
        lblPreviewNote.Location = New System.Drawing.Point(38, 365)
        lblPreviewNote.Text = "Preview only - credentials are not checked."
        pnlLogin.Controls.Add(lblPreviewNote)
        pnlLogin.Controls.Add(btnPreview)
        pnlLogin.Controls.Add(lblStatus)
        pnlLogin.Controls.Add(txtPassword)
        pnlLogin.Controls.Add(lblPassword)
        pnlLogin.Controls.Add(txtUsername)
        pnlLogin.Controls.Add(lblUsername)
        pnlLogin.Controls.Add(lblInstruction)
        pnlLogin.Controls.Add(lblTitle)
        Controls.Add(pnlLogin)
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
        ClientSize = New System.Drawing.Size(664, 548)
        MinimumSize = New System.Drawing.Size(600, 560)
        Name = "frmLogin"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Sign in | ExpressGo"
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLogin As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblInstruction As System.Windows.Forms.Label
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnPreview As System.Windows.Forms.Button
    Friend WithEvents lblPreviewNote As System.Windows.Forms.Label
End Class
