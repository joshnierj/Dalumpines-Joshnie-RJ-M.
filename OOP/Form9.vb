Public Class Form9
    Private Sub ExploringTheIDEToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExploringTheIDEToolStripMenuItem.Click

    End Sub


    Private Sub ComputerProgrammingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ComputerProgrammingToolStripMenuItem.Click
        Dim form7 As New Form7
        form7.Show()
        Me.Hide()

    End Sub

    Private Sub ComputerProgrammingContToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ComputerProgrammingContToolStripMenuItem.Click
        Dim form8 As New Form8
        form8.Show()
        Me.Hide()

    End Sub

    Private Sub ExploringTheIDEContToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExploringTheIDEContToolStripMenuItem.Click
        Dim form10 As New Form10
        form10.Show()
        Me.Hide()

    End Sub

    Private Sub BackToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackToHomeToolStripMenuItem.Click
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