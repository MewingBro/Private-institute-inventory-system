Imports System.Data.SqlClient
Public Class Form10

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim placamueblelab3 As String
        Dim nombremueblelab3 As String
        Dim colormueblelab3 As String
        Dim estadomueblelab3 As String
        Dim observacionesmueblelab3 As String
        placamueblelab3 = Trim(txtplaca.Text)
        nombremueblelab3 = Trim(txtmueble.Text)
        colormueblelab3 = Trim(txtcolor.Text)
        estadomueblelab3 = Trim(ComboBox2.Text)
        observacionesmueblelab3 = Trim(txtobservaciones2.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into mobiliariolab3 values (" & "'" & placamueblelab3 & "'" & "," & "'" & nombremueblelab3 & "'" & ", " & "'" & colormueblelab3 & "'" & ", " & "'" & estadomueblelab3 & "'" & ", " & "'" & observacionesmueblelab3 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "mobiliariolab3")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnconsultar_Click(sender As Object, e As EventArgs) Handles btnconsultar.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from mobiliariolab3"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "mobiliariolab3")
            Me.DataGridView1.DataSource = ds.Tables("mobiliariolab3")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim placa As String
        placa = Trim(txtplaca.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from mobiliariolab3 where placamueblelab3 = " & "'" & placa & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "mobiliariolab3")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnsalir5_Click(sender As Object, e As EventArgs)
        End
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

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

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form16.Show()
    End Sub

    Private Sub pgbtitulo5_Click(sender As Object, e As EventArgs) Handles pgbtitulo5.Click

    End Sub

    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class