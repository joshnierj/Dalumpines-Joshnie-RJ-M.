Public Class Form26

    Private Sub HandlingDataAndTypesOfDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HandlingDataAndTypesOfDataToolStripMenuItem.Click
        Dim form20 As New Form20
        form20.Show()
        Me.Hide()

    End Sub

    Private Sub NamingRulesForVariableAndConstantAndDeclaringVariableToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NamingRulesForVariableAndConstantAndDeclaringVariableToolStripMenuItem.Click
        Dim form21 As New Form21
        form21.Show()
        Me.Hide()

    End Sub

    Private Sub DeclaringConstantToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeclaringConstantToolStripMenuItem.Click
        Dim form22 As New Form22
        form22.Show()
        Me.Hide()
    End Sub

    Private Sub ScopeOfVariableAndConstantToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ScopeOfVariableAndConstantToolStripMenuItem.Click
        Dim form23 As New Form23
        form23.Show()
        Me.Hide()

    End Sub

    Private Sub ConvertingOutputDataTypesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConvertingOutputDataTypesToolStripMenuItem.Click
        Dim form24 As New Form24
        form24.Show()
        Me.Hide()

    End Sub

    Private Sub ArithmeticOperationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ArithmeticOperationToolStripMenuItem.Click
        Dim form25 As New Form25
        form25.Show()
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim amount1 As Double = Val(RichTextBox2.Text)
        Dim amount2 As Double = Val(RichTextBox3.Text)

        amount1 += amount2

        Label2.Text = "Total: ₱" & amount1.ToString("N2")

    End Sub



    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox4_Enter(sender As Object, e As EventArgs) Handles RichTextBox4.Enter
        Me.ActiveControl = Nothing
    End Sub
End Class