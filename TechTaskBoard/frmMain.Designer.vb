<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        lblHeading = New Label()
        btnTasks = New Button()
        btnLogout = New Button()
        dgvTasks = New DataGridView()
        lblUser = New Label()
        CType(dgvTasks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblHeading
        ' 
        lblHeading.AutoSize = True
        lblHeading.Font = New Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHeading.Location = New Point(20, 20)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(98, 28)
        lblHeading.TabIndex = 0
        lblHeading.Text = "My Tasks"
        ' 
        ' btnTasks
        ' 
        btnTasks.BackColor = Color.FromArgb(CByte(15), CByte(110), CByte(110))
        btnTasks.FlatStyle = FlatStyle.Flat
        btnTasks.ForeColor = Color.White
        btnTasks.Location = New Point(530, 18)
        btnTasks.Name = "btnTasks"
        btnTasks.Size = New Size(150, 35)
        btnTasks.TabIndex = 1
        btnTasks.Text = "Manage Tasks"
        btnTasks.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(15), CByte(110), CByte(110))
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(695, 18)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(110, 35)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Log out"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' dgvTasks
        ' 
        dgvTasks.AllowUserToAddRows = False
        dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTasks.Location = New Point(20, 70)
        dgvTasks.Name = "dgvTasks"
        dgvTasks.ReadOnly = True
        dgvTasks.Size = New Size(790, 360)
        dgvTasks.TabIndex = 3
        ' 
        ' lblUser
        ' 
        lblUser.Dock = DockStyle.Bottom
        lblUser.Location = New Point(0, 461)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(834, 20)
        lblUser.TabIndex = 4
        lblUser.Text = "User"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        ClientSize = New Size(834, 481)
        Controls.Add(lblUser)
        Controls.Add(dgvTasks)
        Controls.Add(btnLogout)
        Controls.Add(btnTasks)
        Controls.Add(lblHeading)
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmMain"
        CType(dgvTasks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblHeading As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents dgvTasks As DataGridView
    Friend WithEvents lblUser As Label
    Friend WithEvents btnTasks As Button
    Friend WithEvents btnLogout As Button
End Class
