Public Class Form57


    Private Sub ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ErrorHandlingTryCatchFinallyStatementAndDebugging101UsingDebuggingModeToolStripMenuItem.Click
        Dim form58 As New Form58
        form58.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub

    Private Sub ClassesAndAbstractClassesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClassesAndAbstractClassesToolStripMenuItem.Click
        Dim form55 As New Form55
        form55.Show()
        Me.Hide()

    End Sub

    Private Sub CreatingClassesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CreatingClassesToolStripMenuItem.Click
        Dim form56 As New Form56
        form56.Show()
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