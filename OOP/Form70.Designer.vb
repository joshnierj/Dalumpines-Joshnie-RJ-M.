<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form70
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form70))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        NullValueToolStripMenuItem = New ToolStripMenuItem()
        UsingBusinessObjectsToolStripMenuItem = New ToolStripMenuItem()
        DataSetsToolStripMenuItem = New ToolStripMenuItem()
        DataRowToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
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
        RichTextBox1.Location = New Point(108, 188)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(942, 241)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(444, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(226, 47)
        Label1.TabIndex = 2
        Label1.Text = "NULL VALUE"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {NullValueToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 3
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' NullValueToolStripMenuItem
        ' 
        NullValueToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {UsingBusinessObjectsToolStripMenuItem, DataSetsToolStripMenuItem, DataRowToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        NullValueToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        NullValueToolStripMenuItem.Name = "NullValueToolStripMenuItem"
        NullValueToolStripMenuItem.Size = New Size(74, 20)
        NullValueToolStripMenuItem.Text = "Null Value"
        ' 
        ' UsingBusinessObjectsToolStripMenuItem
        ' 
        UsingBusinessObjectsToolStripMenuItem.Name = "UsingBusinessObjectsToolStripMenuItem"
        UsingBusinessObjectsToolStripMenuItem.Size = New Size(209, 22)
        UsingBusinessObjectsToolStripMenuItem.Text = "Using Business Objects"
        ' 
        ' DataSetsToolStripMenuItem
        ' 
        DataSetsToolStripMenuItem.Name = "DataSetsToolStripMenuItem"
        DataSetsToolStripMenuItem.Size = New Size(209, 22)
        DataSetsToolStripMenuItem.Text = "Data Sets"
        ' 
        ' DataRowToolStripMenuItem
        ' 
        DataRowToolStripMenuItem.Name = "DataRowToolStripMenuItem"
        DataRowToolStripMenuItem.Size = New Size(209, 22)
        DataRowToolStripMenuItem.Text = "Data Row"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(209, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form70
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form70"
        Text = "Developing Data Driven Applications"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents NullValueToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UsingBusinessObjectsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataSetsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataRowToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
