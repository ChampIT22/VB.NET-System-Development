Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class RegistrationForm
    Inherits Form

    Private txtName As TextBox
    Private txtAge As TextBox
    Private rbMale As RadioButton
    Private rbFemale As RadioButton
    Private cmbCounty As ComboBox
    Private cmbWard As ComboBox
    Private txtUsername As TextBox
    Private txtPassword As TextBox
    Private btnRegister As Button
    Private btnBack As Button

    Private counties As New Dictionary(Of String, List(Of String)) From {
        {"Nairobi", New List(Of String) From {"Westlands", "CBD", "Karen"}},
        {"Mombasa", New List(Of String) From {"Likoni", "Koinange", "Nyali"}}
    }

    Public Sub New()
        Me.Text = "Registration"
        Me.Size = New Size(400, 350)

        Dim lblName As New Label() With {.Text = "Name:", .Location = New Point(20, 20)}
        Me.Controls.Add(lblName)
        txtName = New TextBox() With {.Location = New Point(100, 20)}
        Me.Controls.Add(txtName)

        Dim lblAge As New Label() With {.Text = "Age:", .Location = New Point(20, 60)}
        Me.Controls.Add(lblAge)
        txtAge = New TextBox() With {.Location = New Point(100, 60)}
        Me.Controls.Add(txtAge)

        Dim lblGender As New Label() With {.Text = "Gender:", .Location = New Point(20, 100)}
        Me.Controls.Add(lblGender)
        rbMale = New RadioButton() With {.Text = "Male", .Location = New Point(100, 100)}
        Me.Controls.Add(rbMale)
        rbFemale = New RadioButton() With {.Text = "Female", .Location = New Point(180, 100)}
        Me.Controls.Add(rbFemale)

        Dim lblCounty As New Label() With {.Text = "County:", .Location = New Point(20, 140)}
        Me.Controls.Add(lblCounty)
        cmbCounty = New ComboBox() With {.Location = New Point(100, 140), .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbCounty.Items.AddRange(counties.Keys.ToArray())
        AddHandler cmbCounty.SelectedIndexChanged, AddressOf cmbCounty_SelectedIndexChanged
        Me.Controls.Add(cmbCounty)

        Dim lblWard As New Label() With {.Text = "Ward:", .Location = New Point(20, 180)}
        Me.Controls.Add(lblWard)
        cmbWard = New ComboBox() With {.Location = New Point(100, 180), .DropDownStyle = ComboBoxStyle.DropDownList}
        Me.Controls.Add(cmbWard)

        Dim lblUsername As New Label() With {.Text = "Username:", .Location = New Point(20, 220)}
        Me.Controls.Add(lblUsername)
        txtUsername = New TextBox() With {.Location = New Point(100, 220)}
        Me.Controls.Add(txtUsername)

        Dim lblPassword As New Label() With {.Text = "Password:", .Location = New Point(20, 260)}
        Me.Controls.Add(lblPassword)
        txtPassword = New TextBox() With {.Location = New Point(100, 260), .PasswordChar = "*"c}
        Me.Controls.Add(txtPassword)

        btnRegister = New Button() With {.Text = "Register", .Location = New Point(100, 300)}
        AddHandler btnRegister.Click, AddressOf btnRegister_Click
        Me.Controls.Add(btnRegister)

        btnBack = New Button() With {.Text = "Back to Login", .Location = New Point(200, 300)}
        AddHandler btnBack.Click, AddressOf btnBack_Click
        Me.Controls.Add(btnBack)
    End Sub

    Private Sub cmbCounty_SelectedIndexChanged(sender As Object, e As EventArgs)
        cmbWard.Items.Clear()
        If cmbCounty.SelectedItem IsNot Nothing Then
            Dim selectedCounty As String = cmbCounty.SelectedItem.ToString()
            If counties.ContainsKey(selectedCounty) Then
                cmbWard.Items.AddRange(counties(selectedCounty).ToArray())
            End If
        End If
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs)
        ' Validation
        If String.IsNullOrWhiteSpace(txtName.Text) Or String.IsNullOrWhiteSpace(txtAge.Text) Or
           (Not rbMale.Checked And Not rbFemale.Checked) Or cmbCounty.SelectedItem Is Nothing Or
           cmbWard.SelectedItem Is Nothing Or String.IsNullOrWhiteSpace(txtUsername.Text) Or
           String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please fill all fields")
            Return
        End If

        Dim age As Integer
        If Not Integer.TryParse(txtAge.Text, age) Or age <= 0 Then
            MessageBox.Show("Please enter a valid age")
            Return
        End If

        Dim gender As String = If(rbMale.Checked, "Male", "Female")

        Dim connString As String = "Server=localhost;Database=StudentSystem;Integrated Security=True;"
        Using conn As New SqlConnection(connString)
            conn.Open()
            ' Insert User
            Dim cmdUser As New SqlCommand("INSERT INTO Users (Username, Password, Role) VALUES (@user, @pass, 'Student'); SELECT SCOPE_IDENTITY();", conn)
            cmdUser.Parameters.AddWithValue("@user", txtUsername.Text)
            cmdUser.Parameters.AddWithValue("@pass", txtPassword.Text)
            Dim userID As Integer = CInt(cmdUser.ExecuteScalar())

            ' Insert Student
            Dim cmdStudent As New SqlCommand("INSERT INTO Students (UserID, Name, Age, Gender, County, Ward, FeeBalance) VALUES (@uid, @name, @age, @gen, @county, @ward, 0)", conn)
            cmdStudent.Parameters.AddWithValue("@uid", userID)
            cmdStudent.Parameters.AddWithValue("@name", txtName.Text)
            cmdStudent.Parameters.AddWithValue("@age", age)
            cmdStudent.Parameters.AddWithValue("@gen", gender)
            cmdStudent.Parameters.AddWithValue("@county", cmbCounty.SelectedItem.ToString())
            cmdStudent.Parameters.AddWithValue("@ward", cmbWard.SelectedItem.ToString())
            cmdStudent.ExecuteNonQuery()

            MessageBox.Show("Registration successful")
            Dim login As New LoginForm()
            login.Show()
            Me.Close()
        End Using
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        Dim login As New LoginForm()
        login.Show()
        Me.Close()
    End Sub
End Class