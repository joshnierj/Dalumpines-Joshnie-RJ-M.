Public Class Form4
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Public Class Animal

        Public Overridable Function Sound() As String
            Return "Animal makes a sound"
        End Function

    End Class

    Public Class Cow
        Inherits Animal

        Public Overrides Function Sound() As String
            Return "Mooo!"
        End Function

    End Class



    Public Class Goat
        Inherits Animal

        Public Overrides Function Sound() As String
            Return "Baaaa!"
        End Function

    End Class

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim animal As Animal = New Cow()
        Label2.Text = animal.Sound()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim animal As Animal = New Goat()
        Label3.Text = animal.Sound()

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

    Private Sub PolymorphismToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PolymorphismToolStripMenuItem.Click
        Dim form5 As New Form5
        form5.Show()
        Me.Hide()

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub
End Class

