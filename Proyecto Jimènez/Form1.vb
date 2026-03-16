Imports System.Data.SqlClient
Public Class Inicio

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblinstitutojimenez.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles lblcontraseña.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnentrar.Click
        Dim usuario1 As String
        Dim clave As String
        Dim z As Boolean

        usuario1 = txtusuario.Text
        clave = txtcontraseña.Text
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from usuarios where nombre = " & "'" & usuario1 & "'" & " and " & "contraseña = " & "'" & clave & "'" & ""
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            z = da.Fill(ds, "Clientes")
            If z = True Then
                Form2.Show()
                Hide()
            Else
                MsgBox("Usuario no Autorizado")
                txtusuario.Clear()
                txtcontraseña.Clear()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub pgbtitulo_Click(sender As Object, e As EventArgs) Handles pgbtitulo.Click

    End Sub

    Private Sub Inicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
