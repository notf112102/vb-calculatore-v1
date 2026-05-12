Public Class calc_v3
    Dim arr() As Char = {"+", "-", "_", "*", "/", "\", "^", "%"}
    Dim allow_op, allow_dot, op_press As Byte
    Private Sub Btncle_Click(sender As Object, e As EventArgs) Handles Btncle.Click
        Lblnum.Text = ""
        op_press = 0
    End Sub
    Private Sub Btnmod_Click(sender As Object, e As EventArgs) Handles Btnmod.Click
        Button_operation_func("%")
    End Sub
    Private Sub Btnmul_Click(sender As Object, e As EventArgs) Handles Btnmul.Click
        Button_operation_func("*")
    End Sub
    Private Sub Btndiv_Click(sender As Object, e As EventArgs) Handles Btndiv.Click
        Button_operation_func("/")
    End Sub
    Private Sub Btnind_Click(sender As Object, e As EventArgs) Handles Btnind.Click
        Button_operation_func("\")
    End Sub
    Private Sub Btnexp_Click(sender As Object, e As EventArgs) Handles Btnexp.Click
        Button_operation_func("^")
    End Sub
    Private Sub Btnadd_Click(sender As Object, e As EventArgs) Handles Btnadd.Click
        Button_operation_func("+")
    End Sub
    Private Sub Btnsup_Click(sender As Object, e As EventArgs) Handles Btnsup.Click
        Button_operation_func("-")
    End Sub
    Private Sub Btncon_Click(sender As Object, e As EventArgs) Handles Btncon.Click
        Button_operation_func("_")
    End Sub
    Sub Button_operation_func(ByVal ch As Char)
        Dim caretIndex As Integer = Lblnum.SelectionStart
        Dim str = Lblnum.Text
        If (str <> "" And caretIndex <> 0) Then
            If (caretIndex = str.Length) Then
                If (op_press = 1) Then
                    Dim op As New String(arr)
                    If (op.Contains(str(str.Length - 1))) Then
                        str = str.Substring(0, str.Length - 1)
                        str = str + ch
                        Lblnum.Text = str
                        Lblnum.SelectionStart = str.Length
                    Else
                        str &= ch
                        Lblnum.Text = str
                        Lblnum.SelectionStart = str.Length
                        op_press = 1
                    End If
                Else
                    str &= ch
                    Lblnum.Text = str
                    Lblnum.SelectionStart = str.Length
                    op_press = 1
                End If
            Else
                Dim ch_1 As Char = str(caretIndex - 1)
                Dim ch_2 As Char = str(caretIndex)
                Dim op_ch As New String(arr)
                Dim isOp_1 As Boolean = op_ch.Contains(ch_1)
                Dim isOp_2 As Boolean = op_ch.Contains(ch_2)
                Dim gigi, fifi As String
                If (isOp_1) Then
                    gigi = str.Substring(0, caretIndex - 1)
                    fifi = str.Substring(caretIndex)
                    str = gigi & ch & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex
                ElseIf (isOp_2) Then
                    gigi = str.Substring(0, caretIndex)
                    fifi = str.Substring(caretIndex + 1)
                    str = gigi & ch & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 1
                ElseIf (isOp_1 And isOP_2) Then
                    gigi = str.Substring(0, caretIndex - 1)
                    fifi = str.Substring(caretIndex + 1)
                    str = gigi & ch & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 1
                Else
                    gigi = str.Substring(0, caretIndex)
                    fifi = str.Substring(caretIndex)
                    str = gigi & ch & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 1
                End If
            End If
        End If
    End Sub
    Private Sub Btnd_Click(sender As Object, e As EventArgs) Handles Btnd.Click
        Button_dot_func()
    End Sub
    Private Sub Btncal_Click(sender As Object, e As EventArgs) Handles Btncal.Click
        Calculation_button_event()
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
                str = "Error"
            Else
                Try
                    res = CDbl(num1) Mod CDbl(num2)
                Catch ex As Exception
                    My_error = 1
                    str = "Error"
                End Try

            End If
        ElseIf (sym = "/") Then
            If (Val(num2) = 0) Then
                My_error = 1
                str = "Error"
            Else
                Try
                    res = CDbl(num1) / CDbl(num2)
                Catch ex As Exception
                    My_error = 1
                    str = "Error"
                End Try
            End If
        ElseIf (sym = "\") Then
            If (Val(num2) = 0) Then
                My_error = 1
                str = "Error"
            Else
                Try
                    res = CDbl(num1) \ CDbl(num2)
                Catch ex As Exception
                    My_error = 1
                    str = "Error"
                End Try
            End If
        ElseIf (sym = "^") Then
            Try
                res = CDbl(num1) ^ CDbl(num2)
            Catch ex As Exception
                My_error = 1
                str = "Error"
            End Try
        ElseIf (sym = "*") Then
            Try
                res = CDbl(num1) * CDbl(num2)
            Catch ex As Exception
                My_error = 1
                str = "Error"
            End Try
        ElseIf (sym = "+") Then
            Try
                res = CDbl(num1) + CDbl(num2)
            Catch ex As Exception
                My_error = 1
                str = "Error"
            End Try
        Else
            If (num1 < num2) Then
            End If
            Try
                res = CDbl(num1) - CDbl(num2)
            Catch ex As Exception
                My_error = 1
                str = "Error"
            End Try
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
        Dim My_error As Byte
        While (str.IndexOf("_") <> -1)
            Dim find = str.IndexOf("_")
            Dim gigi = str.Substring(0, find)
            Dim fifi = str.Substring(find + 1)
            str = gigi & fifi
        End While
        While (str.IndexOf("^") <> -1)
            Dim find_exp = str.IndexOf("^")
            My_calculation(str, find_exp, arr, "^", My_error)
        End While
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
                            Try
                                some += CDbl(fifi(i))
                            Catch ex As Exception
                                str = "Error"
                                My_error = 1
                                Exit For
                            End Try
                        Next
                        If (My_error = 0) Then
                            str = "-" & some
                        End If
                        Exit While
                    ElseIf (find_next_add <> -1 And find_next_sup = -1) Then
                        Dim gigi = str.Substring(find_next_add + 1)
                        Dim fifi() As String = gigi.Split("+")
                        Dim some As Double
                        For i = 0 To fifi.Length - 1
                            Try
                                some += CDbl(fifi(i))
                            Catch ex As Exception
                                My_error = 1
                                str = "Error"
                                Exit For
                            End Try
                        Next
                        If (My_error = 0) Then
                            Dim num1 = str.Substring(1, find_next_add - 1)
                            Try
                                num1 = CDbl(num1)
                                num1 = some - num1
                            Catch ex As Exception
                                My_error = 1
                                str = "Error"
                            End Try
                            If (My_error = 0) Then
                                str = num1
                            End If
                        End If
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
                            Try
                                res = CDbl(num2) - CDbl(num1)
                            Catch ex As Exception
                                My_error = 1
                                str = "Error"
                            End Try
                            If (My_error = 0) Then
                                str = res & str
                            End If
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
                            Try
                                res = CDbl(num1) + CDbl(num2)
                            Catch ex As Exception
                                My_error = 1
                                str = "Error"
                            End Try
                            If (My_error = 0) Then
                                res = "-" & res
                                str = res & str
                            End If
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
                str = "Error"
                Exit While
            End If
        End While
        Lblres.Text = str
    End Sub
    Sub Add_num_func(ByVal ch As Char)
        Dim caretIndex As Integer = Lblnum.SelectionStart
        Dim str = Lblnum.Text
        If (caretIndex = str.Length Or str = "") Then
            str += ch
        Else
            Dim gigi = str.Substring(0, caretIndex)
            Dim fifi = str.Substring(caretIndex)
            str = gigi & ch & fifi
        End If
        Lblnum.Text = str
        Lblnum.SelectionStart = caretIndex + 1
    End Sub
    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles Btn0.Click
        Add_num_func("0")
    End Sub
    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles Btn1.Click
        Add_num_func("1")
    End Sub
    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click
        Add_num_func("2")
    End Sub
    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles Btn3.Click
        Add_num_func("3")
    End Sub
    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles Btn4.Click
        Add_num_func("4")
    End Sub
    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles Btn5.Click
        Add_num_func("5")
    End Sub
    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles Btn6.Click
        Add_num_func("6")
    End Sub
    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles Btn7.Click
        Add_num_func("7")
    End Sub
    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles Btn8.Click
        Add_num_func("8")
    End Sub
    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles Btn9.Click
        Add_num_func("9")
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
        Dim allowedChars As New String(arr)
        If Not Char.IsDigit(e.KeyChar) AndAlso
           Not Char.IsControl(e.KeyChar) AndAlso
           Not allowedChars.Contains(e.KeyChar) AndAlso
           e.KeyChar <> "." Then
            e.Handled = True
        Else
            If (Char.IsDigit(e.KeyChar)) Then
                op_press = 0
            ElseIf (e.KeyChar = ".") Then
                find_dot_func(e)
            ElseIf (allowedChars.Contains(e.KeyChar)) Then
                Operation_func(e, e.KeyChar)
            End If
        End If
    End Sub
    Sub Button_dot_func()
        Dim caretIndex As Integer = Lblnum.SelectionStart
        Dim str = Lblnum.Text
        Dim op_allow As New String(arr)
        If (str <> "" And caretIndex <> 0) Then
            Dim isOp As Boolean = op_allow.Contains(str(caretIndex - 1))
            If (Not isOp) Then
                Dim max, min As SByte
                For i = 0 To arr.Length - 1
                    For j = 0 To caretIndex - 1
                        If (arr(i) = str(j)) Then
                            If (max < j) Then
                                max = j
                            End If
                        End If
                    Next
                Next
                min = -1
                For i = 0 To arr.Length - 1
                    For j = caretIndex To str.Length - 1
                        If (arr(i) = str(j)) Then
                            If (min = -1) Then
                                min = j
                            Else
                                If (min > j) Then
                                    min = j
                                End If
                            End If
                        End If
                    Next
                Next
                Dim find_dot As SByte
                Dim num As String
                If (min <> -1) Then
                    If (max <> 0) Then
                        num = str.Substring(max + 1, min - max + 1)
                    Else
                        num = str.Substring(0, min)
                    End If
                Else
                    num = str.Substring(max)
                End If
                find_dot = num.IndexOf(".")
                If (find_dot = -1) Then
                    Dim gigi = str.Substring(0, caretIndex)
                    Dim fifi = str.Substring(caretIndex)
                    str = gigi & "." & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 1
                End If
            Else
                Dim min = -1
                For i = 0 To arr.Length - 1
                    For j = caretIndex To str.Length - 1
                        If (arr(i) = str(j)) Then
                            If (min = -1) Then
                                min = j
                            Else
                                If (min > j) Then
                                    min = j
                                End If
                            End If
                        End If
                    Next
                Next
                MsgBox("Min: " & min)
                MsgBox("Caret index: " & caretIndex)
                Dim find As SByte
                Dim num As String
                If (min = -1) Then
                    num = str.Substring(caretIndex - 1)
                Else
                    num = str.Substring(caretIndex - 1, min - (caretIndex - 1))
                End If
                MsgBox("num: " & num)
                find = num.IndexOf(".")
                If (find = -1) Then
                    Dim gigi = str.Substring(0, caretIndex)
                    Dim fifi = str.Substring(caretIndex)
                    str = gigi & "0." & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 2
                End If
            End If
        Else
            Dim min = -1
            For i = 0 To arr.Length - 1
                For j = caretIndex To str.Length - 1
                    If (arr(i) = str(j)) Then
                        If (min = -1) Then
                            min = j
                        Else
                            If (min > j) Then
                                min = j
                            End If
                        End If
                    End If
                Next
            Next
            Dim find As SByte
            Dim num As String = ""
            If (min = -1) Then
                If (str = "") Then
                    str = "0."
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 2
                Else
                    num = str.Substring(0)
                    find = num.IndexOf(".")
                    If (find = -1) Then
                        str = "0." & str
                        Lblnum.Text = str
                        Lblnum.SelectionStart = caretIndex + 2
                    End If
                End If
            Else
                num = str.Substring(0, min)
                find = num.IndexOf(".")
                If (find = -1) Then
                    str = "0." & str
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 2
                End If
            End If
        End If
    End Sub
    Sub Operation_func(ByRef e As Object, ByVal ch As Char)
        Dim caretIndex As Integer = Lblnum.SelectionStart
        Dim str = Lblnum.Text
        If (str <> "" And caretIndex <> 0) Then
            If (caretIndex = str.Length) Then
                If (op_press = 1) Then
                    str = str.Substring(0, str.Length - 1)
                    Lblnum.Text = str
                    Lblnum.SelectionStart = str.Length
                Else
                    op_press = 1
                End If
            Else
                Dim ch_1 As Char = str(caretIndex - 1)
                Dim ch_2 As Char = str(caretIndex)
                Dim op_ch As New String(arr)
                Dim isOp_1 As Boolean = op_ch.Contains(ch_1)
                Dim isOp_2 As Boolean = op_ch.Contains(ch_2)
                Dim gigi, fifi As String
                If (isOp_1) Then
                    gigi = str.Substring(0, caretIndex - 1)
                    fifi = str.Substring(caretIndex)
                    str = gigi & ch & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex
                    e.handled = True
                ElseIf (isOp_2) Then
                    gigi = str.Substring(0, caretIndex)
                    fifi = str.Substring(caretIndex + 1)
                    str = gigi & ch & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 1
                    e.handled = True
                End If
            End If
        Else
            e.handled = True
        End If
    End Sub
    Sub find_dot_func(ByRef e As Object)
        Dim caretIndex As Integer = Lblnum.SelectionStart
        Dim str = Lblnum.Text
        Dim op_allow As New String(arr)
        If (str <> "" And caretIndex <> 0) Then
            Dim isOp As Boolean = op_allow.Contains(str(caretIndex - 1))
            If (Not isOp) Then
                Dim max, min As SByte
                For i = 0 To arr.Length - 1
                    For j = 0 To caretIndex - 1
                        If (arr(i) = str(j)) Then
                            If (max < j) Then
                                max = j
                            End If
                        End If
                    Next
                Next
                min = -1
                For i = 0 To arr.Length - 1
                    For j = caretIndex To str.Length - 1
                        If (arr(i) = str(j)) Then
                            If (min = -1) Then
                                min = j
                            Else
                                If (min > j) Then
                                    min = j
                                End If
                            End If
                        End If
                    Next
                Next
                Dim find_dot As SByte
                Dim num As String
                If (min <> -1) Then
                    If (max <> 0) Then
                        num = str.Substring(max + 1, min - max + 1)
                    Else
                        num = str.Substring(0, min)
                    End If
                    find_dot = num.IndexOf(".")
                Else
                    num = str.Substring(max)
                    find_dot = num.IndexOf(".")
                End If
                If (find_dot <> -1) Then
                    e.handled = True
                End If
            Else
                Dim min = -1
                For i = 0 To arr.Length - 1
                    For j = caretIndex To str.Length - 1
                        If (arr(i) = str(j)) Then
                            If (min = -1) Then
                                min = j
                            Else
                                If (min > j) Then
                                    min = j
                                End If
                            End If
                        End If
                    Next
                Next
                Dim find As SByte
                Dim num As String
                If (min = -1) Then
                    num = str.Substring(caretIndex - 1)
                Else
                    num = str.Substring(caretIndex - 1, min - (caretIndex - 1))
                End If
                find = num.IndexOf(".")
                If (find = -1) Then
                    Dim gigi = str.Substring(0, caretIndex)
                    Dim fifi = str.Substring(caretIndex)
                    str = gigi & "0." & fifi
                    Lblnum.Text = str
                    Lblnum.SelectionStart = caretIndex + 2
                    e.handled = True
                Else
                    e.handled = True
                End If
            End If
        Else
            e.handled = True
        End If
    End Sub
    Private Sub calc_v3_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If (e.KeyCode = Keys.Enter) Then
            Calculation_button_event()
        Else
            Lblnum.Focus()
        End If
    End Sub
End Class