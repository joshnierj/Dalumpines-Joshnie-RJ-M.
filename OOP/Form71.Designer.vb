<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form71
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form71))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        MenuStrip2 = New MenuStrip()
        DataSetToolStripMenuItem = New ToolStripMenuItem()
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem = New ToolStripMenuItem()
        DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip2.SuspendLayout()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(35, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1060, 516)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BackColor = SystemColors.Control
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        RichTextBox1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        RichTextBox1.Location = New Point(94, 159)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(959, 361)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(125, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(874, 47)
        Label1.TabIndex = 2
        Label1.Text = "DATASET (ADDING, UPDATING, AND NAVIGATING)"
        ' 
        ' MenuStrip2
        ' 
        MenuStrip2.BackColor = SystemColors.ButtonHighlight
        MenuStrip2.Items.AddRange(New ToolStripItem() {DataSetToolStripMenuItem})
        MenuStrip2.Location = New Point(0, 0)
        MenuStrip2.Name = "MenuStrip2"
        MenuStrip2.Size = New Size(1120, 24)
        MenuStrip2.TabIndex = 4
        MenuStrip2.Text = "MenuStrip2"
        ' 
        ' DataSetToolStripMenuItem
        ' 
        DataSetToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem, DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        DataSetToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataSetToolStripMenuItem.Name = "DataSetToolStripMenuItem"
        DataSetToolStripMenuItem.Size = New Size(64, 20)
        DataSetToolStripMenuItem.Text = "DataSet"
        ' 
        ' UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem
        ' 
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Name = "UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem"
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Size = New Size(426, 22)
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Text = "Using UpdatedRowSource to Map Values to a DataSet"
        ' 
        ' DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem
        ' 
        DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem.Name = "DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem"
        DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem.Size = New Size(426, 22)
        DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem.Text = "DataAdapter to Retrieve and Update Data and Identity Columns"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(426, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form71
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip2)
        Name = "Form71"
        Text = "Developing Data Driven Applications"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip2.ResumeLayout(False)
        MenuStrip2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip2 As MenuStrip
    Friend WithEvents DataSetToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
