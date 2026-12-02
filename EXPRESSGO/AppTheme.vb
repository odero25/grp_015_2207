Option Explicit On
Option Strict On

Imports System.Drawing
Imports System.Windows.Forms

Public Module AppTheme
    Public ReadOnly Background As Color = Color.FromArgb(248, 249, 250)
    Public ReadOnly Surface As Color = Color.White
    Public ReadOnly Ink As Color = Color.FromArgb(38, 42, 48)
    Public ReadOnly Muted As Color = Color.FromArgb(111, 119, 129)
    Public ReadOnly Accent As Color = ColorTranslator.FromHtml("#991B07")
    Public ReadOnly Butter As Color = ColorTranslator.FromHtml("#FFE28A")

    Public Function MakeLabel(text As String, size As Single, Optional bold As Boolean = False) As Label
        Return New Label With {
            .Text = text,
            .AutoSize = True,
            .Font = New Font("Segoe UI", size, If(bold, FontStyle.Bold, FontStyle.Regular)),
            .ForeColor = Ink,
            .Margin = New Padding(0, 0, 0, 8)
        }
    End Function

    Public Function MakeInput(Optional masked As Boolean = False) As TextBox
        Return New TextBox With {
            .Font = New Font("Segoe UI", 11.0F),
            .Width = 340,
            .Height = 34,
            .UseSystemPasswordChar = masked,
            .Margin = New Padding(0, 0, 0, 14)
        }
    End Function

    Public Function MakeButton(text As String, Optional primary As Boolean = False) As Button
        Return New Button With {
            .Text = text,
            .AutoSize = False,
            .Size = New Size(160, 42),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = If(primary, Accent, Surface),
            .ForeColor = If(primary, Color.White, Ink),
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .Cursor = Cursors.Hand,
            .Margin = New Padding(0, 6, 8, 6)
        }
    End Function

    Public Function MakeField(labelText As String, input As Control) As Panel
        Dim field As New Panel With {
            .Width = 390,
            .Height = 78,
            .Margin = New Padding(0, 0, 18, 12)
        }
        Dim label As Label = MakeLabel(labelText, 9.5F, True)
        label.Location = New Point(0, 0)
        input.Location = New Point(0, 28)
        input.Width = 360
        field.Controls.Add(label)
        field.Controls.Add(input)
        Return field
    End Function
End Module
