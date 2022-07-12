Public Class Form1
    Dim sayi1, sayi2, sonuc, memory As Decimal
    Dim islem As String
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        btnPlus.Enabled = True
        btnDivide.Enabled = True
        btnMulltiply.Enabled = True
        btnMinus.Enabled = True
        btnEqual.Enabled = True
        btnyuzde.Enabled = True

    End Sub

    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles btn0.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "0"
        Else
            TextBox1.Text += "0"
        End If
        Label1.ResetText()
        Label2.ResetText()
        btngeriAl.Enabled = True
    End Sub

    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click


        If TextBox1.Text = "0" Then
            TextBox1.Text = "1"
        Else
            TextBox1.Text += "1"

        End If
        Label1.ResetText()
        Label2.ResetText()
        btngeriAl.Enabled = True


    End Sub

    Private Sub BtngeriAl_Click(sender As Object, e As EventArgs) Handles btngeriAl.Click
        If TextBox1.Text = "" Then
            TextBox1.Clear()
        Else
            TextBox1.Text = TextBox1.Text.Substring(0, TextBox1.Text.Length - 1)
        End If

    End Sub

    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click



        If TextBox1.Text = "0" Then
            TextBox1.Text = "2"
        Else
            TextBox1.Text += "2"

        End If
        'Label1.ResetText()
        ' Label2.ResetText()
        btngeriAl.Enabled = True

    End Sub

    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click


        If TextBox1.Text = "0" Then
            TextBox1.Text = "3"
        Else
            TextBox1.Text += "3"

        End If
        ' Label1.ResetText()
        'Label2.ResetText()
        btngeriAl.Enabled = True

    End Sub

    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click


        If TextBox1.Text = "0" Then
            TextBox1.Text = "4"
        Else
            TextBox1.Text += "4"

        End If
        'Label1.ResetText()
        ' Label2.ResetText()
        btngeriAl.Enabled = True

    End Sub

    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click


        If TextBox1.Text = "0" Then
            TextBox1.Text = "5"
        Else
            TextBox1.Text += "5"

        End If
        'Label1.ResetText()
        ' Label2.ResetText()
        btngeriAl.Enabled = True

    End Sub

    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click


        If TextBox1.Text = "0" Then
            TextBox1.Text = "6"
        Else
            TextBox1.Text += "6"

        End If
        'Label1.ResetText()
        ' Label2.ResetText()
        btngeriAl.Enabled = True

    End Sub

    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click


        If TextBox1.Text = "0" Then
            TextBox1.Text = "7"
        Else
            TextBox1.Text += "7"

        End If
        'Label1.ResetText()
        'Label2.ResetText()
        btngeriAl.Enabled = True

    End Sub

    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click

        If TextBox1.Text = "0" Then
                TextBox1.Text = "8"
            Else
                TextBox1.Text += "8"
            End If

            btngeriAl.Enabled = True


    End Sub

    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click


        If TextBox1.Text = "0" Then
            TextBox1.Text = "9"
        Else
            TextBox1.Text += "9"

        End If
        ' Label1.ResetText()
        ' Label2.ResetText()
        btngeriAl.Enabled = True

    End Sub

    Private Sub BtnComma_Click(sender As Object, e As EventArgs) Handles btnComma.Click
        If TextBox1.Text = "" Then
            TextBox1.Text = "0,"
        ElseIf TextBox1.Text.EndsWith(",") Then
            TextBox1.Text = TextBox1.Text
        Else

            TextBox1.Text = TextBox1.Text & ","
            btnComma.Enabled = False
        End If
    End Sub

    Private Sub BtnPn_Click(sender As Object, e As EventArgs) Handles btnPn.Click
        If TextBox1.Text = "" Then
            TextBox1.Clear()

        ElseIf TextBox1.Text.StartsWith("-") Then
            isaret = ""
            TextBox1.Text = TextBox1.Text.Replace("-", "")
        Else
            isaret = "-"
            TextBox1.Text = isaret & TextBox1.Text
        End If

    End Sub

    Private Sub BtnPlus_Click(sender As Object, e As EventArgs) Handles btnPlus.Click
        If islem = "" Then
            sayi1 = TextBox1.Text
            TextBox1.Clear()
            islem = "arti"

            Label1.Text = sayi1 & "+"
            btnPlus.Enabled = False
            btnDivide.Enabled = False
            btnMulltiply.Enabled = False
            btnMinus.Enabled = False
        Else
            TextBox1.Clear()
            btnPlus.Enabled = False
            btnDivide.Enabled = False
            btnMulltiply.Enabled = False
            btnMinus.Enabled = False
        End If
    End Sub

    Private Sub BtnMulltiply_Click(sender As Object, e As EventArgs) Handles btnMulltiply.Click
        sayi1 = TextBox1.Text
        TextBox1.Clear()
        islem = "carpma"
        Label1.Text = sayi1 & "x"
        btnyuzde.Enabled = True
        btnPlus.Enabled = False
        btnDivide.Enabled = False
        btnMulltiply.Enabled = False
        btnMinus.Enabled = False

    End Sub

    Private Sub BtnDivide_Click(sender As Object, e As EventArgs) Handles btnDivide.Click
        sayi1 = TextBox1.Text
        TextBox1.Clear()
        islem = "bolme"
        Label1.Text = sayi1 & "/"
        btnPlus.Enabled = False
        btnDivide.Enabled = False
        btnMulltiply.Enabled = False
        btnMinus.Enabled = False

    End Sub

    Private Sub BtnEqual_Click(sender As Object, e As EventArgs) Handles btnEqual.Click
        sonislem = "esit"
        sayi2 = TextBox1.Text
        TextBox1.Clear()
        Select Case islem
            Case "arti"
                sonuc = sayi1 + sayi2
                Label1.Text = sayi1 & "+" & sayi2
                Label2.Text = "sonuc: " & sonuc
            Case "eksi"
                sonuc = sayi1 - sayi2
                Label1.Text = sayi1 & "-" & sayi2
                Label2.Text = "sonuc: " & sonuc
            Case "carpma"
                sonuc = sayi1 * sayi2
                Label1.Text = sayi1 & "x" & sayi2
                Label2.Text = "sonuc: " & sonuc
            Case "bolme"
                sonuc = sayi1 / sayi2
                Label1.Text = sayi1 & "/" & sayi2
                Label2.Text = "sonuc: " & sonuc
        End Select


    End Sub

    Private Sub BtnMinus_Click(sender As Object, e As EventArgs) Handles btnMinus.Click
        sayi1 = TextBox1.Text
        TextBox1.Clear()
        islem = "eksi"
        Label1.Text = sayi1 & "-"
        btnPlus.Enabled = False
        btnDivide.Enabled = False
        btnMulltiply.Enabled = False
        btnMinus.Enabled = False

    End Sub

    Private Sub Btnsil_Click(sender As Object, e As EventArgs) Handles btnsil.Click
        TextBox1.Clear()
    End Sub

    Private Sub BtnTamsil_Click(sender As Object, e As EventArgs) Handles btnTamsil.Click
        sayi1 = 0
        sayi2 = 0
        isaret = ""
        islem = ""
        Label1.Text = ""
        Label2.Text = ""
        Label3.Text = ""
        Label4.Text = ""
        TextBox1.Clear()

    End Sub

    Private Sub BtnMrc_Click(sender As Object, e As EventArgs) Handles btnMrc.Click
        TextBox1.Text = memory
    End Sub

    Private Sub BtnMemsil_Click(sender As Object, e As EventArgs) Handles btnMemsil.Click
        memory = 0
        Label3.Text = ""
        Label4.Text = ""
        TextBox1.Clear()

    End Sub

    Private Sub BtnMCikar_Click(sender As Object, e As EventArgs) Handles btnMCikar.Click
        memory = memory - TextBox1.Text
        Label4.Text = memory
        TextBox1.Clear()

        If memory = 0 Then
            Label4.Text = ""
            Label3.Text = ""
        End If

    End Sub

    Private Sub Btnyuzde_Click(sender As Object, e As EventArgs) Handles btnyuzde.Click
        sonislem = "esit"
        sayi2 = TextBox1.Text
        TextBox1.Clear()
        If islem = "carpma" Then
            sonuc = (sayi1 * sayi2)
            sonuc = Val(sonuc) / 100
            Label1.Text = "(" & sayi1 & "x" & sayi2 & ")" & "%"
            Label2.Text = "sonuc: " & sonuc
        End If

        TextBox1.Clear()
    End Sub

    Private Sub MtnMekle_Click(sender As Object, e As EventArgs) Handles mtnMekle.Click
        If sonislem = "esit" Then
            memory = memory + sonuc
            Label3.Text = "M"
            Label4.Text = memory
            TextBox1.Text = ""
            Label1.ResetText()
            Label2.ResetText()
        Else
            memory = memory + TextBox1.Text
            TextBox1.Clear()
            Label3.Text = "M"
            Label4.Text = memory
            Label1.Text = ""
            Label2.Text = ""
        End If

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnPlus.Enabled = False
        btnDivide.Enabled = False
        btnMulltiply.Enabled = False
        btnEqual.Enabled = False
        btnPlus.Enabled = False
        btnMinus.Enabled = False
        btngeriAl.Enabled = False
        btnyuzde.Enabled = False
    End Sub

    Dim isaret, sonislem As String

End Class
