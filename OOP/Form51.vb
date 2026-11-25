Public Class Form51

    Private bgFrames As New List(Of Bitmap)
    Private bgIndex As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True

        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.SendToBack()

        Dim delay As Integer = 100
        Dim gif As Image = LoadBackgroundGif()
        If gif Is Nothing Then
            PictureBox1.BackColor = Color.FromArgb(5, 15, 40)
            Return
        End If

        Using gif
            Dim fd As New Imaging.FrameDimension(gif.FrameDimensionsList(0))
            Dim count As Integer = gif.GetFrameCount(fd)

            Try
                delay = Math.Max(20, BitConverter.ToInt32(gif.GetPropertyItem(&H5100).Value, 0) * 10)
            Catch
                delay = 100
            End Try

            For f As Integer = 0 To count - 1
                gif.SelectActiveFrame(fd, f)
                bgFrames.Add(New Bitmap(gif))
            Next
        End Using

        PictureBox1.Image = bgFrames(0)

        If bgFrames.Count > 1 Then
            tmrBg.Interval = delay
            tmrBg.Start()
        End If
    End Sub


    Private Function LoadBackgroundGif() As Image
        Dim path As String = System.IO.Path.Combine(Application.StartupPath, "river_background_pixelated.gif")
        If System.IO.File.Exists(path) Then Return Image.FromFile(path)
        Return Nothing
    End Function

    Private Sub tmrBg_Tick(sender As Object, e As EventArgs) Handles tmrBg.Tick
        bgIndex = (bgIndex + 1) Mod bgFrames.Count
        PictureBox1.Image = bgFrames(bgIndex)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim form52 As New Form52
        form52.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()
        Me.Hide()
    End Sub

End Class