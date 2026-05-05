Public Class calc_v3
    Private Sub Btncle_Click(sender As Object, e As EventArgs) Handles Btncle.Click
        Lblnum.Text = ""
    End Sub

    Private Sub Btnmod_Click(sender As Object, e As EventArgs) Handles Btnmod.Click
        Lblnum.Text += "%"
    End Sub
    Private Sub Btnmul_Click(sender As Object, e As EventArgs) Handles Btnmul.Click
        Lblnum.Text += "*"
    End Sub
    Private Sub Btndiv_Click(sender As Object, e As EventArgs) Handles Btndiv.Click
        Lblnum.Text += "/"
    End Sub
    Private Sub Btnind_Click(sender As Object, e As EventArgs) Handles Btnind.Click
        Lblnum.Text += "\"
    End Sub
    Private Sub Btnexp_Click(sender As Object, e As EventArgs) Handles Btnexp.Click
        Lblnum.Text += "^"
    End Sub
    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click
        Lblnum.Text += "+"
    End Sub
    Private Sub Btnsup_Click(sender As Object, e As EventArgs) Handles Btnsup.Click
        Lblnum.Text += "-"
    End Sub
    Private Sub Btncon_Click(sender As Object, e As EventArgs) Handles Btncon.Click
        Lblnum.Text += "_"
    End Sub

    Private Sub Btnd_Click(sender As Object, e As EventArgs) Handles Btnd.Click
        Lblnum.Text += "."
    End Sub
    Private Sub Btncal_Click(sender As Object, e As EventArgs) Handles Btncal.Click
        Calculation_event()
    End Sub
    Sub Calculation_event()
        Dim str = Lblnum.Text
        If (str.Length <> 0) Then
            Dim find = str.IndexOf("_")
            If (find <> -1) Then
                Dim count_con = 0
                For i = 0 To str.Length - 1
                    If (str(i) = "_") Then
                        count_con += 1
                    End If
                Next
                For i = 1 To count_con
                    Dim gigi = str.Substring(0, str.IndexOf("_"))
                    Dim fifi = str.Substring(str.IndexOf("_") + 1)
                    str = gigi & fifi
                Next
            End If
            Dim dt As New System.Data.DataTable()
            Dim result As Object
            Dim My_error = 0
            Try
                result = dt.Compute(str, "")
            Catch ex As Exception
                My_error = 1
            End Try
            Dim num As String
            If (My_error = 1) Then
                num = "Math Error"
            Else
                num = result
            End If
            Lblres.Text = num
        Else
            Lblres.Text = ""
        End If
    End Sub
    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles Btn0.Click
        Lblnum.Text += "0"
    End Sub
    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles Btn1.Click
        Lblnum.Text += "1"
    End Sub
    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click
        Lblnum.Text += "2"
    End Sub
    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles Btn3.Click
        Lblnum.Text += "3"
    End Sub
    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles Btn4.Click
        Lblnum.Text += "4"
    End Sub
    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles Btn5.Click
        Lblnum.Text += "5"
    End Sub
    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles Btn6.Click
        Lblnum.Text += "6"
    End Sub
    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles Btn7.Click
        Lblnum.Text += "7"
    End Sub
    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles Btn8.Click
        Lblnum.Text += "8"
    End Sub
    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles Btn9.Click
        Lblnum.Text += "9"
    End Sub

    Private Sub calc_v3_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Private Sub Btngot_Click(sender As Object, e As EventArgs) Handles Btngot.Click
        calc_v2.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub Lblnum_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Lblnum.KeyPress
        Dim allowedChars As String = "+-*/%\_^"
        If Not Char.IsDigit(e.KeyChar) AndAlso
           Not Char.IsControl(e.KeyChar) AndAlso
           Not allowedChars.Contains(e.KeyChar) AndAlso
           e.KeyChar <> "." Then
            e.Handled = True
        End If
    End Sub

    Private Sub calc_v3_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If (e.KeyCode = Keys.Enter) Then
            Calculation_event()
        End If
    End Sub
End Class