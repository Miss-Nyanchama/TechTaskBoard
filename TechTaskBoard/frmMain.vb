Public Class frmMain

    Public Property UserId As Integer
    Public Property FullName As String = ""
    Public Property Role As String = ""

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Tech Task Board - " & FullName & " (" & Role & ")"
    End Sub

End Class