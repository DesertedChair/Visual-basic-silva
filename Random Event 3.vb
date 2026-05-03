Public Class frmRandom_Event_3
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        txtTimerEvent3.Text = 0
        txtTimerExit.Text = 0
        If Counter = 1 Then
            grpEvent3Dialog.Show()
            btnNextEvent3.Show()
            btnNextStart.Hide()
            btnHouse.Hide()
            btnShops.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEvent3_Click(sender As Object, e As EventArgs) Handles btnNextEvent3.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent3Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "In tranquility of the night, amidst the deady silence of the village,"
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "a faint sound pierced the stillness—a baby's cry, soft and plaintive, drifting on the breeze like a haunting melody."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "You stopped foe a while to listen, but you cannot quite figure out where it's coming from."
        ElseIf Counter >= 4 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdLookHouse_Click(sender As Object, e As EventArgs) Handles cmdLookHouse.Click
        grpEvent3Dialog.Show()
        grpChoice.Hide()
        lblStart1stLine.Hide()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        btnNextEvent3.Hide()
        btnNextStart.Hide()
        btnHouse.Show()
        btnShops.Hide()

        Counter = 0
    End Sub

    Private Sub btnHouse_Click(sender As Object, e As EventArgs) Handles btnHouse.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent3Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "With each turn of a corner, the elusive sound seemed to slip further from you."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The sounds source remains elusive, shifting and echoing through the village like a ghostly whisper."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "you look around for a while, but the sound does not feel any farther or nearer,"
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "you decide to return and give up"
            If frmGame_Start.txtFood.Text <= 95 Then
                frmGame_Start.txtSanity.Text += 5
            End If
        ElseIf Counter >= 5 Then
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub

    Private Sub cmdLookShops_Click(sender As Object, e As EventArgs) Handles cmdLookShops.Click
        grpEvent3Dialog.Show()
        grpChoice.Hide()
        lblStart1stLine.Hide()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        btnNextEvent3.Hide()
        btnNextStart.Hide()
        btnHouse.Hide()
        btnShops.Show()

        Counter = 0
    End Sub

    Private Sub btnShops_Click(sender As Object, e As EventArgs) Handles btnShops.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent3Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "you searched around the local shops, As you begin your search, the cry seemed to grow louder,"
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "but the sound does not feel any farther or nearer,"
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "you finally passed by the butcher shop, the sound becomes clearer."
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "You try to search around its vicinity, eventually leading near the window."
        ElseIf Counter >= 5 Then
            grpEvent3Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You peer inside..."
            picButcheryBG.Show()
            picButcheryBG.BringToFront()
            picEvent3BG.Hide()
            TimerEvent3.Start()
        End If
    End Sub

    Private Sub TimerEvent3_Tick(sender As Object, e As EventArgs) Handles TimerEvent3.Tick
        txtTimerEvent3.Text = txtTimerEvent3.Text + 1
        If txtTimerEvent3.Text = 3 Then
            picButcheryBG.Hide()
            picEvent3BG.Show()
            grpChoice.Hide()
            grpEvent3Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You only see slaughtered pigs and piglets(?) hanging"
            TimerExit.Start()
        End If

        If frmGame_Start.txtFood.Text <= 95 Then
            frmGame_Start.txtSanity.Text += 5
        End If
    End Sub

    Private Sub TimerExit_Tick(sender As Object, e As EventArgs) Handles TimerExit.Tick
        txtTimerExit.Text = txtTimerExit.Text + 1
        If txtTimerExit.Text = 2 Then
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub
End Class