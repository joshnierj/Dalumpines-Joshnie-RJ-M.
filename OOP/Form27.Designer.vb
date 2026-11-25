<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form27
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form27))
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        MenuStrip1 = New MenuStrip()
        DecisionStatementToolStripMenuItem = New ToolStripMenuItem()
        RelationOperatorsToolStripMenuItem = New ToolStripMenuItem()
        RelationOpeToolStripMenuItem = New ToolStripMenuItem()
        IfThenElseToolStripMenuItem = New ToolStripMenuItem()
        CaseStatementToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem = New ToolStripMenuItem()
        CompareTestingAndWorkingWithStringsToolStripMenuItem = New ToolStripMenuItem()
        StringsToLowerCaseAndUpperCaseToolStripMenuItem = New ToolStripMenuItem()
        StringsNumericFunctionAndLengthToolStripMenuItem = New ToolStripMenuItem()
        StringsTrimmingSpacesToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem1 = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(357, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(398, 47)
        Label1.TabIndex = 0
        Label1.Text = "DECISION STATEMENT"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(80, 138)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.ReadOnly = True
        RichTextBox1.Size = New Size(445, 419)
        RichTextBox1.TabIndex = 6
        RichTextBox1.TabStop = False
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Bahnschrift Condensed", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(566, 138)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(498, 450)
        RichTextBox2.TabIndex = 7
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {DecisionStatementToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 8
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' DecisionStatementToolStripMenuItem
        ' 
        DecisionStatementToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {RelationOperatorsToolStripMenuItem, RelationOpeToolStripMenuItem, IfThenElseToolStripMenuItem, CaseStatementToolStripMenuItem, VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem, VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem, VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem, VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem, CompareTestingAndWorkingWithStringsToolStripMenuItem, StringsToLowerCaseAndUpperCaseToolStripMenuItem, StringsNumericFunctionAndLengthToolStripMenuItem, StringsTrimmingSpacesToolStripMenuItem, LoopingStatementToolStripMenuItem, LoopingStatementForLoopAndNestedLoopToolStripMenuItem, ReturnToHomeToolStripMenuItem, ReturnToHomeToolStripMenuItem1})
        DecisionStatementToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DecisionStatementToolStripMenuItem.Name = "DecisionStatementToolStripMenuItem"
        DecisionStatementToolStripMenuItem.Size = New Size(130, 20)
        DecisionStatementToolStripMenuItem.Text = "Decision Statement"
        ' 
        ' RelationOperatorsToolStripMenuItem
        ' 
        RelationOperatorsToolStripMenuItem.Name = "RelationOperatorsToolStripMenuItem"
        RelationOperatorsToolStripMenuItem.Size = New Size(618, 22)
        RelationOperatorsToolStripMenuItem.Text = "Relation Operators"
        ' 
        ' RelationOpeToolStripMenuItem
        ' 
        RelationOpeToolStripMenuItem.Name = "RelationOpeToolStripMenuItem"
        RelationOpeToolStripMenuItem.Size = New Size(618, 22)
        RelationOpeToolStripMenuItem.Text = "Relation Operators with Math Operators and Function Calls with Relation Operators"
        ' 
        ' IfThenElseToolStripMenuItem
        ' 
        IfThenElseToolStripMenuItem.Name = "IfThenElseToolStripMenuItem"
        IfThenElseToolStripMenuItem.Size = New Size(618, 22)
        IfThenElseToolStripMenuItem.Text = "If then Else"
        ' 
        ' CaseStatementToolStripMenuItem
        ' 
        CaseStatementToolStripMenuItem.Name = "CaseStatementToolStripMenuItem"
        CaseStatementToolStripMenuItem.Size = New Size(618, 22)
        CaseStatementToolStripMenuItem.Text = "Case Statement"
        ' 
        ' VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem.Name = "VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem"
        VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem.Size = New Size(618, 22)
        VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem.Text = "Visual Basic Logic Operators (AND Operator)"
        ' 
        ' VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem.Name = "VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem"
        VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem.Size = New Size(618, 22)
        VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem.Text = "Visual Basic Logic Operators (ShortCircuitEvaluation With AndAlso, OR Operator)"
        ' 
        ' VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem"
        VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem.Size = New Size(618, 22)
        VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (ShortCicrcuitEvaluation With AndOr, XOR Operator, NOT Operator)"
        ' 
        ' VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem"
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Size = New Size(618, 22)
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (Precedence of Logic Operator)"
        ' 
        ' CompareTestingAndWorkingWithStringsToolStripMenuItem
        ' 
        CompareTestingAndWorkingWithStringsToolStripMenuItem.Name = "CompareTestingAndWorkingWithStringsToolStripMenuItem"
        CompareTestingAndWorkingWithStringsToolStripMenuItem.Size = New Size(618, 22)
        CompareTestingAndWorkingWithStringsToolStripMenuItem.Text = "Compare, Testing and Working with Strings"
        ' 
        ' StringsToLowerCaseAndUpperCaseToolStripMenuItem
        ' 
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Name = "StringsToLowerCaseAndUpperCaseToolStripMenuItem"
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Size = New Size(618, 22)
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Text = "Strings (To LowerCase and UpperCase)"
        ' 
        ' StringsNumericFunctionAndLengthToolStripMenuItem
        ' 
        StringsNumericFunctionAndLengthToolStripMenuItem.Name = "StringsNumericFunctionAndLengthToolStripMenuItem"
        StringsNumericFunctionAndLengthToolStripMenuItem.Size = New Size(618, 22)
        StringsNumericFunctionAndLengthToolStripMenuItem.Text = "Strings (Numeric Function and Length)"
        ' 
        ' StringsTrimmingSpacesToolStripMenuItem
        ' 
        StringsTrimmingSpacesToolStripMenuItem.Name = "StringsTrimmingSpacesToolStripMenuItem"
        StringsTrimmingSpacesToolStripMenuItem.Size = New Size(618, 22)
        StringsTrimmingSpacesToolStripMenuItem.Text = "Strings (Trimming Spaces)"
        ' 
        ' LoopingStatementToolStripMenuItem
        ' 
        LoopingStatementToolStripMenuItem.Name = "LoopingStatementToolStripMenuItem"
        LoopingStatementToolStripMenuItem.Size = New Size(618, 22)
        LoopingStatementToolStripMenuItem.Text = "Looping Statement"
        ' 
        ' LoopingStatementForLoopAndNestedLoopToolStripMenuItem
        ' 
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Name = "LoopingStatementForLoopAndNestedLoopToolStripMenuItem"
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Size = New Size(618, 22)
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Text = "Looping Statement (For Loop and Nested Loop)"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(618, 22)
        ReturnToHomeToolStripMenuItem.Text = "Date and Time Function"
        ' 
        ' ReturnToHomeToolStripMenuItem1
        ' 
        ReturnToHomeToolStripMenuItem1.Name = "ReturnToHomeToolStripMenuItem1"
        ReturnToHomeToolStripMenuItem1.Size = New Size(618, 22)
        ReturnToHomeToolStripMenuItem1.Text = "Return to Home"
        ' 
        ' Form27
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form27"
        Text = "Coding Variable Names Constants and Calculations"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents DecisionStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOpeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IfThenElseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CaseStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCircuitEvalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CompareTestingAndWorkingWithStringsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsToLowerCaseAndUpperCaseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsNumericFunctionAndLengthToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsTrimmingSpacesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementForLoopAndNestedLoopToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem1 As ToolStripMenuItem
End Class
