Public Class frmEND_7

    Dim Counter As Integer = 0
    Private Sub frmEND_7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            grpEND7Dialog.Show()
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
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "So what's your plan."
        ElseIf Counter = 2 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "We'll start with the village chief. This village has been worshipping the 'Great Forest Spirit'"
        ElseIf Counter = 3 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Since a long time ago. And during the recession, when this village has experienced poverty,"
        ElseIf Counter = 4 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "They offered people as sacrifice to the forest spirits by banishing them into the forest."
        ElseIf Counter = 5 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "My family was one of such sacrifices. I did not take long for them to succumb to death."
        ElseIf Counter = 6 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "That makes the Village Chief as the target."
        ElseIf Counter = 7 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Lets wait till midnight."
        ElseIf Counter = 8 Then
            frmGame_Start.txtNight.Text = 1

            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "..."
        ElseIf Counter = 9 Then
            picEND7VCHBG.Show()
            picVillageEntranceBG.Hide()
            picVillageEntranceNightBG.Hide()
            picHunterHutBG.Hide()
            picOutsideBG.Hide()
            picForestEND7BG.Hide()

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "The doors locked."
        ElseIf Counter = 10 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "Of course it is. Let me try."
        ElseIf Counter = 11 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "..."
        ElseIf Counter = 12 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "It opened."
        ElseIf Counter = 13 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "You sure seem knowledgeable about this."
        ElseIf Counter = 14 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "The village chief seems to be sound asleep. but his eyes opened when we got closer."
        ElseIf Counter = 15 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Village Chief"
            lblStart1stLine.Text = "Who ar-mmgh!"
        ElseIf Counter = 16 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "Quiet old man."
        ElseIf Counter = 17 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "*Stab*"
        ElseIf Counter = 18 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The village chief struggled for a while but eventually lay lifeless."
        ElseIf Counter = 19 Then
            lblStart3rdLine.ForeColor = Color.Red

            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "[Village Chief has died]"
        ElseIf Counter = 20 Then
            lblStart3rdLine.ForeColor = Color.Black

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "We're done here."
        ElseIf Counter = 21 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "Have you always done these by yourself?"
        ElseIf Counter = 22 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "No, I usually do this with the help of my companion."
        ElseIf Counter = 23 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "And who is this 'companion'?"
        ElseIf Counter = 24 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "You'll know soon. Next we'll go to the forest."
        ElseIf Counter = 25 Then
            picEND7VCHBG.Hide()
            picVillageEntranceBG.Hide()
            picVillageEntranceNightBG.Hide()
            picHunterHutBG.Show()
            picOutsideBG.Hide()
            picForestEND7BG.Hide()

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "We travelled along the forest until we arrived in front of an old hut."
        ElseIf Counter = 26 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "wait, is this not where the Hunter lives?"
        ElseIf Counter = 27 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "Yes, it's the last one I need your help with."
        ElseIf Counter = 28 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "He may not have been directly involved with the village banishing us to the forest."
        ElseIf Counter = 29 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "But you can almost say that he killed my family."
        ElseIf Counter = 30 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "..."
        ElseIf Counter = 31 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "...Let's continue. We'll barge in at once at my signal."
        ElseIf Counter = 32 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "3, 2, 1... Go."
        ElseIf Counter = 33 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "The door was forcefully opened."
        ElseIf Counter = 34 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "*stab*"
        ElseIf Counter = 35 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "He's now wounded"
        ElseIf Counter = 36 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Hunter"
            lblStart1stLine.Text = "*pant* *pant*"
        ElseIf Counter = 37 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "*crash* The Hunter jumped outside through the window."
        ElseIf Counter = 38 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "After him."
        ElseIf Counter = 39 Then
            picEND7VCHBG.Hide()
            picVillageEntranceBG.Hide()
            picVillageEntranceNightBG.Hide()
            picHunterHutBG.Hide()
            picOutsideBG.Show()
            picForestEND7BG.Hide()

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "Once we went past the door."
        ElseIf Counter = 40 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Hunter"
            lblStart1stLine.Text = "Aaaggh! wait why is the wol-aagh!"
        ElseIf Counter = 41 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "A wolf was outside attacking the hunter."
        ElseIf Counter = 42 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "I readied my knife."
        ElseIf Counter = 43 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "It's fine, that's the companion I was talking about."
        ElseIf Counter = 44 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "?!"
        ElseIf Counter = 45 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "Give it some time. It'll finish sooner or later"
        ElseIf Counter = 46 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Hunter"
            lblStart1stLine.Text = "Wait! Help m-*chomp*"
        ElseIf Counter = 47 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "...After a few minutes."
        ElseIf Counter = 48 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "As I was saying. Each time I finish of someone worshipping the forest spirits here."
        ElseIf Counter = 49 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "I needed a way to dispose of the bodies."
        ElseIf Counter = 50 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "This wolf which seems to be separated from its pack, is where I give the bodies to be taken care of."
        ElseIf Counter = 51 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "I think we have something like a common understanding between us."
        ElseIf Counter = 52 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "In any case, it won't attack as long as you don't provoke it."
        ElseIf Counter = 53 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "If we stay here, The soldiers coming here to investigate will arrive soon."
        ElseIf Counter = 54 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "We should leave and go somewhere else."
        ElseIf Counter = 55 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "They will? Then I suppose we should."
        ElseIf Counter = 56 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "But where will we go."
        ElseIf Counter = 57 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "..."
        ElseIf Counter = 58 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Let's go to other villages then. Maybe there might be other worshippers."
        ElseIf Counter = 59 Then
            picEND7VCHBG.Hide()
            picVillageEntranceBG.Hide()
            picVillageEntranceNightBG.Hide()
            picHunterHutBG.Hide()
            picOutsideBG.Hide()
            picForestEND7BG.Show()

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "As we were walking along the forest."
        ElseIf Counter = 60 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "You helped me back then."
        ElseIf Counter = 61 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "You know, It's the first time I've met someone who can see the same world I see."
        ElseIf Counter = 62 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Someone like me. Everyone else is either insane or have gone mad. I don't even know what to feel."
        ElseIf Counter = 63 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "..."
        ElseIf Counter = 64 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "Say, do you have any plans on what you're going to do after this?"
        ElseIf Counter = 65 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "None... do you have any?"
        ElseIf Counter = 66 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Red Hood"
            lblStart1stLine.Text = "Can't say I have any either. Is there anything you want to do?"
        ElseIf Counter = 67 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "...anything?"
        ElseIf Counter >= 68 Then
            frmGame_Start.txtGameOver.Text = 7
            frmGameOver.Show()
            Me.Close()
        End If
    End Sub
End Class