<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form52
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form52))
        PictureBox1 = New PictureBox()
        Priest1 = New Button()
        Priest2 = New Button()
        Priest3 = New Button()
        Demon1 = New Button()
        Demon2 = New Button()
        Demon3 = New Button()
        tmrAnim = New Timer(components)
        tmrMove = New Timer(components)
        animTickCount = New Timer(components)
        btnGo = New Button()
        btnReset = New Button()
        PictureBox2 = New PictureBox()
        Button1 = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(1, -3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1543, 756)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Priest1
        ' 
        Priest1.BackgroundImage = CType(resources.GetObject("Priest1.BackgroundImage"), Image)
        Priest1.BackgroundImageLayout = ImageLayout.Stretch
        Priest1.Location = New Point(1138, 353)
        Priest1.Name = "Priest1"
        Priest1.Size = New Size(55, 112)
        Priest1.TabIndex = 1
        Priest1.UseVisualStyleBackColor = True
        ' 
        ' Priest2
        ' 
        Priest2.BackgroundImage = CType(resources.GetObject("Priest2.BackgroundImage"), Image)
        Priest2.BackgroundImageLayout = ImageLayout.Stretch
        Priest2.Location = New Point(1199, 353)
        Priest2.Name = "Priest2"
        Priest2.Size = New Size(55, 112)
        Priest2.TabIndex = 2
        Priest2.UseVisualStyleBackColor = True
        ' 
        ' Priest3
        ' 
        Priest3.BackgroundImage = CType(resources.GetObject("Priest3.BackgroundImage"), Image)
        Priest3.BackgroundImageLayout = ImageLayout.Stretch
        Priest3.Location = New Point(1260, 353)
        Priest3.Name = "Priest3"
        Priest3.Size = New Size(55, 112)
        Priest3.TabIndex = 3
        Priest3.UseVisualStyleBackColor = True
        ' 
        ' Demon1
        ' 
        Demon1.BackgroundImage = CType(resources.GetObject("Demon1.BackgroundImage"), Image)
        Demon1.BackgroundImageLayout = ImageLayout.Stretch
        Demon1.Location = New Point(1321, 353)
        Demon1.Name = "Demon1"
        Demon1.Size = New Size(55, 112)
        Demon1.TabIndex = 4
        Demon1.UseVisualStyleBackColor = True
        ' 
        ' Demon2
        ' 
        Demon2.BackgroundImage = CType(resources.GetObject("Demon2.BackgroundImage"), Image)
        Demon2.BackgroundImageLayout = ImageLayout.Stretch
        Demon2.Location = New Point(1382, 352)
        Demon2.Name = "Demon2"
        Demon2.Size = New Size(54, 112)
        Demon2.TabIndex = 5
        Demon2.UseVisualStyleBackColor = True
        ' 
        ' Demon3
        ' 
        Demon3.BackgroundImage = CType(resources.GetObject("Demon3.BackgroundImage"), Image)
        Demon3.BackgroundImageLayout = ImageLayout.Stretch
        Demon3.Location = New Point(1442, 352)
        Demon3.Name = "Demon3"
        Demon3.Size = New Size(54, 112)
        Demon3.TabIndex = 6
        Demon3.UseVisualStyleBackColor = True
        ' 
        ' tmrAnim
        ' 
        ' 
        ' tmrMove
        ' 
        ' 
        ' btnGo
        ' 
        btnGo.BackgroundImage = CType(resources.GetObject("btnGo.BackgroundImage"), Image)
        btnGo.BackgroundImageLayout = ImageLayout.Stretch
        btnGo.Location = New Point(626, 179)
        btnGo.Name = "btnGo"
        btnGo.Size = New Size(130, 51)
        btnGo.TabIndex = 7
        btnGo.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.BackgroundImage = CType(resources.GetObject("btnReset.BackgroundImage"), Image)
        btnReset.BackgroundImageLayout = ImageLayout.Stretch
        btnReset.Location = New Point(771, 179)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(130, 51)
        btnReset.TabIndex = 8
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(987, 496)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(138, 58)
        PictureBox2.TabIndex = 9
        PictureBox2.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackgroundImage = CType(resources.GetObject("Button1.BackgroundImage"), Image)
        Button1.BackgroundImageLayout = ImageLayout.Stretch
        Button1.Location = New Point(31, 33)
        Button1.Name = "Button1"
        Button1.Size = New Size(108, 33)
        Button1.TabIndex = 10
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form52
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1544, 761)
        Controls.Add(Button1)
        Controls.Add(PictureBox2)
        Controls.Add(btnReset)
        Controls.Add(btnGo)
        Controls.Add(Demon3)
        Controls.Add(Demon2)
        Controls.Add(Demon1)
        Controls.Add(Priest3)
        Controls.Add(Priest2)
        Controls.Add(Priest1)
        Controls.Add(PictureBox1)
        Name = "Form52"
        Text = "Form52"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Priest1 As Button
    Friend WithEvents Priest2 As Button
    Friend WithEvents Priest3 As Button
    Friend WithEvents Demon1 As Button
    Friend WithEvents Demon2 As Button
    Friend WithEvents Demon3 As Button
    Friend WithEvents tmrAnim As Timer
    Friend WithEvents tmrMove As Timer
    Friend WithEvents animTickCount As Timer
    Friend WithEvents btnGo As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Button1 As Button
End Class
