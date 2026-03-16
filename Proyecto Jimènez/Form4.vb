Imports System.Data.SqlClient
Public Class Form4
    Dim serialnumber As String
    Dim dispositivo As String
    Dim marca As String
    Dim estado As String
    Dim capacidad As String
    Dim modelo As String
    Dim version As String
    Dim observaciones As String
    Dim snlicencia As String
    Dim drivers As String
    Dim programasinstalados As String
    Dim observacionessoftware As String
        
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles lbldrivers.Click

    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        snlicencia = Trim(txtlicencia.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from software where snlicencia = " & "'" & snlicencia & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "software")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnsalir4_Click(sender As Object, e As EventArgs) Handles btnsalir4.Click
        End
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        snlicencia = Trim(txtlicencia.Text)
        drivers = Trim(txtdrivers.Text)
        programasinstalados = Trim(txtprogramasinstalados.Text)
        observacionessoftware = Trim(txtobservaciones.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into software values (" & "'" & snlicencia & "'" & "," & "'" & drivers & "'" & "," & "'" & programasinstalados & "'" & "," & "'" & observacionessoftware & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "software")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnconsultar2_Click(sender As Object, e As EventArgs) Handles btnconsultar2.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from software"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "software")
            Me.dgvgeneral.DataSource = ds.Tables("software")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnguardarhardware.Click
        serialnumber = Trim(txtdispositivo.Text)
        dispositivo = Trim(txtsn.Text)
        marca = Trim(txtmarca.Text)
        estado = Trim(ComboBox2.Text)
        capacidad = Trim(txtcapacidad.Text)
        modelo = Trim(txtmodelo.Text)
        version = Trim(txtversion.Text)
        observaciones = Trim(TextBox5.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into dispositivos values (" & "'" & serialnumber & "'" & "," & "'" & dispositivo & "'" & "," & "'" & marca & "'" & "," & "'" & estado & "'" & "," & "'" & capacidad & "'" & "," & "'" & modelo & "'" & "," & "'" & version & "'" & "," & "'" & observaciones & "'" & ")"
        Dim cmd As New SqlCommand(Sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "dispositivos")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        
    End Sub

    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        Dim numero As String
        numero = Trim(TextBox1.Text)
        serialnumber = Trim(txtdispositivo.Text)
        snlicencia = Trim(txtlicencia.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into computadoras values (" & "'" & numero & "'" & "," & "'" & serialnumber & "'" & "," & "'" & snlicencia & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "computadoras")
            Me.dgvgeneral.DataSource = ds.Tables("computadoras")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from dispositivos"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "dispositivos")
            Me.dgvgeneral.DataSource = ds.Tables("dispositivos")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "select Nummaquina, Snlicencia, Drivers, Programasinstalados, Observacionessoftware, Serialnumber, Dispositivo, Marca, Estado, Capacidad, Modelo, Version_, Observaciones from computadoras inner join software on computadoras.Snlicencia1 = software.Snlicencia inner join dispositivos on computadoras.Serialnumber1 = dispositivos.Serialnumber"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "computadoras , software, dispositivos")
            Me.dgvgeneral.DataSource = ds.Tables("computadoras , software, dispositivos")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        serialnumber = Trim(txtdispositivo.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from dispositivos where serialnumber = " & "'" & serialnumber & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "dispositivos")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim numero As String
        numero = Trim(TextBox1.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from computadoras where nummaquina = " & "'" & numero & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "computadoras")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtdispositivo_TextChanged(sender As Object, e As EventArgs) Handles txtdispositivo.TextChanged

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form3.Show()
        Hide()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Form2.Show()
        Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form11.Show()
    End Sub
End Class