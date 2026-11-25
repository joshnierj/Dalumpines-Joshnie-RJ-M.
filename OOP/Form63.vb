Public Class Form63
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        Me.ActiveControl = Nothing

    End Sub
    Private Sub RichTextBox2_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox2.TextChanged
        ActiveControl = Nothing
    End Sub

    Private Sub form2_load(sender As Object, e As EventArgs) Handles RichTextBox2.TextChanged
        ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox2_Enter(sender As Object, e As EventArgs) Handles RichTextBox2.Enter

        Me.ActiveControl = Nothing
    End Sub

    Private Sub StructuredQueryLanguageToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StructuredQueryLanguageToolStripMenuItem.Click
        Dim form64 As New Form64
        form64.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub
End Class