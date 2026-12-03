Option Explicit On
Option Strict On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks
Imports MySql.Data.MySqlClient

Partial Public Class frmSplash

    Private dots As Integer
    Private spinnerAngle As Single

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DoubleBuffered = True
        PositionStatusLabels()
        tmrAnimation.Start()
    End Sub

    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Await TestDatabaseConnectionAsync()
    End Sub

    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick
        dots = (dots + 1) Mod 4
        lblDots.Text = New String("."c, dots)
        spinnerAngle = (spinnerAngle + 6) Mod 360
        picSpinner.Invalidate()
    End Sub

    Private Sub PositionStatusLabels()
        Dim statusWidth As Integer = TextRenderer.MeasureText(lblStatus.Text, lblStatus.Font).Width
        Dim dotsWidth As Integer = If(lblDots.Visible, lblDots.Width + 8, 0)
        Dim groupWidth As Integer = statusWidth + dotsWidth

        lblStatus.Size = New Size(statusWidth, lblStatus.Height)
        lblStatus.Location = New Point((ClientSize.Width - groupWidth) \ 2, lblStatus.Top)
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        lblDots.Location = New Point(lblStatus.Right + 8, lblStatus.Top)
    End Sub

    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint
        Dim graphics As Graphics = e.Graphics
        graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim bounds As New Rectangle(8, 8, picSpinner.Width - 16, picSpinner.Height - 16)

        Using trackPen As New Pen(Color.Black, 5.0F)
            trackPen.StartCap = LineCap.Round
            trackPen.EndCap = LineCap.Round
            graphics.DrawEllipse(trackPen, bounds)
        End Using

        Using spinnerPen As New Pen(Color.White, 7.0F)
            spinnerPen.StartCap = LineCap.Round
            spinnerPen.EndCap = LineCap.Round
            graphics.DrawArc(spinnerPen, bounds, spinnerAngle, 95.0F)
        End Using
    End Sub

    Private Async Function TestDatabaseConnectionAsync() As Task
        Dim stopwatch As New Diagnostics.Stopwatch()
        stopwatch.Start()

        Try
            lblStatus.Text = "Initializing ExpressGo"
            lblStatus.Visible = True
            lblDots.Visible = True
            lblCheck.Visible = False
            lblWelcome.Visible = False
            picSpinner.Visible = True
            PositionStatusLabels()

            Await Task.Delay(600)

            lblStatus.Text = "Connecting to database"
            PositionStatusLabels()
            Global.dotenv.net.DotEnv.Fluent().WithExceptions().WithProbeForEnv(4).Load()

            Dim dbHost As String = Environment.GetEnvironmentVariable("DB_HOST")
            Dim dbUser As String = Environment.GetEnvironmentVariable("DB_USER")
            Dim dbPass As String = Environment.GetEnvironmentVariable("DB_PASS")
            Dim dbName As String = Environment.GetEnvironmentVariable("DB_NAME")
            Dim dbPort As String = Environment.GetEnvironmentVariable("DB_PORT")
            Dim port As UInteger

            If String.IsNullOrWhiteSpace(dbHost) OrElse
               String.IsNullOrWhiteSpace(dbUser) OrElse
               String.IsNullOrWhiteSpace(dbName) Then
                Throw New InvalidOperationException("Database settings are missing. Check DB_HOST, DB_USER, and DB_NAME in your .env file.")
            End If

            If Not UInteger.TryParse(dbPort, port) OrElse port = 0 Then
                Throw New InvalidOperationException("DB_PORT must contain a valid port number in your .env file.")
            End If

            Dim connectionSettings As New MySqlConnectionStringBuilder With {
                .Server = dbHost,
                .Port = port,
                .Database = dbName,
                .UserID = dbUser,
                .Password = If(dbPass, String.Empty),
                .AllowPublicKeyRetrieval = True,
                .SslMode = MySqlSslMode.Disabled
            }

            Using connection As New MySqlConnection(connectionSettings.ConnectionString)
                Await connection.OpenAsync()
            End Using

            Dim minimumDisplayTime As Integer = 2500
            Dim remainingTime As Integer = minimumDisplayTime - CInt(stopwatch.ElapsedMilliseconds)
            If remainingTime > 0 Then
                Await Task.Delay(remainingTime)
            End If

            tmrAnimation.Stop()
            lblDots.Visible = False
            lblStatus.Visible = False
            picSpinner.Visible = False
            lblCheck.Visible = True
            lblWelcome.Visible = True

            Await Task.Delay(1500)

            Dim loginForm As New frmLogin()
            AddHandler loginForm.FormClosed, AddressOf LoginForm_FormClosed
            loginForm.Show()
            Hide()
        Catch ex As Exception
            tmrAnimation.Stop()
            picSpinner.Visible = False
            lblCheck.Visible = False
            lblWelcome.Visible = False
            lblDots.Visible = False
            lblStatus.Visible = True
            lblStatus.Text = "Connection failed"
            PositionStatusLabels()

            MessageBox.Show(
                $"Failed to connect to the database.{Environment.NewLine}{Environment.NewLine}Error: {ex.Message}",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            Application.Exit()
        End Try
    End Function

    Private Sub LoginForm_FormClosed(sender As Object, e As FormClosedEventArgs)
        Close()
    End Sub

    Private Sub frmSplash_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Application.Exit()
        End If
    End Sub

End Class
