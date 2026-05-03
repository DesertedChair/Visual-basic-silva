Public Class frmAbandoned_House
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        grpChoice.Hide()

        'First Conversation'
        If frmGame_Start.txtInteracRedHood.Text = 0 Then
            If Counter = 1 Then
                grpRedHoodDialog.Show()

                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "A small, forgotten house appears from the tangled undergrowth. Its timeworn facade bears the scars of neglect,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "yet it stands resilient amidst the encroaching wilderness, a structure lost to time."
            ElseIf Counter = 3 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "(Who lived here once, and what caused it to end like this?)"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 4 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "As you went inside in the middle of contemplation, a soft rustle breaks the stillness."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 5 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Turning, you see a figure emerging from the shadows,"
            ElseIf Counter = 6 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "a hooded girl stained in red with eyes as empty as the starless night itself."
            ElseIf Counter = 7 Then
                picRedhood1BG.Hide()
                picRedHood2BG.Show()
                picAbandonedHouseBG.Hide()

                lblSpeaker.Text = "Hooded Girl"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Greetings, It seems like someone stumbled upon an old place, what is your purpose?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 8 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "A lone girl? In the middle of the forest?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 9 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "It's strange but seems unlikely to be the perpetrator according to her build."
            ElseIf Counter = 10 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "(Maybe I should try asking her.)"
            ElseIf Counter = 11 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I heard rumors, of people missing and wolf sightings."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 12 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Who are you? Did you not know it was dangerous to be around here."
            ElseIf Counter = 13 Then
                lblSpeaker.Text = "Hooded Girl"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I am just visiting a place I previously called home,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 14 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I do not plan on staying for long so there is no need to be concerned."
            ElseIf Counter >= 15 Then
                frmGame_Start.txtInteracRedHood.Text += 1
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picAbandonedHouseBG.Show()
                picRedhood1BG.Hide()
                picRedHood2BG.Hide()
                grpRedHoodDialog.Hide()
                grpChoice.Show()
                If frmGame_Start.txtNight.Text = 0 Then
                    cmdRedHood.Show()
                ElseIf frmGame_Start.txtNight.Text >= 1 Then
                    cmdRedHood.Hide()
                End If
                Counter = 0
            End If
        End If
        If frmGame_Start.txtInteracRedHood.Text >= 1 Then
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            picAbandonedHouseBG.Show()
            picRedhood1BG.Hide()
            picRedHood2BG.Hide()
            grpRedHoodDialog.Hide()
            grpChoice.Show()
            If frmGame_Start.txtNight.Text = 0 Then
                cmdRedHood.Show()
            ElseIf frmGame_Start.txtNight.Text >= 1 Then
                cmdRedHood.Hide()
            End If
            Counter = 0
        End If

    End Sub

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

        lblLocation.Text = "Location: Abandoned House"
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

    Private Sub cmdRedHood_Click(sender As Object, e As EventArgs) Handles cmdRedHood.Click
        Counter = 0
        grpRedHoodDialog.Show()
        btnNextRedHood.Show()
        btnNextStart.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextRedHood_Click(sender As Object, e As EventArgs) Handles btnNextRedHood.Click
        Counter += 1

        'Second Conversation'
        If frmGame_Start.txtInteracRedHood.Text <= 1.9 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "...are you always here alone?"

                picAbandonedHouseBG.Hide()
                picRedhood1BG.Show()
                picRedHood2BG.Hide()
            ElseIf Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "With all the talks about missing people, you still come here knowing the dangers?"
            ElseIf Counter = 3 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Red Hood"
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "I am capable of defending myself just fine."
            ElseIf Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "and if anything, in case of an emergency, I have someone reliable around who can come to my aid."
            ElseIf Counter = 5 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "Even though there's no one else around?"
            ElseIf Counter = 6 Then
                lblSpeaker.Text = "Red Hood"
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "They're just not here right now."
            ElseIf Counter = 7 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "(Then they don't seem too reliable)"
            ElseIf Counter >= 8 Then
                frmGame_Start.txtInteracRedHood.Text += 1
                lblSpeaker.Hide()
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                btnNextRedHood.Hide()
                grpRedHoodDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picAbandonedHouseBG.Show()
                picRedhood1BG.Hide()
                picRedHood2BG.Hide()
            End If
        End If

        'Third Conversation'
        If frmGame_Start.txtInteracRedHood.Text <= 3 And frmGame_Start.txtInteracRedHood.Text >= 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "You say you don't live here, but you always seem to be in this abandoned house."

                picAbandonedHouseBG.Hide()
                picRedhood1BG.Show()
                picRedHood2BG.Hide()
            ElseIf Counter = 2 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Red Hood"
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "Speak for yourself, I can say the same thing about you."
            ElseIf Counter = 3 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "...(She's right, why do I even come here?)"
            ElseIf Counter >= 4 Then
                frmGame_Start.txtInteracRedHood.Text += 1
                lblSpeaker.Hide()
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                btnNextRedHood.Hide()
                grpRedHoodDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picAbandonedHouseBG.Show()
            End If
        End If

        If frmGame_Start.txtInteracRedHood.Text >= 4 Then
            'Default Conversation 1'
            If RandomNumber = 1 Then
                If Counter = 1 Then
                    lblSpeaker.Show()
                    lblSpeaker.Text = "Red Hood"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "Being here reminds me of home."
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()

                    picAbandonedHouseBG.Hide()
                    picRedhood1BG.Show()
                    picRedHood2BG.Hide()
                End If
                If Counter >= 2 Then
                    lblStart1stLine.Hide()
                    lblStart2ndLine.Hide()
                    lblSpeaker.Hide()
                    btnNextRedHood.Hide()
                    grpRedHoodDialog.Hide()
                    btnNextStart.Show()
                    grpChoice.Show()
                    picAbandonedHouseBG.Show()
                    picRedhood1BG.Hide()
                    picRedHood2BG.Hide()
                End If
            End If

            'Default Conversation 2'
            If RandomNumber = 2 Then
                If Counter = 1 Then
                    lblSpeaker.Show()
                    lblSpeaker.Text = "Red Hood"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "You're here again?"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()

                    picAbandonedHouseBG.Hide()
                    picRedhood1BG.Show()
                    picRedHood2BG.Hide()
                End If
                If Counter >= 2 Then
                    lblStart1stLine.Hide()
                    lblStart2ndLine.Hide()
                    lblSpeaker.Hide()
                    btnNextRedHood.Hide()
                    grpRedHoodDialog.Hide()
                    btnNextStart.Show()
                    grpChoice.Show()
                    picAbandonedHouseBG.Show()
                    picRedhood1BG.Hide()
                    picRedHood2BG.Hide()
                End If
            End If

            'Default Conversation 3'
            If RandomNumber = 3 Then
                If Counter = 1 Then
                    lblSpeaker.Show()
                    lblSpeaker.Text = "Red Hood"
                    lblStart1stLine.Show()
                    lblStart1stLine.Text = "How was the village?"
                    lblStart2ndLine.Hide()
                    lblStart3rdLine.Hide()
                    lblStart4thLine.Hide()

                    picAbandonedHouseBG.Hide()
                    picRedhood1BG.Show()
                    picRedHood2BG.Hide()
                End If
                If Counter >= 2 Then
                    lblStart1stLine.Hide()
                    lblStart2ndLine.Hide()
                    lblSpeaker.Hide()
                    btnNextRedHood.Hide()
                    grpRedHoodDialog.Hide()
                    btnNextStart.Show()
                    grpChoice.Show()
                    picAbandonedHouseBG.Show()
                    picRedhood1BG.Hide()
                    picRedHood2BG.Hide()
                End If
            End If
        End If
    End Sub

    Private Sub cmdLeave_Click(sender As Object, e As EventArgs) Handles cmdLeave.Click
        frmVillage_Entrance.Show()
        Me.Close()
    End Sub

End Class