
Imports MySql.Data.MySqlClient
Imports System.Data

Public Class StudentBO

    Private connectionString As String =
        "server=localhost;userid=root;password=;database=oop;"

    ' DISPLAY
    Public Function DisplayStudents() As DataTable

        Dim dt As New DataTable()

        Using con As New MySqlConnection(connectionString)
            con.Open()

            Dim query As String = "SELECT * FROM Students"

            Using cmd As New MySqlCommand(query, con)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using

        End Using

        Return dt

    End Function

    ' ADD
    Public Sub AddStudent(id As String, name As String,
                          subject As String, grade As Double,
                          remarks As String, section As String)

        Using con As New MySqlConnection(connectionString)
            con.Open()

            Dim query As String =
                "INSERT INTO Students
                (StudId, StudentName, Subject, Grade, Remarks, section)
                VALUES
                (@id, @name, @subject, @grade, @remarks, @section)"

            Using cmd As New MySqlCommand(query, con)

                cmd.Parameters.AddWithValue("@id", id)
                cmd.Parameters.AddWithValue("@name", name)
                cmd.Parameters.AddWithValue("@subject", subject)
                cmd.Parameters.AddWithValue("@grade", grade)
                cmd.Parameters.AddWithValue("@remarks", remarks)
                cmd.Parameters.AddWithValue("@section", section)

                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub

    ' UPDATE
    Public Sub UpdateStudent(id As String, name As String,
                             subject As String, grade As Double,
                             remarks As String, section As String)

        Using con As New MySqlConnection(connectionString)
            con.Open()

            Dim query As String =
                "UPDATE Students SET
                StudentName=@name,
                Subject=@subject,
                Grade=@grade,
                Remarks=@remarks,
                section=@section
                WHERE StudId=@id"

            Using cmd As New MySqlCommand(query, con)

                cmd.Parameters.AddWithValue("@id", id)
                cmd.Parameters.AddWithValue("@name", name)
                cmd.Parameters.AddWithValue("@subject", subject)
                cmd.Parameters.AddWithValue("@grade", grade)
                cmd.Parameters.AddWithValue("@remarks", remarks)
                cmd.Parameters.AddWithValue("@section", section)

                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub

    ' DELETE
    Public Sub DeleteStudent(id As String)

        Using con As New MySqlConnection(connectionString)
            con.Open()

            Dim query As String =
                "DELETE FROM Students WHERE StudId=@id"

            Using cmd As New MySqlCommand(query, con)

                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()

            End Using

        End Using

    End Sub

End Class
