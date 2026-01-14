Public Class Form2
    Private Sub ObatToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ObatToolStripMenuItem.Click
        Dim obat As New Form1()
        Me.Hide()
        obat.Show()
    End Sub
End Class