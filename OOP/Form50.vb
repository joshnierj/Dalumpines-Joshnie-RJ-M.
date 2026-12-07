Public Class Form50

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Student Information"
        Me.StartPosition = FormStartPosition.CenterScreen

        cmbCourse.Items.Add("BSIT")
        cmbCourse.Items.Add("BSCS")
        cmbCourse.Items.Add("BSIS")
        cmbCourse.Items.Add("BSEd")
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If txtName.Text = "" Then
            MessageBox.Show("Please enter your name.")
            Exit Sub
        End If

        If cmbCourse.SelectedIndex = -1 Then
            MessageBox.Show("Please select your course.")
            Exit Sub
        End If

        If chkAgree.Checked = False Then
            MessageBox.Show("Please check the agreement.")
            Exit Sub
        End If

        MessageBox.Show("Student information submitted!")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtName.Clear()
        cmbCourse.SelectedIndex = -1
        rdoMale.Checked = False
        rdoFemale.Checked = False
        chkAgree.Checked = False

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim form1 As New Form1()
        form1.Show()
        Me.Hide()

    End Sub


End Class