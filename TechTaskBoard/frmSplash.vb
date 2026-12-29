Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks

Public Class frmSplash

    Private dots As Integer = 0
    Private spinnerAngle As Single = 0

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        lblCheck.Visible = False
        lblWelcome.Visible = False
        tmrAnimation.Start()
    End Sub

    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Dim connected As Boolean = False
        lblStatus.Text = "Initializing System"
        Await Task.Delay(600)
        lblStatus.Text = "Connecting to Database"

        Try
            ' Task.Run keeps the spinner moving while MySQL connects
            Await Task.Run(Sub() Db.TestConnection())
            connected = True
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
        End Try

        tmrAnimation.Stop()
        picSpinner.Visible = False
        lblDots.Visible = False
        lblCheck.Visible = True

        If connected Then
            lblCheck.Text = "✔"
            lblStatus.Text = "Connected"
            lblWelcome.Text = "Welcome to Tech Task Board"
            lblWelcome.Visible = True
        Else
            lblCheck.Text = "⚠"
            lblStatus.Text = "Experiencing problems connecting to the database"
        End If

        Await Task.Delay(2000)

        ' Login opens in both cases, as Paper 1 requires
        Dim login As New frmLogin()
        AddHandler login.FormClosed, Sub() Me.Close()
        login.Show()
        Me.Hide()
    End Sub

    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick
        dots = (dots + 1) Mod 4
        lblDots.Text = New String("."c, dots)
        spinnerAngle = (spinnerAngle + 6) Mod 360
        picSpinner.Invalidate()
    End Sub

    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(10, 10, picSpinner.Width - 20, picSpinner.Height - 20)

        Using trackPen As New Pen(Color.FromArgb(40, 0, 0, 0), 6)
            e.Graphics.DrawEllipse(trackPen, rect)
        End Using

        Using arcPen As New Pen(ColorTranslator.FromHtml("#0F6E6E"), 6)
            arcPen.StartCap = LineCap.Round
            arcPen.EndCap = LineCap.Round
            e.Graphics.DrawArc(arcPen, rect, spinnerAngle, 100)
        End Using
    End Sub

    Private Sub frmSplash_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Application.Exit()
    End Sub

End Class