Public Module SessionModule
    Public CurrentUserId As Integer = 0
    Public CurrentUserName As String = String.Empty
    Public CurrentUserRole As String = String.Empty

    Public Sub ClearSession()
        CurrentUserId = 0
        CurrentUserName = String.Empty
        CurrentUserRole = String.Empty
    End Sub
End Module
