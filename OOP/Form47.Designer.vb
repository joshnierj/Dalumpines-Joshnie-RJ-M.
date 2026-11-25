<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form47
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form47))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem = New ToolStripMenuItem()
        ColorDialogControlAndFontDialogControlToolStripMenuItem = New ToolStripMenuItem()
        OpenFileDialogControlToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(94, 142)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(483, 415)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(629, 144)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(405, 272)
        RichTextBox2.TabIndex = 2
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(124, 34)
        Label1.Name = "Label1"
        Label1.Size = New Size(910, 47)
        Label1.TabIndex = 3
        Label1.Text = "VB.NET DIALOG BOXES AND DIALOG BOX CONTROLS"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 4
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem
        ' 
        VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ColorDialogControlAndFontDialogControlToolStripMenuItem, OpenFileDialogControlToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem.Name = "VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem"
        VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem.Size = New Size(272, 20)
        VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem.Text = "VB.Net Dialog Boxes and Dialog Box Controls"
        ' 
        ' ColorDialogControlAndFontDialogControlToolStripMenuItem
        ' 
        ColorDialogControlAndFontDialogControlToolStripMenuItem.Name = "ColorDialogControlAndFontDialogControlToolStripMenuItem"
        ColorDialogControlAndFontDialogControlToolStripMenuItem.Size = New Size(319, 22)
        ColorDialogControlAndFontDialogControlToolStripMenuItem.Text = "Color Dialog Control and Font Dialog Control"
        ' 
        ' OpenFileDialogControlToolStripMenuItem
        ' 
        OpenFileDialogControlToolStripMenuItem.Name = "OpenFileDialogControlToolStripMenuItem"
        OpenFileDialogControlToolStripMenuItem.Size = New Size(319, 22)
        OpenFileDialogControlToolStripMenuItem.Text = "Open File Dialog Control"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(319, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form47
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1120, 624)
        Controls.Add(Label1)
        Controls.Add(RichTextBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form47"
        Text = "Working with Controls and Properties"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ColorDialogControlAndFontDialogControlToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenFileDialogControlToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
