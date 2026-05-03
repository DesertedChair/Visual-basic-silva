Imports System.Reflection

Public Class frmEND_6

    Dim Counter As Integer = 0

    Private Sub frmEND_6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEND6Dialog.Show()
            btnNextStart.Hide()

            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEND6_Click(sender As Object, e As EventArgs) Handles btnNextEND6.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "She's still young, she's innocent. She does not need to be involved any further."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "It's time to leave."
        ElseIf Counter = 3 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "--------------------Incident Report--------------------"
        ElseIf Counter = 4 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "An unnamed village have a series of cases where travellers passing have gone missing."
        ElseIf Counter = 5 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Most of the missing peoples bodies were never found but,"
        ElseIf Counter = 6 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "there are very few instances where some mangled bodies were found which alarmed the people of the village."
        ElseIf Counter = 7 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The village is not exactly what you would call a frontier, but is near the road heading to one."
        ElseIf Counter = 8 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "The village does receive a fair amount of people passing by every now and then but most avoid it for now."
        ElseIf Counter = 9 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "The kingdoms' soldiers that were dispatched have arrived."
        ElseIf Counter = 10 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Most of the villagers are currently missing or have now been found dead."
        ElseIf Counter = 11 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "The cause of deaths were most likely due to multiple slashing and stabbing wounds."
        ElseIf Counter = 12 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "The perpetrator has still not been found."
        ElseIf Counter = 13 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "There are talks of whether the previous missing person cases and this series of murder are related."
        ElseIf Counter = 14 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "We are considering the possibility of both being done by the same person or group."
        ElseIf Counter = 15 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "But as of now, another case has been added and more work needs to be done."
        ElseIf Counter >= 16 Then
            frmGame_Start.txtGameOver.Text = 6
            frmGameOver.Show()
            Me.Close()
        End If
    End Sub
End Class