<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        Label1 = New Label()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Button1 = New Button()
        Button2 = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        MenuStrip1 = New MenuStrip()
        InheritanceToolStripMenuItem = New ToolStripMenuItem()
        ClassesAndObjectsToolStripMenuItem = New ToolStripMenuItem()
        EncapsulationToolStripMenuItem = New ToolStripMenuItem()
        PolymorphismToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox2 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(450, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(252, 47)
        Label1.TabIndex = 0
        Label1.Text = "INHERITANCE"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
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
        RichTextBox1.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(92, 163)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(456, 413)
        RichTextBox1.TabIndex = 4
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(192))
        Button1.BackgroundImage = CType(resources.GetObject("Button1.BackgroundImage"), Image)
        Button1.BackgroundImageLayout = ImageLayout.Stretch
        Button1.ImageAlign = ContentAlignment.TopCenter
        Button1.Location = New Point(654, 393)
        Button1.Name = "Button1"
        Button1.Size = New Size(93, 83)
        Button1.TabIndex = 10
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(192))
        Button2.BackgroundImage = CType(resources.GetObject("Button2.BackgroundImage"), Image)
        Button2.BackgroundImageLayout = ImageLayout.Stretch
        Button2.Location = New Point(825, 385)
        Button2.Name = "Button2"
        Button2.Size = New Size(92, 91)
        Button2.TabIndex = 11
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = SystemColors.ButtonHighlight
        Label2.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(654, 489)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 22)
        Label2.TabIndex = 12
        Label2.Text = "           "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = SystemColors.ButtonHighlight
        Label3.Font = New Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(825, 488)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 24)
        Label3.TabIndex = 13
        Label3.Text = "            "
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label4.Location = New Point(588, 163)
        Label4.Name = "Label4"
        Label4.Size = New Size(95, 22)
        Label4.TabIndex = 14
        Label4.Text = "Try this!!!"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {InheritanceToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 15
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' InheritanceToolStripMenuItem
        ' 
        InheritanceToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ClassesAndObjectsToolStripMenuItem, EncapsulationToolStripMenuItem, PolymorphismToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        InheritanceToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        InheritanceToolStripMenuItem.Name = "InheritanceToolStripMenuItem"
        InheritanceToolStripMenuItem.Size = New Size(83, 20)
        InheritanceToolStripMenuItem.Text = "Inheritance"
        ' 
        ' ClassesAndObjectsToolStripMenuItem
        ' 
        ClassesAndObjectsToolStripMenuItem.Name = "ClassesAndObjectsToolStripMenuItem"
        ClassesAndObjectsToolStripMenuItem.Size = New Size(191, 22)
        ClassesAndObjectsToolStripMenuItem.Text = "Classes and Objects"
        ' 
        ' EncapsulationToolStripMenuItem
        ' 
        EncapsulationToolStripMenuItem.Name = "EncapsulationToolStripMenuItem"
        EncapsulationToolStripMenuItem.Size = New Size(191, 22)
        EncapsulationToolStripMenuItem.Text = "Encapsulation"
        ' 
        ' PolymorphismToolStripMenuItem
        ' 
        PolymorphismToolStripMenuItem.Name = "PolymorphismToolStripMenuItem"
        PolymorphismToolStripMenuItem.Size = New Size(191, 22)
        PolymorphismToolStripMenuItem.Text = "Polymorphism"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(191, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(592, 198)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(409, 324)
        PictureBox2.TabIndex = 16
        PictureBox2.TabStop = False
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1120, 624)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(PictureBox2)
        Controls.Add(MenuStrip1)
        Controls.Add(Label4)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        MainMenuStrip = MenuStrip1
        Name = "Form4"
        Text = "Introduction to OOP"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents InheritanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClassesAndObjectsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EncapsulationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PolymorphismToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox2 As PictureBox
End Class
