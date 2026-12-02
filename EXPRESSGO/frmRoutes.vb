Option Explicit On
Option Strict On

Imports System.Windows.Forms

Partial Public Class frmRoutes
    Private routeId As Long
    Private routeName As String = String.Empty
    Private startStop As String = String.Empty
    Private endStop As String = String.Empty
    Private distanceKm As Double
    Private isRouteActive As Boolean

    Public Sub New()
        InitializeComponent()
        AppNavigation.Attach(Me, "Routes")
    End Sub
End Class
