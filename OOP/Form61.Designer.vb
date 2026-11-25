<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form61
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form61))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        Label2 = New Label()
        RichTextBox2 = New RichTextBox()
        MenuStrip1 = New MenuStrip()
        PrintingAndNETFrameworkMethodToolStripMenuItem = New ToolStripMenuItem()
        OptionCompareToolStripMenuItem = New ToolStripMenuItem()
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
        RichTextBox1.Font = New Font("Bahnschrift Condensed", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(829, 162)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(252, 228)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(850, 37)
        Label1.Name = "Label1"
        Label1.Size = New Size(189, 47)
        Label1.TabIndex = 2
        Label1.Text = "PRINTING"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(154, 37)
        Label2.Name = "Label2"
        Label2.Size = New Size(499, 47)
        Label2.TabIndex = 3
        Label2.Text = ".NET FRAMEWORK METHOD"
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(52, 162)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(761, 350)
        RichTextBox2.TabIndex = 4
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {PrintingAndNETFrameworkMethodToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 5
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' PrintingAndNETFrameworkMethodToolStripMenuItem
        ' 
        PrintingAndNETFrameworkMethodToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {OptionCompareToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        PrintingAndNETFrameworkMethodToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        PrintingAndNETFrameworkMethodToolStripMenuItem.Name = "PrintingAndNETFrameworkMethodToolStripMenuItem"
        PrintingAndNETFrameworkMethodToolStripMenuItem.Size = New Size(228, 20)
        PrintingAndNETFrameworkMethodToolStripMenuItem.Text = "Printing and .NET Framework Method"
        ' 
        ' OptionCompareToolStripMenuItem
        ' 
        OptionCompareToolStripMenuItem.Name = "OptionCompareToolStripMenuItem"
        OptionCompareToolStripMenuItem.Size = New Size(180, 22)
        OptionCompareToolStripMenuItem.Text = "Option Compare"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(180, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form61
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox2)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form61"
        Text = "Working with .NET Framework and MDI"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents PrintingAndNETFrameworkMethodToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OptionCompareToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
