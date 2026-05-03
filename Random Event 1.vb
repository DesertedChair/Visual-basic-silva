Public Class frmRandom_Event_1
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEvent1Dialog.Show()
            btnNextEvent1.Show()
            btnNextStart.Hide()
            btnAssist.Hide()
            btnCallout.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEvent1_Click(sender As Object, e As EventArgs) Handles btnNextEvent1.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent1Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "A scene of terror unfolds. A man, whoose face shrouded in shadows,"
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "drags his victim towards a darkened alley, a corner where the light dared not penetrate."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Cries for help echoes through the narrow streets. He kicked and thrashed,"
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "his efforts fueled by sheer desperation as he tried to break free."
        ElseIf Counter >= 5 Then
            grpChoice.Show()
            Counter = 0
        End If
    End Sub

    Private Sub cmdAssist_Click(sender As Object, e As EventArgs) Handles cmdAssist.Click
        grpEvent1Dialog.Show()
        grpChoice.Hide()
        lblStart1stLine.Show()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        btnNextEvent1.Hide()
        btnNextStart.Hide()
        btnAssist.Show()
        btnCallout.Hide()

        Counter = 0
    End Sub

    Private Sub btnAssist_Click(sender As Object, e As EventArgs) Handles btnAssist.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent1Dialog.Show()
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You chase them as the man drags the other into a corner."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "But upon turning, there was no one there, only a dead end"
            If frmGame_Start.txtSanity.Text >= 20 Then
                frmGame_Start.txtSanity.Text -= 20
            End If
        ElseIf Counter >= 3 Then
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub

    Private Sub cmdCallout_Click(sender As Object, e As EventArgs) Handles cmdCallout.Click
        grpEvent1Dialog.Show()
        grpChoice.Hide()
        lblStart1stLine.Hide()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        btnNextEvent1.Hide()
        btnNextStart.Hide()
        btnAssist.Hide()
        btnCallout.Show()

        Counter = 0
    End Sub

    Private Sub btnCallout_Click(sender As Object, e As EventArgs) Handles btnCallout.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent1Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You call the attention of other people."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The villagers passed by, oblivious to the occurence,"
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "their laughter and chatter continues,"
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "The villagers passed by, oblivious to the occurence,"
        ElseIf Counter = 5 Then
            grpEvent1Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "as if they do not see the struggle happening just beyond their sight."
            If frmGame_Start.txtSanity.Text >= 5 Then
                frmGame_Start.txtSanity.Text -= 5
            End If
        ElseIf Counter >= 6 Then
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub
End Class