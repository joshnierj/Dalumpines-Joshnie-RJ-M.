<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        IntroductionToObjectOrientedProgrammingToolStripMenuItem = New ToolStripMenuItem()
        EncapsulationToolStripMenuItem = New ToolStripMenuItem()
        InheritanceToolStripMenuItem = New ToolStripMenuItem()
        PolymorphismToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        RichTextBox2 = New RichTextBox()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        PictureBox2 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        RichTextBox3 = New RichTextBox()
        Label3 = New Label()
        Label5 = New Label()
        Button1 = New Button()
        Label4 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 37)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 0
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {IntroductionToObjectOrientedProgrammingToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 3
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' IntroductionToObjectOrientedProgrammingToolStripMenuItem
        ' 
        IntroductionToObjectOrientedProgrammingToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {EncapsulationToolStripMenuItem, InheritanceToolStripMenuItem, PolymorphismToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        IntroductionToObjectOrientedProgrammingToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        IntroductionToObjectOrientedProgrammingToolStripMenuItem.Name = "IntroductionToObjectOrientedProgrammingToolStripMenuItem"
        IntroductionToObjectOrientedProgrammingToolStripMenuItem.Size = New Size(129, 20)
        IntroductionToObjectOrientedProgrammingToolStripMenuItem.Text = "Object and Classes"
        ' 
        ' EncapsulationToolStripMenuItem
        ' 
        EncapsulationToolStripMenuItem.Name = "EncapsulationToolStripMenuItem"
        EncapsulationToolStripMenuItem.Size = New Size(162, 22)
        EncapsulationToolStripMenuItem.Text = "Encapsulation"
        ' 
        ' InheritanceToolStripMenuItem
        ' 
        InheritanceToolStripMenuItem.Name = "InheritanceToolStripMenuItem"
        InheritanceToolStripMenuItem.Size = New Size(162, 22)
        InheritanceToolStripMenuItem.Text = "Inheritance"
        ' 
        ' PolymorphismToolStripMenuItem
        ' 
        PolymorphismToolStripMenuItem.Name = "PolymorphismToolStripMenuItem"
        PolymorphismToolStripMenuItem.Size = New Size(162, 22)
        PolymorphismToolStripMenuItem.Text = "Polymorphism"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(162, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.ImageAlign = ContentAlignment.TopLeft
        Label2.Location = New Point(437, 37)
        Label2.Name = "Label2"
        Label2.Size = New Size(352, 47)
        Label2.TabIndex = 4
        Label2.Text = "CLASS AND OBJECT"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 15
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(150, 157)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.ReadOnly = True
        RichTextBox2.Size = New Size(390, 397)
        RichTextBox2.TabIndex = 16
        RichTextBox2.TabStop = False
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = SystemColors.Control
        PictureBox2.Location = New Point(614, 186)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(336, 368)
        PictureBox2.TabIndex = 23
        PictureBox2.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.Location = New Point(700, 246)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(236, 30)
        RichTextBox1.TabIndex = 24
        RichTextBox1.Text = ""
        ' 
        ' RichTextBox3
        ' 
        RichTextBox3.BorderStyle = BorderStyle.None
        RichTextBox3.Font = New Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox3.Location = New Point(700, 302)
        RichTextBox3.Name = "RichTextBox3"
        RichTextBox3.Size = New Size(236, 30)
        RichTextBox3.TabIndex = 25
        RichTextBox3.Text = ""
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label3.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(639, 252)
        Label3.Name = "Label3"
        Label3.Size = New Size(60, 22)
        Label3.TabIndex = 26
        Label3.Text = "Name"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label5.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label5.Location = New Point(649, 310)
        Label5.Name = "Label5"
        Label5.Size = New Size(45, 22)
        Label5.TabIndex = 27
        Label5.Text = "Age"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(93), CByte(173), CByte(226))
        Button1.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(750, 352)
        Button1.Name = "Button1"
        Button1.Size = New Size(93, 35)
        Button1.TabIndex = 28
        Button1.Text = "Enter"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label4.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label4.Location = New Point(639, 407)
        Label4.Name = "Label4"
        Label4.Size = New Size(65, 44)
        Label4.TabIndex = 29
        Label4.Text = "Name:" & vbCrLf & "Age:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label6.Location = New Point(614, 153)
        Label6.Name = "Label6"
        Label6.Size = New Size(95, 22)
        Label6.TabIndex = 30
        Label6.Text = "Try this!!!"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label7.Location = New Point(700, 203)
        Label7.Name = "Label7"
        Label7.Size = New Size(186, 22)
        Label7.TabIndex = 31
        Label7.Text = "Classes and Objects"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1120, 624)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label4)
        Controls.Add(Button1)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(RichTextBox3)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox2)
        Controls.Add(RichTextBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        MainMenuStrip = MenuStrip1
        Name = "Form2"
        Text = "Introduction to OOP"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents IntroductionToObjectOrientedProgrammingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EncapsulationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InheritanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PolymorphismToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label2 As Label
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents RichTextBox3 As RichTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
End Class
