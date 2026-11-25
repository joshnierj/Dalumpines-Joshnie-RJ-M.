<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form20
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form20))
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        HandingDataAndTypesOfDataToolStripMenuItem = New ToolStripMenuItem()
        NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem = New ToolStripMenuItem()
        DeclaringConstantToolStripMenuItem = New ToolStripMenuItem()
        ScopeOfVariablesAndConstantToolStripMenuItem = New ToolStripMenuItem()
        ConvertingOutputDataTypesToolStripMenuItem = New ToolStripMenuItem()
        ArithmeticOperationToolStripMenuItem = New ToolStripMenuItem()
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem = New ToolStripMenuItem()
        BackToHomeToolStripMenuItem = New ToolStripMenuItem()
        PictureBox3 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        MenuStrip1.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(424, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(310, 47)
        Label1.TabIndex = 0
        Label1.Text = "HANDLING DATA"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {HandingDataAndTypesOfDataToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 5
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' HandingDataAndTypesOfDataToolStripMenuItem
        ' 
        HandingDataAndTypesOfDataToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem, DeclaringConstantToolStripMenuItem, ScopeOfVariablesAndConstantToolStripMenuItem, ConvertingOutputDataTypesToolStripMenuItem, ArithmeticOperationToolStripMenuItem, OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem, BackToHomeToolStripMenuItem})
        HandingDataAndTypesOfDataToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        HandingDataAndTypesOfDataToolStripMenuItem.Name = "HandingDataAndTypesOfDataToolStripMenuItem"
        HandingDataAndTypesOfDataToolStripMenuItem.Size = New Size(197, 20)
        HandingDataAndTypesOfDataToolStripMenuItem.Text = "Handing Data and Types of Data"
        ' 
        ' NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem
        ' 
        NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem.Name = "NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem"
        NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem.Size = New Size(435, 22)
        NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem.Text = "Naming Rules for Variable and Constant and Declaring Variables"
        ' 
        ' DeclaringConstantToolStripMenuItem
        ' 
        DeclaringConstantToolStripMenuItem.Name = "DeclaringConstantToolStripMenuItem"
        DeclaringConstantToolStripMenuItem.Size = New Size(435, 22)
        DeclaringConstantToolStripMenuItem.Text = "Declaring Constant"
        ' 
        ' ScopeOfVariablesAndConstantToolStripMenuItem
        ' 
        ScopeOfVariablesAndConstantToolStripMenuItem.Name = "ScopeOfVariablesAndConstantToolStripMenuItem"
        ScopeOfVariablesAndConstantToolStripMenuItem.Size = New Size(435, 22)
        ScopeOfVariablesAndConstantToolStripMenuItem.Text = "Scope of Variables and Constant"
        ' 
        ' ConvertingOutputDataTypesToolStripMenuItem
        ' 
        ConvertingOutputDataTypesToolStripMenuItem.Name = "ConvertingOutputDataTypesToolStripMenuItem"
        ConvertingOutputDataTypesToolStripMenuItem.Size = New Size(435, 22)
        ConvertingOutputDataTypesToolStripMenuItem.Text = "Converting Output Data Types "
        ' 
        ' ArithmeticOperationToolStripMenuItem
        ' 
        ArithmeticOperationToolStripMenuItem.Name = "ArithmeticOperationToolStripMenuItem"
        ArithmeticOperationToolStripMenuItem.Size = New Size(435, 22)
        ArithmeticOperationToolStripMenuItem.Text = "Arithmetic Operation"
        ' 
        ' OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem
        ' 
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Name = "OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem"
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Size = New Size(435, 22)
        OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Text = "Order of Precendence and Assignment Operators and Formula"
        ' 
        ' BackToHomeToolStripMenuItem
        ' 
        BackToHomeToolStripMenuItem.Name = "BackToHomeToolStripMenuItem"
        BackToHomeToolStripMenuItem.Size = New Size(435, 22)
        BackToHomeToolStripMenuItem.Text = "Return to Home"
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
        RichTextBox1.Location = New Point(91, 169)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.ReadOnly = True
        RichTextBox1.Size = New Size(480, 390)
        RichTextBox1.TabIndex = 7
        RichTextBox1.TabStop = False
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(744, 148)
        Label2.Name = "Label2"
        Label2.Size = New Size(173, 24)
        Label2.TabIndex = 10
        Label2.Text = "TYPES OF DATA"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(627, 189)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(403, 404)
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' Form20
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label2)
        Controls.Add(PictureBox1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox3)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form20"
        Text = "Data Handling"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents HandingDataAndTypesOfDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeclaringConstantToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ScopeOfVariablesAndConstantToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConvertingOutputDataTypesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ArithmeticOperationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
