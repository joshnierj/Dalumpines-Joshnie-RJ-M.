Public Class Form5
    Public Class Animal

        Public Overridable Function Sound() As String
            Return "Animal makes a sound"
        End Function

    End Class

    Public Class Dog
        Inherits Animal

        Public Overrides Function Sound() As String
            Return "Dog says Woof!"
        End Function

    End Class

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        Dim animal As Animal = New Dog

        Label2.Text = animal.Sound

    End Sub

    Private Sub ClassesAndObjectsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClassesAndObjectsToolStripMenuItem.Click
        Dim form2 As New Form2
        form2.Show()
        Me.Hide()

    End Sub

    Private Sub EncapsulationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EncapsulationToolStripMenuItem.Click
        Dim form3 As New Form3
        form3.Show()
        Me.Hide()

    End Sub

    Private Sub InheritanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InheritanceToolStripMenuItem.Click
        Dim form4 As New Form4
        form4.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()
    End Sub
End Class