Option Explicit On
Option Strict On

Imports System
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks
Imports System.Windows.Forms

Partial Public Class frmSplash
    Private dotCount As Integer
    Private spinnerAngle As Integer
    Private loadingStatus As String = String.Empty
    Private isLoadingComplete As Boolean

    Public Sub New()
        InitializeComponent()
        DoubleBuffered = True
        AddHandler picSpinner.Paint, AddressOf Spinner_Paint
        AddHandler tmrAnimation.Tick, AddressOf AnimationTimer_Tick
        AddHandler Shown, AddressOf Splash_Shown
        AddHandler btnPreview.Click, AddressOf PreviewButton_Click
    End Sub

    Private Sub AnimationTimer_Tick(sender As Object, e As EventArgs)
        dotCount = (dotCount + 1) Mod 4
        lblDots.Text = New String("."c, dotCount)
        spinnerAngle = (spinnerAngle + 6) Mod 360
        picSpinner.Invalidate()
    End Sub

    Private Sub Spinner_Paint(sender As Object, e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim bounds As New Rectangle(5, 5, picSpinner.Width - 10, picSpinner.Height - 10)
        Using track As New Pen(Color.FromArgb(45, AppTheme.Ink), 5)
            e.Graphics.DrawEllipse(track, bounds)
        End Using
        Using arc As New Pen(AppTheme.Accent, 5)
            arc.StartCap = LineCap.Round
            arc.EndCap = LineCap.Round
            e.Graphics.DrawArc(arc, bounds, spinnerAngle, 105)
        End Using
    End Sub

    Private Async Sub Splash_Shown(sender As Object, e As EventArgs)
        tmrAnimation.Start()
        loadingStatus = "Connecting to database"
        lblStatus.Text = loadingStatus

        Try
            Await Database.TestConnectionAsync()
            isLoadingComplete = Database.IsConnected
            If Not isLoadingComplete Then Throw New InvalidOperationException("The database connection was not established.")

            tmrAnimation.Stop()
            picSpinner.Visible = False
            lblDots.Visible = False
            lblStatus.Text = "Connected — opening ExpressGo"
            Await Task.Delay(500)

            Using login As New frmLogin()
                Hide()
                login.ShowDialog()
            End Using
            Close()
        Catch ex As Exception
            tmrAnimation.Stop()
            picSpinner.Visible = False
            lblDots.Visible = False
            loadingStatus = "Database connection failed"
            lblStatus.Text = loadingStatus
            Debug.WriteLine(ex.ToString())

            MessageBox.Show(
                "ExpressGo could not connect to MySQL. Check that the server is running and your local .env settings are correct. You can still browse the sample forms in preview mode.",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)
            btnPreview.Visible = True
        End Try
    End Sub

    Private Sub PreviewButton_Click(sender As Object, e As EventArgs)
        lblStatus.Text = "Preview mode — no database or sign-in"
        btnPreview.Enabled = False

        Using home As New frmHome()
            home.ShowDialog(Me)
        End Using

        If Not IsDisposed Then btnPreview.Enabled = True
    End Sub
End Class
