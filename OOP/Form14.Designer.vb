<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form14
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form14))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        BasicControlsToolStripMenuItem = New ToolStripMenuItem()
        VBNetBasicControlsToolStripMenuItem = New ToolStripMenuItem()
        VBNetBasicControlsContToolStripMenuItem = New ToolStripMenuItem()
        ApearanceOfFormAndPropertiesOfFormToolStripMenuItem = New ToolStripMenuItem()
        FormPropertiesToolStripMenuItem = New ToolStripMenuItem()
        SettingTheIndexPToolStripMenuItem = New ToolStripMenuItem()
        AnchoringAndDockingToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox4 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        MenuStrip1.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(419, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(316, 47)
        Label1.TabIndex = 0
        Label1.Text = "BASIC CONTROLS"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {BasicControlsToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 5
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' BasicControlsToolStripMenuItem
        ' 
        BasicControlsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {VBNetBasicControlsToolStripMenuItem, VBNetBasicControlsContToolStripMenuItem, ApearanceOfFormAndPropertiesOfFormToolStripMenuItem, FormPropertiesToolStripMenuItem, SettingTheIndexPToolStripMenuItem, AnchoringAndDockingToolStripMenuItem, BackToHomeToolStripMenuItem})
        BasicControlsToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BasicControlsToolStripMenuItem.Name = "BasicControlsToolStripMenuItem"
        BasicControlsToolStripMenuItem.Size = New Size(102, 20)
        BasicControlsToolStripMenuItem.Text = "Basic Controls"
        ' 
        ' VBNetBasicControlsToolStripMenuItem
        ' 
        VBNetBasicControlsToolStripMenuItem.Name = "VBNetBasicControlsToolStripMenuItem"
        VBNetBasicControlsToolStripMenuItem.Size = New Size(355, 22)
        VBNetBasicControlsToolStripMenuItem.Text = "VB.Net Basic Controls"
        ' 
        ' VBNetBasicControlsContToolStripMenuItem
        ' 
        VBNetBasicControlsContToolStripMenuItem.Name = "VBNetBasicControlsContToolStripMenuItem"
        VBNetBasicControlsContToolStripMenuItem.Size = New Size(355, 22)
        VBNetBasicControlsContToolStripMenuItem.Text = "VB.Net Basic Controls Cont."
        ' 
        ' ApearanceOfFormAndPropertiesOfFormToolStripMenuItem
        ' 
        ApearanceOfFormAndPropertiesOfFormToolStripMenuItem.Name = "ApearanceOfFormAndPropertiesOfFormToolStripMenuItem"
        ApearanceOfFormAndPropertiesOfFormToolStripMenuItem.Size = New Size(355, 22)
        ApearanceOfFormAndPropertiesOfFormToolStripMenuItem.Text = "Apearance of Form and Properties of Form Object"
        ' 
        ' FormPropertiesToolStripMenuItem
        ' 
        FormPropertiesToolStripMenuItem.Name = "FormPropertiesToolStripMenuItem"
        FormPropertiesToolStripMenuItem.Size = New Size(355, 22)
        FormPropertiesToolStripMenuItem.Text = "Form Properties"
        ' 
        ' SettingTheIndexPToolStripMenuItem
        ' 
        SettingTheIndexPToolStripMenuItem.Name = "SettingTheIndexPToolStripMenuItem"
        SettingTheIndexPToolStripMenuItem.Size = New Size(355, 22)
        SettingTheIndexPToolStripMenuItem.Text = "Setting the Tab Index Property"
        ' 
        ' AnchoringAndDockingToolStripMenuItem
        ' 
        AnchoringAndDockingToolStripMenuItem.Name = "AnchoringAndDockingToolStripMenuItem"
        AnchoringAndDockingToolStripMenuItem.Size = New Size(355, 22)
        AnchoringAndDockingToolStripMenuItem.Text = "Anchoring and Docking"
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(355, 22)
        BackToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox4.Location = New Point(35, 96)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(1060, 516)
        PictureBox4.TabIndex = 6
        PictureBox4.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(103, 178)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(344, 141)
        RichTextBox1.TabIndex = 7
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(500, 128)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(564, 435)
        RichTextBox2.TabIndex = 8
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' Form14
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox4)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form14"
        Text = "Planning Application and Designing Interfaces"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents BasicControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VBNetBasicControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VBNetBasicControlsContToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ApearanceOfFormAndPropertiesOfFormToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FormPropertiesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingTheIndexPToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AnchoringAndDockingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents RichTextBox2 As RichTextBox
End Class
