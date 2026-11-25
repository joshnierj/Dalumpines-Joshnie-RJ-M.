Public Class Form30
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

    Private Sub CaseStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CaseStatementToolStripMenuItem.Click
        Dim form31 As New Form31
        form31.Show()
        Me.Hide()

    End Sub

    Private Sub VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsANDOperatorsToolStripMenuItem.Click
        Dim form32 As New Form32
        form32.Show()
        Me.Hide()

    End Sub





    Private Sub VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsPrecedenceOfLogicOperatorToolStripMenuItem.Click
        Dim form35 As New Form35
        form35.Show()
        Me.Hide()

    End Sub

    Private Sub CompareTestingAndWorkingWithStringsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CompareTestingAndWorkingWithStringsToolStripMenuItem.Click
        Dim form36 As New Form36
        form36.Show()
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

    Private Sub RelationOperatorsWithMathOperationAndFunctionCallsWithRelationOperatorsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelationOperatorsWithMathOperationAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Click
        Dim form29 As New Form29
        form29.Show()
        Me.Hide()

    End Sub

    Private Sub StringsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StringsToolStripMenuItem.Click
        Dim form38 As New Form38
        form38.Show()
        Me.Hide()

    End Sub

    Private Sub StringToLowerCaseAndUpperCaseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StringToLowerCaseAndUpperCaseToolStripMenuItem.Click
        Dim form37 As New Form37
        form37.Show()
        Me.Hide()

    End Sub

    Private Sub VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoToolStripMenuItem.Click
        Dim form34 As New Form34
        form34.Show()
        Me.Hide()

    End Sub

    Private Sub VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Click
        Dim form33 As New Form33
        form33.Show()
        Me.Hide()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim age As Integer = Val(RichTextBox2.Text)

        If age >= 18 Then
            RichTextBox8.Text = "You are an adult."
        Else
            RichTextBox8.Text = "You are a minor."
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim grade As Integer = Val(RichTextBox3.Text)

        If grade >= 90 Then
            RichTextBox9.Text = "Excellent"
        ElseIf grade >= 80 Then
            RichTextBox9.Text = "Very Good"
        ElseIf grade >= 75 Then
            RichTextBox9.Text = "Passed"
        Else
            RichTextBox9.Text = "Failed"
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim number As Integer = Val(RichTextBox4.Text)

        If number >= 0 Then

            If number = 0 Then
                RichTextBox10.Text = "The number is Zero."
            Else
                RichTextBox10.Text = "The number is Positive."
            End If

        Else
            RichTextBox10.Text = "The number is Negative."
        End If
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox5_Enter(sender As Object, e As EventArgs) Handles RichTextBox5.Enter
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

    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox8_Enter(sender As Object, e As EventArgs) Handles RichTextBox8.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox9_Enter(sender As Object, e As EventArgs) Handles RichTextBox9.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox10_Enter(sender As Object, e As EventArgs) Handles RichTextBox10.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub ReturnToHomeToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem1.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub


End Class