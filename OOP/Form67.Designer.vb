<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form67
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form67))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        Label2 = New Label()
        PictureBox3 = New PictureBox()
        Label3 = New Label()
        MenuStrip1 = New MenuStrip()
        UsingBusinessObjectsToolStripMenuItem = New ToolStripMenuItem()
        DataSetsToolStripMenuItem = New ToolStripMenuItem()
        DataRowToolStripMenuItem = New ToolStripMenuItem()
        NullValueToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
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
        RichTextBox1.Location = New Point(213, 118)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(734, 101)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(52, 256)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(493, 319)
        PictureBox2.TabIndex = 2
        PictureBox2.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(52, 235)
        Label1.Name = "Label1"
        Label1.Size = New Size(111, 18)
        Label1.TabIndex = 3
        Label1.Text = "APPROACH 1"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(567, 235)
        Label2.Name = "Label2"
        Label2.Size = New Size(111, 18)
        Label2.TabIndex = 4
        Label2.Text = "APPROACH 2"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackgroundImage = CType(resources.GetObject("PictureBox3.BackgroundImage"), Image)
        PictureBox3.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox3.Location = New Point(567, 256)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(505, 319)
        PictureBox3.TabIndex = 5
        PictureBox3.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(361, 35)
        Label3.Name = "Label3"
        Label3.Size = New Size(461, 47)
        Label3.TabIndex = 6
        Label3.Text = "USING BUSINESS OBJECTS"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {UsingBusinessObjectsToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 7
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' UsingBusinessObjectsToolStripMenuItem
        ' 
        UsingBusinessObjectsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DataSetsToolStripMenuItem, DataRowToolStripMenuItem, NullValueToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        UsingBusinessObjectsToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UsingBusinessObjectsToolStripMenuItem.Name = "UsingBusinessObjectsToolStripMenuItem"
        UsingBusinessObjectsToolStripMenuItem.Size = New Size(154, 20)
        UsingBusinessObjectsToolStripMenuItem.Text = "Using Business Objects"
        ' 
        ' DataSetsToolStripMenuItem
        ' 
        DataSetsToolStripMenuItem.Name = "DataSetsToolStripMenuItem"
        DataSetsToolStripMenuItem.Size = New Size(162, 22)
        DataSetsToolStripMenuItem.Text = "Data Sets"
        ' 
        ' DataRowToolStripMenuItem
        ' 
        DataRowToolStripMenuItem.Name = "DataRowToolStripMenuItem"
        DataRowToolStripMenuItem.Size = New Size(162, 22)
        DataRowToolStripMenuItem.Text = "Data Row"
        ' 
        ' NullValueToolStripMenuItem
        ' 
        NullValueToolStripMenuItem.Name = "NullValueToolStripMenuItem"
        NullValueToolStripMenuItem.Size = New Size(162, 22)
        NullValueToolStripMenuItem.Text = "Null Value"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(162, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form67
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label3)
        Controls.Add(PictureBox3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form67"
        Text = "Developing Data Driven Applications"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents UsingBusinessObjectsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataSetsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataRowToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NullValueToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
