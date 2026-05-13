Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class LoginForm
    Inherits Form

    Private txtUsername As TextBox
    Private txtPassword As TextBox
    Private btnLogin As Button
    Private btnRegister As Button
    Private lblUsername As Label
    Private lblPassword As Label

    Public Sub New()
        Me.Text = "Login"
        Me.Size = New Size(300, 200)

        lblUsername = New Label()
        lblUsername.Text = "Username:"
        lblUsername.Location = New Point(20, 20)
        Me.Controls.Add(lblUsername)

        txtUsername = New TextBox()
        txtUsername.Location = New Point(100, 20)
        Me.Controls.Add(txtUsername)

        lblPassword = New Label()
        lblPassword.Text = "Password:"
        lblPassword.Location = New Point(20, 60)
        Me.Controls.Add(lblPassword)

        txtPassword = New TextBox()
        txtPassword.PasswordChar = "*"c
        txtPassword.Location = New Point(100, 60)
        Me.Controls.Add(txtPassword)

        btnLogin = New Button()
        btnLogin.Text = "Login"
        btnLogin.Location = New Point(100, 100)
        AddHandler btnLogin.Click, AddressOf btnLogin_Click
        Me.Controls.Add(btnLogin)

        btnRegister = New Button()
        btnRegister.Text = "Register"
        btnRegister.Location = New Point(100, 130)
        AddHandler btnRegister.Click, AddressOf btnRegister_Click
        Me.Controls.Add(btnRegister)
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs)
        Dim connString As String = "Server=localhost;Database=StudentSystem;Integrated Security=True;"
        Using conn As New SqlConnection(connString)
            conn.Open()
            Dim cmd As New SqlCommand("SELECT UserID FROM Users WHERE Username=@user AND Password=@pass", conn)
            cmd.Parameters.AddWithValue("@user", txtUsername.Text)
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text)
            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                Dim userID As Integer = CInt(result)
                Dim dashboard As New DashboardForm(userID)
                dashboard.Show()
                Me.Hide()
            Else
                MessageBox.Show("Invalid username or password")
            End If
        End Using
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs)
        Dim reg As New RegistrationForm()
        reg.Show()
        Me.Hide()
    End Sub
End Class