Public Class Form82
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim form76 As New Form76()
        form76.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim form1 As New Form1()
        form1.Show()
        Me.Hide()
    End Sub
End Class