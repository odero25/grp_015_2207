Option Explicit On
Option Strict On

Imports System.Drawing
Imports System.Windows.Forms

Public Module AppNavigation
    Public Sub Attach(form As Form, currentScreen As String)
        Dim sidebar As New Panel With {
            .Dock = DockStyle.Left,
            .Width = 220,
            .BackColor = AppTheme.Ink
        }

        Dim brand As New Label With {
            .Text = APP_NAME,
            .AutoSize = True,
            .Font = New Font("Segoe UI", 19.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Location = New Point(20, 24)
        }
        sidebar.Controls.Add(brand)

        Dim navigation As New FlowLayoutPanel With {
            .Location = New Point(12, 88),
            .Size = New Size(195, 300),
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .BackColor = AppTheme.Ink
        }
        AddNavigationButton(navigation, "Home", currentScreen, Function() New frmHome())
        AddNavigationButton(navigation, "Routes", currentScreen, Function() New frmRoutes())
        AddNavigationButton(navigation, "Vehicles", currentScreen, Function() New frmVehicles())
        AddNavigationButton(navigation, "Trips", currentScreen, Function() New frmTrips())
        AddNavigationButton(navigation, "Bookings", currentScreen, Function() New frmBooking())
        sidebar.Controls.Add(navigation)

        Dim note As New Label With {
            .Text = "Transport made simple",
            .AutoSize = True,
            .ForeColor = Color.Gainsboro,
            .Location = New Point(20, 560)
        }
        sidebar.Controls.Add(note)
        form.Controls.Add(sidebar)
        sidebar.SendToBack()
    End Sub

    Private Sub AddNavigationButton(container As FlowLayoutPanel, label As String, currentScreen As String, createScreen As Func(Of Form))
        Dim button As New Button With {
            .Text = label,
            .Width = 185,
            .Height = 42,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = AppTheme.Ink,
            .ForeColor = Color.White,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(8, 0, 0, 0),
            .Font = New Font("Segoe UI", 10.0F),
            .Cursor = Cursors.Hand
        }

        If String.Equals(label, currentScreen, StringComparison.OrdinalIgnoreCase) Then
            button.BackColor = AppTheme.Accent
        Else
            AddHandler button.Click,
                Sub()
                    Using nextScreen As Form = createScreen()
                        nextScreen.ShowDialog(container.FindForm())
                    End Using
                End Sub
        End If

        container.Controls.Add(button)
    End Sub
End Module
