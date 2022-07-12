Public Class Form1
    Dim firstvalue As Decimal
    Dim seconvalue As Decimal
    Dim answer As Decimal
    Dim operations As String

    'online system variables
    Dim mcSubTotal As Double
    Dim mcTotal As Double
    Const cCARPET_PRICE = 2
    Const cFABRIC_PRICE = 3
    Const cBLINDS_PRICE = 4
    Const cDelivery_PRICE = 40
    Const cMileage_PRICE = 1
    Const mcTAX_RATE = 0.2

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Label1.Text = "0 " Then
            Label1.Text = "1"
        Else
            Label1.Text = Label1.Text + "1"
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Label1.Text = "0 " Then
            Label1.Text = "2"
        Else
            Label1.Text = Label1.Text + "2"
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Label1.Text = "0 " Then
            Label1.Text = "3"
        Else
            Label1.Text = Label1.Text + "3"
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If Label1.Text = "0 " Then
            Label1.Text = "4"
        Else
            Label1.Text = Label1.Text + "4"
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If Label1.Text = "0 " Then
            Label1.Text = "5"
        Else
            Label1.Text = Label1.Text + "5"
        End If
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        If Label1.Text = "0 " Then
            Label1.Text = "6"
        Else
            Label1.Text = Label1.Text + "6"
        End If
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        If Label1.Text = "0 " Then
            Label1.Text = "7"
        Else
            Label1.Text = Label1.Text + "7"
        End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If Label1.Text = "0 " Then
            Label1.Text = "8"
        Else
            Label1.Text = Label1.Text + "8"
        End If
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        If Label1.Text = "0 " Then
            Label1.Text = "9"
        Else
            Label1.Text = Label1.Text + "9"
        End If
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If Label1.Text = "0 " Then
            Label1.Text = "0"
        Else
            Label1.Text = Label1.Text + "0"
        End If
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If Not Label1.Text.Contains(",") Then
            Label1.Text += ","

        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        firstvalue = Label1.Text
        Label2.Text = firstvalue & "+"
        Label1.Text = ""
        operations = "+"
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        firstvalue = Label1.Text
        Label2.Text = firstvalue & "-"
        Label1.Text = ""
        operations = "-"
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        firstvalue = Label1.Text
        Label2.Text = firstvalue & "/"
        Label1.Text = ""
        operations = "/"
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        firstvalue = Label1.Text
        Label2.Text = firstvalue & "*"
        Label1.Text = ""
        operations = "*"
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        seconvalue = Label1.Text
        If operations = "+" Then
            answer = firstvalue + seconvalue
            Label1.Text = answer
            Label2.Text = ""
        ElseIf operations = "-" Then
            answer = firstvalue - seconvalue
            Label1.Text = answer
            Label2.Text = ""
        ElseIf operations = "/" Then
            answer = firstvalue / seconvalue
            Label1.Text = answer
            Label2.Text = ""
        ElseIf operations = "*" Then
            answer = firstvalue * seconvalue
            Label1.Text = answer
            Label2.Text = ""

        End If
    End Sub

    <Obsolete>
    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        Dim cprice As Double
        Dim ItemPrice As Double
        Dim ItemCost As Double
        Dim ItemLengthC As Double
        Dim ItemLengthF As Double
        Dim ItemLengthB As Double
        Dim ItemDelivery As Double
        Dim ItemMileage As Double
        Dim AmountCostC As Double
        Dim AmountCostf As Double
        Dim AmountCostb As Double
        Dim AmountCostT As Double
        Dim İDelivery As Double
        Dim TotalMileage As Double
        Dim cTax As Double

        If chkCarpets.Checked = True Then
            cprice = cCARPET_PRICE
        End If
        If chkFabric.Checked = True Then
            ItemPrice = cFABRIC_PRICE
        End If
        If chkBlinds.Checked = True Then
            ItemCost = cBLINDS_PRICE
        End If


        If IsNumeric(txtLength.Text) Then
            ItemLengthC = Val(txtLength.Text)
            AmountCostf = cprice * ItemLengthC
            AmountCostC = AmountCostf + AmountCostb + AmountCostT
        End If

        If IsNumeric(txtLengthF.Text) Then
            ItemLengthF = Val(txtLengthF.Text)
            AmountCostb = ItemPrice * ItemLengthF
            AmountCostC = AmountCostf + AmountCostb + AmountCostT
        End If
        If IsNumeric(TxtLengthB.Text) Then
            ItemLengthB = Val(TxtLengthB.Text)
            AmountCostT = ItemCost * ItemLengthB
            AmountCostC = AmountCostf + AmountCostb + AmountCostT
        End If

        If chkCarpets.Checked = True Then
        ElseIf chkBlinds.Checked = True Then
        ElseIf chkFabric.Checked = True Then
        Else : MsgBox("Select an Items", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "opps")

        End If

        If IsNumeric(txtDelivery.Text) Then
            ItemDelivery = Val(txtDelivery.Text)
            İDelivery = cDelivery_PRICE * ItemDelivery
        Else
            MsgBox("Please Enter Required Hours of Labour", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "opps")
            txtDelivery.Focus()

        End If

        If IsNumeric(txtMileage.Text) Then
            ItemMileage = Val(txtMileage.Text)
            TotalMileage = cMileage_PRICE * ItemMileage
        Else
            MsgBox("Please Enter Required Hours of Labour", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "opps")
            txtMileage.Focus()

        End If
        If chkTax.Checked = True Then
            cTax = cFindTax(AmountCostC) 'call a function procedure
        End If

        mcSubTotal = AmountCostC + İDelivery + TotalMileage
        mcTotal = mcSubTotal + cTax
        lblItemAmount.Text = FormatCurrency(AmountCostC + cTax)
        lblTotalLabour.Text = FormatCurrency(İDelivery)
        lblTotalTravel.Text = FormatCurrency(TotalMileage)
        lblSubTotal.Text = FormatCurrency(mcSubTotal)
        lblTax.Text = FormatCurrency(mcTotal)
        lblTotal.Text = FormatCurrency(mcTotal)
        'For my Reciept
        Dim Hours As String
        Dim Miles As String
        Dim Carpets As Double
        Dim Fabric As Double
        Dim Blinds As Double
        Dim Name(10) As String
        Dim x As Integer
        Dim ItemNumber(10) As String

        'reciept calculation
        txtReceipt.AppendText("" + vbNewLine)
        Name(1) = txtLength.Text
        Name(2) = txtLengthF.Text
        Name(3) = TxtLengthB.Text
        Name(4) = txtDelivery.Text
        Name(5) = txtMileage.Text
        '------------------------------------
        ItemNumber(1) = chkCarpets.Text
        ItemNumber(2) = chkFabric.Text
        ItemNumber(3) = chkBlinds.Text
        ItemNumber(4) = txtDelivery.Text
        ItemNumber(5) = txtMileage.Text
        '----------------------------------
        Carpets = Val(txtLength.Text) * cprice
        Fabric = Val(txtLengthF.Text) * ItemPrice
        Blinds = Val(TxtLengthB.Text) * ItemCost
        Hours = Val(txtDelivery.Text) * cDelivery_PRICE
        Miles = Val(txtMileage.Text) * cMileage_PRICE
        'receipt Print
        txtReceipt.AppendText(" " + vbNewLine)
        txtReceipt.AppendText("ONLINE SHOPPING SYSTEM " + vbNewLine)
        txtReceipt.AppendText("= = = = = = = = = = = = = = = =  " + vbNewLine)
        txtReceipt.AppendText("Welcome to pete's Plumbing: Offering professional plumbing service " + vbNewLine)
        txtReceipt.AppendText("= = = = = = = = = = = = = = = =  " + vbNewLine)
        txtReceipt.AppendText(" " + vbNewLine)
        'Loop
        For x = 1 To 5
            txtReceipt.AppendText(vbTab + ItemNumber(x) + vbTab + Name(x) + vbTab + vbNewLine)

        Next x
        'print
        txtReceipt.AppendText(" " + vbNewLine)
        txtReceipt.AppendText(vbTab & " SubTotal:" + lblSubTotal.Text + vbNewLine)
        txtReceipt.AppendText(vbTab & " Tax:" + lblTax.Text + vbNewLine)
        txtReceipt.AppendText(vbTab & " TotalAmount:" + lblTotal.Text + vbNewLine)
        txtReceipt.AppendText(" " + vbNewLine)
        txtReceipt.AppendText("= = = = = = = = = = = = = = = =  " + vbNewLine)
        'txtReceipt.AppendText(txtNotes.text+VbNewLine
        txtReceipt.AppendText("= = = = = = = = = = = = = = = =  " + vbNewLine)
        txtReceipt.AppendText(" " + vbNewLine)
        txtReceipt.AppendText(vbTab & Today & vbTab & TimeOfDay & +vbNewLine)
        txtReceipt.AppendText("= = = = = = = = = = = = = = = =  " + vbNewLine)
        txtReceipt.AppendText("Thanks For Shopping Online " + vbNewLine)
        txtReceipt.AppendText("= = = = = = = = = = = = = = = =  " + vbNewLine)


    End Sub
    Private Function cFindTax(ByVal bItemAmount As Double) As Double
        cFindTax = bItemAmount * mcTAX_RATE
    End Function

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        With txtLength
            .Text = ""
            .Focus()

        End With

        txtLength.Text = ""
        TxtLengthB.Text = ""
        txtLengthF.Text=""
        txtDelivery.Text = ""
        txtMileage.Text = ""
        txtReceipt.Text = ""
        lblItemAmount.Text = ""
        lblTotalLabour.Text = ""
        lblTotalTravel.Text = ""
        lblSubTotal.Text = ""
        lblTax.Text = ""
        lblTotal.Text = ""
        chkBlinds.Checked = False
        chkCarpets.Checked = False
        chkFabric.Checked = False
        chkTax.Checked = False

    End Sub

    Private Sub TxtLength_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLength.KeyPress
        If Char.IsDigit(e.KeyChar) = False And Char.IsControl(e.KeyChar) = False Then
            e.Handled = True
            MsgBox("please enter valid number")
        End If
    End Sub

    Private Sub TxtLength_TextChanged(sender As Object, e As EventArgs) Handles txtLength.TextChanged



    End Sub

    Private Sub TxtLengthF_TextChanged(sender As Object, e As EventArgs) Handles txtLengthF.TextChanged

    End Sub

    Private Sub TxtLengthF_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLengthF.KeyPress
        If Char.IsDigit(e.KeyChar) = False And Char.IsControl(e.KeyChar) = False Then
            e.Handled = True
            MsgBox("please enter valid number")
        End If
    End Sub

    Private Sub TxtLengthB_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtLengthB.KeyPress
        If Char.IsDigit(e.KeyChar) = False And Char.IsControl(e.KeyChar) = False Then
            e.Handled = True
            MsgBox("please enter valid number")
        End If
    End Sub

    Private Sub TxtLengthB_TextChanged(sender As Object, e As EventArgs) Handles TxtLengthB.TextChanged

    End Sub
End Class
