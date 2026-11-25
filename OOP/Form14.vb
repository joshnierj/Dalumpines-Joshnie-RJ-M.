Imports System.ComponentModel

Public Class Form14

    Private Sub VBNetBasicControlsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VBNetBasicControlsToolStripMenuItem.Click
        Dim form12 As New Form12
        form12.Show()
        Me.Hide()

    End Sub

    Private Sub VBNetBasicControlsContToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VBNetBasicControlsContToolStripMenuItem.Click
        Dim form13 As New Form13
        form13.Show()
        Me.Hide()

    End Sub

    Private Sub ApearanceOfFormAndPropertiesOfFormToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ApearanceOfFormAndPropertiesOfFormToolStripMenuItem.Click
        Dim form15 As New Form15
        form15.Show()
        Me.Hide()

    End Sub

    Private Sub FormPropertiesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FormPropertiesToolStripMenuItem.Click
        Dim form16 As New Form16
        form16.Show()
        Me.Hide()

    End Sub

    Private Sub SettingTheIndexPToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SettingTheIndexPToolStripMenuItem.Click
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