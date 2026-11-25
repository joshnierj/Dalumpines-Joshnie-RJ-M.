Public Class Form59
    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form60 As New Form60
        form60.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem1.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub


End Class