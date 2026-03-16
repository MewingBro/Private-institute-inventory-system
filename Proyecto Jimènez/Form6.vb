Imports System.Data.SqlClient
Public Class Form6

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnatras_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnentrar_Click(sender As Object, e As EventArgs) Handles btnregistrar.Click
        Dim nombre As String
        Dim contraseña As String
        nombre = Trim(txtusuario1.Text)
        contraseña = Trim(txtcontraseña1.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into usuarios values (" & "'" & nombre & "'" & "," & "'" & contraseña & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "usuarios")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub txtusuario_TextChanged(sender As Object, e As EventArgs) Handles txtusuario1.TextChanged

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnsalir5_Click(sender As Object, e As EventArgs) Handles btnsalir5.Click
        End
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form2.Show()
        Hide()
    End Sub
End Class