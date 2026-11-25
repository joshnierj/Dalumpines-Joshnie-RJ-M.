<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form10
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form10))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        ExploringTheIDEContToolStripMenuItem = New ToolStripMenuItem()
        ComputerProgrammingToolStripMenuItem = New ToolStripMenuItem()
        ComputerProgrammingCToolStripMenuItem = New ToolStripMenuItem()
        ExploringTheIDEToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox2 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        PictureBox1 = New PictureBox()
        PictureBox3 = New PictureBox()
        Label2 = New Label()
        Label3 = New Label()
        MenuStrip1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(409, 39)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(366, 41)
        Label1.TabIndex = 0
        Label1.Text = "EXPLORING THE IDE"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {ExploringTheIDEContToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 8
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ExploringTheIDEContToolStripMenuItem
        ' 
        ExploringTheIDEContToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ComputerProgrammingToolStripMenuItem, ComputerProgrammingCToolStripMenuItem, ExploringTheIDEToolStripMenuItem, BackToHomeToolStripMenuItem})
        ExploringTheIDEContToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ExploringTheIDEContToolStripMenuItem.Name = "ExploringTheIDEContToolStripMenuItem"
        ExploringTheIDEContToolStripMenuItem.Size = New Size(146, 20)
        ExploringTheIDEContToolStripMenuItem.Text = "Exploring the IDE Cont."
        ' 
        ' ComputerProgrammingToolStripMenuItem
        ' 
        ComputerProgrammingToolStripMenuItem.Name = "ComputerProgrammingToolStripMenuItem"
        ComputerProgrammingToolStripMenuItem.Size = New Size(243, 22)
        ComputerProgrammingToolStripMenuItem.Text = "Computer Programming"
        ' 
        ' ComputerProgrammingCToolStripMenuItem
        ' 
        ComputerProgrammingCToolStripMenuItem.Name = "ComputerProgrammingCToolStripMenuItem"
        ComputerProgrammingCToolStripMenuItem.Size = New Size(243, 22)
        ComputerProgrammingCToolStripMenuItem.Text = "Computer Programming Cont."
        ' 
        ' ExploringTheIDEToolStripMenuItem
        ' 
        ExploringTheIDEToolStripMenuItem.Name = "ExploringTheIDEToolStripMenuItem"
        ExploringTheIDEToolStripMenuItem.Size = New Size(243, 22)
        ExploringTheIDEToolStripMenuItem.Text = "Exploring the IDE"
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
        PictureBox2.TabIndex = 9
        PictureBox2.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(94, 127)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.RightToLeft = RightToLeft.No
        RichTextBox1.Size = New Size(472, 449)
        RichTextBox1.TabIndex = 10
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(609, 196)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(190, 348)
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackgroundImage = CType(resources.GetObject("PictureBox3.BackgroundImage"), Image)
        PictureBox3.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox3.Location = New Point(826, 196)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(215, 348)
        PictureBox3.TabIndex = 12
        PictureBox3.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(639, 148)
        Label2.Name = "Label2"
        Label2.Size = New Size(136, 30)
        Label2.TabIndex = 13
        Label2.Text = "PROPERTIES"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(813, 148)
        Label3.Name = "Label3"
        Label3.Size = New Size(228, 30)
        Label3.TabIndex = 14
        Label3.Text = "SOLUTION EXPLORER"
        ' 
        ' Form10
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox1)
        Controls.Add(Label2)
        Controls.Add(RichTextBox1)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        Controls.Add(Label3)
        Controls.Add(PictureBox2)
        Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MainMenuStrip = MenuStrip1
        Margin = New Padding(4)
        Name = "Form10"
        Text = "Getting Started with Visual Basic Net"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ExploringTheIDEContToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ComputerProgrammingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ComputerProgrammingCToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExploringTheIDEToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
