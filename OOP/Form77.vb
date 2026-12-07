Public Class Form77

    Private Sub Form77_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.IsMdiContainer = True

    End Sub
    Private Sub StudentInformationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StudentInformationToolStripMenuItem.Click

        Dim child As New Form78()

        child.MdiParent = Me
        child.WindowState = FormWindowState.Maximized
        child.Show()

    End Sub


    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub
End Class