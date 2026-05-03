Imports System.Reflection

Public Class frmEND_5

    Private Sub frmEND_5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Counter = 0
        If frmGame_Start.txtNight.Text = 0 Then
            picPlazaBG.Show()
            picPlazaNightBG.Hide()
        End If
        If frmGame_Start.txtNight.Text = 1 Then
            picPlazaNightBG.Show()
            picPlazaBG.Hide()
        End If
    End Sub

    Dim Counter As Integer = 0
    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEND5Dialog.Show()
            btnNextStart.Hide()

            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEND5_Click(sender As Object, e As EventArgs) Handles btnNextEND5.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "Oops, my hand slipped again. AHA↗HA↘HA↗."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "I should really be more careful. This should go deeper."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "*Stab*"
            Stab.Play()
        ElseIf Counter = 4 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.ForeColor = Color.Red
            lblStart1stLine.Text = "[Little Girl has died]"
        ElseIf Counter = 5 Then
            lblStart1stLine.ForeColor = Color.Black

            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "It can't be helped, she'll eventually grow up to be like those monsters."
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Now this whole village feels a lot more cleaner."
        ElseIf Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "AHA↗HA↘HA↗"
        ElseIf Counter = 8 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "AHA↗HA↘HA↗"
        ElseIf Counter = 9 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "--------------------Incident Report--------------------"
        ElseIf Counter = 10 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "An unnamed village have a series of cases where travellers passing have gone missing."
        ElseIf Counter = 11 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Most of the missing peoples bodies were never found but,"
        ElseIf Counter = 12 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "there are very few instances where some mangled bodies were found which alarmed the people of the village."
        ElseIf Counter = 13 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The village is not exactly what you would call a frontier, but is near the road heading to one."
        ElseIf Counter = 14 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "The village does receive a fair amount of people passing by every now and then but most avoid it for now."
        ElseIf Counter = 15 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "The kingdoms' soldiers that were dispatched have arrived."
        ElseIf Counter = 16 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Most of the villagers are currently missing or have now been found dead."
        ElseIf Counter = 17 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The cause of deaths were most likely due to multiple slashing and stabbing wounds."
        ElseIf Counter = 18 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "A person suspected to be the perpetrator was taken into custody."
        ElseIf Counter = 19 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "He was found laying on top of the corpses silently laughing by himself"
        ElseIf Counter = 20 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "He will be taken back to the capital for questioning."
        ElseIf Counter = 21 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Though that is believed to be difficult as he seems to be mentally ill."
        ElseIf Counter >= 22 Then
            frmGame_Start.txtGameOver.Text = 5
            frmGameOver.Show()
            Me.Close()
        End If
    End Sub

    Private Sub picPlazaBG_Click(sender As Object, e As EventArgs) Handles picPlazaBG.Click

    End Sub

    Private Sub picPlazaNightBG_Click(sender As Object, e As EventArgs) Handles picPlazaNightBG.Click

    End Sub
End Class