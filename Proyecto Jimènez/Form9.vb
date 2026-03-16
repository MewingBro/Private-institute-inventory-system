Imports System.Data.SqlClient
Public Class Form9

    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtplaca_TextChanged(sender As Object, e As EventArgs) Handles txtplaca.TextChanged
 
    End Sub

    Private Sub btnconsultar_Click(sender As Object, e As EventArgs) Handles btnconsultar.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from mobiliariolab2"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "mobiliariolab2")
            Me.DataGridView1.DataSource = ds.Tables("mobiliariolab2")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim placamueblelab2 As String
        Dim nombremueblelab2 As String
        Dim colormueblelab2 As String
        Dim estadomueblelab2 As String
        Dim observacionesmueblelab2 As String
        placamueblelab2 = Trim(txtplaca.Text)
        nombremueblelab2 = Trim(txtmueble.Text)
        colormueblelab2 = Trim(txtcolor.Text)
        estadomueblelab2 = Trim(ComboBox2.Text)
        observacionesmueblelab2 = Trim(txtobservaciones2.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into mobiliariolab2 values (" & "'" & placamueblelab2 & "'" & "," & "'" & nombremueblelab2 & "'" & ", " & "'" & colormueblelab2 & "'" & ", " & "'" & estadomueblelab2 & "'" & ", " & "'" & observacionesmueblelab2 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "mobiliariolab2")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim placa As String
        placa = Trim(txtplaca.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from mobiliariolab2 where placamueblelab2 = " & "'" & placa & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "mobiliariolab2")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnsalir5_Click(sender As Object, e As EventArgs) Handles btnsalir5.Click
        End
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form3.Show()
        Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form2.Show()
        Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form15.Show()
    End Sub
End Class