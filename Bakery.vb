Imports System.Reflection

Public Class frmBakery
    Dim Counter As Integer = 0

    Private Sub frmBakery_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If frmGame_Start.txtNight.Text = 0 And frmGame_Start.txtBakerLife.Text > 0 Then
            cmdBaker.Show()
        End If
        If frmGame_Start.txtNight.Text = 1 Or frmGame_Start.txtBakerLife.Text = 0 Then
            cmdBaker.Hide()
        End If

        If frmGame_Start.txtBackKey.Text >= 1 Then
            cmdBackroom.Show()
        End If
        If frmGame_Start.txtBackKey.Text < 1 Then
            cmdBackroom.Hide()
        End If

        If frmGame_Start.txtBakeProg.Text = 1 And frmGame_Start.txtNight.Text = 0 Then
            cmdBakeryInvestigate.Show()
        End If
        If frmGame_Start.txtBakeProg.Text <> 1 Or frmGame_Start.txtNight.Text = 1 Then
            cmdBakeryInvestigate.Hide()
        End If

        If frmGame_Start.txtBakeProg.Text >= 4 And frmGame_Start.txtBakerLife.Text = 1 Then
            cmdKillBaker.Show()
        End If
        If frmGame_Start.txtBakeProg.Text < 4 And frmGame_Start.txtBakerLife.Text = 0 Then
            cmdKillBaker.Hide()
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

        lblLocation.Text = "Location: Bakery"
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

    Private Sub btnNextStart_Click_1(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        btnKBaker.Hide()
        If Counter = 1 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdBaker_Click(sender As Object, e As EventArgs) Handles cmdBaker.Click
        Counter = 0
        grpBakeryDialog.Show()
        btnNextBaker.Show()
        btnNextStart.Hide()
        btnNextBakeryInvestigate.Hide()
        btnKBaker.Hide()
        grpChoice.Hide()
        picBakerBG.Show()
        picBakeryBG.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextBaker_Click(sender As Object, e As EventArgs) Handles btnNextBaker.Click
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
                lblStart1stLine.Text = "Good day! I'm new to this village and I couldn't help but be drawn in"
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "by the wonderful aroma emanating from your bakery."
            End If
            If Counter = 3 Then
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Text = "Baker"
                lblStart1stLine.Text = "Well, hello there! Welcome to our village. I'm the baker, pleased to meet you."
            End If
            If Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "What brings you to our little corner of the world?"
            End If
            If Counter = 5 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "Thank you! I'm just passing through, exploring different villages along my journey."
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Your bakery looked too inviting to resist."
            End If
            If Counter = 7 Then
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Text = "Baker"
                lblStart1stLine.Text = "I'm glad you stopped by! We take great pride in our baked goods here. I hope you enjoy your time in our village."
            End If
            If Counter = 8 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "If you ever need a snack or a warm loaf of bread for the road, you know where to find us."
            End If
            If Counter >= 9 Then
                frmGame_Start.txtInteracBaker.Text += 1
                lblSpeaker.Hide()
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                btnNextBaker.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picBakerBG.Hide()
                picBakeryBG.Show()
            End If
        End If

        'Default Conversation 1'
        If frmGame_Start.txtInteracBaker.Text >= 1 And RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Baker"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Good day! Came to buy some bread?"
            End If
            If Counter >= 2 Then
                If frmGame_Start.txtBakeProg.Text >= 4 Then
                    frmEND_1.Show()
                    Me.Close()
                End If
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextBaker.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picBakerBG.Hide()
                picBakeryBG.Show()
            End If
        End If

        'Default Conversation 2'
        If frmGame_Start.txtInteracBaker.Text >= 1 And RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Baker"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Welcome to our bakery. What can I get for you today?"
            End If
            If Counter >= 2 Then
                If frmGame_Start.txtBakeProg.Text >= 4 Then
                    frmEND_1.Show()
                    Me.Close()
                End If
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextBaker.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picBakerBG.Hide()
                picBakeryBG.Show()
            End If
        End If

        'Default Conversation 3'
        If frmGame_Start.txtInteracBaker.Text >= 1 And RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Baker"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Don't hesitate to ask if you need any recommendations."
            End If
            If Counter >= 2 Then
                If frmGame_Start.txtBakeProg.Text >= 4 Then
                    frmEND_1.Show()
                    Me.Close()
                End If
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextBaker.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()

                picBakerBG.Hide()
                picBakeryBG.Show()
            End If
        End If
    End Sub

    Private Sub cmdBakeryInvestigate_Click(sender As Object, e As EventArgs) Handles cmdBakeryInvestigate.Click
        Counter = 0
        grpBakeryDialog.Show()
        btnNextBaker.Hide()
        btnNextStart.Hide()
        btnKBaker.Hide()
        btnNextBakeryInvestigate.Show()
        btnNextStart.Hide()
        btnKBaker.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextBakeryInvestigate_Click(sender As Object, e As EventArgs) Handles btnNextBakeryInvestigate.Click
        Counter += 1

        'Investigation Result 1'
        If RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "A display case showcases an array of delectable treats: croissants, tarts, and cookies."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextBakeryInvestigate.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtBakeryAttempt.Text += 1
            End If
        End If

        'Investigation Result 2'
        If RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Behind the worn wooden counter stands the baker, skillfully kneading dough or delicately decorating cakes."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextBakeryInvestigate.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtBakeryAttempt.Text += 1
            End If
        End If

        'Investigation Result 3'
        If RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "There is a room at the very back of the bakery."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "It seems a bit too concealed."
            ElseIf Counter = 3 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "...It's locked."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Could this be the bakers room? right at the very back."
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 5 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "Is there be a key somewhere?"
                lblStart4thLine.Hide()
            ElseIf Counter >= 6 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextBakeryInvestigate.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtBakeryAttempt.Text += 1
                frmGame_Start.txtBakeProg.Text += 1
            End If
        End If

        If frmGame_Start.txtBakeryAttempt.Text >= 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "The Baker might get suspicious if I take to long,"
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
                btnNextBakeryInvestigate.Hide()
                grpBakeryDialog.Hide()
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

    Private Sub cmdBackroom_Click(sender As Object, e As EventArgs) Handles cmdBackroom.Click
        frmBackrooms.Show()
        Me.Close()
    End Sub

    Private Sub cmdBakeryUpstairs_Click(sender As Object, e As EventArgs) Handles cmdBakeryUpstairs.Click
        frmBakery_2nd_Floor.Show()
        Me.Close()
    End Sub

    Private Sub cmdBakeryExit_Click(sender As Object, e As EventArgs) Handles cmdBakeryExit.Click
        frmPlaza.Show()
        Me.Close()
    End Sub

    Private Sub cmdKillBaker_Click(sender As Object, e As EventArgs) Handles cmdKillBaker.Click
        Counter = 0
        grpBakeryDialog.Show()
        btnNextBaker.Hide()
        btnNextStart.Hide()
        btnKBaker.Show()
        btnNextBakeryInvestigate.Hide()
        btnNextStart.Hide()
        grpChoice.Hide()
    End Sub

    Private Sub btnKBaker_Click(sender As Object, e As EventArgs) Handles btnKBaker.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "This baker is dangerous, a vermin worthy of extermination."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "I waited by the side until there are no more customers in sight."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "The Baker seems busy tending tending to his bread by the counter."
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "I grab a knife, this is the perfect chance."
        ElseIf Counter = 5 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "As the Baker turns, a swift stroke to his neck was made."
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "*Slice*"
        ElseIf Counter = 7 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Baker"
            lblStart1stLine.Text = "..why d...*Thud*"
            picBakerBG.Show()
        ElseIf Counter = 8 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "I locked the doors and hid his body on a nearby room. After cleaning the mess, it's time to leave."

            frmGame_Start.txtBakerLife.Text -= 1
            picBakerBG.Hide()
            picBakeryBG.Show()

            If frmGame_Start.txtSanity.Text >= 20 Then
                frmGame_Start.txtSanity.Text = 20
            End If
        ElseIf Counter >= 9 Then
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Hide()
            btnNextBakeryInvestigate.Hide()
            btnKBaker.Hide()
            grpBakeryDialog.Hide()
            btnNextStart.Show()
            grpChoice.Show()
        End If
    End Sub
End Class