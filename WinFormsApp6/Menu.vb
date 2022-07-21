Public Class Menu
    Dim gunluktoplam As Decimal
    Dim toplam As Decimal
    Public Property RadioButtonChecked As Boolean
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnHesapla.Click
        If toplam = 0 Then
            MessageBox.Show("girilen sipariş yok")
        Else
            Label2.Text = toplam
            MessageBox.Show("Hesap Tutarı:  " & toplam & "  Turk Lirasıdır")
            gunluktoplam = gunluktoplam + toplam
            Label4.Text = gunluktoplam

            CheckBox1.Checked = False
            CheckBox2.Checked = False
            CheckBox3.Checked = False
            CheckBox4.Checked = False
            CheckBox5.Checked = False
            CheckBox6.Checked = False
            CheckBox7.Checked = False
            CheckBox8.Checked = False
            CheckBox9.Checked = False
            CheckBox10.Checked = False
            CheckBox11.Checked = False
            CheckBox12.Checked = False
            CheckBox13.Checked = False
            CheckBox14.Checked = False
            CheckBox15.Checked = False
            CheckBox16.Checked = False
            CheckBox17.Checked = False
            RadioButton1.Checked = False
            RadioButton2.Checked = False
            RadioButton3.Checked = False
            RadioButton4.Checked = False
            lblMasa1.Text = "----"
            lblMasa2.Text = "----"
            lblMasa3.Text = "----"
            lblMasa4.Text = "----"
            Label2.Text = "----"
            toplam = 0
            Me.Hide()
            Form1.Show()


        End If

    End Sub

    Private Sub Menu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If (RadioButton1.Checked <> True Or
            RadioButton2.Checked <> True Or
            RadioButton3.Checked <> True Or
            RadioButton4.Checked <> True) Then
            MessageBox.Show("Lutfen Masa seçimi Yapınız")
        Else

            If RadioButton1.Checked = True Then
                MessageBox.Show("Masa 1 için siparişleri giriniz")
            ElseIf RadioButton2.Checked = True Then
                MessageBox.Show("Masa 2 için siparişleri giriniz")
            ElseIf RadioButton3.Checked = True Then
                MessageBox.Show("Masa 3 için siparişleri giriniz")
            ElseIf RadioButton4.Checked = True Then

                MessageBox.Show("Masa 4 için siparişleri giriniz")

            End If
        End If

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If

    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            MessageBox.Show("Masa 1 için siparişleri giriniz")
        End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked = True Then
            MessageBox.Show("Masa 2 için siparişleri giriniz")
        End If
    End Sub
    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked = True Then
            MessageBox.Show("Masa 3 için siparişleri giriniz")
        End If
    End Sub
    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        If RadioButton4.Checked = True Then
            MessageBox.Show("Masa 4 için siparişleri giriniz")
        End If
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox12_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox12.CheckedChanged
        If CheckBox12.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox11_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox11.CheckedChanged
        If CheckBox11.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox14_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox14.CheckedChanged
        If CheckBox14.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox15_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox15.CheckedChanged
        If CheckBox15.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox16_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox16.CheckedChanged
        If CheckBox16.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox17_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox17.CheckedChanged
        If CheckBox17.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox6_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox6.CheckedChanged
        If CheckBox6.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox5_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox5.CheckedChanged
        If CheckBox5.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged
        If CheckBox4.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub Lblcb9_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox9.CheckedChanged
        If CheckBox9.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox8_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox8.CheckedChanged
        If CheckBox8.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub Lblcb7_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox7.CheckedChanged
        If CheckBox7.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox10_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox10.CheckedChanged
        If CheckBox10.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub CheckBox13_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox13.CheckedChanged
        If CheckBox13.Checked = True Then
            If RadioButton1.Checked = True Then
                toplam = toplam + lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam + lblcb11.Text

                lblMasa4.Text = toplam

            End If
        Else
            If RadioButton1.Checked = True Then
                toplam = toplam - lblcb11.Text

                lblMasa1.Text = toplam
            ElseIf RadioButton2.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa2.Text = toplam
            ElseIf RadioButton3.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa3.Text = toplam
            ElseIf RadioButton4.Checked = True Then

                toplam = toplam - lblcb11.Text

                lblMasa4.Text = toplam

            End If
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Label4.Visible = True
        Label4.Text = "Gunluk Toplam Satış: " & gunluktoplam & "Turk Liradır"
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        gunluktoplam = 0
        Label4.Visible = False
    End Sub
End Class