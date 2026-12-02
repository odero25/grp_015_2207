Option Explicit On
Option Strict On

Imports System.Drawing
Imports System.Windows.Forms

Partial Public Class frmLogin
    Private loginAttempts As Integer
    Private isLoggedIn As Boolean
    Private loginStatusMessage As String = String.Empty

    Public Sub New()
        InitializeComponent()
        AddHandler btnPreview.Click, AddressOf PreviewButton_Click
    End Sub

    Private Sub PreviewButton_Click(sender As Object, e As EventArgs)
        loginStatusMessage = "Demo preview only; credentials were not checked."
        lblStatus.Text = loginStatusMessage
        Using home As New frmHome()
            home.ShowDialog(Me)
        End Using
    End Sub
End Class
