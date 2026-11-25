Public Class Form64
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim form65 As New Form65
        form65.Show()
        Me.Hide()

    End Sub

    Private Sub DatabaseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DatabaseToolStripMenuItem.Click
        Dim form63 As New Form63
        form63.Show()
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

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox2_Enter(sender As Object, e As EventArgs) Handles RichTextBox2.Enter
        Me.ActiveControl = Nothing
    End Sub

End Class