Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim aysira As Integer

        aysira = TextBox1.Text

        Select Case aysira
                Case 1
                    TextBox2.Text = "ocak"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\1.jpg")
                Case 2
                    TextBox2.Text = "Şubat"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\2.jpg")
                Case 3
                    TextBox2.Text = "Mart"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\3.jpg")
                Case 4
                    TextBox2.Text = "Nisan"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\4.jpg")
                Case 5
                    TextBox2.Text = "Mayıs"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\5.jpg")
                Case 6
                    TextBox2.Text = "Haziran"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\6.jpg")
                Case 7
                    TextBox2.Text = "Temmuz"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\7.jpg")
                Case 8
                    TextBox2.Text = "Ağustos"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\8.jpg")
                Case 9
                    TextBox2.Text = "Eylül"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\9.jpg")
                Case 10
                    TextBox2.Text = "Ekim"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\10.jpg")
                Case 11
                    TextBox2.Text = "Kasım"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\11.jpg")
                Case 12
                    TextBox2.Text = "Aralık"
                    PictureBox1.Visible = True
                    PictureBox1.Image = Image.FromFile("C:\Users\HP\masaustu\visualstudio\resim\12.jpg")
                Case Else
                    MsgBox("Lutfen 1-12 aralığında Bir sayı girin")


        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Form2.Show()
        Me.Hide()

    End Sub
End Class
