Imports MySql.Data.MySqlClient

Public Class Form80

    Dim connString As String =
    "server=localhost;userid=root;password=;database=qcu"

    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click

        Try
            Using conn As New MySqlConnection(connString)

                conn.Open()

                Dim query As String = "SELECT * FROM students"

                Dim adapter As New MySqlDataAdapter(query, conn)

                Dim table As New DataTable()

                adapter.Fill(table)

                dgvStudents.DataSource = table

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Try
            Dim student As New Student With {
            .StudId = txtStudId.Text,
            .StudentName = txtStudentName.Text,
            .Subject = txtSubject.Text,
            .Grade = Integer.Parse(txtGrade.Text),
            .Remarks = txtRemarks.Text,
            .Section = txtSection.Text
        }

            Using conn As New MySqlConnection(connString)

                conn.Open()

                Dim query As String =
                "INSERT INTO students VALUES (@id,@name,@subject,@grade,@remarks,@section)"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", student.StudId)
                    cmd.Parameters.AddWithValue("@name", student.StudentName)
                    cmd.Parameters.AddWithValue("@subject", student.Subject)
                    cmd.Parameters.AddWithValue("@grade", student.Grade)
                    cmd.Parameters.AddWithValue("@remarks", student.Remarks)
                    cmd.Parameters.AddWithValue("@section", student.Section)

                    cmd.ExecuteNonQuery()

                End Using
            End Using

            MessageBox.Show("Student added successfully!")

            LoadStudents()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Try
            Using conn As New MySqlConnection(connString)

                conn.Open()

                Dim query As String =
                "UPDATE students SET StudentName=@name, Subject=@subject, Grade=@grade, Remarks=@remarks, section=@section WHERE StudId=@id"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", txtStudId.Text)
                    cmd.Parameters.AddWithValue("@name", txtStudentName.Text)
                    cmd.Parameters.AddWithValue("@subject", txtSubject.Text)
                    cmd.Parameters.AddWithValue("@grade", Integer.Parse(txtGrade.Text))
                    cmd.Parameters.AddWithValue("@remarks", txtRemarks.Text)
                    cmd.Parameters.AddWithValue("@section", txtSection.Text)

                    Dim result As Integer = cmd.ExecuteNonQuery()

                    If result > 0 Then
                        MessageBox.Show("Student updated successfully!")
                    Else
                        MessageBox.Show("Student ID not found.")
                    End If

                End Using
            End Using

            LoadStudents()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If MessageBox.Show("Are you sure you want to delete this student?",
                       "Confirm Delete",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Warning) = DialogResult.Yes Then

            Try
                Using conn As New MySqlConnection(connString)

                    conn.Open()

                    Dim query As String =
                    "DELETE FROM students WHERE StudId=@id"

                    Using cmd As New MySqlCommand(query, conn)

                        cmd.Parameters.AddWithValue("@id", txtStudId.Text)

                        Dim result As Integer = cmd.ExecuteNonQuery()

                        If result > 0 Then
                            MessageBox.Show("Student deleted successfully!")
                        Else
                            MessageBox.Show("Student ID not found.")
                        End If

                    End Using
                End Using

                LoadStudents()
                ClearFields()

            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

        End If

    End Sub


    Private Sub btnPassed_Click(sender As Object, e As EventArgs) Handles btnPassed.Click

        CountStudents("Passed", "Passed Students")

    End Sub


    Private Sub btnFailed_Click(sender As Object, e As EventArgs) Handles btnFailed.Click

        CountStudents("Failed", "Failed Students")

    End Sub


    Private Sub btnTotal_Click(sender As Object, e As EventArgs) Handles btnTotal.Click

        Try
            Using conn As New MySqlConnection(connString)

                conn.Open()

                Dim query As String = "SELECT COUNT(*) FROM students"

                Using cmd As New MySqlCommand(query, conn)

                    Dim total As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    txtReportOutput.Text = total.ToString()

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub



    Private Sub CountStudents(remarks As String, reportName As String)

        Try
            Using conn As New MySqlConnection(connString)

                conn.Open()

                Dim query As String =
                "SELECT COUNT(*) FROM students WHERE Remarks=@remarks"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@remarks", remarks)

                    Dim total As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    txtReportOutput.Text = total.ToString()

                    MessageBox.Show(reportName & ": " & total)

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub



    Private Sub LoadStudents()

        Using conn As New MySqlConnection(connString)

            conn.Open()

            Dim adapter As New MySqlDataAdapter(
            "SELECT * FROM students", conn)

            Dim table As New DataTable()

            adapter.Fill(table)

            dgvStudents.DataSource = table

        End Using

    End Sub



    Private Sub ClearFields()

        txtStudId.Clear()
        txtStudentName.Clear()
        txtSubject.Clear()
        txtGrade.Clear()
        txtRemarks.Clear()
        txtSection.Clear()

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



    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()

    End Sub




End Class