Public Class Form39
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub DecisionStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DecisionStatementToolStripMenuItem.Click
        Dim form27 As New Form27
        form27.Show()
        Me.Hide()
    End Sub

    Private Sub RelationOperatorsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelationOperatorsToolStripMenuItem.Click
        Dim form28 As New Form28
        form28.Show()
        Me.Hide()
    End Sub

    Private Sub RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Click
        Dim form29 As New Form29
        form29.Show()
        Me.Hide()
    End Sub

    Private Sub IfThenElseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IfThenElseToolStripMenuItem.Click
        Dim form30 As New Form30
        form30.Show()
        Me.Hide()
    End Sub

    Private Sub CaseStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CaseStatementToolStripMenuItem.Click
        Dim form31 As New Form31
        form31.Show()
        Me.Hide()
    End Sub

    Private Sub VisualBasicLogicOperatorsANDOperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Click
        Dim form32 As New Form32
        form32.Show()
        Me.Hide()
    End Sub

    Private Sub VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Click
        Dim form33 As New Form33
        form33.Show()
        Me.Hide()
    End Sub

    Private Sub VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsShortCicrcuitEvaluationWithAndOrXOROperatorNOTOperatorToolStripMenuItem.Click
        Dim form34 As New Form34
        form34.Show()
        Me.Hide()
    End Sub

    Private Sub VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Click
        Dim form35 As New Form35
        form35.Show()
        Me.Hide()
    End Sub

    Private Sub ComparingTestingAndWorkingWithStringsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ComparingTestingAndWorkingWithStringsToolStripMenuItem.Click
        Dim form36 As New Form36
        form36.Show()
        Me.Hide()
    End Sub

    Private Sub StringsNumericFunctionAndLengthToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StringsNumericFunctionAndLengthToolStripMenuItem.Click
        Dim form37 As New Form37
        form37.Show()
        Me.Hide()
    End Sub

    Private Sub StringsNumericFunctionAndLengthToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles StringsNumericFunctionAndLengthToolStripMenuItem1.Click
        Dim form38 As New Form38
        form38.Show()
        Me.Hide()
    End Sub

    Private Sub LoopingStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoopingStatementToolStripMenuItem.Click
        Dim form40 As New Form40
        form40.Show()
        Me.Hide()
    End Sub

    Private Sub LoopingStatementForLoopAndNestedLoopToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoopingStatementForLoopAndNestedLoopToolStripMenuItem.Click
        Dim form41 As New Form41
        form41.Show()
        Me.Hide()
    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form42 As New Form42
        form42.Show()
        Me.Hide()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim Str As String = RichTextBox2.Text

        Str = Str.Replace(" ", "").Replace(vbCrLf, "")

        RichTextBox3.Text = Str
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim Str As String = RichTextBox4.Text

        Str = Str.Replace(vbCrLf, "").Trim()

        RichTextBox6.Text = Str
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Str As String = RichTextBox5.Text

        RichTextBox7.Text = Str.TrimStart().TrimEnd()

    End Sub

    Private Sub RichTextBox3_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox3.TextChanged
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox6_Enter(sender As Object, e As EventArgs) Handles RichTextBox6.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox7_Enter(sender As Object, e As EventArgs) Handles RichTextBox7.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub ReturnToHomeToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem1.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged

    End Sub
End Class