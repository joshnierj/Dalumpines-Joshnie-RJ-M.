<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form50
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
        btnClear = New Button()
        btnExit = New Button()
        btnSubmit = New Button()
        Label1 = New Label()
        txtName = New TextBox()
        cmbCourse = New ComboBox()
        rdoMale = New RadioButton()
        chkAgree = New CheckBox()
        DateTimePicker1 = New DateTimePicker()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        rdoFemale = New RadioButton()
        PictureBox1 = New PictureBox()
        MenuStrip2 = New MenuStrip()
        LaboratoryActivityToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip2.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.Location = New Point(218, 406)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(99, 34)
        btnClear.TabIndex = 0
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExit.Location = New Point(341, 406)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(105, 34)
        btnExit.TabIndex = 1
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSubmit.Location = New Point(108, 406)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(89, 34)
        btnSubmit.TabIndex = 2
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(145, 98)
        Label1.Name = "Label1"
        Label1.Size = New Size(310, 29)
        Label1.TabIndex = 5
        Label1.Text = "Student Information Form"
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(204, 171)
        txtName.Name = "txtName"
        txtName.Size = New Size(216, 23)
        txtName.TabIndex = 6
        ' 
        ' cmbCourse
        ' 
        cmbCourse.FormattingEnabled = True
        cmbCourse.Location = New Point(204, 208)
        cmbCourse.Name = "cmbCourse"
        cmbCourse.Size = New Size(76, 23)
        cmbCourse.TabIndex = 7
        ' 
        ' rdoMale
        ' 
        rdoMale.AutoSize = True
        rdoMale.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rdoMale.Location = New Point(204, 255)
        rdoMale.Name = "rdoMale"
        rdoMale.Size = New Size(62, 23)
        rdoMale.TabIndex = 8
        rdoMale.TabStop = True
        rdoMale.Text = "Male"
        rdoMale.UseVisualStyleBackColor = True
        ' 
        ' chkAgree
        ' 
        chkAgree.AutoSize = True
        chkAgree.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkAgree.Location = New Point(204, 347)
        chkAgree.Name = "chkAgree"
        chkAgree.Size = New Size(79, 23)
        chkAgree.TabIndex = 9
        chkAgree.Text = "I agree"
        chkAgree.UseVisualStyleBackColor = True
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.CalendarFont = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DateTimePicker1.Location = New Point(204, 302)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(208, 23)
        DateTimePicker1.TabIndex = 10
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(72, 171)
        Label2.Name = "Label2"
        Label2.Size = New Size(88, 18)
        Label2.TabIndex = 11
        Label2.Text = "Enter name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(72, 213)
        Label3.Name = "Label3"
        Label3.Size = New Size(107, 18)
        Label3.TabIndex = 12
        Label3.Text = "Select Course"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(72, 257)
        Label4.Name = "Label4"
        Label4.Size = New Size(60, 18)
        Label4.TabIndex = 13
        Label4.Text = "Gender"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(72, 302)
        Label5.Name = "Label5"
        Label5.Size = New Size(71, 18)
        Label5.TabIndex = 14
        Label5.Text = "Birthdate"
        ' 
        ' rdoFemale
        ' 
        rdoFemale.AutoSize = True
        rdoFemale.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rdoFemale.Location = New Point(296, 255)
        rdoFemale.Name = "rdoFemale"
        rdoFemale.Size = New Size(82, 23)
        rdoFemale.TabIndex = 16
        rdoFemale.TabStop = True
        rdoFemale.Text = "Female"
        rdoFemale.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.Control
        PictureBox1.Location = New Point(40, 71)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(512, 409)
        PictureBox1.TabIndex = 17
        PictureBox1.TabStop = False
        ' 
        ' MenuStrip2
        ' 
        MenuStrip2.Items.AddRange(New ToolStripItem() {LaboratoryActivityToolStripMenuItem})
        MenuStrip2.Location = New Point(0, 0)
        MenuStrip2.Name = "MenuStrip2"
        MenuStrip2.Size = New Size(589, 24)
        MenuStrip2.TabIndex = 19
        MenuStrip2.Text = "MenuStrip2"
        ' 
        ' LaboratoryActivityToolStripMenuItem
        ' 
        LaboratoryActivityToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ReturnToHomeToolStripMenuItem})
        LaboratoryActivityToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LaboratoryActivityToolStripMenuItem.Name = "LaboratoryActivityToolStripMenuItem"
        LaboratoryActivityToolStripMenuItem.Size = New Size(125, 20)
        LaboratoryActivityToolStripMenuItem.Text = "Laboratory Activity"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(162, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form50
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(589, 498)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Controls.Add(txtName)
        Controls.Add(Label3)
        Controls.Add(cmbCourse)
        Controls.Add(Label4)
        Controls.Add(rdoMale)
        Controls.Add(rdoFemale)
        Controls.Add(Label5)
        Controls.Add(DateTimePicker1)
        Controls.Add(chkAgree)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnSubmit)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip2)
        Name = "Form50"
        Text = "Form50"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip2.ResumeLayout(False)
        MenuStrip2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnSubmit As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents cmbCourse As ComboBox
    Friend WithEvents rdoMale As RadioButton
    Friend WithEvents chkAgree As CheckBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents rdoFemale As RadioButton
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents MenuStrip2 As MenuStrip
    Friend WithEvents LaboratoryActivityToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
