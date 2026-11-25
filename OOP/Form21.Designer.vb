<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form21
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form21))
        Label1 = New Label()
        Label3 = New Label()
        MenuStrip1 = New MenuStrip()
        NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem = New ToolStripMenuItem()
        HandlingDataAndTypesOfDataToolStripMenuItem = New ToolStripMenuItem()
        DeclaringConstantToolStripMenuItem = New ToolStripMenuItem()
        ScopeOfVariablesAndConstantToolStripMenuItem = New ToolStripMenuItem()
        ConvertingOutputDataTypesToolStripMenuItem = New ToolStripMenuItem()
        ArithmeticOperationToolStripMenuItem = New ToolStripMenuItem()
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        RichTextBox2 = New RichTextBox()
        MenuStrip1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(114, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(322, 64)
        Label1.TabIndex = 0
        Label1.Text = "NAMING RULES FOR " & vbCrLf & "VARIABLE AND CONSTANT" & vbCrLf
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label3.Location = New Point(651, 32)
        Label3.Name = "Label3"
        Label3.Size = New Size(392, 47)
        Label3.TabIndex = 2
        Label3.Text = "DECLARING VARIABLE"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 5
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem
        ' 
        NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {HandlingDataAndTypesOfDataToolStripMenuItem, DeclaringConstantToolStripMenuItem, ScopeOfVariablesAndConstantToolStripMenuItem, ConvertingOutputDataTypesToolStripMenuItem, ArithmeticOperationToolStripMenuItem, OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem, BackToHomeToolStripMenuItem})
        NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem.Name = "NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem"
        NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem.Size = New Size(387, 20)
        NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem.Text = "Naming Rules for Variable and Constants and Declaring Variables"
        ' 
        ' HandlingDataAndTypesOfDataToolStripMenuItem
        ' 
        HandlingDataAndTypesOfDataToolStripMenuItem.Name = "HandlingDataAndTypesOfDataToolStripMenuItem"
        HandlingDataAndTypesOfDataToolStripMenuItem.Size = New Size(429, 22)
        HandlingDataAndTypesOfDataToolStripMenuItem.Text = "Handling Data and Types of Data"
        ' 
        ' DeclaringConstantToolStripMenuItem
        ' 
        DeclaringConstantToolStripMenuItem.Name = "DeclaringConstantToolStripMenuItem"
        DeclaringConstantToolStripMenuItem.Size = New Size(429, 22)
        DeclaringConstantToolStripMenuItem.Text = "Declaring Constant "
        ' 
        ' ScopeOfVariablesAndConstantToolStripMenuItem
        ' 
        ScopeOfVariablesAndConstantToolStripMenuItem.Name = "ScopeOfVariablesAndConstantToolStripMenuItem"
        ScopeOfVariablesAndConstantToolStripMenuItem.Size = New Size(429, 22)
        ScopeOfVariablesAndConstantToolStripMenuItem.Text = "Scope of Variables and Constant"
        ' 
        ' ConvertingOutputDataTypesToolStripMenuItem
        ' 
        ConvertingOutputDataTypesToolStripMenuItem.Name = "ConvertingOutputDataTypesToolStripMenuItem"
        ConvertingOutputDataTypesToolStripMenuItem.Size = New Size(429, 22)
        ConvertingOutputDataTypesToolStripMenuItem.Text = "Converting Output Data Types"
        ' 
        ' ArithmeticOperationToolStripMenuItem
        ' 
        ArithmeticOperationToolStripMenuItem.Name = "ArithmeticOperationToolStripMenuItem"
        ArithmeticOperationToolStripMenuItem.Size = New Size(429, 22)
        ArithmeticOperationToolStripMenuItem.Text = "Arithmetic Operation"
        ' 
        ' OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem
        ' 
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Name = "OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem"
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Size = New Size(429, 22)
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Text = "Order of Precendence and Assignment Operators and Formula"
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(429, 22)
        BackToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 6
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(114, 127)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(472, 400)
        RichTextBox1.TabIndex = 7
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.BackColor = SystemColors.Control
        RichTextBox2.BorderStyle = BorderStyle.None
        RichTextBox2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox2.Location = New Point(651, 127)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(412, 426)
        RichTextBox2.TabIndex = 8
        RichTextBox2.Text = resources.GetString("RichTextBox2.Text")
        ' 
        ' Form21
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(RichTextBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ForeColor = SystemColors.ControlText
        MainMenuStrip = MenuStrip1
        Margin = New Padding(3, 4, 3, 4)
        Name = "Form21"
        Text = "Data Handling"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents NamingRulesForVariableAndConstantsAndDeclaringVariablesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HandlingDataAndTypesOfDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeclaringConstantToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ScopeOfVariablesAndConstantToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConvertingOutputDataTypesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ArithmeticOperationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents RichTextBox2 As RichTextBox
End Class
