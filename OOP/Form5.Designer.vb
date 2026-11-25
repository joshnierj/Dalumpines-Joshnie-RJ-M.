<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form5))
        MenuStrip1 = New MenuStrip()
        PolymorphismToolStripMenuItem = New ToolStripMenuItem()
        ObjectAndClassesToolStripMenuItem = New ToolStripMenuItem()
        EncapsulationToolStripMenuItem = New ToolStripMenuItem()
        InheritanceToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        PictureBox2 = New PictureBox()
        Button1 = New Button()
        Label2 = New Label()
        Label3 = New Label()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {PolymorphismToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(5, 2, 0, 2)
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' PolymorphismToolStripMenuItem
        ' 
        PolymorphismToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ObjectAndClassesToolStripMenuItem, EncapsulationToolStripMenuItem, InheritanceToolStripMenuItem, BackToHomeToolStripMenuItem})
        PolymorphismToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        PolymorphismToolStripMenuItem.Name = "PolymorphismToolStripMenuItem"
        PolymorphismToolStripMenuItem.Size = New Size(101, 20)
        PolymorphismToolStripMenuItem.Text = "Polymorphism"
        ' 
        ' ObjectAndClassesToolStripMenuItem
        ' 
        ObjectAndClassesToolStripMenuItem.Name = "ObjectAndClassesToolStripMenuItem"
        ObjectAndClassesToolStripMenuItem.Size = New Size(184, 22)
        ObjectAndClassesToolStripMenuItem.Text = "Object and Classes"
        ' 
        ' EncapsulationToolStripMenuItem
        ' 
        EncapsulationToolStripMenuItem.Name = "EncapsulationToolStripMenuItem"
        EncapsulationToolStripMenuItem.Size = New Size(184, 22)
        EncapsulationToolStripMenuItem.Text = "Encapsulation"
        ' 
        ' InheritanceToolStripMenuItem
        ' 
        InheritanceToolStripMenuItem.Name = "InheritanceToolStripMenuItem"
        InheritanceToolStripMenuItem.Size = New Size(184, 22)
        InheritanceToolStripMenuItem.Text = "Inheritance"
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(184, 22)
        BackToHomeToolStripMenuItem.Text = "Back to Home"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(462, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(304, 47)
        Label1.TabIndex = 1
        Label1.Text = "POLYMORPHISM"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(104, 178)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.ReadOnly = True
        RichTextBox1.Size = New Size(400, 355)
        RichTextBox1.TabIndex = 4
        RichTextBox1.TabStop = False
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = SystemColors.Control
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(547, 145)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(512, 439)
        PictureBox2.TabIndex = 5
        PictureBox2.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Black
        Button1.BackgroundImage = CType(resources.GetObject("Button1.BackgroundImage"), Image)
        Button1.BackgroundImageLayout = ImageLayout.Stretch
        Button1.Location = New Point(765, 425)
        Button1.Name = "Button1"
        Button1.Size = New Size(96, 93)
        Button1.TabIndex = 6
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Black
        Label2.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(765, 542)
        Label2.Name = "Label2"
        Label2.Size = New Size(97, 25)
        Label2.TabIndex = 7
        Label2.Text = "                 "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(556, 161)
        Label3.Name = "Label3"
        Label3.Size = New Size(95, 22)
        Label3.TabIndex = 8
        Label3.Text = "Try this!!!"
        ' 
        ' Form5
        ' 
        AutoScaleDimensions = New SizeF(6F, 13F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1120, 624)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Button1)
        Controls.Add(PictureBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MainMenuStrip = MenuStrip1
        Name = "Form5"
        Text = "Introduction to OOP"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents PolymorphismToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ObjectAndClassesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EncapsulationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InheritanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
