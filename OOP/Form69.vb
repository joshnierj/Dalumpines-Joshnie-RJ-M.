Public Class Form69
    Private Sub UisngBusinessObjectsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UisngBusinessObjectsToolStripMenuItem.Click
        Dim form67 As New Form67
        form67.Show()
        Me.Hide()

    End Sub

    Private Sub DataSetsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataSetsToolStripMenuItem.Click
        Dim form68 As New Form68
        form68.Show()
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