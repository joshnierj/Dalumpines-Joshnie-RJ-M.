Public Class Form25


    Private Sub HandlingDataAndTypesOfDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HandlingDataAndTypesOfDataToolStripMenuItem.Click
        Dim form20 As New Form20
        form20.Show()
        Me.Hide()

    End Sub

    Private Sub NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NamingRulesForVariableAndConstantAndDeclaringVariablesToolStripMenuItem.Click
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

    Private Sub OrderPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OrderPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Click
        Dim form26 As New Form26
        form26.Show()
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

        Dim num1 As Double = Val(RichTextBox2.Text)
        Dim num2 As Double = Val(RichTextBox3.Text)

        RichTextBox4.Text = "Result: " & (num1 + num2)

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim num1 As Double = Val(RichTextBox2.Text)
        Dim num2 As Double = Val(RichTextBox3.Text)

        RichTextBox4.Text = "Result: " & (num1 - num2)

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim num1 As Double = Val(RichTextBox2.Text)
        Dim num2 As Double = Val(RichTextBox3.Text)

        RichTextBox4.Text = "Result: " & (num1 * num2)

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Dim num1 As Double = Val(RichTextBox2.Text)
        Dim num2 As Double = Val(RichTextBox3.Text)

        If num2 = 0 Then
            RichTextBox4.Text = "Cannot divide by zero."
        Else
            RichTextBox4.Text = (num1 / num2)
        End If

    End Sub

End Class