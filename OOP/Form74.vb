Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

Public Class Form74

    Private Const COLS As Integer = 41          ' must be odd
    Private Const ROWS As Integer = 41          ' must be odd
    Private Const CELL As Integer = 16          ' pixels per cell
    Private Const START_TIME As Integer = 600   ' countdown in seconds
    Private Const EXTRA_LOOPS As Integer = 60   ' extra openings for decoy routes

    Private walls(ROWS - 1, COLS - 1) As Boolean
    Private px As Integer, py As Integer
    Private timeLeft As Integer
    Private gameOver As Boolean
    Private rnd As New Random()

    '------------------------------------------------------------
    ' Startup
    '------------------------------------------------------------
    Private Sub Form74_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        GameTimer.Interval = 1000
        PictureBox1.Size = New Size(COLS * CELL, ROWS * CELL)
        PictureBox1.BackColor = Color.Ivory
        Me.ClientSize = New Size(PictureBox1.Right + 12, PictureBox1.Bottom + 12)
        NewGame()
    End Sub

    Private Sub btnNewGame_Click(sender As Object, e As EventArgs) Handles btnNewGame.Click
        NewGame()
        PictureBox1.Refresh()
    End Sub

    '------------------------------------------------------------
    ' New game: make a new maze and redraw
    '------------------------------------------------------------
    Private Sub NewGame()
        gameOver = False
        timeLeft = START_TIME
        GameTimer.Stop()
        lblTime.Text = "Time: " & FormatTime(timeLeft)
        lblStatus.Text = "Find the exit before time runs out!"

        GenerateMaze()
        AddDecoyLoops()

        px = 1
        py = 1
        PictureBox1.Invalidate()
    End Sub

    '------------------------------------------------------------
    ' Maze generation (recursive backtracker)
    '------------------------------------------------------------
    Private Sub GenerateMaze()
        For r As Integer = 0 To ROWS - 1
            For c As Integer = 0 To COLS - 1
                walls(r, c) = True
            Next
        Next

        Dim stack As New Stack(Of Point)()
        Dim dirs() As Point = {New Point(0, -2), New Point(0, 2),
                               New Point(-2, 0), New Point(2, 0)}

        walls(1, 1) = False
        stack.Push(New Point(1, 1))

        Do While stack.Count > 0
            Dim cur As Point = stack.Peek()
            Dim options As New List(Of Point)()

            For Each d As Point In dirs
                Dim nx As Integer = cur.X + d.X
                Dim ny As Integer = cur.Y + d.Y
                If nx > 0 AndAlso nx < COLS - 1 AndAlso ny > 0 AndAlso ny < ROWS - 1 AndAlso walls(ny, nx) Then
                    options.Add(New Point(nx, ny))
                End If
            Next

            If options.Count = 0 Then
                stack.Pop()
            Else
                Dim nxt As Point = options(rnd.Next(options.Count))
                walls((cur.Y + nxt.Y) \ 2, (cur.X + nxt.X) \ 2) = False
                walls(nxt.Y, nxt.X) = False
                stack.Push(nxt)
            End If
        Loop
    End Sub

    '------------------------------------------------------------
    ' Knock out random walls to create decoy routes
    '------------------------------------------------------------
    Private Sub AddDecoyLoops()
        Dim made As Integer = 0
        Do While made < EXTRA_LOOPS
            Dim r As Integer = rnd.Next(2, ROWS - 2)
            Dim c As Integer = rnd.Next(2, COLS - 2)
            If walls(r, c) AndAlso (r Mod 2 = 0 Xor c Mod 2 = 0) Then
                walls(r, c) = False
                made += 1
            End If
        Loop
    End Sub

    '------------------------------------------------------------
    ' Draw the maze and player on the PictureBox
    '------------------------------------------------------------
    Private Sub PictureBox1_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox1.Paint
        Dim g As Graphics = e.Graphics

        For r As Integer = 0 To ROWS - 1
            For c As Integer = 0 To COLS - 1
                Dim rect As New Rectangle(c * CELL, r * CELL, CELL, CELL)
                If r = ROWS - 2 AndAlso c = COLS - 2 Then
                    g.FillRectangle(Brushes.LimeGreen, rect)
                ElseIf walls(r, c) Then
                    g.FillRectangle(Brushes.DarkSlateGray, rect)
                Else
                    g.FillRectangle(Brushes.Ivory, rect)
                End If
            Next
        Next

        ' Player
        g.FillEllipse(Brushes.Crimson, px * CELL + 3, py * CELL + 3, CELL - 6, CELL - 6)
    End Sub

    '------------------------------------------------------------
    ' Keyboard movement
    '------------------------------------------------------------
    Private Sub Form74_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If gameOver Then Return

        Dim dx As Integer = 0, dy As Integer = 0
        Select Case e.KeyCode
            Case Keys.Up, Keys.W : dy = -1
            Case Keys.Down, Keys.S : dy = 1
            Case Keys.Left, Keys.A : dx = -1
            Case Keys.Right, Keys.D : dx = 1
            Case Else : Return
        End Select

        e.Handled = True
        e.SuppressKeyPress = True

        If Not GameTimer.Enabled Then GameTimer.Start()

        Dim nx As Integer = px + dx
        Dim ny As Integer = py + dy
        If Not walls(ny, nx) Then
            px = nx
            py = ny
            PictureBox1.Invalidate()
        End If

        If px = COLS - 2 AndAlso py = ROWS - 2 Then WinGame()
    End Sub

    '------------------------------------------------------------
    ' Countdown
    '------------------------------------------------------------
    Private Sub GameTimer_Tick(sender As Object, e As EventArgs) Handles GameTimer.Tick
        timeLeft -= 1
        lblTime.Text = "Time: " & FormatTime(timeLeft)
        If timeLeft <= 0 Then LoseGame()
    End Sub

    Private Function FormatTime(seconds As Integer) As String
        Return TimeSpan.FromSeconds(Math.Max(0, seconds)).ToString("mm\:ss")
    End Function

    '------------------------------------------------------------
    ' Win / lose
    '------------------------------------------------------------
    Private Sub WinGame()
        gameOver = True
        GameTimer.Stop()
        lblStatus.Text = "You escaped with " & FormatTime(timeLeft) & " left!"
        MessageBox.Show("You escaped with " & FormatTime(timeLeft) & " left!", "Maze Escape",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub LoseGame()
        gameOver = True
        GameTimer.Stop()
        lblStatus.Text = "Time's up! Click New Game to try again."
        MessageBox.Show("Time's up! The maze won this round.", "Maze Escape",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim form75 As New Form75
        form75.Show()
        Me.Hide()

    End Sub
End Class