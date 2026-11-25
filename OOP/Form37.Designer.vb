<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form37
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form37))
        Label3 = New Label()
        RichTextBox1 = New RichTextBox()
        MenuStrip1 = New MenuStrip()
        StringsToLowerCaseAndUpperCaseToolStripMenuItem = New ToolStripMenuItem()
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
        StringsNumericFunctionAndLengthToolStripMenuItem = New ToolStripMenuItem()
        StringsTrimmingSpacesToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementToolStripMenuItem = New ToolStripMenuItem()
        LoopingStatementForLoopAndNestedLoopToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem1 = New ToolStripMenuItem()
        Button1 = New Button()
        RichTextBox3 = New RichTextBox()
        Label2 = New Label()
        Button2 = New Button()
        RichTextBox4 = New RichTextBox()
        Label6 = New Label()
        PictureBox1 = New PictureBox()
        RichTextBox5 = New RichTextBox()
        RichTextBox6 = New RichTextBox()
        PictureBox2 = New PictureBox()
        Label4 = New Label()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label3.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(352, 29)
        Label3.Name = "Label3"
        Label3.Size = New Size(474, 64)
        Label3.TabIndex = 2
        Label3.Text = "THE TO UPPER AND TO LOWER " & vbCrLf & "METHODS AND TESTING FOR NO INPUT"
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(187, 130)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(400, 455)
        RichTextBox1.TabIndex = 12
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {StringsToLowerCaseAndUpperCaseToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 14
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' StringsToLowerCaseAndUpperCaseToolStripMenuItem
        ' 
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DecisionStatementToolStripMenuItem, RelationOperatorsToolStripMenuItem, RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem, IfThenElseToolStripMenuItem, CaseStatementToolStripMenuItem, VisualBasicLogicOperatorsANDOperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem, VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem, VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem, ComparingTestingAndWorkingWithStringsToolStripMenuItem, StringsNumericFunctionAndLengthToolStripMenuItem, StringsTrimmingSpacesToolStripMenuItem, LoopingStatementToolStripMenuItem, LoopingStatementForLoopAndNestedLoopToolStripMenuItem, ReturnToHomeToolStripMenuItem, ReturnToHomeToolStripMenuItem1})
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Name = "StringsToLowerCaseAndUpperCaseToolStripMenuItem"
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Size = New Size(242, 20)
        StringsToLowerCaseAndUpperCaseToolStripMenuItem.Text = "Strings (To LowerCase and UpperCase)"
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
        ' Button1
        ' 
        Button1.BackColor = Color.White
        Button1.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(869, 261)
        Button1.Name = "Button1"
        Button1.Size = New Size(85, 33)
        Button1.TabIndex = 16
        Button1.Text = "Enter"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' RichTextBox3
        ' 
        RichTextBox3.BackColor = SystemColors.ButtonHighlight
        RichTextBox3.BorderStyle = BorderStyle.None
        RichTextBox3.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox3.Location = New Point(682, 261)
        RichTextBox3.Name = "RichTextBox3"
        RichTextBox3.Size = New Size(181, 30)
        RichTextBox3.TabIndex = 18
        RichTextBox3.Text = ""
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label2.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(682, 372)
        Label2.Name = "Label2"
        Label2.Size = New Size(96, 30)
        Label2.TabIndex = 19
        Label2.Text = "ToUpper"
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.White
        Button2.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(869, 418)
        Button2.Name = "Button2"
        Button2.Size = New Size(85, 33)
        Button2.TabIndex = 21
        Button2.Text = "Enter"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' RichTextBox4
        ' 
        RichTextBox4.BackColor = SystemColors.ButtonHighlight
        RichTextBox4.BorderStyle = BorderStyle.None
        RichTextBox4.ForeColor = SystemColors.ActiveCaptionText
        RichTextBox4.Location = New Point(682, 418)
        RichTextBox4.Name = "RichTextBox4"
        RichTextBox4.Size = New Size(181, 30)
        RichTextBox4.TabIndex = 22
        RichTextBox4.Text = ""
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Label6.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label6.Location = New Point(683, 211)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 30)
        Label6.TabIndex = 23
        Label6.Text = "ToLower"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.Control
        PictureBox1.Location = New Point(664, 189)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(334, 365)
        PictureBox1.TabIndex = 24
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox5
        ' 
        RichTextBox5.BorderStyle = BorderStyle.None
        RichTextBox5.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RichTextBox5.Location = New Point(682, 310)
        RichTextBox5.Name = "RichTextBox5"
        RichTextBox5.Size = New Size(173, 37)
        RichTextBox5.TabIndex = 25
        RichTextBox5.Text = ""
        ' 
        ' RichTextBox6
        ' 
        RichTextBox6.BorderStyle = BorderStyle.None
        RichTextBox6.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RichTextBox6.Location = New Point(682, 465)
        RichTextBox6.Name = "RichTextBox6"
        RichTextBox6.Size = New Size(173, 37)
        RichTextBox6.TabIndex = 26
        RichTextBox6.Text = ""
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Location = New Point(35, 96)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(1060, 516)
        PictureBox2.TabIndex = 27
        PictureBox2.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label4.Location = New Point(664, 142)
        Label4.Name = "Label4"
        Label4.Size = New Size(105, 24)
        Label4.TabIndex = 28
        Label4.Text = "Try this!!!"
        ' 
        ' Form37
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label4)
        Controls.Add(Button2)
        Controls.Add(RichTextBox6)
        Controls.Add(RichTextBox4)
        Controls.Add(Label2)
        Controls.Add(RichTextBox5)
        Controls.Add(Button1)
        Controls.Add(RichTextBox3)
        Controls.Add(Label6)
        Controls.Add(RichTextBox1)
        Controls.Add(Label3)
        Controls.Add(MenuStrip1)
        Controls.Add(PictureBox1)
        Controls.Add(PictureBox2)
        MainMenuStrip = MenuStrip1
        Name = "Form37"
        Text = "Coding Variable Names Constants and Calculations"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label3 As Label
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents StringsToLowerCaseAndUpperCaseToolStripMenuItem As ToolStripMenuItem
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
    Friend WithEvents StringsNumericFunctionAndLengthToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StringsTrimmingSpacesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoopingStatementForLoopAndNestedLoopToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button1 As Button
    Friend WithEvents RichTextBox3 As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents RichTextBox4 As RichTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox5 As RichTextBox
    Friend WithEvents RichTextBox6 As RichTextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ReturnToHomeToolStripMenuItem1 As ToolStripMenuItem
End Class
