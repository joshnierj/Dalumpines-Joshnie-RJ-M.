<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form7))
        Label6 = New Label()
        MenuStrip1 = New MenuStrip()
        ComputerProgrammingToolStripMenuItem = New ToolStripMenuItem()
        ComToolStripMenuItem = New ToolStripMenuItem()
        ExploringTheIDEToolStripMenuItem = New ToolStripMenuItem()
        ExploringTheIDEToolStripMenuItem1 = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox2 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        RichTextBox2 = New RichTextBox()
        MenuStrip1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label6.Location = New Point(358, 36)
        Label6.Name = "Label6"
        Label6.Size = New Size(456, 45)
        Label6.TabIndex = 6
        Label6.Text = "COMPUTER PROGRAMMING"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {ComputerProgrammingToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 7
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ComputerProgrammingToolStripMenuItem
        ' 
        ComputerProgrammingToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ComToolStripMenuItem, ExploringTheIDEToolStripMenuItem, ExploringTheIDEToolStripMenuItem1, BackToHomeToolStripMenuItem})
        ComputerProgrammingToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ComputerProgrammingToolStripMenuItem.Name = "ComputerProgrammingToolStripMenuItem"
        ComputerProgrammingToolStripMenuItem.Size = New Size(156, 20)
        ComputerProgrammingToolStripMenuItem.Text = "Computer Programming"
        ' 
        ' ComToolStripMenuItem
        ' 
        ComToolStripMenuItem.Name = "ComToolStripMenuItem"
        ComToolStripMenuItem.Size = New Size(243, 22)
        ComToolStripMenuItem.Text = "Computer Programming Cont."
        ' 
        ' ExploringTheIDEToolStripMenuItem
        ' 
        ExploringTheIDEToolStripMenuItem.Name = "ExploringTheIDEToolStripMenuItem"
        ExploringTheIDEToolStripMenuItem.Size = New Size(243, 22)
        ExploringTheIDEToolStripMenuItem.Text = "Exploring the IDE"
        ' 
        ' ExploringTheIDEToolStripMenuItem1
        ' 
        ExploringTheIDEToolStripMenuItem1.Name = "ExploringTheIDEToolStripMenuItem1"
        ExploringTheIDEToolStripMenuItem1.Size = New Size(243, 22)
        ExploringTheIDEToolStripMenuItem1.Text = "Exploring the IDE Cont."
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(243, 22)
        BackToHomeToolStripMenuItem.Text = "Back to Home"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(35, 96)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(1060, 516)
        PictureBox2.TabIndex = 8
        PictureBox2.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(82, 161)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(441, 400)
        RichTextBox1.TabIndex = 9
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(561, 150)
        Label1.Name = "Label1"
        Label1.Size = New Size(470, 32)
        Label1.TabIndex = 11
        Label1.Text = "POPULAR PROGRAMMING LANGUAGES" & vbCrLf
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(594, 195)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(385, 385)
        RichTextBox2.TabIndex = 12
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' Form7
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox2)
        Controls.Add(Label1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox2)
        Controls.Add(Label6)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form7"
        Text = "Getting Started with Microsoft Visual Basic Net"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label6 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ComputerProgrammingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ComToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExploringTheIDEToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExploringTheIDEToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
End Class
