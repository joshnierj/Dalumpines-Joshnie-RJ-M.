<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form41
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form41))
        Label1 = New Label()
        Label3 = New Label()
        PictureBox3 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        MenuStrip1 = New MenuStrip()
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem = New ToolStripMenuItem()
        DecisionStatementToolStripMenuItem = New ToolStripMenuItem()
        RelationOperatorsToolStripMenuItem = New ToolStripMenuItem()
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem = New ToolStripMenuItem()
        IfThenElseToolStripMenuItem = New ToolStripMenuItem()
        CaseStatementToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem = New ToolStripMenuItem()
        ComparingTestingAndWorkingWithStringsToolStripMenuItem = New ToolStripMenuItem()
        StringsToLowerCaseAndUpperCaseToolStripMenuItem = New ToolStripMenuItem()
        StringsNumericFunctionAndLengthToolStripMenuItem = New ToolStripMenuItem()
        StringsTrimmingSpacesToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem1 = New ToolStripMenuItem()
        RichTextBox3 = New RichTextBox()
        Label2 = New Label()
        Button1 = New Button()
        Label4 = New Label()
        Label5 = New Label()
        RichTextBox4 = New RichTextBox()
        Button2 = New Button()
        RichTextBox5 = New RichTextBox()
        Label6 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(171, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(191, 47)
        Label1.TabIndex = 0
        Label1.Text = "FOR LOOP"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(645, 38)
        Label3.Name = "Label3"
        Label3.Size = New Size(256, 47)
        Label3.TabIndex = 2
        Label3.Text = "NESTED LOOP"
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
        RichTextBox1.Location = New Point(98, 113)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(338, 288)
        RichTextBox1.TabIndex = 7
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(526, 121)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(484, 280)
        RichTextBox2.TabIndex = 8
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {LoopingStatementForLoopAndNestedLoopToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 9
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' LoopingStatementForLoopAndNestedLoopToolStripMenuItem
        ' 
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DecisionStatementToolStripMenuItem, RelationOperatorsToolStripMenuItem, RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem, IfThenElseToolStripMenuItem, CaseStatementToolStripMenuItem, VisualBasicLogicOperatorsANDOperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem, VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem, ComparingTestingAndWorkingWithStringsToolStripMenuItem, StringsToLowerCaseAndUpperCaseToolStripMenuItem, StringsNumericFunctionAndLengthToolStripMenuItem, StringsTrimmingSpacesToolStripMenuItem, LoopingStatementToolStripMenuItem, ReturnToHomeToolStripMenuItem, ReturnToHomeToolStripMenuItem1})
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Name = "LoopingStatementForLoopAndNestedLoopToolStripMenuItem"
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Size = New Size(284, 20)
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Text = "Looping Statement (For Loop and Nested Loop)"
        ' 
        ' DecisionStatementToolStripMenuItem
        ' 
        DecisionStatementToolStripMenuItem.Name = "DecisionStatementToolStripMenuItem"
        DecisionStatementToolStripMenuItem.Size = New Size(618, 22)
        DecisionStatementToolStripMenuItem.Text = "Decision Statement"
        ' 
        ' RelationOperatorsToolStripMenuItem
        ' 
        RelationOperatorsToolStripMenuItem.Name = "RelationOperatorsToolStripMenuItem"
        RelationOperatorsToolStripMenuItem.Size = New Size(618, 22)
        RelationOperatorsToolStripMenuItem.Text = "Relation Operators"
        ' 
        ' RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem
        ' 
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Name = "RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem"
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Size = New Size(618, 22)
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Text = "Relation Operators with Math Operators and Function Calls with Relation Operators"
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
        ' VisualBasicLogicOperatorsANDOperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsANDOperatorToolStripMenuItem"
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Size = New Size(618, 22)
        VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (AND Operator)"
        ' 
        ' VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem
        ' 
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Name = "VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem"
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Size = New Size(618, 22)
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (ShortCircuitEvaluation With AndAlso, OR Operator)"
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
        ' ComparingTestingAndWorkingWithStringsToolStripMenuItem
        ' 
        ComparingTestingAndWorkingWithStringsToolStripMenuItem.Name = "ComparingTestingAndWorkingWithStringsToolStripMenuItem"
        ComparingTestingAndWorkingWithStringsToolStripMenuItem.Size = New Size(618, 22)
        ComparingTestingAndWorkingWithStringsToolStripMenuItem.Text = "Comparing, Testing, and Working with Strings"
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
        ' RichTextBox3
        ' 
        RichTextBox3.BackColor = SystemColors.ButtonHighlight
        RichTextBox3.BorderStyle = BorderStyle.None
        RichTextBox3.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox3.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox3.Location = New Point(271, 474)
        RichTextBox3.Name = "RichTextBox3"
        RichTextBox3.Size = New Size(85, 16)
        RichTextBox3.TabIndex = 10
        RichTextBox3.Text = ""
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = SystemColors.ButtonHighlight
        Label2.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ActiveCaptionText
        Label2.Location = New Point(199, 513)
        Label2.Name = "Label2"
        Label2.Size = New Size(157, 30)
        Label2.TabIndex = 11
        Label2.Text = "                        "
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ButtonHighlight
        Button1.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(362, 468)
        Button1.Name = "Button1"
        Button1.Size = New Size(62, 28)
        Button1.TabIndex = 12
        Button1.Text = "Enter"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label4.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label4.Location = New Point(111, 474)
        Label4.Name = "Label4"
        Label4.Size = New Size(143, 16)
        Label4.TabIndex = 13
        Label4.Text = "Enter Random Number "
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label5.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label5.Location = New Point(665, 434)
        Label5.Name = "Label5"
        Label5.Size = New Size(219, 22)
        Label5.TabIndex = 14
        Label5.Text = "NESTED LOOP SHAPE"
        ' 
        ' RichTextBox4
        ' 
        RichTextBox4.BackColor = SystemColors.ButtonHighlight
        RichTextBox4.BorderStyle = BorderStyle.None
        RichTextBox4.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox4.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox4.Location = New Point(597, 474)
        RichTextBox4.Name = "RichTextBox4"
        RichTextBox4.Size = New Size(53, 22)
        RichTextBox4.TabIndex = 15
        RichTextBox4.Text = ""
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.ButtonHighlight
        Button2.Font = New Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(665, 468)
        Button2.Name = "Button2"
        Button2.Size = New Size(72, 28)
        Button2.TabIndex = 17
        Button2.Text = "Enter"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' RichTextBox5
        ' 
        RichTextBox5.BackColor = SystemColors.ButtonHighlight
        RichTextBox5.BorderStyle = BorderStyle.None
        RichTextBox5.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox5.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox5.Location = New Point(743, 468)
        RichTextBox5.Name = "RichTextBox5"
        RichTextBox5.Size = New Size(180, 106)
        RichTextBox5.TabIndex = 18
        RichTextBox5.Text = ""
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label6.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label6.Location = New Point(217, 432)
        Label6.Name = "Label6"
        Label6.Size = New Size(119, 24)
        Label6.TabIndex = 19
        Label6.Text = "FOR LOOP"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.Control
        PictureBox1.Location = New Point(98, 421)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(338, 170)
        PictureBox1.TabIndex = 20
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = SystemColors.Control
        PictureBox2.Location = New Point(567, 421)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(388, 170)
        PictureBox2.TabIndex = 21
        PictureBox2.TabStop = False
        ' 
        ' Form41
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox5)
        Controls.Add(Label5)
        Controls.Add(RichTextBox4)
        Controls.Add(Button2)
        Controls.Add(PictureBox2)
        Controls.Add(Label2)
        Controls.Add(Button1)
        Controls.Add(RichTextBox3)
        Controls.Add(Label4)
        Controls.Add(Label6)
        Controls.Add(PictureBox1)
        Controls.Add(RichTextBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox3)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form41"
        Text = "Coding Variable Names Constants and Calculations"
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents LoopingStatementForLoopAndNestedLoopToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DecisionStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IfThenElseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CaseStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsANDOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ComparingTestingAndWorkingWithStringsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsToLowerCaseAndUpperCaseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsNumericFunctionAndLengthToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsTrimmingSpacesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RichTextBox3 As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents RichTextBox4 As RichTextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents RichTextBox5 As RichTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents ReturnToHomeToolStripMenuItem1 As ToolStripMenuItem
End Class
