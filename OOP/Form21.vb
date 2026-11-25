Public Class Form21
    Private Sub HandlingDataAndTypesOfDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HandlingDataAndTypesOfDataToolStripMenuItem.Click
        Dim form20 As New Form20
        form20.Show()
        Me.Hide()

    End Sub

    Private Sub DeclaringConstantToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeclaringConstantToolStripMenuItem.Click
        Dim form22 As New Form22
        form22.Show()
        Me.Hide()

    End Sub

    Private Sub ScopeOfVariablesAndConstantToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ScopeOfVariablesAndConstantToolStripMenuItem.Click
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

    Private Sub OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OrderOfPrecendenceAndAssignmentOperatorsAndFormulaToolStripMenuItem.Click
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

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox2_Enter(sender As Object, e As EventArgs) Handles RichTextBox2.Enter
        Me.ActiveControl = Nothing
    End Sub
End Class