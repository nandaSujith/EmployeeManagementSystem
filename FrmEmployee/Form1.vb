Imports System.Data.SqlClient

Public Class FrmEmployee


    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        If txtName.Text = "" Or
               txtPhone.Text = "" Or
               txtmail.Text = "" Or
               txtDep.Text = "" Or
               txtSalary.Text = "" Then

            MessageBox.Show("Please fill all fields.")

            Exit Sub

        End If
        If Not IsNumeric(txtSalary.Text) Then

            MessageBox.Show("Salary must be a number.")

            txtSalary.Focus()

            Exit Sub

        End If
        Try

            con.Open()

            Dim cmd As New SqlCommand(
            "INSERT INTO Employee(Name,Phone,Email,Department,Salary)
        VALUES(@name,@phone,@email,@dept,@salary)", con)


            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
            cmd.Parameters.AddWithValue("@email", txtmail.Text)
            cmd.Parameters.AddWithValue("@dept", txtDep.Text)
            cmd.Parameters.AddWithValue("@salary", txtSalary.Text)


            cmd.ExecuteNonQuery()

            MessageBox.Show("Employee Saved")

            con.Close()
            ClearData()

            LoadEmployee()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub
    Sub LoadEmployee()

        Dim da As New SqlDataAdapter("SELECT * FROM Employee", con)

        Dim dt As New DataTable()

        da.Fill(dt)

        dgvEmployee.DataSource = dt

    End Sub
    Private Sub BtnView_Click(sender As Object, e As EventArgs) Handles BtnView.Click

        LoadEmployee()
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs) Handles BtnUpdate.Click
        Try
            Dim query As String = "UPDATE Employee SET Name=@Name,Phone=@phone,Email=@email, Salary=@Salary WHERE EmployeeID=@id"

            Dim cmd As New SqlCommand(query, con)

            cmd.Parameters.AddWithValue("@Name", txtName.Text)
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text)
            cmd.Parameters.AddWithValue("@email", txtmail.Text)
            cmd.Parameters.AddWithValue("@Salary", txtSalary.Text)
            cmd.Parameters.AddWithValue("@id", txtID.Text)
            con.Open()

            cmd.ExecuteNonQuery()

            con.Close()

            MessageBox.Show("Employee Updated Successfully")
            ClearData()

            LoadEmployee()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub


    Private Sub dgvEmployee_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmployee.CellClick
        If e.RowIndex >= 0 Then

            txtID.Text = dgvEmployee.Rows(e.RowIndex).Cells(0).Value.ToString()
            txtName.Text = dgvEmployee.Rows(e.RowIndex).Cells(1).Value.ToString()
            txtSalary.Text = dgvEmployee.Rows(e.RowIndex).Cells(2).Value.ToString()

        End If
    End Sub

    Private Sub BtnDel_Click(sender As Object, e As EventArgs) Handles BtnDel.Click
        Dim cmd As New SqlCommand("DELETE FROM Employee WHERE EmployeeID=@id", con)

        cmd.Parameters.AddWithValue("@id", txtID.Text)

        con.Open()

        Dim rows As Integer = cmd.ExecuteNonQuery()

        con.Close()

        If rows > 0 Then
            MessageBox.Show("Employee Deleted Successfully")
            ClearData()

            LoadEmployee()
        Else
            MessageBox.Show("Employee Not Found")
        End If

    End Sub

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
        Dim cmd As New SqlCommand("SELECT * FROM Employee WHERE EmployeeID=@id", con)

        cmd.Parameters.AddWithValue("@id", txtID.Text)

        Dim da As New SqlDataAdapter(cmd)

        Dim dt As New DataTable()

        da.Fill(dt)

        If dt.Rows.Count > 0 Then

            txtName.Text = dt.Rows(0)("Name").ToString()
            txtPhone.Text = dt.Rows(0)("Phone").ToString()
            txtmail.Text = dt.Rows(0)("Email").ToString()
            txtDep.Text = dt.Rows(0)("Department").ToString()
            txtSalary.Text = dt.Rows(0)("Salary").ToString()

        Else

            MessageBox.Show("Employee Not Found")

        End If
    End Sub
    Private Sub ClearData()

        txtID.Clear()
        txtName.Clear()
        txtPhone.Clear()
        txtmail.Clear()
        txtDep.Clear()
        txtSalary.Clear()

        txtID.Focus()

    End Sub
    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        ClearData()
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub txtID_TextChanged(sender As Object, e As EventArgs) Handles txtID.TextChanged

    End Sub

    Private Sub txtName_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged

    End Sub

    Private Sub txtPhone_TextChanged(sender As Object, e As EventArgs) Handles txtPhone.TextChanged

    End Sub

    Private Sub txtmail_TextChanged(sender As Object, e As EventArgs) Handles txtmail.TextChanged

    End Sub

    Private Sub txtDep_TextChanged(sender As Object, e As EventArgs) Handles txtDep.TextChanged

    End Sub

    Private Sub txtSalary_TextChanged(sender As Object, e As EventArgs) Handles txtSalary.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub dgvEmployee_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmployee.CellContentClick

    End Sub
End Class
