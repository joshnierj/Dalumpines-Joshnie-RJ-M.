Public Class Form3
    Private Sub ObjectAndClassesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ObjectAndClassesToolStripMenuItem.Click
        Dim form2 As New Form2
        form2.Show()
        Me.Hide()
    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()
    End Sub

    Private Sub InheritanceToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InheritanceToolStripMenuItem.Click
        Dim form4 As New Form4
        form4.Show()
        Me.Hide()
    End Sub

    Private Sub PolymorphismnuItem_Click(sender As Object, e As EventArgs) Handles PolymorphismToolStripMenuItem.Click
        Dim form5 As New Form5
        form5.Show()
        Me.Hide()
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = Nothing
    End Sub

    Private Sub RichTextBox1_Enter(sender As Object, e As EventArgs)
        ActiveControl = Nothing
    End Sub

    Public Class BankAccount

        Private balance As Double = 0

        Public Sub Deposit(amount As Double)
            If amount > 0 Then
                balance += amount
            End If
        End Sub

        Public Sub Withdraw(amount As Double)
            If amount > 0 AndAlso amount <= balance Then
                balance -= amount
            End If
        End Sub

        Public Function GetBalance() As Double
            Return balance
        End Function

    End Class


    Dim account As New BankAccount()

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim amount As Double = Val(RichTextBox2.Text)

        If amount > 0 Then
            account.Deposit(amount)
            Label2.Text = "Deposited: ₱" & amount.ToString("N2")
        Else
            Label2.Text = "Enter a valid amount."
        End If

    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Label3.Text = "Balance: ₱" & account.GetBalance().ToString("N2")

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Dim amount = Val(RichTextBox3.Text)

        If amount > 0 AndAlso amount <= account.GetBalance Then
            account.Withdraw(amount)
            Label4.Text = "Withdrawn: ₱" & amount.ToString("N2")
        Else
            Label4.Text = "Insufficient balance."
        End If

    End Sub
End Class
