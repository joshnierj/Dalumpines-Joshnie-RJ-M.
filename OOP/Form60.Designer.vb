<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form60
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form60))
        PictureBox1 = New PictureBox()
        RichTextBox1 = New RichTextBox()
        Label1 = New Label()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        Label2 = New Label()
        MenuStrip1 = New MenuStrip()
        ComponentsOfNETFrameworkToolStripMenuItem = New ToolStripMenuItem()
        NetFrameworkToolStripMenuItem = New ToolStripMenuItem()
        ReturnToHomeToolStripMenuItem = New ToolStripMenuItem()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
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
        RichTextBox1.Location = New Point(86, 166)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(550, 368)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = resources.GetString("RichTextBox1.Text")
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label1.Location = New Point(246, 34)
        Label1.Name = "Label1"
        Label1.Size = New Size(648, 47)
        Label1.TabIndex = 2
        Label1.Text = "COMPONENTS OF .NET FRAMEWORK"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.None
        PictureBox2.Location = New Point(664, 166)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(400, 172)
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackgroundImage = CType(resources.GetObject("PictureBox3.BackgroundImage"), Image)
        PictureBox3.BackgroundImageLayout = ImageLayout.None
        PictureBox3.Location = New Point(664, 344)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(400, 190)
        PictureBox3.TabIndex = 4
        PictureBox3.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        Label2.Location = New Point(640, 114)
        Label2.Name = "Label2"
        Label2.Size = New Size(437, 32)
        Label2.TabIndex = 5
        Label2.Text = "MULTI DOCUMENT INTERFACE (MDI)"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = SystemColors.ButtonHighlight
        MenuStrip1.Items.AddRange(New ToolStripItem() {ComponentsOfNETFrameworkToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1120, 24)
        MenuStrip1.TabIndex = 6
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ComponentsOfNETFrameworkToolStripMenuItem
        ' 
        ComponentsOfNETFrameworkToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {NetFrameworkToolStripMenuItem, ReturnToHomeToolStripMenuItem})
        ComponentsOfNETFrameworkToolStripMenuItem.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ComponentsOfNETFrameworkToolStripMenuItem.Name = "ComponentsOfNETFrameworkToolStripMenuItem"
        ComponentsOfNETFrameworkToolStripMenuItem.Size = New Size(201, 20)
        ComponentsOfNETFrameworkToolStripMenuItem.Text = "Components of .NET Framework"
        ' 
        ' NetFrameworkToolStripMenuItem
        ' 
        NetFrameworkToolStripMenuItem.Name = "NetFrameworkToolStripMenuItem"
        NetFrameworkToolStripMenuItem.Size = New Size(164, 22)
        NetFrameworkToolStripMenuItem.Text = ".Net Framework"
        ' 
        ' ReturnToHomeToolStripMenuItem
        ' 
        ReturnToHomeToolStripMenuItem.Name = "ReturnToHomeToolStripMenuItem"
        ReturnToHomeToolStripMenuItem.Size = New Size(164, 22)
        ReturnToHomeToolStripMenuItem.Text = "Return to Home"
        ' 
        ' Form60
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(1120, 624)
        Controls.Add(Label2)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(Label1)
        Controls.Add(RichTextBox1)
        Controls.Add(PictureBox1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form60"
        Text = "Working with .NET Framework and MDI"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ComponentsOfNETFrameworkToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NetFrameworkToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReturnToHomeToolStripMenuItem As ToolStripMenuItem
End Class
