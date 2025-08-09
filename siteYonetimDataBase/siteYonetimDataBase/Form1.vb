Imports System.Data.OleDb

Public Class Form1
    Dim baglanti As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=SiteYonetim.accdb")
    Dim tablo As New DataTable
    Private Sub goster()
        baglanti.Open()
        Dim aktar As New OleDbDataAdapter("select * from tblAidatlar", baglanti)
        aktar.Fill(tablo)
        DataGridView1.DataSource = tablo
        baglanti.Close()
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        goster()

    End Sub

    Private Sub Btnkaydet_Click(sender As Object, e As EventArgs) Handles btnkaydet.Click
        If btnkaydet.Text = "kaydet" Then
            baglanti.Open()
            Dim komut2 As New OleDbCommand("insert in to tblAidatlar(BlokDaireNo,Tarih,Borc,Alacak,aysira,odemeTuru,yonetici,FisNo,OdendiMi,devir)values('" + tbxblokdaireno.Text + "','" + tbxtarih.Text + "','" + tbxborc.Text + "','" + tbxalacak.Text + "','" + tbxaysira.Text + "','" + tbxodemeturu.Text + "','" + tbxyonetici.Text + "','" + tbxfisno.Text + "','" + cbxodendimi.Checked + "','" + cbxdevir.Checked + "',) ", baglanti)
            komut2.ExecuteNonQuery()
            baglanti.Close()
            MsgBox("Kayıt Eklendi")
            temizle()
            tablo.Clear()
            goster()
        End If
        If btnkaydet.Text = "Güncelle" Then
            baglanti.Open()
            Dim komut3 As New OleDbCommand("update  tblAidatlar set '" + tbxtarih.Text + "','" + tbxborc.Text + "','" + tbxalacak.Text + "','" + tbxaysira.Text + "','" + tbxodemeturu.Text + "','" + tbxyonetici.Text + "','" + tbxfisno.Text + "','" + cbxodendimi.Checked + "','" + cbxdevir.Checked + "' where BlokDaireNo='" + tbxblokdaireno.Text + "'", baglanti)
            komut3.ExecuteNonQuery()
            baglanti.Close()
            MsgBox("Kayıt Güncellendi")
            tablo.Clear()
            temizle()
            goster()
            btnkaydet.Text = "kaydet"
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        tbxblokdaireno.Text = DataGridView1.CurrentRow.Cells("BlokDaireNo").Value.ToString
        tbxtarih.Text = DataGridView1.CurrentRow.Cells("Tarih").Value.ToString
        tbxborc.Text = DataGridView1.CurrentRow.Cells("BORC").Value.ToString
        tbxalacak.Text = DataGridView1.CurrentRow.Cells("ALACAK").Value.ToString
        tbxaysira.Text = DataGridView1.CurrentRow.Cells("aysira").Value.ToString
        tbxfisno.Text = DataGridView1.CurrentRow.Cells("FisNo").Value.ToString
        cbxdevir.Checked = DataGridView1.CurrentRow.Cells("Devir").Value.ToString
        tbxyonetici.Text = DataGridView1.CurrentRow.Cells("yonetici").Value.ToString
        cbxodendimi.Checked = DataGridView1.CurrentRow.Cells("OdendiMi").Value.ToString
        tbxodemeturu.Text = DataGridView1.CurrentRow.Cells("odemeTuru").Value.ToString
        btnkaydet.Text = "Güncelle"
    End Sub

    Private Sub Tbxkayitara_TextChanged(sender As Object, e As EventArgs) Handles tbxkayitara.TextChanged
        baglanti.Open()
        Dim aktar As New OleDbDataAdapter("select * from tblAidatlar where BlokDaireNo like'" + tbxkayitara.Text + "%'", baglanti)
        Dim tablo1 As New DataTable
        aktar.Fill(tablo1)
        DataGridView1.DataSource = tablo1
        baglanti.Close()


    End Sub
    Private Sub temizle()
        tbxblokdaireno.Clear()
        tbxtarih.Clear()
        tbxborc.Clear()
        tbxalacak.Clear()
        tbxaysira.Clear()
        tbxodemeturu.Clear()
        tbxyonetici.Clear()
        tbxfisno.Clear()
        cbxodendimi.Checked = False
        cbxdevir.Checked = False

    End Sub
End Class
