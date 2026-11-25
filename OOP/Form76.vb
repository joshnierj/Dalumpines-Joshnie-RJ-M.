Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

Public Class Form76

    Private Const LANE_COUNT As Integer = 4
    Private Const START_LANE As Integer = 1
    Private Const LANE_SPACING As Integer = 106

    Private Class Vehicle
        Public X As Single
        Public Y As Integer
        Public Width As Integer
        Public Height As Integer
        Public Kind As Integer     ' 0 = car, 1 = truck, 2 = cone
        Public Speed As Single     ' extra speed toward the player
        Public Body As Color
        Public Lane As Integer

        Public Function Bounds() As Rectangle
            Return New Rectangle(CInt(X), Y, Width, Height)
        End Function
    End Class

    Private lanes(LANE_COUNT - 1) As Integer
    Private currentLane As Integer = START_LANE
    Private startX As Single
    Private carX As Single
    Private carSpeed As Single
    Private distance As Single
    Private scrollX As Single
    Private roadSource As Image
    Private roadTile As Bitmap
    Private carImage As Image
    Private vehicles As New List(Of Vehicle)
    Private spawnCountdown As Integer
    Private racing As Boolean
    Private rnd As New Random()
    Private ReadOnly carColors() As Color = {Color.DodgerBlue, Color.ForestGreen, Color.Orange,
                                             Color.MediumPurple, Color.Gold, Color.White,
                                             Color.Teal, Color.HotPink}

    '------------------------------------------------------------
    ' Startup
    '------------------------------------------------------------
    Private Sub Form76_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        GameTimer.Interval = 20

        roadSource = PictureBox1.BackgroundImage

        ' Copy the car image so hiding the button can't dispose it
        If btnCar.Image IsNot Nothing Then
            carImage = CType(btnCar.Image.Clone(), Image)
        ElseIf btnCar.BackgroundImage IsNot Nothing Then
            carImage = CType(btnCar.BackgroundImage.Clone(), Image)
        End If

        ' The road draws the car, so hide the button
        btnCar.Image = Nothing
        btnCar.Text = ""
        btnCar.Visible = False

        ' Make sure the car has a usable size
        If btnCar.Width < 20 OrElse btnCar.Height < 20 Then
            btnCar.Size = New Size(108, 68)
        End If

        Dim startTop As Integer = btnCar.Top - PictureBox1.Top
        For i As Integer = 0 To LANE_COUNT - 1
            lanes(i) = startTop + (i - START_LANE) * LANE_SPACING
        Next

        startX = btnCar.Left - PictureBox1.Left
        BuildRoadTile()
        ResetRace()
    End Sub

    '------------------------------------------------------------
    ' Make one road tile that can be repeated sideways forever
    '------------------------------------------------------------
    Private Sub BuildRoadTile()
        If roadTile IsNot Nothing Then roadTile.Dispose()
        roadTile = Nothing
        If roadSource Is Nothing Then Return

        Dim h As Integer = PictureBox1.Height
        Dim w As Integer = CInt(roadSource.Width * (h / CDbl(roadSource.Height)))
        roadTile = New Bitmap(w, h)
        Using g As Graphics = Graphics.FromImage(roadTile)
            g.DrawImage(roadSource, 0, 0, w, h)
        End Using
    End Sub

    '------------------------------------------------------------
    ' Put the game back to the start
    '------------------------------------------------------------
    Private Sub ResetRace()
        GameTimer.Stop()
        racing = False
        carX = startX
        carSpeed = 3.0F
        distance = 0
        scrollX = 0
        currentLane = START_LANE
        vehicles.Clear()
        spawnCountdown = 40
        PictureBox1.Invalidate()
        Me.Text = "Click the car to start!"
    End Sub

    '------------------------------------------------------------
    ' Start the drive (called when the car is clicked)
    '------------------------------------------------------------
    Private Sub StartRace()
        If racing Then Return
        ResetRace()
        racing = True
        GameTimer.Start()
        Me.Text = "Driving! Up/Down to change lanes"
    End Sub

    Private Sub PictureBox1_MouseClick(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseClick
        Dim carArea As New Rectangle(CInt(carX), lanes(currentLane), btnCar.Width, btnCar.Height)
        If carArea.Contains(e.Location) Then StartRace()
    End Sub

    '------------------------------------------------------------
    ' Lane changes (works even when the form has focus)
    '------------------------------------------------------------
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If racing Then
            If keyData = Keys.Up OrElse keyData = Keys.W Then
                ChangeLane(-1)
                Return True
            ElseIf keyData = Keys.Down OrElse keyData = Keys.S Then
                ChangeLane(1)
                Return True
            End If
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub ChangeLane(direction As Integer)
        Dim newLane As Integer = currentLane + direction
        If newLane >= 0 AndAlso newLane < LANE_COUNT Then
            currentLane = newLane
            PictureBox1.Invalidate()
        End If
    End Sub

    '------------------------------------------------------------
    ' Game loop
    '------------------------------------------------------------
    Private Sub GameTimer_Tick(sender As Object, e As EventArgs) Handles GameTimer.Tick
        If Not racing Then Return

        ' Speed up slowly, and scroll the road to match
        carSpeed = Math.Min(8.0F, carSpeed + 0.002F)
        distance += carSpeed
        scrollX += carSpeed
        If roadTile IsNot Nothing Then
            Do While scrollX >= roadTile.Width
                scrollX -= roadTile.Width
            Loop
        End If

        ' Spawn new traffic
        spawnCountdown -= 1
        If spawnCountdown <= 0 Then
            SpawnVehicle()
            spawnCountdown = rnd.Next(25, 55)
        End If

        ' Move traffic toward the player
        For i As Integer = vehicles.Count - 1 To 0 Step -1
            Dim v As Vehicle = vehicles(i)
            v.X -= carSpeed + v.Speed
            If v.X + v.Width < 0 Then vehicles.RemoveAt(i)
        Next

        ' Crash check
        Dim carRect As Rectangle = GetCarRect()
        For Each v As Vehicle In vehicles
            If carRect.IntersectsWith(v.Bounds()) Then
                Crash()
                Return
            End If
        Next

        PictureBox1.Invalidate()
        Me.Text = "Distance: " & CInt(distance / 10) & " m   |   Up/Down to change lanes"
    End Sub

    Private Function GetCarRect() As Rectangle
        Return New Rectangle(CInt(carX) + 6, lanes(currentLane) + 6, btnCar.Width - 12, btnCar.Height - 12)
    End Function

    '------------------------------------------------------------
    ' Create a random obstacle: car, truck, or cone
    '------------------------------------------------------------
    Private Sub SpawnVehicle()
        Dim lane As Integer = rnd.Next(LANE_COUNT)

        ' Don't place a vehicle right on top of another one in the same lane
        For Each other As Vehicle In vehicles
            If other.Lane = lane AndAlso other.X > PictureBox1.Width - 200 Then Return
        Next

        Dim v As New Vehicle()
        v.Lane = lane
        Dim roll As Integer = rnd.Next(10)

        If roll < 6 Then
            v.Kind = 0
            v.Width = 80
            v.Height = 56
            v.Speed = rnd.Next(2, 5)
            v.Body = carColors(rnd.Next(carColors.Length))
            v.Y = lanes(lane) + 8
        ElseIf roll < 8 Then
            v.Kind = 1
            v.Width = 130
            v.Height = 62
            v.Speed = 1
            v.Body = If(rnd.Next(2) = 0, Color.Silver, Color.Maroon)
            v.Y = lanes(lane) + 4
        Else
            v.Kind = 2
            v.Width = 26
            v.Height = 26
            v.Speed = 0
            v.Body = Color.Orange
            v.Y = lanes(lane) + 17
        End If

        v.X = PictureBox1.Width
        vehicles.Add(v)
    End Sub

    '------------------------------------------------------------
    ' Drawing: road, traffic, then the player's car
    '------------------------------------------------------------
    Private Sub PictureBox1_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox1.Paint
        Dim g As Graphics = e.Graphics

        If roadTile IsNot Nothing Then
            Using tb As New TextureBrush(roadTile)
                tb.TranslateTransform(-scrollX, 0)
                g.FillRectangle(tb, 0, 0, PictureBox1.Width, PictureBox1.Height)
            End Using
        Else
            g.Clear(Color.DimGray)
        End If

        For Each v As Vehicle In vehicles
            DrawVehicle(g, v)
        Next

        ' The player's car
        Dim carRect As New Rectangle(CInt(carX), lanes(currentLane), btnCar.Width, btnCar.Height)
        If carImage IsNot Nothing Then
            g.DrawImage(carImage, carRect)
        Else
            ' Fallback: a red box, so you can see where the car is
            g.FillRectangle(Brushes.Red, carRect)
            g.DrawRectangle(Pens.Black, carRect)
        End If
    End Sub



    Private Sub DrawVehicle(g As Graphics, v As Vehicle)
        Dim r As Rectangle = v.Bounds()

        If v.Kind = 2 Then
            ' Traffic cone
            Dim pts() As Point = {New Point(r.X + r.Width \ 2, r.Y),
                                  New Point(r.Right, r.Bottom),
                                  New Point(r.X, r.Bottom)}
            g.FillPolygon(Brushes.Orange, pts)
            g.FillRectangle(Brushes.White, r.X + 5, r.Y + r.Height \ 2, r.Width - 10, 4)
            g.FillRectangle(Brushes.Black, r.X - 3, r.Bottom - 3, r.Width + 6, 3)
            Return
        End If

        ' Body
        Using b As New SolidBrush(v.Body)
            g.FillRectangle(b, r)
        End Using
        g.DrawRectangle(Pens.Black, r)

        ' Wheels (top and bottom)
        g.FillRectangle(Brushes.Black, r.X + 10, r.Y - 4, 14, 6)
        g.FillRectangle(Brushes.Black, r.Right - 24, r.Y - 4, 14, 6)
        g.FillRectangle(Brushes.Black, r.X + 10, r.Bottom - 2, 14, 6)
        g.FillRectangle(Brushes.Black, r.Right - 24, r.Bottom - 2, 14, 6)

        If v.Kind = 1 Then
            ' Truck: cab at the front (left), cargo box behind it
            g.FillRectangle(Brushes.LightBlue, r.X + 4, r.Y + 6, 26, r.Height - 12)
            g.DrawRectangle(Pens.Black, r.X + 36, r.Y + 6, r.Width - 46, r.Height - 12)
        Else
            ' Car: windshield at the front, rear window behind
            g.FillRectangle(Brushes.LightCyan, r.X + 10, r.Y + 8, r.Width \ 4, r.Height - 16)
            g.FillRectangle(Brushes.DimGray, r.X + r.Width \ 2, r.Y + 10, r.Width \ 4, r.Height - 20)
        End If

        ' Headlights on the front
        g.FillRectangle(Brushes.Yellow, r.X, r.Y + 6, 4, 6)
        g.FillRectangle(Brushes.Yellow, r.X, r.Bottom - 12, 4, 6)
    End Sub

    '------------------------------------------------------------
    ' Game over
    '------------------------------------------------------------
    Private Sub Crash()
        racing = False
        GameTimer.Stop()
        Dim finalDistance As Integer = CInt(distance / 10)
        MessageBox.Show("You crashed after " & finalDistance & " m! Click the car to try again.",
                        "Racing Game", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        ResetRace()
    End Sub

End Class