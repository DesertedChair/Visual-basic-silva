Public Class frmVillage_Chief_s_House
    Dim Counter As Integer = 0
    Private Sub cmdStatScreen_Click(sender As Object, e As EventArgs) Handles cmdStatScreen.Click
        grpStatScreen.Show()
        grpInventory.Hide()

        lblPlayerName.Text = "Name: " + frmGame_Start.txtName.Text
        pbHealthBar.Value = frmGame_Start.txtHealth.Text
        pbHungerBar.Value = frmGame_Start.txtHunger.Text
        pbHydrationBar.Value = frmGame_Start.txtHydration.Text
        pbSanityBar.Value = frmGame_Start.txtSanity.Text

        Dim Time As Integer
        Time = frmGame_Start.txtTime.Text
        Dim Night As Integer
        Night = frmGame_Start.txtNight.Text

        If Time = 0 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Morning"
        End If
        If Time = 1 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Afternoon"
        End If
        If Time = 2 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Evening"
        End If
        If Time >= 3 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Night"
        End If

        lblLocation.Text = "Location: Village Chief's House"
    End Sub

    Private Sub cmdInventory_Click(sender As Object, e As EventArgs) Handles cmdInventory.Click
        grpInventory.Show()
        grpStatScreen.Hide()

        If frmGame_Start.txtFirstAid.Text >= 1 Then
            cmdFirstAid.Show()
            cmdFirstAid.Text = "First Aid (" + frmGame_Start.txtFirstAid.Text + ")"
        End If
        If frmGame_Start.txtFirstAid.Text < 1 Then
            cmdFirstAid.Hide()
        End If

        If frmGame_Start.txtFood.Text >= 1 Then
            cmdFood.Show()
            cmdFood.Text = "Food    (" + frmGame_Start.txtFood.Text + ")"
        End If
        If frmGame_Start.txtFood.Text < 1 Then
            cmdFood.Hide()
        End If

        If frmGame_Start.txtWater.Text >= 1 Then
            cmdWater.Show()
            cmdWater.Text = "Water   (" + frmGame_Start.txtWater.Text + ")"
        End If
        If frmGame_Start.txtWater.Text < 1 Then
            cmdWater.Hide()
        End If

        If frmGame_Start.txtSedative.Text >= 1 Then
            cmdSedative.Show()
            cmdSedative.Text = "Sedative (" + frmGame_Start.txtSedative.Text + ")"
        End If
        If frmGame_Start.txtSedative.Text < 1 Then
            cmdSedative.Hide()
        End If

        If frmGame_Start.txtBackKey.Text >= 1 Then
            picBackKey.Show()
        End If
        If frmGame_Start.txtInnKey.Text >= 1 Then
            picInnKey.Show()
        End If
        If frmGame_Start.txtCellarKey.Text >= 1 Then
            picCellarKey.Show()
        End If
        If frmGame_Start.txtKnife.Text >= 1 Then
            picKnife.Show()
        End If
        If frmGame_Start.txtForestMap.Text >= 1 Then
            picForestMap.Show()
        End If
    End Sub
    Private Sub cmdFirstAid_Click(sender As Object, e As EventArgs) Handles cmdFirstAid.Click
        If frmGame_Start.txtHealth.Text <= 70 Then
            frmGame_Start.txtHealth.Text += 30
        End If
        frmGame_Start.txtFirstAid.Text -= 1
    End Sub

    Private Sub cmdFood_Click(sender As Object, e As EventArgs) Handles cmdFood.Click
        If frmGame_Start.txtHunger.Text <= 70 Then
            frmGame_Start.txtHunger.Text += 30
        End If
        frmGame_Start.txtFood.Text -= 1
    End Sub

    Private Sub cmdWater_Click(sender As Object, e As EventArgs) Handles cmdWater.Click
        If frmGame_Start.txtHydration.Text <= 70 Then
            frmGame_Start.txtHydration.Text += 30
        End If
        frmGame_Start.txtWater.Text -= 1
    End Sub

    Private Sub cmdSedative_Click(sender As Object, e As EventArgs) Handles cmdSedative.Click
        If frmGame_Start.txtSanity.Text <= 70 Then
            frmGame_Start.txtSanity.Text += 30
        End If
        frmGame_Start.txtSedative.Text -= 1
    End Sub

    Private Sub btnStatusClose_Click(sender As Object, e As EventArgs) Handles btnStatusClose.Click
        grpStatScreen.Hide()
    End Sub

    Private Sub btnInventoryClose_Click(sender As Object, e As EventArgs) Handles btnInventoryClose.Click
        grpInventory.Hide()
    End Sub

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStartchief.Click
        Counter += 1
        RandomNumber = RandomValue.Next(1, 2)
        If Counter = 1 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdInnExit_Click(sender As Object, e As EventArgs) Handles cmdchiefexit.Click
        Me.Hide()
        frmPlaza.Show()
    End Sub

    Private Sub cmdchiefhouseInvestigate_Click(sender As Object, e As EventArgs) Handles cmdchiefhouseInvestigate.Click
        Counter = 0
        grpChiefhouseDialog.Show()
        btnNextStartchief.Hide()
        grpChoice.Hide()
        picchiefhouseBG.Hide()
        RandomNumber = RandomValue.Next(1, 5)
    End Sub
    Private Sub cmdNextchiefhouseInvestigate_Click(sender As Object, e As EventArgs) Handles cmdNextchiefhouseInvestigate.Click
        Counter += 1
        'Default Conversation Chief'
        If frmGame_Start.txtInteracVillageChief.Text = 0 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Excuse me, I'm new to this village and I was told the village chief could "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "provide some guidance about the area. "
            End If
            If Counter = 3 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "Is there a way I could speak with them?"
            End If
            If Counter = 4 Then
                lblSpeaker.Text = " Village Chief"
                lblStart1stLine.Show()
                lblStart1stLine.Text = " Ah, you must be the traveler passing through our humble village. Welcome! I am the village chief. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 5 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "What brings you to our community?"
            End If
            If Counter = 6 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Thank you for the warm welcome. I'm on a journey to explore different villages and learn about their "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 7 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "cultures and traditions. Yours caught my interest."
            End If
            If Counter = 8 Then
                lblSpeaker.Text = "Village Chief"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "It's a pleasure to meet you then. Our village may be small, "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 9 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "but we take great pride in our heritage and hospitality. "
            End If
            If Counter = 10 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "I'm happy to provide any assistance you may need during your stay."
            End If
            If Counter = 11 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "That's very kind of you, Chief. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 12 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I'd love to learn more about your village and perhaps hear some stories about its history."
            End If
            If Counter = 13 Then
                lblSpeaker.Text = "Village Chief"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I'd be delighted to share our tales with you. "
            End If
            If Counter = 14 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Why don't you join me for a cup of tea? We can discuss our village."
            End If
            If Counter = 15 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Thank you. I look forward to our conversation."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 16 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                grpChiefhouseDialog.Hide()
                btnNextStartchief.Hide()
                grpChoice.Show()
                picchiefhouseBG.Show()
                frmGame_Start.txtInteracVillageChief.Text += 1
            End If
        End If


        'Investigations goes here'
        If frmGame_Start.txtInteracVillageChief.Text = 1 Then
            'Forest'
            If RandomNumber = 1 Then
                If Counter = 1 Then
                    lblSpeaker.Show()
                    lblSpeaker.Text = frmGame_Start.txtName.Text
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Can you tell me about the forest area near this village?"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 2 Then
                    lblSpeaker.Text = "Village Chief"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Certainly. As you know, this village is surrounded by the Forest. "
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 3 Then
                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "Its essentially the wildernest. This forest has barely been cultivated, "
                End If
                If Counter = 4 Then
                    lblStart3rdLine.Show()
                    lblStart3rdLine.Text = "making it dangerous to traverse, especially at night."
                End If
                If Counter = 5 Then
                    lblStart4thLine.Show()
                    lblStart4thLine.Text = "It would not be strange if one were to encounter bears or wolves when going deep into that forest."
                End If
                If Counter = 6 Then
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "So I suggest you be careful when navigating there. "
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 7 Then
                    lblStart1stLine.Hide()
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                    lblSpeaker.Hide()
                    grpChiefhouseDialog.Hide()
                    btnNextStartchief.Show()
                    grpChoice.Show()
                    picchiefhouseBG.Show()
                    frmGame_Start.txtTime.Text += 1
                End If
            End If
            'Tree Markings'
            If RandomNumber = 2 Then
                If Counter = 1 Then
                    lblSpeaker.Show()
                    lblSpeaker.Text = frmGame_Start.txtName.Text
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "I noticed there markings on some trees near the forest entrance?"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 2 Then
                    lblSpeaker.Text = "Village Chief"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Oh that. This village was established using the bounties of the forest."
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 3 Then
                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "So the people of this village worships the great spirit of the forest."
                End If
                If Counter = 4 Then
                    lblStart3rdLine.Show()
                    lblStart3rdLine.Text = "We inscribe some trees as way to confer the forest spirits protection on parts of the forest."
                End If
                If Counter = 5 Then
                    lblStart4thLine.Show()
                    lblStart4thLine.Text = "Sometimes, we even serve some OFFERINGS to the great forest spirit."
                End If
                If Counter = 6 Then
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "We believe this would unsure our the villages safety and prosperity. "
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 7 Then
                    lblStart1stLine.Hide()
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                    lblSpeaker.Hide()
                    grpChiefhouseDialog.Hide()
                    btnNextStartchief.Hide()
                    grpChoice.Show()
                    picchiefhouseBG.Show()
                    frmGame_Start.txtTime.Text += 1
                End If
            End If
            'Village'
            If RandomNumber = 3 Then
                If Counter = 1 Then
                    lblSpeaker.Show()
                    lblSpeaker.Text = frmGame_Start.txtName.Text
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Can you tell me about this Village?"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 2 Then
                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "I'm fascinated by the rich history of your village. Could you tell me a bit about its past?"
                End If
                If Counter = 3 Then
                    lblSpeaker.Text = "Village Chief"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Of course, I'd be happy to share. Our village has a long and storied history,"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 4 Then
                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "dating back many generations. We were founded by a group of merchants traveling between towns for trading."
                End If
                If Counter = 5 Then
                    lblStart3rdLine.Show()
                    lblStart3rdLine.Text = "Travelers frequently passed by this road near the Forest. A small market formed by being a stop for "
                End If
                If Counter = 6 Then
                    lblStart4thLine.Show()
                    lblStart4thLine.Text = "travelers along their journey. Eventually, that same place turned into the village you see here today."
                End If
                If Counter = 7 Then
                    lblStart1stLine.Hide()
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                    lblSpeaker.Hide()
                    grpChiefhouseDialog.Hide()
                    btnNextStartchief.Hide()
                    grpChoice.Show()
                    picchiefhouseBG.Show()
                    frmGame_Start.txtTime.Text += 1
                End If
            End If
            'Disappearances'
            If RandomNumber = 4 Then
                If Counter = 1 Then
                    lblSpeaker.Show()
                    lblSpeaker.Text = frmGame_Start.txtName.Text
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Can you tell me about the rumoured disappearances?"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 2 Then
                    lblSpeaker.Text = "Village Chief"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "So you've heard about that? Well, for the past few months, "
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 3 Then
                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "a few number of the men from my village have indeed been disappearing."
                End If
                If Counter = 4 Then
                    lblStart3rdLine.Show()
                    lblStart3rdLine.Text = "Though we still have no idea where they went or what happened to them. "
                End If
                If Counter = 5 Then
                    lblStart4thLine.Show()
                    lblStart4thLine.Text = "It's starting to worry the people that few travelers now pass by this village."
                End If
                If Counter = 6 Then
                    lblSpeaker.Text = frmGame_Start.txtName.Text
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Was there something in common about yhe missing people?"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 7 Then
                    lblSpeaker.Text = "Village Chief"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "..."
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 8 Then
                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "..."
                End If
                If Counter = 9 Then
                    lblStart3rdLine.Show()
                    lblStart3rdLine.Text = "Now that I think about it, most of the men disappeared near the forest , most likely during night time."
                End If
                If Counter = 10 Then
                    lblSpeaker.Text = frmGame_Start.txtName.Text
                    lblStart1stLine.Hide()
                    lblStart1stLine.Text = "The Forest? Thank you for the information!"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                End If
                If Counter = 11 Then
                    lblStart1stLine.Hide()
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()
                    lblSpeaker.Hide()
                    grpChiefhouseDialog.Hide()
                    btnNextStartchief.Hide()
                    grpChoice.Show()
                    picchiefhouseBG.Show()
                    frmGame_Start.txtTime.Text += 1
                End If
            End If
        End If


    End Sub

    Private Sub cmdchiefhouseUpstairs_Click(sender As Object, e As EventArgs) Handles cmdchiefhouseUpstairs.Click
        Me.Hide()
        frmupstairschiefhouse.Show()
    End Sub

End Class