<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form80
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
        dgvStudents = New DataGridView()
        btnDisplay = New Button()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnClose = New Button()
        btnPassed = New Button()
        btnFailed = New Button()
        btnTotal = New Button()
        txtStudId = New TextBox()
        txtStudentName = New TextBox()
        txtSubject = New TextBox()
        txtGrade = New TextBox()
        txtRemarks = New TextBox()
        txtSection = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtReportOutput = New TextBox()
        CType(dgvStudents, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvStudents
        ' 
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudents.Location = New Point(44, 56)
        dgvStudents.Name = "dgvStudents"
        dgvStudents.Size = New Size(527, 269)
        dgvStudents.TabIndex = 0
        ' 
        ' btnDisplay
        ' 
        btnDisplay.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDisplay.Location = New Point(593, 56)
        btnDisplay.Name = "btnDisplay"
        btnDisplay.Size = New Size(75, 23)
        btnDisplay.TabIndex = 1
        btnDisplay.Text = "Display"
        btnDisplay.UseVisualStyleBackColor = True
        ' 
        ' btnAdd
        ' 
        btnAdd.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnAdd.Location = New Point(593, 98)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(75, 23)
        btnAdd.TabIndex = 2
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUpdate.Location = New Point(593, 140)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(75, 23)
        btnUpdate.TabIndex = 3
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDelete.Location = New Point(593, 185)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(75, 23)
        btnDelete.TabIndex = 4
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnClose
        ' 
        btnClose.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClose.Location = New Point(593, 228)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(75, 23)
        btnClose.TabIndex = 5
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' btnPassed
        ' 
        btnPassed.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPassed.Location = New Point(134, 27)
        btnPassed.Name = "btnPassed"
        btnPassed.Size = New Size(75, 23)
        btnPassed.TabIndex = 6
        btnPassed.Text = "Passed"
        btnPassed.UseVisualStyleBackColor = True
        ' 
        ' btnFailed
        ' 
        btnFailed.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnFailed.Location = New Point(237, 27)
        btnFailed.Name = "btnFailed"
        btnFailed.Size = New Size(75, 23)
        btnFailed.TabIndex = 7
        btnFailed.Text = "Failed"
        btnFailed.UseVisualStyleBackColor = True
        ' 
        ' btnTotal
        ' 
        btnTotal.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTotal.Location = New Point(337, 27)
        btnTotal.Name = "btnTotal"
        btnTotal.Size = New Size(75, 23)
        btnTotal.TabIndex = 8
        btnTotal.Text = "Total"
        btnTotal.UseVisualStyleBackColor = True
        ' 
        ' txtStudId
        ' 
        txtStudId.Location = New Point(177, 336)
        txtStudId.Name = "txtStudId"
        txtStudId.Size = New Size(100, 23)
        txtStudId.TabIndex = 9
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Location = New Point(412, 336)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(159, 23)
        txtStudentName.TabIndex = 10
        ' 
        ' txtSubject
        ' 
        txtSubject.Location = New Point(412, 376)
        txtSubject.Name = "txtSubject"
        txtSubject.Size = New Size(100, 23)
        txtSubject.TabIndex = 11
        ' 
        ' txtGrade
        ' 
        txtGrade.Location = New Point(177, 376)
        txtGrade.Name = "txtGrade"
        txtGrade.Size = New Size(100, 23)
        txtGrade.TabIndex = 12
        ' 
        ' txtRemarks
        ' 
        txtRemarks.Location = New Point(177, 422)
        txtRemarks.Name = "txtRemarks"
        txtRemarks.Size = New Size(100, 23)
        txtRemarks.TabIndex = 13
        ' 
        ' txtSection
        ' 
        txtSection.Location = New Point(412, 417)
        txtSection.Name = "txtSection"
        txtSection.Size = New Size(100, 23)
        txtSection.TabIndex = 14
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(106, 344)
        Label1.Name = "Label1"
        Label1.Size = New Size(65, 15)
        Label1.TabIndex = 16
        Label1.Text = "Student ID"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(319, 344)
        Label2.Name = "Label2"
        Label2.Size = New Size(87, 15)
        Label2.TabIndex = 17
        Label2.Text = "Student Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(356, 384)
        Label3.Name = "Label3"
        Label3.Size = New Size(50, 15)
        Label3.TabIndex = 18
        Label3.Text = "Subject"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(123, 384)
        Label4.Name = "Label4"
        Label4.Size = New Size(48, 15)
        Label4.TabIndex = 19
        Label4.Text = "Grades"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(112, 430)
        Label5.Name = "Label5"
        Label5.Size = New Size(59, 15)
        Label5.TabIndex = 20
        Label5.Text = "Remarks"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(356, 425)
        Label6.Name = "Label6"
        Label6.Size = New Size(50, 15)
        Label6.TabIndex = 21
        Label6.Text = "Section"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(85, 477)
        Label7.Name = "Label7"
        Label7.Size = New Size(86, 15)
        Label7.TabIndex = 22
        Label7.Text = "Report Output"
        ' 
        ' txtReportOutput
        ' 
        txtReportOutput.Location = New Point(177, 469)
        txtReportOutput.Name = "txtReportOutput"
        txtReportOutput.Size = New Size(100, 23)
        txtReportOutput.TabIndex = 15
        ' 
        ' Form80
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(716, 508)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtReportOutput)
        Controls.Add(txtSection)
        Controls.Add(txtRemarks)
        Controls.Add(txtGrade)
        Controls.Add(txtSubject)
        Controls.Add(txtStudentName)
        Controls.Add(txtStudId)
        Controls.Add(btnTotal)
        Controls.Add(btnFailed)
        Controls.Add(btnPassed)
        Controls.Add(btnClose)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(btnDisplay)
        Controls.Add(dgvStudents)
        Name = "Form80"
        Text = "Activity"
        CType(dgvStudents, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents btnDisplay As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnPassed As Button
    Friend WithEvents btnFailed As Button
    Friend WithEvents btnTotal As Button
    Friend WithEvents txtStudId As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtSubject As TextBox
    Friend WithEvents txtGrade As TextBox
    Friend WithEvents txtRemarks As TextBox
    Friend WithEvents txtSection As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtReportOutput As TextBox
End Class
