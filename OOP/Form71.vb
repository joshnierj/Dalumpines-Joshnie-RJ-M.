Public Class Form71
    Private Sub UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UsingUpdatedRowSourceToMapValuesToADataSetToolStripMenuItem.Click
        Dim form72 As New Form72
        form72.Show()
        Me.Hide()

    End Sub

    Private Sub DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataAdapterToRetrieveAndUpdateDataAndIdentityColumnsToolStripMenuItem.Click
        Dim form73 As New Form73
        form73.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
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

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        Me.ActiveControl = Nothing

    End Sub


End Class