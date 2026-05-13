Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class DashboardForm
    Inherits Form

    Private userID As Integer
    Private lblWelcome As Label
    Private btnHostelReg As Button
    Private btnUnitReg As Button
    Private btnLogout As Button

    Public Sub New(userID As Integer)
        Me.userID = userID
        Me.Text = "Dashboard"
        Me.Size = New Size(400, 200)

        lblWelcome = New Label()
        lblWelcome.Text = "Welcome to Dashboard"
        lblWelcome.Location = New Point(20, 20)
        Me.Controls.Add(lblWelcome)

        btnHostelReg = New Button()
        btnHostelReg.Text = "Hostel Registration"
        btnHostelReg.Location = New Point(20, 60)
        AddHandler btnHostelReg.Click, AddressOf btnHostelReg_Click
        Me.Controls.Add(btnHostelReg)

        btnUnitReg = New Button()
        btnUnitReg.Text = "Unit Registration"
        btnUnitReg.Location = New Point(150, 60)
        AddHandler btnUnitReg.Click, AddressOf btnUnitReg_Click
        Me.Controls.Add(btnUnitReg)

        btnLogout = New Button()
        btnLogout.Text = "Logout"
        btnLogout.Location = New Point(280, 60)
        AddHandler btnLogout.Click, AddressOf btnLogout_Click
        Me.Controls.Add(btnLogout)

        ' Check fee balance
        CheckFeeBalance()
    End Sub

    Private Sub CheckFeeBalance()
        Dim connString As String = "Server=localhost;Database=StudentSystem;Integrated Security=True;"
        Using conn As New SqlConnection(connString)
            conn.Open()
            Dim cmd As New SqlCommand("SELECT FeeBalance FROM Students WHERE UserID=@uid", conn)
            cmd.Parameters.AddWithValue("@uid", userID)
            Dim balance As Decimal = CDec(cmd.ExecuteScalar())
            If balance > 0 Then
                btnUnitReg.Enabled = False
                btnUnitReg.Text = "Unit Registration (Fee Balance Pending)"
            End If
        End Using
    End Sub

    Private Sub btnHostelReg_Click(sender As Object, e As EventArgs)
        Dim hostelForm As New HostelRegistrationForm(userID)
        hostelForm.Show()
    End Sub

    Private Sub btnUnitReg_Click(sender As Object, e As EventArgs)
        If btnUnitReg.Enabled Then
            Dim unitForm As New UnitRegistrationForm(userID)
            unitForm.Show()
        End If
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs)
        Dim login As New LoginForm()
        login.Show()
        Me.Close()
    End Sub
End Class