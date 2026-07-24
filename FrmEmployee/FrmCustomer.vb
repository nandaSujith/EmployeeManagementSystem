Imports System.Data.SqlClient
Public Class FrmCustomer
    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Try
            If txtID.Text = "" Or
                txtAddress.Text = "" Or
                txtName.Text = "" Or
                txtPhone.Text = "" Then
                MessageBox.Show("fill all fields")
            End If

            con.Open()
            Dim cmd As New SqlCommand("insert into Customer(CustomerID,CustomerName,Phone,Email,Address)values(@id,@name,@phone,@email,@address)", con)
            cmd.Parameters.AddWithValue("@id", txtID.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
            cmd.Parameters.AddWithValue("@email", txtmail.Text)
            cmd.Parameters.AddWithValue("@address", txtAddress.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Customer Saved")

            con.Close()
            ClearData()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        Try
            con.Open()

            Dim cmd As New SqlCommand("UPDATE Customer SET CustomerName=@name, Phone=@phone, Email=@email, Address=@address WHERE CustomerID=@id", con)

            cmd.Parameters.AddWithValue("@id", txtID.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
            cmd.Parameters.AddWithValue("@email", txtmail.Text)
            cmd.Parameters.AddWithValue("@address", txtAddress.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Customer Details Updated Successfully")

            con.Close()

            ClearData()

            LoadCustomer()

        Catch ex As Exception
            MessageBox.Show(ex.Message)

            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub
    Sub LoadCustomer()

        Dim da As New SqlDataAdapter("SELECT * FROM Customer", con)

        Dim dt As New DataTable()

        da.Fill(dt)

        dgvCustomer.DataSource = dt

    End Sub
    Private Sub BtnView_Click(sender As Object, e As EventArgs) Handles BtnView.Click
        LoadCustomer()
    End Sub

    Private Sub dgvCustomer_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCustomer.CellClick
        If e.RowIndex >= 0 Then

            txtID.Text = dgvCustomer.Rows(e.RowIndex).Cells(0).Value.ToString()
            txtName.Text = dgvCustomer.Rows(e.RowIndex).Cells(1).Value.ToString()
            txtPhone.Text = dgvCustomer.Rows(e.RowIndex).Cells(2).Value.ToString()
            txtmail.Text = dgvCustomer.Rows(e.RowIndex).Cells(3).Value.ToString()
            txtAddress.Text = dgvCustomer.Rows(e.RowIndex).Cells(4).Value.ToString()

        End If
    End Sub
    Private Sub ClearData()

        txtID.Clear()
        txtName.Clear()
        txtPhone.Clear()
        txtmail.Clear()
        txtAddress.Clear()

        txtID.Focus()

    End Sub
    Private Sub BtnDel_Click(sender As Object, e As EventArgs) Handles BtnDel.Click
        Dim cmd As New SqlCommand("DELETE FROM Customer WHERE CustomerID=@id", con)

        cmd.Parameters.AddWithValue("@id", txtID.Text)

        con.Open()

        cmd.ExecuteNonQuery()

        con.Close()

        MessageBox.Show("Customer Deleted Successfully")
        ClearData()
        LoadCustomer()

    End Sub
End Class