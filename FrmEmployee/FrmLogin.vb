Imports System.Data.SqlClient

Public Class FrmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Login WHERE Username=@user AND Password=@pass", con)

        cmd.Parameters.AddWithValue("@user", txtUsername.Text)
        cmd.Parameters.AddWithValue("@pass", txtPswd.Text)

        con.Open()

        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

        con.Close()

        If count > 0 Then

            FrmDashboard.Show()

            Me.Hide()

        Else

            MessageBox.Show("Invalid Username or Password")

        End If
    End Sub
End Class