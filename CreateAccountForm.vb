Public Class CreateAccountForm
    Private _CreatedAccountNumber As String
    Private _SelectedPortraitPath As String = ""

    Public Sub New()
        InitializeComponent()
    End Sub

    Public ReadOnly Property CreatedAccountNumber As String
        Get
            Return _CreatedAccountNumber
        End Get
    End Property

    Public ReadOnly Property SelectedPortraitPath As String
        Get
            Return _SelectedPortraitPath
        End Get
    End Property

    Private Sub ChoosePhotoButton_Click(sender As Object, e As EventArgs) Handles ChoosePhotoButton.Click
        Using photoDialog As New OpenFileDialog()
            photoDialog.Title = "Choose an optional profile photo"
            photoDialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            photoDialog.CheckFileExists = True
            If photoDialog.ShowDialog(Me) <> DialogResult.OK Then Return

            Try
                Dim previewImage As Image
                Using sourceImage As Image = Image.FromFile(photoDialog.FileName)
                    previewImage = New Bitmap(sourceImage)
                End Using

                If PhotoPreviewPictureBox.Image IsNot Nothing Then
                    PhotoPreviewPictureBox.Image.Dispose()
                End If
                PhotoPreviewPictureBox.Image = previewImage
                _SelectedPortraitPath = photoDialog.FileName
                RemovePhotoButton.Enabled = True
            Catch ex As Exception
                MessageBox.Show("The selected file could not be opened as an image. Choose a standard photo file.",
                                "Profile photo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    Private Sub RemovePhotoButton_Click(sender As Object, e As EventArgs) Handles RemovePhotoButton.Click
        If PhotoPreviewPictureBox.Image IsNot Nothing Then
            PhotoPreviewPictureBox.Image.Dispose()
            PhotoPreviewPictureBox.Image = Nothing
        End If
        _SelectedPortraitPath = ""
        RemovePhotoButton.Enabled = False
    End Sub

    Private Sub CreateButton_Click(sender As Object, e As EventArgs) Handles CreateButton.Click
        Dim openingDeposit As Decimal
        If Not Decimal.TryParse(OpeningDepositTextBox.Text, openingDeposit) Then
            ShowError("Enter a valid opening deposit.")
            Return
        End If
        If PinTextBox.Text <> ConfirmPinTextBox.Text Then
            ShowError("The PIN entries do not match.")
            Return
        End If

        Try
            Dim account As Account = Bank.CreateAccount(NameTextBox.Text, PinTextBox.Text, openingDeposit)
            Dim photoMessage As String = ""
            If _SelectedPortraitPath <> "" Then
                Try
                    Bank.SaveProfilePortrait(account, _SelectedPortraitPath)
                Catch ex As Exception
                    photoMessage = Environment.NewLine & "Your account was created, but the profile photo could not be saved: " &
                                   ex.Message
                End Try
            End If
            Bank.SaveAccounts()
            _CreatedAccountNumber = account.AccountNumberString
            MessageBox.Show("Account created. Your account number is " & CreatedAccountNumber &
                            "." & photoMessage, "Success", MessageBoxButtons.OK,
                            If(photoMessage = "", MessageBoxIcon.Information, MessageBoxIcon.Warning))
            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            ShowError(ex.Message)
        End Try
    End Sub

    Private Sub CancelButton_Click(sender As Object, e As EventArgs) Handles CancelFormButton.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Sub ShowError(message As String)
        MessageBox.Show(message, "Create account", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub
End Class
