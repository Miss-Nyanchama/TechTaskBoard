<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSplash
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
        components = New ComponentModel.Container()
        lblTitle = New Label()
        lblSubtitle = New Label()
        lblCheck = New Label()
        lblStatus = New Label()
        lblWelcome = New Label()
        lblDots = New Label()
        lblCopyright = New Label()
        lblVersion = New Label()
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        picSpinner = New PictureBox()
        tmrAnimation = New Timer(components)
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.Font = New Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(0, 60)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(914, 60)
        lblTitle.TabIndex = 0
        lblTitle.Text = "TECH TASK BOARD"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Location = New Point(0, 125)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(914, 25)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Plan • Track • Deliver"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblCheck
        ' 
        lblCheck.Font = New Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCheck.Location = New Point(0, 175)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(914, 90)
        lblCheck.TabIndex = 2
        lblCheck.Text = "✔"
        lblCheck.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblStatus
        ' 
        lblStatus.Location = New Point(0, 290)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(914, 20)
        lblStatus.TabIndex = 3
        lblStatus.Text = "Initializing System"
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.Location = New Point(0, 340)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(914, 40)
        lblWelcome.TabIndex = 4
        lblWelcome.Text = "Welcome"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDots
        ' 
        lblDots.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDots.Location = New Point(0, 315)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(914, 20)
        lblDots.TabIndex = 5
        lblDots.Text = "..."
        lblDots.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblCopyright
        ' 
        lblCopyright.Location = New Point(20, 440)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(100, 23)
        lblCopyright.TabIndex = 6
        lblCopyright.Text = "© 2026 Group 7"
        lblCopyright.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblVersion
        ' 
        lblVersion.Location = New Point(840, 440)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(100, 23)
        lblVersion.TabIndex = 7
        lblVersion.Text = "v1.0.0"
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.FromArgb(CByte(15), CByte(110), CByte(110))
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(914, 8)
        pnlTopAccent.TabIndex = 8
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = Color.FromArgb(CByte(15), CByte(110), CByte(110))
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Location = New Point(0, 472)
        pnlBottomAccent.Name = "pnlBottomAccent"
        pnlBottomAccent.Size = New Size(914, 8)
        pnlBottomAccent.TabIndex = 9
        ' 
        ' picSpinner
        ' 
        picSpinner.Location = New Point(412, 175)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(90, 90)
        picSpinner.TabIndex = 10
        picSpinner.TabStop = False
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(250))
        ClientSize = New Size(914, 480)
        Controls.Add(picSpinner)
        Controls.Add(pnlBottomAccent)
        Controls.Add(pnlTopAccent)
        Controls.Add(lblVersion)
        Controls.Add(lblCopyright)
        Controls.Add(lblDots)
        Controls.Add(lblWelcome)
        Controls.Add(lblStatus)
        Controls.Add(lblCheck)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmSplash"
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblCheck As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblDots As Label
    Friend WithEvents lblCopyright As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents tmrAnimation As Timer
End Class
