<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        lblHeading = New Label()
        lblInstruction = New Label()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lblMessage = New Label()
        SuspendLayout()
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.FromArgb(CByte(15), CByte(110), CByte(110))
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(434, 8)
        pnlTopAccent.TabIndex = 0
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = Color.FromArgb(CByte(15), CByte(110), CByte(110))
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Location = New Point(0, 473)
        pnlBottomAccent.Name = "pnlBottomAccent"
        pnlBottomAccent.Size = New Size(434, 8)
        pnlBottomAccent.TabIndex = 1
        ' 
        ' lblHeading
        ' 
        lblHeading.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeading.Location = New Point(40, 40)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(350, 45)
        lblHeading.TabIndex = 2
        lblHeading.Text = "Tech Task Board"
        ' 
        ' lblInstruction
        ' 
        lblInstruction.Location = New Point(40, 90)
        lblInstruction.Name = "lblInstruction"
        lblInstruction.Size = New Size(350, 25)
        lblInstruction.TabIndex = 3
        lblInstruction.Text = "Log in to continue"
        ' 
        ' lblUsername
        ' 
        lblUsername.Location = New Point(40, 140)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(350, 25)
        lblUsername.TabIndex = 4
        lblUsername.Text = "Username"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(40, 170)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(350, 23)
        txtUsername.TabIndex = 5
        ' 
        ' lblPassword
        ' 
        lblPassword.Location = New Point(40, 220)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(350, 25)
        lblPassword.TabIndex = 6
        lblPassword.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(40, 250)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(350, 23)
        txtPassword.TabIndex = 7
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(15), CByte(110), CByte(110))
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(40, 310)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(350, 45)
        btnLogin.TabIndex = 8
        btnLogin.Text = "Log in"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblMessage
        ' 
        lblMessage.Location = New Point(40, 370)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(350, 50)
        lblMessage.TabIndex = 9
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        ClientSize = New Size(434, 481)
        Controls.Add(lblMessage)
        Controls.Add(btnLogin)
        Controls.Add(txtPassword)
        Controls.Add(lblPassword)
        Controls.Add(txtUsername)
        Controls.Add(lblUsername)
        Controls.Add(lblInstruction)
        Controls.Add(lblHeading)
        Controls.Add(pnlBottomAccent)
        Controls.Add(pnlTopAccent)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tech Task Board - Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblMessage As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents btnTasks As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents dgvTasks As DataGridView

End Class
