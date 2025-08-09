<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.lblBlokDaireNo = New System.Windows.Forms.Label()
        Me.tbxblokdaireno = New System.Windows.Forms.TextBox()
        Me.lbltarih = New System.Windows.Forms.Label()
        Me.tbxtarih = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tbxborc = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.tbxalacak = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.tbxaysira = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.tbxodemeturu = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.tbxyonetici = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.tbxfisno = New System.Windows.Forms.TextBox()
        Me.cbxodendimi = New System.Windows.Forms.CheckBox()
        Me.cbxdevir = New System.Windows.Forms.CheckBox()
        Me.btnkaydet = New System.Windows.Forms.Button()
        Me.lblkayitara = New System.Windows.Forms.Label()
        Me.tbxkayitara = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 173)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 33
        Me.DataGridView1.Size = New System.Drawing.Size(1308, 445)
        Me.DataGridView1.TabIndex = 0
        '
        'lblBlokDaireNo
        '
        Me.lblBlokDaireNo.AutoSize = True
        Me.lblBlokDaireNo.Location = New System.Drawing.Point(2, 9)
        Me.lblBlokDaireNo.Name = "lblBlokDaireNo"
        Me.lblBlokDaireNo.Size = New System.Drawing.Size(121, 25)
        Me.lblBlokDaireNo.TabIndex = 1
        Me.lblBlokDaireNo.Text = "Blok Daire No"
        '
        'tbxblokdaireno
        '
        Me.tbxblokdaireno.Location = New System.Drawing.Point(134, 12)
        Me.tbxblokdaireno.Name = "tbxblokdaireno"
        Me.tbxblokdaireno.Size = New System.Drawing.Size(224, 31)
        Me.tbxblokdaireno.TabIndex = 2
        '
        'lbltarih
        '
        Me.lbltarih.AutoSize = True
        Me.lbltarih.Location = New System.Drawing.Point(2, 46)
        Me.lbltarih.Name = "lbltarih"
        Me.lbltarih.Size = New System.Drawing.Size(48, 25)
        Me.lbltarih.TabIndex = 1
        Me.lbltarih.Text = "Tarih"
        '
        'tbxtarih
        '
        Me.tbxtarih.Location = New System.Drawing.Point(134, 49)
        Me.tbxtarih.Name = "tbxtarih"
        Me.tbxtarih.Size = New System.Drawing.Size(224, 31)
        Me.tbxtarih.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(2, 83)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 25)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Borç"
        '
        'tbxborc
        '
        Me.tbxborc.Location = New System.Drawing.Point(134, 86)
        Me.tbxborc.Name = "tbxborc"
        Me.tbxborc.Size = New System.Drawing.Size(224, 31)
        Me.tbxborc.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(2, 120)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 25)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Alacak"
        '
        'tbxalacak
        '
        Me.tbxalacak.Location = New System.Drawing.Point(134, 123)
        Me.tbxalacak.Name = "tbxalacak"
        Me.tbxalacak.Size = New System.Drawing.Size(224, 31)
        Me.tbxalacak.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(428, 37)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 25)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Ay Sira"
        '
        'tbxaysira
        '
        Me.tbxaysira.Location = New System.Drawing.Point(560, 40)
        Me.tbxaysira.Name = "tbxaysira"
        Me.tbxaysira.Size = New System.Drawing.Size(191, 31)
        Me.tbxaysira.TabIndex = 2
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(428, 74)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(111, 25)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Odeme Türü"
        '
        'tbxodemeturu
        '
        Me.tbxodemeturu.Location = New System.Drawing.Point(560, 77)
        Me.tbxodemeturu.Name = "tbxodemeturu"
        Me.tbxodemeturu.Size = New System.Drawing.Size(191, 31)
        Me.tbxodemeturu.TabIndex = 2
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(428, 111)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 25)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "yonetici"
        '
        'tbxyonetici
        '
        Me.tbxyonetici.Location = New System.Drawing.Point(560, 114)
        Me.tbxyonetici.Name = "tbxyonetici"
        Me.tbxyonetici.Size = New System.Drawing.Size(191, 31)
        Me.tbxyonetici.TabIndex = 2
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(428, -3)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(62, 25)
        Me.Label9.TabIndex = 1
        Me.Label9.Text = "Fiş No"
        '
        'tbxfisno
        '
        Me.tbxfisno.Location = New System.Drawing.Point(560, 0)
        Me.tbxfisno.Name = "tbxfisno"
        Me.tbxfisno.Size = New System.Drawing.Size(191, 31)
        Me.tbxfisno.TabIndex = 2
        '
        'cbxodendimi
        '
        Me.cbxodendimi.AutoSize = True
        Me.cbxodendimi.Location = New System.Drawing.Point(780, 10)
        Me.cbxodendimi.Name = "cbxodendimi"
        Me.cbxodendimi.Size = New System.Drawing.Size(113, 29)
        Me.cbxodendimi.TabIndex = 3
        Me.cbxodendimi.Text = "Ödendimi"
        Me.cbxodendimi.UseVisualStyleBackColor = True
        '
        'cbxdevir
        '
        Me.cbxdevir.AutoSize = True
        Me.cbxdevir.Location = New System.Drawing.Point(780, 45)
        Me.cbxdevir.Name = "cbxdevir"
        Me.cbxdevir.Size = New System.Drawing.Size(75, 29)
        Me.cbxdevir.TabIndex = 4
        Me.cbxdevir.Text = "Devir"
        Me.cbxdevir.UseVisualStyleBackColor = True
        '
        'btnkaydet
        '
        Me.btnkaydet.Location = New System.Drawing.Point(939, 10)
        Me.btnkaydet.Name = "btnkaydet"
        Me.btnkaydet.Size = New System.Drawing.Size(94, 41)
        Me.btnkaydet.TabIndex = 5
        Me.btnkaydet.Text = "Kaydet"
        Me.btnkaydet.UseVisualStyleBackColor = True
        '
        'lblkayitara
        '
        Me.lblkayitara.AutoSize = True
        Me.lblkayitara.Location = New System.Drawing.Point(789, 117)
        Me.lblkayitara.Name = "lblkayitara"
        Me.lblkayitara.Size = New System.Drawing.Size(82, 25)
        Me.lblkayitara.TabIndex = 1
        Me.lblkayitara.Text = "Kayıt Ara"
        '
        'tbxkayitara
        '
        Me.tbxkayitara.Location = New System.Drawing.Point(921, 120)
        Me.tbxkayitara.Name = "tbxkayitara"
        Me.tbxkayitara.Size = New System.Drawing.Size(112, 31)
        Me.tbxkayitara.TabIndex = 2
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1380, 638)
        Me.Controls.Add(Me.btnkaydet)
        Me.Controls.Add(Me.cbxdevir)
        Me.Controls.Add(Me.cbxodendimi)
        Me.Controls.Add(Me.tbxkayitara)
        Me.Controls.Add(Me.lblkayitara)
        Me.Controls.Add(Me.tbxyonetici)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.tbxfisno)
        Me.Controls.Add(Me.tbxalacak)
        Me.Controls.Add(Me.tbxodemeturu)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.tbxborc)
        Me.Controls.Add(Me.tbxaysira)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.tbxtarih)
        Me.Controls.Add(Me.lbltarih)
        Me.Controls.Add(Me.tbxblokdaireno)
        Me.Controls.Add(Me.lblBlokDaireNo)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents lblBlokDaireNo As Label
    Friend WithEvents tbxblokdaireno As TextBox
    Friend WithEvents lbltarih As Label
    Friend WithEvents tbxtarih As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents tbxborc As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents tbxalacak As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents tbxaysira As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents tbxodemeturu As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents tbxyonetici As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents tbxfisno As TextBox
    Friend WithEvents cbxodendimi As CheckBox
    Friend WithEvents cbxdevir As CheckBox
    Friend WithEvents btnkaydet As Button
    Friend WithEvents lblkayitara As Label
    Friend WithEvents tbxkayitara As TextBox
End Class
