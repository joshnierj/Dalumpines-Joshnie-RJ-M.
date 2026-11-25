<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form16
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form16))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        FormPropertiesToolStripMenuItem = New ToolStripMenuItem()
        VBNetBasicControlsToolStripMenuItem = New ToolStripMenuItem()
        VBNetBasicControlsContToolStripMenuItem = New ToolStripMenuItem()
        BasicControlsToolStripMenuItem = New ToolStripMenuItem()
        AppearanceOfFormAndToolStripMenuItem = New ToolStripMenuItem()
        SettingTheTabIndexPropertiesToolStripMenuItem = New ToolStripMenuItem()
        AnchoringAndDockingToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(419, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(338, 47)
        Label1.TabIndex = 0
        Label1.Text = "FORM PROPERTIES"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {FormPropertiesToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 9
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FormPropertiesToolStripMenuItem
        ' 
        FormPropertiesToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {VBNetBasicControlsToolStripMenuItem, VBNetBasicControlsContToolStripMenuItem, BasicControlsToolStripMenuItem, AppearanceOfFormAndToolStripMenuItem, SettingTheTabIndexPropertiesToolStripMenuItem, AnchoringAndDockingToolStripMenuItem, BackToHomeToolStripMenuItem})
        FormPropertiesToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        FormPropertiesToolStripMenuItem.Name = "FormPropertiesToolStripMenuItem"
        FormPropertiesToolStripMenuItem.Size = New Size(111, 20)
        FormPropertiesToolStripMenuItem.Text = "Form Properties"
        ' 
        ' VBNetBasicControlsToolStripMenuItem
        ' 
        VBNetBasicControlsToolStripMenuItem.Name = "VBNetBasicControlsToolStripMenuItem"
        VBNetBasicControlsToolStripMenuItem.Size = New Size(365, 22)
        VBNetBasicControlsToolStripMenuItem.Text = "VB.Net Basic Controls"
        ' 
        ' VBNetBasicControlsContToolStripMenuItem
        ' 
        VBNetBasicControlsContToolStripMenuItem.Name = "VBNetBasicControlsContToolStripMenuItem"
        VBNetBasicControlsContToolStripMenuItem.Size = New Size(365, 22)
        VBNetBasicControlsContToolStripMenuItem.Text = "VB.Net Basic Controls Cont."
        ' 
        ' BasicControlsToolStripMenuItem
        ' 
        BasicControlsToolStripMenuItem.Name = "BasicControlsToolStripMenuItem"
        BasicControlsToolStripMenuItem.Size = New Size(365, 22)
        BasicControlsToolStripMenuItem.Text = "Basic Controls"
        ' 
        ' AppearanceOfFormAndToolStripMenuItem
        ' 
        AppearanceOfFormAndToolStripMenuItem.Name = "AppearanceOfFormAndToolStripMenuItem"
        AppearanceOfFormAndToolStripMenuItem.Size = New Size(365, 22)
        AppearanceOfFormAndToolStripMenuItem.Text = "Appearance of Form and Properties of Form Object "
        ' 
        ' SettingTheTabIndexPropertiesToolStripMenuItem
        ' 
        SettingTheTabIndexPropertiesToolStripMenuItem.Name = "SettingTheTabIndexPropertiesToolStripMenuItem"
        SettingTheTabIndexPropertiesToolStripMenuItem.Size = New Size(365, 22)
        SettingTheTabIndexPropertiesToolStripMenuItem.Text = "Setting the Tab Index Property"
        ' 
        ' AnchoringAndDockingToolStripMenuItem
        ' 
        AnchoringAndDockingToolStripMenuItem.Name = "AnchoringAndDockingToolStripMenuItem"
        AnchoringAndDockingToolStripMenuItem.Size = New Size(365, 22)
        AnchoringAndDockingToolStripMenuItem.Text = "Anchoring and Docking"
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(365, 22)
        BackToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(36, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(99, 131)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(924, 437)
        RichTextBox1.TabIndex = 11
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Form16
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form16"
        Text = "Plannig Application and Designing Interfaces"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FormPropertiesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VBNetBasicControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VBNetBasicControlsContToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BasicControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AppearanceOfFormAndToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingTheTabIndexPropertiesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AnchoringAndDockingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
End Class
