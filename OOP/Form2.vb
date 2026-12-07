Public Class Form2

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim name As String = RichTextBox1.Text
        Dim age As Integer = Integer.Parse(RichTextBox3.Text)

        Label4.Text = "Name: " & name & vbCrLf &
                  "Age: " & age


    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing

    End Sub

    Private Sub RichTextBox2_Enter(sender As Object, e As EventArgs) Handles RichTextBox2.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub EncapsulationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EncapsulationToolStripMenuItem.Click
        Dim form3 As New Form3
        form3.Show()
        Me.Hide()

    End Sub

    Private Sub InheritanceToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles InheritanceToolStripMenuItem.Click
        Dim form4 As New Form4
        form4.Show()
        Me.Hide()

    End Sub

    Private Sub PolymorphismToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PolymorphismToolStripMenuItem.Click
        Dim form5 As New Form5
        form5.Show()
        Me.Hide()
    End Sub

End Class