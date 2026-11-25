<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form72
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form72))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        MenuStrip1 = New MenuStrip()
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem = New ToolStripMenuItem()
        DataSetToolStripMenuItem = New ToolStripMenuItem()
        DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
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
        RichTextBox1.Location = New Point(197, 118)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(765, 195)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(194, 369)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(768, 223)
        PictureBox2.TabIndex = 2
        PictureBox2.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(35, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(1060, 47)
        Label1.TabIndex = 3
        Label1.Text = "USING UPDATEDROWSOURCE TO MAP VALUES TO A DATASET"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 4
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem
        ' 
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DataSetToolStripMenuItem, DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Name = "UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem"
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Size = New Size(321, 20)
        UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Text = "Using UpdatedRowSource to Map Values to a DataSet"
        ' 
        ' DataSetToolStripMenuItem
        ' 
        DataSetToolStripMenuItem.Name = "DataSetToolStripMenuItem"
        DataSetToolStripMenuItem.Size = New Size(426, 22)
        DataSetToolStripMenuItem.Text = "DataSet"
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
        ' Form72
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label1)
        Controls.Add(PictureBox2)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form72"
        Text = "Developing Data Driven Applications"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataSetToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
