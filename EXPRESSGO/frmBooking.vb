Option Explicit On
Option Strict On

Imports System.Windows.Forms

Partial Public Class frmBooking
    Private bookingId As Long
    Private bookingReference As String = String.Empty
    Private seatNumber As Integer
    Private seatCount As Integer
    Private isBooked As Boolean
    Private bookingStatus As String = "Pending"
    Private travelDate As DateTime
    Private fareAmount As Decimal
    Private discountAmount As Decimal
    Private totalAmount As Decimal
    Private paymentMethod As String = String.Empty
    Private mpesaPhone As String = String.Empty
    Private isPaid As Boolean
    Private transactionCode As String = String.Empty

    Public Sub New()
        InitializeComponent()
        AppNavigation.Attach(Me, "Bookings")
    End Sub
End Class
