<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form46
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form46))
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        RichTextBox1 = New RichTextBox()
        MenuStrip1 = New MenuStrip()
        ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem = New ToolStripMenuItem()
        ArrayToolStripMenuItem = New ToolStripMenuItem()
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem = New ToolStripMenuItem()
        FunctionsToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(31, 99)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(197, 24)
        Label1.Name = "Label1"
        Label1.Size = New Size(807, 64)
        Label1.TabIndex = 1
        Label1.Text = "RETURN VALUES,PROCEDEURES AND FUNCTION THAT WORKS WITH " & vbCrLf & "ARRAYS, AND RETURNING AN FROM AN FUNCTION"
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(269, 115)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(615, 474)
        RichTextBox1.TabIndex = 2
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 3
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem
        ' 
        ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ArrayToolStripMenuItem, OneDimensionAndTwoDimensionalArrayToolStripMenuItem, FunctionsToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem.Name = "ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem"
        ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem.Size = New Size(597, 20)
        ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem.Text = "Return Values, Procedures and Functions That Work with Arrays and Returning an Array from Function"
        ' 
        ' ArrayToolStripMenuItem
        ' 
        ArrayToolStripMenuItem.Name = "ArrayToolStripMenuItem"
        ArrayToolStripMenuItem.Size = New Size(317, 22)
        ArrayToolStripMenuItem.Text = "Array"
        ' 
        ' OneDimensionAndTwoDimensionalArrayToolStripMenuItem
        ' 
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Name = "OneDimensionAndTwoDimensionalArrayToolStripMenuItem"
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Size = New Size(317, 22)
        OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Text = "One Dimension and Two Dimensional Array"
        ' 
        ' FunctionsToolStripMenuItem
        ' 
        FunctionsToolStripMenuItem.Name = "FunctionsToolStripMenuItem"
        FunctionsToolStripMenuItem.Size = New Size(317, 22)
        FunctionsToolStripMenuItem.Text = "Functions"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(317, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form46
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox1)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form46"
        Text = "Array"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ArrayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OneDimensionAndTwoDimensionalArrayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FunctionsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
