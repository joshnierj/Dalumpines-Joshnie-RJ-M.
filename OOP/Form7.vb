Public Class Form7
    Private Sub ComToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Dim form8 As New Form8
        form8.Show()
        Hide()
    End Sub

    Private Sub ExploringTheIDEToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Dim form9 As New Form9
        form9.Show()
        Hide()

    End Sub

    Private Sub ExploringTheIDEToolStripMenuItem1_Click(sender As Object, e As EventArgs)
        Dim form10 As New Form10
        form10.Show()
        Hide()

    End Sub

    Private Sub BackToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Dim form1 As New Form1
        form1.Show()
        Hide()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox2_Enter(sender As Object, e As EventArgs) Handles RichTextBox2.Enter
        Me.ActiveControl = Nothing
    End Sub
End Class