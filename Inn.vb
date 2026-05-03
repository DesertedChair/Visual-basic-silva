Public Class frmInn
    Dim Counter As Integer = 0
    Private Sub frmInn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If frmGame_Start.txtNight.Text = 0 And frmGame_Start.txtInnkeeperLife.Text > 0 Then
            cmdInnkeeper.Show()
        End If
        If frmGame_Start.txtNight.Text = 1 Or frmGame_Start.txtInnkeeperLife.Text = 0 Then
            cmdInnkeeper.Hide()
        End If

        If frmGame_Start.txtInnprog.Text >= 2 And frmGame_Start.txtCellarKey.Text >= 1 Then
            cmdCellar.Show()
        End If
        If frmGame_Start.txtInnprog.Text <> 2 Or frmGame_Start.txtCellarKey.Text < 1 Then
            cmdCellar.Hide()
        End If

        If frmGame_Start.txtInnprog.Text = 0 And frmGame_Start.txtNight.Text = 0 Then
            cmdInnInvestigate.Show()
        End If
        If frmGame_Start.txtInnprog.Text > 0 Or frmGame_Start.txtNight.Text = 1 Then
            cmdInnInvestigate.Hide()
        End If

        If frmGame_Start.txtBakerLife.Text = 0 Or frmGame_Start.txtInnkeeperLife.Text = 0 Then
            cmdKillInnkeeper.Show()
            btnNextKill.Show()
        End If
        If frmGame_Start.txtBakerLife.Text > 0 And frmGame_Start.txtInnkeeperLife.Text > 0 Or frmGame_Start.txtMidladyLife.Text > 1 Then
            cmdKillInnkeeper.Hide()
            btnNextKill.Hide()
        End If
    End Sub

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        If Counter = 1 Then
            grpChoice.Show()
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

        lblLocation.Text = "Location: Inn"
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

    Private Sub cmdInnkeeper_Click(sender As Object, e As EventArgs) Handles cmdInnkeeper.Click
        Counter = 0
        grpInnDialog.Show()
        btnNextInnkeeper.Show()
        btnNextStart.Hide()
        btnNextInnInvestigate.Hide()
        grpChoice.Hide()
        picInnkeeperBG.Show()
        picInnBG.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextInnkeeper_Click(sender As Object, e As EventArgs) Handles btnNextInnkeeper.Click
        Counter += 1

        'First Conversation'
        If frmGame_Start.txtInteracInnkeeper.Text = 0 Then
            If Counter = 1 Then
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Text = "Good day! I'm new to this village and in need of lodging for the night. Is this the local inn?"
            End If
            If Counter = 2 Then
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Text = "Inn Keeper"
                lblStart1stLine.Text = "Indeed it is! Welcome to our humble establishment. I'm the innkeeper. What brings you to our village?"
            End If
            If Counter = 3 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "Thank you! I'm just passing through on my journey."
            End If
            If Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Heard your village is a welcoming place, so I decided to stop by."
            End If
            If Counter = 5 Then
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Text = "Inn Keeper"
                lblStart1stLine.Text = "Well, you've come to the right place. We pride ourselves on our hospitality."
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I'm sure you'll find our inn cozy and comfortable."
            End If
            If Counter = 7 Then
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Text = ""
                lblStart1stLine.Text = "(The innkeeper seems to be an accomodating person)"
            End If
            If Counter >= 8 Then
                frmGame_Start.txtInteracInnkeeper.Text += 1
                lblSpeaker.Hide()
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                btnNextInnkeeper.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picInnkeeperBG.Hide()
                picInnBG.Show()
            End If
        End If

        'Default Conversation 1'
        If frmGame_Start.txtInteracInnkeeper.Text >= 1 And RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Inn Keeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Good day! How can I assist you during your stay?"
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextInnkeeper.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picInnkeeperBG.Hide()
                picInnBG.Show()
            End If
        End If

        'Default Conversation 2'
        If frmGame_Start.txtInteracInnkeeper.Text >= 1 And RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Inn Keeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "If you're hungry, just let me know so I could prepare something."
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextInnkeeper.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picInnkeeperBG.Hide()
                picInnBG.Show()
            End If
        End If

        'Default Conversation 3'
        If frmGame_Start.txtInteracInnkeeper.Text >= 1 And RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Inn Keeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Feel free to make yourself at home."
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextInnkeeper.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picInnkeeperBG.Hide()
                picInnBG.Show()
            End If
        End If
    End Sub

    Private Sub cmdInnInvestigate_Click(sender As Object, e As EventArgs) Handles cmdInnInvestigate.Click
        Counter = 0
        grpInnDialog.Show()
        btnNextInnkeeper.Hide()
        btnNextStart.Hide()
        btnNextInnInvestigate.Show()
        btnNextStart.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextInnInvestigate_Click(sender As Object, e As EventArgs) Handles btnNextInnInvestigate.Click
        Counter += 1

        'Investigation Result 1'
        If RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "You listen around to some people merrily drinking."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "* It sure has been some long time since you last stopped by here for a meal *"
            End If
            If Counter = 3 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "* It is, though I'm surprised how much the quality of food here has increased. *"
            End If
            If Counter = 4 Then
                lblStart4thLine.Show()
                lblStart4thLine.Text = "* Before, the inn keeper made do with what ingredients were available, *"
            End If
            If Counter = 5 Then
                lblStart1stLine.Show()
                lblStart1stLine.Text = "* that guy probably got his hands on something good to make food like these *"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "* You said it, the food here used to taste like crap GAHAHAHA! *"
            End If
            If Counter = 7 Then
                lblStart1stLine.Show()
                lblStart1stLine.Text = "(So the inn was way different until recently...)"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If

            If Counter >= 8 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextInnInvestigate.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtInnAttempt.Text += 1
            End If
        End If

        'Investigation Result 2'
        If RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "You listen around to some people merrily drinking."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "* Man, this inn has really changed. *"
            End If
            If Counter = 3 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "* Though I wonder about this one room that the keeper doesn't allow anyone to use anymore *"
            End If
            If Counter = 4 Then
                lblStart4thLine.Show()
                lblStart4thLine.Text = "* I was also thinking about that. *"
            End If
            If Counter = 5 Then
                lblStart1stLine.Show()
                lblStart1stLine.Text = "* I used to stay at that room before, maybe it was refurbished for personal use? *"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 6 Then
                lblStart1stLine.Show()
                lblStart1stLine.Text = "(I might need to take a look at that room.)"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter >= 7 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextInnInvestigate.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtInnAttempt.Text += 1
            End If
        End If

        'Investigation Result 3'
        If RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "The Innkeeper left the counter to get something."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "A key was left behind, He did not seem to notice."
            End If
            If Counter = 3 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.ForeColor = Color.Blue
                lblStart3rdLine.Text = "[Acquired Inn Key]"
            End If
            If Counter >= 4 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart3rdLine.ForeColor = Color.Black
                lblSpeaker.Hide()
                btnNextInnInvestigate.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtInnAttempt.Text += 1
                frmGame_Start.txtInnprog.Text += 1
                frmGame_Start.txtInnKey.Text += 1
            End If
        End If

        If frmGame_Start.txtInnAttempt.Text >= 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "The Inn keeper might get suspicious if I take to long,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I should get going."
            End If
            If Counter >= 3 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextInnInvestigate.Hide()
                grpInnDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
            End If
        End If

        'This is to change In-game time to night once it reaches 3, or move on to the next day if you investigate at night.'
        If frmGame_Start.txtTime.Text = 3 Then
            frmGame_Start.txtNight.Text += 1
        End If
        If frmGame_Start.txtTime.Text >= 4 Then
            If frmGame_Start.txtSanity.Text >= 10 Then
                frmGame_Start.txtSanity.Text -= 10
            End If
            If frmGame_Start.txtHunger.Text >= 20 Then
                frmGame_Start.txtHunger.Text -= 20
            End If
            If frmGame_Start.txtHydration.Text >= 10 Then
                frmGame_Start.txtHydration.Text -= 10
            End If
            If frmGame_Start.txtHealth.Text >= 5 Then
                frmGame_Start.txtHealth.Text -= 5
            End If
            frmPlayer_s_Room.Show()
            Me.Close()
            'Goes to Next Day once I'm done working on it.'
        End If
    End Sub

    Private Sub cmdCellar_Click(sender As Object, e As EventArgs) Handles cmdCellar.Click
        frmCellar.Show()
        Me.Close()
    End Sub

    Private Sub cmdInnUpstairs_Click(sender As Object, e As EventArgs) Handles cmdInnUpstairs.Click
        frmInn_2nd_Floor.Show()
        Me.Close()
    End Sub

    Private Sub cmdInnExit_Click(sender As Object, e As EventArgs) Handles cmdInnExit.Click
        frmPlaza.Show()
        Me.Close()
    End Sub

    Private Sub cmdKillInnkeeper_Click(sender As Object, e As EventArgs) Handles cmdKillInnkeeper.Click
        Counter = 0
        grpInnDialog.Show()
        btnNextInnkeeper.Hide()
        btnNextStart.Hide()
        btnNextKill.Show()
        btnNextInnInvestigate.Hide()
        btnNextStart.Hide()
        grpChoice.Hide()
    End Sub

    Private Sub btnNextKill_Click(sender As Object, e As EventArgs) Handles btnNextKill.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "This innkeeper is dangerous, a being not worthy of breathing."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "I waited till it was midnight."
            frmGame_Start.txtNight.Text = 1
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "..."
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "I think most people are asleep right now."
        ElseIf Counter = 5 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "I snuck inside the Innkeepers room. He seems to be fast asleep."
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "bringing out my knife, this is the perfect chance."
        ElseIf Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "A swift stroke to his neck was made."
        ElseIf Counter = 8 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "*Slice*"
        ElseIf Counter = 9 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "His eyes darted open. Mutterings were made but no words were formed."
        ElseIf Counter = 10 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "I locked the doors and left his body inside the room. After cleaning the mess, it's time to leave."
        ElseIf Counter = 11 Then
            lblStart3rdLine.ForeColor = Color.Red

            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "[Inn Keeper has died]"

            If frmGame_Start.txtSanity.Text >= 20 Then
                frmGame_Start.txtSanity.Text = 20
            End If
        ElseIf Counter = 12 Then
            lblStart3rdLine.ForeColor = Color.Black
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Hide()
            btnNextInnInvestigate.Hide()
            btnNextKill.Hide()
            grpInnDialog.Hide()
            btnNextStart.Show()
            grpChoice.Show()
        End If
    End Sub
End Class