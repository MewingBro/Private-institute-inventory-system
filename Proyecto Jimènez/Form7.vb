Imports System.Data.SqlClient
Public Class Form7
    Dim serialnumberlab2 As String
    Dim dispositivolab2 As String
    Dim marcalab2 As String
    Dim estadolab2 As String
    Dim capacidadlab2 As String
    Dim modelolab2 As String
    Dim versionlab2 As String
    Dim observacioneslab2 As String
    Dim snlicencialab2 As String
    Dim driverslab2 As String
    Dim programasinstaladoslab2 As String
    Dim observacionessoftwarelab2 As String
    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        snlicencialab2 = Trim(txtlicencia.Text)
        driverslab2 = Trim(txtdrivers.Text)
        programasinstaladoslab2 = Trim(txtprogramasinstalados.Text)
        observacionessoftwarelab2 = Trim(txtobservaciones.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into softwarelab2 values (" & "'" & snlicencialab2 & "'" & "," & "'" & driverslab2 & "'" & "," & "'" & programasinstaladoslab2 & "'" & "," & "'" & observacionessoftwarelab2 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "softwarelab2")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnconsultar2_Click(sender As Object, e As EventArgs) Handles btnconsultar2.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from softwarelab2"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "softwarelab2")
            Me.dgvgeneral.DataSource = ds.Tables("softwarelab2")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnguardarhardware_Click(sender As Object, e As EventArgs) Handles btnguardarhardware.Click
        serialnumberlab2 = Trim(txtdispositivo.Text)
        dispositivolab2 = Trim(txtsn.Text)
        marcalab2 = Trim(txtmarca.Text)
        estadolab2 = Trim(ComboBox2.Text)
        capacidadlab2 = Trim(txtcapacidad.Text)
        modelolab2 = Trim(txtmodelo.Text)
        versionlab2 = Trim(txtversion.Text)
        observacioneslab2 = Trim(TextBox5.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into dispositivoslab2 values (" & "'" & serialnumberlab2 & "'" & "," & "'" & dispositivolab2 & "'" & "," & "'" & marcalab2 & "'" & "," & "'" & estadolab2 & "'" & "," & "'" & capacidadlab2 & "'" & "," & "'" & modelolab2 & "'" & "," & "'" & versionlab2 & "'" & "," & "'" & observacioneslab2 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "dispositivoslab2")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from dispositivoslab2"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "dispositivoslab2")
            Me.dgvgeneral.DataSource = ds.Tables("dispositivoslab2")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnagregar_Click(sender As Object, e As EventArgs)
 
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "select Nummaquinalab2, Snlicencialab2, Driverslab2, Programasinstaladoslab2, Observacionessoftwarelab2, Serialnumberlab2, Dispositivolab2, Marcalab2, Estadolab2, Capacidadlab2, Modelolab2, Versionlab2, Observacioneslab2 from computadoraslab2 inner join softwarelab2 on computadoraslab2.Snlicencia1lab2 = softwarelab2.Snlicencialab2 inner join dispositivoslab2 on computadoraslab2.Serialnumber1lab2 = dispositivoslab2.Serialnumberlab2"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "computadoraslab2 , softwarelab2, dispositivoslab2")
            Me.dgvgeneral.DataSource = ds.Tables("computadoraslab2 , softwarelab2, dispositivoslab2")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnagregar_Click_1(sender As Object, e As EventArgs) Handles btnagregar.Click
        Dim numero As String
        numero = Trim(TextBox1.Text)
        serialnumberlab2 = Trim(txtdispositivo.Text)
        snlicencialab2 = Trim(txtlicencia.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into computadoraslab2 values (" & "'" & numero & "'" & "," & "'" & serialnumberlab2 & "'" & "," & "'" & snlicencialab2 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "computadoraslab2")
            Me.dgvgeneral.DataSource = ds.Tables("computadoraslab2")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        serialnumberlab2 = Trim(txtdispositivo.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from dispositivoslab2 where serialnumberlab2 = " & "'" & serialnumberlab2 & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "dispositivoslab2")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        snlicencialab2 = Trim(txtlicencia.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from softwarelab2 where snlicencialab2 = " & "'" & snlicencialab2 & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "softwarelab2")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim numero As String
        numero = Trim(TextBox1.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from computadoraslab2 where nummaquinalab2 = " & "'" & numero & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "computadoraslab2")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnsalir4_Click(sender As Object, e As EventArgs)
        End
    End Sub

    Private Sub lbldispositivo_Click(sender As Object, e As EventArgs) Handles lbldispositivo.Click

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Form2.Show()
        Hide()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Form3.Show()
        Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form12.Show()
    End Sub
End Class