<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form12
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form12))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        VBNetBasicControlsToolStripMenuItem = New ToolStripMenuItem()
        VBNetBasicControlsContToolStripMenuItem = New ToolStripMenuItem()
        BasicControlsToolStripMenuItem = New ToolStripMenuItem()
        AppearanceOfFormToolStripMenuItem = New ToolStripMenuItem()
        FormObjectToolStripMenuItem = New ToolStripMenuItem()
        SettingTheTabIndexPropertyToolStripMenuItem = New ToolStripMenuItem()
        AnchoringAndDockingToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox2 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        PictureBox1 = New PictureBox()
        Label2 = New Label()
        MenuStrip1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(350, 37)
        Label1.Name = "Label1"
        Label1.Size = New Size(448, 47)
        Label1.TabIndex = 0
        Label1.Text = "VB.NET BASIC CONTROLS"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {VBNetBasicControlsToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' VBNetBasicControlsToolStripMenuItem
        ' 
        VBNetBasicControlsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {VBNetBasicControlsContToolStripMenuItem, BasicControlsToolStripMenuItem, AppearanceOfFormToolStripMenuItem, FormObjectToolStripMenuItem, SettingTheTabIndexPropertyToolStripMenuItem, AnchoringAndDockingToolStripMenuItem, BackToHomeToolStripMenuItem})
        VBNetBasicControlsToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        VBNetBasicControlsToolStripMenuItem.Name = "VBNetBasicControlsToolStripMenuItem"
        VBNetBasicControlsToolStripMenuItem.Size = New Size(143, 20)
        VBNetBasicControlsToolStripMenuItem.Text = "VB.Net Basic Controls"
        ' 
        ' VBNetBasicControlsContToolStripMenuItem
        ' 
        VBNetBasicControlsContToolStripMenuItem.Name = "VBNetBasicControlsContToolStripMenuItem"
        VBNetBasicControlsContToolStripMenuItem.Size = New Size(362, 22)
        VBNetBasicControlsContToolStripMenuItem.Text = "VB.Net Basic Controls Cont."
        ' 
        ' BasicControlsToolStripMenuItem
        ' 
        BasicControlsToolStripMenuItem.Name = "BasicControlsToolStripMenuItem"
        BasicControlsToolStripMenuItem.Size = New Size(362, 22)
        BasicControlsToolStripMenuItem.Text = "Basic Controls"
        ' 
        ' AppearanceOfFormToolStripMenuItem
        ' 
        AppearanceOfFormToolStripMenuItem.Name = "AppearanceOfFormToolStripMenuItem"
        AppearanceOfFormToolStripMenuItem.Size = New Size(362, 22)
        AppearanceOfFormToolStripMenuItem.Text = "Appearance of Form and Properties of Form Object"
        ' 
        ' FormObjectToolStripMenuItem
        ' 
        FormObjectToolStripMenuItem.Name = "FormObjectToolStripMenuItem"
        FormObjectToolStripMenuItem.Size = New Size(362, 22)
        FormObjectToolStripMenuItem.Text = "Form Properties"
        ' 
        ' SettingTheTabIndexPropertyToolStripMenuItem
        ' 
        SettingTheTabIndexPropertyToolStripMenuItem.Name = "SettingTheTabIndexPropertyToolStripMenuItem"
        SettingTheTabIndexPropertyToolStripMenuItem.Size = New Size(362, 22)
        SettingTheTabIndexPropertyToolStripMenuItem.Text = "Setting the Tab Index Property"
        ' 
        ' AnchoringAndDockingToolStripMenuItem
        ' 
        AnchoringAndDockingToolStripMenuItem.Name = "AnchoringAndDockingToolStripMenuItem"
        AnchoringAndDockingToolStripMenuItem.Size = New Size(362, 22)
        AnchoringAndDockingToolStripMenuItem.Text = "Anchoring and Docking"
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(362, 22)
        BackToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' PictureBox2
        ' 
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
        RichTextBox1.Location = New Point(105, 150)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(436, 408)
        RichTextBox1.TabIndex = 9
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(634, 243)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(390, 217)
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(650, 192)
        Label2.Name = "Label2"
        Label2.Size = New Size(354, 30)
        Label2.TabIndex = 11
        Label2.Text = "EXAMPLE OF CONTROL METHODS"
        ' 
        ' Form12
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label2)
        Controls.Add(PictureBox1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox2)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form12"
        Text = "Planning Application and Designing Interfaces"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents VBNetBasicControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VBNetBasicControlsContToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BasicControlsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AppearanceOfFormToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FormObjectToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingTheTabIndexPropertyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AnchoringAndDockingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
End Class
