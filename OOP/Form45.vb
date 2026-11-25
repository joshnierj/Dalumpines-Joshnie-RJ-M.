Public Class Form45
    Private Sub ArrayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ArrayToolStripMenuItem.Click
        Dim form43 As New Form43
        form43.Show()
        Me.Hide()

    End Sub

    Private Sub OneDimensionAndTwoDimensionalArrayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Click
        Dim form44 As New Form44
        form44.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnValuesProceduresAndFunctionsThatWorkWithArraysAndReturningAnArrayFromFunctionToolStripMenuItem.Click
        Dim form46 As New Form46
        form46.Show()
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

End Class