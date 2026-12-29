Imports dotenv.net
Imports MySql.Data.MySqlClient

Public Module Db

    Public Function GetConnectionString() As String
        ' Searches upwards from the .exe folder until it finds .env
        dotenv.net.DotEnv.Load(New dotenv.net.DotEnvOptions(probeForEnv:=True, probeLevelsToSearch:=6))

        Dim builder As New MySqlConnectionStringBuilder()
        builder.Server = Environment.GetEnvironmentVariable("DB_HOST")
        builder.Port = CUInt(Environment.GetEnvironmentVariable("DB_PORT"))
        builder.Database = Environment.GetEnvironmentVariable("DB_NAME")
        builder.UserID = Environment.GetEnvironmentVariable("DB_USER")
        builder.Password = Environment.GetEnvironmentVariable("DB_PASS")
        builder.SslMode = MySqlSslMode.Disabled
        builder.AllowPublicKeyRetrieval = True
        builder.ConnectionTimeout = 5UI
        Return builder.ConnectionString
    End Function

    Public Sub TestConnection()
        Using conn As New MySqlConnection(GetConnectionString())
            conn.Open()
        End Using
    End Sub

End Module