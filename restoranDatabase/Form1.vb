Imports System.Data.OleDb

Public Class Form1
    Dim conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\HP\source\repos\restoranDatabase\bin\Debug\net6.0-windows\restaurant.accdb")
    Private Sub temizle()
        tbxyemekTurId.Text = ""
        tbxYemekAdi.Text = ""
        tbxYemekFiat.Text = ""
    End Sub


    Private Sub BtnKayitEkle_Click(sender As Object, e As EventArgs) Handles btnKayitEkle.Click
        If btnKayitEkle.Text = "Ekle" Then


            conn.Open()
            Dim komut As New OleDbCommand("Insert Into Menu(yemekTurId,yemekAdi,yemekFiat) values('" + tbxyemekTurId.Text + "','" + tbxYemekAdi.Text + "','" + tbxYemekFiat.Text + "')", conn)
            komut.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Kayıt eklendi", "Kayıt")

            tablo.Clear()

            temizle()
            listele()

        End If
        If btnKayitEkle.Text = "Güncelle" Then
            conn.Open()
            Dim komut2 As New OleDbCommand("Update Menu set yemekTurId='" + tbxyemekTurId.Text + "',yemekFiat='" + tbxYemekFiat.Text + "' where yemekAdi='" + tbxYemekAdi.Text + "'", conn)
            komut2.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Kayıt Güncellendi", "Kayıt")
            tablo.Clear()
            temizle()
            listele()
            btnKayitEkle.Text = "Ekle"
        End If
    End Sub
    Dim tablo As New DataTable
    Private Sub listele()
        conn.Open()
        Dim adtr As New OleDbDataAdapter("select * from Menu", conn)
        adtr.Fill(tablo)
        DataGridView1.DataSource = tablo
        conn.Close()

    End Sub



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        listele()


    End Sub

    Private Sub BtnSil_Click(sender As Object, e As EventArgs) Handles btnSil.Click
        conn.Open()
        Dim komut As New OleDbCommand("delete * from Menu where yemekAdi='" + DataGridView1.CurrentRow.Cells("yemekAdi").Value + "'", conn)
        komut.ExecuteNonQuery()
        conn.Close()
        tablo.Clear()
        listele()


    End Sub

    Private Sub TbxAra_TextChanged(sender As Object, e As EventArgs) Handles tbxAra.TextChanged
        conn.Open()
        Dim adtr As New OleDbDataAdapter("select * from Menu where yemekAdi like '" + tbxAra.Text + "%' ", conn)
        Dim tablo2 As New DataTable
        adtr.Fill(tablo2)
        DataGridView1.DataSource = tablo2
        conn.Close()


    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        tbxId.Text = DataGridView1.CurrentRow.Cells("Id").Value.ToString
        tbxyemekTurId.Text = DataGridView1.CurrentRow.Cells("yemekTurId").Value.ToString
        tbxYemekAdi.Text = DataGridView1.CurrentRow.Cells("yemekAdi").Value.ToString
        tbxYemekFiat.Text = DataGridView1.CurrentRow.Cells("yemekFiat").Value.ToString
        btnKayitEkle.Text = "Güncelle"
    End Sub
End Class
'Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\HP\sourcdate\repos\restoranDatabase\bin\Debug\net6.0-windows\restaurant.accdb