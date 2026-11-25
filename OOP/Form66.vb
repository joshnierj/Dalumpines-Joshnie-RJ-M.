Public Class Form66
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim form65 As New Form65
        form65.Show()
        Me.Hide()

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        Me.ActiveControl = Nothing

    End Sub
End Class