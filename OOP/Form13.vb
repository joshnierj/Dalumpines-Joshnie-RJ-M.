Public Class Form13
    Private Sub BasicControlsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BasicControlsToolStripMenuItem.Click
        Dim form14 As New Form14
        form14.Show()
        Me.Hide()

    End Sub


    Private Sub FormObjectsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FormObjectsToolStripMenuItem.Click
        Dim form16 As New Form16
        form16.Show()
        Me.Hide()

    End Sub

    Private Sub SettingTheTabIndexPropertyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SettingTheTabIndexPropertyToolStripMenuItem.Click
        Dim form17 As New Form17
        form17.Show()
        Me.Hide()

    End Sub

    Private Sub AnchoringAndDockingToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AnchoringAndDockingToolStripMenuItem.Click
        Dim form18 As New Form18
        form18.Show()
        Me.Hide()
    End Sub

    Private Sub BackToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()
    End Sub

    Private Sub VBNetBasicControlsToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles VBNetBasicControlsToolStripMenuItem1.Click
        Dim form12 As New Form12
        form12.Show()
        Me.Hide()
    End Sub

    Private Sub AppearanceOfFormAndPropertiesOfFormObjectToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AppearanceOfFormAndPropertiesOfFormObjectToolStripMenuItem.Click
        Dim form15 As New Form15
        form15.Show()
        Me.Hide()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

End Class