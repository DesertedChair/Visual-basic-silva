Imports System.Reflection
Public Class frmEND_3

    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEND3Dialog.Show()
            btnNextStart.Hide()

            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEND3_Click(sender As Object, e As EventArgs) Handles btnNextEND3.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "It's been a while since you've been hearing some footsteps"
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "As you traverse the forest with cautious steps, a sense of unease dawns over you."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Glancing over your shoulder,"
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "a flicker of movement catching your eye—a fleeting glimpse of something dark and sinister lurking among the trees."
        ElseIf Counter = 5 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Heart pounding, you quicken your pace."
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "But no matter how fast you ran, the sense of being followed persisted, a chilling presence approaches."
        ElseIf Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "And then, without warning, an attack came—a flash of fur and fangs, as a wolf lunged from the underbrush,"
        ElseIf Counter = 8 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "its eyes gleaming with hunger and malice."
        ElseIf Counter = 9 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You stumbled backward, heart racing as you fumble for a weapon, but it was too late."
        ElseIf Counter = 10 Then
            picWolfBG.Show()
            picEnd3BG.Hide()
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "With a fierce snarl, the wolf pounced, its jaws closing around your arm with bone-crushing force."
        ElseIf Counter = 11 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Pain seared through your veins, hot and agonizing, cries born out from terror and desperation."
        ElseIf Counter = 12 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "Frantically, you fought back, kicking and thrashing, but the wolf was relentless,"
        ElseIf Counter = 13 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "its primal instincts driving it forward in a frenzy of bloodlust. With each savage bite,"
        ElseIf Counter = 14 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "you felt your strength waning, your vision narrows to the sharp searing pain of teeth and claws."
        ElseIf Counter = 15 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Untill eventually, your hand falls lifeless."
        ElseIf Counter >= 16 Then
            frmGame_Start.txtGameOver.Text = 3
            frmGameOver.Show()
            Me.Close()
        End If
    End Sub
End Class