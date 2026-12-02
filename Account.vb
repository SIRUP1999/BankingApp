'BankingApp
'Group one project
'26 November 2026
'Account class: holds one customer's account and the rules for using it
Option Strict On

Public Class Account

    'Constants: bank rules that never change while the program runs
    Public Const MINIMUM_BALANCE_DECIMAL As Decimal = 10D
    Public Const MAX_PIN_ATTEMPTS_INTEGER As Integer = 3

    'Private field: only code inside this class can change the balance directly
    Private _BalanceDecimal As Decimal
    Private ReadOnly _AccountNumberString As String
    Private ReadOnly _TransactionsList As New List(Of String)

    'Properties: the information every account holds
    Public ReadOnly Property AccountNumberString As String
        Get
            Return _AccountNumberString
        End Get
    End Property
    Public Property AccountNameString As String
    Public Property PinString As String
    Public Property FailedAttemptsInteger As Integer
    Public Property PortraitPathString As String
    Public ReadOnly Property TransactionsList As List(Of String)
        Get
            Return _TransactionsList
        End Get
    End Property

    'Constructor: runs when a new Account is created
    Public Sub New(AccountNumber As String, AccountName As String, Pin As String,
                   OpeningBalance As Decimal, FailedAttempts As Integer)
        _AccountNumberString = AccountNumber
        AccountNameString = AccountName
        PinString = Pin
        _BalanceDecimal = OpeningBalance
        FailedAttemptsInteger = FailedAttempts
        PortraitPathString = String.Empty
    End Sub

    'The balance can be read from outside, but never set directly
    Public ReadOnly Property BalanceDecimal As Decimal
        Get
            Return _BalanceDecimal
        End Get
    End Property

    'An account locks after too many wrong PIN attempts
    Public ReadOnly Property IsLockedBoolean As Boolean
        Get
            Return FailedAttemptsInteger >= MAX_PIN_ATTEMPTS_INTEGER
        End Get
    End Property

    Public Sub Deposit(AmountDecimal As Decimal)
        If AmountDecimal <= 0D Then
            Throw New ArgumentException("The deposit amount must be greater than zero.")
        End If

        _BalanceDecimal += AmountDecimal
        RecordTransaction("Deposit", AmountDecimal)
    End Sub

    Public Sub Withdraw(AmountDecimal As Decimal)
        If AmountDecimal <= 0D Then
            Throw New ArgumentException("The withdrawal amount must be greater than zero.")
        End If

        'Refuse if the money left would be below the minimum balance
        If _BalanceDecimal - AmountDecimal < MINIMUM_BALANCE_DECIMAL Then
            Throw New InvalidOperationException("Insufficient funds. The account must keep a minimum balance of " &
                                                MINIMUM_BALANCE_DECIMAL.ToString("C") & ".")
        End If

        _BalanceDecimal -= AmountDecimal
        RecordTransaction("Withdrawal", -AmountDecimal)
    End Sub

    Public Function CheckPin(EnteredPinString As String) As Boolean
        If IsLockedBoolean Then
            Return False
        End If

        If EnteredPinString = PinString Then
            FailedAttemptsInteger = 0
            Return True
        Else
            FailedAttemptsInteger += 1
            Return False
        End If
    End Function

    Private Sub RecordTransaction(TypeString As String, AmountDecimal As Decimal)
        TransactionsList.Add(Date.Now.ToString("dd/MM/yyyy HH:mm") & "  " & TypeString & "  " &
                             AmountDecimal.ToString("N2") & "  Balance: " & _BalanceDecimal.ToString("N2"))
    End Sub

    'Used by the Bank module to record the other side of a transfer.
    Friend Sub AddTransaction(TypeString As String, AmountDecimal As Decimal)
        RecordTransaction(TypeString, AmountDecimal)
    End Sub

End Class