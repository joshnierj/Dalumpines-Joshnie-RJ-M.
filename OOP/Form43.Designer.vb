<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form43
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form43))
        MenuStrip1 = New MenuStrip()
        ArrayToolStripMenuItem = New ToolStripMenuItem()
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem = New ToolStripMenuItem()
        FunctionsToolStripMenuItem = New ToolStripMenuItem()
        ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        RichTextBox2 = New RichTextBox()
        PictureBox1 = New PictureBox()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {ArrayToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ArrayToolStripMenuItem
        ' 
        ArrayToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {OneDimensionAndTwoDimensionalArrayToolStripMenuItem, FunctionsToolStripMenuItem, ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        ArrayToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ArrayToolStripMenuItem.Name = "ArrayToolStripMenuItem"
        ArrayToolStripMenuItem.Size = New Size(50, 20)
        ArrayToolStripMenuItem.Text = "Array"
        ' 
        ' OneDimensionAndTwoDimensionalArrayToolStripMenuItem
        ' 
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Name = "OneDimensionAndTwoDimensionalArrayToolStripMenuItem"
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Size = New Size(652, 22)
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Text = "One Dimension and Two Dimensional Array"
        ' 
        ' FunctionsToolStripMenuItem
        ' 
        FunctionsToolStripMenuItem.Name = "FunctionsToolStripMenuItem"
        FunctionsToolStripMenuItem.Size = New Size(652, 22)
        FunctionsToolStripMenuItem.Text = "Functions"
        ' 
        ' ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem
        ' 
        ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem.Name = "ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem"
        ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem.Size = New Size(652, 22)
        ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem.Text = "Return Values, Procedures and Functions That Work with Arrays and Returning an Array from Function"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(652, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(96, 137)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(475, 430)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(508, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(134, 47)
        Label1.TabIndex = 3
        Label1.Text = "ARRAY"
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Bahnschrift Condensed", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(660, 225)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(327, 222)
        RichTextBox2.TabIndex = 4
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' Form43
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox2)
        Controls.Add(Label1)
        Controls.Add(RichTextBox1)
        Controls.Add(MenuStrip1)
        Controls.Add(PictureBox1)
        MainMenuStrip = MenuStrip1
        Name = "Form43"
        Text = "Array"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents ArrayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents OneDimensionAndTwoDimensionalArrayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FunctionsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents PictureBox1 As PictureBox
End Class
