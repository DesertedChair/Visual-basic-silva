Public Class frmEND_4

    Dim Counter As Integer = 0

    Private Sub frmEND_4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Counter = 0
        If frmGame_Start.txtNight.Text = 0 Then
            picEND4BG.Show()
            picEND4NightBG.Hide()
        End If
        If frmGame_Start.txtNight.Text = 1 Then
            picEND4NightBG.Show()
            picEND4BG.Hide()
        End If
    End Sub

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEND4Dialog.Show()
            btnNextStart.Hide()

            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEND4_Click(sender As Object, e As EventArgs) Handles btnNextEND4.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "The Baker and the Innkeeper. I may have found the perpetrators behind the missing people."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "And if what I think is true, then they are irredeemable bastards that needs to be apprehended quickly."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "I need to let the knights know of this,"
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "especially since there is the possibility that those 2 are not the only people involved."
        ElseIf Counter = 5 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Days later, after arriving at the nearest city. I informed the city of my findings."
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Not long after, they sent soldiers towards the village to apprehend the Baker and the Innkeeper."
        ElseIf Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "No other people were taken in except those 2. Thus, bringing this case to a close."
        ElseIf Counter = 8 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "... or so I thought."
        ElseIf Counter = 9 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Weeks later, word came in that the village chief was found dead."
        ElseIf Counter = 10 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "A few other men from the village have apparently gone missing."
        ElseIf Counter = 11 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Was I wrong in accusing the Baker and the Innkeeper?"
        ElseIf Counter = 12 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "...No."
        ElseIf Counter = 13 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "No matter how I think about it. Those 2 were clearly dangerous fellows."
        ElseIf Counter = 14 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Then, that begs the question. Did I overlook someone?"
        ElseIf Counter = 15 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "..."
        ElseIf Counter = 16 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "Well, there's no point in further thought. I no longer have plans of returning there."
        ElseIf Counter = 17 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "I don't think there was anything more I could have done."
        ElseIf Counter = 18 Then
            lblStart2ndLine.ForeColor = Color.Red
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "No sane person could have possibly survive that village while uncovering its mystery."
        ElseIf Counter = 19 Then
            lblStart2ndLine.ForeColor = Color.Black
            frmGame_Start.txtGameOver.Text = 4
            frmGameOver.Show()
            Me.Close()
        End If
    End Sub
End Class