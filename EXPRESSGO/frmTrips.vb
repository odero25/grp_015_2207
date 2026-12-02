Option Explicit On
Option Strict On

Imports System.Windows.Forms

Partial Public Class frmTrips
    Private tripId As Long
    Private tripStartTime As DateTime
    Private tripEndTime As DateTime
    Private tripStatus As String = "Scheduled"
    Private availableSeats As Integer

    Public Sub New()
        InitializeComponent()
        AppNavigation.Attach(Me, "Trips")
    End Sub
End Class
