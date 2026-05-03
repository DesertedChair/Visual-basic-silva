Public Class frmRandom_Event_2

    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        txtEvent2Timer.Text = 0
        txtEvent2Timer2.Text = 0
        txtTimerExit.Text = 0
        If Counter = 1 Then
            grpEvent2Dialog.Show()
            btnNextEvent2.Show()
            btnNextStart.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEvent2_Click(sender As Object, e As EventArgs) Handles btnNextEvent2.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent2Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Your vision dims. You noticed all other people in sight were gone."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "A strange man is standing still, grinning silently while facing your direction."
        ElseIf Counter = 3 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdLookBack_Click(sender As Object, e As EventArgs) Handles cmdLookBack.Click
        grpEvent2Dialog.Hide()
        grpChoice.Hide()
        TimerEvent2.Start()
        picBlackBG.Show()
        picEvent2BG.Hide()
        picEvent2ScareBG.Hide()
    End Sub

    Private Sub cmdDontLookBack_Click(sender As Object, e As EventArgs) Handles cmdDontLookBack.Click
        grpEvent2Dialog.Hide()
        grpChoice.Hide()
        Timer2Event2.Start()
        picEvent2ScareBG.Show()
        picEvent2BG.Hide()
        Event2Jump.Play()

        If frmGame_Start.txtSanity.Text >= 15 Then
            frmGame_Start.txtSanity.Text -= 15
        End If
    End Sub

    Private Sub TimerEvent2_Tick(sender As Object, e As EventArgs) Handles TimerEvent2.Tick
        txtEvent2Timer.Text = txtEvent2Timer.Text + 1
        If txtEvent2Timer.Text = 3 Then
            picEvent2PlainBG.Show()
            picEvent2BG.Hide()
            picBlackBG.Hide()
            grpChoice.Hide()
            grpEvent2Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "He's gone."
            TimerExit.Start()
        End If
    End Sub

    Private Sub Timer2Event2_Tick(sender As Object, e As EventArgs) Handles Timer2Event2.Tick
        txtEvent2Timer2.Text = txtEvent2Timer2.Text + 1
        If txtEvent2Timer2.Text = 10 Then
            picEvent2BG.Hide()
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub

    Private Sub TimerExit_Tick(sender As Object, e As EventArgs) Handles TimerExit.Tick
        txtTimerExit.Text = txtTimerExit.Text + 1
        If txtTimerExit.Text = 3 Then
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub


End Class