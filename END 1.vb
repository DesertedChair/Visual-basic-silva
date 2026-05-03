Imports System.Reflection

Public Class frmEND_1

    Dim Counter As Integer = 0
    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpBakeryDialog.Show()
            btnNextStart.Hide()

            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextBaker_Click(sender As Object, e As EventArgs) Handles btnNextBaker.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Remembering the scene at the Back Room. You feel sickend, nauseous at the thought of eating that stuff."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The people missing, as well as the mangled remains may have been here all along."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Inside you... inside everyone."
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "But at the same time, you may have found the perpetrator for the missing people,"
        ElseIf Counter = 5 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "you need more information on how the baker does it."
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "You decide to confront the baker and talk to him directly."
        ElseIf Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "But discretion is key, it won't do to have him notice that you suspect him."
        ElseIf Counter = 8 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "And so goes why you speak to him right now."
        ElseIf Counter = 9 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Baker"
            lblStart1stLine.Text = "It's a bit odd of you, to suddenly want to talk to me alone, are there any problems?"
            picBakerBG.Show()
            picBakeryBG.Hide()
        ElseIf Counter = 10 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "Oh, it's nothing. The stuff you bake just tastes so good, it made me wonder how they are made."
        ElseIf Counter = 11 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Baker"
            lblStart1stLine.Text = "In that case, why don't you come inside and let's talk about it over some snacks?"
        ElseIf Counter = 12 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Biscuits were prepared on a table."
        ElseIf Counter = 13 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "...*bite*"
        ElseIf Counter = 14 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "They taste fine."
        ElseIf Counter = 15 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "Now, as I was say-"
        ElseIf Counter = 16 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "(Huh? suddenly I feel sleepy)"
        ElseIf Counter = 17 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "*thud*"
        ElseIf Counter = 18 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Baker"
            lblStart1stLine.Text = "It finally kicked in at last."
        ElseIf Counter = 19 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "That damn bastard sure did snoop around quite a bit. I can't let him wander around any longer"
        ElseIf Counter = 20 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Well then, now that I got my hands on some fresh ingredients. what pastry should I bake next?"
        ElseIf Counter >= 21 Then
            frmGame_Start.txtGameOver.Text = 1
            frmGameOver.Show()
            Me.Close()
        End If
    End Sub
End Class