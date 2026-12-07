Public Class Form81

    Private student As New StudentBO()


    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click

        dgvStudents.DataSource = student.DisplayStudents()

    End Sub



    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Try

            student.AddStudent(
            txtStudId.Text,
            txtStudentName.Text,
            txtSubject.Text,
            Double.Parse(txtGrade.Text),
            txtRemarks.Text,
            txtSection.Text
        )

            MessageBox.Show("Student successfully added!")

            dgvStudents.DataSource = student.DisplayStudents()

            ClearFields()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Try

            If txtStudId.Text = "" Then
                MessageBox.Show("Please select a student first.")
                Return
            End If

            student.UpdateStudent(
                txtStudId.Text,
                txtStudentName.Text,
                txtSubject.Text,
                Double.Parse(txtGrade.Text),
                txtRemarks.Text,
                txtSection.Text
            )

            MessageBox.Show("Student successfully updated!")

            dgvStudents.DataSource = student.DisplayStudents()

            ClearFields()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Try

            If txtStudId.Text = "" Then
                MessageBox.Show("Please select a student first.")
                Return
            End If

            Dim answer As DialogResult =
                MessageBox.Show(
                    "Are you sure you want to delete this student?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                )

            If answer = DialogResult.Yes Then

                student.DeleteStudent(txtStudId.Text)

                MessageBox.Show("Student successfully deleted!")

                dgvStudents.DataSource = student.DisplayStudents()

                ClearFields()

            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub dgvStudents_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStudents.CellClick

        If e.RowIndex >= 0 Then

            Dim row As DataGridViewRow = dgvStudents.Rows(e.RowIndex)

            txtStudId.Text = row.Cells("StudId").Value.ToString()
            txtStudentName.Text = row.Cells("StudentName").Value.ToString()
            txtSubject.Text = row.Cells("Subject").Value.ToString()
            txtGrade.Text = row.Cells("Grade").Value.ToString()
            txtRemarks.Text = row.Cells("Remarks").Value.ToString()
            txtSection.Text = row.Cells("section").Value.ToString()

        End If

    End Sub

    Private Sub ClearFields()

        txtStudId.Clear()
        txtStudentName.Clear()
        txtSubject.Clear()
        txtGrade.Clear()
        txtRemarks.Clear()
        txtSection.Clear()

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub

End Class
