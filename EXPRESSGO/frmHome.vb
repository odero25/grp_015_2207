Option Explicit On
Option Strict On

Imports System.Windows.Forms

Partial Public Class frmHome
    Private upcomingTripCount As Integer
    Private welcomeMessage As String = "Welcome to ExpressGo"

    Public Sub New()
        InitializeComponent()
        AppNavigation.Attach(Me, "Home")
        upcomingTripCount = 0
        lblTripsValue.Text = upcomingTripCount.ToString()
    End Sub
End Class
