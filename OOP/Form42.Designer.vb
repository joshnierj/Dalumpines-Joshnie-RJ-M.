<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form42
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form42))
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        Button1 = New Button()
        PictureBox1 = New PictureBox()
        Label2 = New Label()
        Timer1 = New Timer(components)
        PictureBox2 = New PictureBox()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        MenuStrip1 = New MenuStrip()
        DateAndTimeFunctionToolStripMenuItem = New ToolStripMenuItem()
        DecisionStatementToolStripMenuItem = New ToolStripMenuItem()
        RelationOperatorsToolStripMenuItem = New ToolStripMenuItem()
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem = New ToolStripMenuItem()
        IfTheElseToolStripMenuItem = New ToolStripMenuItem()
        CaseStatementToolStripMenuItem = New ToolStripMenuItem()
        VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem = New ToolStripMenuItem()
        VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem = New ToolStripMenuItem()
        CompareTestingAndWorkingWithStringsToolStripMenuItem = New ToolStripMenuItem()
        StringsToLowerCaseAndUpperCaseToolStripMenuItem = New ToolStripMenuItem()
        StringsNumericFunctionAndLengthToolStripMenuItem = New ToolStripMenuItem()
        StringsTrimmingSpacesToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem1 = New ToolStripMenuItem()
        Label6 = New Label()
        Label7 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(74, 147)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(517, 404)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(661, 365)
        Label1.Name = "Label1"
        Label1.Size = New Size(331, 30)
        Label1.TabIndex = 3
        Label1.Text = "                                                     "
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ButtonHighlight
        Button1.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(782, 324)
        Button1.Name = "Button1"
        Button1.Size = New Size(80, 28)
        Button1.TabIndex = 4
        Button1.Text = "Enter"
        Button1.UseVisualStyleBackColor = False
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
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(709, 456)
        Label2.Name = "Label2"
        Label2.Size = New Size(241, 30)
        Label2.TabIndex = 6
        Label2.Text = "                                      "
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 1000
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = SystemColors.Control
        PictureBox2.Location = New Point(619, 228)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(404, 309)
        PictureBox2.TabIndex = 7
        PictureBox2.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(719, 415)
        Label3.Name = "Label3"
        Label3.Size = New Size(222, 22)
        Label3.TabIndex = 8
        Label3.Text = "Automatic Date and Time" & vbCrLf
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label4.Location = New Point(693, 288)
        Label4.Name = "Label4"
        Label4.Size = New Size(257, 22)
        Label4.TabIndex = 9
        Label4.Text = "Date and Time using a Button"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label5.Location = New Point(619, 172)
        Label5.Name = "Label5"
        Label5.Size = New Size(95, 22)
        Label5.TabIndex = 10
        Label5.Text = "Try this!!!"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {DateAndTimeFunctionToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 11
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' DateAndTimeFunctionToolStripMenuItem
        ' 
        DateAndTimeFunctionToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DecisionStatementToolStripMenuItem, RelationOperatorsToolStripMenuItem, RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem, IfTheElseToolStripMenuItem, CaseStatementToolStripMenuItem, VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem, VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem, CompareTestingAndWorkingWithStringsToolStripMenuItem, StringsToLowerCaseAndUpperCaseToolStripMenuItem, StringsNumericFunctionAndLengthToolStripMenuItem, StringsTrimmingSpacesToolStripMenuItem, LoopingStatementToolStripMenuItem, LoopingStatementForLoopAndNestedLoopToolStripMenuItem, ReturnToHomeToolStripMenuItem1})
        DateAndTimeFunctionToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DateAndTimeFunctionToolStripMenuItem.Name = "DateAndTimeFunctionToolStripMenuItem"
        DateAndTimeFunctionToolStripMenuItem.Size = New Size(151, 20)
        DateAndTimeFunctionToolStripMenuItem.Text = "Date and Time Function"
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
        ' RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem
        ' 
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem.Name = "RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem"
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem.Size = New Size(615, 22)
        RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem.Text = "Relation Operators with Math Operators and Function Calls with Relational Operators"
        ' 
        ' IfTheElseToolStripMenuItem
        ' 
        IfTheElseToolStripMenuItem.Name = "IfTheElseToolStripMenuItem"
        IfTheElseToolStripMenuItem.Size = New Size(615, 22)
        IfTheElseToolStripMenuItem.Text = "If the Else"
        ' 
        ' CaseStatementToolStripMenuItem
        ' 
        CaseStatementToolStripMenuItem.Name = "CaseStatementToolStripMenuItem"
        CaseStatementToolStripMenuItem.Size = New Size(615, 22)
        CaseStatementToolStripMenuItem.Text = "Case Statement"
        ' 
        ' VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem
        ' 
        VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem.Name = "VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem"
        VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem.Size = New Size(615, 22)
        VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem.Text = "Visual Baisc Logic Operators (AND Operator)"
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
        VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem.Text = "Visual Basic Logic Operators (ShortCircuitEvaluation With OrAlso,XOR Operator, NOT Operator) "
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
        ' ReturnToHomeToolStripMenuItem1
        ' 
        ReturnToHomeToolStripMenuItem1.Name = "ReturnToHomeToolStripMenuItem1"
        ReturnToHomeToolStripMenuItem1.Size = New Size(615, 22)
        ReturnToHomeToolStripMenuItem1.Text = "Return to Home"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label6.Location = New Point(326, 36)
        Label6.Name = "Label6"
        Label6.Size = New Size(482, 47)
        Label6.TabIndex = 12
        Label6.Text = "DATE AND TIME FUNCTION"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label7.Location = New Point(696, 245)
        Label7.Name = "Label7"
        Label7.Size = New Size(262, 22)
        Label7.TabIndex = 13
        Label7.Text = "DATE AND TIME FUNCTION"
        ' 
        ' Form42
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        BackgroundImageLayout = ImageLayout.None
        ClientSize = New Size(1120, 624)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Controls.Add(PictureBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form42"
        Text = "Coding Variable Names Constants and Calculations"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents DateAndTimeFunctionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DecisionStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationalOperatorsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IfTheElseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CaseStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBaiscLogicOperatorsANDOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CompareTestingAndWorkingWithStringsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsToLowerCaseAndUpperCaseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsNumericFunctionAndLengthToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsTrimmingSpacesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementForLoopAndNestedLoopToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label6 As Label
    Friend WithEvents ReturnToHomeToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents Label7 As Label
End Class
