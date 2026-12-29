Imports MySql.Data.MySqlClient

Public Class frmLogin

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AcceptButton = btnLogin   ' Enter key logs in
        lblMessage.ForeColor = Color.Firebrick
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblMessage.Text = ""

        If txtUsername.Text.Trim() = "" OrElse txtPassword.Text = "" Then
            lblMessage.Text = "Enter both username and password."
            Return
        End If

        Try
            Using conn As New MySqlConnection(Db.GetConnectionString())
                conn.Open()

                Dim sql As String = "SELECT id, full_name, role FROM users " &
                                    "WHERE username = @username AND password_hash = SHA2(@password, 256)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If Not reader.Read() Then
                            lblMessage.Text = "Wrong username or password."
                            Return
                        End If

                        Dim main As New frmMain()
                        main.UserId = reader.GetInt32("id")
                        main.FullName = reader.GetString("full_name")
                        main.Role = reader.GetString("role")

                        AddHandler main.FormClosed, Sub() Me.Close()
                        txtPassword.Clear()
                        main.Show()
                        Me.Hide()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Debug.WriteLine(ex.Message)
            lblMessage.Text = "Experiencing problems connecting to the database"
        End Try
    End Sub

End Class