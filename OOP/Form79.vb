Imports MySql.Data.MySqlClient

Public Class Form79
    Dim conn As New MySqlConnection("server=localhost;userid=root;password=;database=oop")

    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click

        Try
            conn.Open()

            Dim query As String = "SELECT * FROM students"

            Dim adapter As New MySqlDataAdapter(query, conn)

            Dim table As New DataTable()

            adapter.Fill(table)

            dgvStudents.DataSource = table

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

    Private Sub ReturnToHomeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToHomeToolStripMenuItem.Click
        Dim form1 As New Form1
        form1.Show()
        Me.Hide()
    End Sub

End Class