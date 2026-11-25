Public Class Form41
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

    Private Sub StringsToLowerCaseAndUpperCaseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StringsToLowerCaseAndUpperCaseToolStripMenuItem.Click
        Dim form37 As New Form37
        form37.Show()
        Me.Hide()
    End Sub

    Private Sub StringsNumericFunctionAndLengthToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StringsNumericFunctionAndLengthToolStripMenuItem.Click
        Dim form38 As New Form38
        form38.Show()
        Me.Hide()
    End Sub

    Private Sub StringsTrimmingSpacesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StringsTrimmingSpacesToolStripMenuItem.Click
        Dim form39 As New Form39
        form39.Show()
        Me.Hide()
    End Sub

    Private Sub LoopingStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoopingStatementToolStripMenuItem.Click
        Dim form40 As New Form40
        form40.Show()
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

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form42 As New Form42
        form42.Show()
        Me.Hide()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim number As Integer = Val(RichTextBox3.Text)

        Label2.Text = ""

        For i As Integer = 1 To number

            Label2.Text = Label2.Text & i & " "

        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim number As Integer = Val(RichTextBox4.Text)

        RichTextBox5.Clear()

        For i As Integer = 1 To number

            For j As Integer = 1 To i
                RichTextBox5.AppendText("*")
            Next

            RichTextBox5.AppendText(vbCrLf)

        Next
    End Sub

    Private Sub ReturnToHomeToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem1.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub
End Class