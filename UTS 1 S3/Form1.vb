Imports System.Data.Common
Imports System.Data.Odbc
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Dim Conn As OdbcConnection
    Dim cmd As OdbcCommand
    Dim Ds As DataSet
    Dim Da As OdbcDataAdapter
    Dim Rd As OdbcDataReader
    Dim MyDB As String

    Sub koneksi()
        MyDB = "Driver={MySQL ODBC 8.1 ANSI Driver};Database=alpotekerdb;server=localhost;uid=root"
        Conn = New OdbcConnection(MyDB)
        If Conn.State = ConnectionState.Closed Then Conn.Open()
    End Sub

    Sub KondisiAwal()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        ComboBox1.Text = ""
        Button1.Text = "Input"
        Button2.Text = "Edit"
        Button3.Text = "Delete"
        Button4.Text = "Close"

        Call koneksi()
        Da = New OdbcDataAdapter("select * from obat", Conn)
        Ds = New DataSet
        Da.Fill(Ds, "obat")
        DataGridView1.DataSource = Ds.Tables("obat")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call koneksi()
        Dim InputData As String = "insert into obat values('" & TextBox1.Text & "','" & TextBox2.Text & "','" & ComboBox1.Text & "', '" & TextBox3.Text & "','" & TextBox4.Text & "' )"
        cmd = New OdbcCommand(InputData, Conn)
        cmd.ExecuteNonQuery()
        Call KondisiAwal()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim back As New Form2()
        Me.Hide()
        back.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or ComboBox1.Text = "" Then
            MsgBox("Silahkan mengisi data secara lengkap")
        Else
            Call koneksi()
            Dim EditData As String = "update obat Set nama_obat='" & TextBox2.Text & "',jenis_obat='" & ComboBox1.Text & "',dosis='" & TextBox3.Text & "',expire_date='" & TextBox4.Text & "' where kode_obat='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(EditData, Conn)
            cmd.ExecuteNonQuery()
            MsgBox("Edit Data Berhasil")
            Call KondisiAwal()
        End If

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or ComboBox1.Text = "" Then
            MsgBox("Silahkan mengisi data secara lengkap")
        Else
            Call koneksi()
            Dim DeleteData As String = "delete from obat where kode_obat='" & TextBox1.Text & "'"
            cmd = New OdbcCommand(DeleteData, Conn)
            cmd.ExecuteNonQuery()
            MsgBox("Delete Data Berhasil")
            Call KondisiAwal()
        End If

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            Call koneksi()
            cmd = New OdbcCommand("select * from obat where kode_obat = '" & TextBox1.Text & "'", Conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                TextBox2.Text = Rd.Item("nama_obat")
                ComboBox1.Text = Rd.Item("jenis_obat")
                TextBox3.Text = Rd.Item("dosis")
                TextBox4.Text = Rd.Item("expire_date")
            Else
                MsgBox("Data tidak ditemukan")
            End If
        End If
    End Sub
End Class
