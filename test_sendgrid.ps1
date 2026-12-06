# Test SendGrid API Key

# Check if environment variable is set
$apiKey = $env:SENDGRID_API_KEY

if (-not $apiKey) {
    Write-Output "SENDGRID_API_KEY is NOT set"
    exit
}

Write-Output "API Key found: $($apiKey.Substring(0, 20))..."

# Test by making a simple API call to SendGrid
$headers = @{
    "Authorization" = "Bearer $apiKey"
    "Content-Type" = "application/json"
}

$body = @{
    personalizations = @(
        @{
            to = @(
                @{
                    email = "blueguitar1978@gmail.com"
                }
            )
        }
    )
    from = @{
        email = "blueguitar1978@gmail.com"
        name = "Microsoft Thuum Test"
    }
    subject = "Test PIN Code"
    content = @(
        @{
            type = "text/plain"
            value = "Test PIN: 123456"
        }
    )
} | ConvertTo-Json

Write-Output "Sending test email via SendGrid API..."

try {
    $response = Invoke-WebRequest -Uri "https://api.sendgrid.com/v3/mail/send" `
        -Method Post `
        -Headers $headers `
        -Body $body `
        -ErrorAction Stop

    Write-Output "SUCCESS! Email sent!"
    Write-Output "Status Code: $($response.StatusCode)"
}
catch {
    Write-Output "FAILED!"
    Write-Output "Error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        $statusCode = $_.Exception.Response.StatusCode.value__
        Write-Output "Status Code: $statusCode"
    }
}
