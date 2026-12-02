Option Explicit On
Option Strict On

Imports System.Windows.Forms

Partial Public Class frmVehicles
    Private vehicleId As Long
    Private plateNumber As String = String.Empty
    Private vehicleClassCode As Char
    Private vehicleCapacity As Integer
    Private isVehicleActive As Boolean

    Public Sub New()
        InitializeComponent()
        AppNavigation.Attach(Me, "Vehicles")
    End Sub
End Class
