Public Class frmChoice

    Dim Counter As Integer = 0

    Private Sub frmChoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If frmGame_Start.txtNight.Text = 0 Then
            picVillageEntranceBG.Show()
            picVillageEntranceNightBG.Hide()
        End If
        If frmGame_Start.txtNight.Text = 1 Then
            picVillageEntranceNightBG.Show()
            picVillageEntranceBG.Hide()
        End If
    End Sub

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpChoiceDialog.Show()
            btnNextStart.Hide()

            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextChoice_Click(sender As Object, e As EventArgs) Handles btnNextChoice.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "...It seems you've done it."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "As I thought. You have the same look on your eyes as me."
        ElseIf Counter = 3 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "What... are you talking about?"
        ElseIf Counter = 4 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "You can see it too right? The villages true colors. The facade crafted by the village to entice it's victims."
        ElseIf Counter = 5 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The false sense peace. The souls haunting this place in their regret."
        ElseIf Counter = 6 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "To satisfy their own greed. They are capable of the most horrible of deeds."
        ElseIf Counter = 7 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "It's lavish built on top of the dead. That is why you killed them ...right?"
        ElseIf Counter = 8 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "I'm glad you feel the same way. I've never met someone so similar to me."
        ElseIf Counter = 9 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "I came here to finally end the source of this madness. As someone who is already involved."
        ElseIf Counter = 10 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Would you like to partake in it? I have a feeling I could finally succeed with your help."

            btnAgree.Show()
            btnRefuse.Show()
        End If
    End Sub

    Private Sub btnAgree_Click(sender As Object, e As EventArgs) Handles btnAgree.Click
        lblStart1stLine.Show()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        lblSpeaker.Show()
        lblSpeaker.Text = "Red Hood"
        lblStart1stLine.Text = "...*smiles*"

        frmEND_7.Show()
        Me.Close()
    End Sub

    Private Sub btnRefuse_Click(sender As Object, e As EventArgs) Handles btnRefuse.Click
        lblStart1stLine.Show()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        lblSpeaker.Show()
        lblSpeaker.Text = "Red Hood"
        lblStart1stLine.Text = "A shame..."

        frmVillage_Entrance.Show()
        Me.Close()
    End Sub
End Class