$ErrorActionPreference = 'Stop'

Write-Host 'LOVA customer order email setup'
Write-Host 'The sender address and App Password are stored in your Windows user environment, outside the project.'
Write-Host 'Restart Visual Studio/IIS Express after setup so the site can read them.'
Write-Host ''

$smtpUsername = Read-Host 'Gmail sender address'
if ([string]::IsNullOrWhiteSpace($smtpUsername)) {
    throw 'A Gmail sender address is required.'
}

$smtpPasswordSecure = Read-Host 'Gmail App Password (not your normal Gmail password)' -AsSecureString
$passwordPtr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($smtpPasswordSecure)
try {
    $smtpPassword = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPtr)
    if ([string]::IsNullOrWhiteSpace($smtpPassword)) {
        throw 'A Gmail App Password is required.'
    }
    [Environment]::SetEnvironmentVariable('LOVA_SMTP_USERNAME', $smtpUsername.Trim(), 'User')
    [Environment]::SetEnvironmentVariable('LOVA_SMTP_APP_PASSWORD', $smtpPassword, 'User')
}
finally {
    if ($passwordPtr -ne [IntPtr]::Zero) {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPtr)
    }
    $smtpPassword = $null
}

Write-Host ''
Write-Host 'Email settings saved. Close and reopen Visual Studio/IIS Express before placing a customer test order.'
