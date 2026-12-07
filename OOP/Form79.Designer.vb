<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form79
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
        MenuStrip1 = New MenuStrip()
        ActivtiyToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(dgvStudents, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvStudents
        ' 
        dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudents.Location = New Point(39, 39)
        dgvStudents.Name = "dgvStudents"
        dgvStudents.Size = New Size(713, 379)
        dgvStudents.TabIndex = 0
        ' 
        ' btnDisplay
        ' 
        btnDisplay.Location = New Point(54, 378)
        btnDisplay.Name = "btnDisplay"
        btnDisplay.Size = New Size(75, 23)
        btnDisplay.TabIndex = 1
        btnDisplay.Text = "Button1"
        btnDisplay.UseVisualStyleBackColor = True
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {ActivtiyToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 24)
        MenuStrip1.TabIndex = 2
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ActivtiyToolStripMenuItem
        ' 
        ActivtiyToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ReturnToHomeToolStripMenuItem})
        ActivtiyToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ActivtiyToolStripMenuItem.Name = "ActivtiyToolStripMenuItem"
        ActivtiyToolStripMenuItem.Size = New Size(60, 20)
        ActivtiyToolStripMenuItem.Text = "Activtiy"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(180, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form79
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnDisplay)
        Controls.Add(dgvStudents)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form79"
        Text = "Form79"
        CType(dgvStudents, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents btnDisplay As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ActivtiyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
