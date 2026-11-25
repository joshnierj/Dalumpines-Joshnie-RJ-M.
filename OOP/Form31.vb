Imports System.Runtime.Intrinsics
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form31
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs) Handles RichTextBox1.Enter
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RelationOperatorsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelationOperatorsToolStripMenuItem.Click
        Dim form28 As New Form28
        form28.Show()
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

    Private Sub VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsShortCircuitEvaluationWithOrAlsoXOROperatorNOTOperatorToolStripMenuItem.Click
        Dim form34 As New Form34
        form34.Show()
        Me.Hide()

    End Sub

    Private Sub VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsShortCircuitEvaluationWithAndAlsoOROperatorToolStripMenuItem.Click
        Dim form33 As New Form33
        form33.Show()
        Me.Hide()

    End Sub

    Private Sub VisualBasicLogicOperatorsANDOperatorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VisualBasicLogicOperatorsANDOperatorToolStripMenuItem.Click
        Dim form32 As New Form32
        form32.Show()
        Me.Hide()

    End Sub

    Private Sub IfTheElseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IfTheElseToolStripMenuItem.Click
        Dim form30 As New Form30
        form30.Show()
        Me.Hide()
    End Sub

    Private Sub DecisionStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DecisionStatementToolStripMenuItem.Click
        Dim form27 As New Form27
        form27.Show()
        Me.Hide()

    End Sub

    Private Sub RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RelationOperatorsWithMathOperatorsAndFunctionCallsWithRelationOperatorsToolStripMenuItem.Click
        Dim form29 As New Form29
        form29.Show()
        Me.Hide()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        Dim day As String = RichTextBox2.Text.Trim().ToUpper()

        Select Case day

            Case "MONDAY"
                RichTextBox4.Text = "Monday is proof that coffee was invented for a reason. Stay caffeinated!"

            Case "TUESDAY"
                RichTextBox4.Text = "Happy Tuesday! Every small step you take today is building a stronger tomorrow."

            Case "WEDNESDAY"
                RichTextBox4.Text = "Wednesdays are tough, but so are you."

            Case "THURSDAY"
                RichTextBox4.Text = "May your day be filled With smiles, laughter, And all the good things life has to offer."

            Case "FRIDAY"
                RichTextBox4.Text = "Happy Friday! Here’s to all the adventures the weekend holds."

            Case "SATURDAY"
                RichTextBox4.Text = "Happy Saturday! Time to do nothing and call it ‘self-care’."

            Case "SUNDAY"
                RichTextBox4.Text = "May this Sunday gently remind you that God’s grace is still unfolding in your life, even in quiet moments."

            Case Else
                RichTextBox4.Text = "Invalid day"

        End Select

    End Sub

    Private Sub RichTextBox3_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox3.TextChanged
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox4_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox4.TextChanged
        Me.ActiveControl = Nothing
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub ReturnToHomeToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem1.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub
End Class