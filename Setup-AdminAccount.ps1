$ErrorActionPreference = 'Stop'

function Convert-SecureToPlainText {
    param([Parameter(Mandatory = $true)][Security.SecureString]$Value)
    $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($Value)
    try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
}

$email = (Read-Host 'Admin email address').Trim().ToLowerInvariant()
$name = (Read-Host 'Admin display name').Trim()
if ($email.Length -gt 150 -or $email -notmatch '^[^@\s]+@[^@\s]+\.[^@\s]+$') { throw 'Enter a valid email address (up to 150 characters).' }
if ($name.Length -lt 2 -or $name.Length -gt 100) { throw 'Enter a display name from 2 to 100 characters.' }

$securePassword = Read-Host 'New admin password (16 to 128 characters)' -AsSecureString
$secureConfirmation = Read-Host 'Confirm admin password' -AsSecureString
$password = Convert-SecureToPlainText $securePassword
$confirmation = Convert-SecureToPlainText $secureConfirmation
if ($password.Length -lt 16 -or $password.Length -gt 128) { throw 'Use a password between 16 and 128 characters.' }
if (-not [string]::Equals($password, $confirmation, [StringComparison]::Ordinal)) { throw 'The passwords do not match.' }

$saltBytes = New-Object byte[] 16
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($saltBytes) } finally { $rng.Dispose() }
$salt = [Convert]::ToBase64String($saltBytes)
$kdf = [Security.Cryptography.Rfc2898DeriveBytes]::new($password, $saltBytes, 600000, [Security.Cryptography.HashAlgorithmName]::SHA256)
try { $hash = 'pbkdf2-sha256$600000$' + [Convert]::ToBase64String($kdf.GetBytes(32)) } finally { $kdf.Dispose() }
$password = $null
$confirmation = $null
$securePassword.Dispose()
$secureConfirmation.Dispose()

$configPath = Join-Path $PSScriptRoot 'Web.config'
[xml]$webConfig = Get-Content -LiteralPath $configPath -Encoding UTF8
$connectionNode = $webConfig.configuration.connectionStrings.add | Where-Object { $_.name -eq 'LovaConn' } | Select-Object -First 1
if (-not $connectionNode) { throw 'Could not find the LovaConn database connection in Web.config.' }

$connectionString = [Environment]::GetEnvironmentVariable('LOVA_SQL_CONNECTION_STRING','User')
if ([string]::IsNullOrWhiteSpace($connectionString)) { $connectionString = $connectionNode.connectionString }
$connection = [System.Data.SqlClient.SqlConnection]::new($connectionString)
try {
    $connection.Open()
    $transaction = $connection.BeginTransaction()
    try {
        $command = $connection.CreateCommand()
        $command.Transaction = $transaction
        $command.CommandText = @'
IF EXISTS (SELECT 1 FROM dbo.Users WHERE Email=@Email)
    UPDATE dbo.Users SET FullName=@Name,PasswordHash=@Hash,Salt=@Salt,[Role]='Admin' WHERE Email=@Email;
ELSE
    INSERT INTO dbo.Users(FullName,Email,PasswordHash,Salt,[Role]) VALUES(@Name,@Email,@Hash,@Salt,'Admin');
'@
        [void]$command.Parameters.Add('@Email',[System.Data.SqlDbType]::NVarChar,150)
        [void]$command.Parameters.Add('@Name',[System.Data.SqlDbType]::NVarChar,100)
        [void]$command.Parameters.Add('@Hash',[System.Data.SqlDbType]::NVarChar,200)
        [void]$command.Parameters.Add('@Salt',[System.Data.SqlDbType]::NVarChar,100)
        $command.Parameters['@Email'].Value = $email
        $command.Parameters['@Name'].Value = $name
        $command.Parameters['@Hash'].Value = $hash
        $command.Parameters['@Salt'].Value = $salt
        [void]$command.ExecuteNonQuery()
        $transaction.Commit()
    }
    catch {
        $transaction.Rollback()
        throw
    }
    finally {
        if ($command) { $command.Dispose() }
        if ($transaction) { $transaction.Dispose() }
    }
}
finally { $connection.Dispose() }

$hash = $null
$salt = $null
Write-Host "Administrator account set up for $email. Reopen the site and sign in with the new password."
