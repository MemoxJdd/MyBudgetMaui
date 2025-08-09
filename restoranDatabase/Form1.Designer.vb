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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.tbxYemekAdi = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.tbxYemekFiat = New System.Windows.Forms.TextBox()
        Me.btnKayitEkle = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tbxyemekTurId = New System.Windows.Forms.TextBox()
        Me.btnSil = New System.Windows.Forms.Button()
        Me.tbxAra = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblId = New System.Windows.Forms.Label()
        Me.tbxId = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(11, 75)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Yemek Adı"
        '
        'tbxYemekAdi
        '
        Me.tbxYemekAdi.Location = New System.Drawing.Point(137, 75)
        Me.tbxYemekAdi.Name = "tbxYemekAdi"
        Me.tbxYemekAdi.Size = New System.Drawing.Size(163, 31)
        Me.tbxYemekAdi.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(11, 112)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 25)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Yemek Fiat"
        '
        'tbxYemekFiat
        '
        Me.tbxYemekFiat.Location = New System.Drawing.Point(137, 112)
        Me.tbxYemekFiat.Name = "tbxYemekFiat"
        Me.tbxYemekFiat.Size = New System.Drawing.Size(125, 31)
        Me.tbxYemekFiat.TabIndex = 1
        '
        'btnKayitEkle
        '
        Me.btnKayitEkle.Location = New System.Drawing.Point(137, 160)
        Me.btnKayitEkle.Name = "btnKayitEkle"
        Me.btnKayitEkle.Size = New System.Drawing.Size(94, 29)
        Me.btnKayitEkle.TabIndex = 2
        Me.btnKayitEkle.Text = "Ekle"
        Me.btnKayitEkle.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToOrderColumns = True
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(11, 195)
        Me.DataGridView1.MinimumSize = New System.Drawing.Size(30, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 33
        Me.DataGridView1.Size = New System.Drawing.Size(693, 230)
        Me.DataGridView1.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(11, 38)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(114, 25)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Yemek Tur Id"
        '
        'tbxyemekTurId
        '
        Me.tbxyemekTurId.Location = New System.Drawing.Point(137, 38)
        Me.tbxyemekTurId.Name = "tbxyemekTurId"
        Me.tbxyemekTurId.Size = New System.Drawing.Size(125, 31)
        Me.tbxyemekTurId.TabIndex = 1
        '
        'btnSil
        '
        Me.btnSil.Location = New System.Drawing.Point(237, 160)
        Me.btnSil.Name = "btnSil"
        Me.btnSil.Size = New System.Drawing.Size(94, 29)
        Me.btnSil.TabIndex = 2
        Me.btnSil.Text = "Sil"
        Me.btnSil.UseVisualStyleBackColor = True
        '
        'tbxAra
        '
        Me.tbxAra.Location = New System.Drawing.Point(387, 12)
        Me.tbxAra.Name = "tbxAra"
        Me.tbxAra.Size = New System.Drawing.Size(125, 31)
        Me.tbxAra.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(532, 18)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(92, 25)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Yemek ara"
        '
        'lblId
        '
        Me.lblId.AutoSize = True
        Me.lblId.Location = New System.Drawing.Point(12, 9)
        Me.lblId.Name = "lblId"
        Me.lblId.Size = New System.Drawing.Size(28, 25)
        Me.lblId.TabIndex = 6
        Me.lblId.Text = "Id"
        Me.lblId.Visible = False
        '
        'tbxId
        '
        Me.tbxId.Location = New System.Drawing.Point(137, 3)
        Me.tbxId.Name = "tbxId"
        Me.tbxId.Size = New System.Drawing.Size(125, 31)
        Me.tbxId.TabIndex = 7
        Me.tbxId.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.tbxId)
        Me.Controls.Add(Me.lblId)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.tbxAra)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnSil)
        Me.Controls.Add(Me.btnKayitEkle)
        Me.Controls.Add(Me.tbxYemekFiat)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.tbxyemekTurId)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.tbxYemekAdi)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents tbxYemekAdi As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents tbxYemekFiat As TextBox
    Friend WithEvents btnKayitEkle As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents tbxyemekTurId As TextBox
    Friend WithEvents btnSil As Button
    Friend WithEvents tbxAra As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents lblId As Label
    Friend WithEvents tbxId As TextBox
End Class
