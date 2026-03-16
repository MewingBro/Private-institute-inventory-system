Imports System.Data.SqlClient
Public Class Form8
    Dim serialnumberlab3 As String
    Dim dispositivolab3 As String
    Dim marcalab3 As String
    Dim estadolab3 As String
    Dim capacidadlab3 As String
    Dim modelolab3 As String
    Dim versionlab3 As String
    Dim observacioneslab3 As String
    Dim snlicencialab3 As String
    Dim driverslab3 As String
    Dim programasinstaladoslab3 As String
    Dim observacionessoftwarelab3 As String
    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        snlicencialab3 = Trim(txtlicencia.Text)
        driverslab3 = Trim(txtdrivers.Text)
        programasinstaladoslab3 = Trim(txtprogramasinstalados.Text)
        observacionessoftwarelab3 = Trim(txtobservaciones.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into softwarelab3 values (" & "'" & snlicencialab3 & "'" & "," & "'" & driverslab3 & "'" & "," & "'" & programasinstaladoslab3 & "'" & "," & "'" & observacionessoftwarelab3 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "softwarelab3")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnconsultar2_Click(sender As Object, e As EventArgs) Handles btnconsultar2.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from softwarelab3"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "softwarelab3")
            Me.dgvgeneral.DataSource = ds.Tables("softwarelab3")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnguardarhardware_Click(sender As Object, e As EventArgs) Handles btnguardarhardware.Click
        serialnumberlab3 = Trim(txtdispositivo.Text)
        dispositivolab3 = Trim(txtsn.Text)
        marcalab3 = Trim(txtmarca.Text)
        estadolab3 = Trim(ComboBox2.Text)
        capacidadlab3 = Trim(txtcapacidad.Text)
        modelolab3 = Trim(txtmodelo.Text)
        versionlab3 = Trim(txtversion.Text)
        observacioneslab3 = Trim(TextBox5.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into dispositivoslab3 values (" & "'" & serialnumberlab3 & "'" & "," & "'" & dispositivolab3 & "'" & "," & "'" & marcalab3 & "'" & "," & "'" & estadolab3 & "'" & "," & "'" & capacidadlab3 & "'" & "," & "'" & modelolab3 & "'" & "," & "'" & versionlab3 & "'" & "," & "'" & observacioneslab3 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Desea agregar los datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Agregar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "dispositivoslab3")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Select * from dispositivoslab3"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "dispositivoslab3")
            Me.dgvgeneral.DataSource = ds.Tables("dispositivoslab3")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "select Nummaquinalab3, Snlicencialab3, Driverslab3, Programasinstaladoslab3, Observacionessoftwarelab3, Serialnumberlab3, Dispositivolab3, Marcalab3, Estadolab3, Capacidadlab3, Modelolab3, Versionlab3, Observacioneslab3 from computadoraslab3 inner join softwarelab3 on computadoraslab3.Snlicencia1lab3 = softwarelab3.Snlicencialab3 inner join dispositivoslab3 on computadoraslab3.Serialnumber1lab3 = dispositivoslab3.Serialnumberlab3"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "computadoraslab3 , softwarelab3, dispositivoslab3")
            Me.dgvgeneral.DataSource = ds.Tables("computadoraslab3 , softwarelab3, dispositivoslab3")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        Dim numero As String
        numero = Trim(TextBox1.Text)
        serialnumberlab3 = Trim(txtdispositivo.Text)
        snlicencialab3 = Trim(txtlicencia.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Insert into computadoraslab3 values (" & "'" & numero & "'" & "," & "'" & serialnumberlab3 & "'" & "," & "'" & snlicencialab3 & "'" & ")"
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim da As New SqlDataAdapter(cmd)
            Dim ds As New DataSet
            da.Fill(ds, "computadoraslab3")
            Me.dgvgeneral.DataSource = ds.Tables("computadoraslab3")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        serialnumberlab3 = Trim(txtdispositivo.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from dispositivoslab3 where serialnumberlab3 = " & "'" & serialnumberlab3 & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "dispositivoslab3")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        snlicencialab3 = Trim(txtlicencia.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from softwarelab3 where snlicencialab3 = " & "'" & snlicencialab3 & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "softwarelab3")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim numero As String
        numero = Trim(TextBox1.Text)
        Dim con As New SqlConnection(My.Settings.basejimenez)
        Dim sql As String = "Delete from computadoraslab3 where nummaquinalab3 = " & "'" & numero & "'" & ""
        MsgBox(sql)
        Dim cmd As New SqlCommand(sql, con)
        Try
            Dim x As Integer
            x = MsgBox("Seguro de Eliminar datos", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Eliminar")
            If x = 6 Then
                Dim da As New SqlDataAdapter(cmd)
                Dim ds As New DataSet
                da.Fill(ds, "computadoraslab3")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnsalir4_Click(sender As Object, e As EventArgs)
        End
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
        Form13.Show()
    End Sub
End Class