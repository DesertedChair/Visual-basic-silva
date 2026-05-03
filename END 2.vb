Imports System.Reflection
Public Class frmEND_2

    Dim Counter As Integer = 0
    Private Sub frmEND_2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If frmGame_Start.txtNight.Text = 0 Then
            picForest2BG.Show()
            picForest2NightBG.Hide()
        End If
        If frmGame_Start.txtNight.Text = 1 Then
            picForest2NightBG.Show()
            picForest2BG.Hide()
        End If
    End Sub

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEND2Dialog.Show()
            btnDialog.Show()
            btnNextStart.Hide()

            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnDialog_Click(sender As Object, e As EventArgs) Handles btnDialog.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You went to the marked spot in the forest."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "It was a secluded area a fair way from the forest entrance."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "There are several mounds on the ground that appear to be used to bury something."
        ElseIf Counter = 4 Then
            grpEND2Dialog.Show()
            grpEND2Dialog.BringToFront()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "The soil in these mounds are easier to dig out, which gives the idea that these were man-made"
        ElseIf Counter = 5 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "..."
        ElseIf Counter = 6 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "You seem to hit something."
            grpEND2Dialog.Show()
        ElseIf Counter = 7 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You use your hands to quickly uncover it."
        ElseIf Counter = 8 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "..."
        ElseIf Counter = 9 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "It was a half-decomposed arm."
        ElseIf Counter = 10 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "All these mounds might have people buried underneath."
        ElseIf Counter = 11 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "This place does not certainly seem to be a cemetery."
        ElseIf Counter = 12 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "It might have a connection to the unnatural amount of riches hidden at the inn."
        ElseIf Counter = 13 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "But it's no good, It's tiring digging up this mound. I need to rest before I think this through."
        ElseIf Counter = 14 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Because of your exhaustion, you decide to walk back to the village."
        ElseIf Counter = 15 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "*Thud*"
        ElseIf Counter = 16 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Something hit the back of your head. Which made you fall unconscious."
        ElseIf Counter = 17 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Inn Keeper"
            lblStart1stLine.Text = "That was a close one. I can't have this guy go ahead start yapping. It's bad for business"
        ElseIf Counter = 18 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Now, how do I dispose of this body."
        ElseIf Counter >= 19 Then
            frmGame_Start.txtGameOver.Text = 2
            frmGameOver.Show()
            Me.Close()
        End If
    End Sub
End Class