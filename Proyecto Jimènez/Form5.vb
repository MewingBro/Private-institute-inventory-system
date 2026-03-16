
Imports System.Data.SqlClient

Public Class Form5

    Private Sub txtplaca_TextChanged(sender As Object, e As EventArgs) Handles txtplaca.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim placamueble As String
        Dim nombremueble As String
        Dim colormueble As String
        Dim estadomueble As String
        Dim observacionesmueble As String
        placamueble = Trim(txtplaca.Text)
        nombremueble = Trim(txtmueble.Text)
        colormueble = Trim(txtcolor.Text)
        estadomueble = Trim(ComboBox2.Text)
        observacionesmueble = Trim(txtobservaciones2.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into mobiliario values (" & "'" & placamueble & "'" & "," & "'" & nombremueble & "'" & ", " & "'" & colormueble & "'" & ", " & "'" & estadomueble & "'" & ", " & "'" & observacionesmueble & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "mobiliario")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnconsultar_Click(sender As Object, e As EventArgs) Handles btnconsultar.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from mobiliario"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "mobiliario")
            Me.DataGridView1.DataSource = ds.Tables("mobiliario")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim placa As String
        placa = Trim(txtplaca.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from mobiliario where placamueble = " & "'" & placa & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "mobiliario")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnsalir5_Click(sender As Object, e As EventArgs)
        End
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form2.Show()
        Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form3.Show()
        Hide()
    End Sub

    Private Sub btnsalir5_Click_1(sender As Object, e As EventArgs) Handles btnsalir5.Click
        End
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form14.Show()
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class