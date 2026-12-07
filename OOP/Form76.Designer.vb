<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form76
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form76))
        PictureBox1 = New PictureBox()
        btnCar = New Button()
        GameTimer = New Timer(components)
        Button1 = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(39, 28)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1023, 589)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' btnCar
        ' 
        btnCar.BackgroundImage = CType(resources.GetObject("btnCar.BackgroundImage"), Image)
        btnCar.BackgroundImageLayout = ImageLayout.Stretch
        btnCar.Location = New Point(61, 240)
        btnCar.Name = "btnCar"
        btnCar.Size = New Size(108, 69)
        btnCar.TabIndex = 1
        btnCar.UseVisualStyleBackColor = True
        ' 
        ' GameTimer
        ' 
        GameTimer.Interval = 20
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Nirmala UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(79, 42)
        Button1.Name = "Button1"
        Button1.Size = New Size(72, 32)
        Button1.TabIndex = 2
        Button1.Text = "Exit"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form76
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1105, 643)
        Controls.Add(Button1)
        Controls.Add(btnCar)
        Controls.Add(PictureBox1)
        Name = "Form76"
        Text = "Form76"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnCar As Button
    Friend WithEvents GameTimer As Timer
    Friend WithEvents Button1 As Button
End Class
