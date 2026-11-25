<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form57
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form57))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        Label1 = New Label()
        Label2 = New Label()
        MenuStrip1 = New MenuStrip()
        ErrorsAndFindingAndCorrectingErrorToolStripMenuItem = New ToolStripMenuItem()
        ClassesAndAbstractClassesToolStripMenuItem = New ToolStripMenuItem()
        CreatingClassesToolStripMenuItem = New ToolStripMenuItem()
        ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem = New ToolStripMenuItem()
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
        RichTextBox1.Location = New Point(66, 136)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(476, 430)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(600, 136)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(450, 430)
        RichTextBox2.TabIndex = 2
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(211, 34)
        Label1.Name = "Label1"
        Label1.Size = New Size(142, 45)
        Label1.TabIndex = 3
        Label1.Text = "ERRORS"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(528, 34)
        Label2.Name = "Label2"
        Label2.Size = New Size(557, 45)
        Label2.TabIndex = 4
        Label2.Text = "FINDING AND CORRECTING ERROR"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {ErrorsAndFindingAndCorrectingErrorToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 5
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ErrorsAndFindingAndCorrectingErrorToolStripMenuItem
        ' 
        ErrorsAndFindingAndCorrectingErrorToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ClassesAndAbstractClassesToolStripMenuItem, CreatingClassesToolStripMenuItem, ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        ErrorsAndFindingAndCorrectingErrorToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ErrorsAndFindingAndCorrectingErrorToolStripMenuItem.Name = "ErrorsAndFindingAndCorrectingErrorToolStripMenuItem"
        ErrorsAndFindingAndCorrectingErrorToolStripMenuItem.Size = New Size(241, 20)
        ErrorsAndFindingAndCorrectingErrorToolStripMenuItem.Text = "Errors and Finding and Correcting Error"
        ' 
        ' ClassesAndAbstractClassesToolStripMenuItem
        ' 
        ClassesAndAbstractClassesToolStripMenuItem.Name = "ClassesAndAbstractClassesToolStripMenuItem"
        ClassesAndAbstractClassesToolStripMenuItem.Size = New Size(569, 22)
        ClassesAndAbstractClassesToolStripMenuItem.Text = "Classes and Abstract Classes"
        ' 
        ' CreatingClassesToolStripMenuItem
        ' 
        CreatingClassesToolStripMenuItem.Name = "CreatingClassesToolStripMenuItem"
        CreatingClassesToolStripMenuItem.Size = New Size(569, 22)
        CreatingClassesToolStripMenuItem.Text = "Creating Classes"
        ' 
        ' ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem
        ' 
        ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem.Name = "ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem"
        ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem.Size = New Size(569, 22)
        ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem.Text = "Error Handling - Try, Catch, Finally Statement and Debugging 101: Using Debugging Mode"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(569, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form57
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(RichTextBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form57"
        Text = "Debugging and Tracing"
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
    Friend WithEvents Label2 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ErrorsAndFindingAndCorrectingErrorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClassesAndAbstractClassesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CreatingClassesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
