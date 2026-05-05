Public Class Form1
    Dim ni As Byte
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ni = 1
        Controle_button()
    End Sub
    Private Sub Btnon_Click(sender As Object, e As EventArgs) Handles Btnon.Click
        start_button()
    End Sub
    Sub start_button()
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
        back_button_func()
    End Sub

    Private Sub Btnnex_Click(sender As Object, e As EventArgs) Handles Btnnex.Click
        next_button_func()
    End Sub
    Sub back_button_func()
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
    Sub next_button_func()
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
        op_func(Btnmod.Text)
    End Sub
    Sub op_func(ByVal t As String)
        Lblcal.Text = t
        clear_button(1)
    End Sub
    Private Sub Btndiv_Click(sender As Object, e As EventArgs) Handles Btndiv.Click
        op_func(Btndiv.Text)
    End Sub

    Private Sub Btnmul_Click(sender As Object, e As EventArgs) Handles Btnmul.Click
        op_func(Btnmul.Text)
    End Sub

    Private Sub Btnsup_Click(sender As Object, e As EventArgs) Handles Btnsup.Click
        op_func(Btnsup.Text)
    End Sub

    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click
        op_func(Btnadd.Text)
    End Sub

    Private Sub Btnexp_Click(sender As Object, e As EventArgs) Handles Btnexp.Click
        op_func(Btnexp.Text)
    End Sub

    Private Sub Btnind_Click(sender As Object, e As EventArgs) Handles Btnind.Click
        op_func(Btnind.Text)
    End Sub

    Private Sub Btncon_Click(sender As Object, e As EventArgs) Handles Btncon.Click
        op_func("_")
    End Sub

    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles Btn7.Click
        number_button_event(Btn7.Text)
    End Sub

    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles Btn8.Click
        number_button_event(Btn8.Text)
    End Sub

    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles Btn9.Click
        number_button_event(Btn9.Text)
    End Sub

    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles Btn4.Click
        number_button_event(Btn4.Text)
    End Sub

    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles Btn5.Click
        number_button_event(Btn5.Text)
    End Sub

    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles Btn6.Click
        number_button_event(Btn6.Text)
    End Sub

    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles Btn1.Click
        number_button_event(Btn1.Text)
    End Sub

    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click
        number_button_event(Btn2.Text)
    End Sub

    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles Btn3.Click
        number_button_event(Btn3.Text)
    End Sub
    Sub number_button_event(ByVal t As String)
        clear_button(1)
        If (ni = 1) Then
            Lblnum1.Text += t
        ElseIf (ni = 3) Then
            Lblnum2.Text += t
        End If
    End Sub
    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles Btn0.Click
        number_button_event(Btn0.Text)
    End Sub

    Private Sub Btnd_Click(sender As Object, e As EventArgs) Handles Btnd.Click
        dot_func(Btnd.Text)
    End Sub
    Sub dot_func(ByVal t As String)
        clear_button(1)
        If (ni = 1) Then
            Dim find = Lblnum1.Text.IndexOf(".")
            If (find = -1) Then
                Lblnum1.Text += t
            End If

        Else
            Dim find = Lblnum2.Text.IndexOf(".")
            If (find = -1) Then
                Lblnum2.Text += t
            End If
        End If
    End Sub
    Private Sub Btncle_Click(sender As Object, e As EventArgs) Handles Btncle.Click
        clear_func()
    End Sub
    Sub clear_func()
        clear_button(0)
        If (ni = 1) Then
            Lblnum1.Text = ""
        ElseIf (ni = 2) Then
            Lblcal.Text = ""
        Else
            Lblnum2.Text = ""
        End If
    End Sub
    Sub del_func()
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
    Private Sub Btndel_Click(sender As Object, e As EventArgs) Handles Btndel.Click
        del_func()
    End Sub
    Private Sub Btncal_Click(sender As Object, e As EventArgs) Handles Btncal.Click
        cal_func()
    End Sub
    Sub cal_func()
        If (Lblnum1.Text <> "" And Lblnum2.Text <> "" And Lblcal.Text <> "") Then
            If (Lblcal.Text = "%") Then
                Lblres.Text = CDbl(Lblnum1.Text) Mod CDbl(Lblnum2.Text)
            ElseIf (Lblcal.Text = "*") Then
                Lblres.Text = CDbl(Lblnum1.Text) * CDbl(Lblnum2.Text)
            ElseIf (Lblcal.Text = "/") Then
                If (CDbl(Lblnum2.Text) = 0) Then
                    Lblres.Text = "Error"
                Else
                    Lblres.Text = CDbl(Lblnum1.Text) / CDbl(Lblnum2.Text)
                End If
            ElseIf (Lblcal.Text = "-") Then
                Lblres.Text = CDbl(Lblnum1.Text) - CDbl(Lblnum2.Text)
            ElseIf (Lblcal.Text = "\") Then
                If (CDbl(Lblnum2.Text) = 0) Then
                    Lblres.Text = "Error"
                Else
                    Lblres.Text = CDbl(Lblnum1.Text) \ CDbl(Lblnum2.Text)
                End If
            ElseIf (Lblcal.Text = "+") Then
                Lblres.Text = CDbl(Lblnum1.Text) + CDbl(Lblnum2.Text)
            ElseIf (Lblcal.Text = "^") Then
                Lblres.Text = CDbl(Lblnum1.Text) ^ CDbl(Lblnum2.Text)
            Else
                Lblres.Text = Lblnum1.Text & "" & Lblnum2.Text
            End If
            Lblres.BackColor = Color.Maroon
            Lblres.ForeColor = Color.White
        End If
    End Sub
    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If (e.KeyCode = Keys.W Or e.KeyCode = Keys.Escape) Then
            start_button()
            e.Handled = False
        ElseIf (e.KeyCode = Keys.D1 Or e.KeyCode = Keys.NumPad1) Then
            If (Btn1.Enabled) Then
                number_button_event(Btn1.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D2 Or e.KeyCode = Keys.NumPad2) Then
            If (Btn2.Enabled) Then
                number_button_event(Btn2.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D3 Or e.KeyCode = Keys.NumPad3) Then
            If (Btn3.Enabled) Then
                number_button_event(Btn3.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D4 Or e.KeyCode = Keys.NumPad4) Then
            If (Btn4.Enabled) Then
                number_button_event(Btn4.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D5 Or e.KeyCode = Keys.NumPad5) Then
            If (Btn5.Enabled) Then
                number_button_event(Btn5.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D6 Or e.KeyCode = Keys.NumPad6) Then
            If (Btn6.Enabled) Then
                number_button_event(Btn6.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D7 Or e.KeyCode = Keys.NumPad7) Then
            If (Btn7.Enabled) Then
                number_button_event(Btn7.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D8 Or e.KeyCode = Keys.NumPad8) Then
            If (Btn8.Enabled) Then
                number_button_event(Btn8.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D9 Or e.KeyCode = Keys.NumPad9) Then
            If (Btn9.Enabled) Then
                number_button_event(Btn9.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D0 Or e.KeyCode = Keys.NumPad0) Then
            If (Btn0.Enabled) Then
                number_button_event(Btn0.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.OemPeriod) Then
            If (Btnd.Enabled) Then
                dot_func(Btnd.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D And Btnnex.Enabled) Then
            next_button_func()
            e.Handled = False
        ElseIf (e.KeyCode = Keys.A And Btnbac.Enabled) Then
            back_button_func()
            e.Handled = False
        ElseIf (e.KeyCode = Keys.Divide Or e.KeyCode = Keys.OemQuestion) Then
            If (Btndiv.Enabled) Then
                op_func(Btndiv.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.Add) Then
            If (Btnadd.Enabled) Then
                op_func(Btnadd.Text)
                e.Handled = False
            End If
        ElseIf ((e.KeyCode = Keys.OemMinus) Or (e.KeyCode = Keys.Subtract)) Then
            If (Btnsup.Enabled) Then
                op_func(Btnsup.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.Oem5) Then
            If (Btnind.Enabled) Then
                op_func(Btnind.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.S And Btncon.Enabled) Then
            op_func("_")
            e.Handled = False
        ElseIf (e.KeyCode = Keys.Oemplus) Then
            If (Btncal.Enabled) Then
                cal_func()
                e.Handled = False
            End If

        ElseIf (e.KeyCode = Keys.X Or e.KeyCode = Keys.Back) Then
            If (Btndel.Enabled) Then
                del_func()
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.C And Btncle.Enabled) Then
            clear_func()
            e.Handled = False
        End If
    End Sub
    Private Sub Form1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If (e.KeyChar = "*"c And Btnmul.Enabled) Then
            op_func(Btnmul.Text)
        ElseIf (e.KeyChar = "^"c And Btnexp.Enabled) Then
            op_func(Btnexp.Text)
        ElseIf (e.KeyChar = "+"c And Btnadd.Enabled) Then
            op_func(Btnadd.Text)
        ElseIf (e.KeyChar = "%"c And Btnmod.Enabled) Then
            op_func(Btnmod.Text)
        ElseIf (e.KeyChar = "_"c And Btncon.Enabled) Then
            op_func("_")
        End If
    End Sub
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.Enter
                If (Btncal.Enabled) Then
                    cal_func()
                End If
                Return True

            Case Keys.Space
                If (Btncon.Enabled) Then
                    op_func("_")
                End If
                Return True

            Case Keys.Left
                If (Btnbac.Enabled) Then
                    back_button_func()
                End If
                Return True

            Case Keys.Right
                If (Btnnex.Enabled) Then
                    next_button_func()
                End If
                Return True
        End Select
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Btngot_Click(sender As Object, e As EventArgs) Handles Btngot.Click
        calc_v2.Show()
        Me.Hide()
    End Sub

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        calc_v3.Show()
        Me.Hide()
    End Sub
End Class
