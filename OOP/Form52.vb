Imports System.IO
Imports System.Drawing

Public Class Form52

    Private Const BTN_H As Integer = 110
    Private Const BOAT_LEFT_X As Integer = 420
    Private Const BOAT_RIGHT_X As Integer = 976
    Private Const BOAT_Y As Integer = 462
    Private Const LEFT_BANK_X As Integer = 230
    Private Const RIGHT_BANK_X As Integer = 1090
    Private Const BANK_Y As Integer = 201
    Private Const ROW_GAP As Integer = 125
    Private Const COL_GAP As Integer = 56

    Private Const SEAT_START_X As Integer = 25
    Private Const SEAT_GAP As Integer = 45
    Private Const SEAT_LIFT As Integer = 14

    Private Const ANIM_MS As Integer = 100
    Private Const MOVE_MS As Integer = 15
    Private Const WALK_SPEED As Integer = 6
    Private Const BOAT_SPEED As Integer = 8

    Private chars(5) As Button
    Private place(5) As Integer
    Private boatSide As Integer = 0

    Private isWalking(5) As Boolean
    Private walkTarget(5) As Point
    Private seatOf(5) As Integer
    Private boatMoving As Boolean = False
    Private boatTargetX As Integer

    Private animFrames As New Dictionary(Of Control, List(Of Bitmap))
    Private animIndex As New Dictionary(Of Control, Integer)
    Private animEvery As New Dictionary(Of Control, Integer)
    Private frameCounter As Integer = 0

    Private bgFrames As List(Of Bitmap)
    Private bgBuffer As Bitmap
    Private bgIndex As Integer = 0
    Private bgEvery As Integer = 1

    Private headroom As Integer = 0

    Private leftPos(5) As Point
    Private rightPos(5) As Point

    Private Sub InitPositions()
        For i As Integer = 0 To 5
            Dim col As Integer = i Mod 3
            Dim row As Integer = i \ 3
            leftPos(i) = New Point(LEFT_BANK_X + col * COL_GAP, BANK_Y + row * ROW_GAP)
            rightPos(i) = New Point(RIGHT_BANK_X + col * COL_GAP, BANK_Y + row * ROW_GAP)
        Next
        For i As Integer = 0 To 5
            leftPos(i) = New Point(380 - i * 68, 361)
            rightPos(i) = New Point(1150 + i * 68, 361)
        Next
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        PictureBox1.Image = LoadBackgroundGif()
        If PictureBox1.Image Is Nothing Then PictureBox1.BackColor = Color.FromArgb(5, 15, 40)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.SendToBack()

        InitPositions()

        chars = {Priest1, Priest2, Priest3, Demon1, Demon2, Demon3}
        For i As Integer = 0 To 5
            chars(i).Tag = i
            AddHandler chars(i).Click, AddressOf CharClick
        Next

        For Each p As Button In chars
            p.Parent = PictureBox1
            p.FlatStyle = FlatStyle.Flat
            p.FlatAppearance.BorderSize = 0
            p.UseVisualStyleBackColor = False
            p.BackColor = Color.Transparent
            p.FlatAppearance.MouseOverBackColor = Color.Transparent
            p.FlatAppearance.MouseDownBackColor = Color.Transparent

            Dim fromBg As Boolean = (p.Image Is Nothing) OrElse (p.BackgroundImage IsNot Nothing AndAlso FrameCountOf(p.BackgroundImage) > FrameCountOf(p.Image))
            Dim src As Image = If(fromBg, p.BackgroundImage, p.Image)
            If src IsNot Nothing Then
                Dim w As Integer = If(fromBg, p.Width, src.Width)
                Dim h As Integer = If(fromBg, p.Height, src.Height)
                Dim frames = ExtractFrames(src, w, h, 0)
                p.BackgroundImage = Nothing
                If fromBg Then p.ImageAlign = ContentAlignment.MiddleCenter
                RegisterAnimation(p, frames)
            End If
        Next

        PictureBox2.Parent = PictureBox1
        PictureBox2.BackColor = Color.Transparent
        Dim boatSrc As Image = If(PictureBox2.Image IsNot Nothing, PictureBox2.Image, PictureBox2.BackgroundImage)
        If boatSrc IsNot Nothing Then
            Dim boatW As Integer = PictureBox2.Width
            Dim boatH As Integer = PictureBox2.Height
            Dim boatFrames = ExtractFrames(boatSrc, boatW, boatH, BTN_H)
            PictureBox2.Dock = DockStyle.None
            PictureBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            PictureBox2.BackgroundImage = Nothing
            PictureBox2.SizeMode = PictureBoxSizeMode.Normal
            PictureBox2.SetBounds(PictureBox2.Left, PictureBox2.Top, boatW, boatH + BTN_H)
            RegisterAnimation(PictureBox2, boatFrames)
            headroom = BTN_H
        Else
            MessageBox.Show("PictureBox2 has no image (Image or BackgroundImage). Set the boat picture in the designer.")
        End If

        tmrAnim.Interval = ANIM_MS
        tmrAnim.Start()
        tmrMove.Interval = MOVE_MS
        tmrMove.Start()

        For Each x As Button In {btnGo, btnReset}
            x.Parent = PictureBox1
            x.FlatStyle = FlatStyle.Flat
            x.FlatAppearance.BorderSize = 0
            x.UseVisualStyleBackColor = False
            x.BackColor = Color.FromArgb(120, 0, 0, 0)
            x.ForeColor = Color.White
            x.BringToFront()
        Next

        ResetGame()
    End Sub

    Private Function LoadBackgroundGif() As Image
        Dim path As String = System.IO.Path.Combine(Application.StartupPath, "river_background_pixelated.gif")
        If System.IO.File.Exists(path) Then Return Image.FromFile(path)
        Return Nothing
    End Function

    Private Sub Form2_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Dim guard As Integer
        CharClick(chars(0), EventArgs.Empty)
        guard = 0
        Do While IsBusy() AndAlso guard < 1000
            tmrMove_Tick(Nothing, EventArgs.Empty)
            guard += 1
        Loop
        CharClick(chars(0), EventArgs.Empty)
        guard = 0
        Do While IsBusy() AndAlso guard < 1000
            tmrMove_Tick(Nothing, EventArgs.Empty)
            guard += 1
        Loop
        ResetGame()

        PrescaleBackground()
    End Sub

    Private Sub PrescaleBackground()
        Dim old As Image = PictureBox1.Image
        If old Is Nothing Then Return
        Dim w As Integer = PictureBox1.ClientSize.Width
        Dim h As Integer = PictureBox1.ClientSize.Height
        If w <= 0 OrElse h <= 0 Then Return

        Dim frames As List(Of Bitmap)
        Using copy As Image = DirectCast(old.Clone(), Image)
            bgEvery = Math.Max(1, CInt(Math.Round(GifDelayMs(copy) / ANIM_MS)))
            frames = ExtractFrames(copy, copy.Width, copy.Height, 0, False)
        End Using
        If frames.Count < 2 Then Return

        bgFrames = frames
        bgBuffer = New Bitmap(w, h)
        bgIndex = 0
        DrawBackgroundFrame(0)
        PictureBox1.SizeMode = PictureBoxSizeMode.Normal
        PictureBox1.Image = bgBuffer
        old.Dispose()
    End Sub

    Private Sub DrawBackgroundFrame(idx As Integer)
        Using g As Graphics = Graphics.FromImage(bgBuffer)
            g.InterpolationMode = Drawing2D.InterpolationMode.NearestNeighbor
            g.PixelOffsetMode = Drawing2D.PixelOffsetMode.Half
            g.DrawImage(bgFrames(idx), New Rectangle(0, 0, bgBuffer.Width, bgBuffer.Height))
        End Using
        PictureBox1.Invalidate()
    End Sub

    Private Function ExtractFrames(img As Image, destW As Integer, destH As Integer, topPad As Integer, Optional stripWhite As Boolean = True) As List(Of Bitmap)
        Dim list As New List(Of Bitmap)
        Dim fd As New Imaging.FrameDimension(img.FrameDimensionsList(0))
        Dim count As Integer = img.GetFrameCount(fd)
        For f As Integer = 0 To count - 1
            img.SelectActiveFrame(fd, f)
            Dim frame As New Bitmap(destW, destH + topPad)
            Using tmp As New Bitmap(img)
                If stripWhite Then tmp.MakeTransparent(Color.White)
                Using g As Graphics = Graphics.FromImage(frame)
                    g.InterpolationMode = Drawing2D.InterpolationMode.NearestNeighbor
                    g.PixelOffsetMode = Drawing2D.PixelOffsetMode.Half
                    g.DrawImage(tmp, 0, topPad, destW, destH)
                End Using
            End Using
            list.Add(frame)
        Next
        Return list
    End Function

    Private Sub RegisterAnimation(c As Control, frames As List(Of Bitmap), Optional every As Integer = 1)
        SetFrame(c, frames(0))
        If frames.Count > 1 Then
            animFrames(c) = frames
            animIndex(c) = 0
            animEvery(c) = Math.Max(1, every)
        End If
    End Sub

    Private Function FrameCountOf(img As Image) As Integer
        Try
            Return img.GetFrameCount(New Imaging.FrameDimension(img.FrameDimensionsList(0)))
        Catch
            Return 1
        End Try
    End Function

    Private Function GifDelayMs(img As Image) As Integer
        Try
            Dim item = img.GetPropertyItem(&H5100)
            Return Math.Max(10, BitConverter.ToInt32(item.Value, 0) * 10)
        Catch
            Return ANIM_MS
        End Try
    End Function

    Private Sub SetFrame(c As Control, bmp As Bitmap)
        If TypeOf c Is Button Then
            DirectCast(c, Button).Image = bmp
        ElseIf TypeOf c Is PictureBox Then
            DirectCast(c, PictureBox).Image = bmp
        End If
    End Sub

    Private Sub tmrAnim_Tick(sender As Object, e As EventArgs) Handles tmrAnim.Tick
        frameCounter += 1

        If bgFrames IsNot Nothing AndAlso frameCounter Mod bgEvery = 0 Then
            bgIndex = (bgIndex + 1) Mod bgFrames.Count
            DrawBackgroundFrame(bgIndex)
        End If

        For Each c As Control In New List(Of Control)(animFrames.Keys)
            If frameCounter Mod animEvery(c) <> 0 Then Continue For
            Dim frames = animFrames(c)
            animIndex(c) = (animIndex(c) + 1) Mod frames.Count
            SetFrame(c, frames(animIndex(c)))
        Next
    End Sub

    Private Sub ResetGame()
        boatSide = 1
        boatMoving = False
        PictureBox2.Location = New Point(BOAT_RIGHT_X, BOAT_Y - headroom)
        For i As Integer = 0 To 5
            place(i) = 1
            isWalking(i) = False
            seatOf(i) = -1
        Next
        PositionAll()
    End Sub

    Private Sub PositionAll()
        For i As Integer = 0 To 5
            Dim b = chars(i)
            If b.Parent IsNot PictureBox1 Then b.Parent = PictureBox1
            b.Location = If(place(i) = 1, rightPos(i), leftPos(i))
            b.BringToFront()
        Next
    End Sub

    Private Function BoatCount() As Integer
        Dim n As Integer = 0
        For i As Integer = 0 To 5
            If place(i) = 2 Then n += 1
        Next
        Return n
    End Function

    Private Function IsBusy() As Boolean
        If boatMoving Then Return True
        For i As Integer = 0 To 5
            If isWalking(i) Then Return True
        Next
        Return False
    End Function

    Private Function SeatTaken(seat As Integer) As Boolean
        For j As Integer = 0 To 5
            If place(j) = 2 AndAlso seatOf(j) = seat Then Return True
        Next
        Return False
    End Function

    Private Function SeatRel(seat As Integer) As Point
        Return New Point(SEAT_START_X + seat * SEAT_GAP, PictureBox2.Height - BTN_H - SEAT_LIFT)
    End Function

    Private Function SeatAbs(seat As Integer) As Point
        Dim r = SeatRel(seat)
        Return New Point(PictureBox2.Left + r.X, PictureBox2.Top + r.Y)
    End Function

    Private Sub StartWalk(i As Integer, target As Point)
        walkTarget(i) = target
        isWalking(i) = True
        chars(i).BringToFront()
    End Sub

    Private Sub tmrMove_Tick(sender As Object, e As EventArgs) Handles tmrMove.Tick
        If boatMoving Then
            Dim diff As Integer = boatTargetX - PictureBox2.Left
            If Math.Abs(diff) <= BOAT_SPEED Then
                PictureBox2.Left = boatTargetX
                boatMoving = False
                boatSide = 1 - boatSide
                CheckGame()
            Else
                PictureBox2.Left += Math.Sign(diff) * BOAT_SPEED
            End If
        End If

        For i As Integer = 0 To 5
            If isWalking(i) Then
                Dim b = chars(i)
                Dim dx As Double = walkTarget(i).X - b.Left
                Dim dy As Double = walkTarget(i).Y - b.Top
                Dim dist As Double = Math.Sqrt(dx * dx + dy * dy)
                If dist <= WALK_SPEED Then
                    isWalking(i) = False
                    If place(i) = 2 Then
                        b.Parent = PictureBox2
                        b.Location = SeatRel(seatOf(i))
                    Else
                        b.Location = walkTarget(i)
                    End If
                    b.BringToFront()
                Else
                    b.Left += CInt(Math.Round(dx / dist * WALK_SPEED))
                    b.Top += CInt(Math.Round(dy / dist * WALK_SPEED))
                End If
            End If
        Next
    End Sub

    Private Sub CharClick(sender As Object, e As EventArgs)
        If IsBusy() Then Return
        Dim i As Integer = CInt(DirectCast(sender, Button).Tag)
        Dim b As Button = chars(i)

        If place(i) = 2 Then
            Dim absPos As New Point(PictureBox2.Left + b.Left, PictureBox2.Top + b.Top)
            b.Parent = PictureBox1
            b.Location = absPos
            seatOf(i) = -1
            place(i) = boatSide
            StartWalk(i, If(boatSide = 0, leftPos(i), rightPos(i)))
        ElseIf place(i) = boatSide Then
            If BoatCount() >= 2 Then
                MessageBox.Show("The boat only holds 2!", "Boat full")
                Return
            End If

            Dim seat As Integer = If(SeatTaken(0), 1, 0)
            seatOf(i) = seat
            place(i) = 2
            StartWalk(i, SeatAbs(seat))
        Else
            MessageBox.Show("The boat is on the other side.", "Can't board")
        End If
    End Sub

    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click
        If IsBusy() Then Return
        If BoatCount() = 0 Then
            MessageBox.Show("Someone must row the boat!", "Empty boat")
            Return
        End If
        boatTargetX = If(boatSide = 0, BOAT_RIGHT_X, BOAT_LEFT_X)
        boatMoving = True
    End Sub

    Private Sub CheckGame()
        Dim pL, dL, pR, dR As Integer
        For i As Integer = 0 To 5
            Dim onLeft As Boolean = (place(i) = 0) OrElse (place(i) = 2 AndAlso boatSide = 0)
            If i < 3 Then
                If onLeft Then pL += 1 Else pR += 1
            Else
                If onLeft Then dL += 1 Else dR += 1
            End If
        Next

        If (pL > 0 AndAlso dL > pL) OrElse (pR > 0 AndAlso dR > pR) Then
            MessageBox.Show("The demons outnumbered the priests... GAME OVER!", "You lose")
            ResetGame()
        ElseIf pL = 3 AndAlso dL = 3 Then
            MessageBox.Show("Everyone crossed safely! YOU WIN!", "Victory")
            ResetGame()
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        ResetGame()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim form51 As New Form51
        form51.Show()
        Me.Hide()

    End Sub
End Class