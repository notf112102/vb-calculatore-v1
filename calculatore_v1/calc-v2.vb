Public Class calc_v2
    Dim op_press As Byte
    Dim arr() As Char = {"+", "-", "_", "\", "/", "*", "^", "%"}
    Sub start_button()
        Dim txt = Btnon.Text
        op_press = 0
        If (txt = "Off") Then
            Btnon.Text = "On"
            Content.BackColor = Color.LightBlue
            label_col(1)
            Number_button(1)
        Else
            Btnon.Text = "Off"
            Content.BackColor = Color.Black
            label_col(0)
            Controle_button()
        End If
    End Sub
    Sub Controle_button()
        Number_button(0)
        dot_button(0)
        Operation_button(0)
        clear_button(0)
        calculation_button(0)
    End Sub
    Sub calculation_button(ByVal i As Byte)
        If (i = 0) Then
            Btncal.Enabled = False
            Btncal.BackColor = Color.Gray
        Else
            Btncal.Enabled = True
            Btncal.BackColor = Color.Blue
        End If

    End Sub
    Sub dot_button(ByVal i As Byte)
        If (i = 0) Then
            Btnd.Enabled = False
            Btnd.BackColor = Color.Gray
        Else
            Btnd.Enabled = True
            Btnd.BackColor = Color.Maroon
        End If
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
        End If
    End Sub
    Sub label_col(ByVal i As Byte)
        If (i = 0) Then
            Lblnum.BackColor = Color.White
            Lblnum.ForeColor = Color.Black
            Lblres.BackColor = Color.White
            Lblres.ForeColor = Color.Black
            Lblnum.Text = ""
            Lblres.Text = ""
        Else
            Lblnum.BackColor = Color.Maroon
            Lblnum.ForeColor = Color.White
            Lblres.BackColor = Color.Maroon
            Lblres.ForeColor = Color.White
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
            Btnmod.BackColor = Color.Green
            Btnmul.BackColor = Color.Green
            Btnadd.BackColor = Color.Green
            Btnsup.BackColor = Color.Green
            Btnind.BackColor = Color.Green
            Btnexp.BackColor = Color.Green
            Btndiv.BackColor = Color.Green
            Btncon.BackColor = Color.Green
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
            Btncle.BackColor = Color.Orange
            Btndel.BackColor = Color.Orange
        End If
    End Sub

    Private Sub Btnon_Click(sender As Object, e As EventArgs) Handles Btnon.Click
        start_button()
    End Sub

    Private Sub calc_v2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Controle_button()
    End Sub
    Private Sub Btngot_Click(sender As Object, e As EventArgs) Handles Btngot.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub calc_v2_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
    Sub number_button_event(ByVal t As Char)
        clear_button(1)
        Operation_button(1)
        Lblnum.Text += t
        If (op_press = 0) Then
            calculation_button(0)
            Dim find = Lblnum.Text.IndexOf(".")
            If (find = -1) Then
                dot_button(1)
            Else
                dot_button(0)
            End If
        Else
            calculation_button(1)
            Dim text = Lblnum.Text
            Dim str = text.Substring(op_press)
            Dim find = str.IndexOf(".")
            If (find = -1) Then
                dot_button(1)
            Else
                dot_button(0)
            End If
        End If
    End Sub
    Sub operation_button_event(ByVal t As Char)
        dot_button(0)
        calculation_button(0)
        Dim txt = Lblnum.Text(Lblnum.Text.Length - 1)
        Dim find = 0
        For i = 0 To arr.Length - 1
            If (arr(i) = txt) Then
                find = 1
            End If
        Next
        If (find = 1) Then
            Dim str = Lblnum.Text.Substring(0, Lblnum.Text.Length - 1) & t
            Lblnum.Text = str
        Else
            Lblnum.Text += t
        End If
        op_press = Lblnum.Text.LastIndexOf(t)
    End Sub
    Private Sub Btnd_Click(sender As Object, e As EventArgs) Handles Btnd.Click, Btn0.Click
        dot_func(".")
    End Sub
    Sub dot_func(ByVal t As Char)
        Lblnum.Text += t
        Operation_button(0)
        calculation_button(0)
        dot_button(0)
    End Sub
    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles Btn0.Click
        number_button_event("0")
    End Sub
    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles Btn1.Click
        number_button_event("1")
    End Sub
    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click
        number_button_event("2")
    End Sub
    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles Btn3.Click
        number_button_event("3")
    End Sub
    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles Btn4.Click
        number_button_event("4")
    End Sub
    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles Btn5.Click
        number_button_event("5")
    End Sub
    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles Btn6.Click
        number_button_event("6")
    End Sub
    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles Btn7.Click
        number_button_event("7")
    End Sub
    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles Btn8.Click
        number_button_event("8")
    End Sub
    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles Btn9.Click
        number_button_event("9")
    End Sub

    Private Sub Btnmod_Click(sender As Object, e As EventArgs) Handles Btnmod.Click
        operation_button_event("%")
    End Sub

    Private Sub Btndiv_Click(sender As Object, e As EventArgs) Handles Btndiv.Click
        operation_button_event("/")
    End Sub

    Private Sub Btnmul_Click(sender As Object, e As EventArgs) Handles Btnmul.Click
        operation_button_event("*")
    End Sub

    Private Sub Btnsup_Click(sender As Object, e As EventArgs) Handles Btnsup.Click
        operation_button_event("-")
    End Sub

    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click
        operation_button_event("+")
    End Sub

    Private Sub Btnexp_Click(sender As Object, e As EventArgs) Handles Btnexp.Click
        operation_button_event("^")
    End Sub

    Private Sub Btncon_Click(sender As Object, e As EventArgs) Handles Btncon.Click
        operation_button_event("_")
    End Sub

    Private Sub Btnind_Click(sender As Object, e As EventArgs) Handles Btnind.Click
        operation_button_event("\")
    End Sub
    Private Sub calc_v2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If (e.KeyChar = "*"c And Btnmul.Enabled) Then
            operation_button_event("*")
        ElseIf (e.KeyChar = "%"c And Btnmod.Enabled) Then
            operation_button_event("%")
        ElseIf (e.KeyChar = "\"c And Btnind.Enabled) Then
            operation_button_event("\")
        ElseIf (e.KeyChar = "+"c And Btnadd.Enabled) Then
            operation_button_event("+")
        ElseIf (e.KeyChar = "-"c And Btnsup.Enabled) Then
            operation_button_event("-")
        ElseIf (e.KeyChar = "/"c And Btndiv.Enabled) Then
            operation_button_event("/")
        ElseIf (e.KeyChar = "^"c And Btnexp.Enabled) Then
            operation_button_event("^")
        ElseIf (e.KeyChar = "_"c And Btncon.Enabled) Then
            operation_button_event("_")
        ElseIf (e.KeyChar = "."c And Btnd.Enabled) Then
            dot_func(".")
        End If
    End Sub
    Private Sub calc_v2_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If (e.KeyCode = Keys.Escape) Then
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
        ElseIf ((e.KeyCode = Keys.D5 AndAlso Not e.Shift) Or e.KeyCode = Keys.NumPad5) Then
            If (Btn5.Enabled) Then
                number_button_event(Btn5.Text)
                e.Handled = False
            End If
        ElseIf ((e.KeyCode = Keys.D6 AndAlso Not e.Shift) Or e.KeyCode = Keys.NumPad6) Then
            If (Btn6.Enabled) Then
                number_button_event(Btn6.Text)
                e.Handled = False
            End If
        ElseIf (e.KeyCode = Keys.D7 Or e.KeyCode = Keys.NumPad7) Then
            If (Btn7.Enabled) Then
                number_button_event(Btn7.Text)
                e.Handled = False
            End If
        ElseIf ((e.KeyCode = Keys.D8 AndAlso Not e.Shift) Or e.KeyCode = Keys.NumPad8) Then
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
        ElseIf (e.KeyCode = Keys.Back And Btndel.Enabled) Then
            delete_button_event()
        End If
    End Sub
    Private Sub Btncle_Click(sender As Object, e As EventArgs) Handles Btncle.Click
        Clear_button_event()
    End Sub
    Sub Clear_button_event()
        op_press = 0
        clear_button(0)
        dot_button(0)
        Operation_button(0)
        calculation_button(0)
        Lblnum.Text = ""
    End Sub
    Sub delete_button_event()
        Lblnum.Text = Lblnum.Text.Substring(0, Lblnum.Text.Length - 1)
        If (Lblnum.Text = "") Then
            clear_button(0)
            Operation_button(0)
            calculation_button(0)
            dot_button(0)
        Else
            Dim txt = Lblnum.Text(Lblnum.Text.Length - 1)
            Dim find = 0
            For i = 0 To arr.Length - 1
                If (txt = arr(i)) Then
                    find = 1
                End If
            Next
            If (find = 1) Then
                dot_button(0)
                calculation_button(0)
            Else
                If (txt = ".") Then
                    Operation_button(0)
                    calculation_button(0)
                Else
                    Operation_button(1)
                    If (op_press = 0) Then
                        calculation_button(0)
                        Dim fifi = Lblnum.Text.IndexOf(".")
                        If (fifi = -1) Then
                            dot_button(1)
                        Else
                            dot_button(0)
                        End If
                    Else
                        Dim gigi = Lblnum.Text
                        Dim ms = 0
                        For i = 0 To arr.Length - 1
                            For j = 0 To gigi.Length - 1
                                If (arr(i) = gigi(j)) Then
                                    ms = 1
                                    op_press = j
                                End If
                            Next
                        Next
                        If (ms = 0) Then
                            op_press = 0
                            calculation_button(0)
                        Else
                            calculation_button(1)
                        End If
                        Dim text = Lblnum.Text
                        Dim str = text.Substring(op_press)
                        Dim fifi = str.IndexOf(".")
                        If (fifi = -1) Then
                            dot_button(1)
                        Else
                            dot_button(0)
                        End If
                    End If
                End If
            End If
        End If
    End Sub
    Sub My_calculation(ByRef str As String, ByVal find As Byte, ByVal arr() As Char, ByVal sym As String, ByRef My_error As Byte)
        Dim gigi = str.Substring(0, find)
        Dim max = 0
        Dim min = str.Length
        For j = 0 To arr.Length - 1
            For v = 0 To gigi.Length - 1
                If (arr(j) = gigi(v)) Then
                    If (max < v) Then
                        max = v
                    End If
                End If
            Next
        Next
        For j = 0 To arr.Length - 1
            For v = find + 1 To str.Length - 1
                If (arr(j) = str(v)) Then
                    If (min > v) Then
                        min = v
                    End If
                End If
            Next
        Next
        Dim center As String
        If max = 0 Then
            center = str.Substring(max, min - max)
        Else
            center = str.Substring(max + 1, min - max - 1)
        End If
        Dim num1 = center.Substring(0, center.IndexOf(sym))
        Dim num2 = center.Substring(center.IndexOf(sym) + 1)
        Dim res As Double
        If (sym = "%") Then
            If (Val(num2) = 0) Then
                My_error = 1
                str = "Math Error"
            Else
                res = CDbl(num1) Mod CDbl(num2)
            End If
        ElseIf (sym = "/") Then
            If (Val(num2) = 0) Then
                My_error = 1
                str = "Math Error"
            Else
                res = CDbl(num1) / CDbl(num2)
            End If
        ElseIf (sym = "\") Then
            If (Val(num2) = 0) Then
                My_error = 1
                str = "Math Error"
            Else
                res = CDbl(num1) \ CDbl(num2)
            End If
        ElseIf (sym = "^") Then
            res = CDbl(num1) ^ CDbl(num2)
        ElseIf (sym = "*") Then
            res = CDbl(num1) * CDbl(num2)
        ElseIf (sym = "+") Then
            res = CDbl(num1) + CDbl(num2)
        Else
            If (num1 < num2) Then
            End If
            res = CDbl(num1) - CDbl(num2)
        End If
        If (My_error = 0) Then
            If (max = 0 And min = str.Length) Then
                str = res
            ElseIf (max = 0) Then
                Dim strRight = str.Substring(min)
                str = res & strRight
            ElseIf (min = str.Length) Then
                Dim strLeft = str.Substring(0, max + 1)
                str = strLeft & res
            Else
                Dim strLeft = str.Substring(0, max + 1)
                Dim strRight = str.Substring(min)
                str = strLeft & res & strRight
            End If
        End If
    End Sub
    Sub Calculation_button_event()
        Dim str = Lblnum.Text
        Dim find = str.IndexOf("_")
        Dim find_exp = str.IndexOf("^")
        Dim My_error As Byte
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
        If (find_exp <> -1) Then
            Dim count_exp As Byte
            For i = 0 To str.Length - 1
                If (str(i) = "^") Then
                    count_exp += 1
                End If
            Next
            For i = 1 To count_exp
                My_calculation(str, find_exp, arr, "^", My_error)
            Next
        End If
        While (str.IndexOf("*") <> -1 Or str.IndexOf("\") <> -1 Or str.IndexOf("/") <> -1 Or str.IndexOf("%") <> -1)
            If (My_error = 0) Then
                Dim find_mod = str.IndexOf("%")
                Dim find_ind = str.IndexOf("\")
                Dim find_div = str.IndexOf("/")
                Dim find_mul = str.IndexOf("*")
                Dim find_arr() = {find_mod, find_ind, find_div, find_mul}
                Dim op_arr As New List(Of Integer)
                For i = 0 To find_arr.Length - 1
                    If (find_arr(i) <> -1) Then
                        op_arr.Add(find_arr(i))
                    End If
                Next
                Dim op_min = op_arr(0)
                For i = 1 To op_arr.Count - 1
                    If (op_min > op_arr(i)) Then
                        op_min = op_arr(i)
                    End If
                Next
                If (find_mod <> -1 And find_mod = op_min) Then
                    My_calculation(str, find_mod, arr, "%", My_error)
                ElseIf (find_ind <> -1 And find_ind = op_min) Then
                    My_calculation(str, find_ind, arr, "\", My_error)
                ElseIf (find_div <> -1 And find_div = op_min) Then
                    My_calculation(str, find_div, arr, "/", My_error)
                Else
                    My_calculation(str, find_mul, arr, "*", My_error)
                End If
            Else
                str = "Math Error"
                Exit While
            End If
        End While
        While (str.IndexOf("+") <> -1 Or str.IndexOf("-") <> -1)
            If (My_error = 0) Then
                Dim find_add = str.IndexOf("+")
                Dim find_sup = str.IndexOf("-")
                If (find_sup = 0) Then
                    Dim find_next_add = str.IndexOf("+", 1)
                    Dim find_next_sup = str.IndexOf("-", 1)
                    If (find_next_add = -1 And find_next_sup = -1) Then
                        Exit While
                    ElseIf (find_next_add = -1 And find_next_sup <> -1) Then
                        Dim gigi = str.Substring(1)
                        Dim fifi() As String = gigi.Split("-"c)
                        Dim some As Double
                        For i = 0 To fifi.Length - 1
                            some += CDbl(fifi(i))
                        Next
                        str = "-" & some
                        Exit While
                    ElseIf (find_next_add <> -1 And find_next_sup = -1) Then
                        Dim gigi = str.Substring(find_next_add + 1)
                        Dim fifi() As String = gigi.Split("+")
                        Dim some As Double
                        For i = 0 To fifi.Length - 1
                            some += CDbl(fifi(i))
                        Next
                        Dim num1 = str.Substring(1, find_next_add - 1)
                        num1 = CDbl(num1)
                        num1 = some - num1
                        str = num1
                        Exit While
                    Else
                        Dim plus = str.IndexOf("+", 1)
                        Dim mines = str.IndexOf("-", 1)
                        Dim num1, num2 As String
                        Dim res As Double
                        If (plus < mines) Then
                            num1 = str.Substring(1, plus - 1)
                            Dim txt = str.Substring(plus + 1)
                            Dim next_plus = txt.IndexOf("+")
                            Dim next_mines = txt.IndexOf("-")
                            Dim next_plus_str = str.IndexOf("+", plus + 1)
                            Dim next_mines_str = str.IndexOf("-", plus + 1)
                            If (next_plus <> -1 And next_mines <> -1) Then
                                If (next_plus < next_mines) Then
                                    num2 = txt.Substring(0, next_plus)
                                    str = str.Substring(next_plus_str)
                                Else
                                    num2 = txt.Substring(0, next_mines)
                                    str = str.Substring(next_mines_str)
                                End If
                            ElseIf (next_plus <> -1 And next_mines = -1) Then
                                num2 = txt.Substring(0, next_plus)
                                str = str.Substring(next_plus_str)
                            ElseIf (next_plus = -1 And next_mines <> -1) Then
                                num2 = txt.Substring(0, next_mines)
                                str = str.Substring(next_mines_str)
                            End If
                            res = CDbl(num2) - CDbl(num1)
                            str = res & str
                        Else
                            num1 = str.Substring(1, mines - 1)
                            Dim txt = str.Substring(mines + 1)
                            Dim next_plus = txt.IndexOf("+")
                            Dim next_mines = txt.IndexOf("-")
                            Dim next_plus_str = str.IndexOf("+", mines + 1)
                            Dim next_mines_str = str.IndexOf("-", mines + 1)
                            If (next_plus <> -1 And next_mines <> -1) Then
                                If (next_plus < next_mines) Then
                                    num2 = txt.Substring(0, next_plus)
                                    str = str.Substring(next_plus_str)
                                Else
                                    num2 = txt.Substring(0, next_mines)
                                    str = str.Substring(next_mines_str)
                                End If
                            ElseIf (next_plus = -1 And next_mines <> -1) Then
                                num2 = txt.Substring(0, next_mines)
                                str = str.Substring(next_mines_str)
                            ElseIf (next_plus <> -1 And next_mines = -1) Then
                                num2 = txt.Substring(0, next_plus)
                                str = str.Substring(next_plus_str)
                            End If
                            res = CDbl(num1) + CDbl(num2)
                            res = "-" & res
                            str = res & str
                        End If
                    End If
                Else
                    Dim find_arr() = {find_add, find_sup}
                    Dim op_arr As New List(Of Integer)
                    For i = 0 To find_arr.Length - 1
                        If (find_arr(i) <> -1) Then
                            op_arr.Add(find_arr(i))
                        End If
                    Next
                    Dim op_min = op_arr(0)
                    For i = 1 To op_arr.Count - 1
                        If (op_min > op_arr(i)) Then
                            op_min = op_arr(i)
                        End If
                    Next
                    If (find_add <> -1 And find_add = op_min) Then
                        My_calculation(str, find_add, arr, "+", My_error)
                    Else
                        My_calculation(str, find_sup, arr, "-", My_error)
                    End If
                End If
            Else
                str = "Math Error"
                Exit While
            End If
        End While
        Lblres.Text = str
    End Sub
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.Enter
                If (Btncal.Enabled) Then
                    Calculation_button_event()
                End If
                Return True

            Case Keys.Space
                If (Btncle.Enabled) Then
                    Clear_button_event()
                End If
                Return True
        End Select
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function
    Private Sub Btndel_Click(sender As Object, e As EventArgs) Handles Btndel.Click
        delete_button_event()
    End Sub
    Private Sub Btncal_Click(sender As Object, e As EventArgs) Handles Btncal.Click
        Calculation_button_event()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        calc_v3.Show()
        Me.Hide()
    End Sub
End Class