Public Class Form43
    Private Sub OneDimensionAndTwoDimensionalArrayToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OneDimensionAndTwoDimensionalArrayToolStripMenuItem.Click
        Dim form44 As New Form44
        form44.Show()
        Me.Hide()

    End Sub

    Private Sub FunctionsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FunctionsToolStripMenuItem.Click
        Dim form45 As New Form45
        form45.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnValuesProceduresAndFunctionsThatWorkToolStripMenuItem.Click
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

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox2_Enter(sender As Object, e As EventArgs) Handles RichTextBox2.Enter
        Me.ActiveControl = Nothing
    End Sub


End Class