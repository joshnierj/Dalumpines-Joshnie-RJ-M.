Imports System.Reflection.Emit
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form24
    Private Sub HandlingDataAndTypesOfDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HandlingDataAndTypesOfDataToolStripMenuItem.Click
        Dim form20 As New Form20
        form20.Show()
        Me.Hide()

    End Sub

    Private Sub NamingRulesForVaruaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NamingRulesForVaruaToolStripMenuItem.Click
        Dim form21 As New Form21
        form21.Show()
        Me.Hide()

    End Sub

    Private Sub DeclaringConstantToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeclaringConstantToolStripMenuItem.Click
        Dim form22 As New Form22
        form22.Show()
        Me.Hide()

    End Sub

    Private Sub ScopeVariablesAndConstantToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ScopeVariablesAndConstantToolStripMenuItem.Click
        Dim form23 As New Form23
        form23.Show()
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim ValueSingle As Single = Convert.ToSingle(RichTextBox8.Text)

        Dim NumberDecimal As Decimal = Convert.ToDecimal(RichTextBox8.Text)
        Dim NumberSingle As Single = Convert.ToSingle(RichTextBox8.Text)
        Dim NumberDouble As Double = Convert.ToDouble(RichTextBox8.Text)
        Dim NumberShort As Short = Convert.ToInt16(RichTextBox8.Text)
        Dim NumberInteger As Integer = Convert.ToInt32(RichTextBox8.Text)
        Dim NumberLong As Long = Convert.ToInt64(RichTextBox8.Text)

        RichTextBox2.Text = NumberDecimal.ToString("F2")
        RichTextBox3.Text = NumberSingle.ToString("F2")
        RichTextBox4.Text = NumberDouble.ToString("F2")
        RichTextBox5.Text = NumberShort
        RichTextBox6.Text = NumberInteger
        RichTextBox7.Text = NumberLong


    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        RichTextBox8.BringToFront()
    End Sub
End Class