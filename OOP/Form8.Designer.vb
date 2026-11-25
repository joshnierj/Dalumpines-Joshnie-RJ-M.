<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form8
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form8))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        ComputerProgrammingContToolStripMenuItem = New ToolStripMenuItem()
        ComputerProgrammingToolStripMenuItem = New ToolStripMenuItem()
        ExploringTheIDEToolStripMenuItem = New ToolStripMenuItem()
        ExploringTheIDEContToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Label2 = New Label()
        Label3 = New Label()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(312, 37)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(540, 47)
        Label1.TabIndex = 0
        Label1.Text = "WHAT IS PROGRAM MADE OF?"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {ComputerProgrammingContToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 17
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ComputerProgrammingContToolStripMenuItem
        ' 
        ComputerProgrammingContToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ComputerProgrammingToolStripMenuItem, ExploringTheIDEToolStripMenuItem, ExploringTheIDEContToolStripMenuItem, BackToHomeToolStripMenuItem})
        ComputerProgrammingContToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ComputerProgrammingContToolStripMenuItem.Name = "ComputerProgrammingContToolStripMenuItem"
        ComputerProgrammingContToolStripMenuItem.Size = New Size(188, 20)
        ComputerProgrammingContToolStripMenuItem.Text = "Computer Programming Cont."
        ' 
        ' ComputerProgrammingToolStripMenuItem
        ' 
        ComputerProgrammingToolStripMenuItem.Name = "ComputerProgrammingToolStripMenuItem"
        ComputerProgrammingToolStripMenuItem.Size = New Size(211, 22)
        ComputerProgrammingToolStripMenuItem.Text = "Computer Programming"
        ' 
        ' ExploringTheIDEToolStripMenuItem
        ' 
        ExploringTheIDEToolStripMenuItem.Name = "ExploringTheIDEToolStripMenuItem"
        ExploringTheIDEToolStripMenuItem.Size = New Size(211, 22)
        ExploringTheIDEToolStripMenuItem.Text = "Exploring the IDE"
        ' 
        ' ExploringTheIDEContToolStripMenuItem
        ' 
        ExploringTheIDEContToolStripMenuItem.Name = "ExploringTheIDEContToolStripMenuItem"
        ExploringTheIDEContToolStripMenuItem.Size = New Size(211, 22)
        ExploringTheIDEContToolStripMenuItem.Text = "Exploring the IDE Cont."
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(211, 22)
        BackToHomeToolStripMenuItem.Text = "Back to Home"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 18
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(564, 149)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(497, 438)
        RichTextBox1.TabIndex = 19
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = SystemColors.Control
        Label2.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(103, 220)
        Label2.Name = "Label2"
        Label2.Size = New Size(415, 102)
        Label2.TabIndex = 20
        Label2.Text = resources.GetString("Label2.Text")
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label3.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(88, 171)
        Label3.Name = "Label3"
        Label3.Size = New Size(443, 25)
        Label3.TabIndex = 21
        Label3.Text = "TRANSLATION OF PROGRAMMING LANGUAGES"
        ' 
        ' Form8
        ' 
        AutoScaleDimensions = New SizeF(9F, 18F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        MainMenuStrip = MenuStrip1
        Margin = New Padding(4)
        Name = "Form8"
        Text = "Getting Started with Visual Basic Net"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ComputerProgrammingContToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ComputerProgrammingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExploringTheIDEToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExploringTheIDEContToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
