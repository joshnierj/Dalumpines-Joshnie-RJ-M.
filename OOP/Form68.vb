Public Class Form68
    Private Sub UsingBusinessObjectsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UsingBusinessObjectsToolStripMenuItem.Click
        Dim form67 As New Form67
        form67.Show()
        Me.Hide()

    End Sub

    Private Sub DataRowToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataRowToolStripMenuItem.Click
        Dim form69 As New Form69
        form69.Show()
        Me.Hide()

    End Sub

    Private Sub NullValueToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NullValueToolStripMenuItem.Click
        Dim form70 As New Form70
        form70.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        ActiveControl = Nothing
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox2_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox2.TextChanged
        ActiveControl = Nothing
    End Sub

    Private Sub form2_load(sender As Object, e As EventArgs) Handles RichTextBox2.TextChanged
        ActiveControl = Nothing
    End Sub

End Class