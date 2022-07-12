Imports System.Data.OleDb


Public Class Form1
    Dim conn As New OleDbConnection
    Dim cmd As New OleDbCommand
    Dim dt As New DataTable
    Dim da As New OleDbDataAdapter(cmd)


    Private bitmap As Bitmap
    Private Sub viewer()
        DataGridView1.DataSource = Nothing
        DataGridView1.Refresh()
        conn.Open()
        cmd = conn.CreateCommand()
        cmd.CommandType = CommandType.Text
        da = New OleDbDataAdapter("select * from vbsavedata ", conn)
        da.Fill(dt)
        DataGridView1.DataSource = dt
        conn.Close()
        DataGridView1.Columns(0).Width = 130
        DataGridView1.Columns(1).Width = 130
        DataGridView1.Columns(2).Width = 130
        DataGridView1.Columns(3).Width = 130
        DataGridView1.Columns(4).Width = 130
        DataGridView1.Columns(5).Width = 130
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\HP\Documents\vbsavedata.accdb"
        txtSearch.Text = "Search"
        txtSearch.ForeColor = Color.Silver

        viewer()
    End Sub

    Private Sub Btnsavedata_Click(sender As Object, e As EventArgs) Handles btnsavedata.Click
        Try
            conn.Open()
            cmd = conn.CreateCommand()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "insert into vbsavedata(StudentID,Firstname,Surname,Address,Postcode,Telephone)values('" + txtStudentID.Text + "','" + txtFirstname.Text + "','" + txtsurname.Text + "','" + txtaddress.Text + "','" + txtpostcode.Text + "','" + txtTelephone.Text + "')"
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Record Saved MS", "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception

            MessageBox.Show(ex.Message, "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()
        End Try

    End Sub

    Private Sub Btnview_Click(sender As Object, e As EventArgs) Handles btnview.Click
        viewer()
    End Sub

    Private Sub Btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            conn.Open()
            cmd = conn.CreateCommand()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "update vbsavedata set StudentID='" + txtStudentID.Text + "' where Firstname='" + txtFirstname.Text + "' and Surname='" + txtsurname.Text + "'"

            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Record Update Successfuly", "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Information)
            BtnSearch_Click(New Object, New EventArgs())
            viewer()
        Catch ex As Exception

            MessageBox.Show(ex.Message, "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try

            txtStudentID.Text = DataGridView1.SelectedRows(0).Cells(0).Value.ToString()
            txtFirstname.Text = DataGridView1.SelectedRows(0).Cells(1).Value.ToString()
            txtsurname.Text = DataGridView1.SelectedRows(0).Cells(2).Value.ToString()
            txtaddress.Text = DataGridView1.SelectedRows(0).Cells(3).Value.ToString()
            txtpostcode.Text = DataGridView1.SelectedRows(0).Cells(4).Value.ToString()
            txtTelephone.Text = DataGridView1.SelectedRows(0).Cells(5).Value.ToString()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()
        End Try
    End Sub

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim checker As Integer
        Try
            conn.Open()
            cmd = conn.CreateCommand()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "select * from vbsavedata where StudentID='" + txtSearch.Text + "' or Firstname='" + txtSearch.Text + "' or Surname= '" + txtSearch.Text + "'"

            cmd.ExecuteNonQuery()

            dt = New DataTable()
            da = New OleDbDataAdapter(cmd)
            da.Fill(dt)
            checker = Convert.ToInt32(dt.Rows.Count.ToString)
            DataGridView1.DataSource = dt
            conn.Close()
            If (checker = 0) Then

                txtSearch.Text = "Search"
            End If
        Catch ex As Exception

            MessageBox.Show(ex.Message, "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()

        End Try
    End Sub

    Private Sub Btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        Try
            conn.Open()
            cmd = conn.CreateCommand()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = "delete * from vbsavedata where StudentID='" + txtStudentID.Text + "'"

            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Record Successfuly Deleted", "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Information)
            BtnSearch_Click(New Object, New EventArgs())
            viewer()
            txtStudentID.Text = ""
            txtFirstname.Text = ""
            txtsurname.Text = ""
            txtaddress.Text = ""
            txtpostcode.Text = ""
            txtTelephone.Text = ""
            txtSearch.Text = "Search"

        Catch ex As Exception

            MessageBox.Show(ex.Message, "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            conn.Close()
        End Try
    End Sub

    Private Sub Btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        txtStudentID.Text = ""
        txtFirstname.Text = ""
        txtsurname.Text = ""
        txtaddress.Text = ""
        txtpostcode.Text = ""
        txtTelephone.Text = ""
        txtSearch.Text = "Search"
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim iExit As DialogResult

        iExit = MessageBox.Show("Confirm if you want to Exit", "Vb Save Database", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If iExit = DialogResult.Yes Then
            Application.Exit()

        End If
    End Sub

    Private Sub TxtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

    End Sub

    Private Sub Btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        Dim height As Integer = DataGridView1.Height
        Try

            DataGridView1.Height = DataGridView1.RowCount * DataGridView1.RowTemplate.Height
            bitmap = New Bitmap(Me.DataGridView1.Width, Me.DataGridView1.Height)
            DataGridView1.DrawToBitmap(bitmap, New Rectangle(0, 0, Me.DataGridView1.Width, DataGridView1.Height))
            PrintPreviewDialog1.Document = PrintDocument1
            PrintPreviewDialog1.PrintPreviewControl.Zoom = 1
            PrintPreviewDialog1.ShowDialog()
            DataGridView1.Height = height
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Try
            e.Graphics.DrawImage(bitmap, 0, 0)
            Dim recP As RectangleF = e.PageSettings.PrintableArea
            If Me.DataGridView1.Height - recP.Height > 0 Then
                e.HasMorePages = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Vb Save Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TxtSearch_MouseEnter(sender As Object, e As EventArgs) Handles txtSearch.MouseEnter
        txtSearch.Text = ""
        txtSearch.Focus()
        txtSearch.ForeColor = Color.Black

    End Sub

    Private Sub TxtSearch_MouseLeave(sender As Object, e As EventArgs) Handles txtSearch.MouseLeave
        If txtSearch.Text = "" Then
            txtSearch.Text = "Search"
            txtSearch.ForeColor = Color.Silver
        End If

    End Sub
End Class
