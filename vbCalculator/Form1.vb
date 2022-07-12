Public Class Form1
    Dim sayi1, sayi2, sonuc, memory As Decimal
    Dim isaret As String
    Dim v As Integer = 100
    Dim sonislem As String



    Private Sub One_Click(sender As Object, e As EventArgs) Handles one.Click
        If sonislem = "esit" Then
            TextBox1.Text = ""
        Else

            If TextBox1.Text = "0" Then
                TextBox1.Text = "1"
            Else
                TextBox1.Text += "1"

            End If
        End If

    End Sub

    Private Sub Zero_Click(sender As Object, e As EventArgs) Handles zero.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "0"
        Else
            TextBox1.Text += "0"
        End If
    End Sub

    Private Sub Two_Click(sender As Object, e As EventArgs) Handles two.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "2"
        Else
            TextBox1.Text += "2"
        End If
    End Sub

    Private Sub Tree_Click(sender As Object, e As EventArgs) Handles tree.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "3"
        Else
            TextBox1.Text += "3"

        End If
    End Sub

    Private Sub Four_Click(sender As Object, e As EventArgs) Handles four.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "4"
        Else
            TextBox1.Text += "4"
        End If
    End Sub

    Private Sub Five_Click(sender As Object, e As EventArgs) Handles five.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "5"
        Else
            TextBox1.Text += "5"
        End If
    End Sub

    Private Sub Six_Click(sender As Object, e As EventArgs) Handles six.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "6"
        Else
            TextBox1.Text += "6"
        End If
    End Sub

    Private Sub Seven_Click(sender As Object, e As EventArgs) Handles seven.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "7"
        Else
            TextBox1.Text += "7"
        End If
    End Sub

    Private Sub Eight_Click(sender As Object, e As EventArgs) Handles eight.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "8"
        Else
            TextBox1.Text += "8"
        End If
    End Sub

    Private Sub Nine_Click(sender As Object, e As EventArgs) Handles nine.Click
        If TextBox1.Text = "0" Then
            TextBox1.Text = "9"
        Else
            TextBox1.Text += "9"
        End If
    End Sub

    Private Sub Plus_Click(sender As Object, e As EventArgs) Handles plus.Click
        If islem = "" Then
            sayi1 = TextBox1.Text
            TextBox1.Clear()
            islem = "arti"
            Label1.Text = sayi1 & "+"
            plus.Enabled = False
            divide.Enabled = False
            multiply.Enabled = False
            minus.Enabled = False
        Else
            TextBox1.Clear()
            plus.Enabled = False
            divide.Enabled = False
            multiply.Enabled = False
            minus.Enabled = False
        End If
    End Sub

    Private Sub Equal_Click(sender As Object, e As EventArgs) Handles equal.Click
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
        TextBox1.Clear()
    End Sub

    Private Sub Minus_Click(sender As Object, e As EventArgs) Handles minus.Click
        sayi1 = TextBox1.Text
        TextBox1.Clear()
        islem = "eksi"
        Label1.Text = sayi1 & "-"
        plus.Enabled = False
        divide.Enabled = False
        multiply.Enabled = False
        minus.Enabled = False
    End Sub

    Private Sub Multiply_Click(sender As Object, e As EventArgs) Handles multiply.Click
        sayi1 = TextBox1.Text
        TextBox1.Clear()
        islem = "carpma"
        Label1.Text = sayi1 & "x"
        Button1.Enabled = True
        plus.Enabled = False
        divide.Enabled = False
        multiply.Enabled = False
        minus.Enabled = False

    End Sub

    Private Sub Divide_Click(sender As Object, e As EventArgs) Handles divide.Click
        sayi1 = TextBox1.Text
        TextBox1.Clear()
        islem = "bolme"
        Label1.Text = sayi1 & "/"
        plus.Enabled = False
        divide.Enabled = False
        multiply.Enabled = False
        minus.Enabled = False
    End Sub

    Private Sub Ce_Click(sender As Object, e As EventArgs) Handles ce.Click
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

    Private Sub Comma_Click(sender As Object, e As EventArgs) Handles comma.Click
        If TextBox1.Text = "" Then
            TextBox1.Text = "0,"
        ElseIf TextBox1.Text.EndsWith(",") Then
            TextBox1.Text = TextBox1.Text
        Else

            TextBox1.Text = TextBox1.Text & ","
            comma.Enabled = False
        End If
    End Sub



    Private Sub C_Click(sender As Object, e As EventArgs) Handles c.Click
        TextBox1.Clear()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        plus.Enabled = True
        divide.Enabled = True
        multiply.Enabled = True
        minus.Enabled = True
        equal.Enabled = True
        Button1.Enabled = True
    End Sub

    Private Sub GeriAl_Click(sender As Object, e As EventArgs) Handles geriAl.Click
        If TextBox1.Text = "" Then
            TextBox1.Clear()
        Else
            TextBox1.Text = TextBox1.Text.Substring(0, TextBox1.Text.Length - 1)
        End If

    End Sub

    Private Sub Pn_Click(sender As Object, e As EventArgs) Handles pn.Click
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

    Private Sub Meminus_Click(sender As Object, e As EventArgs) Handles meminus.Click
        memory = memory - TextBox1.Text
        Label3.Text = memory
        If memory = 0 Then
            Label4.Text = ""
            Label3.Text = ""
        End If
    End Sub

    Private Sub Memrecal_Click(sender As Object, e As EventArgs) Handles memrecal.Click
        TextBox1.Text = memory
    End Sub

    Private Sub MemSil_Click(sender As Object, e As EventArgs) Handles memSil.Click
        memory = 0
        Label3.Text = ""
        Label4.Text = ""
        TextBox1.Clear()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        sayi2 = TextBox1.Text
        TextBox1.Clear()
        If islem = "carpma" Then
            sonuc = (sayi1 * sayi2)
            sonuc = Val(sonuc) / v
            Label1.Text = sayi1 & "x" & sayi2
            Label2.Text = "sonuc: " & sonuc
        End If
    End Sub

    Private Sub Memplus_Click(sender As Object, e As EventArgs) Handles memplus.Click
        memory = memory + TextBox1.Text
        TextBox1.Clear()
        Label4.Text = "M"
        Label3.Text = memory
        Label1.Text = ""
        Label2.Text = ""
    End Sub

    Dim islem As String
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        memory = 0
        TextBox1.Clear()
        Button1.Enabled = False
        equal.Enabled = False
        plus.Enabled = False
        divide.Enabled = False
        multiply.Enabled = False
        minus.Enabled = False
        Button1.Enabled = False

    End Sub
End Class
