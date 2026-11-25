<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form74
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form74))
        GameTimer = New Timer(components)
        lblTime = New Label()
        lblStatus = New Label()
        btnNewGame = New Button()
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GameTimer
        ' 
        GameTimer.Interval = 1000
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTime.Location = New Point(12, 7)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(114, 25)
        lblTime.TabIndex = 0
        lblTime.Text = "Time: 10:00"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStatus.Location = New Point(144, 7)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(317, 25)
        lblStatus.TabIndex = 1
        lblStatus.Text = "Find the exit before time runs out!"
        ' 
        ' btnNewGame
        ' 
        btnNewGame.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNewGame.Location = New Point(467, 8)
        btnNewGame.Name = "btnNewGame"
        btnNewGame.Size = New Size(94, 27)
        btnNewGame.TabIndex = 2
        btnNewGame.Text = "NewGame"
        btnNewGame.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(2, 41)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(639, 620)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(567, 7)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 28)
        Button1.TabIndex = 3
        Button1.Text = "Exit"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form74
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ButtonHighlight
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(646, 673)
        Controls.Add(Button1)
        Controls.Add(PictureBox1)
        Controls.Add(btnNewGame)
        Controls.Add(lblStatus)
        Controls.Add(lblTime)
        Name = "Form74"
        Text = "Form74"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GameTimer As Timer
    Friend WithEvents lblTime As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnNewGame As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
End Class
