Public Class Form47
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox2_Enter(sender As Object, e As EventArgs) Handles RichTextBox2.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged

    End Sub

    Private Sub ColorDialogControlAndFontDialogControlToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ColorDialogControlAndFontDialogControlToolStripMenuItem.Click
        Dim form48 As New Form48
        form48.Show()
        Me.Hide()

    End Sub

    Private Sub OpenFileDialogControlToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenFileDialogControlToolStripMenuItem.Click
        Dim form49 As New Form49
        form49.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub
End Class