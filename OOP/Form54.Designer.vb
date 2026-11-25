<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form54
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        MenuStrip1 = New MenuStrip()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem1 = New ToolStripMenuItem()
        Label5 = New Label()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(173, 104)
        Label1.Name = "Label1"
        Label1.Size = New Size(136, 30)
        Label1.TabIndex = 0
        Label1.Text = "Quiz 1: 18/20"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(173, 146)
        Label2.Name = "Label2"
        Label2.Size = New Size(136, 30)
        Label2.TabIndex = 1
        Label2.Text = "Quiz 2: 18/20"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(121, 207)
        Label3.Name = "Label3"
        Label3.Size = New Size(242, 32)
        Label3.TabIndex = 2
        Label3.Text = "Midterm Exam: 51/60"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(76, 41)
        Label4.Name = "Label4"
        Label4.Size = New Size(365, 40)
        Label4.TabIndex = 3
        Label4.Text = "MIDTERM EXAMINATION"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Items.AddRange(New ToolStripItem() {ReturnToHomeToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(575, 24)
        MenuStrip1.TabIndex = 4
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ReturnToHomeToolStripMenuItem1})
        ReturnToHomeToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(139, 20)
        ReturnToHomeToolStripMenuItem.Text = "Midterm Examination"
        ' 
        ' ReturnToHomeToolStripMenuItem1
        ' 
        ReturnToHomeToolStripMenuItem1.Name = "ReturnToHomeToolStripMenuItem1"
        ReturnToHomeToolStripMenuItem1.Size = New Size(162, 22)
        ReturnToHomeToolStripMenuItem1.Text = "Return to Home"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(118, 253)
        Label5.Name = "Label5"
        Label5.Size = New Size(245, 32)
        Label5.TabIndex = 5
        Label5.Text = "Midterm Grade: 89.75"
        ' 
        ' Form54
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(575, 339)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form54"
        Text = "Form54"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents Label5 As Label
End Class
