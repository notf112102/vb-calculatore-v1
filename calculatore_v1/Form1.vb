Public Class Form1
    Dim ni As Byte
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ni = 1
        Controle_button()
    End Sub
    Private Sub Btnon_Click(sender As Object, e As EventArgs) Handles Btnon.Click
        ni = 1
        Dim txt = Btnon.Text
        If (txt = "Off") Then
            Btnon.Text = "On"
            Content.BackColor = Color.LightBlue
            label_col(1)
            Number_button(1)
            Move_button(1)
            calculation_button(1)
        Else
            Btnon.Text = "Off"
            Content.BackColor = Color.Black
            Lblnum1.BackColor = Color.White
            Lblnum2.BackColor = Color.White
            Lblcal.BackColor = Color.White
            Lblres.BackColor = Color.White
            Lblnum1.Text = ""
            Lblnum2.Text = ""
            Lblres.Text = ""
            Lblcal.Text = ""
            Controle_button()
        End If

    End Sub
    Sub Controle_button()
        Number_button(0)
        Operation_button(0)
        clear_button(0)
        Move_button(0)
        calculation_button(0)
    End Sub
    Sub Number_button(ByVal i As Byte)
        If (i = 0) Then
            Btn1.Enabled = False
            Btn2.Enabled = False
            Btn3.Enabled = False
            Btn4.Enabled = False
            Btn5.Enabled = False
            Btn6.Enabled = False
            Btn7.Enabled = False
            Btn8.Enabled = False
            Btn9.Enabled = False
            Btn0.Enabled = False
            Btnd.Enabled = False
            Btn1.BackColor = Color.Gray
            Btn2.BackColor = Color.Gray
            Btn3.BackColor = Color.Gray
            Btn4.BackColor = Color.Gray
            Btn5.BackColor = Color.Gray
            Btn6.BackColor = Color.Gray
            Btn7.BackColor = Color.Gray
            Btn8.BackColor = Color.Gray
            Btn9.BackColor = Color.Gray
            Btn0.BackColor = Color.Gray
            Btnd.BackColor = Color.Gray
        Else
            Btn1.Enabled = True
            Btn2.Enabled = True
            Btn3.Enabled = True
            Btn4.Enabled = True
            Btn5.Enabled = True
            Btn6.Enabled = True
            Btn7.Enabled = True
            Btn8.Enabled = True
            Btn9.Enabled = True
            Btn0.Enabled = True
            Btnd.Enabled = True
            Btn1.BackColor = Color.Maroon
            Btn2.BackColor = Color.Maroon
            Btn3.BackColor = Color.Maroon
            Btn4.BackColor = Color.Maroon
            Btn5.BackColor = Color.Maroon
            Btn6.BackColor = Color.Maroon
            Btn7.BackColor = Color.Maroon
            Btn8.BackColor = Color.Maroon
            Btn9.BackColor = Color.Maroon
            Btn0.BackColor = Color.Maroon
            Btnd.BackColor = Color.Maroon
        End If
    End Sub
    Sub Operation_button(ByVal i As Byte)
        If (i = 0) Then
            Btnmod.Enabled = False
            Btnmul.Enabled = False
            Btnadd.Enabled = False
            Btnsup.Enabled = False
            Btnind.Enabled = False
            Btnexp.Enabled = False
            Btndiv.Enabled = False
            Btncon.Enabled = False
            Btnmod.BackColor = Color.Gray
            Btnmul.BackColor = Color.Gray
            Btnadd.BackColor = Color.Gray
            Btnsup.BackColor = Color.Gray
            Btnind.BackColor = Color.Gray
            Btnexp.BackColor = Color.Gray
            Btndiv.BackColor = Color.Gray
            Btncon.BackColor = Color.Gray
        Else
            Btnmod.Enabled = True
            Btnmul.Enabled = True
            Btnadd.Enabled = True
            Btnsup.Enabled = True
            Btnind.Enabled = True
            Btnexp.Enabled = True
            Btndiv.Enabled = True
            Btncon.Enabled = True
            Btnmod.BackColor = Color.Maroon
            Btnmul.BackColor = Color.Maroon
            Btnadd.BackColor = Color.Maroon
            Btnsup.BackColor = Color.Maroon
            Btnind.BackColor = Color.Maroon
            Btnexp.BackColor = Color.Maroon
            Btndiv.BackColor = Color.Maroon
            Btncon.BackColor = Color.Maroon
        End If
    End Sub
    Sub clear_button(ByVal i As Byte)
        If (i = 0) Then
            Btncle.Enabled = False
            Btndel.Enabled = False
            Btncle.BackColor = Color.Gray
            Btndel.BackColor = Color.Gray
        Else
            Btncle.Enabled = True
            Btndel.Enabled = True
            Btncle.BackColor = Color.Maroon
            Btndel.BackColor = Color.Maroon
        End If
    End Sub
    Sub Move_button(ByVal i As Byte)
        If (i = 0) Then
            Btnbac.Enabled = False
            Btnnex.Enabled = False
            Btnbac.BackColor = Color.Gray
            Btnnex.BackColor = Color.Gray
        Else
            If (ni = 1) Then
                Btnbac.Enabled = False
                Btnnex.Enabled = True
                Btnbac.BackColor = Color.Gray
                Btnnex.BackColor = Color.Green
            ElseIf (ni = 3) Then
                Btnbac.Enabled = True
                Btnnex.Enabled = False
                Btnbac.BackColor = Color.Green
                Btnnex.BackColor = Color.Gray
            Else
                Btnbac.Enabled = True
                Btnnex.Enabled = True
                Btnbac.BackColor = Color.Green
                Btnnex.BackColor = Color.Green
            End If
        End If

    End Sub
    Sub calculation_button(ByVal i As Byte)
        If (i = 0) Then
            Btncal.Enabled = False
            Btncal.BackColor = Color.Gray
        Else
            Btncal.Enabled = True
            Btncal.BackColor = Color.Green
        End If

    End Sub

    Private Sub Btnbac_Click(sender As Object, e As EventArgs) Handles Btnbac.Click
        Lblres.BackColor = Color.White
        Lblres.ForeColor = Color.Black
        If (ni > 1) Then
            ni -= 1
            Move_button(1)
            If (ni = 2) Then
                label_col(2)
                Number_button(0)
                Operation_button(1)
                If (Lblcal.Text <> "") Then
                    clear_button(1)
                Else
                    clear_button(0)
                End If
            End If
            If (ni = 1) Then
                label_col(1)
                Number_button(1)
                Operation_button(0)
                If (Lblnum1.Text <> "") Then
                    clear_button(1)
                Else
                    clear_button(0)
                End If
            End If
        End If
    End Sub

    Private Sub Btnnex_Click(sender As Object, e As EventArgs) Handles Btnnex.Click
        Lblres.BackColor = Color.White
        Lblres.ForeColor = Color.Black
        If (ni < 3) Then
            ni += 1
            Move_button(1)
            If (ni = 2) Then
                label_col(2)
                Number_button(0)
                Operation_button(1)
                If (Lblcal.Text <> "") Then
                    clear_button(1)
                Else
                    clear_button(0)
                End If
            End If
            If (ni = 3) Then
                label_col(3)
                Number_button(1)
                Operation_button(0)
                If (Lblnum2.Text <> "") Then
                    clear_button(1)
                Else
                    clear_button(0)
                End If
            End If
        End If
    End Sub
    Sub label_col(ByRef i As Byte)
        If (i = 1) Then
            Lblnum1.BackColor = Color.Maroon
            Lblnum2.BackColor = Color.White
            Lblcal.BackColor = Color.White
            Lblnum1.ForeColor = Color.White
            Lblnum2.ForeColor = Color.Black
            Lblcal.ForeColor = Color.Black
        ElseIf (i = 2) Then
            Lblnum1.BackColor = Color.White
            Lblnum2.BackColor = Color.White
            Lblcal.BackColor = Color.Maroon
            Lblnum1.ForeColor = Color.Black
            Lblnum2.ForeColor = Color.Black
            Lblcal.ForeColor = Color.White
        Else
            Lblnum1.BackColor = Color.White
            Lblnum2.BackColor = Color.Maroon
            Lblcal.BackColor = Color.White
            Lblnum1.ForeColor = Color.Black
            Lblnum2.ForeColor = Color.White
            Lblcal.ForeColor = Color.Black
        End If
    End Sub
    Private Sub Btnmod_Click(sender As Object, e As EventArgs) Handles Btnmod.Click
        Lblcal.Text = Btnmod.Text
        clear_button(1)
    End Sub

    Private Sub Btndiv_Click(sender As Object, e As EventArgs) Handles Btndiv.Click
        Lblcal.Text = Btndiv.Text
        clear_button(1)
    End Sub

    Private Sub Btnmul_Click(sender As Object, e As EventArgs) Handles Btnmul.Click
        Lblcal.Text = Btnmul.Text
        clear_button(1)
    End Sub

    Private Sub Btnsup_Click(sender As Object, e As EventArgs) Handles Btnsup.Click
        Lblcal.Text = Btnsup.Text
        clear_button(1)
    End Sub

    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click
        Lblcal.Text = Btnadd.Text
        clear_button(1)
    End Sub

    Private Sub Btnexp_Click(sender As Object, e As EventArgs) Handles Btnexp.Click
        Lblcal.Text = Btnexp.Text
        clear_button(1)
    End Sub

    Private Sub Btnind_Click(sender As Object, e As EventArgs) Handles Btnind.Click
        Lblcal.Text = Btnind.Text
        clear_button(1)
    End Sub

    Private Sub Btncon_Click(sender As Object, e As EventArgs) Handles Btncon.Click
        Lblcal.Text = "_"
        clear_button(1)
    End Sub

    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles Btn7.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn7.Text
        Else
            Lblnum2.Text += Btn7.Text
        End If
    End Sub

    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles Btn8.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn8.Text
        Else
            Lblnum2.Text += Btn8.Text
        End If
    End Sub

    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles Btn9.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn9.Text
        Else
            Lblnum2.Text += Btn9.Text
        End If
    End Sub

    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles Btn4.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn4.Text
        Else
            Lblnum2.Text += Btn4.Text
        End If
    End Sub

    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles Btn5.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn5.Text
        Else
            Lblnum2.Text += Btn5.Text
        End If
    End Sub

    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles Btn6.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn6.Text
        Else
            Lblnum2.Text += Btn6.Text
        End If
    End Sub

    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles Btn1.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn1.Text
        Else
            Lblnum2.Text += Btn1.Text
        End If
    End Sub

    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn2.Text
        Else
            Lblnum2.Text += Btn2.Text
        End If
    End Sub

    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles Btn3.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn3.Text
        Else
            Lblnum2.Text += Btn3.Text
        End If
    End Sub

    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles Btn0.Click
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += Btn0.Text
        Else
            Lblnum2.Text += Btn0.Text
        End If
    End Sub

    Private Sub Btnd_Click(sender As Object, e As EventArgs) Handles Btnd.Click
        clear_button(1)
        If (ni = 1) Then
            Dim find = Lblnum1.Text.IndexOf(".")
            If (find = -1) Then
                Lblnum1.Text += Btnd.Text
            End If

        Else
            Dim find = Lblnum2.Text.IndexOf(".")
            If (find = -1) Then
                Lblnum2.Text += Btnd.Text
            End If
        End If
    End Sub

    Private Sub Btncle_Click(sender As Object, e As EventArgs) Handles Btncle.Click
        clear_button(0)
        If (ni = 1) Then
            Lblnum1.Text = ""
        ElseIf (ni = 2) Then
            Lblcal.Text = ""
        Else
            Lblnum2.Text = ""
        End If
    End Sub

    Private Sub Btndel_Click(sender As Object, e As EventArgs) Handles Btndel.Click
        If (ni = 1) Then
            Lblnum1.Text = Lblnum1.Text.Substring(0, Lblnum1.Text.Length - 1)
            If (Lblnum1.Text = "") Then
                clear_button(0)
            End If
        ElseIf (ni = 2) Then
            clear_button(0)
            Lblcal.Text = ""
        Else
            Lblnum2.Text = Lblnum2.Text.Substring(0, Lblnum2.Text.Length - 1)
            If (Lblnum2.Text = "") Then
                clear_button(0)
            End If
        End If
    End Sub
    Private Sub Btncal_Click(sender As Object, e As EventArgs) Handles Btncal.Click
        If (Lblnum1.Text <> "" And Lblnum2.Text <> "" And Lblcal.Text <> "") Then
            If (Lblcal.Text = "%") Then
                Lblres.Text = CDbl(Lblnum1.Text) Mod CDbl(Lblnum2.Text)
            ElseIf (lblcal.Text = "*") Then
                Lblres.Text = CDbl(Lblnum1.Text) * CDbl(Lblnum2.Text)
            ElseIf (Lblcal.Text = "/") Then
                If (CDbl(Lblnum2.Text) = 0) Then
                    Lblres.Text = "Error"
                Else
                    Lblres.Text = CDbl(Lblnum1.Text) / CDbl(Lblnum2.Text)
                End If
            ElseIf (Lblcal.Text = "-") Then
                Lblres.Text = CDbl(Lblnum1.Text) - CDbl(Lblnum2.Text)
            ElseIf (lblcal.Text = "\") Then
                If (CDbl(Lblnum2.Text) = 0) Then
                    Lblres.Text = "Error"
                Else
                    Lblres.Text = CDbl(Lblnum1.Text) \ CDbl(Lblnum2.Text)
                End If
            ElseIf (lblcal.Text = "+") Then
                Lblres.Text = CDbl(Lblnum1.Text) + CDbl(Lblnum2.Text)
            ElseIf (lblcal.Text = "^") Then
                Lblres.Text = CDbl(Lblnum1.Text) ^ CDbl(Lblnum2.Text)
            Else
                Lblres.Text = Lblnum1.Text & "" & Lblnum2.Text
            End If
            Lblres.BackColor = Color.Maroon
            Lblres.ForeColor = Color.White
        End If
    End Sub
End Class
