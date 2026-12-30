Imports System.ComponentModel
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class frmMain

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property UserId As Integer

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property FullName As String = ""

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Role As String = ""

    Public LoggedOut As Boolean = False

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Tech Task Board - " & FullName & " (" & Role & ")"
        lblUser.Text = "Logged in as " & FullName & " | " & Role
        lblHeading.Text = If(Role = "Team Lead", "Team Tasks", "My Tasks")
        LoadTasks()
    End Sub

    Private Sub LoadTasks()
        Try
            Using conn As New MySqlConnection(Db.GetConnectionString())
                conn.Open()

                Dim sql As String =
                    "SELECT t.id AS ID, t.title AS Title, u.full_name AS Assignee, " &
                    "t.priority AS Priority, t.due_date AS Due, t.status AS Status " &
                    "FROM tasks t JOIN users u ON u.id = t.assignee_id " &
                    "WHERE @role = 'Team Lead' OR t.assignee_id = @userId " &
                    "ORDER BY t.due_date"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@role", Role)
                    cmd.Parameters.AddWithValue("@userId", UserId)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim table As New DataTable()
                        table.Load(reader)
                        dgvTasks.DataSource = table
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
            MessageBox.Show("Could not load the tasks. Check the database connection.")
        End Try
    End Sub

    ' Overdue = due date passed and not Done
    Private Sub dgvTasks_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvTasks.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvTasks.Rows(e.RowIndex)

        If Convert.ToDateTime(row.Cells("Due").Value) < Date.Today AndAlso
           Convert.ToString(row.Cells("Status").Value) <> "Done" Then
            e.CellStyle.BackColor = Color.MistyRose
        End If
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LoggedOut = True
        Me.Close()
    End Sub

End Class