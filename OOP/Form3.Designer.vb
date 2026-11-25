<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        EncapsulationToolStripMenuItem = New ToolStripMenuItem()
        ObjectAndClassesToolStripMenuItem = New ToolStripMenuItem()
        InheritanceToolStripMenuItem = New ToolStripMenuItem()
        PolymorphismToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        PictureBox2 = New PictureBox()
        Button3 = New Button()
        Button4 = New Button()
        RichTextBox3 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        Button1 = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(446, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(310, 47)
        Label1.TabIndex = 0
        Label1.Text = "ENCAPSULATION"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {EncapsulationToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' EncapsulationToolStripMenuItem
        ' 
        EncapsulationToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ObjectAndClassesToolStripMenuItem, InheritanceToolStripMenuItem, PolymorphismToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        EncapsulationToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        EncapsulationToolStripMenuItem.Name = "EncapsulationToolStripMenuItem"
        EncapsulationToolStripMenuItem.Size = New Size(99, 20)
        EncapsulationToolStripMenuItem.Text = "Encapsulation"
        ' 
        ' ObjectAndClassesToolStripMenuItem
        ' 
        ObjectAndClassesToolStripMenuItem.Name = "ObjectAndClassesToolStripMenuItem"
        ObjectAndClassesToolStripMenuItem.Size = New Size(184, 22)
        ObjectAndClassesToolStripMenuItem.Text = "Object and Classes"
        ' 
        ' InheritanceToolStripMenuItem
        ' 
        InheritanceToolStripMenuItem.Name = "InheritanceToolStripMenuItem"
        InheritanceToolStripMenuItem.Size = New Size(184, 22)
        InheritanceToolStripMenuItem.Text = "Inheritance"
        ' 
        ' PolymorphismToolStripMenuItem
        ' 
        PolymorphismToolStripMenuItem.Name = "PolymorphismToolStripMenuItem"
        PolymorphismToolStripMenuItem.Size = New Size(184, 22)
        PolymorphismToolStripMenuItem.Text = "Polymorphism"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(184, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(71, 137)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.ReadOnly = True
        RichTextBox1.Size = New Size(417, 411)
        RichTextBox1.TabIndex = 5
        RichTextBox1.TabStop = False
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(528, 125)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(475, 442)
        PictureBox2.TabIndex = 18
        PictureBox2.TabStop = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.FromArgb(CByte(93), CByte(173), CByte(226))
        Button3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(727, 384)
        Button3.Name = "Button3"
        Button3.Size = New Size(83, 33)
        Button3.TabIndex = 19
        Button3.Text = "Enter"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.FromArgb(CByte(93), CByte(173), CByte(226))
        Button4.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(809, 251)
        Button4.Name = "Button4"
        Button4.Size = New Size(83, 33)
        Button4.TabIndex = 21
        Button4.Text = "Enter"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' RichTextBox3
        ' 
        RichTextBox3.BackColor = Color.White
        RichTextBox3.BorderStyle = BorderStyle.None
        RichTextBox3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox3.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox3.Location = New Point(791, 221)
        RichTextBox3.Name = "RichTextBox3"
        RichTextBox3.Size = New Size(129, 24)
        RichTextBox3.TabIndex = 22
        RichTextBox3.Text = ""
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = Color.White
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox2.Location = New Point(600, 221)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(129, 24)
        RichTextBox2.TabIndex = 23
        RichTextBox2.Text = ""
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(93), CByte(173), CByte(226))
        Button1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(624, 251)
        Button1.Name = "Button1"
        Button1.Size = New Size(83, 33)
        Button1.TabIndex = 24
        Button1.Text = "Enter"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(623, 287)
        Label2.Name = "Label2"
        Label2.Size = New Size(106, 21)
        Label2.TabIndex = 25
        Label2.Text = "                        "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(727, 351)
        Label3.Name = "Label3"
        Label3.Size = New Size(122, 21)
        Label3.TabIndex = 26
        Label3.Text = "                            "
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label4.Location = New Point(809, 287)
        Label4.Name = "Label4"
        Label4.Size = New Size(106, 21)
        Label4.TabIndex = 27
        Label4.Text = "                        "
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label6.Location = New Point(600, 197)
        Label6.Name = "Label6"
        Label6.Size = New Size(69, 21)
        Label6.TabIndex = 28
        Label6.Text = "Deposit"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label7.Location = New Point(791, 197)
        Label7.Name = "Label7"
        Label7.Size = New Size(85, 21)
        Label7.TabIndex = 29
        Label7.Text = "Withdraw"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label8.Location = New Point(727, 319)
        Label8.Name = "Label8"
        Label8.Size = New Size(70, 21)
        Label8.TabIndex = 30
        Label8.Text = "Balance"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label9.Location = New Point(545, 137)
        Label9.Name = "Label9"
        Label9.Size = New Size(95, 22)
        Label9.TabIndex = 31
        Label9.Text = "Try this!!!"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1120, 624)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Button1)
        Controls.Add(RichTextBox2)
        Controls.Add(RichTextBox3)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(PictureBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form3"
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
    Friend WithEvents EncapsulationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ObjectAndClassesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InheritanceToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PolymorphismToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents RichTextBox3 As RichTextBox
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Button3 As Button
    Friend WithEvents RichTextBox4 As RichTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
End Class
