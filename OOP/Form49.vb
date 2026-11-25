Public Class Form49
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VBNetDialogBoxesAndDialogBoxControlsToolStripMenuItem.Click
        Dim form47 As New Form47
        form47.Show()
        Me.Hide()

    End Sub

    Private Sub ColorDialogControlAndFontDialogControlToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ColorDialogControlAndFontDialogControlToolStripMenuItem.Click
        Dim form48 As New Form48
        form48.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub
End Class