<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form31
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form31))
        Label1 = New Label()
        PictureBox3 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        MenuStrip1 = New MenuStrip()
        CaseStatementToolStripMenuItem = New ToolStripMenuItem()
        DecisionStatementToolStripMenuItem = New ToolStripMenuItem()
        RelationOperatorsToolStripMenuItem = New ToolStripMenuItem()
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem = New ToolStripMenuItem()
        IfTheElseToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem = New ToolStripMenuItem()
        CompareTestingAndWorkingWithStringsToolStripMenuItem = New ToolStripMenuItem()
        StringsToLowerCaseAndUpperCaseToolStripMenuItem = New ToolStripMenuItem()
        StringsNumericFunctionAndLengthToolStripMenuItem = New ToolStripMenuItem()
        StringsTrimmingSpacesToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem1 = New ToolStripMenuItem()
        Button1 = New Button()
        RichTextBox2 = New RichTextBox()
        RichTextBox3 = New RichTextBox()
        Label3 = New Label()
        RichTextBox4 = New RichTextBox()
        PictureBox1 = New PictureBox()
        Label2 = New Label()
        Label4 = New Label()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(416, 38)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(291, 45)
        Label1.TabIndex = 0
        Label1.Text = "CASE STATEMENT"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox3.Location = New Point(35, 96)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(1060, 516)
        PictureBox3.TabIndex = 6
        PictureBox3.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(59, 134)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(502, 449)
        RichTextBox1.TabIndex = 7
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {CaseStatementToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 8
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' CaseStatementToolStripMenuItem
        ' 
        CaseStatementToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DecisionStatementToolStripMenuItem, RelationOperatorsToolStripMenuItem, RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem, IfTheElseToolStripMenuItem, VisualBasicLogicOperatorsANDOperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem, VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem, CompareTestingAndWorkingWithStringsToolStripMenuItem, StringsToLowerCaseAndUpperCaseToolStripMenuItem, StringsNumericFunctionAndLengthToolStripMenuItem, StringsTrimmingSpacesToolStripMenuItem, LoopingStatementToolStripMenuItem, LoopingStatementForLoopAndNestedLoopToolStripMenuItem, ReturnToHomeToolStripMenuItem, ReturnToHomeToolStripMenuItem1})
        CaseStatementToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CaseStatementToolStripMenuItem.Name = "CaseStatementToolStripMenuItem"
        CaseStatementToolStripMenuItem.Size = New Size(110, 20)
        CaseStatementToolStripMenuItem.Text = "Case Statement"
        ' 
        ' DecisionStatementToolStripMenuItem
        ' 
        DecisionStatementToolStripMenuItem.Name = "DecisionStatementToolStripMenuItem"
        DecisionStatementToolStripMenuItem.Size = New Size(615, 22)
        DecisionStatementToolStripMenuItem.Text = "Decision Statement"
        ' 
        ' RelationOperatorsToolStripMenuItem
        ' 
        RelationOperatorsToolStripMenuItem.Name = "RelationOperatorsToolStripMenuItem"
        RelationOperatorsToolStripMenuItem.Size = New Size(615, 22)
        RelationOperatorsToolStripMenuItem.Text = "Relation Operators"
        ' 
        ' RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem
        ' 
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Name = "RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem"
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Size = New Size(615, 22)
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Text = "Relation Operators with Math Operators and Function Calls with Relation Operators"
        ' 
        ' IfTheElseToolStripMenuItem
        ' 
        IfTheElseToolStripMenuItem.Name = "IfTheElseToolStripMenuItem"
        IfTheElseToolStripMenuItem.Size = New Size(615, 22)
        IfTheElseToolStripMenuItem.Text = "If the Else"
        ' 
        ' VisualBasicLogicOperatorsANDOperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsANDOperatorToolStripMenuItem"
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Size = New Size(615, 22)
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (AND Operator)"
        ' 
        ' VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem"
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Size = New Size(615, 22)
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (ShortCircuitEvaluation With AndAlso, OR Operator)"
        ' 
        ' VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem"
        VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem.Size = New Size(615, 22)
        VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (ShortCircuitEvaluation With OrAlso, XOR Operator, NOT Operator)"
        ' 
        ' VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem"
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Size = New Size(615, 22)
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (Precedence of Logic Operator)"
        ' 
        ' CompareTestingAndWorkingWithStringsToolStripMenuItem
        ' 
        CompareTestingAndWorkingWithStringsToolStripMenuItem.Name = "CompareTestingAndWorkingWithStringsToolStripMenuItem"
        CompareTestingAndWorkingWithStringsToolStripMenuItem.Size = New Size(615, 22)
        CompareTestingAndWorkingWithStringsToolStripMenuItem.Text = "Compare, Testing and Working with Strings"
        ' 
        ' StringsToLowerCaseAndUpperCaseToolStripMenuItem
        ' 
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Name = "StringsToLowerCaseAndUpperCaseToolStripMenuItem"
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Size = New Size(615, 22)
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Text = "Strings (To LowerCase and UpperCase)"
        ' 
        ' StringsNumericFunctionAndLengthToolStripMenuItem
        ' 
        StringsNumericFunctionAndLengthToolStripMenuItem.Name = "StringsNumericFunctionAndLengthToolStripMenuItem"
        StringsNumericFunctionAndLengthToolStripMenuItem.Size = New Size(615, 22)
        StringsNumericFunctionAndLengthToolStripMenuItem.Text = "Strings (Numeric Function and Length)"
        ' 
        ' StringsTrimmingSpacesToolStripMenuItem
        ' 
        StringsTrimmingSpacesToolStripMenuItem.Name = "StringsTrimmingSpacesToolStripMenuItem"
        StringsTrimmingSpacesToolStripMenuItem.Size = New Size(615, 22)
        StringsTrimmingSpacesToolStripMenuItem.Text = "Strings (Trimming Spaces)"
        ' 
        ' LoopingStatementToolStripMenuItem
        ' 
        LoopingStatementToolStripMenuItem.Name = "LoopingStatementToolStripMenuItem"
        LoopingStatementToolStripMenuItem.Size = New Size(615, 22)
        LoopingStatementToolStripMenuItem.Text = "Looping Statement"
        ' 
        ' LoopingStatementForLoopAndNestedLoopToolStripMenuItem
        ' 
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Name = "LoopingStatementForLoopAndNestedLoopToolStripMenuItem"
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Size = New Size(615, 22)
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Text = "Looping Statement (For Loop and Nested Loop)"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(615, 22)
        ReturnToHomeToolStripMenuItem.Text = "Date and Time Function"
        ' 
        ' ReturnToHomeToolStripMenuItem1
        ' 
        ReturnToHomeToolStripMenuItem1.Name = "ReturnToHomeToolStripMenuItem1"
        ReturnToHomeToolStripMenuItem1.Size = New Size(615, 22)
        ReturnToHomeToolStripMenuItem1.Text = "Return to Home"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(93), CByte(173), CByte(226))
        Button1.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ControlText
        Button1.Location = New Point(622, 296)
        Button1.Name = "Button1"
        Button1.Size = New Size(85, 34)
        Button1.TabIndex = 9
        Button1.Text = "Enter"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.ButtonHighlight
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox2.Location = New Point(596, 257)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(137, 24)
        RichTextBox2.TabIndex = 10
        RichTextBox2.Text = ""
        ' 
        ' RichTextBox3
        ' 
        RichTextBox3.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        RichTextBox3.BorderStyle = BorderStyle.FixedSingle
        RichTextBox3.Font = New Font("Bahnschrift Condensed", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RichTextBox3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox3.Location = New Point(848, 210)
        RichTextBox3.Name = "RichTextBox3"
        RichTextBox3.Size = New Size(205, 352)
        RichTextBox3.TabIndex = 12
        RichTextBox3.Text = resources.GetString("RichTextBox3.Text")
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(596, 222)
        Label3.Name = "Label3"
        Label3.Size = New Size(131, 18)
        Label3.TabIndex = 13
        Label3.Text = "Enter random day"
        ' 
        ' RichTextBox4
        ' 
        RichTextBox4.BackColor = SystemColors.ButtonHighlight
        RichTextBox4.BorderStyle = BorderStyle.None
        RichTextBox4.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox4.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox4.Location = New Point(596, 345)
        RichTextBox4.Name = "RichTextBox4"
        RichTextBox4.Size = New Size(233, 90)
        RichTextBox4.TabIndex = 14
        RichTextBox4.Text = ""
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.Control
        PictureBox1.Location = New Point(584, 167)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(485, 426)
        PictureBox1.TabIndex = 15
        PictureBox1.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(584, 130)
        Label2.Name = "Label2"
        Label2.Size = New Size(105, 24)
        Label2.TabIndex = 16
        Label2.Text = "Try this!!!"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label4.Location = New Point(596, 180)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 19)
        Label4.TabIndex = 17
        Label4.Text = "CASE STATEMENT"
        ' 
        ' Form31
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label4)
        Controls.Add(Label2)
        Controls.Add(RichTextBox3)
        Controls.Add(RichTextBox4)
        Controls.Add(Button1)
        Controls.Add(RichTextBox2)
        Controls.Add(Label3)
        Controls.Add(PictureBox1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox3)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MainMenuStrip = MenuStrip1
        Margin = New Padding(4)
        Name = "Form31"
        Text = "Coding Variable Names Constants and Calculations"
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CaseStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DecisionStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IfTheElseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsANDOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CompareTestingAndWorkingWithStringsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsToLowerCaseAndUpperCaseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsNumericFunctionAndLengthToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsTrimmingSpacesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementForLoopAndNestedLoopToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button1 As Button
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents RichTextBox3 As RichTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents RichTextBox4 As RichTextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ReturnToHomeToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
End Class
